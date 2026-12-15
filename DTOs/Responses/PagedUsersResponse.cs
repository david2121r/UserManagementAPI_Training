namespace UserManagementAPI.DTOs.Responses
{
    public class PagedUsersResponse
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalUsers { get; set; }
        public int TotalPages { get; set; }
        public List<UserResponse> Users { get; set; } = new();
    }
}
