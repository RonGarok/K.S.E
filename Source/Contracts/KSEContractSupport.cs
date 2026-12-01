using Contracts.Agents;
using KSE.Data;
using KSE.Services;

namespace KSE.Contracts
{
    internal static class KSEContractSupport
    {
        public static Contracts.Agents.Agent FindAgent(string name)
        {
            if (AgentList.Instance == null) return null;
            return AgentList.Instance.GetAgent(name);
        }

        public static void RecordOutcome(string companyName, bool completed)
        {
            KSEScenario scenario = KSEScenario.Instance;
            if (scenario == null || scenario.Data == null) return;
            KSEReputationService.RecordContractResult(
                scenario.Data, companyName, completed, Planetarium.GetUniversalTime());
        }
    }
}