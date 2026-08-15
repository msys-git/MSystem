using MSystem.Models;

namespace MSystem.Services;

public interface IWin32VideoControllerService
{
	Win32VideoControllerModel? GetVideoController();
}