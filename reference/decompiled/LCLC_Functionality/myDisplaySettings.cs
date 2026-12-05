using System;

namespace LCLC_Functionality;

[Serializable]
internal struct myDisplaySettings
{
	public bool LEDNotify;

	public bool LEDActive;

	public bool[] LEDShow;

	public int LEDFlash;

	public int LED_ColorR;

	public int LED_ColorG;

	public int LED_ColorB;

	public bool LCDActive;

	public bool[] LCDShow_Fan;

	public bool[] LCDShow_Temp;

	public bool LCDShow_User;

	public string LCDText0_19;

	public string LCDText20_39;

	public byte LCDBacklight;

	public byte LCDContrast;
}
