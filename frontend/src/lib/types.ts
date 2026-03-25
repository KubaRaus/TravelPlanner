export type LoginRequest = {
  email: string;
  password: string;
};

export type RegisterRequest = LoginRequest;

export type LoginResponse = {
  accessToken: string;
  tokenType: string;
  expiresInSeconds: number;
};

export type RegisterResponse = {
  id: string;
  email: string;
  createdAt: string;
};

export type TripListItem = {
  id: string;
  name: string;
  startDate: string;
  endDate: string;
  createdAt: string;
};

export type TripPlace = {
  id: string;
  name: string;
  query?: string;
  latitude: number;
  longitude: number;
  createdAt: string;
};

export type TripDetails = {
  id: string;
  name: string;
  startDate: string;
  endDate: string;
  createdAt: string;
  places: TripPlace[];
};

export type CreateTripRequest = {
  name: string;
  startDate: string;
  endDate: string;
};

export type AddTripPlaceRequest = {
  name: string;
  query: string;
};

export type WeatherResponse = {
  date: string;
  temperatureMin: number;
  temperatureMax: number;
  weatherCode: number;
};

