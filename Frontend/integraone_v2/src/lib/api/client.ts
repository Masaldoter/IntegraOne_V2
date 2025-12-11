import axios from "axios";
import { API_BASE_URL } from "@/lib/api/config";

export const api = axios.create({
  baseURL: API_BASE_URL,
  timeout: 15000,
});

api.interceptors.response.use(
  (resp) => resp,
  (error) => {
    // Normalizar errores
    const msg = error?.response?.data?.title || error.message || "Error inesperado";
    return Promise.reject(new Error(msg));
  }
);
