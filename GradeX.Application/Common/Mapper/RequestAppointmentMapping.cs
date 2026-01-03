namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void RequestAppointmentMapping()
        {
            CreateMap<CreateRequestAppointmentDto, RequestAppointment>().ReverseMap();

        }
    }
}
