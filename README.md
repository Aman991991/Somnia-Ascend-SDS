<p align="center">
  <img src="https://github.com/AMAN991991/Somnia-Ascend-SDS/raw/main/banner.png" 
       width="100%" alt="Somnia Ascend Streams Cover Art"/>
</p>

<h1 align="center">🌙 Somnia Ascend Streams</h1>
<h4 align="center">A mystical arcade runner powered by on-chain event streaming</h4>

<br>

## 🌌 Overview  
**Somnia Ascend Streams** transforms a classic side-scrolling runner into a fully transparent, blockchain-linked experience.  
Players glide through a haunting world, avoid hostile creatures, gather coins, trigger abilities, and survive as long as possible while the game records every moment on the Somnia network.

Instead of storing data on conventional servers, the entire journey is preserved **as a live on-chain event stream**.

<br>

## 🌀 Core Gameplay  
- Swift left-to-right movement through a twilight-themed world  
- Aerial enemies and magical attacks  
- Collectible boosts and power-ups  
- Increasing speed and difficulty over time  
- Highly replayable score-chasing loop  

The gameplay is built around movement, rhythm, and quick decision-making.

<br>

## 🔮 On-Chain Streaming (SDS)  
The game continuously emits structured gameplay events to **Somnia Data Streams**, letting anyone inspect or verify what happened during a run.

The stream captures:  
- Coins picked up  
- Shots fired  
- Damage dealt  
- Distance covered  
- Session outcomes  

This turns a simple runner into a **publicly observable**, **tamper-resistant** arcade experience.

<br>

## 🏅 Transparent Competition  
The scoreboard isn’t managed by a webserver—  
it’s derived entirely from the real-time stream.

- No hidden modifiers  
- No admin-controlled changes  
- Every score reflects real gameplay  
- Leaderboard logic is audit-friendly  

Players compete knowing their achievements are visible and provable.

<br>

## 🌐 Instant Browser Play  
Built with WebGL for fast loading and low friction:

- One-click play  
- Mobile + desktop browser support  
- Lightweight and responsive  
- Wallet-optional gameplay  

Perfect for showcasing SDS abilities in a compact game.

<br>

## ✨ Why It Matters  
Somnia Ascend Streams serves as a demonstration of **stream-first game design** —  
a model where gameplay exists locally, but its truth is preserved on-chain.

This creates possibilities for:  
- Stream-verified tournaments  
- Trustless rewards  
- Cross-game data reuse  
- Community tools that react to live gameplay

- ┌──────────────────────────────────────────────┐
│                Presentation Layer             │
│  (UI, HUD, Animations, Game Screens)          │
└──────────────────────────────────────────────┘
┌──────────────────────────────────────────────┐
│              Gameplay Logic Layer             │
│ PlayerController  •  EnemyController          │
│ PowerupSystem     •  ProjectileSystem         │
│ ScoreSystem       •  DifficultyScaler         │
└──────────────────────────────────────────────┘
┌──────────────────────────────────────────────┐
│              Game Management Layer            │
│ GameManager      •  EventManager             │
│ ObjectPooler     •  LevelGenerator           │
└──────────────────────────────────────────────┘
┌──────────────────────────────────────────────┐
│            SDS Integration Layer (Web3)       │
│ SDSStreamWriter  •  SDSStreamParser           │
│ LeaderboardClient (API)                       │
└──────────────────────────────────────────────┘
┌──────────────────────────────────────────────┐
│           Services & Utility Layer            │
│ AudioService  •  DataFormatter  •  RNG        │
└──────────────────────────────────────────────┘


<br>

## 👤 Creator  
Built by **Aman **  
Web3 Game Developer • SDS Integrator • Unity Designer  
