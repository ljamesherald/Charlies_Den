import { useId } from "react";

interface CultureCupProps {
  /** How full the agar layer is, 0 to 1. */
  fill?: number;
  /** CSS color for the plantlet. Defaults to the brand leaf green. */
  leaf?: string;
  /** Draw a taller, leafier plantlet for detail views. */
  lush?: boolean;
  className?: string;
}

/**
 * A lidded tissue culture cup: clear vessel, amber agar, a plantlet growing from it.
 * It stands in for photography until real plant photos exist, and doubles as the
 * category selector graphic, where the agar level reflects how many plants are listed.
 */
export function CultureCup({ fill = 0.45, leaf = "var(--leaf)", lush = false, className }: CultureCupProps) {
  // useId output can contain characters that are awkward inside url(#...), so strip them.
  const clipId = `cup-${useId().replace(/[^a-zA-Z0-9_-]/g, "")}`;
  const level = Math.min(Math.max(fill, 0.12), 1);
  const agarTop = 112 - level * 48; // a full cup is still only about half agar, leaving room for the plantlet
  const stemBase = agarTop + 4;

  return (
    <svg viewBox="0 0 100 120" className={className} aria-hidden="true" focusable="false">
      <defs>
        <clipPath id={clipId}>
          <path d="M18 24 H82 L76 110 Q75.5 116 69 116 H31 Q24.5 116 24 110 Z" />
        </clipPath>
      </defs>

      {/* lid */}
      <rect x="12" y="10" width="76" height="14" rx="4" fill="var(--ink)" />
      <rect x="20" y="14" width="22" height="3" rx="1.5" fill="var(--glass)" opacity="0.35" />

      {/* vessel */}
      <path
        d="M18 24 H82 L76 110 Q75.5 116 69 116 H31 Q24.5 116 24 110 Z"
        fill="var(--glass)"
        stroke="var(--ink)"
        strokeWidth="2.5"
      />

      <g clipPath={`url(#${clipId})`}>
        <rect x="0" y={agarTop} width="100" height="120" fill="var(--agar)" />
        <rect x="0" y={agarTop} width="100" height="3" fill="var(--agar-edge)" />

        {/* plantlet */}
        <g stroke={leaf} strokeLinecap="round" fill="none" strokeWidth="3">
          <path d={`M50 ${stemBase} C50 ${stemBase - 18} 50 ${stemBase - 26} 50 ${stemBase - (lush ? 40 : 30)}`} />
          <path d={`M50 ${stemBase - 12} C42 ${stemBase - 18} 36 ${stemBase - 18} 31 ${stemBase - 24}`} />
          <path d={`M50 ${stemBase - 20} C58 ${stemBase - 26} 63 ${stemBase - 27} 69 ${stemBase - 33}`} />
          {lush && <path d={`M50 ${stemBase - 30} C44 ${stemBase - 38} 39 ${stemBase - 40} 35 ${stemBase - 46}`} />}
        </g>
        <g fill={leaf}>
          <ellipse cx="30" cy={stemBase - 25} rx="7" ry="4" transform={`rotate(-30 30 ${stemBase - 25})`} />
          <ellipse cx="70" cy={stemBase - 34} rx="8" ry="4.5" transform={`rotate(-25 70 ${stemBase - 34})`} />
          <ellipse cx="50" cy={stemBase - (lush ? 42 : 32)} rx="5" ry="7" />
          {lush && <ellipse cx="34" cy={stemBase - 47} rx="7" ry="4" transform={`rotate(25 34 ${stemBase - 47})`} />}
        </g>

        {/* glass highlight */}
        <path d="M27 30 L31 104" stroke="#fff" strokeWidth="3" opacity="0.55" strokeLinecap="round" />
      </g>
    </svg>
  );
}
