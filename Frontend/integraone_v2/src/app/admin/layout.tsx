"use client";
import Link from "next/link";
import { usePathname } from "next/navigation";

const menu = [
  { href: "/admin", label: "Panel" },
  { href: "/admin/companies/1/branches", label: "Sucursales" },
  { href: "/store", label: "Tienda" },
  { href: "/pos", label: "POS" },
];

export default function AdminLayout({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  return (
    <div className="min-h-screen grid grid-cols-[240px_1fr]">
      <aside className="bg-white border-r p-4 space-y-2">
        <div className="text-lg font-bold">IntegraOne</div>
        <nav className="grid gap-1">
          {menu.map((m) => (
            <Link key={m.href} href={m.href} className={`px-3 py-2 rounded hover:bg-gray-100 ${pathname === m.href ? 'bg-gray-200' : ''}`}>{m.label}</Link>
          ))}
        </nav>
      </aside>
      <main className="p-6">{children}</main>
    </div>
  );
}
