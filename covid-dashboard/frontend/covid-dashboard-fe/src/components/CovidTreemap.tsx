import { ResponsiveContainer, Tooltip, Treemap } from "recharts";
import type { CovidMetric, TreemapItem } from "../types/covid";
import { metricLabels } from "./MetricButtonGroup";

interface CovidTreemapProps {
  data: TreemapItem[];
  error: string | null;
  isLoading: boolean;
  metric: CovidMetric;
}

interface TreemapDisplayItem extends TreemapItem {
  [key: string]: string | number;
  fill: string;
  name: string;
}

interface TreemapCellProps {
  x?: number;
  y?: number;
  width?: number;
  height?: number;
  country?: string;
  name?: string;
  value?: number;
  percent?: number;
  fill?: string;
}

interface TooltipPayload {
  payload?: TreemapDisplayItem;
}

interface TreemapTooltipProps {
  active?: boolean;
  payload?: TooltipPayload[];
}

const colors = ["#087f8c", "#1d4ed8", "#b45309", "#be123c", "#0f766e", "#7c3aed", "#047857", "#c2410c"];

function formatNumber(value: number) {
  return new Intl.NumberFormat("en-US").format(value);
}

function TreemapCell(props: TreemapCellProps) {
  const {
    x = 0,
    y = 0,
    width = 0,
    height = 0,
    country,
    name,
    value = 0,
    percent = 0,
    fill = "#0f766e"
  } = props;
  const label = country ?? name ?? "";

  if (width <= 0 || height <= 0) {
    return null;
  }

  const showDetail = width > 96 && height > 56;

  return (
    <g>
      <rect fill={fill} height={height} rx={4} ry={4} stroke="#eef8f2" strokeWidth={2} width={width} x={x} y={y} />
      {showDetail ? (
        <>
          <text fill="#ffffff" fontSize={13} fontWeight={700} x={x + 10} y={y + 22}>
            {label}
          </text>
          <text fill="#e8fffb" fontSize={12} x={x + 10} y={y + 40}>
            {formatNumber(value)}
          </text>
          <text fill="#d4f7ef" fontSize={11} x={x + 10} y={y + 56}>
            {percent}% of total
          </text>
        </>
      ) : null}
    </g>
  );
}

function TreemapTooltip({ active, payload }: TreemapTooltipProps) {
  const item = payload?.[0]?.payload;

  if (!active || !item) {
    return null;
  }

  return (
    <div className="chart-tooltip">
      <strong>{item.country}</strong>
      <span>{formatNumber(item.value)}</span>
      <small>{item.percent}% of total</small>
    </div>
  );
}

export default function CovidTreemap({ data, error, isLoading, metric }: CovidTreemapProps) {
  const chartData: TreemapDisplayItem[] = data.map((item, index) => ({
    ...item,
    fill: colors[index % colors.length],
    name: item.country
  }));

  if (isLoading) {
    return <div className="visual-placeholder">Loading treemap</div>;
  }

  if (error) {
    return <div className="visual-placeholder error">{error}</div>;
  }

  if (chartData.length === 0) {
    return <div className="visual-placeholder">No treemap data</div>;
  }

  return (
    <div className="visual-surface">
      <div className="chart-caption">{metricLabels[metric]} by country</div>
      <ResponsiveContainer height={380} width="100%">
        <Treemap
          content={<TreemapCell />}
          data={chartData}
          dataKey="value"
          nameKey="country"
          stroke="#eef8f2"
        >
          <Tooltip content={<TreemapTooltip />} />
        </Treemap>
      </ResponsiveContainer>
    </div>
  );
}
