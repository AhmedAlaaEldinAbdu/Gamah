using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.Education.Classroom.Commands.Create
{
    public class CreateClassroomBulkRequest
    {
        public string DtosJson { get; set; }  // JSON Array
        public List<IFormFile>? Images { get; set; }

        public List<CreateClassroomDto> GetDtos()
        {
            if (string.IsNullOrWhiteSpace(DtosJson))
                return new List<CreateClassroomDto>();

            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var dtos = System.Text.Json.JsonSerializer
                .Deserialize<List<CreateClassroomDto>>(DtosJson, options);

            if (dtos == null)
                return new List<CreateClassroomDto>();

            // Attach the images by index
            if (Images != null)
            {
                for (int i = 0; i < dtos.Count; i++)
                {
                    if (i < Images.Count)
                        dtos[i].Image = Images[i];
                }
            }

            return dtos;
        }
    }
}
