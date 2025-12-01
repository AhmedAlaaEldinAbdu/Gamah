
using GradeX.Application.Features.School.Offer.Dtos;
using GradeX.Application.Features.School.Offer.Queries.GetById;

namespace GradeX.Application.Features.School.Offer.Command.Update
{
    public class UpdateOfferHandler(IUnitOfWork _unitOfWork, IMapper _mapper , IMediator _mediator) : IRequestHandler<UpdateOfferCommand, ResponseResult<OfferDto>>
    {
        public async Task<ResponseResult<OfferDto>> Handle(UpdateOfferCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateOfferValidator(_unitOfWork);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
            {
                var errorMessage = string.Join(", ", validation.Errors.Select(e => e.ErrorMessage));
                return ResponseResult<OfferDto>.Error(errorMessage);
            }
            var entity = await _unitOfWork.Repository<Domain.Entities.School.Offer>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<OfferDto>.Error("NOT_FOUND");

            _mapper.Map(request.Request, entity);


            await _unitOfWork.Repository<Domain.Entities.School.Offer>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetOfferByIdQuery (entity.Id ));

            return ResponseResult<OfferDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");
        }
    }
}
