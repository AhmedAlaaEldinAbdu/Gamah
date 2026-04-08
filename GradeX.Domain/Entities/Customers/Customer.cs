namespace GradeX.Domain.Entities.Customers
{
    public class Customer
    {
        public string Name { get; set; }
        public CustomerType CustomerType { get; set; }
        public string NationalId { get; set; }
        public string Email { get; set; }


    }
}
