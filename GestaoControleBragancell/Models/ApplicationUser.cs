using Microsoft.AspNetCore.Identity;

namespace GestaoControleBragancell.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Nome { get; set; }


    }

}

