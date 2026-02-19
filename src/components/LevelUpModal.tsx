import React, { useEffect, useState } from "react";
import { useStore, getLevel } from "../store/useStore";

export function LevelUpModal() {
  const { levelUpVisible, xp, prevLevel, dismissLevelUp } = useStore();
  const newLevel = getLevel(xp);
  const [visible, setVisible] = useState(false);

  useEffect(() => {
    if (levelUpVisible) {
      setVisible(true);
      const t = setTimeout(dismissLevelUp, 3500);
      return () => clearTimeout(t);
    }
  }, [levelUpVisible]);

  if (!levelUpVisible && !visible) return null;

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/70 backdrop-blur-sm"
      onClick={dismissLevelUp}
    >
      <div className="text-center px-8 py-10 rounded-3xl bg-gradient-to-br from-violet-900 to-indigo-900 border border-violet-400/40 shadow-2xl animate-bounce-in">
        <div className="text-6xl mb-4">🏆</div>
        <p className="text-white/60 mb-1">Seviye Atladın!</p>
        <p className="text-3xl font-bold text-violet-300 mb-1">{prevLevel}</p>
        <p className="text-white/40 text-xl my-2">→</p>
        <p className="text-3xl font-bold text-amber-300">{newLevel}</p>
        <p className="text-white/40 text-sm mt-4">Yeni özellikler açıldı ✨</p>
      </div>
    </div>
  );
}
