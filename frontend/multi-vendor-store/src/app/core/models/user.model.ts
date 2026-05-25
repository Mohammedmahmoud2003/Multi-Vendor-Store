export interface Profile {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  profileImageUrl?: string | null;
  emailConfirmed: boolean;
  roles: string[];
  sellerStoreName?: string | null;
  sellerIsApproved?: boolean | null;
  sellerStatus?: string | null;
}

export interface UpdateProfileRequest {
  firstName: string;
  lastName: string;
}

export interface CreateVendorRequest {
  storeName: string;
}

export interface FileUploadResult {
  url: string;
  fileName: string;
}
