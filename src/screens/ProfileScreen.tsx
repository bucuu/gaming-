import React from "react";
import { useStore, getLevel, nextLevelXP, LEVEL_THRESHOLDS, LEVELS } from "../store/useStore";

export function ProfileScreen() {
  const { xp, coin, badges, activities } = useStore();
  const level = getLevel(xp);
  const levelIdx = LEVELS.indexOf(level);

  return (
    <div className="pb-24 min-h-screen">
      {/* Hero */}
      <div className="relative px-5 pt-10 pb-8 bg-gradient-to-br from-indigo-950 to-[#0F0A1E] text-center">
        <div className="absolute inset-0 opacity-30"
          style={{ background: "radial-gradient(circle at 50% 0%, #4F46E5, transparent 60%)" }} />
        <div className="relative">
          <div className="w-20 h-20 rounded-full bg-gradient-to-br from-violet-500 to-indigo-600 mx-auto flex items-center justify-center text-4xl mb-3 shadow-lg shadow-violet-500/30">
            👤
          </div>
          <h1 className="text-2xl font-bold">Ahmet Kaya</h1>
          <p className="text-white/50 text-sm mt-1">ahmet@example.com</p>
          <span className="inline-block mt-2 px-4 py-1 bg-violet-500/20 rounded-full text-violet-300 text-sm font-medium border border-violet-500/30">
            {level}
          </span>
        </div>
      </div>

      {/* Stats */}
      <div className="px-5 -mt-2">
        <div className="grid grid-cols-3 gap-3 bg-[#160D2E] rounded-2xl border border-white/10 p-4">
          <div className="text-center">
            <p className="text-2xl font-bold text-violet-300">{xp}</p>
            <p className="text-white/40 text-xs mt-1">Toplam XP</p>
          </div>
          <div className="text-center border-x border-white/10">
            <p className="text-2xl font-bold text-amber-300">{coin}</p>
            <p className="text-white/40 text-xs mt-1">Coin</p>
          </div>
          <div className="text-center">
            <p className="text-2xl font-bold text-emerald-300">{activities.length}</p>
            <p className="text-white/40 text-xs mt-1">Katkı</p>
          </div>
        </div>
      </div>

      {/* Level Journey */}
      <div className="px-5 mt-6">
        <h2 className="text-white/70 text-sm font-medium mb-4 uppercase tracking-wider">Seviye Yolculuğu</h2>
        <div className="relative">
          <div className="absolute left-5 top-4 bottom-4 w-0.5 bg-white/10" />
          {LEVELS.map((l, i) => {
            const done = i < levelIdx;
            const active = i === levelIdx;
            return (
              <div key={l} className="relative flex items-center gap-4 mb-5">
                <div className={`w-10 h-10 rounded-full flex items-center justify-center z-10 shrink-0 border-2 transition-all ${
                  done ? "bg-violet-600 border-violet-400" :
                  active ? "bg-violet-900 border-violet-400 shadow-lg shadow-violet-500/40" :
                  "bg-[#160D2E] border-white/20"
                }`}>
                  <span className="text-lg">{done ? "✓" : active ? "⚡" : "○"}</span>
                </div>
                <div className="flex-1">
                  <p className={`font-semibold ${active ? "text-violet-300" : done ? "text-white/70" : "text-white/30"}`}>
                    {l}
                  </p>
                  <p className="text-white/30 text-xs">{LEVEL_THRESHOLDS[l]} XP gerekli</p>
                </div>
                {active && (
                  <span className="text-xs bg-violet-500/20 text-violet-300 px-2 py-0.5 rounded-full border border-violet-500/30">
                    Mevcut
                  </span>
                )}
              </div>
            );
          })}
        </div>
      </div>

      {/* Badges */}
      <div className="px-5 mt-4">
        <h2 className="text-white/70 text-sm font-medium mb-3 uppercase tracking-wider">Rozetler</h2>
        <div className="flex flex-wrap gap-2">
          {badges.map((b) => (
            <span key={b} className="px-3 py-1.5 bg-white/5 border border-white/10 rounded-xl text-sm">
              {b}
            </span>
          ))}
        </div>
      </div>
    </div>
  );
}
