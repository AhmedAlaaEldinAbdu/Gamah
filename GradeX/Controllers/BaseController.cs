using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Api.Controllers
{
    public class BaseController : ControllerBase
    {
        //private readonly IMediator _mediator;
        protected IMediator Mediator => HttpContext.RequestServices.GetService<IMediator>();
    }  
}
