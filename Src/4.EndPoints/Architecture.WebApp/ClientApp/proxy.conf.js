const { env } = require('process');

const target = env.ASPNETCORE_HTTPS_PORT
  ? `https://localhost:${env.ASPNETCORE_HTTPS_PORT}`
  : env.ASPNETCORE_URLS
    ? env.ASPNETCORE_URLS.split(';')[0]
    : 'https://localhost:42500';

const PROXY_CONFIG = [
  {
    // فقط مسیرهایی که باید به سرور دات‌نت بروند
    context: [
      "/app",       // Razor 
      "/api",       // Web API
      "/swagger",   // Swagger UI
      "/openapi",   // OpenAPI JSON (خروجی MapOpenApi)
      "/health",    // MapDefaultEndpoints (health checks)
      "/alive",
      "/lib",
      "/css",
      "/app.css",
      "/js",
      "/_framework",
      "/_blazor",
      "/_content",
      "/Architecture.WebApp.wwwroot.css",
      '/favicon.png'
    ],
    target: target,
    secure: false,          // گواهی توسعه (self-signed) را قبول کند
    changeOrigin: true,
    ws: true,
    proxyTimeout: 10000,
    headers: {
      Connection: 'Keep-Alive'
    }
  }
];

module.exports = PROXY_CONFIG;
