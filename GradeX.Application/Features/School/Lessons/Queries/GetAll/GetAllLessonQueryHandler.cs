//using GradeX.Application.Features.School.Lessons.Dto;

//namespace GradeX.Application.Features.School.Lessons.Queries.GetAll
//{
//    public class GetAllLessonQueryHandler(IUnitOfWork _unitOfWork)
//        : IRequestHandler<GetAlLessonQuery, ResponseResult<GetAllLessonsDto>>
//    {
//        public async Task<ResponseResult<GetAllLessonsDto>> Handle(GetAlLessonQuery request, CancellationToken cancellationToken)
//        {
//            var query = _unitOfWork
//               .Repository<Domain.Entities.School.Lesson.Lessons>()
//               .GetAllAsTracking(x => new LessonDto
//               {
//                   Id = x.Id,
//                   Date = x.Date.Value,
//                   StartTime = x.StartTime.Value,
//                   EndTime = x.EndTime.Value,

//                   MaterialId = x.Material.Id,

//                   //TeacherId = x.Teacher.User.FullName,
//                   //ClassroomName = x.Classroom.NameAr,

//                   HomeworkFromPage = x.HomeworkFromPage,
//                   HomeworkToPage = x.HomeworkToPage,
//                   HomeworkDescriptionAr = x.HomeworkDescriptionAr,
//               })
//                .ToListAsync(cancellationToken););

//            #region Filters

//            if (request.ClassroomId.HasValue)
//            {
//                query = query.Where(x => x.ClassroomId == request.ClassroomId);
//            }

//            if (request.GradeId.HasValue)
//            {
//                query = query.Where(x => x.LKSchoolStageId == request.GradeId);
//            }

//            #endregion

//            var totalCount = await query.CountAsync(cancellationToken);

//            var lessons = await query
//                .OrderByDescending(x => x.Date)
//                .Skip((request.PageIndex - 1) * request.PageSize)
//                .Take(request.PageSize)
//                .Select(x => new LessonDto
//                {
//                    Id = x.Id,
//                    Date = x.Date.Value,
//                    StartTime = x.StartTime.Value,
//                    EndTime = x.EndTime.Value,

//                    MaterialId = x.Material.Id,
                   
//                    TeacherId = x.Teacher.User.FullName,
//                    ClassroomName = x.Classroom.NameAr,

//                    HomeworkFromPage = x.HomeworkFromPage,
//                    HomeworkToPage = x.HomeworkToPage,
//                    HomeworkDescriptionAr = x.HomeworkDescriptionAr,

//                    Attachments = x.Attachments.Select(a => new LessonAttachmentDto
//                    {
//                        Id = a.Id,
//                        FileName = a.FileName,
//                        FileUrl = a.FileUrl
//                    }).ToList(),

//                    StudentsCount = x.LessonsStudent.Count
//                })
//                .ToListAsync(cancellationToken);

//            var result = new GetAllLessonsDto
//            {
//                Items = lessons,
//                PageIndex = request.PageIndex,
//                PageSize = request.PageSize,
//                TotalCount = totalCount
//            };

//            return ResponseResult<GetAllLessonsDto>.Success(result);
//        }
//    }
//}
