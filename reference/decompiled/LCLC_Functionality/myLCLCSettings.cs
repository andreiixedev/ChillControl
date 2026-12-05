using System;

namespace LCLC_Functionality;

[Serializable]
internal struct myLCLCSettings
{
	public myTempSettings[] Temperature;

	public myFanSettings[] Fan;

	public myTempSettings DefaultTemperatureSettings;

	public myFanSettings DefaultFanSettings;

	public myProgramSettings Software;
}
