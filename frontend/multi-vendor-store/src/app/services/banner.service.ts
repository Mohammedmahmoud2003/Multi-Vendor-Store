import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SiteBanner } from '../core/models/admin.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class BannerService {
  private readonly api = inject(ApiService);

  getActive(): Observable<SiteBanner[]> {
    return this.api.get<SiteBanner[]>('banners/active');
  }
}
