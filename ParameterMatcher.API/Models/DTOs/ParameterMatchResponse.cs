namespace ParameterMatcher.API.Models.DTOs
{
    public class ParameterMatchResponse
    {
        public List<ParameterMatch> Matches { get; set; } = new List<ParameterMatch>();
    }
}
