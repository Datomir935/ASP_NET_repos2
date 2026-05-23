using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Final_ASP_NET.Models
{
    public class Reader
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime RegistrationDate { get; set; }
        public ReaderStatus Status { get; set; } = ReaderStatus.Active;
        public string? IdentityUserId { get; set; }
            
    }

    public enum ReaderStatus
        { 
            Active,
            Blocked
        }
}
