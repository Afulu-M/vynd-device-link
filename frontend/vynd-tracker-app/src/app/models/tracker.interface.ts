/**
 * Interface for tracker data from API
 */
export interface ITracker {
  imei: string;
  status: TrackerStatus;
  pendingContainerNumber?: string;
  shipmentId?: string;
  message: string;
}

/**
 * Enum for tracker status values
 */
export enum TrackerStatus {
  NotFound = 0,
  AlreadyLinked = 1,
  AvailableForLinking = 2,
  SuccessfullyLinked = 3
}

/**
 * Interface for container linking request
 */
export interface ILinkContainerRequest {
  imei: string;
  containerNumber: string;
}

/**
 * Interface for API error response
 */
export interface IApiError {
  message: string;
  errors?: { [key: string]: string[] };
}