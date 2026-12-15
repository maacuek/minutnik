using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private const double DefaultWorkMinutes = 25;
    private const double DefaultBreakMinutes = 5;

    private readonly DispatcherTimer _timer;
    private int _remainingSeconds;
    private int _cycles;
    private bool _isRunning;
    private bool _isWorkPhase = true;
    private bool _hasPhaseStarted;
    private readonly bool _isInitialized;
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        _remainingSeconds = GetDurationInSeconds(WorkDurationInput.Text, DefaultWorkMinutes);
        _isInitialized = true;
        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
        }
        else
        {
            if (!_hasPhaseStarted)
            {
                _remainingSeconds = _isWorkPhase
                    ? GetDurationInSeconds(WorkDurationInput.Text, DefaultWorkMinutes)
                    : GetDurationInSeconds(BreakDurationInput.Text, DefaultBreakMinutes);
                _hasPhaseStarted = true;
            }

            _timer.Start();
            _isRunning = true;
        }

        UpdateDisplay();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _hasPhaseStarted = false;
        _remainingSeconds = GetDurationInSeconds(WorkDurationInput.Text, DefaultWorkMinutes);
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
        }

        if (_remainingSeconds <= 0)
        {
            if (_isWorkPhase)
            {
                _cycles++;
                _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
                HistoryList.ItemsSource = _history.ToArray();
                _isWorkPhase = false;
                _remainingSeconds = GetDurationInSeconds(BreakDurationInput.Text, DefaultBreakMinutes);
                _hasPhaseStarted = true;
            }
            else
            {
                _timer.Stop();
                _isRunning = false;
                _isWorkPhase = true;
                _hasPhaseStarted = false;
                _remainingSeconds = GetDurationInSeconds(WorkDurationInput.Text, DefaultWorkMinutes);
            }
        }

        UpdateDisplay();
    }

    private void OnDurationTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (!_isInitialized || _isRunning || _hasPhaseStarted)
        {
            return;
        }

        _remainingSeconds = _isWorkPhase
            ? GetDurationInSeconds(WorkDurationInput.Text, DefaultWorkMinutes)
            : GetDurationInSeconds(BreakDurationInput.Text, DefaultBreakMinutes);
        UpdateDisplay();
    }

    private static int GetDurationInSeconds(string? inputText, double defaultMinutes)
    {
        if (double.TryParse(inputText, out double minutes) && minutes > 0)
        {
            int seconds = (int)Math.Round(minutes * 60);
            return seconds > 0 ? seconds : 1;
        }

        return (int)Math.Round(defaultMinutes * 60);
    }

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;

        PhaseText.Text = _isWorkPhase ? "Praca" : "Przerwa";
        TimerText.Text = $"{minutes:D2}:{seconds:D2}";
        CyclesText.Text = $"Skończone cykle: {_cycles}";
        StartPauseButton.Content = _isRunning ? "Pauza" : "Start";
    }
}
