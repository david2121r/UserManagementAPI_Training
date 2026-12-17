using UserManagementAPI.Enums;

namespace UserManagementAPI.Results
{
    public class ServiceResult<T>
    {
        public ServiceStatus Status {get;}
        public T? Data {get;}
        public string? Error {get;}

        public ServiceResult(ServiceStatus status, T? data, string? error = null) {
            Status = status;
            Data = data;
            Error = error;
        }
    }
}
