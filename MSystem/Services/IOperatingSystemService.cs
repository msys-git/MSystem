using MSystem.Models;

namespace MSystem.Services;

public interface IOperatingSystemService
{
	OperatingSystemInfo GetOperatingSystem();
}