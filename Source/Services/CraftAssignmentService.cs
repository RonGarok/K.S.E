using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Contracts;

namespace KSE.Services
{
    public sealed class CraftDesign
    {
        public string Name;
        public string FilePath;
        public float MaximumAntennaPower;
        public float ElectricChargeCapacity;
        public bool HasSolarPanel;
        public bool HasScienceInstrument;
        public bool HasEngine;
        public bool HasLandingLeg;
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

                        foreach (ConfigNode resource in part.GetNodes("RESOURCE"))
                        {
                            if (string.Equals(resource.GetValue("name"), "ElectricCharge", StringComparison.OrdinalIgnoreCase))
                            {
                                float capacity;
                                if (TryReadFloat(resource.GetValue("maxAmount"), out capacity))
                                    design.ElectricChargeCapacity += Math.Max(0f, capacity);
                            }
                        }

                        foreach (ConfigNode module in part.GetNodes("MODULE"))
                        {
                            string moduleName = module.GetValue("name");
                            if (string.IsNullOrEmpty(moduleName)) continue;
                            design.Modules.Add(moduleName);

                            if (moduleName.IndexOf("ModuleDataTransmitter", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                float power;
                                if (TryReadFloat(module.GetValue("antennaPower"), out power))
                                    design.MaximumAntennaPower = Math.Max(design.MaximumAntennaPower, power);
                            }

                            if (moduleName.IndexOf("ModuleDeployableSolarPanel", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                moduleName.IndexOf("ModuleCurvedSolarPanel", StringComparison.OrdinalIgnoreCase) >= 0)
                                design.HasSolarPanel = true;

                            if (moduleName.IndexOf("ModuleScienceExperiment", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                moduleName.IndexOf("ModuleScienceLab", StringComparison.OrdinalIgnoreCase) >= 0)
                                design.HasScienceInstrument = true;

                            if (moduleName.IndexOf("ModuleEngines", StringComparison.OrdinalIgnoreCase) >= 0)
                                design.HasEngine = true;

                            if (moduleName.IndexOf("ModuleLandingLeg", StringComparison.OrdinalIgnoreCase) >= 0)
                                design.HasLandingLeg = true;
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
            List<string> missing = new List<string>();
            bool isRelay = type.IndexOf("Relay", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isComms = type.IndexOf("Launch", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isObservation = type.IndexOf("Observation", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isResearch = type.IndexOf("Research", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isLanding = type.IndexOf("Landing", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isExploration = type.IndexOf("Exploration", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isRelay || isComms || isObservation || isResearch)
            {
                // Small stock-style antennas are preferred for low-cost LEO payloads.
                if (craft.MaximumAntennaPower < 100000f)
                    missing.Add("petite antenne déployable (puissance ≥ 100 k)");
                else if (craft.MaximumAntennaPower > 5000000f)
                    missing.Add("antenne trop puissante : choisir un modèle compact (≤ 5 M)");

                if (!craft.HasSolarPanel)
                    missing.Add("panneau solaire déployable");
                if (craft.ElectricChargeCapacity < 50f)
                    missing.Add("batterie (capacité totale ≥ 50 EC)");
            }

            if (isObservation || isResearch)
            {
                if (!craft.HasScienceInstrument)
                    missing.Add("instrument scientifique");
            }

            if (isRelay || isComms)
            {
                if (!craft.Modules.Any(m => m.IndexOf("ModuleDataTransmitter", StringComparison.OrdinalIgnoreCase) >= 0))
                    missing.Add("module de transmission");
            }

            if (isLanding || isExploration)
            {
                if (!craft.HasEngine)
                    missing.Add("moteur");
                if (isLanding && !craft.HasLandingLeg)
                    missing.Add("pied d'atterrissage");
            }

            if (missing.Count == 0)
                return null;

            return "Équipement manquant ou inadapté : " + string.Join(", ", missing.ToArray()) + ".";
        }

        private static bool TryReadFloat(string value, out float result)
        {
            return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }
    }
}