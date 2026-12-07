namespace App;

/// <summary>
/// Contains collected system hardware information.
/// </summary>
/// <param name="CpuTemperature">CPU temperature in Celsius.</param>
/// <param name="CpuLoad">CPU load in percent.</param>
/// <param name="GpuTemperature">GPU temperature in Celsius.</param>
/// <param name="GpuLoad">GPU load in percent.</param>
/// <param name="RamLoad">RAM load in percent.</param>
/// <param name="RamAvailable">Available RAM in GB.</param>
/// <param name="RamUsed">Used RAM in GB.</param>
public readonly record struct SystemDataInformation(
	 float CpuTemperature,
	 float CpuLoad,
	 byte GpuTemperature,
	 byte GpuLoad,
	 float RamLoad,
	 float RamAvailable,
	 float RamUsed
);
