
namespace GradeX.Application.Common.Helpers
{
    public static class ExperienceHelper
    {
        public static double CalculateExperienceYears(IEnumerable<Experaince> experiences)
        {
            var periods = experiences
                .Where(e => !e.IsDeleted)
                .Select(e => new
                {
                    Start = e.StartDate.Date,
                    End = (e.EndDate ?? DateTime.UtcNow).Date
                })
                .OrderBy(e => e.Start)
                .ToList();

            if (!periods.Any())
                return 0;

            var totalDays = 0;
            var currentStart = periods[0].Start;
            var currentEnd = periods[0].End;

            for (int i = 1; i < periods.Count; i++)
            {
                var next = periods[i];

                // لو في تداخل أو مفيش فجوة
                if (next.Start <= currentEnd)
                {
                    currentEnd = next.End > currentEnd ? next.End : currentEnd;
                }
                else
                {
                    totalDays += (currentEnd - currentStart).Days;
                    currentStart = next.Start;
                    currentEnd = next.End;
                }
            }

            totalDays += (currentEnd - currentStart).Days;

            return Math.Round(totalDays / 365.25, 2);
        }
    }

}
