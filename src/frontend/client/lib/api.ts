import axios from "axios";

// Default tenant for testing if not set
const DEFAULT_TENANT = "tenant-a";

const api = axios.create({
  baseURL: "http://localhost:5152/api", // Will confirm API port later
});

// Interceptor to inject Tenant ID
api.interceptors.request.use((config) => {
  const tenantId =
    typeof window !== "undefined"
      ? localStorage.getItem("tenantId") || DEFAULT_TENANT
      : DEFAULT_TENANT;

  config.headers["X-Tenant-Id"] = tenantId;
  return config;
});

export default api;
