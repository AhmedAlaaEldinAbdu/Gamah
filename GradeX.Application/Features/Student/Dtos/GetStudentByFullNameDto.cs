using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Student.Dtos
{
    public class GetStudentByFullNameDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string FourthName { get; set; }
        public Guid LKCountryId { get; set; }
        public string? lKCountryNameAr { get; set; }
        public string? lKCountryNameEn { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool HasDisability { get; set; }
        public string? DisabilityType { get; set; }
        public string? MotherNumber { get; set; }
        public string? MotherCountryCode { get; set; }
        public string? EmergencyNumber { get; set; }
        public string? EmergencyCountryCode { get; set; }
        public string? ProfilePicture { get; set; }
        public Guid? SchoolBrancheId { get; set; }
        public string? SchoolBrancheNameEn { get; set; }
        public string? SchoolBrancheNameAr { get; set; }
        public Guid? GradeId { get; set; }
        public string? GradeNameAr { get; set; }
        public string? GradeNameEn { get; set; }
        public string? ClassNameAr { get; set; }
        public string? ClassNameEn { get; set; }
        public Guid ParentId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? ParentNationalId { get; set; }   // رقم هوية الأب
        public string? StudentNationalId { get; set; }  // رقم هوية الطالب
        public Guid? NationalityId { get; set; }
        public string? NationalityNameAr { get; set; }
        public string? NationalityNameEn { get; set; }
        public bool? HasAnotherNationality { get; set; } // هل يمتلك جنسية أخرى
        public string? DistrictName { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }
    }
}
