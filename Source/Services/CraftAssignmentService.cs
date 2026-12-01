using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Contracts;

namespace KSE.Services
{
    public sealed class CraftDesign
    {
        public string Name;
        public string FilePath;
        public readonly HashSet<string> Parts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public readonly HashSet<string> Modules = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    }

    public static class CraftAssignmentService
    {
        public static List<CraftDesign> GetSavedVabCraft()
        {
            List<CraftDesign> result = new List<CraftDesign>();
            if (HighLogic.CurrentGame == null || string.IsNullOrEmpty(HighLogic.SaveFolder))
                return result;

            string directory = Path.Combine(
                KSPUtil.ApplicationRootPath,
                "saves",
                HighLogic.SaveFolder,
                "Ships",
                "VAB");

            if (!Directory.Exists(directory))
                return result;

            foreach (string file in Directory.GetFiles(directory, "*.craft"))
            {
                try
                {
                    ConfigNode root = ConfigNode.Load(file);
                    if (root == null) continue;

                    CraftDesign design = new CraftDesign();
                    design.FilePath = file;
                    design.Name = root.GetValue("ship") ?? Path.GetFileNameWithoutExtension(file);

                    foreach (ConfigNode part in root.GetNodes("PART"))
                    {
                        string partName = part.GetValue("part");
                        if (string.IsNullOrEmpty(partName))
                            partName = part.GetValue("name");
                        if (!string.IsNullOrEmpty(partName))
                            design.Parts.Add(partName);

                        foreach (ConfigNode module in part.GetNodes("MODULE"))
                        {
                            string moduleName = module.GetValue("name");
                            if (!string.IsNullOrEmpty(moduleName))
                                design.Modules.Add(moduleName);
                        }
                    }

                    if (design.Parts.Count > 0)
                        result.Add(design);
                }
                catch (Exception)
                {
                    // Ignore incomplete or malformed craft files; the editor remains usable.
                }
            }

            return result.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public static string ValidateForContract(Contract contract, CraftDesign craft)
        {
            if (contract == null || craft == null)
                return "Contrat ou fusée invalide.";

            string type = contract.GetType().Name;
            bool hasTransmitter = craft.Modules.Any(m => m.IndexOf("ModuleDataTransmitter", StringComparison.OrdinalIgnoreCase) >= 0);
            bool hasScience = craft.Modules.Any(m =>
                m.IndexOf("ModuleScienceExperiment", StringComparison.OrdinalIgnoreCase) >= 0 ||
                m.IndexOf("ModuleScienceLab", StringComparison.OrdinalIgnoreCase) >= 0);
            bool hasEngine = craft.Modules.Any(m =>
                m.IndexOf("ModuleEngines", StringComparison.OrdinalIgnoreCase) >= 0);

            if (type.IndexOf("Relay", StringComparison.OrdinalIgnoreCase) >= 0 ||
                type.IndexOf("Launch", StringComparison.OrdinalIgnoreCase) >= 0)
                return hasTransmitter ? null : "Équipement requis manquant : antenne de transmission.";

            if (type.IndexOf("Observation", StringComparison.OrdinalIgnoreCase) >= 0 ||
                type.IndexOf("Research", StringComparison.OrdinalIgnoreCase) >= 0)
                return hasScience ? null : "Équipement requis manquant : instrument scientifique.";

            if (type.IndexOf("Exploration", StringComparison.OrdinalIgnoreCase) >= 0 ||
                type.IndexOf("Landing", StringComparison.OrdinalIgnoreCase) >= 0)
                return hasEngine ? null : "Équipement requis manquant : moteur.";

            return null;
        }
    }
}