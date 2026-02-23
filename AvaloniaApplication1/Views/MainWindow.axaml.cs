using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaApplication1.ViewModels;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        KeyDown += OnKeyDown;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel && viewModel.Game != null)
        {
            var direction = e.Key switch
            {
                Key.Up or Key.W => Direction.Up,
                Key.Down or Key.S => Direction.Down,
                Key.Left or Key.A => Direction.Left,
                Key.Right or Key.D => Direction.Right,
                _ => Direction.None
            };

            if (direction != Direction.None)
            {
                viewModel.Game.MovePacman(direction);
                e.Handled = true;
            }
        }
    }
}

