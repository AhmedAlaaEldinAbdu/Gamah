namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void MaterialMapping()
        {
            CreateMap<CreateMaterialDto, Material>().ReverseMap();

        }
    }
}
