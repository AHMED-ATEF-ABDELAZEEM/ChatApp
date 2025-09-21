using ChatApp.Models;
using ChatApp.SeedingData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Persistence.ModelConfiguration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {

            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(50);
        }
    }

    public class ChatMemberConfiguration : IEntityTypeConfiguration<ChatMember>
    {
        public void Configure(EntityTypeBuilder<ChatMember> builder)
        {
            builder.HasIndex(cm => cm.ChatId);

            builder.HasIndex(cm => cm.UserId);
           
            builder.HasIndex(cm => new { cm.ChatId, cm.UserId })
                   .IsUnique();

            builder.HasOne(cm => cm.User)
                   .WithMany(c => c.ChatMembers)
                   .HasForeignKey(cm => cm.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.HasIndex(m => m.ChatId);

            builder.HasIndex(m => m.SenderId);

            builder.HasIndex(m => new { m.ChatId, m.SentAt });

            builder.Property(m => m.Content)
                   .IsRequired()
                   .HasMaxLength(2000);


            builder.HasOne(m => m.Sender)
                   .WithMany()
                   .HasForeignKey(m => m.SenderId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
