# Firestore Setup Guide

## Prerequisites
1. Google Cloud Project with Firestore enabled
2. Service account with Firestore permissions

## Setup Steps

### 1. Create Google Cloud Project
1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Create a new project or select existing one
3. Enable Firestore API
4. Set up Firestore in Native mode

### 2. Create Service Account
1. Go to IAM & Admin > Service Accounts
2. Create a new service account
3. Grant the following roles:
   - Cloud Datastore User
   - Firebase Admin (if using Firebase Console)

### 3. Generate Service Account Key
1. Click on the service account
2. Go to Keys tab
3. Create new key (JSON format)
4. Download the JSON file

### 4. Configure Application Settings

Update `appsettings.json`:
```json
{
  "FirestoreSettings": {
    "ProjectId": "your-project-id",
    "CredentialsPath": "path/to/service-account-key.json"
  }
}
```

Or use environment variables:
- `FIRESTORE_PROJECT_ID`
- `GOOGLE_APPLICATION_CREDENTIALS` (path to JSON key file)

### 5. Firestore Database Structure

The application expects a collection named `trackers` with documents structured as:

```json
{
  "imei": "123456789012345",
  "pendingContainerNumber": "ABCD1234567",
  "shipmentId": null,
  "lastUpdated": "2024-01-01T00:00:00Z",
  "metadata": {}
}
```

### 6. Sample Data Creation

You can create test documents in Firestore Console:

**Document ID**: `123456789012345` (15-digit IMEI)
**Fields**:
- `imei` (string): `123456789012345`
- `pendingContainerNumber` (string): null or container number
- `shipmentId` (string): null or shipment ID
- `lastUpdated` (timestamp): current timestamp
- `metadata` (map): empty object

### 7. Security Rules

For development, you can use these Firestore rules:

```javascript
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    match /trackers/{imei} {
      allow read, update: if request.auth != null || true; // Allow for development
    }
  }
}
```

### 8. Testing Connection

You can test the connection by running the API and calling:
- `GET /api/tracker/{imei}` - to check if a tracker exists
- `POST /api/tracker/link-container` - to link a container

### 9. Production Considerations

For production:
1. Use proper authentication and authorization
2. Set up proper Firestore security rules
3. Use environment variables for configuration
4. Enable audit logging
5. Set up monitoring and alerting

## Environment Variables for Azure

When deploying to Azure, set these environment variables:
- `FirestoreSettings__ProjectId`
- `FirestoreSettings__CredentialsPath` or use Azure Key Vault

## Troubleshooting

1. **Authentication Error**: Ensure service account key is properly configured
2. **Permission Denied**: Check Firestore security rules and service account permissions
3. **Project Not Found**: Verify project ID in configuration
4. **Collection Not Found**: Ensure Firestore is initialized and collection exists