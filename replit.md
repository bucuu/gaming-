# GKL Village - Community Gaming App

## Overview
A mobile community gaming app for GKL students (batches 11-26) featuring a 2D village world built with Phaser.js. Users navigate by dragging the village map and tapping buildings to access features like Class Houses, Career Express, Vision Hall, Agora (community feed), Chat Cafe, and Profile.

## Tech Stack
- **Game Engine**: Phaser.js 3 (village map, touch/drag, animations, sprites)
- **UI Framework**: React 18 (profile, chat, goals, forms - as overlays on top of Phaser)
- **State Bridge**: Zustand (connects Phaser game state to React)
- **Styling**: TailwindCSS + DM Sans / Libre Baskerville fonts
- **Animations**: Framer Motion (overlay transitions)
- **Backend**: Node.js + Express API
- **Database**: PostgreSQL + Drizzle ORM
- **Validation**: Zod
- **Mobile**: PWA (manifest.json) + Capacitor config ready for App Store submission

## Project Architecture
```
client/src/
├── game/           # Phaser game layer
│   ├── PhaserGame.tsx    # React wrapper for Phaser canvas
│   ├── VillageScene.ts   # Main game scene (buildings, camera, input)
│   ├── GameOverlay.tsx   # React overlay system for building interiors
│   └── VillageHUD.tsx    # HUD showing XP, coins, level
├── bridge/
│   └── gameStore.ts      # Zustand store (Phaser <-> React communication)
├── pages/          # React pages (rendered inside overlays)
│   ├── Agora.tsx         # Community feed
│   ├── Goals.tsx         # Vision board / goal tracking
│   ├── Drops.tsx         # Career Express / opportunity drops
│   ├── Profile.tsx       # User profile
│   ├── ChatPage.tsx      # Batch/global chat
│   ├── ClassHouse.tsx    # Batch-specific community space
│   └── Onboarding.tsx    # New user onboarding flow
├── hooks/          # React Query hooks for API calls
├── components/ui/  # Shadcn UI components
└── App.tsx         # Main app entry (Phaser + React overlay system)

server/
├── routes.ts       # Express API routes
├── storage.ts      # Database storage interface
└── db.ts           # Drizzle database connection

shared/
├── schema.ts       # Drizzle schema (users, posts, goals, drops, bookings, messages)
└── routes.ts       # API contract definitions
```

## Navigation Model
- Phaser canvas stays mounted as base layer
- Player avatar walks to where user taps (tap-to-walk)
- Camera smoothly follows the avatar character
- When avatar approaches a building door, an "Enter" prompt appears
- Tapping "Enter" triggers avatar shrink animation, then `useGameStore.enterBuilding(id)`
- GameOverlay slides up from bottom (Framer Motion spring animation)
- Closing overlay restores avatar with pop-in animation via exit callback

## Buildings in Village
- Agora (pink) - Community feed / social posts
- Class House (rose) - Batch-specific area
- Career Express (orange) - Opportunity drops / mentorship bookings
- Vision Hall (purple) - Goal tracking / vision board
- Chat Cafe (sky blue) - Messaging
- Profile Hut (amber) - User profile / stats

## Recent Changes
- 2026-02-18: Added player avatar with tap-to-walk, camera follow, building proximity "Enter" prompts
- 2026-02-18: Rebuilt frontend with Phaser.js game engine + React overlay system
- 2026-02-18: Added Zustand bridge store for game-React communication
- 2026-02-18: Added PWA manifest, mobile meta tags, Capacitor config
- 2026-02-18: Generated game assets (grass terrain, pink house, app icons)

## User Preferences
- Barbie-inspired aesthetic: pink houses, warm sunset colors, green grass
- Mobile-first: touch controls, tap-to-walk avatar, camera follows player
- Game-like feel: XP, coins, levels, particle effects
- Target: installable mobile app via PWA, later Capacitor for stores
