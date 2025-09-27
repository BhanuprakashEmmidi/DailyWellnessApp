using Microsoft.Maui.Controls;
using System;

namespace DailyWellnessApp
{
    public partial class RecommendationsPage : ContentPage
    {
        private readonly string _status;
        private readonly string _gender;

        public RecommendationsPage(string status, string gender)
        {
            InitializeComponent();
            _status = status;
            _gender = gender;
            HeadingLabel.Text = $"{_status} — Recommendations ({_gender})";
            RecText.Text = GetRecommendations(_status, _gender);
        }

        private string GetRecommendations(string status, string gender)
        {
            // Use the guidance from the assignment to create tailored recommendations
            if (status == "Excellent")
            {
                if (gender == "Male")
                    return "Maintain routine; include resistance training 2–3×/week; ensure protein intake across meals.";
                else
                    return "Keep strong habits; add yoga/pilates for recovery; prioritize calcium and vitamin D intake.";
            }
            else if (status == "Good")
            {
                if (gender == "Male")
                    return "Try an earlier bedtime for better recovery; add 15 min light cardio or stretching; stay hydrated.";
                else
                    return "Have a balanced breakfast; add 15 min walking; focus on iron-rich foods if feeling low.";
            }
            else if (status == "Fair")
            {
                if (gender == "Male")
                    return "Aim for +1 hour sleep; reduce caffeine after noon; schedule light mobility or an easy walk.";
                else
                    return "Improve sleep consistency; reduce evening screen time; add calming routines (meditation/journaling).";
            }
            else // Poor
            {
                if (gender == "Male")
                    return "Rest today; avoid strenuous workouts; hydrate and take a 20–30 min gentle walk.";
                else
                    return "Prioritize rest and self-care; short nap if possible; gentle yoga or stretching only.";
            }
        }

        private async void OnBackToResultsClicked(object sender, EventArgs e)
        {
            // back to Page 2
            await Navigation.PopAsync();
        }

        private async void OnBackToInputsClicked(object sender, EventArgs e)
        {
            // go all the way back to the root (Page 1)
            await Navigation.PopToRootAsync();
        }
    }
}
