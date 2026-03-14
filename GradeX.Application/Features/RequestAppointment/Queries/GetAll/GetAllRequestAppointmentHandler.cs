
namespace GradeX.Application.Features.RequestAppointments.Queries.GetAll
{
    public class GetAllRequestAppointmentHandler(IUnitOfWork _unitOfWork,IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllRequestAppointmentsQuery, ResponseResult<GetAllRequestAppointmentDto>>
    {


        public async Task<ResponseResult<GetAllRequestAppointmentDto>> Handle(GetAllRequestAppointmentsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<RequestAppointment>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new RequestAppointmentDto
                      {
                          Id = x.Id,
                          ParentId=x.ParentId,
                          SchoolBranchesId=x.SchoolBranchesId,
                          StudentId=x.StudentId,
                          AppointmentSender=x.AppointmentSender,
                          AppointmentReciver=x.AppointmentReciver,
                          Date=x.Date,
                          Reason=x.Reason,
                          ParentName=x.Parent.User.FullName,
                          StudentName = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,


                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllRequestAppointmentDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllRequestAppointmentDto
            {
                RequestAppointmentDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllRequestAppointmentDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}