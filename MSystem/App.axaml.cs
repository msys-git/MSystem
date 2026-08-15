using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MSystem.Services.Windows;
using MSystem.ViewModels;
using MSystem.Views;

namespace MSystem;

public class App : Application
{
	public override void Initialize()
	{
		AvaloniaXamlLoader.Load(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		var windowsOperatingSystemService = new WindowsOperatingSystemService();
		var win32VideoControllerService   = new Win32VideoControllerService();

		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
			desktop.MainWindow = new MainWindow
			{
				DataContext = new MainViewModel(windowsOperatingSystemService, win32VideoControllerService)
			};

		base.OnFrameworkInitializationCompleted();
	}
}