using Microsoft.Maui.Controls;
using System;

namespace DailyWellnessApp
{
    public partial class MainPage : ContentPage
    {
        private string _gender = "Male"; // default

        public MainPage()
        {
            InitializeComponent();

            // initialize UI values
            UpdateSleepLabel(SleepSlider.Value);
            UpdateStressLabel(StressSlider.Value);
            UpdateActivityLabel(ActivitySlider.Value);

            // default selection highlight: male
            HighlightGender("Male");
        }

        void HighlightGender(string gender)
        {
            _gender = gender;
            if (gender == "Male")
            {
                MaleFrame.BorderColor = Colors.DodgerBlue;
                MaleFrame.BackgroundColor = Colors.LightBlue.WithAlpha(.15f);
                FemaleFrame.BorderColor = Colors.Gray;
                FemaleFrame.BackgroundColor = Colors.Transparent;
            }
            else
            {
                FemaleFrame.BorderColor = Colors.DeepPink;
                FemaleFrame.BackgroundColor = Colors.LightPink.WithAlpha(.15f);
                MaleFrame.BorderColor = Colors.Gray;
                MaleFrame.BackgroundColor = Colors.Transparent;
            }
        }

        private void OnMaleTapped(object sender, EventArgs e) => HighlightGender("Male");
        private void OnFemaleTapped(object sender, EventArgs e) => HighlightGender("Female");

        private void OnSleepChanged(object sender, ValueChangedEventArgs e)
        {
            UpdateSleepLabel(e.NewValue);
        }

        private void UpdateSleepLabel(double value)
        {
            SleepValueLabel.Text = $"{value:0.0} h";
        }

        private void OnStressChanged(object sender, ValueChangedEventArgs e)
        {
            UpdateStressLabel(e.NewValue);
        }

        private void UpdateStressLabel(double value)
        {
            StressValueLabel.Text = $"{value:0}";
        }

        private void OnActivityChanged(object sender, ValueChangedEventArgs e)
        {
            UpdateActivityLabel(e.NewValue);
        }

        private void UpdateActivityLabel(double value)
        {
            ActivityValueLabel.Text = $"{(int)value} min";
        }

        // Navigate to Results page, pass inputs via constructor
        private async void OnNextClicked(object sender, EventArgs e)
        {
            double sleepHours = SleepSlider.Value;
            int stress = (int)Math.Round(StressSlider.Value);
            int activityMinutes = (int)Math.Round(ActivitySlider.Value);

            var resultPage = new ResultPage(sleepHours, stress, activityMinutes, _gender);
            await Navigation.PushAsync(resultPage);
        }
    }
}
