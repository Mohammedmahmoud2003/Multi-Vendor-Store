import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Address, CreateAddressRequest, UpdateAddressRequest } from '../core/models/address.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class AddressService {
  private readonly api = inject(ApiService);

  getAll(): Observable<Address[]> {
    return this.api.get<Address[]>('addresses');
  }

  create(request: CreateAddressRequest): Observable<Address> {
    return this.api.post<Address>('addresses', request);
  }

  update(id: string, request: UpdateAddressRequest): Observable<Address> {
    return this.api.put<Address>(`addresses/${id}`, request);
  }

  delete(id: string): Observable<unknown> {
    return this.api.delete<unknown>(`addresses/${id}`);
  }

  setDefault(id: string): Observable<Address> {
    return this.api.post<Address>(`addresses/${id}/default`, {});
  }
}
