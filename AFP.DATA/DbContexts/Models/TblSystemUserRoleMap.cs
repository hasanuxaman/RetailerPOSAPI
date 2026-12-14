using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblSystemUserRoleMap
{
    public long IntSystemUserRoleMapId { get; set; }

    public long IntUserId { get; set; }

    public long IntSysRoleId { get; set; }

    public bool IsActive { get; set; }
}
