export interface Address {
  id: string;
  label: string;
  addressType: string;
  street: string;
  street2?: string | null;
  city: string;
  state: string;
  country: string;
  postalCode: string;
  phoneNumber?: string | null;
  isDefault: boolean;
}

export interface CreateAddressRequest {
  label: string;
  addressType: string;
  street: string;
  street2?: string;
  city: string;
  state: string;
  country: string;
  postalCode: string;
  phoneNumber?: string;
  isDefault: boolean;
}

export type UpdateAddressRequest = CreateAddressRequest;
