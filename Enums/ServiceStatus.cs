namespace UserManagementAPI.Enums
{
    public class ServiceStatus
    {
        public enum ServiceStatus {
            Success,
            InvalidData,
            NotFound,
            Conflict,
            Unauthorized,
            Forbidden
        }
    }
}
