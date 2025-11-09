using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OtelierFunctionHotelBooking.Data;
using System.Net;

namespace OtelierFunctionHotelBooking.Functions
{
    public class GetBookingsFunction
    {
        private readonly AppDbContext _db;
        private readonly ILogger<GetBookingsFunction> _logger;

        public GetBookingsFunction(AppDbContext db, ILogger<GetBookingsFunction> logger)
        {
            _db = db;
            _logger = logger;
        }

        [Function("GetBookings")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "hotels/{hotelId:int}/bookings")] HttpRequestData req,
            int hotelId)
        {
            try
            {
                var query = _db.Bookings.AsNoTracking().Where(b => b.HotelId == hotelId);
                var qs = System.Web.HttpUtility.ParseQueryString(req.Url.Query);

                // Parse optional query parameters as UTC
                DateTime? startDate = null;
                DateTime? endDate = null;

                if (DateTime.TryParse(qs["startDate"], out var start))
                    startDate = DateTime.SpecifyKind(start, DateTimeKind.Utc);

                if (DateTime.TryParse(qs["endDate"], out var end))
                    endDate = DateTime.SpecifyKind(end, DateTimeKind.Utc);

                // Filter by date range without calling ToUniversalTime() on DB fields
                if (startDate.HasValue)
                    query = query.Where(b => b.CheckOutDate >= startDate.Value);
                if (endDate.HasValue)
                    query = query.Where(b => b.CheckInDate <= endDate.Value);

                var result = await query.ToListAsync();

                var res = req.CreateResponse(HttpStatusCode.OK);
                await res.WriteAsJsonAsync(result);
                return res;
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, $"Error fetching bookings for hotelId {hotelId}");

                // Return detailed error in response for debugging
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync($"Internal Server Error: {ex.Message}");
                return errorResponse;
            }
        }
    }
}
