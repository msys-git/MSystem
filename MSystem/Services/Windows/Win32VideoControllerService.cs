using System;
using System.IO;
using System.Linq;
using System.Management;
using System.Security;
using Microsoft.Win32;
using MSystem.Models;

namespace MSystem.Services.Windows;

public sealed class Win32VideoControllerService : IWin32VideoControllerService
{

	private const string DisplayClassKey =
		@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";

	public Win32VideoControllerModel? GetVideoController()
	{
		try
		{
			using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
			using var results  = searcher.Get();

			foreach (var item in results)
				using (item)
				{
					return Map(item);
				}
		}
		catch (ManagementException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}

		return null;
	}

	private static Win32VideoControllerModel Map(
		ManagementBaseObject o
	)
	{
		string? pnpDeviceId = Str(o, "PNPDeviceID");

		return new Win32VideoControllerModel(
			ReadVideoMemoryBytes(pnpDeviceId) ?? U32(o, "AdapterRAM"),
			U32(o, "CurrentHorizontalResolution"),
			U32(o, "CurrentVerticalResolution"),
			Str(o, "Description"),
			Str(o, "DeviceID"),
			Str(o, "DriverDate"),
			Str(o, "DriverVersion"),
			Str(o, "InstallDate"),
			Str(o, "InstalledDisplayDrivers"),
			U32(o, "MaxMemorySupported"),
			U32(o, "MaxRefreshRate"),
			U32(o, "MinRefreshRate"),
			Str(o, "Name"),
			pnpDeviceId,
			Str(o, "Status"),
			Str(o, "SystemName"),
			U16(o, "VideoArchitecture"),
			U16(o, "VideoMemoryType"),
			U16(o, "VideoMode"),
			Str(o, "VideoProcessor")
		);
	}

	private static long? ReadVideoMemoryBytes(
		string? pnpDeviceId
	)
	{
		if (string.IsNullOrEmpty(pnpDeviceId))
			return null;

		try
		{
			using var classKey = Registry.LocalMachine.OpenSubKey(DisplayClassKey);

			if (classKey is null)
				return null;

			foreach (string subKeyName in classKey.GetSubKeyNames())
			{
				if (subKeyName.Length != 4 || !subKeyName.All(char.IsDigit))
					continue;

				using var adapterKey = classKey.OpenSubKey(subKeyName);

				if (adapterKey?.GetValue("MatchingDeviceId") is not string matchingId)
					continue;

				if (!pnpDeviceId.StartsWith(matchingId, StringComparison.OrdinalIgnoreCase))
					continue;

				return adapterKey.GetValue("HardwareInformation.qwMemorySize") switch
				{
					long qword                      => qword,
					int dword                       => dword,
					byte[] raw when raw.Length >= 8 => BitConverter.ToInt64(raw, 0),
					byte[] raw when raw.Length >= 4 => BitConverter.ToUInt32(raw, 0),
					_                               => null
				};
			}
		}
		catch (SecurityException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		catch (IOException)
		{
		}

		return null;
	}


	private static uint? U32(
		ManagementBaseObject o,
		string               name
	) => Read(o, name) as uint?;

	private static ushort? U16(
		ManagementBaseObject o,
		string               name
	) => Read(o, name) as ushort?;

	private static string? Str(
		ManagementBaseObject o,
		string               name
	) => Read(o, name) as string;

	private static object? Read(
		ManagementBaseObject o,
		string               name
	)
	{
		try
		{
			return o[name];
		}
		catch (ManagementException)
		{
			return null;
		}
	}
}