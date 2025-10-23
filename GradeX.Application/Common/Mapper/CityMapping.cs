namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void CityMapping()
        {
            CreateMap<CreateCityDto, City>().ReverseMap();

        }
    }
}
