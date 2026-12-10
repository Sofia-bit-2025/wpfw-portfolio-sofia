import { useState, useEffect } from "react";
import { AuthContext } from "./useAuth.js";
import * as authApi from "../api/auth.js";

// Actuele gebruiker ophalen.
async function readUser(signal) {
  try {
    return await authApi.getMe(signal);
  } catch (error) {
    if (error.status === 401) return null;
    throw error;
  }
}

export default function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  // Bestaande sessie herstellen bij het starten van React.
  useEffect(() => {
    const controller = new AbortController();

    readUser(controller.signal)
      .then(current => {
        if (!controller.signal.aborted) {
          setUser(current);
        }
      })
      .catch(error => {
        if (!controller.signal.aborted) {
          setError(error.message);
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      });

    return () => controller.abort();
  }, []);

  // Gebruikersgegevens opnieuw ophalen.
  async function refreshUser() {
    const current = await readUser();
    setUser(current);
    setError("");
  }

  // Inloggen en actuele gebruiker ophalen.
  async function login(credentials) {
    await authApi.login(credentials);
    await refreshUser();
  }

  // Uitloggen en gebruikersstatus wissen.
  async function logout() {
    await authApi.logout();
    setUser(null);
  }

  // Beheerrechten afleiden uit gebruikersrollen.
  const canEdit = user?.roles.some(
    role => ["Editor", "Admin"].includes(role)
  ) ?? false;

  return (
    <AuthContext.Provider
      value={{
        user,
        loading,
        error,
        login,
        logout,
        refreshUser,
        canEdit
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
