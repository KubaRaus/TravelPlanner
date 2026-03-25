import { createContext, useContext, useMemo, useState } from "react";
import { apiRequest } from "../../lib/api";
import type { LoginRequest, LoginResponse, RegisterRequest, RegisterResponse } from "../../lib/types";
import { clearAuth, getStoredEmail, getStoredToken, storeAuth } from "../../lib/storage";

type AuthContextValue = {
  token: string | null;
  email: string | null;
  isAuthenticated: boolean;
  login: (payload: LoginRequest) => Promise<void>;
  register: (payload: RegisterRequest) => Promise<void>;
  logout: () => void;
};

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [token, setToken] = useState<string | null>(getStoredToken());
  const [email, setEmail] = useState<string | null>(getStoredEmail());

  const value = useMemo<AuthContextValue>(
    () => ({
      token,
      email,
      isAuthenticated: Boolean(token),
      login: async (payload) => {
        const response = await apiRequest<LoginResponse>("/auth/login", {
          method: "POST",
          body: JSON.stringify(payload),
        });
        storeAuth(response.accessToken, payload.email);
        setToken(response.accessToken);
        setEmail(payload.email);
      },
      register: async (payload) => {
        await apiRequest<RegisterResponse>("/auth/register", {
          method: "POST",
          body: JSON.stringify(payload),
        });
      },
      logout: () => {
        clearAuth();
        setToken(null);
        setEmail(null);
      },
    }),
    [email, token],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used inside AuthProvider");
  }
  return context;
}

