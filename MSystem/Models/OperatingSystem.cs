using System;

namespace MSystem.Models;

public record OperatingSystemInfo(
	string   Publisher,
	string   Version,
	string   RegisteredOwner,
	string   ProductName,
	DateTime InstalledAt,
	string   Build
);