using GradeX.Application.Features.Offers.Queries.GetById;

namespace GradeX.Application.Features.Offers.Commands.Create

{
    public class CreateOfferHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateOfferCommand, ResponseResult<OfferDto>>
    {


        public async Task<ResponseResult<OfferDto>> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
        {


            var entity =new  Offer
            {
                SchoolBrancheId=request.Dto.SchoolBranchId,
                StartDate = request.Dto.StartDate,
                EndDate= request.Dto.EndDate,
                Amount=request.Dto.Amount,
                ApplyOn=request.Dto.ApplyOn,
                IsActive=request.Dto.IsActive,
                Percentage=request.Dto.Percentage,
                OfferType=request.Dto.OfferType,
                NameAr=request.Dto.NameAr,
                NameEn=request.Dto.NameEn,
                MatchAllConditions=request.Dto.MatchAllConditions,
                Conditions=request.Dto.Conditions.Select(c=> new OfferCondition
                {
                    Field= c.Field,
                    Value=c.Value,
                    Operator=c.Operator,
                }).ToList(),           
            };


            await _unitOfWork.Repository<Offer>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetOfferByIdQuery { Id = entity.Id });

            return ResponseResult<OfferDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
