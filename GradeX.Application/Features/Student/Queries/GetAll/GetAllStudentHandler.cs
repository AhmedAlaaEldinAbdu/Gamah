
namespace GradeX.Application.Features.Students.Queries.GetAll
{
    public class GetAllStudentHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer,
        ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetAllStudentsQuery, ResponseResult<GetAllStudentDto>>
    {
        public async Task<ResponseResult<GetAllStudentDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var items = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                       .GetAllAsTracking(x =>

        // ✅ فلتر Grade
        (!request.GradeId.HasValue || x.GradeId == request.GradeId)

        // ✅ فلتر Classroom
        && (!request.ClassroomId.HasValue || x.ClassroomId == request.ClassroomId.Value)

        && ( x.SchoolBrancheId == request.SchoolBrancheId)


        // ✅ فلتر CreatedBy
        && (!request.Createby.HasValue || x.CreatedById == request.Createby.Value)

        // ✅ فلتر التاريخ
        && (!request.Date.HasValue || x.Created.Date == request.Date.Value.Date)

        // ✅ فلتر الاسم
        && (string.IsNullOrWhiteSpace(request.StudentName)
            || x.FirstName.Contains(request.StudentName)
            || x.SecondName.Contains(request.StudentName)
            || x.ThirdName.Contains(request.StudentName)
            || x.FourthName.Contains(request.StudentName)
        ), request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new StudentDto
                      {
                          Id = x.Id,
                          FirstName= x.FirstName,
                          SecondName=x.SecondName,
                          ThirdName= x.ThirdName,
                          FourthName= x.FourthName,
                          ClassName= lang.Localize(x.Classroom.Name ?? "", x.Classroom.NameEn ?? ""),
                          LKCountryId = x.LKCountryId,
                          lKCountries=lang.Localize(x.lKCountries.ArabicName ?? "", x.lKCountries.EnglishName ?? ""),
                          DateOfBirth= x.DateOfBirth,
                          HasDisability= x.HasDisability,
                          DisabilityType=x.DisabilityType,
                          SchoolBrancheId= x.SchoolBrancheId,
                          SchoolBranches = $"{lang.Localize(x.SchoolBranches.School.NameAr ?? "", x.SchoolBranches.School.NameEn ?? "")} - {x.SchoolBranches.City}",
                          EmergencyCountryCode =x.EmergencyCountryCode,
                          EmergencyNumber=x.EmergencyNumber,
                          Grade=lang.Localize(x.Grade.NameAr ?? "", x.Grade.NameEn ?? ""),
                          GradeId=x.GradeId,
                          MotherCountryCode=x.MotherCountryCode,
                          MotherNumber=x.MotherNumber,
                          ParentId=x.ParentId,
                          ProfilePicture=x.ProfilePicture,
                          IsAssignToClassroom = x.ClassroomId.HasValue && x.ClassroomId != Guid.Empty,

                          ParentNationalId = x.ParentNationalId,
                          HasAnotherNationality= x.HasAnotherNationality,
                          NationalityId=x.NationalityId,
                          StudentNationalId=x.StudentNationalId,
                          Nationality=lang.Localize(x.Nationality.ArabicName ?? "", x.Nationality.EnglishName ?? "")
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllStudentDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllStudentDto
            {
                StudentDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllStudentDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}