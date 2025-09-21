using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int ChatId { get; set; }

        public string SenderId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }

        public Chat Chat { get; set; }
        public ApplicationUser Sender { get; set; }
    }
}
