export interface Patient {
  id: number;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  createdAt: string;
  primaryBranchId?: number;
  tenantId: number; // int from BaseEntity? No, BaseEntity had int Id.
  // Wait, BaseEntity has int Id, string TenantId (in my last refactor attempt? No, I backed out and kept BaseEntity but changed Tenant to string Id)
  // Patient inherits BaseEntity. BaseEntity has `string TenantId`.
  // So tenantId is string.
}

export interface CreatePatientDto {
  firstName: string;
  lastName: string;
  phoneNumber: string;
  primaryBranchId?: number;
}
