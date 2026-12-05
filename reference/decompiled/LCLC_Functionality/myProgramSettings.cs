using System;

namespace LCLC_Functionality;

[Serializable]
internal struct myProgramSettings
{
	public int RunningMode;

	public int SelectedSkin;

	public bool ConvertToFahrenheit;

	public bool RunOnStartup;

	public bool RunMinimized;

	public bool EnableLog;

	public int LogInterval;

	public int Statistics;

	public int FanIndex;

	public int TemperatureIndex;

	public int MenuButtonIndex;

	public bool BuzzerState;

	public bool RelayState;

	public bool StatusLEDState;

	public myDisplaySettings LCDLEDDisplays;
}
