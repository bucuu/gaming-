import React from "react";
import { useStore } from "../store/useStore";

export function FloatingRewards() {
  const { floats } = useStore();
  return (
    <>
      {floats.map((f) => (
        <div
          key={f.id}
          className="float-up pointer-events-none fixed z-50 font-bold text-lg select-none"
          style={{ left: f.x, top: f.y, color: f.color }}
        >
          {f.text}
        </div>
      ))}
    </>
  );
}
