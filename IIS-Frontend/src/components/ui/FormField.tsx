import type { ReactNode } from 'react';

interface FormFieldProps {
  label: string;
  children: ReactNode;
  hint?: string;
  className?: string;
}

/** Omotač za polja forme koji obezbeđuje isti raspored i stil. */
export function FormField({ label, children, hint, className = '' }: FormFieldProps) {
  return (
    <div className={`field modal-field ${className}`}>
      <label>{label}</label>
      {children}
      {hint && <small>{hint}</small>}
    </div>
  );
}
