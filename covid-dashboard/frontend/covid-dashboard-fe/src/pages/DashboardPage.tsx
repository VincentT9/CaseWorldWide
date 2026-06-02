import { useEffect, useState } from "react";
import { getTreemap, getWorldMap, getWorldSummary } from "../api/covidApi";
import CovidTreemap from "../components/CovidTreemap";
import CovidWorldMap from "../components/CovidWorldMap";
import MetricButtonGroup from "../components/MetricButtonGroup";
import WorldSummaryCards from "../components/WorldSummaryCards";
import type { CovidMetric, TreemapItem, WorldMapItem, WorldSummary } from "../types/covid";

export default function DashboardPage() {
  const [summary, setSummary] = useState<WorldSummary | null>(null);
  const [summaryLoading, setSummaryLoading] = useState(true);
  const [treemapMetric, setTreemapMetric] = useState<CovidMetric>("confirmed");
  const [worldMapMetric, setWorldMapMetric] = useState<CovidMetric>("confirmed");
  const [treemapData, setTreemapData] = useState<TreemapItem[]>([]);
  const [worldMapData, setWorldMapData] = useState<WorldMapItem[]>([]);
  const [treemapLoading, setTreemapLoading] = useState(true);
  const [worldMapLoading, setWorldMapLoading] = useState(true);
  const [treemapError, setTreemapError] = useState<string | null>(null);
  const [worldMapError, setWorldMapError] = useState<string | null>(null);

  useEffect(() => {
    let isMounted = true;

    async function loadSummary() {
      setSummaryLoading(true);

      try {
        const response = await getWorldSummary();

        if (isMounted) {
          setSummary(response);
        }
      } finally {
        if (isMounted) {
          setSummaryLoading(false);
        }
      }
    }

    void loadSummary();

    return () => {
      isMounted = false;
    };
  }, []);

  useEffect(() => {
    let isMounted = true;

    async function loadTreemap() {
      setTreemapLoading(true);
      setTreemapError(null);

      try {
        const response = await getTreemap(treemapMetric);

        if (isMounted) {
          setTreemapData(response);
        }
      } catch {
        if (isMounted) {
          setTreemapError("Unable to load treemap data");
        }
      } finally {
        if (isMounted) {
          setTreemapLoading(false);
        }
      }
    }

    void loadTreemap();

    return () => {
      isMounted = false;
    };
  }, [treemapMetric]);

  useEffect(() => {
    let isMounted = true;

    async function loadWorldMap() {
      setWorldMapLoading(true);
      setWorldMapError(null);

      try {
        const response = await getWorldMap(worldMapMetric);

        if (isMounted) {
          setWorldMapData(response);
        }
      } catch {
        if (isMounted) {
          setWorldMapError("Unable to load world map data");
        }
      } finally {
        if (isMounted) {
          setWorldMapLoading(false);
        }
      }
    }

    void loadWorldMap();

    return () => {
      isMounted = false;
    };
  }, [worldMapMetric]);

  return (
    <main className="dashboard-shell">
      <header className="dashboard-header">
        <div>
          <p className="eyebrow">COVID-19 Dashboard</p>
          <h1>Global COVID-19 Metrics</h1>
        </div>
        <p className="header-date">Latest seeded report: 2021-12-27</p>
      </header>

      <WorldSummaryCards isLoading={summaryLoading} summary={summary} />

      <section className="dashboard-section">
        <div className="section-header">
          <div>
            <h2>Treemap of Countries</h2>
            <p>The Treemap shows the number of Cases in Different countries and their percent of total cases worldwide</p>
          </div>
          <MetricButtonGroup onChange={setTreemapMetric} value={treemapMetric} />
        </div>
        <CovidTreemap data={treemapData} error={treemapError} isLoading={treemapLoading} metric={treemapMetric} />
      </section>

      <section className="dashboard-section">
        <div className="section-header">
          <div>
            <h2># of Cases Worldwide</h2>
          </div>
          <MetricButtonGroup onChange={setWorldMapMetric} value={worldMapMetric} />
        </div>
        <CovidWorldMap data={worldMapData} error={worldMapError} isLoading={worldMapLoading} metric={worldMapMetric} />
      </section>
    </main>
  );
}
