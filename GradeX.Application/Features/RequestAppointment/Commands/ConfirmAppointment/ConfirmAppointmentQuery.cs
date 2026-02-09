using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Education.Grade.Queries.GetAllGreadeBySchoolId;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.RequestAppointments.Commands.ConfirmAppointment
{
    public class ConfirmAppointmentQuery : IRequest<TeacherResponseResult<bool>>
    {
        public Guid InterviewId {  get; set; }
    }

    public class ConfirmAppointmentHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser) : IRequestHandler<ConfirmAppointmentQuery, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ConfirmAppointmentQuery request, CancellationToken cancellationToken)
        {
            var UserId = currentUser.Id.ToString();
            var Interview = await  unitOfWork.Repository<Interview>().GetAllAsNoTracking(x=>x.Id==request.InterviewId&&x.Teacher.UserId==UserId).FirstOrDefaultAsync();
              if (Interview == null)
                throw new NotFoundException("NOT_FOUND");

         


            Interview.IsConfirmed= true;


            await unitOfWork.Repository<Interview>().UpdateAsync(Interview);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();




            return TeacherResponseResult<bool>.Success(true, "RETRIEVED_SUCCESSFULY");

        }
    }
}
