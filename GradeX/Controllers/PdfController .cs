using Microsoft.AspNetCore.Mvc;

namespace GradeX.Api.Controllers
{
    [ApiController]
    [Route("api/pdf")]
    public class PdfController : BaseController
    {
   

        [HttpPost("read")]
        public IActionResult ReadPdf(IFormFile file)
        { 
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
            {
                return BadRequest("Invalid file format. Only PDF files are allowed.");
            }
            
            //var content = Mediator.Send(new ReadPdfContentCommand { File = file });
            
            return Ok();
        
        }

      
    }
}
