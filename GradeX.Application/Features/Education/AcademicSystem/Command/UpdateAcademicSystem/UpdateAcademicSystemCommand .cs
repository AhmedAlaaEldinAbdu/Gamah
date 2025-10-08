using Ardalis.Result;
using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Domain.Entities.Education;
using GradeX.Domain.Enums;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GradeX.Application.Features.Education.AcademicSystems.Command.UpdateAcademicSystem
{
    public class UpdateAcademicSystemCommand : IRequest<Result<AcademicSystemDto>>
    {
        [Required(ErrorMessage = "Id_Is_Required")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AcademicSystem_Type_Is_Required")]
        public AcademicSystemType Type { get; set; }

        public List<Guid> SubSystemIds { get; set; } = new();
        public List<Guid> CountryIds { get; set; } = new();
    }

    public class UpdateAcademicSystemCommandHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateAcademicSystemCommand, Result<AcademicSystemDto>>
    {
        public async Task<Result<AcademicSystemDto>> Handle(UpdateAcademicSystemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var academicSystem = await unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
                    .GetByIdAsync(request.Id);


                academicSystem.Type = request.Type;

                var existingSubRelations = await unitOfWork.Repository<AcademicsystemSubSystem>()
                    .GetAllAsTracking(s => s.AcademicSystemId == request.Id)
                    .ToListAsync(cancellationToken);

                unitOfWork.Repository<AcademicsystemSubSystem>().DeleteRangeAsync(existingSubRelations);

                var newSubRelations = request.SubSystemIds.Select(subId => new AcademicsystemSubSystem
                {
                    AcademicSystemId = request.Id,
                    AcademicSubSystemId = subId
                }).ToList();

                await unitOfWork.Repository<AcademicsystemSubSystem>().AddRangeAsync(newSubRelations);

                var existingCountryRelations = await unitOfWork.Repository<AcademicSystemCountry>()
                    .GetAllAsNoTracking(c => c.AcademicSystemId == request.Id)
                    .ToListAsync(cancellationToken);

                unitOfWork.Repository<AcademicSystemCountry>().DeleteRangeAsync(existingCountryRelations);

                var newCountryRelations = request.CountryIds.Select(countryId => new AcademicSystemCountry
                {
                    AcademicSystemId = request.Id,
                    LKCountryId = countryId
                }).ToList();

                await unitOfWork.Repository<AcademicSystemCountry>().AddRangeAsync(newCountryRelations);
                await unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
                    .UpdateAsync(academicSystem);
                await unitOfWork.SaveChangesAsync();

                var dto = new AcademicSystemDto
                {
                    Id = academicSystem.Id,
                    Type = academicSystem.Type.ToString(),
                    SubSystemIds = request.SubSystemIds,
                    CountryIds = request.CountryIds
                };

                return Result.Success(dto, "UPDATED_SUCCESSFULY");
            }
            catch (Exception ex)
            {
                return Result.Error($"Error updating Academic System: {ex.Message}");
            }
        }
    }
}
