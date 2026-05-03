namespace SarvSandesh.Application.DTOs
{
    public class EmailDto
    {
        public string Subject { get; set; } = "";
        public string From { get; set; } = "";
        public DateTime Date { get; set; }
        public string ConversationId { get; set; } = default!;
    }
}