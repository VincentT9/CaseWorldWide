import type { WorldSummary } from "../types/covid";

interface WorldSummaryCardsProps {
  isLoading: boolean;
  summary: WorldSummary | null;
}

const emptySummary: WorldSummary = {
  confirmed: 0,
  active: 0,
  recovered: 0,
  deaths: 0,
  dailyIncrease: 0
};

function formatNumber(value: number) {
  return new Intl.NumberFormat("en-US").format(value);
}

export default function WorldSummaryCards({ isLoading, summary }: WorldSummaryCardsProps) {
  const currentSummary = summary ?? emptySummary;
  const cards = [
    { label: "Confirmed", value: currentSummary.confirmed, tone: "confirmed" },
    { label: "Active", value: currentSummary.active, tone: "active" },
    { label: "Recovered", value: currentSummary.recovered, tone: "recovered" },
    { label: "Deaths", value: currentSummary.deaths, tone: "deaths" },
    { label: "Daily Increase", value: currentSummary.dailyIncrease, tone: "daily" }
  ];

  return (
    <div className="summary-grid">
      {cards.map((card) => (
        <article className={`summary-card ${card.tone}`} key={card.label}>
          <span>{card.label}</span>
          <strong>{isLoading ? "Loading" : formatNumber(card.value)}</strong>
        </article>
      ))}
    </div>
  );
}
