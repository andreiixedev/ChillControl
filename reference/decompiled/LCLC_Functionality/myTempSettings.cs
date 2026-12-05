using System;

namespace LCLC_Functionality;

[Serializable]
internal struct myTempSettings
{
	public string Name;

	public bool VisibleInSystemTray;

	public myAlarmSettings Alarm;
}
