using Domain.Models;
using System.Globalization;

namespace Domain.Tests
{
    internal static class AttackDescriptions
    {
        public static string Describe(Attack attack)
        {
            string where = attack switch
            {
                SpearAttack spear => spear.Placement.ToString(),
                SpearRowAttack row => $"row {row.TargetRow} {row.Direction}",
                SpearColumnAttack column => $"column {column.TargetColumn} {column.Direction}",
                HammerAttack hammer => $"hammer {hammer.Middle} {hammer.Direction}",
                null => "none",
                _ => attack.GetType().Name
            };
            return attack == null
                ? where
                : $"{where} lasting {attack.Stages.TotalDuration.ToString("F4", CultureInfo.InvariantCulture)}";
        }
    }
}
