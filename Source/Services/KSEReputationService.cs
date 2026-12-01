using System;
using System.Linq;
using KSE.Data;

namespace KSE.Services
{
    /// <summary>
    /// Basic competitor pressure and player commercial standing.
    /// This score is separate from KSP's stock reputation currency.
    /// </summary>
    public static class KSEReputationService
    {
        private const double KerbinDaySeconds = 21600d;
        private const int CompetitionPeriodDays = 30;

        public static void Tick(KSESaveData data, double universalTime)
        {
            if (data == null || data.Companies.Count == 0) return;
            int currentDay = Math.Max(0, (int)(universalTime / KerbinDaySeconds));

            if (data.LastCompetitionDay < 0)
            {
                data.LastCompetitionDay = currentDay;
                return;
            }

            int elapsedPeriods = (currentDay - data.LastCompetitionDay) / CompetitionPeriodDays;
            if (elapsedPeriods <= 0) return;

            int periodsToProcess = Math.Min(elapsedPeriods, 24);
            for (int i = 0; i < periodsToProcess; i++)
            {
                int period = data.LastCompetitionDay / CompetitionPeriodDays;
                CompanyRecord competitor = data.Companies
                    .OrderByDescending(c => c.Reputation + c.Budget / 1000000d)
                    .ThenBy(c => c.Id)
                    .ElementAt(period % data.Companies.Count);

                competitor.Reputation = Clamp(competitor.Reputation + 0.65d, 0d, 100d);
                if (competitor.Reputation >= data.PlayerReputation + 5d)
                    data.PlayerReputation = Clamp(data.PlayerReputation - 0.2d, 0d, 100d);

                data.LastCompetitionDay += CompetitionPeriodDays;
            }

            if (elapsedPeriods > periodsToProcess)
                data.LastCompetitionDay = currentDay - currentDay % CompetitionPeriodDays;
        }

        public static void RecordContractResult(
            KSESaveData data, string companyName, bool completed, double universalTime)
        {
            if (data == null) return;
            data.PlayerReputation = Clamp(data.PlayerReputation + (completed ? 2d : -3d), 0d, 100d);

            CompanyRecord customer = data.Companies.FirstOrDefault(c => c.Name == companyName);
            if (customer != null)
                customer.Reputation = Clamp(customer.Reputation + (completed ? 1d : -1.5d), 0d, 100d);

            data.Transactions.Add(new FinancialTransactionRecord(
                (completed ? "K.S.E. contract completed: " : "K.S.E. contract failed: ") + companyName,
                companyName, TransactionType.Other, 0d, universalTime));
        }

        private static double Clamp(double value, double minimum, double maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }
    }
}