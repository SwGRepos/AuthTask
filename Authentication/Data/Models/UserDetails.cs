using System.ComponentModel.DataAnnotations;

namespace Authentication.Data.Models
{
    public class UserDetails
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public required string EmailId { get; set; }
        public required string Password { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public int DepartmentId { get; set; }

    }
}
