import type { ReactNode } from "react";

interface StatusMessageProps {
  title: string;
  children?: ReactNode;
  action?: ReactNode;
  role?: "status" | "alert";
}

/** Shared layout for empty, error and not-found states. */
export function StatusMessage({ title, children, action, role = "status" }: StatusMessageProps) {
  return (
    <div className="status-message" role={role}>
      <h2>{title}</h2>
      {children && <p>{children}</p>}
      {action}
    </div>
  );
}
