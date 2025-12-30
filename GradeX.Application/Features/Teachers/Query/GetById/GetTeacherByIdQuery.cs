using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdQuery : IRequest<ResponseResult<GetTeacherByIdDto>>
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = "ar";
    }
}
