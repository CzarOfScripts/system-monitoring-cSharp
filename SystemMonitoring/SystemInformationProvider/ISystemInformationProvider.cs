using System;

namespace App
{
	public interface ISystemInformationProvider : IDisposable
	{
		public SystemDataInformation GetSystemInformation();
		public void SaveReport(string path);
	}
}
