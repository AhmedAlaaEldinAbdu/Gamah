using Castle.Components.DictionaryAdapter.Xml;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void MonthlyCalendarMapping()
        {
            CreateMap<CreateMonthlyCalendarDto, MonthlyCalendar>()
                .ForMember(dest => dest.MonthlyCalendarGrade, opt => opt.Ignore())
                .ForMember(dest => dest.MonthlyCalendarClass, opt => opt.Ignore());
        }
    }
}
