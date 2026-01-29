using System;
using System.Collections.Generic;

namespace ParameterMatcher.API.Models;

public partial class Parametervariant
{
    public int Id { get; set; }

    public string VariantName { get; set; } = null!;

    public int ParameterId { get; set; }

    public string? AddedBy { get; set; }

    public virtual Parameter Parameter { get; set; } = null!;
}
