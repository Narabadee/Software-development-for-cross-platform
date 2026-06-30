namespace ProductApi.Models
{
    public class USERS
    {
        public int user_id { get; set; }
        public required string username { get; set; }
        public required string role { get; set; }
        public required string full_name { get; set; }
        public required string email { get; set; }
        public required string phone { get; set; }
    }
}
