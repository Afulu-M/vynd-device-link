using Google.Cloud.Firestore;
using VyndTracker.Api.DTOs;
using VyndTracker.Api.Models;
using System.Text.RegularExpressions;

namespace VyndTracker.Api.Services
{
    /// <summary>
    /// Service for managing tracker operations with Firestore
    /// </summary>
    public class TrackerService : ITrackerService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly ILogger<TrackerService> _logger;
        private const string TRACKERS_COLLECTION = "trackers";
        private static readonly Regex ContainerNumberRegex = new(@"^[A-Z]{4}[0-9]{6}[0-9]$", RegexOptions.Compiled);

        /// <summary>
        /// Initializes a new instance of TrackerService
        /// </summary>
        /// <param name="firestoreDb">Firestore database instance</param>
        /// <param name="logger">Logger instance</param>
        public TrackerService(FirestoreDb firestoreDb, ILogger<TrackerService> logger)
        {
            _firestoreDb = firestoreDb;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves tracker information by IMEI from Firestore
        /// </summary>
        /// <param name="imei">IMEI number of the tracker</param>
        /// <returns>Tracker response with current status</returns>
        public async Task<TrackerResponseDto> GetTrackerByImeiAsync(string imei)
        {
            try
            {
                _logger.LogInformation("Looking up tracker with IMEI: {Imei}", imei);

                var docRef = _firestoreDb.Collection(TRACKERS_COLLECTION).Document(imei);
                var snapshot = await docRef.GetSnapshotAsync();

                if (!snapshot.Exists)
                {
                    _logger.LogWarning("Tracker not found for IMEI: {Imei}", imei);
                    return new TrackerResponseDto
                    {
                        Imei = imei,
                        Status = TrackerStatus.NotFound,
                        Message = "Tracker not found in database"
                    };
                }

                var tracker = snapshot.ConvertTo<Tracker>();

                // Check if tracker is already linked to a shipment
                if (!string.IsNullOrEmpty(tracker.ShipmentId))
                {
                    _logger.LogInformation("Tracker {Imei} is already linked to shipment {ShipmentId}", imei, tracker.ShipmentId);
                    return new TrackerResponseDto
                    {
                        Imei = imei,
                        Status = TrackerStatus.AlreadyLinked,
                        ShipmentId = tracker.ShipmentId,
                        PendingContainerNumber = tracker.PendingContainerNumber,
                        Message = "Device already linked to shipment. Please ask admin to delink device."
                    };
                }

                // Tracker is available for linking
                _logger.LogInformation("Tracker {Imei} is available for linking", imei);
                return new TrackerResponseDto
                {
                    Imei = imei,
                    Status = TrackerStatus.AvailableForLinking,
                    PendingContainerNumber = tracker.PendingContainerNumber,
                    Message = "Tracker is available for container linking"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tracker with IMEI: {Imei}", imei);
                throw;
            }
        }

        /// <summary>
        /// Links a container number to a tracker in Firestore
        /// </summary>
        /// <param name="request">Container linking request</param>
        /// <returns>Updated tracker response</returns>
        public async Task<TrackerResponseDto> LinkContainerAsync(LinkContainerRequestDto request)
        {
            try
            {
                _logger.LogInformation("Linking container {ContainerNumber} to tracker {Imei}", 
                    request.ContainerNumber, request.Imei);

                if (!IsValidContainerNumber(request.ContainerNumber))
                {
                    _logger.LogWarning("Invalid container number format: {ContainerNumber}", request.ContainerNumber);
                    throw new ArgumentException("Invalid container number format");
                }

                var docRef = _firestoreDb.Collection(TRACKERS_COLLECTION).Document(request.Imei);
                
                // Use transaction to ensure data consistency
                var result = await _firestoreDb.RunTransactionAsync(async transaction =>
                {
                    var snapshot = await transaction.GetSnapshotAsync(docRef);
                    
                    if (!snapshot.Exists)
                    {
                        throw new InvalidOperationException("Tracker not found");
                    }

                    var tracker = snapshot.ConvertTo<Tracker>();

                    // Verify tracker is not already linked to a shipment
                    if (!string.IsNullOrEmpty(tracker.ShipmentId))
                    {
                        throw new InvalidOperationException("Tracker is already linked to a shipment");
                    }

                    // Update the pending container number
                    var updates = new Dictionary<string, object>
                    {
                        { "pendingContainerNumber", request.ContainerNumber },
                        { "lastUpdated", Timestamp.GetCurrentTimestamp() }
                    };

                    transaction.Update(docRef, updates);

                    return new TrackerResponseDto
                    {
                        Imei = request.Imei,
                        Status = TrackerStatus.SuccessfullyLinked,
                        PendingContainerNumber = request.ContainerNumber,
                        ShipmentId = tracker.ShipmentId,
                        Message = "Container successfully linked to tracker"
                    };
                });

                _logger.LogInformation("Successfully linked container {ContainerNumber} to tracker {Imei}", 
                    request.ContainerNumber, request.Imei);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking container {ContainerNumber} to tracker {Imei}", 
                    request.ContainerNumber, request.Imei);
                throw;
            }
        }

        /// <summary>
        /// Validates container number format using ISO 6346 standard
        /// Container format: 4 letters + 6 digits + 1 check digit
        /// </summary>
        /// <param name="containerNumber">Container number to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public bool IsValidContainerNumber(string containerNumber)
        {
            if (string.IsNullOrWhiteSpace(containerNumber))
            {
                return false;
            }

            // Basic format check: 4 letters + 7 digits
            if (!ContainerNumberRegex.IsMatch(containerNumber))
            {
                return false;
            }

            // Additional validation can be added here for check digit calculation
            // For now, we'll use basic format validation
            return true;
        }
    }
}