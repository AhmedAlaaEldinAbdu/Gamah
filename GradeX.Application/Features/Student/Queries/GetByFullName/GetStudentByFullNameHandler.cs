

using GradeX.Application.Features.Student.Dtos;

namespace GradeX.Application.Features.Student.Queries.GetByFullName
{
    public class GetStudentByFullNameHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetStudentByFullNameQuery, ResponseResult<GetStudentByFullNameDto>>
    {
        public async Task<ResponseResult<GetStudentByFullNameDto>> Handle(GetStudentByFullNameQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var names = request.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                var query = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(x=> x.SchoolBrancheId == request.SchoolBrancheId) ;

                // Dynamic filtering
                if (names.Length > 0)
                    query = query.Where(x => x.FirstName.Contains(names[0]));

                if (names.Length > 1)
                    query = query.Where(x => x.SecondName.Contains(names[1]));

                if (names.Length > 2)
                    query = query.Where(x => x.ThirdName.Contains(names[2]));

                if (names.Length > 3)
                    query = query.Where(x => x.FourthName.Contains(names[3]));

                var entity = await query
                    .Select(x => new GetStudentByFullNameDto
                    {
                                Id = x.Id,
                                FirstName = x.FirstName,
                                SecondName = x.SecondName,
                                ThirdName = x.ThirdName,
                                FourthName = x.FourthName,
                                ClassNameEn =  x.Classroom.NameEn ,
                                ClassNameAr =  x.Classroom.Name ,
                                LKCountryId = x.LKCountryId,
                                lKCountryNameAr =  x.lKCountries.ArabicName,
                                lKCountryNameEn =  x.lKCountries.EnglishName,
                                DateOfBirth = x.DateOfBirth,
                                HasDisability = x.HasDisability,
                                DisabilityType = x.DisabilityType,
                                SchoolBrancheId = x.SchoolBrancheId,
                                SchoolBrancheNameAr = x.SchoolBranches.School.NameAr,
                                SchoolBrancheNameEn = x.SchoolBranches.School.NameEn,
                                EmergencyCountryCode = x.EmergencyCountryCode,
                                EmergencyNumber = x.EmergencyNumber,
                                GradeNameAr = x.Grade.NameAr,
                                GradeNameEn = x.Grade.NameEn,
                                GradeId = x.GradeId,
                                MotherCountryCode = x.MotherCountryCode,
                                MotherNumber = x.MotherNumber,
                                ParentId = x.ParentId,
                                ProfilePicture = x.ProfilePicture,
                                ParentNationalId = x.ParentNationalId,
                                HasAnotherNationality = x.HasAnotherNationality,
                                NationalityId = x.NationalityId,
                                StudentNationalId = x.StudentNationalId,
                                NationalityNameAr =  x.Nationality.ArabicName,
                                NationalityNameEn =  x.Nationality.EnglishName,
                                Email = x.Parent.User.Email,
                                PhoneNumber = x.Parent.User.PhoneNumber,    
                                BuildingNumber = x.Parent.User.BuildingNumber,
                                DistrictName = x.Parent.User.DistrictName,
                                StreetName = x.Parent.User.StreetName
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                return ResponseResult<GetStudentByFullNameDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
