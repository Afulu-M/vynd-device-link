# Link Tracker - Container Linking App

A full-stack application for linking IoT tracker devices to shipping containers, built with Angular frontend and .NET Core backend, deployed on Azure Static Web Apps.

## Features

- **QR Code Integration**: Access tracker by IMEI via URL (e.g., `app.com/{imei}`)
- **Container Number Validation**: ISO 6346 format validation for container numbers
- **Real-time Firestore Database**: Connected to Google Cloud Firestore
- **Three Tracker States**:
  - Not Found: Tracker IMEI doesn't exist
  - Already Linked: Tracker is linked to a shipment
  - Available for Linking: Ready to link with container number
- **Mobile-First Design**: Responsive UI optimized for mobile devices
- **Azure Static Web Apps**: Serverless deployment with automatic CI/CD

## Tech Stack

### Frontend
- Angular 19 (Standalone Components)
- TypeScript
- SCSS for styling
- Reactive Forms
- HTTP Client for API communication

### Backend  
- .NET Core 8 Web API
- Google Cloud Firestore
- Dependency Injection
- CORS enabled for frontend

### Deployment
- Azure Static Web Apps
- GitHub Actions CI/CD
- Node.js 20 & .NET 8 runtime

## Local Development

### Prerequisites
- Node.js 20+
- .NET 8 SDK
- Google Cloud Firestore project
- Service account credentials JSON file

### Setup

1. **Frontend Setup**
   ```bash
   cd frontend/vynd-tracker-app
   npm install
   ng serve --port 4300
   ```

2. **Backend Setup**
   ```bash
   cd backend/VyndTracker.Api
   dotnet restore
   dotnet run
   ```

### Testing URLs
- Frontend: `http://localhost:4300/{imei}`
- Backend API: `http://localhost:5162/api/tracker/{imei}`
- Seed data: `http://localhost:5162/api/seed/trackers`

## Azure Deployment Steps

### 1. Create GitHub Repository
```bash
# Initialize git and push to GitHub
git add .
git commit -m "Initial commit: Link Tracker container linking app"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git
git push -u origin main
```

### 2. Create Azure Static Web App
1. Go to Azure Portal → Static Web Apps → Create
2. Connect to your GitHub repository
3. Set build configuration:
   - **Build presets**: Angular
   - **App location**: `/frontend/vynd-tracker-app`
   - **API location**: `/backend/VyndTracker.Api`
   - **Output location**: `dist/vynd-tracker-app/browser`

### 3. Configure Environment Variables in Azure
Add these in Azure Static Web Apps → Configuration:
- `FirestoreSettings__ProjectId`: `vynd-dev-82e0b`
- `GOOGLE_APPLICATION_CREDENTIALS`: Your service account JSON content

### 4. GitHub Actions Secret
Azure will automatically add `AZURE_STATIC_WEB_APPS_API_TOKEN` to your GitHub repository secrets.

## API Endpoints

### Tracker Management
- `GET /api/tracker/{imei}` - Get tracker by IMEI
- `POST /api/tracker/link` - Link container to tracker

### Database Seeding  
- `POST /api/seed/trackers` - Seed sample tracker data
- `GET /api/seed/status` - Check if seed data exists

## Container Number Validation

Follows ISO 6346 standard:
- **Format**: 4 letters + 7 digits (e.g., `ABCD1234567`)
- **Examples**: `MSCU1234567`, `TGHU9876543`

## Sample Tracker IMEIs for Testing
- `123456789012345` - Available for linking
- `222222222222222` - Already linked to shipment SH001  
- `111111111111111` - Has container TGHU9876543, no shipment
- `333333333333333` - Available for linking

## Troubleshooting

1. **CORS Errors**: Check frontend URL is allowed in backend CORS policy
2. **Firestore Connection**: Verify service account credentials and project ID
3. **Build Failures**: Ensure Node.js 20 and .NET 8 are correctly configured
4. **Favicon Not Loading**: Clear browser cache or try incognito mode