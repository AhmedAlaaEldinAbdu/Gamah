using GradeX.Application.Features.StudentInterviews.Queries.GetById;

namespace GradeX.Application.Features.StudentInterviews.Commands.Update
{
    public class UpdateStudentInterviewHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<UpdateStudentInterviewCommand, ResponseResult<StudentInterviewDto>>
    {


        public async Task<ResponseResult<StudentInterviewDto>> Handle(UpdateStudentInterviewCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<StudentInterview>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<StudentInterviewDto>.Error(_localizer["NOT_FOUND"]);

            entity.NameAr=request.Dto.NameAr;
            entity.NameEn=request.Dto.NameEn;
            entity.SupervisorId=request.Dto.SupervisorId;
            entity.InterviewDate=request.Dto.InterviewDate;
            entity.StartTime=request.Dto.StartTime;
            entity.EndTime=request.Dto.EndTime;
            entity.StudentId=request.Dto.StudentId;
            entity.SchoolBranchesId=request.Dto.SchoolBranchesId;

            await _unitOfWork.Repository<StudentInterview>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentInterviewByIdQuery { Id = entity.Id });

            return ResponseResult<StudentInterviewDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}