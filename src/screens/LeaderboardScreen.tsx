import React from "react";
import { useStore, getLevel } from "../store/useStore";

const MOCK_USERS = [
  { name: "Zeynep A.", xp: 1850, level: "Etki Sahibi", avatar: "👩‍💻" },
  { name: "Mehmet K.", xp: 1420, level: "Destek Veren", avatar: "👨‍🏫" },
  { name: "Ayşe B.", xp: 980, level: "Destek Veren", avatar: "👩‍🎓" },
  { name: "Ahmet Kaya", xp: 0, level: "Katılımcı", avatar: "👤", isMe: true },
  { name: "Can Y.", xp: 560, level: "Destek Veren", avatar: "👨‍💼" },
  { name: "Selin T.", xp: 380, level: "Bağlantı Kurucu", avatar: "👩‍💼" },
  { name: "Burak O.", xp: 220, level: "Bağlantı Kurucu", avatar: "👨‍🔬" },
  { name: "Deniz P.", xp: 150, level: "Katılımcı", avatar: "👩‍🎨" },
];

export function LeaderboardScreen() {
  const { xp } = useStore();
  const myLevel = getLevel(xp);

  const merged = MOCK_USERS.map((u) => u.isMe ? { ...u, xp, level: myLevel } : u)
    .sort((a, b) => b.xp - a.xp);

  const medals = ["🥇", "🥈", "🥉"];

  return (
    <div className="pb-24 min-h-screen">
      <div className="px-5 pt-10 pb-6">
        <h1 className="text-2xl font-bold">Topluluk Sıralaması</h1>
        <p className="text-white/50 text-sm mt-1">Katkına göre yüksel</p>
      </div>

      {/* Top 3 */}
      <div className="px-5 mb-6">
        <div className="flex items-end justify-center gap-3">
          {[merged[1], merged[0], merged[2]].map((u, i) => {
            const pos = i === 0 ? 2 : i === 1 ? 1 : 3;
            const heights = ["h-24", "h-32", "h-20"];
            return (
              <div key={u.name} className="flex flex-col items-center gap-2" style={{ flex: 1 }}>
                <div className="text-2xl">{u.avatar}</div>
                <p className="text-xs text-center font-medium truncate w-full text-center">{u.name}</p>
                <p className="text-xs text-violet-300">{u.xp} XP</p>
                <div
                  className={`w-full ${heights[i]} rounded-t-xl flex items-center justify-center text-2xl ${
                    pos === 1 ? "bg-gradient-to-t from-amber-600 to-amber-400" :
                    pos === 2 ? "bg-gradient-to-t from-slate-600 to-slate-400" :
                    "bg-gradient-to-t from-orange-800 to-orange-600"
                  }`}
                >
                  {medals[pos - 1]}
                </div>
              </div>
            );
          })}
        </div>
      </div>

      {/* Full list */}
      <div className="px-5 space-y-2">
        {merged.map((u, i) => (
          <div
            key={u.name}
            className={`flex items-center gap-3 rounded-xl px-4 py-3 border ${
              u.isMe
                ? "bg-violet-900/30 border-violet-500/40"
                : "bg-white/5 border-white/5"
            }`}
          >
            <span className="text-white/40 text-sm w-6 text-center font-mono">
              {i < 3 ? medals[i] : `${i + 1}`}
            </span>
            <span className="text-xl">{u.avatar}</span>
            <div className="flex-1 min-w-0">
              <p className={`text-sm font-medium ${u.isMe ? "text-violet-300" : ""}`}>
                {u.name} {u.isMe && "(Sen)"}
              </p>
              <p className="text-white/30 text-xs">{u.level}</p>
            </div>
            <span className="text-violet-300 text-sm font-bold">{u.xp} XP</span>
          </div>
        ))}
      </div>
    </div>
  );
}
