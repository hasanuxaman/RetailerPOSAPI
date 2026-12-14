using System;
using System.Collections.Generic;

namespace ALF_Fusion.DbContextsOldERP.ModelsOldERP;

public partial class LiClasses
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public string? ClassDescription { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? BClass { get; set; }

    public int? GroupId { get; set; }

    public virtual ICollection<LiBookInformation> LiBookInformation { get; set; } = new List<LiBookInformation>();
}
