import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CreateVendorRequest,
  FileUploadResult,
  Profile,
  UpdateProfileRequest
} from '../core/models/user.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly api = inject(ApiService);

  getProfile(): Observable<Profile> {
    return this.api.get<Profile>('users/profile');
  }

  updateProfile(request: UpdateProfileRequest): Observable<Profile> {
    return this.api.put<Profile>('users/profile', request);
  }

  uploadProfileImage(file: File): Observable<FileUploadResult> {
    return this.api.upload<FileUploadResult>('users/profile/image', file);
  }

  requestVendor(request: CreateVendorRequest): Observable<Profile> {
    return this.api.post<Profile>('users/vendor-request', request);
  }
}
