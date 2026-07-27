# TradingCoins

A self-hosted Solana cryptocurrency trading platform with automated trading bots, real-time portfolio tracking, and a responsive web dashboard.

## Overview

TradingCoins is a full-stack .NET 8 application that connects to the Solana blockchain and popular DeFi APIs to automate token trading and monitor portfolio performance. It runs as a Windows Service on your own server and exposes a Blazor WebAssembly dashboard accessible from any browser.

## Features

### Trading
- **Multiple trading bot strategies** — Grid trading, profit-token bot, and two general-purpose bots (A/B), selectable via configuration
- **Jupiter DEX integration** — Token swaps routed through Jupiter for best price execution
- **Manual swap** — Trigger token swaps directly from the dashboard
- **Configurable slippage, limits, and retry logic**

### Market Data
- **Real-time token prices** via CoinGecko Pro API
- **Token discovery** via Jupiter API — continuously scans for new tradable tokens
- **Liquidity monitoring** via Raydium API
- **Organic score filtering** — filters out low-quality tokens based on transaction activity

### Portfolio Management
- **Multi-wallet tracking** — monitor balances across multiple Solana wallets
- **SOL and SPL token balance tracking** — including Token-2022 (Token Extensions)
- **PnL calculation** — per-token and aggregate profit/loss tracking
- **Transaction history** with aggregation and analytics
- **Token favorites and exclusion lists**

### Infrastructure
- **6 background workers** running continuously — price polling, token discovery, blockchain monitoring, trade execution, and real-time UI push
- **Real-time dashboard updates** via SignalR
- **Telegram notifications** for trade events and alerts
- **Structured logging** via Serilog
- **Windows Service** deployment support
- **Automatic database migrations** on startup

### Dashboard
- Responsive Blazor WebAssembly UI — works on desktop and mobile
- Real-time portfolio overview with PnL, balances, and top tokens
- Token management — settings, filters, freeze/unfreeze
- Transaction history viewer
- Server and trading configuration panels

## Architecture

The solution follows Clean Architecture with four main layers:

```
TradingCoins/
├── Server/          # ASP.NET Core host — API controllers, SignalR hub, background workers
├── Client/          # Blazor WebAssembly frontend
├── Application/     # Business logic — trading strategies, service orchestration
├── Infrastructure/  # External API clients — CoinGecko, Jupiter, Raydium, Telegram, Solnet
├── Persistence/     # Entity Framework Core — SQL Server, repositories, migrations
├── Shared/          # DTOs, entities, constants shared between Server and Client
└── External/Solnet/ # Bundled Solnet library (see Third-party Libraries)
```

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core 8, C# |
| Frontend | Blazor WebAssembly |
| Database | SQL Server via Entity Framework Core 8 |
| Real-time | SignalR |
| Blockchain | Solana (via Solnet) |
| Logging | Serilog |
| DEX | Jupiter Aggregator |
| Prices | CoinGecko Pro API |
| Liquidity | Raydium API |
| Notifications | Telegram Bot API |
| RPC | QuickNode |

## Configuration

All sensitive values are managed via [ASP.NET Core User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets). The `appsettings.json` file uses `{PUT_IT_IN_SECRET}` as a placeholder for every value that must be supplied at runtime.

**Required secrets:**

| Key | Description |
|---|---|
| `DevOptions:ApiPassword` | Password for the web dashboard |
| `ConnectionStrings:SqlServer` | SQL Server connection string |
| `SolnetOptions:MnemonicEncrypted` | AES-encrypted wallet mnemonic (use the included `EncryptionTool`) |
| `SolnetOptions:QuickNodeHttpProvider` | QuickNode HTTP RPC endpoint |
| `SolnetOptions:QuickNodeWssProvider` | QuickNode WebSocket RPC endpoint |
| `CoinGeckoOptions:ApiKey` | CoinGecko Pro API key |
| `TelegramOptions:TelegramBotToken` | Telegram bot token |
| `TelegramOptions:TelegramChatId` | Telegram chat ID for notifications |
| `GeneralOptions:ReferenceTradingCoins` | Comma-separated reference token addresses |

**Set secrets locally:**
```bash
cd TradingCoins/Server
dotnet user-secrets set "ConnectionStrings:SqlServer" "your-connection-string"
dotnet user-secrets set "DevOptions:ApiPassword" "your-password"
# ... repeat for all required keys
```

**Encrypting your wallet mnemonic:**

The mnemonic is never stored in plain text. Use the included `EncryptionTool` to produce an encrypted value:
```bash
cd Tools/EncryptionTool
dotnet run
# Enter your mnemonic phrase when prompted
# Copy the output and set it as SolnetOptions:MnemonicEncrypted
```
Set your own encryption key in `Tools/EncryptionTool/Program.cs` and `TradingCoins/Application/Configuration/SolnetOptions.cs` — both files contain a `{REPLACE_WITH_REAL_ONE}` placeholder.

## Getting Started

**Prerequisites:**
- .NET 8 SDK
- SQL Server (local or remote)
- QuickNode account (Solana RPC)
- CoinGecko Pro API key

**Run in development:**
```bash
cd TradingCoins/Server
dotnet run
```

The server starts on `https://localhost:5049`. The Blazor client is served automatically.

**Deploy as a Windows Service:**
```bash
dotnet publish -c Release -o ./publish
sc create TradingCoins binPath="C:\path\to\publish\TradingCoins.Server.exe"
sc start TradingCoins
```

## Trading Strategies

The active strategy is selected via `GeneralOptions:TradingBotService` in configuration:

| Value | Strategy |
|---|---|
| `TradingBotAService` | General-purpose bot A |
| `TradingBotBService` | General-purpose bot B |
| `GridTradingBotService` | Grid trading — places layered buy/sell orders across a price range |
| `ProfitTokenBotService` | Accumulates SOL profits and reinvests into a configured profit token |

## Third-party Libraries

This project includes a modified copy of [Solnet](https://github.com/bmresearch/Solnet) by BlockMountain Research, licensed under the MIT License. The bundled version adds **Token-2022 (Token Extensions) support**, which is not present in the upstream library as of v8.7.0.

See [`TradingCoins/External/Solnet/LICENSE`](TradingCoins/External/Solnet/LICENSE) for the full license text.

## Security Notes

- All secrets are managed via ASP.NET Core User Secrets — never committed to source control
- The wallet mnemonic is AES-encrypted at rest
- The dashboard is protected by a password sent via `Authorization: Bearer` header
- Authentication attempts are rate-limited to 5 per minute per IP
- General API endpoints are rate-limited to 60 requests per minute per IP
