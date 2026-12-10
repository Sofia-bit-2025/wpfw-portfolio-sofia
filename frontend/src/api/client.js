export class ApiError extends Error {
  constructor(status, message) {
    super(message);
    this.status = status;
  }
}

export async function apiRequest(path, options = {}) {
  const { method = "GET", body, signal } = options;
  const headers = {};

  // JSON voorbereiden.
  if (body !== undefined) {
    headers["Content-Type"] = "application/json";
  }

  // CSRF token ophalen voor schrijfverzoeken.
  if (["POST", "PUT", "DELETE"].includes(method)) {
    const { token } = await apiRequest("/security/csrf", { signal });
    headers["X-CSRF-TOKEN"] = token;
  }

  // HTTP verzoek versturen met Identity cookies.
  const response = await fetch(`/api${path}`, {
    method,
    headers,
    credentials: "include",
    body: body === undefined ? undefined : JSON.stringify(body),
    signal
  });

  // API fouten verwerken.
  if (!response.ok) {
    const problem = await response.json().catch(() => null);

    let message = problem?.errors
      ? Object.values(problem.errors).flat().join(" ")
      : problem?.message ?? problem?.detail ?? problem?.title
        ?? `HTTP-fout ${response.status}`;

    if (response.status === 401) {
      message = problem?.message ?? "Je bent niet ingelogd.";
    }

    if (response.status === 403) {
      message = "Je hebt onvoldoende rechten voor deze actie.";
    }

    throw new ApiError(response.status, message);
  }

  // Verzoeken zonder responsebody afhandelen.
  if (response.status === 204) {
    return null;
  }

  return response.json();
}
