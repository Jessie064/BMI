# BMI Calculator

A BMI calculator with personalized recommendations, meal suggestions, and a weekly health plan.

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Frontend:** Plain HTML / CSS / JavaScript

## Project structure

```
BMI/
├── BmiApi/        # .NET backend
├── frontend/      # Static frontend (index.html, script.js, styles.css)
├── start.bat      # One-click launcher for both servers
└── README.md
```

## Prerequisites

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- Python 3 (for serving the frontend) **or** any static file server

## How to run

### Quick start (recommended)

From the project root, just double-click **`start.bat`** or run it from a terminal:

```powershell
# PowerShell
.\start.bat
```

```bash
# Command Prompt / Git Bash
start.bat
```

This opens two terminal windows automatically:
- **BMI Backend** on `http://localhost:5000`
- **BMI Frontend** on `http://localhost:8000`

Then open your browser to:

```
http://localhost:8000
```

To stop the servers, close the two terminal windows (or press `Ctrl+C` in each).

### Manual start (if you prefer)

If you'd rather start them yourself, you'll need **two terminals**.

**Terminal 1 — backend:**
```bash
cd BmiApi
dotnet run --urls "http://localhost:5000"
```

**Terminal 2 — frontend:**
```bash
cd frontend
python -m http.server 8000
```

> The frontend is hardcoded to call `http://localhost:5000/api/bmi`, so the `--urls` flag is important. If you skip it, the API will use the port from `Properties/launchSettings.json` (5047) and the frontend won't connect.

## How to use it

1. Enter your **height (cm)**, **weight (kg)**, **age**, **gender**, and **activity level**
2. Click **Calculate BMI**
3. The main card shows your BMI value, category, and gauge
4. A second card appears beside it with:
   - A personalized recommendation
   - 6 meal suggestions tailored to your category
   - A 7-day health plan tailored to your category and activity level

## Features

- Light / dark mode toggle (top-right of the page, persisted in localStorage)
- Last result is remembered across page reloads
- Responsive layout — the recommendation card stacks below the calculator on narrow screens
- Form validation with inline error messages

## Stopping the servers

Press `Ctrl+C` in each terminal.

## Troubleshooting

**"Failed to fetch" or network error when calculating**
The backend isn't running, or it's running on the wrong port. Make sure step 1 is using `--urls "http://localhost:5000"`.

**"Address already in use" when starting the API**
Another process is already on port 5000. Either stop that process or pick a different port (and update `API_URL` at the top of `frontend/script.js` to match).

**Build error: "file is being used by another process"**
The API is already running. Stop it (Ctrl+C in its terminal) before rebuilding.
