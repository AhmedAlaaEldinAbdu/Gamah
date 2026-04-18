namespace GradeX.Controllers.Contracts
{
    public class ContractsController : ControllerBase
    {
        private readonly IPdfService _pdfService;
        private readonly IWebHostEnvironment _env;

        public ContractsController(IPdfService pdfService, IWebHostEnvironment env)
        {
            _pdfService = pdfService;
            _env = env;
        }
        [AllowAnonymous]
        [HttpPost("pdfConverter")]
        public async Task<IActionResult> pdf() 
        {
          var pdf = await _pdfService.PrintReport();
            return Ok(pdf);
        }
    }
}
