namespace MSystem.Models;

public record Win32VideoControllerModel(
	long?   AdapterRamBytes,
	uint?   CurrentHorizontalResolution,
	uint?   CurrentVerticalResolution,
	string? Description,
	string? DeviceID,
	string? DriverDate,
	string? DriverVersion,
	string? InstallDate,
	string? InstalledDisplayDrivers,
	uint?   MaxMemorySupported,
	uint?   MaxRefreshRate,
	uint?   MinRefreshRate,
	string? Name,
	string? PNPDeviceID,
	string? Status,
	string? SystemName,
	ushort? VideoArchitecture,
	ushort? VideoMemoryType,
	ushort? VideoMode,
	string? VideoProcessor
);