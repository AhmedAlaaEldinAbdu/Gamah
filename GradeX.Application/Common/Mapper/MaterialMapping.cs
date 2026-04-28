namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void MaterialMapping()
        {
            CreateMap<CreateMaterialDto, Material>().ReverseMap();

            CreateMap<MaterialDto, Material>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
