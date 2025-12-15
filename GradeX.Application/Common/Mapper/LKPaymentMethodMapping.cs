namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LKPaymentMethodMapping()
        {
            CreateMap<CreateLKPaymentMethodDto, LKPaymentMethod>().ReverseMap();

        }
    }
}
