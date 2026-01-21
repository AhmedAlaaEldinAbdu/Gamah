namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LKJobBenefitMapping()
        {
            CreateMap<CreateLKJobBenefitDto, Domain.Entities.LookUps.LKJobBenefit>().ReverseMap();
        }
    }
}
