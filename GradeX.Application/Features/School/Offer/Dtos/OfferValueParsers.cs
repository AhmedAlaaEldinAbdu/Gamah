using System.Globalization;

namespace GradeX.Application.Offers
{
    internal static class OfferValueParsers
    {
        public static HashSet<Guid> ParseGuidList(string value)
        {
            var set = new HashSet<Guid>();
            foreach (var item in value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                if (Guid.TryParse(item, out var g)) set.Add(g);
            return set;
        }

        public static bool TryParseDecimalRange(string value, out decimal min, out decimal max)
        {
            min = max = 0m;
            var parts = value.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length != 2) return false;

            if (!decimal.TryParse(parts[0], NumberStyles.Any, CultureInfo.InvariantCulture, out min)) return false;
            if (!decimal.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out max)) return false;

            return true;
        }

        public static bool TryParseIntRange(string value, out int min, out int max)
        {
            min = max = 0;
            var parts = value.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length != 2) return false;

            if (!int.TryParse(parts[0], out min)) return false;
            if (!int.TryParse(parts[1], out max)) return false;

            return true;
        }
    }
}
