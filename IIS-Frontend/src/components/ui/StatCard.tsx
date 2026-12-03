import type { LucideIcon } from 'lucide-react';

interface StatCardProps {
  icon: LucideIcon;
  label: string;
  value: number;
}

/** Kartica sa brojčanim pregledom podataka na kontrolnoj tabli. */
export function StatCard({ icon: Icon, label, value }: StatCardProps) {
  return (
    <div className="stat-card">
      <div className="stat-icon"><Icon size={19} /></div>
      <div><strong>{value}</strong><span>{label}</span></div>
    </div>
  );
}
