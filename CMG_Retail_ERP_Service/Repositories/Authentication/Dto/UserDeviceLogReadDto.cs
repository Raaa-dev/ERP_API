using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;

namespace CMG_Retail_ERP_Service.Repositories.Authentication.Dto
{
    public class UserDeviceLogReadDto
    {
        public long Id { get; set; }

        public int UserId { get; set; }

        public DateTime LoginTime { get; set; }

        public DateTime? LogoutTime { get; set; }

        public string? IpAddress { get; set; }

        public string? DeviceType { get; set; }

        public string? DeviceBrand { get; set; }

        public string? DeviceModel { get; set; }

        public string? OsName { get; set; }

        public string? OsVersion { get; set; }

        public string? BrowserName { get; set; }

        public string? BrowserVersion { get; set; }

        public bool IsSuccess { get; set; }

        public string? LocationCountry { get; set; }

        public string? LocationCity { get; set; }

        public string? UserAgent { get; set; }

    }
}
