using Ardalis.Result;
using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Domain.Entities.Education;
using GradeX.Domain.Enums;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

public class CreateAcademicSystemCommand : IRequest<Result<AcademicSystemDto>>
{
    public AcademicSystemType Type { get; set; }

    public List<Guid> SubSystemIds { get; set; } = new();
    public List<Guid> CountryIds { get; set; } = new();
}

public class CreateAcademicSystemCommandHandler(IUnitOfWork context)
    : IRequestHandler<CreateAcademicSystemCommand, Result<AcademicSystemDto>>
{
    public async Task<Result<AcademicSystemDto>> Handle(CreateAcademicSystemCommand request, CancellationToken cancellationToken)
    {
        try
        {
      


       

            var academicSystem = new AcademicSystem
            {
                Type = request.Type,
            };

            foreach (var subSystemId in request.SubSystemIds)
            {
                academicSystem.AcademicsystemSubSystem.Add(new AcademicsystemSubSystem
                {
                    AcademicSubSystemId = subSystemId,
                    AcademicSystem = academicSystem
                });
            }

            foreach (var countryId in request.CountryIds)
            {
                academicSystem.AcademicSystemCountry.Add(new AcademicSystemCountry
                {
                    LKCountryId = countryId,
                    AcademicSystem = academicSystem
                });
            }

            await context.Repository<AcademicSystem>().AddAsync(academicSystem);
            await context.SaveChangesAsync();

            var dto = new AcademicSystemDto
            {
                Id = academicSystem.Id,
                Type = academicSystem.Type.ToString(),
                SubSystemIds = academicSystem.AcademicsystemSubSystem.Select(s => s.AcademicSubSystemId).ToList(),
                CountryIds = academicSystem.AcademicSystemCountry.Select(c => c.LKCountryId).ToList()
            };

            return Result.Success(dto, "ADDED_SUCCESSFULY");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error creating Academic System: {ex.Message}");
        }
    }
}
