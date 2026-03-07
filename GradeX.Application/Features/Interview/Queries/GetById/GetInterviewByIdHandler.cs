namespace GradeX.Application.Features.Interviews.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetInterviewByIdQuery, ResponseResult<InterviewDto>>
    {
        public async Task<ResponseResult<InterviewDto>> Handle(GetInterviewByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Interview>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new InterviewDto
                            {
                                Id = x.Id,
                                NameAr = x.NameAr ?? "",
                                NameEn = x.NameEn ?? "",
                                SchoolBranchesId = x.SchoolBranchesId,
                                SupervisorId= x.SupervisorId,
                                SupervisorName=x.Supervisor.User.FullName,
                                TeacherId=x.TeacherId,
                                TeacherName=x.Teacher.User.FullName,
                                JobAdvertisementId= x.JobAdvertisementId,
                                JobAdvertisementName=x.JobAdvertisement.Name,
                                InterviewDate=x.InterviewDate,
                                StartTime=x.StartTime,
                                EndTime=x.EndTime,
                                InterViewType=x.InterViewType,
                                IsConfirmed = x.IsConfirmed,

                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<InterviewDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<InterviewDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}