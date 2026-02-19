import { create } from "zustand";

export type Level = "Katılımcı" | "Bağlantı Kurucu" | "Destek Veren" | "Etki Sahibi" | "Lider";

const LEVEL_THRESHOLDS: Record<Level, number> = {
  "Katılımcı": 0,
  "Bağlantı Kurucu": 200,
  "Destek Veren": 500,
  "Etki Sahibi": 1000,
  "Lider": 2000,
};

const LEVELS: Level[] = ["Katılımcı", "Bağlantı Kurucu", "Destek Veren", "Etki Sahibi", "Lider"];

function getLevel(xp: number): Level {
  let level: Level = "Katılımcı";
  for (const l of LEVELS) {
    if (xp >= LEVEL_THRESHOLDS[l]) level = l;
  }
  return level;
}

function nextLevelXP(xp: number): number {
  const level = getLevel(xp);
  const idx = LEVELS.indexOf(level);
  if (idx === LEVELS.length - 1) return LEVEL_THRESHOLDS["Lider"];
  return LEVEL_THRESHOLDS[LEVELS[idx + 1]];
}

export type FloatingReward = { id: number; text: string; x: number; y: number; color: string };
export type Activity = { id: number; text: string; xp: number; coin: number; time: string; icon: string };
export type Screen = "dashboard" | "profile" | "career" | "leaderboard";

interface State {
  screen: Screen;
  xp: number;
  coin: number;
  floats: FloatingReward[];
  activities: Activity[];
  levelUpVisible: boolean;
  prevLevel: Level;
  badges: string[];

  setScreen: (s: Screen) => void;
  contribute: (label: string, xpGain: number, coinGain: number, icon: string, x: number, y: number) => void;
  dismissLevelUp: () => void;
  removeFloat: (id: number) => void;
  spendCoin: (amount: number) => boolean;
}

let floatId = 0;
let actId = 0;

export const useStore = create<State>((set, get) => ({
  screen: "dashboard",
  xp: 80,
  coin: 120,
  floats: [],
  activities: [
    { id: actId++, text: "Platforma katıldın", xp: 50, coin: 30, time: "2 saat önce", icon: "🎉" },
    { id: actId++, text: "Profil tamamlandı", xp: 30, coin: 20, time: "2 saat önce", icon: "✅" },
  ],
  levelUpVisible: false,
  prevLevel: "Katılımcı",
  badges: ["🌱 Başlangıç"],

  setScreen: (screen) => set({ screen }),

  contribute: (label, xpGain, coinGain, icon, x, y) => {
    const { xp, coin, floats, activities } = get();
    const oldLevel = getLevel(xp);
    const newXP = xp + xpGain;
    const newLevel = getLevel(newXP);
    const leveledUp = newLevel !== oldLevel;

    const newFloats: FloatingReward[] = [
      ...floats,
      { id: floatId++, text: `+${xpGain} XP`, x, y: y - 20, color: "#7C3AED" },
      { id: floatId++, text: `+${coinGain} 🪙`, x: x + 70, y: y - 40, color: "#F59E0B" },
    ];

    const now = new Date();
    const timeStr = `${now.getHours()}:${String(now.getMinutes()).padStart(2, "0")}`;

    const newActivity: Activity = {
      id: actId++,
      text: label,
      xp: xpGain,
      coin: coinGain,
      time: "Az önce",
      icon,
    };

    const newBadges = [...get().badges];
    if (newXP >= 200 && !newBadges.includes("🤝 Bağlantı Kurucu")) newBadges.push("🤝 Bağlantı Kurucu");
    if (newXP >= 500 && !newBadges.includes("💡 Destek Veren")) newBadges.push("💡 Destek Veren");

    set({
      xp: newXP,
      coin: coin + coinGain,
      floats: newFloats,
      activities: [newActivity, ...activities].slice(0, 20),
      levelUpVisible: leveledUp,
      prevLevel: oldLevel,
      badges: newBadges,
    });

    setTimeout(() => {
      const f = get().floats;
      set({ floats: f.filter((fl) => !newFloats.map((nf) => nf.id).includes(fl.id)) });
    }, 1400);
  },

  dismissLevelUp: () => set({ levelUpVisible: false }),
  removeFloat: (id) => set({ floats: get().floats.filter((f) => f.id !== id) }),

  spendCoin: (amount) => {
    const { coin } = get();
    if (coin < amount) return false;
    set({ coin: coin - amount });
    return true;
  },
}));

export { getLevel, nextLevelXP, LEVEL_THRESHOLDS, LEVELS };
