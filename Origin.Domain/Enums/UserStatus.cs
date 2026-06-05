using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Origin.Domain.Enums;

public enum UserStatus
{
    [Description("فعال")]
    Active,
    [Description("غیرفعال")]
    Inactive,
    [Description("در انتظار فعال سازی")]
    WaitVerify,
    [Description("مسدود")]
    Ban
}
