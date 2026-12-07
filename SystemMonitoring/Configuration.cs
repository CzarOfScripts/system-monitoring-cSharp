using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

using Newtonsoft.Json;

using NLog;

namespace App
{
	public enum GetColorType
	{
		LOAD,
		TEMPERATURES
	}

	public enum GetColorDevice
	{
		CPU,
		GPU,
		RAM
	}

	public class Config
	{
		private const string _filePath = "settings.json";
		private const string _tempFilePath = _filePath + ".tmp";

		private static readonly Logger logger = LogManager.GetCurrentClassLogger();

		public ConfigData Data = new ConfigData();
		public Action OnDataChanged;

		public Config()
		{
			Load();
		}

		public void Save()
		{
			try
			{
				File.WriteAllText(_tempFilePath, JsonConvert.SerializeObject(Data, Formatting.Indented));

				if (File.Exists(_filePath))
				{
					File.Replace(_tempFilePath, _filePath, null);
				}
				else
				{
					File.Move(_tempFilePath, _filePath);
				}

				OnDataChanged?.Invoke();
			}
			catch (Exception ex)
			{
				logger.Error(ex, "Error saving configuration: {Message}", ex.Message);

				if (File.Exists(_tempFilePath))
				{
					try
					{
						File.Delete(_tempFilePath);
					}
					catch { }
				}
			}
		}

		public string GetColor(GetColorType type, GetColorDevice device, int value)
		{
			string color = Data.DefaultColor;

			Dictionary<GetColorDevice, SortedDictionary<int, string>> colors = type == GetColorType.LOAD ? Data.LoadColor : Data.TempColor;

			if (colors.TryGetValue(device, out var deviceColors))
			{
				foreach (KeyValuePair<int, string> colorsInfo in deviceColors)
				{
					if (colorsInfo.Key > value)
					{
						break;
					}

					color = colorsInfo.Value;
				}
			}

			return color;
		}

		private void AskRestoreIncorrectConfig()
		{
			try
			{
				DialogResult result = MessageBox.Show(
						"The settings file (settings.json) is in an incorrect format. Would you like to replace the file with the default settings?\nChoosing \"No\" will result in closing the program.",
						"Error in settings file",
						MessageBoxButtons.YesNo,
						MessageBoxIcon.Error
					);

				if (result == DialogResult.Yes)
				{
					Data = new ConfigData();
					Save();
				}
				else
				{
					Application.Exit();
				}
			}
			catch (Exception ex)
			{
				logger.Error(ex, "Error in AskRestoreIncorrectConfig: {Message}", ex.Message);
				Data = new ConfigData();
				Save();
			}
		}

		private void Load()
		{
			try
			{
				if (File.Exists(_filePath) == false)
				{
					Save();
					return;
				}

				try
				{
					JsonConvert.PopulateObject(File.ReadAllText(_filePath), Data);
					Save();
				}
				catch (JsonSerializationException)
				{
					AskRestoreIncorrectConfig();
				}
				catch (Exception ex)
				{
					logger.Error(ex, "Error loading configuration: {Message}", ex.Message);
					AskRestoreIncorrectConfig();
				}
			}
			catch (Exception ex)
			{
				logger.Error(ex, "Critical error loading configuration: {Message}", ex.Message);
				Data = new ConfigData();
			}
		}
	}

	public enum ShutdownMethod
	{
		Shutdown = 0,    // /s
		Hibernation = 1, // /h
		Sleep = 2,
		Restart = 3,     // /r
		Logout = 4       // /l
	}

	public class ConfigData
	{
		public bool IsShowInTaskbar { get; set; } = false;
		public bool IsHideAltTab { get; set; } = true;
		public bool IsMoved { get; set; } = false;
		public bool AlwaysOnTop { get; set; } = false;
		public bool AllowMove { get; set; } = true;
		public int PositionX { get; set; }
		public int PositionY { get; set; }
		public byte Opacity { get; set; } = 100;
		public int Interval { get; set; } = 1000;
		public byte IdleMinutes { get; set; } = 45;
		public string DefaultColor { get; set; } = "#9F9F9F";
		public SystemInformationProviderType UseLibrary { get; set; } = SystemInformationProviderType.LibreHardwareMonitor;
		public ShutdownMethod ShutdownMethod { get; set; } = ShutdownMethod.Shutdown;
		public bool IsForceShutdown { get; set; } = false;

		public Dictionary<GetColorDevice, SortedDictionary<int, string>> TempColor { get; set; } = new()
		{
			[GetColorDevice.CPU] = new SortedDictionary<int, string>
			{
				[73] = "#FFD700",
				[80] = "#DC4242"
			},
			[GetColorDevice.GPU] = new SortedDictionary<int, string>
			{
				[68] = "#FFD700",
				[80] = "#DC4242"
			}
		};

		public Dictionary<GetColorDevice, SortedDictionary<int, string>> LoadColor { get; set; } = new()
		{
			[GetColorDevice.CPU] = new SortedDictionary<int, string>
			{
				[55] = "#FFD700",
				[80] = "#DC4242"
			},
			[GetColorDevice.GPU] = new SortedDictionary<int, string>
			{
				[40] = "#FFD700",
				[80] = "#DC4242"
			},
			[GetColorDevice.RAM] = new SortedDictionary<int, string>
			{
				[65] = "#FFD700",
				[80] = "#DC4242"
			}
		};
	}
}
