using VyndTracker.Api.DTOs;
using System.Text.RegularExpressions;

namespace VyndTracker.Api.Services
{
    /// <summary>
    /// Mock tracker service for testing without Firestore
    /// </summary>
    public class MockTrackerService : ITrackerService
    {
        private readonly ILogger<MockTrackerService> _logger;
        private static readonly Regex ContainerNumberRegex = new(@"^[A-Z]{4}[0-9]{6}[0-9]$", RegexOptions.Compiled);

        // Mock data for testing
        private static readonly Dictionary<string, (string? ContainerNumber, string? ShipmentId)> MockData = new()
        {
            { "123456789012345", (null, null) },           // Available for linking
            { "111111111111111", ("MSCU1234567", null) },  // Has container but no shipment
            { "222222222222222", ("TGHU9876543", "SH001") }, // Already linked to shipment
            { "333333333333333", (null, null) },           // Available for linking
        };

        public MockTrackerService(ILogger<MockTrackerService> logger)
        {
            _logger = logger;
        }

        public async Task<TrackerResponseDto> GetTrackerByImeiAsync(string imei)
        {
            await Task.Delay(100); // Simulate network delay
            
            _logger.LogInformation("Mock: Looking up tracker with IMEI: {Imei}", imei);

            if (!MockData.ContainsKey(imei))
            {
                return new TrackerResponseDto
                {
                    Imei = imei,
                    Status = TrackerStatus.NotFound,
                    Message = "Tracker not found in database"
                };
            }

            var (containerNumber, shipmentId) = MockData[imei];

            if (!string.IsNullOrEmpty(shipmentId))
            {
                return new TrackerResponseDto
                {
                    Imei = imei,
                    Status = TrackerStatus.AlreadyLinked,
                    PendingContainerNumber = containerNumber,
                    ShipmentId = shipmentId,
                    Message = "Device already linked to shipment. Please ask admin to delink device."
                };
            }

            return new TrackerResponseDto
            {
                Imei = imei,
                Status = TrackerStatus.AvailableForLinking,
                PendingContainerNumber = containerNumber,
                Message = "Tracker is available for container linking"
            };
        }

        public async Task<TrackerResponseDto> LinkContainerAsync(LinkContainerRequestDto request)
        {
            await Task.Delay(200); // Simulate network delay
            
            _logger.LogInformation("Mock: Linking container {ContainerNumber} to tracker {Imei}", 
                request.ContainerNumber, request.Imei);

            if (!IsValidContainerNumber(request.ContainerNumber))
            {
                throw new ArgumentException("Invalid container number format");
            }

            if (!MockData.ContainsKey(request.Imei))
            {
                throw new InvalidOperationException("Tracker not found");
            }

            var (_, shipmentId) = MockData[request.Imei];
            if (!string.IsNullOrEmpty(shipmentId))
            {
                throw new InvalidOperationException("Tracker is already linked to a shipment");
            }

            // Update mock data
            MockData[request.Imei] = (request.ContainerNumber.ToUpper(), null);

            return new TrackerResponseDto
            {
                Imei = request.Imei,
                Status = TrackerStatus.SuccessfullyLinked,
                PendingContainerNumber = request.ContainerNumber.ToUpper(),
                Message = "Container successfully linked to tracker"
            };
        }

        public bool IsValidContainerNumber(string containerNumber)
        {
            if (string.IsNullOrWhiteSpace(containerNumber))
            {
                return false;
            }

            return ContainerNumberRegex.IsMatch(containerNumber);
        }
    }
}