using MSystem.Models;
using MSystem.Services;

namespace MSystem.ViewModels;

public class OperatingSystemViewModel(IOperatingSystemService service) : ViewModelBase
{
	private readonly OperatingSystemInfo m_Info = service.GetOperatingSystem();

	public string Publisher
	{
		get => m_Info.Publisher;
	}

	public string Version
	{
		get => $"{m_Info.Version}";
	}

	public string RegisteredOwner
	{
		get => m_Info.RegisteredOwner;
	}

	public string ProductName
	{
		get => m_Info.ProductName;
	}

	public string InstalledAt
	{
		get => m_Info.InstalledAt.ToString("yyyy-MM-dd");
	}

	public string Build
	{
		get => $"{m_Info.Build}";
	}
}