using System;

namespace LCLC_Functionality;

[Serializable]
internal struct myFanSettings
{
	public string Name;

	public myAlarmSettings Alarm;

	public myRegulationSettings Regulation;
}
