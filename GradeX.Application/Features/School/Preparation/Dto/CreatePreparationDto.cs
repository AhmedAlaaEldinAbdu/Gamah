

using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.School.Preparation.Dto
{
    public class CreatePreparationDto
    {
        public Guid SchoolBrancheId { get; set; }
        public int? PreparationNumber { get; set; }
        public DateTime PreparationDate { get; set; }

        public Guid LKSchoolStageId { get; set; }

        public List<Guid> ClassRoomIds { get; set; } = new List<Guid>();

        public Guid MaterialId { get; set; }

        public string TopicAr { get; set; }
        public string TopicEn { get; set; }

        public Guid? BookId { get; set; }

        public int? FromPage { get; set; }
        public int? ToPage { get; set; }

        public string ContentAr { get; set; }
        public string ContentEn { get; set; }

        public List<IFormFile>? Attachments { get; set; } = new List<IFormFile>();
    }
}
