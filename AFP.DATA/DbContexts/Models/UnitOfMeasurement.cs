using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class UnitOfMeasurement
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Abbreviation { get; set; }

    public string? Description { get; set; }
}
