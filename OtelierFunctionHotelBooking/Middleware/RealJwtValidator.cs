using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;

namespace OtelierFunctionHotelBooking.Middleware
{
    public class RealJwtValidator
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public RealJwtValidator(IConfiguration config, HttpClient httpClient)
        {
            _config = config;
            _httpClient = httpClient;
        }

        public async Task<ClaimsPrincipal?> ValidateTokenAsync(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            try
            {
                var domain = _config["Jwt:Issuer"];     
                var audience = _config["Jwt:Audience"]; 
                var jwksUrl = $"{domain.TrimEnd('/')}/.well-known/jwks.json";

                // Download Auth0 public keys (JWKS)
                var jwks = await _httpClient.GetFromJsonAsync<JsonWebKeySet>(jwksUrl);

                var validationParams = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = domain,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKeys = jwks.Keys //Use Auth0's public keys
                };

                var handler = new JwtSecurityTokenHandler();
                var principal = handler.ValidateToken(token, validationParams, out var validatedToken);

                return principal;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JWT validation failed: {ex.Message}");
                return null;
            }
        }
    }
}
