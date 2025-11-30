namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LKAdministrativePositionMapping()
        {
            CreateMap<CreateLKAdministrativePositionDto, LKAdministrativePosition>().ReverseMap();

        }
    }
}
