using Microsoft.EntityFrameworkCore;
using ParameterMatcher.API.Models;
using ParameterMatcher.API.Models.DTOs;
using System.Text.RegularExpressions;

namespace ParameterMatcher.API.Services
{
    public class ParameterMatchService
    {
        
        private readonly AppDbContext _dbContext;
        private readonly OpenAIService _openAIService;
        private readonly ILogger<ParameterMatchService> _logger;
        private readonly string? _apiKey;

        public ParameterMatchService(
            AppDbContext dbContext,
            OpenAIService openAIService,
            ILogger<ParameterMatchService> logger,
            IConfiguration configuration)
        {
            _dbContext = dbContext;
            _openAIService = openAIService;
            _logger = logger;
            _apiKey = configuration["OpenAI:ApiKey"];
        }

        // tallentaa parametrivariantin jos sitä ei vielä ole
        public async Task<bool> SaveParameterVariantAsync(int parameterId, string variantName, string? addedBy)
        {
            // normalisoidaan variantin nimi vertailua varten
            var normalizedVariant = variantName.Trim().ToLower();

            // tarkistetaan, onko variantti jo olemassa
            bool exists = await _dbContext.Parametervariants
                .AnyAsync(v => v.ParameterId == parameterId && v.VariantName.ToLower() == normalizedVariant);

            if (exists)
                return false;

            var newVariant = new Parametervariant
            {
                ParameterId = parameterId,
                VariantName = variantName.Trim(),
                AddedBy = addedBy
            };

            // lisätään tietokantaan uusi variantti
            _dbContext.Parametervariants.Add(newVariant);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Added new parameter variant: {VariantName} for ParameterId {ParameterId} by {AddedBy}",
            newVariant.VariantName, newVariant.ParameterId, newVariant.AddedBy);

            return true;
        }

        public async Task<ParameterMatchResponse> MatchParametersAsync(ParameterMatchRequest request)
        {
            var parameters = await _dbContext.Parameters.ToListAsync();

            var rawparameters = request.Rawparameters;

            var response = new ParameterMatchResponse
            {
                Matches = []
            };

            foreach (var raw in rawparameters)
            {
                var aiMatch = await _openAIService.FindSimilarParameterAsync(
                    new List<Rawparameter> { raw }, parameters);

                var match = new ParameterMatch
                {
                    Original = new OriginalParameter
                    {
                        parameter = raw.ParameterName,
                        AdditionalProperties = new Dictionary<string, object>()
                    },
                    IsAlso = new MappedParameter()
                };

                if (!string.IsNullOrEmpty(aiMatch))
                {
                    var matchedParam = parameters.FirstOrDefault(p =>
                        p.Parametername.Equals(aiMatch, StringComparison.OrdinalIgnoreCase));

                    if (matchedParam != null)
                    {
                        match.IsAlso.parameter = matchedParam.Parametername;

                        // tarkistetaan onko duplikaatteja ennen lisäämistä
                        var normalizedVariant = raw.ParameterName.Trim().ToLower();
                        bool exists = await _dbContext.Parametervariants
                            .AnyAsync(v => v.ParameterId == matchedParam.ParameterId &&
                                           v.VariantName.Trim().ToLower() == normalizedVariant);

                        if (!exists)
                        {
                            _dbContext.Parametervariants.Add(new Parametervariant
                            {
                                VariantName = raw.ParameterName.Trim(),
                                ParameterId = matchedParam.ParameterId,
                                AddedBy = request.AddedBy
                            });

                            await _dbContext.SaveChangesAsync();

                            _logger.LogInformation("Added new parameter variation mapping: {Variation} -> {Parameter}",
                                raw.ParameterName, matchedParam.Parametername);
                        }
                    }
                }

                response.Matches.Add(match);
            }

            return response;
        }
    }
}
