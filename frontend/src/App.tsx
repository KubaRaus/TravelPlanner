import { Navigate, Route, Routes } from "react-router-dom";
import { LoginPage } from "./features/auth/LoginPage";
import { ProtectedRoute } from "./features/auth/ProtectedRoute";
import { RegisterPage } from "./features/auth/RegisterPage";
import { useAuth } from "./features/auth/AuthContext";
import { TripDetailsPage } from "./features/trips/TripDetailsPage";
import { TripsPage } from "./features/trips/TripsPage";

function AppShell({ children }: { children: React.ReactNode }) {
  const { isAuthenticated, email, logout } = useAuth();

  return (
    <div className="app">
      <header className="header">
        <h1>Travel Planner</h1>
        {isAuthenticated ? (
          <div className="inline">
            <span>{email}</span>
            <button type="button" onClick={logout}>
              Logout
            </button>
          </div>
        ) : null}
      </header>
      <main>{children}</main>
    </div>
  );
}

export default function App() {
  return (
    <AppShell>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route element={<ProtectedRoute />}>
          <Route path="/trips" element={<TripsPage />} />
          <Route path="/trips/:id" element={<TripDetailsPage />} />
        </Route>
        <Route path="/" element={<Navigate to="/trips" replace />} />
        <Route path="*" element={<Navigate to="/trips" replace />} />
      </Routes>
    </AppShell>
  );
}

