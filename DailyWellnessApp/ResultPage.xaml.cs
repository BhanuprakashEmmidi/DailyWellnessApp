using Microsoft.Maui.Controls;
using System;

namespace DailyWellnessApp
{
    public partial class ResultPage : ContentPage
    {
        private readonly double _sleepHours;
        private readonly int _stress;
        private readonly int _activityMinutes;
        private readonly string _gender;

        public ResultPage(double sleepHours, int stress, int activityMinutes, string gender)
        {
            InitializeComponent();

            _sleepHours = sleepHours;
            _stress = stress;
            _activityMinutes = activityMinutes;
            _gender = gender;

            CalculateAndDisplay();
        }

        private void CalculateAndDisplay()
        {
            // Score computation
            // Sleep: scale to 0-40, best at 8h
            double sleepScore = Math.Clamp((_sleepHours / 8.0) * 40.0, 0, 40);

            // Activity: scale to 0-40, best at 60 minutes
            double activityScore = Math.Clamp((_activityMinutes / 60.0) * 40.0, 0, 40);

            // Stress: inverse scale to 0-20 (0 stress -> 20)
            double stressScore = Math.Clamp((1.0 - (_stress / 10.0)) * 20.0, 0, 20);

            double total = sleepScore + activityScore + stressScore;
            int rounded = (int)Math.Round(total);
            rounded = Math.Clamp(rounded, 0, 100);

            ScoreLabel.Text = $"{rounded}";
            StatusLabel.Text = $"Status: {GetStatus(rounded)}";

            DetailsLabel.Text =
                $"Inputs: Sleep {_sleepHours:0.0} h, Stress {_stress}, Activity {_activityMinutes} min\n\n" +
                $"(Sleep contribution: {sleepScore:0.0} / 40, Activity: {activityScore:0.0} / 40, Stress: {stressScore:0.0} / 20)";

            // store status for passing to next page
            CurrentStatus = GetStatus(rounded);
        }

        private string GetStatus(int score)
        {
            if (score >= 80) return "Excellent";
            if (score >= 60) return "Good";
            if (score >= 40) return "Fair";
            return "Poor";
        }

        public string CurrentStatus { get; private set; }

        private async void OnRecommendationsClicked(object sender, EventArgs e)
        {
            // pass Gender and Status to RecommendationsPage
            var recPage = new RecommendationsPage(CurrentStatus, _gender);
            await Navigation.PushAsync(recPage);
        }

        private async void OnBackToInputsClicked(object sender, EventArgs e)
        {
            // pop back to inputs (Page 1)
            await Navigation.PopToRootAsync();
        }
    }
}
