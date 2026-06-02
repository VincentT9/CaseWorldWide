import axios from "axios";
import type { CovidMetric, TreemapItem, WorldMapItem, WorldSummary } from "../types/covid";

const API_URL = "http://localhost:5000";

const covidClient = axios.create({
  baseURL: API_URL
});

export async function getWorldSummary(): Promise<WorldSummary> {
  const response = await covidClient.get<WorldSummary>("/api/dashboard/world-summary");
  return response.data;
}

export async function getTreemap(type: CovidMetric): Promise<TreemapItem[]> {
  const response = await covidClient.get<TreemapItem[]>("/api/dashboard/treemap", {
    params: { type }
  });
  return response.data;
}

export async function getWorldMap(type: CovidMetric): Promise<WorldMapItem[]> {
  const response = await covidClient.get<WorldMapItem[]>("/api/dashboard/world-map", {
    params: { type }
  });
  return response.data;
}

export async function getReportsOData<TResponse = unknown>(query: string): Promise<TResponse> {
  const normalizedQuery = query.length === 0 ? "" : query.startsWith("?") ? query : `?${query}`;
  const response = await covidClient.get<TResponse>(`/odata/CovidDailyReports${normalizedQuery}`);
  return response.data;
}
