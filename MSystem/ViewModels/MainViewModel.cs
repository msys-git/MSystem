using MSystem.Services;

namespace MSystem.ViewModels;

public class MainViewModel : ViewModelBase
{
	public MainViewModel(
		IOperatingSystemService      osService,
		IVideoControllerService videoControllerService
	)
	{
		OperatingSystem = new OperatingSystemViewModel(osService);
		VideoController = new VideoControllerViewModel(videoControllerService);
	}

	public OperatingSystemViewModel OperatingSystem { get; }

	public VideoControllerViewModel VideoController { get; }
}