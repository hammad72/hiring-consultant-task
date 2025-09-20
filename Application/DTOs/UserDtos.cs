using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public  class CreateUserDto
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string name { get; set; } = default!;

        [Required, EmailAddress, StringLength(255)]
        public string email { get; set; } = default!;

        [Required, StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters.")]
        public string password { get; set; } = default!;
    }

    public  class UpdateUserDto
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string name { get; set; } = default!;

        [Required, EmailAddress, StringLength(255)]
        public string email { get; set; } = default!;
    }

    public  class UserDto
    {
        public int id { get; init; }
        public string name { get; init; } = default!;
        public string email { get; init; } = default!;
        public DateTime created_at { get; init; }
        public DateTime? updated_at { get; init; }
    }

    public  class PagedResult<T>
    {
        public IEnumerable<T> items { get; init; } = Enumerable.Empty<T>();
        public int page { get; init; }
        public int page_size { get; init; }
        public long total_count { get; init; }
        public int total_pages => (int)Math.Ceiling((double)total_count / page_size);
    }
}
