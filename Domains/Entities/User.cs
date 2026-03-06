using Domains.Entities;
using Pioneersacademy.Domains.Enums;

namespace Pioneersacademy.Domains.Entities;

public class UserInfo : BaseEntity<Guid>
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public UserTypeEnum UserType { get; set; }
    public string EmailAddress { get; set; }
    public string Password { get; set; }
}
