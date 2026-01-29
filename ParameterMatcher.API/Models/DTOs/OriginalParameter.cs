namespace ParameterMatcher.API.Models.DTOs
{
    public class OriginalParameter
    {
        public string? parameter { get; set; }

        public Dictionary<string, object> AdditionalProperties { get; set; } = new Dictionary<string, object>();
    }
}
