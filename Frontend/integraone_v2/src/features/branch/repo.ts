import { api } from "@/lib/api/client";

export type BranchDto = {
  id: number;
  companyId: number;
  name: string;
  nit?: string | null;
  address?: string | null;
};

export type BranchCreateDto = {
  companyId: number;
  name: string;
  nit: string;
  address?: string | null;
};

export type BranchUpdateDto = {
  name: string;
  nit: string;
  address?: string | null;
};

export async function listBranches(companyId: number): Promise<BranchDto[]> {
  const { data } = await api.get(`/api/companies/${companyId}/branches`);
  return data;
}

export async function getBranch(companyId: number, id: number): Promise<BranchDto> {
  const { data } = await api.get(`/api/companies/${companyId}/branches/${id}`);
  return data;
}

export async function createBranch(companyId: number, payload: BranchCreateDto): Promise<BranchDto> {
  const { data } = await api.post(`/api/companies/${companyId}/branches`, payload);
  return data;
}

export async function updateBranch(companyId: number, id: number, payload: BranchUpdateDto): Promise<BranchDto> {
  const { data } = await api.put(`/api/companies/${companyId}/branches/${id}`, payload);
  return data;
}

export async function deleteBranch(companyId: number, id: number): Promise<void> {
  await api.delete(`/api/companies/${companyId}/branches/${id}`);
}

export function isValidGuatemalaNit(nit: string): boolean {
  const v = nit.trim().toUpperCase();
  if (v === "CF") return true;
  return /^\d{4,9}-?\d$/.test(v);
}
