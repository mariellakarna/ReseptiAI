using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParameterMatcher.API.Models;
using ParameterMatcher.API.Models.DTOs;
using ParameterMatcher.API.Services;
using System.Text.Json;

namespace ParameterMatcher.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParameterMatchController : Controller
    {
        private readonly AppDbContext _dbContext;
        private readonly ParameterMatchService _parameterMatchService;
        private readonly OpenAIService _openAIService;
        private readonly ILogger<ParameterMatchController> _logger;

        public ParameterMatchController(
            AppDbContext dbContext,
            ParameterMatchService parameterMatchService,
            OpenAIService openAIService,
            ILogger<ParameterMatchController> logger)
        {
            _dbContext = dbContext;
            _parameterMatchService = parameterMatchService;
            _openAIService = openAIService;
            _logger = logger;
        }

        [HttpGet("all-parameters")]
        public async Task<IActionResult> GetAllParameters()
        {
            // haetaan parametrit ja raakaparametrit tietokannasta
            var parameters = await _dbContext.Parameters.AsNoTracking().ToListAsync();
            var rawparameters = await _dbContext.Rawparameters.AsNoTracking().ToListAsync();

            return Ok(new
            {
                Parameters = parameters,
                Rawparameters = rawparameters
            });
        }

        [HttpPost("match")]
        public async Task<ActionResult<ParameterMatchResponse>> MatchParameters(ParameterMatchRequest request)
        {
            // kutsutaan ParameterMatchServicea käsittelemään pyyntö
            try
            {
                _logger.LogInformation("Received parameter matching request with {Count} parameters",
                    request.Parameters.Count);

                var result = await _parameterMatchService.MatchParametersAsync(request);

                _logger.LogInformation("Processed {MatchCount} parameter matches",
                    result.Matches.Count);

                return Ok(result.Matches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing parameter match request: {Message}", ex.Message);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        private object GetJsonElementValue(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.String:
                    return element.GetString() ?? string.Empty;
                case JsonValueKind.Number:
                    if (element.TryGetInt32(out int intValue))
                        return intValue;
                    if (element.TryGetDouble(out double doubleValue))
                        return doubleValue;
                    return 0;
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                case JsonValueKind.Null:
                    return null!;
                case JsonValueKind.Object:
                    var objDict = new Dictionary<string, object>();
                    foreach (var prop in element.EnumerateObject())
                    {
                        objDict[prop.Name] = GetJsonElementValue(prop.Value);
                    }
                    return objDict;
                case JsonValueKind.Array:
                    var list = new List<object>();
                    foreach (var item in element.EnumerateArray())
                    {
                        list.Add(GetJsonElementValue(item));
                    }
                    return list;
                default:
                    return null!;
            }
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("API is working!");
        }
    }
}