import { PointOfInterest } from './point-of-interest.model';

export interface CityWithoutPointsOfInterest {
  id: number;
  name: string;
  country: string;
  continent: string;
  description: string | null;
}

export interface City extends CityWithoutPointsOfInterest {
  numberOfPointsOfInterest: number;
  pointsOfInterest: PointOfInterest[];
}

export const CONTINENTS = [
  'Africa',
  'Asia',
  'Europe',
  'North America',
  'South America',
  'Oceania',
] as const;

export interface CityRequest {
  name: string;
  country: string;
  continent: string;
  description: string | null;
}
