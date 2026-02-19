import React from "react";
import { Home, User, Briefcase, Trophy } from "lucide-react";
import { useStore, Screen } from "../store/useStore";

const tabs: { id: Screen; label: string; icon: React.ReactNode }[] = [
  { id: "dashboard", label: "Ana Sayfa", icon: <Home size={22} /> },
  { id: "career", label: "Kariyer", icon: <Briefcase size={22} /> },
  { id: "leaderboard", label: "Sıralama", icon: <Trophy size={22} /> },
  { id: "profile", label: "Profil", icon: <User size={22} /> },
];

export function BottomNav() {
  const { screen, setScreen } = useStore();
  return (
    <nav className="fixed bottom-0 left-1/2 -translate-x-1/2 w-full max-w-[430px] bg-[#160D2E] border-t border-white/10 flex z-40">
      {tabs.map((t) => (
        <button
          key={t.id}
          onClick={() => setScreen(t.id)}
          className={`flex-1 flex flex-col items-center gap-1 py-3 text-xs transition-colors ${
            screen === t.id ? "text-violet-400" : "text-white/40 hover:text-white/70"
          }`}
        >
          {t.icon}
          {t.label}
        </button>
      ))}
    </nav>
  );
}
