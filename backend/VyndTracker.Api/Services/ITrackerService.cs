using VyndTracker.Api.DTOs;

namespace VyndTracker.Api.Services
{
    /// <summary>
    /// Interface for tracker-related operations
    /// </summary>
    public interface ITrackerService
    {
        /// <summary>
        /// Retrieves tracker information by IMEI
        /// </summary>
        /// <param name="imei">IMEI number of the tracker</param>
        /// <returns>Tracker response with current status</returns>
        Task<TrackerResponseDto> GetTrackerByImeiAsync(string imei);

        /// <summary>
        /// Links a container number to a tracker
        /// </summary>
        /// <param name="request">Container linking request</param>
        /// <returns>Updated tracker response</returns>
        Task<TrackerResponseDto> LinkContainerAsync(LinkContainerRequestDto request);

        /// <summary>
        /// Validates if a container number format is correct
        /// </summary>
        /// <param name="containerNumber">Container number to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        bool IsValidContainerNumber(string containerNumber);
    }
}