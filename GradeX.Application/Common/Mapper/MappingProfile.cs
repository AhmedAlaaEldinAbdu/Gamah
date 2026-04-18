using GradeX.Application.Common.Mappings;
using System.Reflection;

namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ApplyMappingsFromAssembly(Assembly.GetExecutingAssembly());
            LeaveMapping();
            SystemSettingMapping();
            CustomerMapping();
            CityMapping();

            RegionMapping();
            ClassroomMapping();
            BookMapping();
            LanguageMapping();
            LKQualificationMapping();
            InterviewMapping();
            TeacherMapping();
            ApplicationsJobAdvertisementMapping();
            LKLevelsMapping();
            LKJobBenefitMapping();
            LKTeacherLevelMapping();
            LKAdministrativePositionMapping();
            StudentMapping();
            MaterialMapping();
            LKPaymentMethodMapping();
            MonthlyCalendarMapping();
            PreparationMapping();
            MessageMapping();
            RequestAppointmentMapping();
            SchoolContractMapping();
        }

        private void ApplyMappingsFromAssembly(Assembly assembly)
        {
            var types = assembly.GetExportedTypes().Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMapFrom<>))).ToList();
            foreach (var type in types)
            {
                var instance = Activator.CreateInstance(type);
                var methodInfo = type.GetMethod("Mapping");
                methodInfo?.Invoke(instance, new object[] { this });
            }
        }
    }
}