import { Routes } from '@angular/router';
import { TrackerLinkComponent } from './components/tracker-link/tracker-link.component';

export const routes: Routes = [
  {
    path: ':imei',
    component: TrackerLinkComponent,
    title: 'Tracker - Link Container'
  },
  {
    path: '',
    redirectTo: '/123456789012345', // Default IMEI for testing
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: '/123456789012345' // Fallback route
  }
];
