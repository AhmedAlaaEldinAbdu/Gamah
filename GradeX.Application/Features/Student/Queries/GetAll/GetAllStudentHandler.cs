
namespace GradeX.Application.Features.Students.Queries.GetAll
{
    public class GetAllStudentHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllStudentsQuery, ResponseResult<GetAllStudentDto>>
    {
        public async Task<ResponseResult<GetAllStudentDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = request.Language?.ToLower() ?? "ar";

            var items = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                       .GetAllAsTracking(x =>

        // ✅ فلتر Grade
        (!request.GradeId.HasValue || x.GradeId == request.GradeId)

        // ✅ فلتر Classroom
        && (!request.ClassroomId.HasValue || x.ClassroomId == request.ClassroomId.Value)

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
                          ClassName= lang == "en" ? x.Classroom.NameEn : x.Classroom.Name,
                          LKCountryId = x.LKCountryId,
                          lKCountries=lang=="en"?x.lKCountries.EnglishName:x.lKCountries.ArabicName,
                          DateOfBirth= x.DateOfBirth,
                          HasDisability= x.HasDisability,
                          DisabilityType=x.DisabilityType,
                          SchoolBrancheId= x.SchoolBrancheId,
                          SchoolBranches = $"{(lang == "en" ? x.SchoolBranches.School.NameEn : x.SchoolBranches.School.NameAr)} - {x.SchoolBranches.City}",
                          EmergencyCountryCode =x.EmergencyCountryCode,
                          EmergencyNumber=x.EmergencyNumber,
                          Grade=lang=="en"?x.Grade.NameEn: x.Grade.NameAr,
                          GradeId=x.GradeId,
                          MotherCountryCode=x.MotherCountryCode,
                          MotherNumber=x.MotherNumber,
                          ParentId=x.ParentId,
                          ProfilePicture=x.ProfilePicture,
                          ParentNationalId=x.ParentNationalId,
                          HasAnotherNationality= x.HasAnotherNationality,
                          NationalityId=x.NationalityId,
                          StudentNationalId=x.StudentNationalId,
                          Nationality=lang=="en" ?x.Nationality.EnglishName:x.Nationality.ArabicName
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllStudentDto>.Error("NOT_FOUND");


            var response = new GetAllStudentDto
            {
                StudentDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllStudentDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}