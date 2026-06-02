export type CovidMetric =
  | "confirmed"
  | "active"
  | "recovered"
  | "deaths"
  | "dailyIncrease";

export interface WorldSummary {
  confirmed: number;
  deaths: number;
  recovered: number;
  active: number;
  dailyIncrease: number;
}

export interface TreemapItem {
  country: string;
  value: number;
  percent: number;
}

export interface WorldMapItem {
  country: string;
  iso3: string;
  lat: number;
  long: number;
  value: number;
}
