# Attendance Monitoring System (AMS) - Proof of Concept

Proof of Concept for the Attendance Monitoring System (AMS), built using a **three-tier architecture** comprising a **React + TypeScript (Vite) single-page application** for the presentation layer, a **.NET 10 ASP.NET Core Web API Modular Monolith** for the application layer and **PostgreSQL** for the data layer.

## Prerequisites

- **Docker Desktop** - running locally (on Windows, ensure the **WSL 2** backend is enabled in Docker Desktop settings).
- **Node.js** (includes `npm`).
- **.NET 10 SDK** *(optional - only required to run the automated unit tests locally).*

---

## Setup & Running Locally

### 1. Clone the Repository and CD Into the Root
Open a terminal (PowerShell on Windows) in a short directory path (C:\ drive on Windows to avoid long-path issues) and run:

```bash
git clone https://github.com/DawudMalik06/AmsPoC.git
cd AmsPoC
```

### 2. Configure Environment Variables

From the repository root, copy `.env.example` into a new `.env` file:

```bash
cp .env.example .env
```

Open `.env` and update the PostgreSQL values (`POSTGRES_PASSWORD`) if you want custom local database credentials.

You may also replace `JWT__SECRET_KEY` at your discretion. It must be **at least 32 characters** to pass startup validation. Alternatively, you can leave the remaining JWT defaults as provided.

### 3. Start the Backend API & PostgreSQL (Docker)

From the repository root, run:

```bash
docker compose up --build
```

Docker automatically restores all NuGet packages, builds the .NET 10 API container, starts PostgreSQL (`localhost:5432`), applies the EF Core migrations (`auth`, `academic`, `attendance`) and seeds the demo dataset.

Wait until the API is listening at `http://localhost:8080`.

### 4. Start the Frontend SPA

Open a second terminal and run:

```bash
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173` in your browser.

**Demo Accounts:** Pre-seeded Tutor and Module Leader login credentials are available directly on the login screen under **"Need help signing in?"**.

---

## Running Automated Tests (Optional)

Requires the **.NET 10 SDK**. From the repository root, run:

```bash
cd backend
dotnet test
```
to run 33 tests across 4 test files.

---

## Stopping & Resetting Data

**Stop containers (keeps database changes):**

```bash
docker compose down
```

**Stop containers and wipe the PostgreSQL volume (re-seeds fresh demo data on next start):**

```bash
docker compose down -v
```