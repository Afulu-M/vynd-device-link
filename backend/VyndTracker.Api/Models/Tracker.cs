using Google.Cloud.Firestore;

namespace VyndTracker.Api.Models
{
    /// <summary>
    /// Represents a tracking device stored in Firestore
    /// </summary>
    [FirestoreData]
    public class Tracker
    {
        /// <summary>
        /// IMEI number of the tracker device (document ID)
        /// </summary>
        [FirestoreProperty("imei")]
        public string Imei { get; set; } = string.Empty;

        /// <summary>
        /// Container number that this tracker is linked to (if any)
        /// </summary>
        [FirestoreProperty("pendingContainerNumber")]
        public string? PendingContainerNumber { get; set; }

        /// <summary>
        /// Shipment ID if the tracker is already linked to a shipment
        /// </summary>
        [FirestoreProperty("shipmentId")]
        public string? ShipmentId { get; set; }

        /// <summary>
        /// Timestamp when the tracker was last updated
        /// </summary>
        [FirestoreProperty("lastUpdated")]
        public Timestamp? LastUpdated { get; set; }

        /// <summary>
        /// Additional metadata or configuration for the tracker
        /// </summary>
        [FirestoreProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
    }
}