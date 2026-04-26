using Microsoft.AspNetCore.Identity;

namespace WepApi_Lab.Models.Auth
{
    public class ApplicationRole:IdentityRole
    {
        public string? Desciption { get; set; }

    }
}
