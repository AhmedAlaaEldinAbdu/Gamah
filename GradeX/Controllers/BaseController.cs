using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        //private readonly IMediator _mediator;
        protected IMediator _mediator => HttpContext.RequestServices.GetService<IMediator>();
    }  
}
