using System;
using System.Collections.Generic;

namespace ParameterMatcher.API.Models;

public partial class Rawparameter
{
    public int Id { get; set; }

    public string ParameterName { get; set; } = null!;

    public int? ParameterId { get; set; }

    public virtual Parameter? Parameter { get; set; }
}
