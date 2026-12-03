import type { Status } from '../../model';

interface StatusBadgeProps {
  status: Status | string;
}

/** Jedinstven prikaz statusa kroz sve administrativne stranice. */
export function StatusBadge({ status }: StatusBadgeProps) {
  const variant = status === 'Aktivan' ? 'active' : status === 'Pasivan' ? 'inactive' : 'pending';
  return <span className={`status-pill ${variant}`}>{status}</span>;
}
