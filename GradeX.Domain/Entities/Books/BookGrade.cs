using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Books
{
    public class BookGrade : BaseAuditableEntity
    {
        public virtual ICollection<Book> Books { get; set; } = new HashSet<Book>();
        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }

        public Guid MaterialId { get; set; }
        public virtual Material Material { get; set; }
        public int Number {  get; set; }
        public PackageType PackageType { get; set; }
        public PriceView priceView { get; set; }


    }
}
