using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MSystem.Models;
using MSystem.Services;

namespace MSystem.ViewModels;

public class Win32VideoControllerViewModel(IWin32VideoControllerService service) : ViewModelBase
{
	private const string Unknown = "-";

	private readonly Win32VideoControllerModel? m_VideoController = service.GetVideoController();

	public string AdaptedRam
	{
		get => Bytes(m_VideoController?.AdapterRamBytes);
	}

	public string CurrentHResolution
	{
		get => Text(m_VideoController?.CurrentHorizontalResolution);
	}

	public string CurrentVResolution
	{
		get => Text(m_VideoController?.CurrentVerticalResolution);
	}

	public string Description
	{
		get => Text(m_VideoController?.Description);
	}

	public string DeviceID
	{
		get => Text(m_VideoController?.DeviceID);
	}

	public string DriverDate
	{
		get => Text(m_VideoController?.DriverDate);
	}

	public string DriverVersion
	{
		get => Text(m_VideoController?.DriverVersion);
	}

	public string InstallDate
	{
		get => Text(m_VideoController?.InstallDate);
	}

	public string InstalledDisplayDrivers
	{
		get => FileNames(m_VideoController?.InstalledDisplayDrivers);
	}

	public string MaxMemorySupported
	{
		get => Text(m_VideoController?.MaxMemorySupported);
	}

	public string MaxRefreshRate
	{
		get => Text(m_VideoController?.MaxRefreshRate);
	}

	public string MinRefreshRate
	{
		get => Text(m_VideoController?.MinRefreshRate);
	}

	public string Name
	{
		get => Text(m_VideoController?.Name);
	}

	public string PNPDeviceID
	{
		get => Text(m_VideoController?.PNPDeviceID);
	}

	public string Status
	{
		get => Text(m_VideoController?.Status);
	}

	public string SystemName
	{
		get => Text(m_VideoController?.SystemName);
	}

	public string VideoArchitecture
	{
		get => Text(m_VideoController?.VideoArchitecture);
	}

	public string VideoMemoryType
	{
		get => Text(m_VideoController?.VideoMemoryType);
	}

	public string VideoMode
	{
		get => Text(m_VideoController?.VideoMode);
	}

	public string VideoProcessor
	{
		get => Text(m_VideoController?.VideoProcessor);
	}

	private static string Text(
		object? value
	)
		=> value?.ToString() is { Length: > 0 } text ? text : Unknown;

	private static string Bytes(
		long? value
	)
		=> value is { } bytes ? $"{bytes / 1024d / 1024d / 1024d:N2} GB" : Unknown;

	private static string FileNames(
		string? paths
	)
	{
		if (string.IsNullOrWhiteSpace(paths))
			return Unknown;

		var names = new List<string>();

		foreach (string part in paths.Split(',',
			         StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			string name = Path.GetFileName(part);

			if (!string.IsNullOrEmpty(name) && !names.Contains(name, StringComparer.OrdinalIgnoreCase))
				names.Add(name);
		}

		return names.Count > 0 ? string.Join(Environment.NewLine, names) : Unknown;
	}
}