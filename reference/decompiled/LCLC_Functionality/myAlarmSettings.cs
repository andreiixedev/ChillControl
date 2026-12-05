using System;

namespace LCLC_Functionality;

[Serializable]
internal struct myAlarmSettings
{
	public int Delay;

	public int Threshold;

	public bool Enabled;
}
