import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginatedResult } from '../core/models/api-response.model';
import { AppNotification } from '../core/models/notification.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly api = inject(ApiService);

  getNotifications(page = 1, pageSize = 20): Observable<PaginatedResult<AppNotification>> {
    return this.api.get<PaginatedResult<AppNotification>>('notifications', {
      pageNumber: page,
      pageSize
    });
  }

  getUnreadCount(): Observable<{ count: number }> {
    return this.api.get<{ count: number }>('notifications/unread-count');
  }

  markAsRead(id: string): Observable<void> {
    return this.api.post<void>(`notifications/${id}/read`, {});
  }

  markAllAsRead(): Observable<void> {
    return this.api.post<void>('notifications/read-all', {});
  }
}
