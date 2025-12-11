"use client";
import { useParams } from "next/navigation";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { listBranches, createBranch, deleteBranch, isValidGuatemalaNit } from "@/features/branch/repo";
import { useState } from "react";

export default function BranchesPage() {
  const params = useParams();
  const companyId = Number(params.companyId);
  const qc = useQueryClient();
  const { data, isLoading, error } = useQuery({
    queryKey: ["branches", companyId],
    queryFn: () => listBranches(companyId),
  });

  const [form, setForm] = useState({ name: "", nit: "", address: "" });
  const createMut = useMutation({
    mutationFn: () => createBranch(companyId, { companyId, name: form.name, nit: form.nit, address: form.address }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ["branches", companyId] }),
  });

  if (isLoading) return <div>Cargando sucursales...</div>;
  if (error) return <div>Error: {(error as Error).message}</div>;

  return (
    <div className="p-6 space-y-4">
      <h1 className="text-2xl font-bold">Sucursales</h1>
      <div className="grid gap-2">
        <input className="border p-2" placeholder="Nombre" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
        <input className="border p-2" placeholder="NIT" value={form.nit} onChange={(e) => setForm({ ...form, nit: e.target.value })} />
        <input className="border p-2" placeholder="Dirección" value={form.address} onChange={(e) => setForm({ ...form, address: e.target.value })} />
        <button
          className="bg-blue-600 text-white px-3 py-2 rounded"
          disabled={!form.name || !isValidGuatemalaNit(form.nit) || createMut.isPending}
          onClick={() => createMut.mutate()}
        >
          Agregar
        </button>
        {!isValidGuatemalaNit(form.nit) && <p className="text-sm text-red-600">NIT inválido para Guatemala (usa dígitos con guion opcional o CF)</p>}
      </div>

      <ul className="divide-y">
        {data?.map((b) => (
          <li key={b.id} className="py-2 flex items-center justify-between">
            <div>
              <div className="font-medium">{b.name}</div>
              <div className="text-sm text-gray-600">NIT: {b.nit ?? ""} · {b.address ?? ""}</div>
            </div>
            <button className="text-red-600" onClick={() => deleteBranch(companyId, b.id).then(() => qc.invalidateQueries({ queryKey: ["branches", companyId] }))}>Eliminar</button>
          </li>
        ))}
      </ul>
    </div>
  );
}
