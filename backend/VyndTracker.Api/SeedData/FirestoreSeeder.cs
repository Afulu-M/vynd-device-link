using Google.Cloud.Firestore;
using VyndTracker.Api.Models;

namespace VyndTracker.Api.SeedData
{
    /// <summary>
    /// Seeds Firestore database with sample tracker data
    /// </summary>
    public class FirestoreSeeder
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly ILogger<FirestoreSeeder> _logger;
        private const string TRACKERS_COLLECTION = "trackers";

        public FirestoreSeeder(FirestoreDb firestoreDb, ILogger<FirestoreSeeder> logger)
        {
            _firestoreDb = firestoreDb;
            _logger = logger;
        }

        /// <summary>
        /// Seeds the database with sample tracker documents
        /// </summary>
        public async Task SeedAsync()
        {
            _logger.LogInformation("Starting Firestore database seeding...");

            var sampleTrackers = new[]
            {
                new Tracker
                {
                    Imei = "123456789012345",
                    PendingContainerNumber = null,
                    ShipmentId = null,
                    LastUpdated = Timestamp.GetCurrentTimestamp(),
                    Metadata = new Dictionary<string, object>
                    {
                        { "description", "Sample tracker available for linking" },
                        { "createdBy", "seeder" }
                    }
                },
                new Tracker
                {
                    Imei = "222222222222222",
                    PendingContainerNumber = "MSCU1234567",
                    ShipmentId = "SH001",
                    LastUpdated = Timestamp.GetCurrentTimestamp(),
                    Metadata = new Dictionary<string, object>
                    {
                        { "description", "Sample tracker already linked to shipment" },
                        { "createdBy", "seeder" }
                    }
                },
                new Tracker
                {
                    Imei = "111111111111111",
                    PendingContainerNumber = "TGHU9876543",
                    ShipmentId = null,
                    LastUpdated = Timestamp.GetCurrentTimestamp(),
                    Metadata = new Dictionary<string, object>
                    {
                        { "description", "Sample tracker with container but no shipment" },
                        { "createdBy", "seeder" }
                    }
                },
                new Tracker
                {
                    Imei = "333333333333333",
                    PendingContainerNumber = null,
                    ShipmentId = null,
                    LastUpdated = Timestamp.GetCurrentTimestamp(),
                    Metadata = new Dictionary<string, object>
                    {
                        { "description", "Another available tracker" },
                        { "createdBy", "seeder" }
                    }
                }
            };

            try
            {
                // Create documents in a batch for better performance
                WriteBatch batch = _firestoreDb.StartBatch();

                foreach (var tracker in sampleTrackers)
                {
                    var docRef = _firestoreDb.Collection(TRACKERS_COLLECTION).Document(tracker.Imei);
                    batch.Set(docRef, tracker);
                    _logger.LogInformation("Queued tracker {Imei} for creation", tracker.Imei);
                }

                await batch.CommitAsync();
                _logger.LogInformation("Successfully seeded {Count} tracker documents", sampleTrackers.Length);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding Firestore database");
                throw;
            }
        }

        /// <summary>
        /// Checks if the database already has seed data
        /// </summary>
        public async Task<bool> HasSeedDataAsync()
        {
            try
            {
                var query = _firestoreDb.Collection(TRACKERS_COLLECTION)
                    .WhereEqualTo("metadata.createdBy", "seeder")
                    .Limit(1);

                var snapshot = await query.GetSnapshotAsync();
                return snapshot.Documents.Count > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking for seed data");
                return false;
            }
        }
    }
}