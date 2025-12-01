

using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.Create;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Features.School.Offer.Command.Create
{
    public class CreateOfferHandler(IUnitOfWork _unitOfWork , IMapper _mapper) : IRequestHandler<CreateOfferCommand, ResponseResult<CreateOfferResponse>>
    {
        public async Task<ResponseResult<CreateOfferResponse>> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateOfferValidator(_unitOfWork);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
            {
                var errorMessage = string.Join(", ", validation.Errors.Select(e => e.ErrorMessage));
                return ResponseResult<CreateOfferResponse>.Error(errorMessage);
            }
            var list = new List<Domain.Entities.School.Offer>();
            foreach (var offer in request.Request)
            {
                var entity = _mapper.Map<Domain.Entities.School.Offer>(offer);
                entity.SchoolBrancheId = request.SchoolBrancheId;
                list.Add(entity);
            }
            if (list.Any())
            {
                await _unitOfWork.Repository<Domain.Entities.School.Offer>().AddRangeAsync(list);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }

            return ResponseResult<CreateOfferResponse>.Success(new CreateOfferResponse { SchoolBrancheId = request.SchoolBrancheId } , "ADDED_SUCCESSFULY");
        }
    }
}
