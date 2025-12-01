
using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void OfferMapping()
        {
            CreateMap<CreateOfferRequest, Domain.Entities.School.Offer>();
            CreateMap<UpdateOfferRequest, Domain.Entities.School.Offer>();
        }
    }
}
