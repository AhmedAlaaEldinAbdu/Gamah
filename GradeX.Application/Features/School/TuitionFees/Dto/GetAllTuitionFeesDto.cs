

namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class GetAllTuitionFeesDto : PaginationResultDto
    {
       public List<TuitionFeesDto> TuitionFees { get; set; } = new List<TuitionFeesDto>();
    }
}
