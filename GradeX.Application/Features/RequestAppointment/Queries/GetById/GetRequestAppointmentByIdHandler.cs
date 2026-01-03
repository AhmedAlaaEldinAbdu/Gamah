
namespace GradeX.Application.Features.RequestAppointments.Queries.GetById
{
    public class GetRequestAppointmentByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetRequestAppointmentByIdQuery, ResponseResult<RequestAppointmentDto>>
    {


        public async Task<ResponseResult<RequestAppointmentDto>> Handle(GetRequestAppointmentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<RequestAppointment>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new RequestAppointmentDto
                            {
                                Id = x.Id,
                                ParentId = x.ParentId,
                                SchoolBranchesId = x.SchoolBranchesId,
                                StudentId = x.StudentId,
                                AppointmentSender = x.AppointmentSender,
                                AppointmentReciver = x.AppointmentReciver,
                                Date = x.Date,
                                Reason = x.Reason,
                                ParentName = x.Parent.User.FullName,
                                StudentName = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<RequestAppointmentDto>.Error("NOT_FOUND");


                return ResponseResult<RequestAppointmentDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}