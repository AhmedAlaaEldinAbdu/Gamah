using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Domain.Entities.Education;
using Ardalis.Result;
using MediatR;

public class CreateAcademicSystemCommand : IRequest<Result<List<AcademicSystemDto>>>
{
    public List<CreateAcademicsubsystemDto> Dtos { get; set; } = new List<CreateAcademicsubsystemDto> ();
}

public class CreateAcademicSystemCommandHandler : IRequestHandler<CreateAcademicSystemCommand, Result<List<AcademicSystemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateAcademicSystemCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<AcademicSystemDto>>> Handle(CreateAcademicSystemCommand request, CancellationToken cancellationToken)
    {
        var resultList = new List<AcademicSystemDto>();

        try
        {
            foreach (var dto in request.Dtos)
            {
                var academicSystem = new AcademicSystem
                {
                    NameAr = dto.NameAr,
                    NameEn = dto.NameEn,
                    AcademicsystemSubSystem = new List<AcademicsystemSubSystem>(),
                    AcademicSystemCountry = new List<AcademicSystemCountry>()
                };

                if (dto.SubSystemIds != null && dto.SubSystemIds.Any())
                {
                    foreach (var subSystemId in dto.SubSystemIds)
                    {
                        academicSystem.AcademicsystemSubSystem.Add(new AcademicsystemSubSystem
                        {
                            AcademicSubSystemId = subSystemId
                        });
                    }
                }

                if (dto.CountryIds != null && dto.CountryIds.Any())
                {
                    foreach (var countryId in dto.CountryIds)
                    {
                        academicSystem.AcademicSystemCountry.Add(new AcademicSystemCountry
                        {
                            LKCountryId = countryId
                        });
                    }
                }

                await _unitOfWork.Repository<AcademicSystem>().AddAsync(academicSystem);
                resultList.Add(new AcademicSystemDto
                {
                    Id = academicSystem.Id,
                    NameAr = academicSystem.NameAr,
                    NameEn = academicSystem.NameEn,
                    SubSystemIds = academicSystem.AcademicsystemSubSystem.Select(x => x.AcademicSubSystemId).ToList(),
                    CountryIds = academicSystem.AcademicSystemCountry.Select(x => x.LKCountryId).ToList()
                });
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(resultList, "ADDED_SUCCESSFULLY");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error creating Academic System: {ex.Message}");
        }
    }
}
