using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdQuery : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public string UserId { get; set; }
        public string Language { get; set; } = "ar";
    }
}
