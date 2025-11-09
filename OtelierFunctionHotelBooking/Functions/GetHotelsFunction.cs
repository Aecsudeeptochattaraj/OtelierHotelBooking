using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OtelierFunctionHotelBooking.Data;
using System.Net;

namespace OtelierFunctionHotelBooking.Functions
{
    public class GetHotelsFunction
    {
        private readonly AppDbContext _db;
        private readonly ILogger<GetHotelsFunction> _logger;

        public GetHotelsFunction(AppDbContext db, ILogger<GetHotelsFunction> logger)
        {
            _db = db;
            _logger = logger;
        }

        [Function("GetHotels")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "hotels")] HttpRequestData req)
        {
            var response = req.CreateResponse();

            try
            {
                _logger.LogInformation("Fetching all hotels from the database...");

                var hotels = await _db.hotels.AsNoTracking().ToListAsync();

                if (hotels == null || !hotels.Any())
                {
                    _logger.LogWarning("No hotels found in the database.");
                    response.StatusCode = HttpStatusCode.NotFound;
                    await response.WriteAsJsonAsync(new { message = "No hotels found." });
                    return response;
                }

                response.StatusCode = HttpStatusCode.OK;
                await response.WriteAsJsonAsync(hotels);
                _logger.LogInformation($"Returned {hotels.Count} hotel(s).");

                return response;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while retrieving hotels.");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteAsJsonAsync(new { error = "Database error occurred.", details = dbEx.Message });
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while retrieving hotels.");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteAsJsonAsync(new { error = "An unexpected error occurred.", details = ex.Message });
                return response;
            }
        }
    }
}
