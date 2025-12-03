

using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.Create;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.School.Offer.Dtos;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.Offer.Command.Create
{
    public class CreateOfferHandler(IUnitOfWork _unitOfWork , IMapper _mapper) : IRequestHandler<CreateOfferCommand, ResponseResult<CreateOfferResponse>>
    {
        public async Task<ResponseResult<CreateOfferResponse>> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
        {
            var SchoolBranche = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == request.SchoolBrancheId).FirstOrDefault();

            if(SchoolBranche != null)
            {
                return ResponseResult<CreateOfferResponse>.Error("SchoolBrancheNotFound");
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
