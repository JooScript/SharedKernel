using System;
using Microsoft.AspNetCore.Identity;

namespace SharedKernel.Infra.Identity;

public class SharedKernelAppUser : IdentityUser<Guid>

{
    public SharedKernelAppUser() : base() { }

    public SharedKernelAppUser(string userName) : base(userName) { }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

}