using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Education.Grade.Queries.GetAllGreadeBySchoolId;

namespace GradeX.Application.Features.Education.Grade.Queries.GetGradeById
{
    public class GetAllTeacherGreadeQuery : IRequest<TeacherResponseResult<GetAllGreadeBySchoolIdDto>>
    {
    }

    public class GetAllTeacherGreadeHandler(IUnitOfWork unitOfWork, ICurrentLanguage currentLanguage, ICurrentUser currentUser,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllTeacherGreadeQuery, TeacherResponseResult<GetAllGreadeBySchoolIdDto>>
    {
        public async Task<TeacherResponseResult<GetAllGreadeBySchoolIdDto>> Handle(GetAllTeacherGreadeQuery request, CancellationToken cancellationToken)
        {
            var lang = currentLanguage.Language;
            var UserId = currentUser.Id.ToString();
            var grade = unitOfWork.Repository<TeacherAssignment>()
               .GetAllAsTracking(x => x.Teacher.UserId == UserId)
            .Select(x => new TeacherGreadeDto
            {
                Id = x.GradeId,
                Name = lang.Localize(x.Grade.NameAr, x.Grade.NameEn),
                Classrooms = x.Classrooms.Select(c => new TeacherClassDto
                {
                    Id = c.ClassroomId,
                    Name = lang.Localize(c.Classroom.Name, c.Classroom.NameEn),
                    Students = c.Classroom.Students.Select(s => new StudentmessgeDto
                    {
                        Id = s.Id,
                        Name = s.FirstName + " " + s.SecondName + " " + s.ThirdName + " " + s.FourthName,
                    }).ToList(),

                }).ToList(),



            }).ToList();
            if (!grade.Any())
                throw new NotFoundException(_localizer["NOT_FOUND"]);
            var response = new GetAllGreadeBySchoolIdDto
            {
                Grades = grade
            };



            return TeacherResponseResult<GetAllGreadeBySchoolIdDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULY"]);

        }
    }
}
