export default function AdminHome() {
  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-bold">Panel Administrativo</h1>
      <p className="text-sm text-gray-600">Accede a módulos desde el menú lateral.</p>
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div className="rounded border bg-white p-4">
          <div className="font-medium">Compañía</div>
          <div className="text-sm text-gray-600">Configura empresa y sucursales.</div>
        </div>
        <div className="rounded border bg-white p-4">
          <div className="font-medium">Tienda</div>
          <div className="text-sm text-gray-600">Catálogo y ventas online.</div>
        </div>
        <div className="rounded border bg-white p-4">
          <div className="font-medium">POS</div>
          <div className="text-sm text-gray-600">Ventas en tienda, modo offline.</div>
        </div>
      </div>
    </div>
  );
}
