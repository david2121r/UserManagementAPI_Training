namespace UserManagementAPI.DTOs.Responses
{
    public class StatisticsResponse
    {
        public int TotalUsers{get;set;}
        public int BannedUsers { get; set; }

        public int UnbannedUsers { get; set; }
        public int Admins { get; set; }
        public int Moderators { get; set; }
        public int Users { get; set; }
        public int RegisteredLast24Hours { get; set; }
        public int RegisteredLast7Days { get; set; }
        
    }
}
