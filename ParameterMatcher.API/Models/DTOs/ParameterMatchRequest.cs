using ParameterMatcher.API.Models;

namespace ParameterMatcher.API.Models.DTOs
{
    public class ParameterMatchRequest
    {
        public List<Parameter> Parameters { get; set; } = new();
        public List<Rawparameter> Rawparameters { get; set; } = new();
        public string? AddedBy { get; set; }
    }
}
