import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { Link, useParams } from "react-router-dom";
import { ApiError, apiRequest } from "../../lib/api";
import type { TripDetails, WeatherResponse } from "../../lib/types";
import { useAuth } from "../auth/AuthContext";

type PlaceWeather = Record<string, WeatherResponse | null>;

export function TripDetailsPage() {
  const { id } = useParams<{ id: string }>();
  const { token } = useAuth();
  const [trip, setTrip] = useState<TripDetails | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [placeName, setPlaceName] = useState("");
  const [placeQuery, setPlaceQuery] = useState("");
  const [weatherDate, setWeatherDate] = useState(new Date().toISOString().slice(0, 10));
  const [weatherByPlaceId, setWeatherByPlaceId] = useState<PlaceWeather>({});
  const [weatherErrors, setWeatherErrors] = useState<Record<string, string>>({});

  async function loadTrip() {
    if (!token || !id) {
      return;
    }
    setLoading(true);
    setError(null);
    try {
      const response = await apiRequest<TripDetails>(`/trips/${id}`, { token });
      setTrip(response);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Unable to load trip details.");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    void loadTrip();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [id, token]);

  async function onAddPlace(event: FormEvent) {
    event.preventDefault();
    if (!token || !id) {
      return;
    }
    setError(null);
    try {
      await apiRequest(`/trips/${id}/places`, {
        token,
        method: "POST",
        body: JSON.stringify({
          name: placeName,
          query: placeQuery,
        }),
      });
      setPlaceName("");
      setPlaceQuery("");
      await loadTrip();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Unable to add place.");
    }
  }

  async function loadWeather(placeId: string, latitude: number, longitude: number) {
    if (!token) {
      return;
    }
    setWeatherErrors((prev) => ({ ...prev, [placeId]: "" }));
    try {
      const weather = await apiRequest<WeatherResponse>(
        `/weather?lat=${latitude}&lon=${longitude}&date=${weatherDate}`,
        { token },
      );
      setWeatherByPlaceId((prev) => ({ ...prev, [placeId]: weather }));
    } catch (err) {
      setWeatherByPlaceId((prev) => ({ ...prev, [placeId]: null }));
      const message = err instanceof ApiError ? err.message : "Unable to load weather.";
      setWeatherErrors((prev) => ({ ...prev, [placeId]: message }));
    }
  }

  if (loading) {
    return <p>Loading trip details...</p>;
  }

  if (error) {
    return <p className="error">{error}</p>;
  }

  if (!trip) {
    return <p>Trip not found.</p>;
  }

  return (
    <div className="stack">
      <Link to="/trips">Back to trips</Link>
      <section className="card">
        <h2>{trip.name}</h2>
        <p>
          {trip.startDate} - {trip.endDate}
        </p>
      </section>

      <section className="card">
        <h3>Add place</h3>
        <form className="form" onSubmit={onAddPlace}>
          <label>
            Place name
            <input
              value={placeName}
              onChange={(e) => setPlaceName(e.target.value)}
              required
            />
          </label>
          <label>
            Search query
            <input
              value={placeQuery}
              onChange={(e) => setPlaceQuery(e.target.value)}
              placeholder="e.g. Krakow old town"
              required
            />
          </label>
          <button type="submit">Add place</button>
        </form>
      </section>

      <section className="card">
        <div className="inline">
          <h3>Places</h3>
          <label className="dateLabel">
            Weather date
            <input
              type="date"
              value={weatherDate}
              onChange={(e) => setWeatherDate(e.target.value)}
            />
          </label>
        </div>
        {trip.places.length === 0 && <p>No places yet.</p>}
        <ul className="list">
          {trip.places.map((place) => (
            <li key={place.id}>
              <div>
                <strong>{place.name}</strong>
                <p>
                  {place.latitude.toFixed(5)}, {place.longitude.toFixed(5)}
                </p>
                {weatherByPlaceId[place.id] && (
                  <p>
                    Weather: min {weatherByPlaceId[place.id]!.temperatureMin} C, max{" "}
                    {weatherByPlaceId[place.id]!.temperatureMax} C, code{" "}
                    {weatherByPlaceId[place.id]!.weatherCode}
                  </p>
                )}
                {weatherErrors[place.id] && <p className="error">{weatherErrors[place.id]}</p>}
              </div>
              <button
                type="button"
                onClick={() => loadWeather(place.id, place.latitude, place.longitude)}
              >
                Load weather
              </button>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}

