import React, { useState, useEffect } from 'react';

// ============================================================================
// GRACEFUL EDITORIAL IMAGE COMPONENT (Rich Tinted Fallback - Zero Blank Boxes)
// ============================================================================
export default function EditorialImage({ src, alt, accentHex = '#C8A97E', className = '' }) {
  const [imgSrc, setImgSrc] = useState(src);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    setImgSrc(src);
    setFailed(false);
  }, [src]);

  if (failed) {
    return (
      <div
        className={`relative flex flex-col items-center justify-center p-6 text-center border border-[#E7E2D8] overflow-hidden ${className}`}
        style={{
          background: `linear-gradient(155deg, #F3EFEA 0%, #E7DFD2 55%, ${accentHex}33 100%)`
        }}
      >
        <svg
          viewBox="0 0 96 112"
          className="w-16 h-20 mb-3 text-[#1C1917]/75"
          fill="none"
          stroke="currentColor"
          strokeWidth="1.5"
        >
          <path d="M28 14H68L76 98H53L48 44L43 98H20L28 14Z" />
          <line x1="27" y1="24" x2="69" y2="24" />
          <line x1="38" y1="24" x2="34" y2="95" strokeDasharray="2 2" />
          <line x1="58" y1="24" x2="62" y2="95" strokeDasharray="2 2" />
        </svg>
        <span className="font-serif text-[10px] tracking-[0.32em] uppercase text-[#9B7B4F] font-semibold mb-1">
          AURELIA ATELIER
        </span>
        <span className="text-xs font-medium text-[#141414] line-clamp-2 max-w-[190px]">
          {alt}
        </span>
      </div>
    );
  }

  return (
    <img
      src={imgSrc}
      alt={alt}
      loading="lazy"
      onError={() => setFailed(true)}
      className={className}
    />
  );
}
