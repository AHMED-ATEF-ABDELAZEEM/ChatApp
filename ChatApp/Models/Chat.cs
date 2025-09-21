using ChatApp.Enums;

namespace ChatApp.Models
{
    public class Chat
    {
        public int Id { get; set; }
        public ChatType Type { get; set; } // Private, Group

        public DateTime CreatedAt { get; set; }
        public ICollection<ChatMember> ChatMembers { get; set; } = [];
        public ICollection<Message> Messages { get; set; } = [];
    }
}
