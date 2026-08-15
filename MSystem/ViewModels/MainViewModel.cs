using MSystem.Services;

namespace MSystem.ViewModels;

public class MainViewModel : ViewModelBase
{
	public MainViewModel(
		IOperatingSystemService      osService,
		IWin32VideoControllerService videoControllerService
	)
	{
		OperatingSystem = new OperatingSystemViewModel(osService);
		VideoController = new Win32VideoControllerViewModel(videoControllerService);
	}

	public OperatingSystemViewModel OperatingSystem { get; }

	public Win32VideoControllerViewModel VideoController { get; }
}