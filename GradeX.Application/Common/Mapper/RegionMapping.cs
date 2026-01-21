namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void RegionMapping()
        {
            CreateMap<CreateRegionDto, Region>().ReverseMap();

        }
    }
}
