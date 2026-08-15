using System;
using Microsoft.Win32;
using MSystem.Models;

namespace MSystem.Services.Windows;

public sealed class WindowsOperatingSystemService : IOperatingSystemService
{

	private const string m_RegistrySubKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";

	public OperatingSystemInfo GetOperatingSystem()
	{
		var systemInformations = GetWindowsInformation();

		return new OperatingSystemInfo(
			"Microsoft Corporation",
			systemInformations.displayVersion                   ?? "Unknown",
			ProductName: systemInformations.productName         ?? "Unknown",
			RegisteredOwner: systemInformations.registeredOwner ?? "Unknown",
			InstalledAt: systemInformations.installedAt,
			Build: $"{systemInformations.currentBuild}.{systemInformations.ubr}"
		);
	}

	private static OsRegistryValues GetWindowsInformation()
	{
		var key = Registry.LocalMachine.OpenSubKey(m_RegistrySubKey);
		if (key == null)
			return new OsRegistryValues();

		string? V(
			string n
		)
		{
			return key?.GetValue(n).ToString();
		}

		int dateInt = int.TryParse(V("InstallDate"), out int i) ? i : 0;
		var date    = DateTimeOffset.FromUnixTimeSeconds(dateInt).LocalDateTime;

		return new OsRegistryValues(
			int.TryParse(V("CurrentBuild"), out int currentBuild) ? currentBuild : 0,
			int.TryParse(V("Ubr"),          out int ubr) ? ubr : 0,
			V("DisplayVersion"),
			V("ProductName"),
			V("RegisteredOwner"),
			date
		);
	}

	private readonly record struct OsRegistryValues(
		int      currentBuild,
		int      ubr,
		string?  displayVersion,
		string?  productName,
		string?  registeredOwner,
		DateTime installedAt
	);
}