using Domains.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pioneersacademy.Domains.Entities
{
    public class Country: BaseEntity<long>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
}
