# Daily Wellness Score App (Module 5 Assignment)

##  Overview
This project is a .NET MAUI mobile application that calculates a Daily Wellness Score (0–100) based on lifestyle inputs.  
It demonstrates stack-based navigation with three pages:
- Page 1: User Input
- Page 2: Wellness Results
- Page 3: Recommendations (gender-aware)

---

## Features
- Gender selection (Male/Female) with TapGestureRecognizer & highlight
- Sliders with live updates:
  - Sleep Hours (0–12h)
  - Stress Level (0–10)
  - Activity Minutes (0–120)
- Wellness Score calculation
- Status classification (Excellent, Good, Fair, Poor)
- Personalized recommendations by gender + status
- Stack-based navigation (PushAsync, PopAsync, PopToRootAsync)

---

## How to Run the App
1. Clone the repository:
   ```bash
   git clone <your-repo-link>.git
   cd DailyWellnessApp
