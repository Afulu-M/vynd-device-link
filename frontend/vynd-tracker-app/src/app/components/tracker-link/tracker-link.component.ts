import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil, finalize } from 'rxjs/operators';

import { TrackerService } from '../../services/tracker.service';
import { ITracker, TrackerStatus, ILinkContainerRequest, IApiError } from '../../models/tracker.interface';

/**
 * Component for linking containers to trackers via IMEI parameter
 */
@Component({
  selector: 'app-tracker-link',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './tracker-link.component.html',
  styleUrls: ['./tracker-link.component.scss']
})
export class TrackerLinkComponent implements OnInit, OnDestroy {
  // Form and data properties
  linkForm: FormGroup;
  tracker: ITracker | null = null;
  imei: string = '';
  
  // UI state properties
  loading: boolean = false;
  error: string = '';
  success: boolean = false;

  // Enum reference for template
  TrackerStatus = TrackerStatus;

  // Subscription management
  private destroy$ = new Subject<void>();

  constructor(
    private route: ActivatedRoute,
    private trackerService: TrackerService,
    private formBuilder: FormBuilder
  ) {
    this.linkForm = this.createForm();
  }

  ngOnInit(): void {
    this.getImeiFromRoute();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /**
   * Extracts IMEI from route parameter and loads tracker
   */
  private getImeiFromRoute(): void {
    this.route.params.pipe(
      takeUntil(this.destroy$)
    ).subscribe(params => {
      this.imei = params['imei'];
      if (this.imei && this.trackerService.isValidImei(this.imei)) {
        this.loadTracker();
      } else {
        this.error = 'Invalid IMEI format. IMEI must be exactly 15 digits.';
      }
    });
  }

  /**
   * Creates the reactive form for container linking
   */
  private createForm(): FormGroup {
    return this.formBuilder.group({
      containerNumber: ['', [
        Validators.required,
        Validators.pattern(/^[A-Z]{4}[0-9]{6}[0-9]$/)
      ]]
    });
  }

  /**
   * Loads tracker information from API
   */
  private loadTracker(): void {
    this.loading = true;
    this.error = '';

    this.trackerService.getTrackerByImei(this.imei)
      .pipe(
        takeUntil(this.destroy$),
        finalize(() => this.loading = false)
      )
      .subscribe({
        next: (tracker: ITracker) => {
          this.tracker = tracker;
        },
        error: (error: IApiError) => {
          this.error = error.message || 'Failed to load tracker information';
          console.error('Error loading tracker:', error);
        }
      });
  }

  /**
   * Links container to tracker
   */
  linkContainer(): void {
    if (!this.linkForm.valid || !this.tracker) {
      return;
    }

    const containerNumber = this.linkForm.get('containerNumber')?.value;
    const request: ILinkContainerRequest = {
      imei: this.imei,
      containerNumber: containerNumber.toUpperCase()
    };

    this.loading = true;
    this.error = '';
    this.success = false;

    this.trackerService.linkContainer(request)
      .pipe(
        takeUntil(this.destroy$),
        finalize(() => this.loading = false)
      )
      .subscribe({
        next: (updatedTracker: ITracker) => {
          this.tracker = updatedTracker;
          this.success = true;
          this.linkForm.reset();
        },
        error: (error: IApiError) => {
          this.error = error.message || 'Failed to link container to tracker';
          console.error('Error linking container:', error);
        }
      });
  }

  /**
   * Resets form and loads tracker again
   */
  retry(): void {
    this.error = '';
    this.success = false;
    this.linkForm.reset();
    this.loadTracker();
  }

  /**
   * Gets CSS class for status badge
   */
  getStatusClass(): string {
    if (!this.tracker) return '';
    
    switch (this.tracker.status) {
      case TrackerStatus.NotFound:
        return 'status-not-found';
      case TrackerStatus.AlreadyLinked:
        return 'status-already-linked';
      case TrackerStatus.AvailableForLinking:
        return 'status-available';
      case TrackerStatus.SuccessfullyLinked:
        return 'status-success';
      default:
        return '';
    }
  }

  /**
   * Checks if container input should be shown
   */
  shouldShowContainerInput(): boolean {
    return this.tracker?.status === TrackerStatus.AvailableForLinking;
  }

  /**
   * Gets appropriate action button text
   */
  getButtonText(): string {
    if (this.loading) return 'Processing...';
    if (this.success) return 'Linked Successfully';
    return 'Link Container';
  }
}