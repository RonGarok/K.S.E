using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using KSE.Data;
using UnityEngine;

namespace KSE.Services
{
    /// <summary>
    /// Optional DarkMultiPlayer transport. Uses DMP's public DMPModInterface through
    /// reflection so KSE still loads when DMP is not installed.
    /// </summary>
    public sealed class DMPIntegrationService
    {
        private const string ModName = "KSE_ECONOMY_V1";
        private static readonly DMPIntegrationService instance = new DMPIntegrationService();
        public static DMPIntegrationService Instance { get { return instance; } }

        private object dmpInterface;
        private Type callbackType;
        private bool registered;
        private bool connected;
        private string localPlayer = string.Empty;
        private readonly List<string> players = new List<string>();
        private readonly HashSet<string> processedMessages = new HashSet<string>();
        private readonly Queue<string> outgoing = new Queue<string>();
        private readonly Queue<string> incoming = new Queue<string>();
        private readonly object queueLock = new object();

        public bool IsAvailable { get; private set; }
        public bool IsConnected { get { RefreshDmp(); return connected; } }
        public string LocalPlayer { get { RefreshDmp(); return localPlayer; } }
        public IList<string> Players { get { RefreshDmp(); return players.AsReadOnly(); } }
        public string Status { get; private set; } = "DarkMultiPlayer non détecté.";

        private DMPIntegrationService() { }

        public void Update(KSESaveData data)
        {
            RefreshDmp();
            if (!connected) return;
            if (KSEScenario.Instance != null) data.LocalAllianceMember = localPlayer;

            string[] pending;
            lock (queueLock)
            {
                pending = incoming.ToArray();
                incoming.Clear();
            }
            foreach (string message in pending)
            {
                try { ProcessMessage(ConfigNode.Parse(message), data); }
                catch (Exception e) { Debug.LogWarning("[KSE] Message DMP ignoré : " + e.Message); }
            }

            while (outgoing.Count > 0)
            {
                string payload = outgoing.Dequeue();
                try
                {
                    MethodInfo send = dmpInterface.GetType().GetMethod("SendDMPModMessage");
                    send.Invoke(dmpInterface, new object[] { ModName, Encoding.UTF8.GetBytes(payload), true, true });
                }
                catch (Exception e)
                {
                    Status = "Erreur d'envoi DMP : " + e.GetBaseException().Message;
                    break;
                }
            }
        }

        public bool TransferFunds(string target, double amount)
        {
            return Transfer(target, amount, false);
        }

        public bool TransferScience(string target, double amount)
        {
            return Transfer(target, amount, true);
        }

        private bool Transfer(string target, double amount, bool science)
        {
            RefreshDmp();
            if (!connected || string.IsNullOrEmpty(target) || target == localPlayer || !players.Contains(target))
            {
                Status = "Joueur destinataire indisponible.";
                return false;
            }
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0d)
            {
                Status = "Montant invalide.";
                return false;
            }

            double balance = science
                ? (ResearchAndDevelopment.Instance == null ? 0d : ResearchAndDevelopment.Instance.Science)
                : (Funding.Instance == null ? 0d : Funding.Instance.Funds);
            if (amount > balance)
            {
                Status = science ? "Science insuffisante." : "Funds insuffisants.";
                return false;
            }

            string id = Guid.NewGuid().ToString("N");
            // Debit immediately on the sender. DMP relays to all other clients, not back to sender.
            if (science)
                ResearchAndDevelopment.Instance.AddScience((float)-amount, TransactionReasons.None);
            else
                Funding.Instance.AddFunds(-amount, TransactionReasons.None);

            ConfigNode node = NewMessage("TRANSFER");
            node.AddValue("id", id);
            node.AddValue("from", localPlayer);
            node.AddValue("to", target);
            node.AddValue("science", science);
            node.AddValue("amount", amount.ToString("R", CultureInfo.InvariantCulture));
            Enqueue(node);
            Status = "Virement envoyé à " + target + ".";
            return true;
        }

        public bool CreateAlliance(KSESaveData data, string name)
        {
            RefreshDmp();
            if (!connected || string.IsNullOrWhiteSpace(name) || data.AllianceMembers.Count > 0)
            {
                Status = "Impossible de créer l'alliance.";
                return false;
            }
            ConfigNode node = NewMessage("ALLIANCE_CREATE");
            node.AddValue("name", name.Trim());
            node.AddValue("owner", localPlayer);
            Enqueue(node);
            ApplyAllianceCreate(data, name.Trim(), localPlayer);
            Status = "Alliance créée. Invitez les autres joueurs depuis le menu DMP.";
            return true;
        }

        public bool InviteToAlliance(KSESaveData data, string target)
        {
            RefreshDmp();
            if (!connected || !data.AllianceMembers.Contains(localPlayer) ||
                data.AllianceMembers.Count >= 5 || !players.Contains(target) ||
                data.AllianceMembers.Contains(target))
            {
                Status = "Invitation impossible (5 membres maximum).";
                return false;
            }
            ConfigNode node = NewMessage("ALLIANCE_INVITE");
            node.AddValue("name", data.AllianceName);
            node.AddValue("owner", data.AllianceOwner);
            node.AddValue("from", localPlayer);
            node.AddValue("to", target);
            Enqueue(node);
            Status = "Invitation envoyée à " + target + ".";
            return true;
        }

        public bool AcceptAllianceInvite(KSESaveData data, string owner, string name)
        {
            RefreshDmp();
            if (!connected || data.AllianceMembers.Count > 0) return false;
            ConfigNode node = NewMessage("ALLIANCE_JOIN");
            node.AddValue("name", name);
            node.AddValue("owner", owner);
            node.AddValue("player", localPlayer);
            Enqueue(node);
            ApplyAllianceCreate(data, name, owner);
            ApplyJoin(data, localPlayer);
            Status = "Demande d'adhésion envoyée.";
            return true;
        }

        public bool DepositAllianceFunds(KSESaveData data, double amount) { return ChangeAllianceBalance(data, amount, false, true); }
        public bool DepositAllianceScience(KSESaveData data, double amount) { return ChangeAllianceBalance(data, amount, true, true); }
        public bool WithdrawAllianceFunds(KSESaveData data, double amount) { return ChangeAllianceBalance(data, amount, false, false); }
        public bool WithdrawAllianceScience(KSESaveData data, double amount) { return ChangeAllianceBalance(data, amount, true, false); }

        private bool ChangeAllianceBalance(KSESaveData data, double amount, bool science, bool deposit)
        {
            RefreshDmp();
            if (!connected || !data.AllianceMembers.Contains(localPlayer) || double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0d) return false;
            double balance = science ? (ResearchAndDevelopment.Instance == null ? 0d : ResearchAndDevelopment.Instance.Science) : (Funding.Instance == null ? 0d : Funding.Instance.Funds);
            if (deposit && amount > balance) { Status = "Solde personnel insuffisant."; return false; }
            double pool = science ? data.AllianceScience : data.AllianceFunds;
            if (!deposit && amount > pool) { Status = "Solde de l'alliance insuffisant."; return false; }
            if (science) ResearchAndDevelopment.Instance.AddScience((float)(deposit ? -amount : amount), TransactionReasons.None);
            else Funding.Instance.AddFunds(deposit ? -amount : amount, TransactionReasons.None);
            ConfigNode node = NewMessage("ALLIANCE_BALANCE");
            node.AddValue("owner", data.AllianceOwner);
            node.AddValue("player", localPlayer);
            node.AddValue("science", science);
            node.AddValue("delta", (deposit ? amount : -amount).ToString("R", CultureInfo.InvariantCulture));
            Enqueue(node);
            ApplyBalanceDelta(data, science, deposit ? amount : -amount);
            Status = deposit ? "Contribution ajoutée à la trésorerie commune." : "Retrait effectué depuis la trésorerie commune.";
            return true;
        }

        public bool LeaveAlliance(KSESaveData data)
        {
            RefreshDmp();
            if (!connected || !data.AllianceMembers.Contains(localPlayer)) return false;
            ConfigNode node = NewMessage("ALLIANCE_LEAVE");
            node.AddValue("player", localPlayer);
            node.AddValue("owner", data.AllianceOwner);
            Enqueue(node);
            ApplyLeave(data, localPlayer);
            Status = "Départ de l'alliance enregistré.";
            return true;
        }

        private void ProcessMessage(ConfigNode node, KSESaveData data)
        {
            if (node == null || node.GetValue("mod") != ModName) return;
            string type = node.GetValue("type") ?? "";
            string id = node.GetValue("id") ?? "";
            if (id.Length > 0 && !processedMessages.Add(id)) return;

            if (type == "TRANSFER")
            {
                string to = node.GetValue("to");
                if (to != localPlayer) return;
                double amount;
                if (!double.TryParse(node.GetValue("amount"), NumberStyles.Any, CultureInfo.InvariantCulture, out amount) || amount <= 0d) return;
                bool science = node.GetValue("science") == "True";
                if (science && ResearchAndDevelopment.Instance != null)
                    ResearchAndDevelopment.Instance.AddScience((float)amount, TransactionReasons.None);
                else if (!science && Funding.Instance != null)
                    Funding.Instance.AddFunds(amount, TransactionReasons.None);
                Status = "Virement reçu de " + node.GetValue("from") + ".";
            }
            else if (type == "ALLIANCE_CREATE")
            {
                ApplyAllianceCreate(data, node.GetValue("name"), node.GetValue("owner"));
            }
            else if (type == "ALLIANCE_INVITE")
            {
                if (node.GetValue("to") == localPlayer)
                {
                    data.PendingAllianceOwner = node.GetValue("owner");
                    data.PendingAllianceName = node.GetValue("name");
                    data.PendingAllianceFrom = node.GetValue("from");
                    Status = "Invitation reçue de " + data.PendingAllianceFrom + ".";
                }
            }
            else if (type == "ALLIANCE_JOIN")
            {
                if (data.AllianceOwner == node.GetValue("owner") &&
                    data.AllianceName == node.GetValue("name"))
                {
                    string player = node.GetValue("player");
                    if (!data.AllianceMembers.Contains(player) && data.AllianceMembers.Count < 5)
                        data.AllianceMembers.Add(player);
                }
            }
            else if (type == "ALLIANCE_BALANCE")
            {
                if (data.AllianceOwner == node.GetValue("owner"))
                {
                    double delta;
                    if (double.TryParse(node.GetValue("delta"), NumberStyles.Any, CultureInfo.InvariantCulture, out delta))
                        ApplyBalanceDelta(data, node.GetValue("science") == "True", delta);
                }
            }
            else if (type == "ALLIANCE_LEAVE")
            {
                if (data.AllianceOwner == node.GetValue("owner"))
                    ApplyLeave(data, node.GetValue("player"));
            }
        }

        private static ConfigNode NewMessage(string type)
        {
            ConfigNode node = new ConfigNode("KSE_DMP");
            node.AddValue("mod", ModName);
            node.AddValue("type", type);
            node.AddValue("id", Guid.NewGuid().ToString("N"));
            return node;
        }

        private void Enqueue(ConfigNode node)
        {
            lock (queueLock) outgoing.Enqueue(node.ToString());
        }

        private static void ApplyAllianceCreate(KSESaveData data, string name, string owner)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(owner)) return;
            if (data.AllianceMembers.Count == 0)
            {
                data.AllianceName = name;
                data.AllianceOwner = owner;
                data.AllianceMembers.Add(owner);
            }
        }

        private static void ApplyJoin(KSESaveData data, string player)
        {
            if (!string.IsNullOrEmpty(player) && !data.AllianceMembers.Contains(player) && data.AllianceMembers.Count < 5)
                data.AllianceMembers.Add(player);
        }

        private static void ApplyBalanceDelta(KSESaveData data, bool science, double delta)
        {
            if (science) data.AllianceScience = Math.Max(0d, data.AllianceScience + delta);
            else data.AllianceFunds = Math.Max(0d, data.AllianceFunds + delta);
        }

        private static void ApplyLeave(KSESaveData data, string player)
        {
            if (!data.AllianceMembers.Contains(player)) return;
            // Exit split: half goes to the departing member; half remains in the alliance.
            double fundsShare = data.AllianceFunds * 0.5d;
            double scienceShare = data.AllianceScience * 0.5d;
            if (player == data.LocalAllianceMember)
            {
                if (fundsShare > 0d && Funding.Instance != null)
                    Funding.Instance.AddFunds(fundsShare, TransactionReasons.None);
                if (scienceShare > 0d && ResearchAndDevelopment.Instance != null)
                    ResearchAndDevelopment.Instance.AddScience((float)scienceShare, TransactionReasons.None);
                data.AllianceMembers.Clear();
                data.AllianceName = "";
                data.AllianceOwner = "";
                data.AllianceFunds = 0d;
                data.AllianceScience = 0d;
                return;
            }
            data.AllianceFunds -= fundsShare;
            data.AllianceScience -= scienceShare;
            data.AllianceMembers.Remove(player);
            if (data.AllianceMembers.Count == 0)
            {
                data.AllianceName = "";
                data.AllianceOwner = "";
                data.AllianceFunds = 0d;
                data.AllianceScience = 0d;
            }
        }

        private void RefreshDmp()
        {
            try
            {
                Type clientType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("DarkMultiPlayer.Client", false))
                    .FirstOrDefault(t => t != null);
                if (clientType == null)
                {
                    IsAvailable = false; connected = false;
                    Status = "DarkMultiPlayer non détecté.";
                    return;
                }
                IsAvailable = true;
                object client = clientType.GetField("dmpClient", BindingFlags.Public | BindingFlags.Static).GetValue(null);
                if (client == null) { connected = false; Status = "DMP chargé, non connecté."; return; }
                dmpInterface = clientType.GetField("dmpModInterface").GetValue(client);
                object game = clientType.GetField("dmpGame").GetValue(client);
                if (dmpInterface == null || game == null) { connected = false; return; }
                object network = game.GetType().GetField("networkWorker").GetValue(game);
                object state = network.GetType().GetProperty("state").GetValue(network, null);
                connected = state != null && state.ToString() == "RUNNING";
                // DMP versions differ; authenticated state may be named RUNNING or GAME.
                if (!connected && state != null)
                    connected = state.ToString() == "AUTHENTICATED" || state.ToString() == "RUNNING";
                object statusWorker = game.GetType().GetField("playerStatusWorker").GetValue(game);
                object myStatus = statusWorker.GetType().GetField("myPlayerStatus").GetValue(statusWorker);
                localPlayer = (string)myStatus.GetType().GetField("playerName").GetValue(myStatus);
                players.Clear();
                var list = statusWorker.GetType().GetField("playerStatusList").GetValue(statusWorker) as System.Collections.IEnumerable;
                if (list != null)
                    foreach (object status in list)
                    {
                        string player = status.GetType().GetField("playerName").GetValue(status) as string;
                        if (!string.IsNullOrEmpty(player) && !players.Contains(player)) players.Add(player);
                    }
                if (!string.IsNullOrEmpty(localPlayer) && !players.Contains(localPlayer)) players.Add(localPlayer);
                players.Sort(StringComparer.OrdinalIgnoreCase);
                if (!registered)
                {
                    callbackType = dmpInterface.GetType().Assembly.GetType("DarkMultiPlayer.DMPMessageCallback");
                    MethodInfo register = dmpInterface.GetType().GetMethod("RegisterUpdateModHandler");
                    MethodInfo callback = GetType().GetMethod("ReceiveMessage", BindingFlags.Instance | BindingFlags.NonPublic);
                    Delegate handler = Delegate.CreateDelegate(callbackType, this, callback);
                    registered = (bool)register.Invoke(dmpInterface, new object[] { ModName, handler });
                }
                Status = connected ? "Connecté à DarkMultiPlayer." : "DMP chargé, synchronisation en cours.";
            }
            catch (Exception e)
            {
                connected = false;
                Status = "DMP indisponible : " + e.GetBaseException().Message;
            }
        }

        private void ReceiveMessage(byte[] payload)
        {
            if (payload == null) return;
            string message = Encoding.UTF8.GetString(payload);
            lock (queueLock) incoming.Enqueue(message);
        }
    }
}
