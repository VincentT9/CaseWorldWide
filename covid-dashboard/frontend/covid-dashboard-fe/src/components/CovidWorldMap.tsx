import { useMemo, useState } from "react";
import type { MouseEvent } from "react";
import { ComposableMap, Geographies, Geography } from "react-simple-maps";
import type { CovidMetric, WorldMapItem } from "../types/covid";
import { metricLabels } from "./MetricButtonGroup";

interface CovidWorldMapProps {
  data: WorldMapItem[];
  error: string | null;
  isLoading: boolean;
  metric: CovidMetric;
}

interface MapGeography {
  rsmKey: string;
  id?: string | number;
  properties: {
    ISO_A3?: string;
    name?: string;
  };
}

interface TooltipState {
  country: string;
  value: number;
  x: number;
  y: number;
}

const geographyUrl = "https://raw.githubusercontent.com/deldersveld/topojson/master/world-countries.json";

function formatNumber(value: number) {
  return new Intl.NumberFormat("en-US").format(value);
}

function interpolateColor(value: number, maxValue: number) {
  if (value <= 0 || maxValue <= 0) {
    return "#d7e3df";
  }

  const ratio = Math.sqrt(value / maxValue);
  const start = [183, 224, 217];
  const end = [15, 89, 85];
  const mixed = start.map((channel, index) => Math.round(channel + (end[index] - channel) * ratio));

  return `rgb(${mixed[0]}, ${mixed[1]}, ${mixed[2]})`;
}

export default function CovidWorldMap({ data, error, isLoading, metric }: CovidWorldMapProps) {
  const [tooltip, setTooltip] = useState<TooltipState | null>(null);
  const dataByIso = useMemo(() => new Map(data.map((item) => [item.iso3, item])), [data]);
  const maxValue = useMemo(() => Math.max(0, ...data.map((item) => item.value)), [data]);

  if (isLoading) {
    return <div className="visual-placeholder map-height">Loading world map</div>;
  }

  if (error) {
    return <div className="visual-placeholder map-height error">{error}</div>;
  }

  return (
    <div className="visual-surface map-surface">
      <div className="chart-caption">{metricLabels[metric]} intensity</div>
      <ComposableMap projectionConfig={{ scale: 145 }} width={980} height={500}>
        <Geographies geography={geographyUrl}>
          {({ geographies }: { geographies: MapGeography[] }) =>
            geographies.map((geo) => {
              const iso3 = geo.properties.ISO_A3 ?? String(geo.id ?? "");
              const item = dataByIso.get(iso3);
              const fill = interpolateColor(item?.value ?? 0, maxValue);
              const label = item ? `${item.country}: ${formatNumber(item.value)}` : geo.properties.name ?? iso3;

              return (
                <Geography
                  aria-label={label}
                  fill={fill}
                  geography={geo}
                  key={geo.rsmKey}
                  onMouseEnter={(event: MouseEvent<SVGPathElement>) => {
                    if (item) {
                      setTooltip({
                        country: item.country,
                        value: item.value,
                        x: event.clientX,
                        y: event.clientY
                      });
                    }
                  }}
                  onMouseLeave={() => setTooltip(null)}
                  stroke="#f7fbf9"
                  strokeWidth={0.45}
                  style={{
                    default: { outline: "none" },
                    hover: { cursor: item ? "pointer" : "default", fill: item ? "#0b5f5a" : "#cbd8d3", outline: "none" },
                    pressed: { outline: "none" }
                  }}
                />
              );
            })
          }
        </Geographies>
      </ComposableMap>
      <div className="map-legend" aria-label="Map legend">
        <span>Low</span>
        <div className="legend-ramp" />
        <span>High</span>
      </div>
      {tooltip ? (
        <div className="map-tooltip" style={{ left: tooltip.x + 14, top: tooltip.y + 14 }}>
          <strong>{tooltip.country}</strong>
          <span>{formatNumber(tooltip.value)}</span>
        </div>
      ) : null}
    </div>
  );
}
