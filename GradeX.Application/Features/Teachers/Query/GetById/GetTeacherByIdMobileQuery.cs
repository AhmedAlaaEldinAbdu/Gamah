using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdMobileQuery : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public Guid? TeacherId { get; set; }

        public GetTeacherByIdMobileQuery(Guid teacherId)
        {
            TeacherId = teacherId;
        }
        public GetTeacherByIdMobileQuery()
        {
        }
    }
}
