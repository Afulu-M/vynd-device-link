import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, retry } from 'rxjs/operators';
import { ITracker, ILinkContainerRequest, IApiError } from '../models/tracker.interface';
import { environment } from '../../environments/environment';

/**
 * Service for tracker-related API operations
 */
@Injectable({
  providedIn: 'root'
})
export class TrackerService {
  private readonly apiUrl = `${environment.apiUrl}/api/tracker`;

  constructor(private http: HttpClient) {}

  /**
   * Retrieves tracker information by IMEI
   * @param imei IMEI number of the tracker
   * @returns Observable of tracker response
   */
  getTrackerByImei(imei: string): Observable<ITracker> {
    const url = `${this.apiUrl}/${imei}`;
    console.log('Making request to:', url);
    return this.http.get<ITracker>(url)
      .pipe(
        retry(2),
        catchError(this.handleError)
      );
  }

  /**
   * Links a container number to a tracker
   * @param request Container linking request
   * @returns Observable of updated tracker response
   */
  linkContainer(request: ILinkContainerRequest): Observable<ITracker> {
    return this.http.post<ITracker>(`${this.apiUrl}/link-container`, request)
      .pipe(
        catchError(this.handleError)
      );
  }

  /**
   * Validates container number format
   * @param containerNumber Container number to validate
   * @returns Observable of validation result
   */
  validateContainerNumber(containerNumber: string): Observable<{containerNumber: string, isValid: boolean, message: string}> {
    return this.http.get<{containerNumber: string, isValid: boolean, message: string}>(`${this.apiUrl}/validate-container/${containerNumber}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  /**
   * Validates IMEI format (15 digits)
   * @param imei IMEI to validate
   * @returns true if valid IMEI format
   */
  isValidImei(imei: string): boolean {
    const imeiRegex = /^\d{15}$/;
    return imeiRegex.test(imei);
  }

  /**
   * Validates container number format locally
   * @param containerNumber Container number to validate
   * @returns true if valid format
   */
  isValidContainerFormat(containerNumber: string): boolean {
    const containerRegex = /^[A-Z]{4}[0-9]{6}[0-9]$/;
    return containerRegex.test(containerNumber);
  }

  /**
   * Handles HTTP errors
   * @param error HTTP error response
   * @returns Observable error
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage: IApiError;

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = {
        message: `Client Error: ${error.error.message}`
      };
    } else {
      // Server-side error
      errorMessage = {
        message: error.error?.message || `Server Error: ${error.status} ${error.statusText}`,
        errors: error.error?.errors
      };
    }

    console.error('TrackerService Error:', errorMessage);
    return throwError(() => errorMessage);
  }
}