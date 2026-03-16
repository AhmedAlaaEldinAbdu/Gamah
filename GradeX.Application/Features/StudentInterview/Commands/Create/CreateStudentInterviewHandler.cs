using GradeX.Application.Features.StudentInterviews.Queries.GetById;

namespace GradeX.Application.Features.StudentInterviews.Commands.Create

{
    public class CreateStudentInterviewHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<CreateStudentInterviewCommand, ResponseResult<StudentInterviewDto>>
    {


        public async Task<ResponseResult<StudentInterviewDto>> Handle(CreateStudentInterviewCommand request, CancellationToken cancellationToken)
        {


            var entity = new StudentInterview 
            {
                NameAr=request.Dto.NameAr,
                NameEn=request.Dto.NameEn,
                SchoolBranchesId=request.Dto.SchoolBranchesId,
                EndTime=request.Dto.EndTime,
                StartTime=request.Dto.StartTime,
                StudentId=request.Dto.StudentId,
                SupervisorId=request.Dto.SupervisorId,
                InterviewDate=request.Dto.InterviewDate,
            }
            ;


            await _unitOfWork.Repository<StudentInterview>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentInterviewByIdQuery { Id = entity.Id });

            return ResponseResult<StudentInterviewDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
