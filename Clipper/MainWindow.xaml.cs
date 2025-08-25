using System;
using System.Windows;
using System.Windows.Input;
using Clipper.Services;
using Clipper.ViewModels;
using Clipper.Views;

namespace Clipper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ClipboardListener _listener = new();
        private readonly HotkeyService _hotkey = new();
        private readonly StorageService _storage;
        private readonly SearchIndex _index = new();
        private readonly PasteService _paste = new();
        private readonly TrayService _tray = new();
        private readonly MainViewModel _vm;
        private QuickPasteWindow? _quick;

        public MainWindow()
        {
            InitializeComponent();
            var baseDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Clipper");
            _storage = new StorageService(baseDir);
            _vm = new MainViewModel(_storage, _index);
            DataContext = _vm;

            Loaded += OnLoaded;
            Closed += OnClosed;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _listener.Attach(this);
            _listener.ClipCaptured += Listener_ClipCaptured;
            _hotkey.Register(this);
            _hotkey.HotkeyPressed += HotkeyPressed;
            _tray.PauseChanged += (s, paused) => _listener.SetPaused(paused);
            _tray.ExitRequested += (s, _) => Close();
        }

        private async void Listener_ClipCaptured(object? sender, ClipCapturedEventArgs e)
        {
            var result = await _storage.UpsertAsync(e.Item, mergeByContent: true);
            e.Item.Id = result.Id;
            if (!result.Merged)
            {
                Dispatcher.Invoke(() => _vm.OnNewClip(e.Item));
            }
            else
            {
                Dispatcher.Invoke(() => _vm.OnNewClip(e.Item)); // TODO: smarter update
            }
        }

        private void HotkeyPressed(object? sender, EventArgs e) => ShowQuick();

        private void ShowQuick()
        {
            if (_quick == null)
            {
                var qvm = new QuickPasteViewModel(_index, _paste);
                _quick = new QuickPasteWindow(qvm) { Owner = this };
                _quick.Deactivated += (s, e) => { _quick.Hide(); };
            }
            var sw = SystemParameters.PrimaryScreenWidth;
            var sh = SystemParameters.PrimaryScreenHeight;
            _quick.Left = (sw - _quick.Width) / 2;
            _quick.Top = (sh - _quick.Height) / 2;
            _quick.Show();
            _quick.Activate();
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            _listener.Dispose();
            _hotkey.Dispose();
            _storage.Dispose();
            _tray.Dispose();
        }

        private void SearchBox_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                var method = _vm.GetType().GetMethod("Search", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                method?.Invoke(_vm, null);
            }
        }

        // Custom TitleBar events
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                // Toggle maximize/restore
                WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            }
            else
            {
                DragMove();
            }
        }

        private void MinButton_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}