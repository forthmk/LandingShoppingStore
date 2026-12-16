// Thin fetch wrapper for AureliaAtelier.Api.
// Every endpoint answers { success, data } or { success: false, message },
// the same shape the Leave Management API uses.
export const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5080/api').replace(/\/$/, '');

export class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.status = status;
  }
}

export async function apiRequest(path, { method = 'GET', body, headers = {} } = {}) {
  let response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      method,
      headers: body !== undefined ? { 'Content-Type': 'application/json', ...headers } : headers,
      body: body !== undefined ? JSON.stringify(body) : undefined
    });
  } catch {
    throw new ApiError('Cannot reach the Aurelia API. Is the backend running?', 0);
  }

  let payload = null;
  try {
    payload = await response.json();
  } catch {
    /* empty or non-JSON body */
  }

  if (!response.ok || !payload?.success) {
    throw new ApiError(payload?.message || `Request failed (${response.status})`, response.status);
  }
  return payload.data;
}
