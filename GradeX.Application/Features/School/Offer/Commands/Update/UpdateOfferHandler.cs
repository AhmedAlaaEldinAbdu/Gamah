using GradeX.Application.Features.Offers.Queries.GetById;
using GradeX.Domain.Entities.School;
using GradeX.Infrastructure.Migrations;
using NPOI.SS.Formula.Functions;

namespace GradeX.Application.Features.Offers.Commands.Update
{
    public class UpdateOfferHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateOfferCommand, ResponseResult<OfferDto>>
    {


        public async Task<ResponseResult<OfferDto>> Handle(UpdateOfferCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Offer>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<OfferDto>.Error("NOT_FOUND");

                entity.SchoolBrancheId = request.Dto.SchoolBranchId;
                entity.StartDate = request.Dto.StartDate;
                entity.EndDate = request.Dto.EndDate;
                entity.Amount = request.Dto.Amount;
                entity.ApplyOn = request.Dto.ApplyOn;
                entity.IsActive = request.Dto.IsActive;
                entity.Percentage = request.Dto.Percentage;
                entity.OfferType = request.Dto.OfferType;
                entity.NameAr = request.Dto.NameAr;
                entity.NameEn = request.Dto.NameEn;
                entity.MatchAllConditions = request.Dto.MatchAllConditions;

            await _unitOfWork.Repository<OfferCondition>().DeleteRangeAsync(entity.Conditions);
            entity.Conditions.Clear();

            if(request.Dto.Conditions!=null && request.Dto.Conditions.Any())
            {
                foreach (var condition in request.Dto.Conditions)
                {
                    entity.Conditions.Add(new OfferCondition
                    {
                        Field= condition.Field,
                        Operator= condition.Operator,
                        Value= condition.Value,
                    });
                }
                
            }



            await _unitOfWork.Repository<Offer>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetOfferByIdQuery { Id = entity.Id });

            return ResponseResult<OfferDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}