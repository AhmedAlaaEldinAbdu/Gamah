

using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.School.Preparation.Dto
{
    public class PreparationDto
    {
        public Guid Id { get; set; }
        public int? PreparationNumber { get; set; }
        public Guid SchoolBrancheId { get; set; }
        public DateTime PreparationDate { get; set; }

        public Guid LKSchoolStageId { get; set; }
        public string? LKSchoolStageNameAr {  get; set; }
        public string? LKSchoolStageNameEn {  get; set; }
        public List<PreparationClassRoomDto>? ClassRooms { get; set; } = new List<PreparationClassRoomDto>();

        public Guid? MaterialId { get; set; }
        public string? MaterialNameAr { get; set; }
        public string? MaterialNameEn { get; set; }

        public string TopicAr { get; set; }
        public string TopicEn { get; set; }


        public Guid? BookId { get; set; }
        public string? BookName { get; set; }

        public int? FromPage { get; set; }
        public int? ToPage { get; set; }

        public string ContentAr { get; set; }
        public string ContentEn { get; set; }

        public List<PreparationAttachmentDto>? Attachments { get; set; } = new List<PreparationAttachmentDto>();
        public Guid Createdby { get; set; } 
        public string? CreatedName { get; set; } 
    }
}
