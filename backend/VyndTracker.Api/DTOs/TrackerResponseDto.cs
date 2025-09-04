namespace VyndTracker.Api.DTOs
{
    /// <summary>
    /// Response DTO for tracker lookup operations
    /// </summary>
    public class TrackerResponseDto
    {
        /// <summary>
        /// IMEI number of the tracker
        /// </summary>
        public string Imei { get; set; } = string.Empty;

        /// <summary>
        /// Current status of the tracker
        /// </summary>
        public TrackerStatus Status { get; set; }

        /// <summary>
        /// Current container number (if any)
        /// </summary>
        public string? PendingContainerNumber { get; set; }

        /// <summary>
        /// Shipment ID if already linked
        /// </summary>
        public string? ShipmentId { get; set; }

        /// <summary>
        /// Message describing the current state
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// Possible states of a tracker
    /// </summary>
    public enum TrackerStatus
    {
        /// <summary>
        /// Tracker not found in database
        /// </summary>
        NotFound,

        /// <summary>
        /// Tracker is already linked to a shipment
        /// </summary>
        AlreadyLinked,

        /// <summary>
        /// Tracker is available for linking to a container
        /// </summary>
        AvailableForLinking,

        /// <summary>
        /// Tracker has been successfully linked to a container
        /// </summary>
        SuccessfullyLinked
    }
}