

using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetAll
{
    public class GetAllAcademicCalendarsHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllAcademicCalendarsQuery, ResponseResult<GetAllAcademicCalendarsResponse>>
    {
        public async Task<ResponseResult<GetAllAcademicCalendarsResponse>> Handle(GetAllAcademicCalendarsQuery request, CancellationToken cancellationToken)
        {

            var pagination = new PaginationResultDto();
            var list = _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().GetAllAsNoTracking(x => 
                    x.SchoolBrancheId == request.SchoolBranchId 
                    &&(request.Request.GradeId == null || x.GradeId == request.Request.GradeId)
                    &&(request.Request.StartDate == null || x.StudyStartDate.Date == request.Request.StartDate.Value.Date)
                    &&(request.Request.EndDate == null || x.StudyEndDate.Date == request.Request.EndDate.Value.Date)
                    &&(string.IsNullOrEmpty(request.Request.Search)  || x.Grade.NameAr.Contains(request.Request.Search) || x.Grade.NameEn.Contains(request.Request.Search))
                    , request.Request.PageIndex , request.Request.PageSize , ref pagination)
                         .Select(c => new GetAllAcademicCalendarsDto()
                        {
                            Id = c.Id,
                            SchoolBrancheId = c.SchoolBrancheId,
                            StudyEndDate = c.StudyEndDate,
                            StudyStartDate = c.StudyStartDate,
                            LessonDuration = c.LessonDuration,
                            WeeksCount = c.WeeksCount,
                            GradeId = c.GradeId,
                            GradeNameAr = c.Grade.NameAr ?? "",
                            GradeNameEn = c.Grade.NameEn ?? "",
                            
                        }).ToList();
            var response = new GetAllAcademicCalendarsResponse()
            {
                Calendars = list,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                TotalPages = pagination.TotalPages,
                TotalItems = pagination.TotalItems,
            };

            return ResponseResult<GetAllAcademicCalendarsResponse>.Success(response, "RETRIVED_SUCCESSFULY");
        }
    }
}
