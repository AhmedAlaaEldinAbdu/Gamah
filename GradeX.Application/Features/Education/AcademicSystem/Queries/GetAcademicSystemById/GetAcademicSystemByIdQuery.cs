using Ardalis.Result;
using AutoMapper;
using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Application.Features.UserManagement.Lookup.LKCountries.Dto;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Education.AcademicSystem.Queries.GetAcademicSystemById
{
    public class GetAcademicSystemByIdQuery : IRequest<Result<AcademicSubSystemResponse>>
    {
        public Guid Id { get; set; }
    }

    public class GetAcademicSystemByIdQueryHandler : IRequestHandler<GetAcademicSystemByIdQuery, Result<AcademicSubSystemResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAcademicSystemByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<AcademicSubSystemResponse>> Handle(GetAcademicSystemByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                                var academicSystem = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
                    .GetAllAsTracking()
                    .Where(x => x.Id == request.Id)
                    .Select(x => new AcademicSubSystemResponse
                    {
                        Id = x.Id,
                        Type = x.Type,
                        LKCountriesDto = x.AcademicSystemCountry
                            .Where(c => c.lKCountries != null)
                            .Select(c => new LKCountriesDto
                            {
                                Id = c.lKCountries!.Id, // استخدام ! لأننا تأكدنا من null
                                ArabicName = c.lKCountries.ArabicName ?? string.Empty,
                                EnglishName = c.lKCountries.EnglishName ?? string.Empty,
                                AreaCode = c.lKCountries.AreaCode ?? string.Empty,
                                CountryCode = c.lKCountries.CountryCode ?? string.Empty,
                                flag = c.lKCountries.flag ?? string.Empty
                            }).ToList(),
                        AcademicSubSystemDto = x.AcademicsystemSubSystem
                            .Where(s => s.AcademicSubSystem != null)
                            .Select(s => new AcademicSubSystemDto
                            {
                                Id = s.AcademicSubSystem!.Id,
                                NameAr = s.AcademicSubSystem.NameAr ?? string.Empty,
                                NameEn = s.AcademicSubSystem.NameEn ?? string.Empty
                            }).ToList()
                    })
                    .FirstOrDefaultAsync(cancellationToken);






                if (academicSystem == null)
                    return Result.Error("NOT_FOUND");


                return Result.Success(academicSystem, "RETRIEVED_SUCCESSFULLY");
            }catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
