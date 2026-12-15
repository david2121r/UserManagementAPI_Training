using System.Data;
using UserManagementAPI.Enums;

namespace UserManagementAPI.DTOs.Requests
{
    public class ChangeRoleRequest
    {
        public Role role { get; set; }
    }
}
