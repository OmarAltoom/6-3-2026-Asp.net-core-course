using System;
using System.Collections.Generic;
using System.Text;

namespace Pioneersacademy.Domains.Dots.User
{
    public class LoginRequest
    {
        public string EmailAddress { get; set; }
        public string Password { get; set; }
    }
}
