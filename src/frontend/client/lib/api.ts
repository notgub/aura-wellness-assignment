import axios from "axios";

// Default tenant for testing if not set
const DEFAULT_TENANT = "tenant-a";

const api = axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_URL || "http://localhost:5152/api",
});

// Interceptor to inject Tenant ID
api.interceptors.request.use((config) => {
  if (typeof window !== "undefined") {
    const tenantId = localStorage.getItem("tenantId") || DEFAULT_TENANT;
    const token = localStorage.getItem("token");

    config.headers["X-Tenant-Id"] = tenantId;
    if (token) {
      config.headers["Authorization"] = `Bearer ${token}`;
    }
  } else {
    config.headers["X-Tenant-Id"] = DEFAULT_TENANT;
  }
  return config;
});

// Interceptor for 401 Unauthorized
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response && error.response.status === 401) {
      if (typeof window !== "undefined") {
        window.location.href = "/login";
      }
    }
    return Promise.reject(error);
  },
);

export default api;
