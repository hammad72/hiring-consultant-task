using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User
    {
        [Key]
        public int id { get;  set; }
        public string name { get;  set; } 
        public string email { get;  set; }
        public string password_hash { get;  set; } 
        public DateTime created_at { get;  set; } 
        public DateTime? updated_at { get;  set; }

        public void Update(string name, string email)
        {
            name = name;
            email = email;
            updated_at = DateTime.UtcNow;
        }

        public void SetPasswordHash(string hash)
        {
            password_hash = hash;
            updated_at = DateTime.UtcNow;
        }

        // factory
        public static User Create(string name, string email, string passwordHash) =>
            new User { name = name, email = email, password_hash = passwordHash };
    }
}
