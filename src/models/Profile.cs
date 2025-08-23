using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementApi.Models
{
    public class Profile
    {
        public int Id { get; set; }

        
        public string Bio { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;

        
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
