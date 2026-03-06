using System;
using System.Collections.Generic;
using System.Text;

namespace Pioneersacademy.Domains.Dots.User;

public class AddUserRequest
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public string EmailAddress { get; set; }
    public string Password { get; set; }
}
