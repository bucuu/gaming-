import React, { useRef } from "react";
import { useStore, getLevel, nextLevelXP, LEVEL_THRESHOLDS } from "../store/useStore";

const ACTIONS = [
  { label: "Post Paylaş", icon: "📝", xp: 25, coin: 15, desc: "Bilgi ve deneyimini paylaş" },
  { label: "Mentorluk", icon: "🤝", xp: 60, coin: 40, desc: "Birine destek ol" },
  { label: "Etkinlik", icon: "🎯", xp: 40, coin: 25, desc: "Etkinliğe katıl veya düzenle" },
  { label: "CV Yükle", icon: "📄", xp: 20, coin: 10, desc: "Profilini güçlendir" },
  { label: "Eğitim Ver", icon: "🎓", xp: 80, coin: 50, desc: "Toplulukla paylaş" },
  { label: "Referans Ver", icon: "⭐", xp: 50, coin: 30, desc: "Birine güven ver" },
];

export function DashboardScreen() {
  const { xp, coin, activities, contribute } = useStore();
  const level = getLevel(xp);
  const nextXP = nextLevelXP(xp);
  const curLevelXP = LEVEL_THRESHOLDS[level];
  const progress = Math.min(((xp - curLevelXP) / (nextXP - curLevelXP)) * 100, 100);
  const containerRef = useRef<HTMLDivElement>(null);

  const handleAction = (action: typeof ACTIONS[0], e: React.MouseEvent) => {
    const rect = (e.currentTarget as HTMLElement).getBoundingClientRect();
    contribute(action.label, action.xp, action.coin, action.icon, rect.left + rect.width / 2 - 30, rect.top);
  };

  return (
    <div ref={containerRef} className="pb-24 min-h-screen">
      {/* Header */}
      <div className="relative px-5 pt-10 pb-6 bg-gradient-to-br from-violet-950 via-[#160D2E] to-indigo-950">
        <div className="absolute inset-0 opacity-20"
          style={{ background: "radial-gradient(circle at 70% 30%, #7C3AED 0%, transparent 60%)" }} />
        <div className="relative flex justify-between items-start mb-6">
          <div>
            <p className="text-white/50 text-sm">Merhaba 👋</p>
            <h1 className="text-2xl font-bold">Ahmet Kaya</h1>
            <span className="inline-block mt-1 px-3 py-0.5 bg-violet-500/20 rounded-full text-violet-300 text-xs font-medium border border-violet-500/30">
              {level}
            </span>
          </div>
          <div className="text-right">
            <div className="flex items-center gap-2 bg-amber-500/10 border border-amber-500/30 rounded-2xl px-4 py-2">
              <span className="text-amber-400 text-lg">🪙</span>
              <span className="text-amber-300 font-bold text-xl">{coin}</span>
            </div>
          </div>
        </div>

        {/* XP Bar */}
        <div className="relative bg-white/5 rounded-2xl p-4 border border-white/10">
          <div className="flex justify-between items-center mb-3">
            <span className="text-white/60 text-sm">XP</span>
            <span className="text-violet-300 font-bold">{xp} / {nextXP}</span>
          </div>
          <div className="h-3 bg-white/10 rounded-full overflow-hidden">
            <div
              className="h-full rounded-full xp-bar-fill transition-all duration-700"
              style={{ width: `${progress}%` }}
            />
          </div>
          <p className="text-white/30 text-xs mt-2 text-right">
            Sonraki seviye: {nextXP - xp} XP
          </p>
        </div>
      </div>

      {/* Actions */}
      <div className="px-5 mt-6">
        <h2 className="text-white/70 text-sm font-medium mb-3 uppercase tracking-wider">Katkı Yap</h2>
        <div className="grid grid-cols-2 gap-3">
          {ACTIONS.map((action) => (
            <button
              key={action.label}
              onClick={(e) => handleAction(action, e)}
              className="relative overflow-hidden bg-white/5 hover:bg-white/10 active:scale-95 border border-white/10 hover:border-violet-500/40 rounded-2xl p-4 text-left transition-all duration-150"
            >
              <div className="text-3xl mb-2">{action.icon}</div>
              <p className="font-semibold text-sm">{action.label}</p>
              <p className="text-white/40 text-xs mt-0.5">{action.desc}</p>
              <div className="flex gap-2 mt-3">
                <span className="text-xs bg-violet-500/20 text-violet-300 px-2 py-0.5 rounded-full">+{action.xp} XP</span>
                <span className="text-xs bg-amber-500/20 text-amber-300 px-2 py-0.5 rounded-full">+{action.coin} 🪙</span>
              </div>
            </button>
          ))}
        </div>
      </div>

      {/* Activity Feed */}
      <div className="px-5 mt-6">
        <h2 className="text-white/70 text-sm font-medium mb-3 uppercase tracking-wider">Son Aktiviteler</h2>
        <div className="space-y-2">
          {activities.slice(0, 6).map((a) => (
            <div key={a.id} className="flex items-center gap-3 bg-white/5 rounded-xl px-4 py-3 border border-white/5">
              <span className="text-2xl">{a.icon}</span>
              <div className="flex-1 min-w-0">
                <p className="text-sm font-medium truncate">{a.text}</p>
                <p className="text-white/30 text-xs">{a.time}</p>
              </div>
              <div className="text-right shrink-0">
                <p className="text-violet-300 text-xs">+{a.xp} XP</p>
                <p className="text-amber-300 text-xs">+{a.coin} 🪙</p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
