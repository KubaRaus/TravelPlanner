import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { Link } from "react-router-dom";
import { ApiError, apiRequest } from "../../lib/api";
import type { CreateTripRequest, TripListItem } from "../../lib/types";
import { useAuth } from "../auth/AuthContext";

export function TripsPage() {
  const { token } = useAuth();
  const [trips, setTrips] = useState<TripListItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [form, setForm] = useState<CreateTripRequest>({
    name: "",
    startDate: "",
    endDate: "",
  });
  const [creating, setCreating] = useState(false);

  async function loadTrips() {
    if (!token) {
      return;
    }
    setLoading(true);
    setError(null);
    try {
      const response = await apiRequest<TripListItem[]>("/trips", { token });
      setTrips(response);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Unable to load trips.");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    void loadTrips();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [token]);

  async function onCreateTrip(event: FormEvent) {
    event.preventDefault();
    if (!token) {
      return;
    }
    setCreating(true);
    setError(null);
    try {
      await apiRequest("/trips", {
        token,
        method: "POST",
        body: JSON.stringify(form),
      });
      setForm({ name: "", startDate: "", endDate: "" });
      await loadTrips();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Unable to create trip.");
    } finally {
      setCreating(false);
    }
  }

  return (
    <div className="grid">
      <section className="card">
        <h2>Create trip</h2>
        <form className="form" onSubmit={onCreateTrip}>
          <label>
            Name
            <input
              value={form.name}
              onChange={(e) => setForm((prev) => ({ ...prev, name: e.target.value }))}
              required
            />
          </label>
          <label>
            Start date
            <input
              type="date"
              value={form.startDate}
              onChange={(e) => setForm((prev) => ({ ...prev, startDate: e.target.value }))}
              required
            />
          </label>
          <label>
            End date
            <input
              type="date"
              value={form.endDate}
              onChange={(e) => setForm((prev) => ({ ...prev, endDate: e.target.value }))}
              required
            />
          </label>
          <button disabled={creating} type="submit">
            {creating ? "Saving..." : "Create"}
          </button>
        </form>
      </section>

      <section className="card">
        <h2>Your trips</h2>
        {loading && <p>Loading...</p>}
        {error && <p className="error">{error}</p>}
        {!loading && trips.length === 0 && <p>No trips yet.</p>}
        <ul className="list">
          {trips.map((trip) => (
            <li key={trip.id}>
              <Link to={`/trips/${trip.id}`}>{trip.name}</Link>
              <small>
                {trip.startDate} - {trip.endDate}
              </small>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}

