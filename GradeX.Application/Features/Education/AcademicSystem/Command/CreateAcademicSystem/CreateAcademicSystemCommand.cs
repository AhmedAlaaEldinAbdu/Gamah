//using GradeX.Application.Features.Education.AcademicSystem.Dtos;
//using GradeX.Domain.Enums;
//using GradeX.Infrastructure.UnitOfWorks;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using System.ComponentModel.DataAnnotations;

//public class CreateAcademicSystemCommand : IRequest<AcademicSystemDto>
//{
//    [Required(ErrorMessage = "AcademicSystem_Type_Is_Required")]
//    public AcademicSystemType Type { get; set; }

//    public List<Guid> SubSystemIds { get; set; } = new();
//    public List<Guid> CountryIds { get; set; } = new();
//}

//public class CreateAcademicSystemCommandHandler(IUnitOfWork context)
//    : IRequestHandler<CreateAcademicSystemCommand, AcademicSystemDto>
//{
//    public async Task<AcademicSystemDto> Handle(CreateAcademicSystemCommand request, CancellationToken cancellationToken)
//    {
//        try
//        {
//            // Validate that referenced entities exist

//            var academicSystem = new GradeX.Domain.Entities.Education.AcademicSystem
//            {
//                Type = request.Type
//            };

//            // Handle SubSystems - attach existing entities
//            if (request.SubSystemIds.Any())
//            {
//                var existingSubSystems = await context.Repository<GradeX.Domain.Entities.Education.AcademicSubSystem>()
//                    .GetAllAsTracking(s => request.SubSystemIds.Contains(s.Id))
//                    .ToListAsync(cancellationToken);

//                // Validate that all requested sub-systems exist
//                if (existingSubSystems.Count != request.SubSystemIds.Count)
//                {
//                    var missingIds = request.SubSystemIds.Except(existingSubSystems.Select(s => s.Id));
//                    throw new ArgumentException($"One or more sub-systems not found: {string.Join(", ", missingIds)}");
//                }

//                // Convert to List to use AddRange
//                var subSystemList = academicSystem.SubSystems.ToList();
//                subSystemList.AddRange(existingSubSystems);
//                academicSystem.SubSystems = subSystemList;
//            }

//            // Handle Countries - create relationship entities
//            // Handle Countries - create relationship entities
//            if (request.CountryIds.Any())
//            {
//                var existingCountries = await context.LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
//                    .GetAllAsTracking(c => request.CountryIds.Contains(c.Id))
//                    .ToListAsync(cancellationToken);

//                // Validate that all requested countries exist
//                if (existingCountries.Count != request.CountryIds.Count)
//                {
//                    var missingIds = request.CountryIds.Except(existingCountries.Select(c => c.Id));
//                    throw new ArgumentException($"One or more countries not found: {string.Join(", ", missingIds)}");
//                }

//                // Convert to List to use AddRange, then convert back
//                var countryList = academicSystem.AcademicSystemCountry.ToList();
//                countryList.AddRange(
//                    request.CountryIds.Select(countryId => new GradeX.Domain.Entities.Education.AcademicSystemCountry
//                    {
//                        LKCountryId = countryId,
//                        AcademicSystem = academicSystem
//                    })
//                );
//                academicSystem.AcademicSystemCountry = countryList;
//            }

//            // Save data
//            await context.Repository<GradeX.Domain.Entities.Education.AcademicSystem>().AddAsync(academicSystem);
//            await context.SaveChangesAsync();

//            // Return DTO
//            return new AcademicSystemDto
//            {
//                Id = academicSystem.Id,
//                Type = academicSystem.Type.ToString(),
//                SubSystemIds = academicSystem.SubSystems.Select(s => s.Id).ToList(),
//                CountryIds = academicSystem.AcademicSystemCountry.Select(c => c.LKCountryId).ToList()
//            };
//        }
//        catch (Exception ex)
//        {
//            // Log error here
//            throw new ApplicationException("Error creating academic system", ex);
//        }
//    }


//}