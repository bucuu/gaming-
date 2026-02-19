import React, { useState } from "react";
import { Lock, Zap, Users, Star } from "lucide-react";
import { useStore } from "../store/useStore";

const OPPORTUNITIES = [
  {
    id: 1, title: "Senior Frontend Developer", company: "TechCorp A.Ş.", type: "İş İlanı",
    seats: 3, coinCost: 50, xpMin: 100, icon: "💼",
    tags: ["React", "TypeScript", "Uzaktan"],
  },
  {
    id: 2, title: "VIP Networking Etkinliği", company: "Startup İstanbul", type: "Etkinlik",
    seats: 10, coinCost: 80, xpMin: 200, icon: "🎪",
    tags: ["Network", "Startup", "İstanbul"],
  },
  {
    id: 3, title: "1-1 Mentorluk — Elif Demir", company: "Google Alumni", type: "Mentorluk",
    seats: 2, coinCost: 120, xpMin: 150, icon: "🧠",
    tags: ["Kariyer", "Tech", "30dk"],
  },
  {
    id: 4, title: "Product Manager — Seri A Startup", company: "Gizli Şirket", type: "İş İlanı",
    seats: 1, coinCost: 60, xpMin: 300, icon: "🚀",
    tags: ["PM", "Seri A", "Hibrit"],
  },
  {
    id: 5, title: "Öne Çıkan Profil (7 gün)", company: "Platform", type: "Görünürlük",
    seats: 5, coinCost: 40, xpMin: 0, icon: "⭐",
    tags: ["Profil", "Görünürlük", "7 Gün"],
  },
];

export function CareerScreen() {
  const { xp, coin, spendCoin } = useStore();
  const [applied, setApplied] = useState<number[]>([]);
  const [toast, setToast] = useState<string | null>(null);

  const handleApply = (op: typeof OPPORTUNITIES[0]) => {
    if (xp < op.xpMin) {
      setToast(`Bu fırsat için ${op.xpMin} XP gerekiyor!`);
      setTimeout(() => setToast(null), 2500);
      return;
    }
    if (!spendCoin(op.coinCost)) {
      setToast("Yeterli Coin yok! Katkı yaparak Coin kazan.");
      setTimeout(() => setToast(null), 2500);
      return;
    }
    setApplied((prev) => [...prev, op.id]);
    setToast("✅ Başvurun alındı! Öncelikli görünürsün.");
    setTimeout(() => setToast(null), 2500);
  };

  return (
    <div className="pb-24 min-h-screen">
      <div className="px-5 pt-10 pb-6">
        <h1 className="text-2xl font-bold">Career Express</h1>
        <p className="text-white/50 text-sm mt-1">Sınırlı koltuklar — Coin harca, öne çık</p>

        <div className="flex gap-3 mt-4">
          <div className="flex items-center gap-2 bg-violet-500/10 border border-violet-500/30 rounded-xl px-3 py-2">
            <Zap size={16} className="text-violet-400" />
            <span className="text-violet-300 text-sm font-medium">{xp} XP</span>
          </div>
          <div className="flex items-center gap-2 bg-amber-500/10 border border-amber-500/30 rounded-xl px-3 py-2">
            <span className="text-amber-400">🪙</span>
            <span className="text-amber-300 text-sm font-medium">{coin} Coin</span>
          </div>
        </div>
      </div>

      <div className="px-5 space-y-4">
        {OPPORTUNITIES.map((op) => {
          const isLocked = xp < op.xpMin;
          const isApplied = applied.includes(op.id);
          return (
            <div
              key={op.id}
              className={`relative rounded-2xl border p-5 transition-all ${
                isApplied
                  ? "bg-emerald-900/20 border-emerald-500/30"
                  : isLocked
                  ? "bg-white/3 border-white/5 opacity-60"
                  : "bg-white/5 border-white/10 hover:border-violet-500/30"
              }`}
            >
              {isLocked && (
                <div className="absolute top-4 right-4">
                  <Lock size={16} className="text-white/30" />
                </div>
              )}
              <div className="flex items-start gap-3">
                <div className="text-3xl">{op.icon}</div>
                <div className="flex-1 min-w-0">
                  <span className="text-xs bg-indigo-500/20 text-indigo-300 px-2 py-0.5 rounded-full">
                    {op.type}
                  </span>
                  <h3 className="font-bold mt-1 leading-tight">{op.title}</h3>
                  <p className="text-white/50 text-sm">{op.company}</p>
                  <div className="flex flex-wrap gap-1.5 mt-2">
                    {op.tags.map((t) => (
                      <span key={t} className="text-xs bg-white/5 border border-white/10 px-2 py-0.5 rounded-lg text-white/50">
                        {t}
                      </span>
                    ))}
                  </div>
                </div>
              </div>

              <div className="flex items-center justify-between mt-4 pt-3 border-t border-white/10">
                <div className="flex items-center gap-3 text-xs text-white/40">
                  <span className="flex items-center gap-1">
                    <Users size={12} />
                    {op.seats} koltuk
                  </span>
                  {op.xpMin > 0 && (
                    <span className={xp >= op.xpMin ? "text-emerald-400" : "text-rose-400"}>
                      {op.xpMin} XP min
                    </span>
                  )}
                </div>
                <button
                  onClick={() => !isApplied && handleApply(op)}
                  disabled={isApplied}
                  className={`px-4 py-2 rounded-xl text-sm font-semibold transition-all ${
                    isApplied
                      ? "bg-emerald-600/30 text-emerald-300 cursor-default"
                      : isLocked
                      ? "bg-white/5 text-white/30 cursor-not-allowed"
                      : "bg-violet-600 hover:bg-violet-500 active:scale-95 text-white"
                  }`}
                >
                  {isApplied ? "✓ Başvuruldu" : `🪙 ${op.coinCost} Harca`}
                </button>
              </div>
            </div>
          );
        })}
      </div>

      {toast && (
        <div className="fixed bottom-24 left-1/2 -translate-x-1/2 w-[90%] max-w-sm bg-[#1E1040] border border-violet-500/40 rounded-2xl px-5 py-3 text-center text-sm shadow-xl z-50">
          {toast}
        </div>
      )}
    </div>
  );
}
