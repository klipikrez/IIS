import { AlertCircle, CheckCircle2, X } from 'lucide-react';

interface FeedbackAlertProps {
  type: 'error' | 'success';
  message: string;
  onClose: () => void;
}

/** Obaveštenja o uspešnim akcijama i greškama API-ja. */
export function FeedbackAlert({ type, message, onClose }: FeedbackAlertProps) {
  const Icon = type === 'error' ? AlertCircle : CheckCircle2;
  return (
    <div className={`alert ${type}`} role="status">
      <Icon size={18} />
      <span>{message}</span>
      <button type="button" aria-label="Zatvori obaveštenje" onClick={onClose}>
        <X size={16} />
      </button>
    </div>
  );
}
