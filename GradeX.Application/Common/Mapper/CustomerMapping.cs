namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void CustomerMapping()
        {
            CreateMap<CreateCustomerDto, Customer>().ReverseMap();

        }
    }
}
