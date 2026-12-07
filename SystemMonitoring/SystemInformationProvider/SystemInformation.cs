using System;

namespace App
{
	public static class SystemInformation
	{
		private static ISystemInformationProvider _provider;

		public static void SetProvider(SystemInformationProviderType type)
		{
			ISystemInformationProvider newProvider = SystemInformationProviderFactory.CreateProvider(type);

			_provider?.Dispose();
			_provider = newProvider;
		}

		public static void SaveReport(string path)
		{
			if (_provider == null)
			{
				throw new InvalidOperationException("Provider has not been set. Call SetProvider() first.");
			}

			_provider.SaveReport(path);
		}

		public static SystemDataInformation GetSystemInformation()
		{
			if (_provider == null)
			{
				throw new InvalidOperationException("Provider has not been set. Call SetProvider() first.");
			}

			return _provider.GetSystemInformation();
		}

		public static void Close()
		{
			_provider?.Dispose();
			_provider = null;
		}
	}
}
