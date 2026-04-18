namespace GradeX.Application.Features.School.Contract.Command.Create
{
    public class CreateSchoolContractHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, 
        IMapper _mapper)
        : IRequestHandler<CreateSchoolContractCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(CreateSchoolContractCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.School.Contracts.SchoolContract>(request.Dto);


            await _unitOfWork.Repository<Domain.Entities.School.Contracts.SchoolContract>().AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<bool>.Success(true, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
