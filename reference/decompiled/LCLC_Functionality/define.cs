using Microsoft.VisualBasic.CompilerServices;

namespace LCLC_Functionality;

[StandardModule]
internal sealed class define
{
	public static string myDeviceNameStr = "ccv_1.0";

	public static bool myDebugBool = false;

	public const int LOG_HEADER = 0;

	public const int LOG_ENTRY = 1;

	public const int LOG_ERROR = 2;

	public const int LED_ERROR = 1;

	public const int LED_WARNING = 2;

	public const int LED_NOTIFICATION = 3;

	public const int LED_NORMAL = 4;

	public const int LEDFLASH_NONE = 0;

	public const int LEDFLASH_SERIAL = 1;

	public const int LEDFLASH_PARALLEL = 2;

	public const int LEDFLASH_CONSTANT = 3;

	public const int SKIN_NIGHT = 1;

	public const int SKIN_OCEAN = 2;

	public const int SKIN_EARTH = 3;

	public const int SKIN_WINTER = 4;

	public const int MODE_USER = 0;

	public const int MODE_SILENT = 1;

	public const int MODE_PERFORMANCE = 2;

	public const int SUBMENU_MODE = 0;

	public const int SUBMENU_SKIN = 1;

	public const int DEFAULT_FAN = 0;

	public const int DEFAULT_TEMPERATURE = 1;

	public const string myMODE = "Mode selection...";

	public const string myPERFORMANCE = "Extreme";

	public const string mySILENT = "Silent";

	public const string myUSER = "Custom";

	public const string mySKIN = "Skin selection...";

	public const string myNIGHT = "Night";

	public const string myOCEAN = "Ocean";

	public const string mySYSINFO = "System Info...";

	public const string myABOUT = "About...";

	public const string myHELP = "Help...";

	public const string myOPEN = "Open Control Panel";

	public const string myRESTORE = "Restore factory default";

	public const string myUPDATE = "Updates SW/FW...";

	public const string myEXIT = "Exit";

	public const string DEGREE = "°";

	public const string VALUESOURCE_FAHRENHEIT = "Fahrenheit";

	public const string VALUESOURCE_CELSIUS = "Celsius";

	public static float TEMP_ALARM_ON_HIGH = 70f;

	public static float TEMP_ALARM_ON_LOW = 20f;

	public static float TEMP_ALARM_OFF_HIGH = 70f;

	public static float TEMP_ALARM_OFF_LOW = 20f;

	public static float TEMP_SETPOINT_HIGH = 60f;

	public static float TEMP_SETPOINT_LOW = 20f;

	public static float TEMP_SENSORINPUT_HIGH = 25f;

	public static float TEMP_SENSORINPUT_LOW = 5f;

	public static float TEMP_HUD_LOW = 20f;

	public static float TEMP_HUD_CAUTION = 42f;

	public static float TEMP_HUD_WARNING = 59f;

	public static float TEMP_HUD_HIGH = 70f;

	public static float NOISE_HUD_LOW = 22f;

	public static float NOISE_HUD_CAUTION = 35.5f;

	public static float NOISE_HUD_WARNING = 46.5f;

	public static float NOISE_HUD_HIGH = 53f;

	public static float FAN_ALARM_ON_HIGH = 6000f;

	public static float FAN_ALARM_ON_LOW = 0f;

	public static float FAN_ALARM_OFF_HIGH = 6000f;

	public static float FAN_ALARM_OFF_LOW = 0f;

	public static object AVERAGE_TIME = 10;
}
