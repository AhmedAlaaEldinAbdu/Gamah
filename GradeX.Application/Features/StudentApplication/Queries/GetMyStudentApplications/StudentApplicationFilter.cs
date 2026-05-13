

namespace GradeX.Application.Features.StudentApplications.Queries.GetMyStudentApplications
{
    public static class StudentApplicationFilter
    {
        public static IQueryable<Domain.Entities.Students.StudentApplication> FilterByDate(
            this IQueryable<Domain.Entities.Students.StudentApplication> query,
            DateFilterType? filterType,
            DateTime? customDate)
        {
            if (!filterType.HasValue)
                return query;

            var today = DateTime.UtcNow.Date;

            switch (filterType.Value)
            {
                case DateFilterType.Today:

                    query = query.Where(x =>
                        x.Created.Date == today);

                    break;

                case DateFilterType.ThisWeek:

                    var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                    var endOfWeek = startOfWeek.AddDays(7);

                    query = query.Where(x =>
                        x.Created.Date >= startOfWeek &&
                        x.Created.Date < endOfWeek);

                    break;

                case DateFilterType.ThisMonth:

                    query = query.Where(x =>
                        x.Created.Month == today.Month &&
                        x.Created.Year == today.Year);

                    break;

                case DateFilterType.SpecificDate:

                    if (customDate.HasValue)
                    {
                        var date = customDate.Value.Date;

                        query = query.Where(x =>
                            x.Created.Date == date);
                    }

                    break;
            }

            return query;
        }
    }
}
