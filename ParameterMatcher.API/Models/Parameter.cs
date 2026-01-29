using System;
using System.Collections.Generic;

namespace ParameterMatcher.API.Models;

public partial class Parameter
{
    public int ParameterId { get; set; }

    public string Parametername { get; set; } = null!;

    public virtual ICollection<Parametervariant> Parametervariants { get; set; } = new List<Parametervariant>();

    public virtual ICollection<Rawparameter> Rawparameters { get; set; } = new List<Rawparameter>();
}
