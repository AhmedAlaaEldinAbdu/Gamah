
namespace GradeX.Application.Features.Education.Book.Queries.GetAllByGradeId
{
    public class GetAllBooksByGradeIdQuery :IRequest<TeacherResponseResult<GetAllBooksByGradeIdResponse>>
    {
       public GetAllBooksByGradeIdRequest Request { get; set; }

        public GetAllBooksByGradeIdQuery(GetAllBooksByGradeIdRequest request)
        {
            Request = request;
        }
    }
}
