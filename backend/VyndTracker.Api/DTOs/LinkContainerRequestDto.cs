using System.ComponentModel.DataAnnotations;

namespace VyndTracker.Api.DTOs
{
    /// <summary>
    /// Request DTO for linking a container to a tracker
    /// </summary>
    public class LinkContainerRequestDto
    {
        /// <summary>
        /// IMEI number of the tracker to link
        /// </summary>
        [Required(ErrorMessage = "IMEI is required")]
        [RegularExpression(@"^\d{15}$", ErrorMessage = "IMEI must be exactly 15 digits")]
        public string Imei { get; set; } = string.Empty;

        /// <summary>
        /// Container number to link to the tracker
        /// </summary>
        [Required(ErrorMessage = "Container number is required")]
        [RegularExpression(@"^[A-Z]{4}[0-9]{6}[0-9]$", ErrorMessage = "Invalid container number format. Expected format: ABCD1234567 (4 letters + 7 digits)")]
        public string ContainerNumber { get; set; } = string.Empty;
    }
}