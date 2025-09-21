using ChatApp.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class ChatMember
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public string UserId { get; set; }
        public ChatMemberRole Role { get; set; } // Admin, Member
        public DateTime JoinedAt { get; set; }

        public Chat Chat { get; set; }
        public ApplicationUser User { get; set; }
    }
}
