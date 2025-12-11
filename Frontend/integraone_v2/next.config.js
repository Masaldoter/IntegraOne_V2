/** @type {import('next').NextConfig} */
const nextConfig = {
  turbopack: {
    // Fija la raíz para evitar selección incorrecta por múltiples lockfiles
    root: __dirname,
  },
}

module.exports = nextConfig
