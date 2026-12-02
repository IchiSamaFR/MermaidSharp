using Microsoft.AspNetCore.Identity;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.Mocks.Entities
{
    internal class User : IdentityUser<int>
    {
        public UserAuditInfo<int> Audit { get; set; } = null!;
    }
}
