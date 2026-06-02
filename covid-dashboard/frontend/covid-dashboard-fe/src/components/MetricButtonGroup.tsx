import type { CovidMetric } from "../types/covid";

const metricLabels: Record<CovidMetric, string> = {
  confirmed: "Confirmed",
  active: "Active",
  recovered: "Recovered",
  deaths: "Deaths",
  dailyIncrease: "Daily Increase"
};

const metrics = Object.keys(metricLabels) as CovidMetric[];

interface MetricButtonGroupProps {
  value: CovidMetric;
  onChange: (metric: CovidMetric) => void;
}

export default function MetricButtonGroup({ value, onChange }: MetricButtonGroupProps) {
  return (
    <div className="metric-buttons" role="group" aria-label="Metric filter">
      {metrics.map((metric) => (
        <button
          className={metric === value ? "metric-button active" : "metric-button"}
          key={metric}
          onClick={() => onChange(metric)}
          type="button"
        >
          {metricLabels[metric]}
        </button>
      ))}
    </div>
  );
}

export { metricLabels };
