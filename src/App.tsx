import React from "react";
import { useStore } from "./store/useStore";
import { BottomNav } from "./components/BottomNav";
import { FloatingRewards } from "./components/FloatingRewards";
import { LevelUpModal } from "./components/LevelUpModal";
import { DashboardScreen } from "./screens/DashboardScreen";
import { ProfileScreen } from "./screens/ProfileScreen";
import { CareerScreen } from "./screens/CareerScreen";
import { LeaderboardScreen } from "./screens/LeaderboardScreen";

export default function App() {
  const { screen } = useStore();
  return (
    <div className="relative min-h-screen bg-[#0F0A1E] text-white">
      {screen === "dashboard" && <DashboardScreen />}
      {screen === "profile" && <ProfileScreen />}
      {screen === "career" && <CareerScreen />}
      {screen === "leaderboard" && <LeaderboardScreen />}
      <BottomNav />
      <FloatingRewards />
      <LevelUpModal />
    </div>
  );
}
