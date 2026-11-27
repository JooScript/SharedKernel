using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Domains.Models.RefreshToken;
using SharedKernel.Infra.Identity;

namespace SharedKernel.Infra.Config;

public class UserSessionConfig<TUser>
    : IEntityTypeConfiguration<TbUserSession>
    where TUser : SharedKernelAppUser
{
    public void Configure(EntityTypeBuilder<TbUserSession> builder)
    {
        builder.Property(e => e.UserAgent)
            .IsRequired()
            .HasMaxLength(300);

        builder
            .HasOne<TUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}