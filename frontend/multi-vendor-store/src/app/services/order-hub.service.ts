import { Injectable, inject, OnDestroy, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { environment } from '../../environments/environment';
import { OrderRealtimeUpdate } from '../core/models/notification.model';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class OrderHubService implements OnDestroy {
  private readonly auth = inject(AuthService);
  private connection: signalR.HubConnection | null = null;
  private readonly orderUpdatesSubject = new Subject<OrderRealtimeUpdate>();

  readonly connected = signal(false);
  readonly orderUpdates$ = this.orderUpdatesSubject.asObservable();

  async connect(): Promise<void> {
    if (!this.auth.isAuthenticated() || this.connection?.state === signalR.HubConnectionState.Connected) {
      return;
    }

    const token = this.auth.getAccessToken();
    if (!token) return;

    const hubUrl = `${environment.apiHost}/hubs/orders`;
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl, { accessTokenFactory: () => this.auth.getAccessToken() ?? '' })
      .withAutomaticReconnect()
      .build();

    this.connection.on('OrderUpdated', (update: OrderRealtimeUpdate) => {
      this.orderUpdatesSubject.next(update);
    });

    this.connection.onreconnected(() => this.connected.set(true));
    this.connection.onclose(() => this.connected.set(false));

    await this.connection.start();
    this.connected.set(true);
  }

  async subscribeToOrder(orderId: string): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) {
      await this.connection.invoke('SubscribeToOrder', orderId);
    }
  }

  async disconnect(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
      this.connected.set(false);
    }
  }

  ngOnDestroy(): void {
    void this.disconnect();
    this.orderUpdatesSubject.complete();
  }
}
