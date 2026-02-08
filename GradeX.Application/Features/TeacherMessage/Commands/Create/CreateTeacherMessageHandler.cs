using GradeX.Application.Features.TeacherMessages.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.TeacherMessages.Commands.Create

{
    public class CreateTeacherMessageHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateTeacherMessageCommand, TeacherResponseResult<TeacherMessageDto>>
    {


        public async Task<TeacherResponseResult<TeacherMessageDto>> Handle(CreateTeacherMessageCommand request, CancellationToken cancellationToken)
        {



            var entity = new Message
            {
                SchoolBranchesId = request.SchoolBranchesId,
                TeacherId = request.TeacherId,
                message = request.message,
                GradeId= request.GradeId,
                ClassroomId= request.ClassroomId,
                SendType= request.SendType,

                MessageTeachers = new List<MessageTeachers>(),
                MessageAtachments = new List<MessageAtachment>(),
                MessageStudents = new List<MessageStudents>(),

            };

            List<Guid> studentIds;

            if (request.SendType == SendType.SelectedStudents)
            {
                studentIds = request.StudentIds?
                    .Where(x => x != Guid.Empty)
                    .Distinct()
                    .ToList()
                    ?? new List<Guid>();
            }
            else if (request.SendType == SendType.AllClassroomStudents)
            {
                studentIds = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(x =>
                        x.ClassroomId == request.ClassroomId &&
                        x.GradeId == request.GradeId)
                    .Select(x => x.Id)
                    .ToList();
            }
            else
            {
                throw new ApplicationException("INVALID_MESSAGE_TYPE");
            }

            entity.MessageStudents = studentIds
                .Select(id => new MessageStudents
                {
                    StudentId = id
                })
                .ToList();


            // Attachments
            if (request.Attachments != null && request.Attachments.Any())
            {
                foreach (var file in request.Attachments.Where(f => f != null && f.Length > 0))
                {
                    var fileUrl = await Upload.UploadImage(file, _hosting, "MessageAtachment");

                    entity.MessageAtachments.Add(new MessageAtachment
                    {
                        fileUrl = fileUrl,
                        fileName = file.FileName
                    });
                }
            }

            await _unitOfWork.Repository<Message>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetTeacherMessageByIdQuery { Id = entity.Id });

            return TeacherResponseResult<TeacherMessageDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
