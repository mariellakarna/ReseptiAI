namespace ParameterMatcher.API.Models.DTOs
{
    public class ParameterMatch
    {
        public OriginalParameter Original { get; set; } = new OriginalParameter();
        public MappedParameter IsAlso { get; set; } = new MappedParameter();
    }
}
