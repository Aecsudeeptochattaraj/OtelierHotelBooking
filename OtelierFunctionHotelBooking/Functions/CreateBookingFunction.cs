using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OtelierFunctionHotelBooking.Data;
using OtelierFunctionHotelBooking.Middleware;
using OtelierFunctionHotelBooking.Models;
using OtelierFunctionHotelBooking.Services;
using System.Net;
using System.Security.Claims;

namespace OtelierFunctionHotelBooking.Functions
{
    public class CreateBookingFunction
    {
        private readonly AppDbContext _dbContext;
        private readonly RealJwtValidator _jwtValidator;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;

        public CreateBookingFunction(
            AppDbContext dbContext,
            RealJwtValidator jwtValidator,
            EmailService emailService,
            IConfiguration configuration)
        {
            _dbContext = dbContext;
            _jwtValidator = jwtValidator;
            _emailService = emailService;
            _configuration = configuration;
        }

        [Function("CreateBooking")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "hotels/{hotelId:int}/bookings")] HttpRequestData request,
            int hotelId)
        {
            var response = request.CreateResponse();

            try
            {
                // 1. Check Authorization header
                if (!request.Headers.TryGetValues("Authorization", out var authHeaders))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync("Missing Authorization header.");
                    return response;
                }

                var token = authHeaders.FirstOrDefault()?.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

                // 2. Validate JWT token
                var userClaims = await _jwtValidator.ValidateTokenAsync(token);
                if (userClaims == null)
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync("Invalid JWT token.");
                    return response;
                }

                // 3. Identify the user
                var userId = userClaims.FindFirstValue(ClaimTypes.Email)
                             ?? userClaims.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? userClaims.FindFirstValue("sub")
                             ?? "unknown";

                // 4. Get user roles from database
                var userRoles = await _dbContext.userroles
                    .Where(r => r.UserId == "bob@hotel.com")
                    .Select(r => r.Role)
                    .ToListAsync();

                if (!userRoles.Contains("staff") && !userRoles.Contains("reception"))
                {
                    response.StatusCode = HttpStatusCode.Forbidden;
                    await response.WriteStringAsync("You are not authorized to create bookings.");
                    return response;
                }

                // 5. Read booking details from request body
                var bookingRequest = await request.ReadFromJsonAsync<Bookings>();
                if (bookingRequest == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Invalid booking payload.");
                    return response;
                }

                // 6. Validate check-in and check-out dates
                bookingRequest.CheckInDate = bookingRequest.CheckInDate.ToUniversalTime();
                bookingRequest.CheckOutDate = bookingRequest.CheckOutDate.ToUniversalTime();
                if (bookingRequest.CheckInDate >= bookingRequest.CheckOutDate)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("CheckOutDate must be after CheckInDate.");
                    return response;
                }

                // 7. Check for existing booking conflicts
                bool hasConflict = await _dbContext.Bookings.AnyAsync(b =>
                    b.HotelId == hotelId &&
                    b.CheckInDate < bookingRequest.CheckOutDate &&
                    bookingRequest.CheckInDate < b.CheckOutDate);

                if (hasConflict)
                {
                    response.StatusCode = HttpStatusCode.Conflict;
                    await response.WriteStringAsync("Booking conflict for requested dates.");
                    return response;
                }

                // 8. Save the new booking
                bookingRequest.HotelId = hotelId;
                bookingRequest.CreatedBy = userId;

                _dbContext.Bookings.Add(bookingRequest);
                await _dbContext.SaveChangesAsync();

                // Send notification email
                var supportEmail = _configuration["SupportEmail"] ?? "support@otelier.com";
                var subject = $"New Booking Created (Hotel ID: {hotelId})";
                var body = $"Booking ID: {bookingRequest.BookingId}\n" +
                           $"Guest: {bookingRequest.GuestName}\n" +
                           $"Check-In: {bookingRequest.CheckInDate}\n" +
                           $"Check-Out: {bookingRequest.CheckOutDate}\n" +
                           $"Created By: {bookingRequest.CreatedBy}";

                await _emailService.SendEmailAsync(supportEmail, subject, body);

                response.StatusCode = HttpStatusCode.Created;
                await response.WriteAsJsonAsync(bookingRequest);
                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync($"Error: {ex.Message}");
                return response;
            }
        }
    }
}
