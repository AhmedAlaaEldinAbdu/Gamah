
namespace GradeX.Application.Features.Students.Queries.GetById
{
    public class GetStudentByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetStudentByIdQuery, ResponseResult<StudentDto>>
    {


        public async Task<ResponseResult<StudentDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";

            try
            {
                var entity = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new StudentDto
                            {
                                Id = x.Id,
                                FirstName = x.FirstName,
                                SecondName = x.SecondName,
                                ThirdName = x.ThirdName,
                                FourthName = x.FourthName,
                                IdentityType = x.IdentityType,
                                ClassName = lang == "en" ? x.Classroom.NameEn : x.Classroom.Name,
                                LKCountryId = x.LKCountryId,
                                lKCountries = lang == "en" ? x.lKCountries.EnglishName : x.lKCountries.ArabicName,
                                DateOfBirth = x.DateOfBirth,
                                HasDisability = x.HasDisability,
                                DisabilityType = x.DisabilityType,
                                SchoolBrancheId = x.SchoolBrancheId,
                                SchoolBranches = lang == "en" ? x.SchoolBranches.School.NameEn : x.SchoolBranches.School.NameAr,
                                EmergencyCountryCode = x.EmergencyCountryCode,
                                EmergencyNumber = x.EmergencyNumber,
                                Grade = lang == "en" ? x.Grade.NameEn : x.Grade.NameAr,
                                GradeId = x.GradeId,
                                MotherCountryCode = x.MotherCountryCode,
                                MotherNumber = x.MotherNumber,
                                ParentId = x.ParentId,
                                ProfilePicture = x.ProfilePicture,
                                ParentNationalId = x.ParentNationalId,
                                HasAnotherNationality = x.HasAnotherNationality,
                                NationalityId = x.NationalityId,
                                IsAssignToClassroom = x.ClassroomId.HasValue && x.ClassroomId != Guid.Empty,
                                StudentNationalId = x.StudentNationalId,
                                Nationality = lang == "en" ? x.Nationality.EnglishName : x.Nationality.ArabicName
                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<StudentDto>.Error("NOT_FOUND");


                return ResponseResult<StudentDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}