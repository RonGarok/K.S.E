using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using Contracts;
using KSE.Data;
using KSE.Services;
using UnityEngine;

namespace KSE
{
    public sealed class KSEWindow
    {
        private Rect rect = new Rect(20f, 90f, 470f, 560f);
        private string satelliteName = string.Empty;
        private SatelliteRole selectedRole = SatelliteRole.Communications;
        private Vector2 scroll;
        private Vector2 documentationScroll;
        private bool showDocumentation;
        private string statusMessage = "K.S.E. market systems online.";
        private int tab;
        private bool showStartupOffer;
        private readonly Dictionary<string, int> craftSelections = new Dictionary<string, int>();
        private bool showDmpEconomy;
        private bool interfaceVisible = true;
        private int selectedDmpPlayer;
        private string transferAmount = "100";
        private string allianceNameInput = "Nouvelle alliance";

        private static readonly string[] Tabs =
        {
            "MARKET",
            "SERVICES",
            "FLEET",
            "COMPANIES"
        };

        public void Draw()
        {
            KSEScenario scenario = KSEScenario.Instance;
            if (scenario != null)
            {
                scenario.EnsureInitialized();
                showStartupOffer = !scenario.Data.StartupChoiceCompleted;
            }

            if (showStartupOffer && HighLogic.LoadedScene == GameScenes.SPACECENTER)
            {
                DrawStartupOffer(scenario.Data);
                return;
            }

            if (!IsKSEFacilityScene())
                return;

            if (!interfaceVisible)
            {
                if (GUI.Button(new Rect(12f, 50f, 125f, 28f), "AFFICHER KSE")) interfaceVisible = true;
                return;
            }

            string facilityLabel = GetFacilityLabel();
            // Contextual panel styled with the active stock KSP skin; no floating launcher.
            rect.x = Mathf.Clamp(rect.x, 8f, Mathf.Max(8f, Screen.width - rect.width - 8f));
            rect.y = Mathf.Clamp(rect.y, 48f, Mathf.Max(48f, Screen.height - rect.height - 8f));
            rect = GUI.Window(741203, rect, DrawWindow,
                "Kerbal Space Economy — " + facilityLabel, HighLogic.Skin.window);
        }

        private void DrawStartupOffer(KSESaveData data)
        {
            Rect box = new Rect(
                (Screen.width - 560f) * 0.5f,
                (Screen.height - 360f) * 0.5f,
                560f,
                360f);

            GUI.Box(box, "K.S.E. — Offre de démarrage", HighLogic.Skin.window);

            GUILayout.BeginArea(new Rect(box.x + 22f, box.y + 42f, box.width - 44f, box.height - 60f));
            GUILayout.Label("Bienvenue dans le marché spatial kerbal.");
            GUILayout.Space(8f);
            GUILayout.Label(
                "K.S.E. peut vous fournir un financement de démarrage et quelques technologies " +
                "essentielles afin de lancer rapidement une véritable activité commerciale.");

            GUILayout.Space(12f);
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("Contenu de l'offre");
            GUILayout.Label("50 000 Funds de financement initial");
            GUILayout.Label("11 technologies de départ, jusqu'aux premières coiffes de 1,25 m");
            GUILayout.Label("Réputation commerciale K.S.E. : -50");
            GUILayout.Label("Réputation KSP : -50");
            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.Label("En contrepartie, votre entreprise démarre avec une réputation commerciale faible.");

            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("REFUSER", GUILayout.Width(130f), GUILayout.Height(32f)))
            {
                KSECareerSetupService.DeclineStarterPackage(data);
                showStartupOffer = false;
            }

            GUILayout.Space(10f);

            if (GUILayout.Button("ACCEPTER L'OFFRE", GUILayout.Width(180f), GUILayout.Height(32f)))
            {
                KSECareerSetupService.ApplyStarterPackage(data);
                showStartupOffer = false;
                statusMessage = "Programme de démarrage K.S.E. accepté.";
            }

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawWindow(int id)
        {
            KSEScenario scenario = KSEScenario.Instance;
            if (scenario == null)
            {
                GUILayout.Label("K.S.E. career data is not available in this scene.");
                GUI.DragWindow();
                return;
            }

            scenario.EnsureInitialized();
            KSESaveData data = scenario.Data;

            DrawHeader(data);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(showDmpEconomy ? "RETOUR KSE" : "ÉCONOMIE DMP", GUILayout.Width(130f))) showDmpEconomy = !showDmpEconomy;
            if (GUILayout.Button("MASQUER KSE", GUILayout.Width(115f))) interfaceVisible = false;
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            if (showDmpEconomy)
            {
                DrawDmpEconomy(data);
                GUILayout.Label(statusMessage, GUI.skin.box);
                GUI.DragWindow();
                return;
            }
            GUILayout.Space(6f);
            GUILayout.BeginHorizontal();
            GUILayout.Label(GetFacilityTitle(), HighLogic.Skin.label);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(showDocumentation ? "RETOUR" : "GUIDE DE MISSION", GUILayout.Width(135f)))
                showDocumentation = !showDocumentation;
            GUILayout.EndHorizontal();

            if (showDocumentation)
            {
                DrawDocumentation();
                GUILayout.Label(statusMessage, GUI.skin.box);
                GUI.DragWindow();
                return;
            }

            switch (KSEBootstrap.CurrentFacility)
            {
                case "MISSIONCONTROL":
                    DrawMarket(data);
                    break;
                case "ADMINISTRATION":
                    DrawServices(data);
                    break;
                case "RESEARCH":
                    DrawResearch(data);
                    break;
                case null:
                    if (HighLogic.LoadedScene == GameScenes.TRACKSTATION ||
                        HighLogic.LoadedSceneIsFlight)
                        DrawFleet(data);
                    else
                        DrawCompanies(data);
                    break;
                default:
                    DrawCompanies(data);
                    break;
            }

            GUILayout.FlexibleSpace();
            GUILayout.Label(statusMessage, GUI.skin.box);
            GUI.DragWindow();
        }

        private void DrawHeader(KSESaveData data)
        {
            GUILayout.BeginHorizontal(GUI.skin.box);
            GUILayout.BeginVertical();
            GUILayout.Label("KERBAL SPACE ECONOMY", HighLogic.Skin.label);
            GUILayout.Label("Gestion des opérations commerciales");
            GUILayout.EndVertical();

            GUILayout.FlexibleSpace();

            GUILayout.BeginVertical(GUILayout.Width(250f));
            GUILayout.Label("Funds      " + (Funding.Instance == null ? 0d : Funding.Instance.Funds).ToString("N0"));
            GUILayout.Label("KSP Rep.   " + (Reputation.Instance == null ? 0f : Reputation.CurrentRep).ToString("0.0"));
            GUILayout.Label("KSE Standing " + data.PlayerReputation.ToString("0.0") + " / 100");
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
        }

        private static bool IsKSEFacilityScene()
        {
            return HighLogic.LoadedScene == GameScenes.SPACECENTER ||
                   HighLogic.LoadedScene == GameScenes.TRACKSTATION ||
                   HighLogic.LoadedSceneIsFlight ||
                   !string.IsNullOrEmpty(KSEBootstrap.CurrentFacility);
        }

        private static string GetFacilityLabel()
        {
            if (KSEBootstrap.CurrentFacility == "MISSIONCONTROL") return "MISSION CONTROL";
            if (KSEBootstrap.CurrentFacility == "RESEARCH") return "R&D";
            if (KSEBootstrap.CurrentFacility == "ADMINISTRATION") return "ADMINISTRATION";
            if (KSEBootstrap.CurrentFacility == "ASTRONAUTCENTER") return "PERSONNEL";
            if (HighLogic.LoadedScene == GameScenes.TRACKSTATION) return "FLEET";
            if (HighLogic.LoadedSceneIsFlight) return "FLIGHT";
            return "HEADQUARTERS";
        }

        private static string GetFacilityTitle()
        {
            if (KSEBootstrap.CurrentFacility == "MISSIONCONTROL") return "KSE MARKETPLACE";
            if (KSEBootstrap.CurrentFacility == "RESEARCH") return "KSE TECHNOLOGY GRANT";
            if (KSEBootstrap.CurrentFacility == "ADMINISTRATION") return "KSE COMMERCIAL SERVICES";
            if (KSEBootstrap.CurrentFacility == "ASTRONAUTCENTER") return "KSE COMPANY DIRECTORY";
            if (HighLogic.LoadedScene == GameScenes.TRACKSTATION) return "KSE FLEET REGISTER";
            if (HighLogic.LoadedSceneIsFlight) return "KSE ACTIVE VESSEL";
            return "KSE COMPANY DIRECTORY";
        }

        private void DrawDocumentation()
        {
            documentationScroll = GUILayout.BeginScrollView(documentationScroll, GUILayout.Height(380f));

            GUILayout.Label("GUIDE DES MISSIONS COMMERCIALES", HighLogic.Skin.label);
            GUILayout.Label("Ce guide résume la préparation d'un satellite K.S.E., les contrôles du plan et les orbites recherchées.");

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("1. Préparer et assigner le véhicule", HighLogic.Skin.label);
            GUILayout.Label("• Acceptez d'abord un contrat K.S.E. dans le Centre de contrôle.");
            GUILayout.Label("• Ouvrez le VAB, construisez votre lanceur et sauvegardez le plan (.craft).");
            GUILayout.Label("• Revenez au Centre de contrôle, choisissez ce plan dans la section d'affectation et vérifiez les équipements.");
            GUILayout.Label("• Une affectation valide confirme le contenu du plan sauvegardé. Elle ne verrouille pas encore le lancement à ce véhicule précis.");
            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("2. Équipement conseillé pour un satellite", HighLogic.Skin.label);
            GUILayout.Label("COMMUNICATION / RELAIS");
            GUILayout.Label("• Une antenne avec un module ModuleDataTransmitter et une puissance comprise entre 100 k et 5 M.");
            GUILayout.Label("• Un panneau solaire déployable (ModuleDeployableSolarPanel ou équivalent reconnu).");
            GUILayout.Label("• Une batterie offrant au moins 50 unités d'ElectricCharge au total.");
            GUILayout.Label("• Pour un relais, vérifiez que l'antenne est déployée et que le satellite dispose d'une alimentation suffisante.");
            GUILayout.Space(5f);
            GUILayout.Label("OBSERVATION / RECHERCHE");
            GUILayout.Label("• Un instrument scientifique (ModuleScienceExperiment ou laboratoire).");
            GUILayout.Label("• Antenne, panneau solaire et batterie selon le profil de mission.");
            GUILayout.Space(5f);
            GUILayout.Label("EXPLORATION / ATTERRISSAGE");
            GUILayout.Label("• Au moins un moteur ; les missions d'atterrissage demandent aussi un pied d'atterrissage reconnu.");
            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("3. Classes d'orbites contractuelles", HighLogic.Skin.label);
            GUILayout.Label("Chaque contrat orbital reçoit une plage d'altitude déterministe selon le corps et le profil de mission. La plage exacte est affichée dans les paramètres du contrat KSP.");
            GUILayout.Label("Kerbin : 80–110 km, 120–160 km ou 180–220 km.");
            GUILayout.Label("Mun : 12–18 km, 25–35 km ou 45–60 km.");
            GUILayout.Label("Minmus : 8–12 km, 18–25 km ou 30–40 km.");
            GUILayout.Label("Duna : 45–65 km, 75–100 km ou 115–145 km.");
            GUILayout.Label("Ike : 10–16 km, 20–30 km ou 35–48 km.");
            GUILayout.Label("Eve : 80–110 km, 130–170 km ou 190–230 km.");
            GUILayout.Label("L'objectif est d'atteindre une orbite autour du bon corps et de valider la plage d'altitude demandée.");
            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("4. Mise en service en orbite", HighLogic.Skin.label);
            GUILayout.Label("• Contrôlez le périapside et l'apoapside : une trajectoire suborbitale ne suffit pas.");
            GUILayout.Label("• Déployez les panneaux et l'antenne après séparation du lanceur.");
            GUILayout.Label("• Vérifiez l'ElectricCharge et évitez de laisser les instruments consommer toute l'énergie.");
            GUILayout.Label("• Pour un satellite opérationnel, gardez une alimentation disponible et une antenne active.");
            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("5. Ce que K.S.E. contrôle actuellement", HighLogic.Skin.label);
            GUILayout.Label("Le contrôle du plan VAB lit les modules et les ressources enregistrés dans le fichier .craft : antenne, puissance d'antenne, panneau solaire, capacité de batterie, instrument, moteur et pieds d'atterrissage.");
            GUILayout.Label("Les paramètres orbitaux sont vérifiés par le système de contrats KSP.");
            GUILayout.Label("Limites actuelles : l'affectation n'est pas encore reliée à l'identifiant du vaisseau lancé ; K.S.E. ne mesure pas encore en vol la puissance réellement produite, l'état déployé de l'antenne, la couverture réseau ou le niveau de batterie. Un autre vaisseau peut donc encore satisfaire un objectif orbital stock.");
            GUILayout.EndVertical();

            GUILayout.EndScrollView();
        }

        private void DrawDmpEconomy(KSESaveData data)
        {
            DMPIntegrationService dmp = DMPIntegrationService.Instance;
            dmp.Update(data);
            GUILayout.Label("ÉCONOMIE MULTIJOUEUR — DARKMULTIPLAYER", HighLogic.Skin.label);
            GUILayout.Label(dmp.Status, GUI.skin.box);
            if (!dmp.IsAvailable || !dmp.IsConnected)
            {
                GUILayout.Label("Connectez-vous à un serveur DMP pour utiliser les virements et alliances.");
                return;
            }

            IList<string> players = dmp.Players;
            List<string> recipients = players.Where(player => player != dmp.LocalPlayer).ToList();
            GUILayout.Label("Joueur local : " + dmp.LocalPlayer);
            GUILayout.Label("Joueurs connectés : " + players.Count);
            GUILayout.Space(5f);
            GUILayout.Label("VIREMENT", HighLogic.Skin.label);
            if (recipients.Count > 0)
            {
                selectedDmpPlayer = Mathf.Clamp(selectedDmpPlayer, 0, recipients.Count - 1);
                selectedDmpPlayer = GUILayout.SelectionGrid(selectedDmpPlayer, recipients.ToArray(), 1, GUILayout.Height(Mathf.Min(90f, recipients.Count * 25f)));
                transferAmount = GUILayout.TextField(transferAmount);
                double amount;
                bool validAmount = double.TryParse(transferAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out amount) && amount > 0d;
                GUILayout.BeginHorizontal();
                GUI.enabled = validAmount;
                if (GUILayout.Button("ENVOYER FUNDS")) dmp.TransferFunds(recipients[selectedDmpPlayer], amount);
                if (GUILayout.Button("ENVOYER SCIENCE")) dmp.TransferScience(recipients[selectedDmpPlayer], amount);
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }
            else GUILayout.Label("Aucun autre joueur connecté.");

            GUILayout.Space(8f);
            GUILayout.Label("ALLIANCE ÉCONOMIQUE (5 JOUEURS MAXIMUM)", HighLogic.Skin.label);
            if (data.AllianceMembers.Count == 0)
            {
                allianceNameInput = GUILayout.TextField(allianceNameInput);
                if (GUILayout.Button("CRÉER L'ALLIANCE"))
                    dmp.CreateAlliance(data, allianceNameInput);
                if (!string.IsNullOrEmpty(data.PendingAllianceName))
                {
                    GUILayout.Label("Invitation : " + data.PendingAllianceName + " — par " + data.PendingAllianceFrom);
                    if (GUILayout.Button("ACCEPTER L'INVITATION"))
                        dmp.AcceptAllianceInvite(data, data.PendingAllianceOwner, data.PendingAllianceName);
                }
            }
            else
            {
                GUILayout.Label(data.AllianceName + "  |  " + data.AllianceMembers.Count + "/5 membres", HighLogic.Skin.label);
                foreach (string member in data.AllianceMembers) GUILayout.Label("• " + member);
                GUILayout.Label("Trésorerie : " + data.AllianceFunds.ToString("N0") + " Funds");
                GUILayout.Label("Réserve scientifique : " + data.AllianceScience.ToString("N1") + " Science");
                if (recipients.Count > 0 && data.AllianceMembers.Count < 5)
                {
                    selectedDmpPlayer = Mathf.Clamp(selectedDmpPlayer, 0, recipients.Count - 1);
                    if (GUILayout.Button("INVITER " + recipients[selectedDmpPlayer]))
                        dmp.InviteToAlliance(data, recipients[selectedDmpPlayer]);
                }
                transferAmount = GUILayout.TextField(transferAmount);
                double poolAmount;
                bool validPoolAmount = double.TryParse(transferAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out poolAmount) && poolAmount > 0d;
                GUI.enabled = validPoolAmount;
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("DÉPOSER FUNDS")) dmp.DepositAllianceFunds(data, poolAmount);
                if (GUILayout.Button("RETIRER FUNDS")) dmp.WithdrawAllianceFunds(data, poolAmount);
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("DÉPOSER SCIENCE")) dmp.DepositAllianceScience(data, poolAmount);
                if (GUILayout.Button("RETIRER SCIENCE")) dmp.WithdrawAllianceScience(data, poolAmount);
                GUILayout.EndHorizontal();
                GUI.enabled = true;
                if (GUILayout.Button("QUITTER L'ALLIANCE"))
                    dmp.LeaveAlliance(data);
                GUILayout.Label("En quittant, la moitié de chaque réserve revient au joueur sortant ; l'autre moitié reste à l'alliance.");
            }
        }

        private void DrawResearch(KSESaveData data)
        {
            GUILayout.Label("Technologies de départ", HighLogic.Skin.label);
            string[] techIds =
            {
                "start", "basicRocketry", "engineering101", "generalRocketry",
                "stability", "survivability", "advRocketry", "generalConstruction",
                "flightControl", "basicScience", "aerodynamicSystems"
            };

            foreach (string techId in techIds)
            {
                RDTech.State state = ResearchAndDevelopment.GetTechnologyState(techId);
                GUILayout.BeginHorizontal(GUI.skin.box);
                GUILayout.Label(GetTechnologyDisplayName(techId));
                GUILayout.FlexibleSpace();
                GUILayout.Label(state.ToString().ToUpperInvariant());
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(8f);
            if (GUILayout.Button("RETRY STARTER TECHNOLOGY GRANT", GUILayout.Height(30f)))
            {
                bool success = KSECareerSetupService.TryUnlockStarterTechnology(data);
                statusMessage = success
                    ? "All KSE starter technologies are available."
                    : "R&D is not ready yet. KSE will retry automatically.";
            }
        }

        private static string GetTechnologyDisplayName(string techId)
        {
            switch (techId)
            {
                case "start": return "Start";
                case "basicRocketry": return "Basic Rocketry";
                case "engineering101": return "Engineering 101";
                case "generalRocketry": return "General Rocketry";
                case "stability": return "Stability";
                case "survivability": return "Survivability";
                case "advRocketry": return "Advanced Rocketry";
                case "generalConstruction": return "General Construction";
                case "flightControl": return "Flight Control";
                case "basicScience": return "Basic Science";
                case "aerodynamicSystems": return "Aerodynamic Systems (coiffe 1,25 m)";
                default: return techId;
            }
        }

        private void DrawMarket(KSESaveData data)
        {
            GUILayout.Label("MISSION CONTROL MARKET", HighLogic.Skin.label);
            GUILayout.Label("Commercial orders generated by K.S.E. customers. Native contracts continue to appear in stock Mission Control.");

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(360f));

            foreach (MarketContractRecord contract in data.MarketContracts)
            {
                CompanyRecord company = data.Companies.FirstOrDefault(c => c.Id == contract.CompanyId);

                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.BeginHorizontal();
                GUILayout.Label(contract.Title, HighLogic.Skin.label);
                GUILayout.FlexibleSpace();
                GUILayout.Label(contract.Status.ToString().ToUpperInvariant());
                GUILayout.EndHorizontal();

                GUILayout.Label(
                    (company == null ? "Independent client" : company.Name) +
                    "  |  " + contract.Category);
                GUILayout.Label(contract.Description);

                GUILayout.BeginHorizontal();
                GUILayout.Label("Advance: " + contract.Advance.ToString("N0") +
                    "   Completion: " + contract.Reward.ToString("N0"));
                GUILayout.FlexibleSpace();

                if (contract.Status == MarketContractStatus.Offered &&
                    GUILayout.Button("ACCEPT", GUILayout.Width(90f)))
                {
                    bool accepted = MarketService.Accept(data, contract.Id, Planetarium.GetUniversalTime());
                    statusMessage = accepted
                        ? "Order accepted in the K.S.E. market ledger."
                        : "This order could not be accepted.";
                }

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }

            DrawContractCraftAssignment(data);

            GUILayout.EndScrollView();
        }

        private void DrawContractCraftAssignment(KSESaveData data)
        {
            GUILayout.Space(10f);
            GUILayout.Label("CONTRACT VEHICLE ASSIGNMENT", HighLogic.Skin.label);
            GUILayout.Label("Sélectionnez un plan sauvegardé dans le VAB pour chaque contrat K.S.E. accepté.");

            ContractSystem system = ContractSystem.Instance;
            if (system == null || system.Contracts == null)
            {
                GUILayout.Label("Le système de contrats KSP n'est pas encore disponible.");
                return;
            }

            List<CraftDesign> craft = CraftAssignmentService.GetSavedVabCraft();
            if (craft.Count == 0)
            {
                GUILayout.Label("Aucun plan .craft trouvé dans Ships/VAB de cette carrière.");
                return;
            }

            List<Contract> active = system.Contracts
                .Where(item => item != null &&
                    item.ContractState == Contract.State.Active &&
                    item.GetType().Namespace == "KSE.Contracts")
                .ToList();

            if (active.Count == 0)
            {
                GUILayout.Label("Acceptez d'abord un contrat K.S.E. dans le centre de contrôle.");
                return;
            }

            foreach (Contract contract in active)
            {
                string key = contract.ContractGuid.ToString();
                CraftAssignmentRecord assigned = data.CraftAssignments
                    .FirstOrDefault(item => item.ContractGuid == key);

                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(contract.Title, HighLogic.Skin.label);
                GUILayout.Label(assigned == null
                    ? "Aucune fusée assignée."
                    : "Plan assigné : " + assigned.CraftName);

                int selected;
                if (!craftSelections.TryGetValue(key, out selected))
                    selected = 0;
                selected = Mathf.Clamp(selected, 0, craft.Count - 1);
                string[] craftNames = craft.Select(item => item.Name).ToArray();
                selected = GUILayout.SelectionGrid(selected, craftNames, 1, GUILayout.Height(Mathf.Min(100f, craft.Count * 24f)));
                craftSelections[key] = selected;

                string validation = CraftAssignmentService.ValidateForContract(contract, craft[selected]);
                GUILayout.Label(
                    "Antenne : " + (craft[selected].MaximumAntennaPower / 1000000f).ToString("0.##") + " M" +
                    " | Panneau : " + (craft[selected].HasSolarPanel ? "oui" : "non") +
                    " | Batterie : " + craft[selected].ElectricChargeCapacity.ToString("0") + " EC");
                GUILayout.Label(
                    "Science : " + (craft[selected].HasScienceInstrument ? "oui" : "non") +
                    " | Moteur : " + (craft[selected].HasEngine ? "oui" : "non") +
                    " | Pied : " + (craft[selected].HasLandingLeg ? "oui" : "non"));

                if (!string.IsNullOrEmpty(validation))
                    GUILayout.Label("À CORRIGER : " + validation);
                else
                    GUILayout.Label("Contrôle matériel K.S.E. : conforme");

                GUI.enabled = string.IsNullOrEmpty(validation);
                if (GUILayout.Button(assigned == null ? "ASSIGNER CETTE FUSÉE" : "REMPLACER LA FUSÉE"))
                {
                    if (assigned == null)
                    {
                        assigned = new CraftAssignmentRecord();
                        assigned.ContractGuid = key;
                        data.CraftAssignments.Add(assigned);
                    }

                    assigned.ContractTitle = contract.Title;
                    assigned.CraftName = craft[selected].Name;
                    assigned.CraftFile = Path.GetFileName(craft[selected].FilePath);
                    assigned.AssignedAtUniversalTime = Planetarium.GetUniversalTime();
                    statusMessage = "Plan " + assigned.CraftName + " assigné à : " + contract.Title;
                }
                GUI.enabled = true;
                GUILayout.EndVertical();
            }
        }

        private void DrawServices(KSESaveData data)
        {
            GUILayout.Label("COMMERCIAL SERVICES", HighLogic.Skin.label);
            GUILayout.Label(
                "Choisissez les services que votre entreprise commercialise, puis fixez votre tarif mensuel. " +
                "Les revenus sont comptabilisés dans le ledger K.S.E. selon vos satellites opérationnels.");

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(390f));

            foreach (CommercialServiceRecord service in data.Services)
            {
                GUILayout.BeginVertical(GUI.skin.box);

                GUILayout.BeginHorizontal();
                GUILayout.Label(service.Name, HighLogic.Skin.label);
                GUILayout.FlexibleSpace();
                GUILayout.Label(service.Marketed ? "MARKETED" : "NOT MARKETED");
                GUILayout.EndHorizontal();

                GUILayout.Label(service.Category);
                GUILayout.Label(service.Description);

                GUILayout.BeginHorizontal();
                GUILayout.Label("Tarif / mois", GUILayout.Width(100f));
                string priceText = service.PricePerMonth.ToString("0");
                string editedPrice = GUILayout.TextField(priceText, GUILayout.Width(110f));

                double parsedPrice;
                if (double.TryParse(editedPrice, out parsedPrice))
                    service.PricePerMonth = Math.Max(0d, parsedPrice);

                GUILayout.Label("Funds / satellite actif");
                GUILayout.FlexibleSpace();

                if (GUILayout.Button(service.Marketed ? "RETIRER DU MARCHÉ" : "PROPOSER LE SERVICE",
                    GUILayout.Width(150f)))
                {
                    MarketService.SetMarketing(data, service.Id, !service.Marketed, service.PricePerMonth);
                    statusMessage = service.Marketed
                        ? service.Name + " est maintenant proposé aux clients."
                        : service.Name + " a été retiré du catalogue.";
                }

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }

            GUILayout.EndScrollView();

            GUILayout.BeginHorizontal(GUI.skin.box);
            GUILayout.Label("Ledger K.S.E. : " + MarketService.GetLedgerBalance(data).ToString("N0") + " Funds");
            GUILayout.FlexibleSpace();
            GUILayout.Label("Les contrats natifs restent payés par le système KSP.");
            GUILayout.EndHorizontal();
        }

        private void DrawFleet(KSESaveData data)
        {
            GUILayout.Label("COMMERCIAL FLEET", HighLogic.Skin.label);
            GUILayout.Label("Enregistrez et suivez les véhicules qui servent vos offres commerciales.");

            if (HighLogic.LoadedScene == GameScenes.TRACKSTATION)
                DrawTrackingStationFleet(data);
            else
                DrawFlightRegistration(data);
        }

        private void DrawFlightRegistration(KSESaveData data)
        {
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("REGISTER ACTIVE VESSEL", HighLogic.Skin.label);
            satelliteName = GUILayout.TextField(satelliteName);
            selectedRole = (SatelliteRole)GUILayout.SelectionGrid(
                (int)selectedRole,
                Enum.GetNames(typeof(SatelliteRole)),
                3);

            GUI.enabled = HighLogic.LoadedSceneIsFlight && FlightGlobals.ActiveVessel != null;
            if (GUILayout.Button("REGISTER ACTIVE VESSEL"))
                RegisterActiveVessel(data);
            GUI.enabled = true;
            GUILayout.EndVertical();

            GUILayout.Space(6f);
            GUILayout.Label("Tracked spacecraft: " + data.Satellites.Count);
        }

        private void DrawTrackingStationFleet(KSESaveData data)
        {
            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(400f));

            if (data.Satellites.Count == 0)
                GUILayout.Label("No spacecraft registered yet.");

            foreach (SatelliteRecord record in data.Satellites)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.BeginHorizontal();
                GUILayout.Label(record.VesselName, HighLogic.Skin.label);
                GUILayout.FlexibleSpace();
                GUILayout.Label(record.Role.ToString().ToUpperInvariant());
                GUILayout.EndHorizontal();

                GUILayout.Label(record.LastKnownBody + " — " + record.LastKnownSituation);
                GUILayout.Label(
                    "Altitude " + record.LastKnownAltitude.ToString("N0") +
                    " m | Ap " + record.LastKnownApoapsis.ToString("N0") +
                    " m | Pe " + record.LastKnownPeriapsis.ToString("N0") + " m");

                record.Role = (SatelliteRole)GUILayout.SelectionGrid(
                    (int)record.Role,
                    new string[] { "Comms", "Relay", "Observation", "Weather", "Navigation", "Science", "Unknown" },
                    4,
                    GUILayout.Height(42f));

                GUILayout.EndVertical();
            }

            GUILayout.EndScrollView();
        }

        private void DrawCompanies(KSESaveData data)
        {
            GUILayout.Label("CUSTOMERS & COMPETITORS", HighLogic.Skin.label);
            GUILayout.Label("Les entreprises ont leur propre secteur, budget et niveau de compétitivité.");

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(400f));

            foreach (CompanyRecord company in data.Companies)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.BeginHorizontal();
                GUILayout.Label(company.Name, HighLogic.Skin.label);
                GUILayout.FlexibleSpace();
                GUILayout.Label(company.Sector);
                GUILayout.EndHorizontal();

                GUILayout.Label("Budget client : " + company.Budget.ToString("N0") +
                    " Funds   |   Rating : " + company.Reputation.ToString("0.0"));
                GUILayout.EndVertical();
            }

            GUILayout.EndScrollView();
        }

        private void RegisterActiveVessel(KSESaveData data)
        {
            Vessel vessel = FlightGlobals.ActiveVessel;
            if (vessel == null)
            {
                statusMessage = "No active vessel is available.";
                return;
            }

            string vesselId = vessel.id.ToString();
            if (data.FindSatellite(vesselId) != null)
            {
                statusMessage = "This vessel is already registered.";
                return;
            }

            SatelliteRecord record = new SatelliteRecord();
            record.VesselId = vesselId;
            record.VesselName = string.IsNullOrEmpty(satelliteName) ? vessel.vesselName : satelliteName;
            record.Role = selectedRole;
            record.LastKnownBody = vessel.mainBody == null ? "Unknown" : vessel.mainBody.bodyName;
            record.LastKnownSituation = vessel.situation.ToString();
            record.LastKnownAltitude = vessel.altitude;
            record.LastKnownApoapsis = vessel.orbit == null ? 0d : vessel.orbit.ApA;
            record.LastKnownPeriapsis = vessel.orbit == null ? 0d : vessel.orbit.PeA;
            record.LastUpdateUniversalTime = Planetarium.GetUniversalTime();

            CompanyRecord firstCompany = data.Companies.FirstOrDefault();
            record.CompanyId = firstCompany == null ? string.Empty : firstCompany.Id;
            data.Satellites.Add(record);
            satelliteName = string.Empty;
            statusMessage = "Registered " + record.VesselName + " as " + record.Role + ".";
        }
    }
}