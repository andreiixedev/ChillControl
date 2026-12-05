#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Windows.Forms;
using Dundas.Charting.WinControl;
using Dundas.Gauges.WinControl;
using LCLC_Functionality.My;
using LCLC_Functionality.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace LCLC_Functionality;

[DesignerGenerated]
public class frmMain : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("PanelFanRPM")]
	private Panel _PanelFanRPM;

	[AccessedThroughProperty("FanGauge2")]
	private GaugeContainer _FanGauge2;

	[AccessedThroughProperty("FanGauge1")]
	private GaugeContainer _FanGauge1;

	[AccessedThroughProperty("PanelTemperature")]
	private Panel _PanelTemperature;

	[AccessedThroughProperty("PanelGraphs")]
	private Panel _PanelGraphs;

	[AccessedThroughProperty("TempGauge2")]
	private GaugeContainer _TempGauge2;

	[AccessedThroughProperty("FanChart")]
	private Chart _FanChart;

	[AccessedThroughProperty("PanelSettings")]
	private Panel _PanelSettings;

	[AccessedThroughProperty("menuButton_capL")]
	private PictureBox _menuButton_capL;

	[AccessedThroughProperty("menuButton_temperature")]
	private PictureBox _menuButton_temperature;

	[AccessedThroughProperty("menuButton_fanrpm")]
	private PictureBox _menuButton_fanrpm;

	[AccessedThroughProperty("menuButton_graphs")]
	private PictureBox _menuButton_graphs;

	[AccessedThroughProperty("menuButton_settings")]
	private PictureBox _menuButton_settings;

	[AccessedThroughProperty("menuButton_capR")]
	private PictureBox _menuButton_capR;

	[AccessedThroughProperty("minimizeButton")]
	private PictureBox _minimizeButton;

	[AccessedThroughProperty("closeButton")]
	private PictureBox _closeButton;

	[AccessedThroughProperty("minimizeButton_capL")]
	private PictureBox _minimizeButton_capL;

	[AccessedThroughProperty("closeButton_capR")]
	private PictureBox _closeButton_capR;

	[AccessedThroughProperty("menuButton_temperaturesettings")]
	private PictureBox _menuButton_temperaturesettings;

	[AccessedThroughProperty("menuButton_fansettings")]
	private PictureBox _menuButton_fansettings;

	[AccessedThroughProperty("myCheckBox_Fahrenheit")]
	private PictureBox _myCheckBox_Fahrenheit;

	[AccessedThroughProperty("myCheckBoxLabel_Fahrenheit")]
	private System.Windows.Forms.Label _myCheckBoxLabel_Fahrenheit;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("myCheckBoxLabel_Minimized")]
	private System.Windows.Forms.Label _myCheckBoxLabel_Minimized;

	[AccessedThroughProperty("myCheckBox_Minimized")]
	private PictureBox _myCheckBox_Minimized;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("myCheckBoxLabel_EnableLED")]
	private System.Windows.Forms.Label _myCheckBoxLabel_EnableLED;

	[AccessedThroughProperty("myCheckBox_EnableLED")]
	private PictureBox _myCheckBox_EnableLED;

	[AccessedThroughProperty("Panel6")]
	private Panel _Panel6;

	[AccessedThroughProperty("myCheckBoxLabel_EnableLog")]
	private System.Windows.Forms.Label _myCheckBoxLabel_EnableLog;

	[AccessedThroughProperty("myCheckBox_EnableLog")]
	private PictureBox _myCheckBox_EnableLog;

	[AccessedThroughProperty("Panel8")]
	private Panel _Panel8;

	[AccessedThroughProperty("myCheckBoxLabel_Startup")]
	private System.Windows.Forms.Label _myCheckBoxLabel_Startup;

	[AccessedThroughProperty("myCheckBox_Startup")]
	private PictureBox _myCheckBox_Startup;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("myCheckBoxLabel_EnableLCD")]
	private System.Windows.Forms.Label _myCheckBoxLabel_EnableLCD;

	[AccessedThroughProperty("myCheckBox_EnableLCD")]
	private PictureBox _myCheckBox_EnableLCD;

	[AccessedThroughProperty("myCheckBoxLabel_LCDT1")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDT1;

	[AccessedThroughProperty("myCheckBox_LCDT1")]
	private PictureBox _myCheckBox_LCDT1;

	[AccessedThroughProperty("Panel11")]
	private Panel _Panel11;

	[AccessedThroughProperty("myCheckBoxLabel_LCDT2")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDT2;

	[AccessedThroughProperty("myCheckBox_LCDT2")]
	private PictureBox _myCheckBox_LCDT2;

	[AccessedThroughProperty("Panel10")]
	private Panel _Panel10;

	[AccessedThroughProperty("myCheckBoxLabel_LCDT4")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDT4;

	[AccessedThroughProperty("myCheckBox_LCDT4")]
	private PictureBox _myCheckBox_LCDT4;

	[AccessedThroughProperty("Panel9")]
	private Panel _Panel9;

	[AccessedThroughProperty("myCheckBoxLabel_LCDT3")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDT3;

	[AccessedThroughProperty("myCheckBox_LCDT3")]
	private PictureBox _myCheckBox_LCDT3;

	[AccessedThroughProperty("Panel12")]
	private Panel _Panel12;

	[AccessedThroughProperty("myCheckBoxLabel_LCDF2")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDF2;

	[AccessedThroughProperty("myCheckBox_LCDF2")]
	private PictureBox _myCheckBox_LCDF2;

	[AccessedThroughProperty("Panel13")]
	private Panel _Panel13;

	[AccessedThroughProperty("myCheckBoxLabel_LCDF4")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDF4;

	[AccessedThroughProperty("myCheckBox_LCDF4")]
	private PictureBox _myCheckBox_LCDF4;

	[AccessedThroughProperty("Panel14")]
	private Panel _Panel14;

	[AccessedThroughProperty("myCheckBoxLabel_LCDF3")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDF3;

	[AccessedThroughProperty("myCheckBox_LCDF3")]
	private PictureBox _myCheckBox_LCDF3;

	[AccessedThroughProperty("Panel15")]
	private Panel _Panel15;

	[AccessedThroughProperty("myCheckBoxLabel_LCDF1")]
	private System.Windows.Forms.Label _myCheckBoxLabel_LCDF1;

	[AccessedThroughProperty("myCheckBox_LCDF1")]
	private PictureBox _myCheckBox_LCDF1;

	[AccessedThroughProperty("Panel16")]
	private Panel _Panel16;

	[AccessedThroughProperty("myTextBox_LCDUser")]
	private TextBox _myTextBox_LCDUser;

	[AccessedThroughProperty("myCheckBox_LCDUser")]
	private PictureBox _myCheckBox_LCDUser;

	[AccessedThroughProperty("myNumericUpDown_LogInterval")]
	private PictureBox _myNumericUpDown_LogInterval;

	[AccessedThroughProperty("myNumericUpDownTextBox_LogInterval")]
	private TextBox _myNumericUpDownTextBox_LogInterval;

	[AccessedThroughProperty("PanelTemperatureSettings")]
	private Panel _PanelTemperatureSettings;

	[AccessedThroughProperty("Panel22")]
	private Panel _Panel22;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("myNumericUpDown_Statistics")]
	private PictureBox _myNumericUpDown_Statistics;

	[AccessedThroughProperty("myNumericUpDownTextBox_Statistics")]
	private TextBox _myNumericUpDownTextBox_Statistics;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("myCheckBox_FanOFF")]
	private PictureBox _myCheckBox_FanOFF;

	[AccessedThroughProperty("TextBox_FanName")]
	private TextBox _TextBox_FanName;

	[AccessedThroughProperty("subMenuButton_FCapL")]
	private PictureBox _subMenuButton_FCapL;

	[AccessedThroughProperty("subMenuButton_FCapR")]
	private PictureBox _subMenuButton_FCapR;

	[AccessedThroughProperty("subMenuButton_F1")]
	private PictureBox _subMenuButton_F1;

	[AccessedThroughProperty("subMenuButton_F2")]
	private PictureBox _subMenuButton_F2;

	[AccessedThroughProperty("Slider_FanSpeed")]
	private GaugeContainer _Slider_FanSpeed;

	[AccessedThroughProperty("ModeKnob")]
	private GaugeContainer _ModeKnob;

	[AccessedThroughProperty("helpButton")]
	private PictureBox _helpButton;

	[AccessedThroughProperty("Timer_LogEntry")]
	private System.Windows.Forms.Timer _Timer_LogEntry;

	[AccessedThroughProperty("subMenuButton_T2")]
	private PictureBox _subMenuButton_T2;

	[AccessedThroughProperty("subMenuButton_T1")]
	private PictureBox _subMenuButton_T1;

	[AccessedThroughProperty("subMenuButton_TCapR")]
	private PictureBox _subMenuButton_TCapR;

	[AccessedThroughProperty("subMenuButton_TCapL")]
	private PictureBox _subMenuButton_TCapL;

	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[AccessedThroughProperty("myCheckBox_DisplayInTaskbar")]
	private PictureBox _myCheckBox_DisplayInTaskbar;

	[AccessedThroughProperty("Panel20")]
	private Panel _Panel20;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("myNumericUpDown_TempStatistics")]
	private PictureBox _myNumericUpDown_TempStatistics;

	[AccessedThroughProperty("myNumericUpDownTextBox_TempStatistics")]
	private TextBox _myNumericUpDownTextBox_TempStatistics;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("TextBox_TempName")]
	private TextBox _TextBox_TempName;

	[AccessedThroughProperty("Panel34")]
	private Panel _Panel34;

	[AccessedThroughProperty("Label23")]
	private System.Windows.Forms.Label _Label23;

	[AccessedThroughProperty("Label22")]
	private System.Windows.Forms.Label _Label22;

	[AccessedThroughProperty("myNumericUpDown_ColorB")]
	private PictureBox _myNumericUpDown_ColorB;

	[AccessedThroughProperty("myNumericUpDown_ColorG")]
	private PictureBox _myNumericUpDown_ColorG;

	[AccessedThroughProperty("myNumericUpDownTextBox_ColorG")]
	private TextBox _myNumericUpDownTextBox_ColorG;

	[AccessedThroughProperty("myNumericUpDown_ColorR")]
	private PictureBox _myNumericUpDown_ColorR;

	[AccessedThroughProperty("myNumericUpDownTextBox_ColorR")]
	private TextBox _myNumericUpDownTextBox_ColorR;

	[AccessedThroughProperty("myNumericUpDownTextBox_ColorB")]
	private TextBox _myNumericUpDownTextBox_ColorB;

	[AccessedThroughProperty("Label21")]
	private System.Windows.Forms.Label _Label21;

	[AccessedThroughProperty("Panel35")]
	private Panel _Panel35;

	[AccessedThroughProperty("myTextBox_LCDUser2")]
	private TextBox _myTextBox_LCDUser2;

	[AccessedThroughProperty("PanelFWUpdate")]
	private Panel _PanelFWUpdate;

	[AccessedThroughProperty("OpenFileDialog")]
	private OpenFileDialog _OpenFileDialog;

	[AccessedThroughProperty("Button_FW_LeftCap")]
	private PictureBox _Button_FW_LeftCap;

	[AccessedThroughProperty("Button_FW_RightCap")]
	private PictureBox _Button_FW_RightCap;

	[AccessedThroughProperty("Button_FW_SetMode")]
	private PictureBox _Button_FW_SetMode;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label25")]
	private System.Windows.Forms.Label _Label25;

	[AccessedThroughProperty("Timer_Display")]
	private System.Windows.Forms.Timer _Timer_Display;

	[AccessedThroughProperty("Panel36")]
	private Panel _Panel36;

	[AccessedThroughProperty("myCheckBoxLabel_EnableLEDNotify")]
	private System.Windows.Forms.Label _myCheckBoxLabel_EnableLEDNotify;

	[AccessedThroughProperty("myCheckBox_EnableLEDNotify")]
	private PictureBox _myCheckBox_EnableLEDNotify;

	[AccessedThroughProperty("TimerButton")]
	private System.Windows.Forms.Timer _TimerButton;

	[AccessedThroughProperty("PictureBox_LEDColor")]
	private PictureBox _PictureBox_LEDColor;

	[AccessedThroughProperty("TempGauge1")]
	private GaugeContainer _TempGauge1;

	[AccessedThroughProperty("Label30")]
	private System.Windows.Forms.Label _Label30;

	[AccessedThroughProperty("Panel37")]
	private Panel _Panel37;

	[AccessedThroughProperty("myNumericUpDown_LCDBacklight")]
	private PictureBox _myNumericUpDown_LCDBacklight;

	[AccessedThroughProperty("myNumericUpDownTextBox_LCDBacklight")]
	private TextBox _myNumericUpDownTextBox_LCDBacklight;

	[AccessedThroughProperty("Label32")]
	private System.Windows.Forms.Label _Label32;

	[AccessedThroughProperty("Panel38")]
	private Panel _Panel38;

	[AccessedThroughProperty("Label33")]
	private System.Windows.Forms.Label _Label33;

	[AccessedThroughProperty("myNumericUpDown_LCDContrast")]
	private PictureBox _myNumericUpDown_LCDContrast;

	[AccessedThroughProperty("myNumericUpDownTextBox_LCDContrast")]
	private TextBox _myNumericUpDownTextBox_LCDContrast;

	[AccessedThroughProperty("Label34")]
	private System.Windows.Forms.Label _Label34;

	[AccessedThroughProperty("Label31")]
	private System.Windows.Forms.Label _Label31;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("myNumericUpDownTextBox_I")]
	private TextBox _myNumericUpDownTextBox_I;

	[AccessedThroughProperty("myNumericUpDown_I")]
	private PictureBox _myNumericUpDown_I;

	[AccessedThroughProperty("Panel27")]
	private Panel _Panel27;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("myNumericUpDownTextBox_P")]
	private TextBox _myNumericUpDownTextBox_P;

	[AccessedThroughProperty("myNumericUpDown_P")]
	private PictureBox _myNumericUpDown_P;

	[AccessedThroughProperty("Panel26")]
	private Panel _Panel26;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("myNumericUpDownTextBox_D")]
	private TextBox _myNumericUpDownTextBox_D;

	[AccessedThroughProperty("myNumericUpDown_D")]
	private PictureBox _myNumericUpDown_D;

	[AccessedThroughProperty("Panel28")]
	private Panel _Panel28;

	[AccessedThroughProperty("SysInfoVGA_capR")]
	private PictureBox _SysInfoVGA_capR;

	[AccessedThroughProperty("SysInfoButton_VGA")]
	private PictureBox _SysInfoButton_VGA;

	[AccessedThroughProperty("SysInfoVGA_capL")]
	private PictureBox _SysInfoVGA_capL;

	[AccessedThroughProperty("SysInfoSC_capR")]
	private PictureBox _SysInfoSC_capR;

	[AccessedThroughProperty("SysInfoButton_SC")]
	private PictureBox _SysInfoButton_SC;

	[AccessedThroughProperty("SysInfoSC_capL")]
	private PictureBox _SysInfoSC_capL;

	[AccessedThroughProperty("SysInfoOS_capR")]
	private PictureBox _SysInfoOS_capR;

	[AccessedThroughProperty("SysInfoButton_OS")]
	private PictureBox _SysInfoButton_OS;

	[AccessedThroughProperty("SysInfoOS_capL")]
	private PictureBox _SysInfoOS_capL;

	[AccessedThroughProperty("SysInfoMB_capR")]
	private PictureBox _SysInfoMB_capR;

	[AccessedThroughProperty("SysInfoButton_MB")]
	private PictureBox _SysInfoButton_MB;

	[AccessedThroughProperty("SysInfoMB_capL")]
	private PictureBox _SysInfoMB_capL;

	[AccessedThroughProperty("SysInfoBIOS_capR")]
	private PictureBox _SysInfoBIOS_capR;

	[AccessedThroughProperty("SysInfoButton_BIOS")]
	private PictureBox _SysInfoButton_BIOS;

	[AccessedThroughProperty("SysInfoBIOS_capL")]
	private PictureBox _SysInfoBIOS_capL;

	[AccessedThroughProperty("SysInfoCPU_capR")]
	private PictureBox _SysInfoCPU_capR;

	[AccessedThroughProperty("SysInfoButton_CPU")]
	private PictureBox _SysInfoButton_CPU;

	[AccessedThroughProperty("SysInfoCPU_capL")]
	private PictureBox _SysInfoCPU_capL;

	[AccessedThroughProperty("InfoBoxmain")]
	private ListBox _InfoBoxmain;

	[AccessedThroughProperty("TempChart")]
	private Chart _TempChart;

	[AccessedThroughProperty("DemoText")]
	private System.Windows.Forms.Label _DemoText;

	[AccessedThroughProperty("LabelExtreme")]
	private System.Windows.Forms.Label _LabelExtreme;

	[AccessedThroughProperty("LabelSilent")]
	private System.Windows.Forms.Label _LabelSilent;

	[AccessedThroughProperty("LabelUser")]
	private System.Windows.Forms.Label _LabelUser;

	[AccessedThroughProperty("SkinSelectBox")]
	private ComboBox _SkinSelectBox;

	[AccessedThroughProperty("MySkinPopupLabel")]
	private System.Windows.Forms.Label _MySkinPopupLabel;

	[AccessedThroughProperty("PanelFanSettings")]
	private Panel _PanelFanSettings;

	[AccessedThroughProperty("GroupBoxNotification")]
	private GroupBox _GroupBoxNotification;

	[AccessedThroughProperty("Panel24")]
	private Panel _Panel24;

	[AccessedThroughProperty("Panel30")]
	private Panel _Panel30;

	[AccessedThroughProperty("Label_Notifications")]
	private System.Windows.Forms.Label _Label_Notifications;

	[AccessedThroughProperty("Panel32")]
	private Panel _Panel32;

	[AccessedThroughProperty("Label19")]
	private System.Windows.Forms.Label _Label19;

	[AccessedThroughProperty("myCheckBox_FanAlarmEnabled")]
	private PictureBox _myCheckBox_FanAlarmEnabled;

	[AccessedThroughProperty("Panel21")]
	private Panel _Panel21;

	[AccessedThroughProperty("Label28")]
	private System.Windows.Forms.Label _Label28;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("myNumericUpDownTextBox_FanAlarmHysteresis")]
	private TextBox _myNumericUpDownTextBox_FanAlarmHysteresis;

	[AccessedThroughProperty("myNumericUpDown_FanAlarmHysteresis")]
	private PictureBox _myNumericUpDown_FanAlarmHysteresis;

	[AccessedThroughProperty("Panel33")]
	private Panel _Panel33;

	[AccessedThroughProperty("Label20")]
	private System.Windows.Forms.Label _Label20;

	[AccessedThroughProperty("myCheckBox_TempAlarmEnabled")]
	private PictureBox _myCheckBox_TempAlarmEnabled;

	[AccessedThroughProperty("Panel19")]
	private Panel _Panel19;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("labelAlarmON")]
	private System.Windows.Forms.Label _labelAlarmON;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("myNumericUpDownTextBox_TempAlarmThreshold")]
	private TextBox _myNumericUpDownTextBox_TempAlarmThreshold;

	[AccessedThroughProperty("myNumericUpDown_TempAlarmThreshold")]
	private PictureBox _myNumericUpDown_TempAlarmThreshold;

	[AccessedThroughProperty("Panel17")]
	private Panel _Panel17;

	[AccessedThroughProperty("labelAlarmOFF")]
	private System.Windows.Forms.Label _labelAlarmOFF;

	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[AccessedThroughProperty("myNumericUpDownTextBox_TempDelay")]
	private TextBox _myNumericUpDownTextBox_TempDelay;

	[AccessedThroughProperty("myNumericUpDown_TempDelay")]
	private PictureBox _myNumericUpDown_TempDelay;

	[AccessedThroughProperty("Panel25")]
	private Panel _Panel25;

	[AccessedThroughProperty("Label24")]
	private System.Windows.Forms.Label _Label24;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("myNumericUpDownTextBox_FanAlarmThreshold")]
	private TextBox _myNumericUpDownTextBox_FanAlarmThreshold;

	[AccessedThroughProperty("myNumericUpDown_FanAlarmThreshold")]
	private PictureBox _myNumericUpDown_FanAlarmThreshold;

	[AccessedThroughProperty("GroupBoxFan")]
	private GroupBox _GroupBoxFan;

	[AccessedThroughProperty("Panel41")]
	private Panel _Panel41;

	[AccessedThroughProperty("Label35")]
	private System.Windows.Forms.Label _Label35;

	[AccessedThroughProperty("PictureBox3")]
	private PictureBox _PictureBox3;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("Label_MinFanSpeed")]
	private System.Windows.Forms.Label _Label_MinFanSpeed;

	[AccessedThroughProperty("Panel39")]
	private Panel _Panel39;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("LabelFanRampSpeed")]
	private System.Windows.Forms.Label _LabelFanRampSpeed;

	[AccessedThroughProperty("Panel40")]
	private Panel _Panel40;

	[AccessedThroughProperty("Label27")]
	private System.Windows.Forms.Label _Label27;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("LabelMaxFanSpeed")]
	private System.Windows.Forms.Label _LabelMaxFanSpeed;

	[AccessedThroughProperty("Panel29")]
	private Panel _Panel29;

	[AccessedThroughProperty("labelSetpoint")]
	private System.Windows.Forms.Label _labelSetpoint;

	[AccessedThroughProperty("myNumericUpDown_Setpoint")]
	private PictureBox _myNumericUpDown_Setpoint;

	[AccessedThroughProperty("myNumericUpDownTextBox_Setpoint")]
	private TextBox _myNumericUpDownTextBox_Setpoint;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("Panel31")]
	private Panel _Panel31;

	[AccessedThroughProperty("Label26")]
	private System.Windows.Forms.Label _Label26;

	[AccessedThroughProperty("myNumericUpDown_SensorInput")]
	private PictureBox _myNumericUpDown_SensorInput;

	[AccessedThroughProperty("myNumericUpDownTextBox_SensorInput")]
	private TextBox _myNumericUpDownTextBox_SensorInput;

	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[AccessedThroughProperty("Panel18")]
	private Panel _Panel18;

	[AccessedThroughProperty("Panel23")]
	private Panel _Panel23;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("subMenuButton_Reset")]
	private PictureBox _subMenuButton_Reset;

	[AccessedThroughProperty("subMenuButton_TempReset_RightCap")]
	private PictureBox _subMenuButton_TempReset_RightCap;

	[AccessedThroughProperty("subMenuButton_TempReset_LeftCap")]
	private PictureBox _subMenuButton_TempReset_LeftCap;

	[AccessedThroughProperty("FanSoundIcon")]
	private PictureBox _FanSoundIcon;

	private IniFile objIniFile;

	public string[] Info_CPU;

	public string[] Info_VGA;

	public string[] Info_OS;

	public string[] Info_BIOS;

	public string[] Info_MB;

	public int msgcountdown;

	private myLCLCSettings myLCLC;

	internal mySkinGraphics myGraphics;

	private NotifyIcon[] SystrayIcons;

	public object ProgramIsClosing;

	public object FirmwareUpdate;

	private int pointIndex;

	private string myLogFile;

	private string myErrorLogFile;

	public bool myShutDown;

	public int shutdowntime;

	private ContextMenu myMenu;

	private MenuItem itemMode;

	private MenuItem itemPerformance;

	private MenuItem itemSilent;

	private MenuItem itemUser;

	private MenuItem itemSkin;

	private MenuItem itemNight;

	private MenuItem itemOcean;

	private MenuItem itemLine;

	private MenuItem itemSystemInfo;

	private MenuItem itemAbout;

	private MenuItem itemHelp;

	private MenuItem itemLine2;

	private MenuItem itemOpen;

	private MenuItem itemRestore;

	private MenuItem itemUpdate;

	private MenuItem itemLine3;

	private MenuItem itemExit;

	private Random random;

	private myButtonStatus ButtonPressed;

	private bool SettingsChanged;

	private myTemperatureConverter TemperatureConversion;

	public Collection TempGaugeCollection;

	public Collection FanGaugeCollection;

	public Collection MenuButtonCollection;

	public Collection TempButtonCollection;

	public Collection FanButtonCollection;

	private Point mouseOffset;

	private bool isMouseDown;

	private bool nonNumberEntered;

	[SpecialName]
	private int _0024STATIC_0024SendReceive_002420112_0024dispmode;

	[SpecialName]
	private StaticLocalInitFlag _0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init;

	internal virtual System.Windows.Forms.Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer1_Tick;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= value2;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += value2;
			}
		}
	}

	internal virtual Panel PanelFanRPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelFanRPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelFanRPM = value;
		}
	}

	internal virtual GaugeContainer FanGauge2
	{
		[DebuggerNonUserCode]
		get
		{
			return _FanGauge2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FanGauge2 = value;
		}
	}

	internal virtual GaugeContainer FanGauge1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FanGauge1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FanGauge1 = value;
		}
	}

	internal virtual Panel PanelTemperature
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelTemperature;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelTemperature = value;
		}
	}

	internal virtual Panel PanelGraphs
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelGraphs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelGraphs = value;
		}
	}

	internal virtual GaugeContainer TempGauge2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TempGauge2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TempGauge2 = value;
		}
	}

	internal virtual Chart FanChart
	{
		[DebuggerNonUserCode]
		get
		{
			return _FanChart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FanChart = value;
		}
	}

	internal virtual Panel PanelSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelSettings = value;
		}
	}

	internal virtual PictureBox menuButton_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_menuButton_capL = value;
		}
	}

	internal virtual PictureBox menuButton_temperature
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_temperature;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_menuButton_temperature != null)
			{
				_menuButton_temperature.MouseClick -= value2;
				_menuButton_temperature.MouseLeave -= value3;
				_menuButton_temperature.MouseDown -= value4;
				_menuButton_temperature.MouseEnter -= value5;
				_menuButton_temperature.MouseUp -= value6;
			}
			_menuButton_temperature = value;
			if (_menuButton_temperature != null)
			{
				_menuButton_temperature.MouseClick += value2;
				_menuButton_temperature.MouseLeave += value3;
				_menuButton_temperature.MouseDown += value4;
				_menuButton_temperature.MouseEnter += value5;
				_menuButton_temperature.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox menuButton_fanrpm
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_fanrpm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_menuButton_fanrpm != null)
			{
				_menuButton_fanrpm.MouseClick -= value2;
				_menuButton_fanrpm.MouseLeave -= value3;
				_menuButton_fanrpm.MouseDown -= value4;
				_menuButton_fanrpm.MouseEnter -= value5;
				_menuButton_fanrpm.MouseUp -= value6;
			}
			_menuButton_fanrpm = value;
			if (_menuButton_fanrpm != null)
			{
				_menuButton_fanrpm.MouseClick += value2;
				_menuButton_fanrpm.MouseLeave += value3;
				_menuButton_fanrpm.MouseDown += value4;
				_menuButton_fanrpm.MouseEnter += value5;
				_menuButton_fanrpm.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox menuButton_graphs
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_graphs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_menuButton_graphs != null)
			{
				_menuButton_graphs.MouseClick -= value2;
				_menuButton_graphs.MouseLeave -= value3;
				_menuButton_graphs.MouseDown -= value4;
				_menuButton_graphs.MouseEnter -= value5;
				_menuButton_graphs.MouseUp -= value6;
			}
			_menuButton_graphs = value;
			if (_menuButton_graphs != null)
			{
				_menuButton_graphs.MouseClick += value2;
				_menuButton_graphs.MouseLeave += value3;
				_menuButton_graphs.MouseDown += value4;
				_menuButton_graphs.MouseEnter += value5;
				_menuButton_graphs.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox menuButton_settings
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_settings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_menuButton_settings != null)
			{
				_menuButton_settings.MouseClick -= value2;
				_menuButton_settings.MouseLeave -= value3;
				_menuButton_settings.MouseDown -= value4;
				_menuButton_settings.MouseEnter -= value5;
				_menuButton_settings.MouseUp -= value6;
			}
			_menuButton_settings = value;
			if (_menuButton_settings != null)
			{
				_menuButton_settings.MouseClick += value2;
				_menuButton_settings.MouseLeave += value3;
				_menuButton_settings.MouseDown += value4;
				_menuButton_settings.MouseEnter += value5;
				_menuButton_settings.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox menuButton_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_menuButton_capR = value;
		}
	}

	internal virtual PictureBox minimizeButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _minimizeButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_minimizeButton != null)
			{
				_minimizeButton.MouseClick -= value2;
				_minimizeButton.MouseLeave -= value3;
				_minimizeButton.MouseDown -= value4;
				_minimizeButton.MouseEnter -= value5;
				_minimizeButton.MouseUp -= value6;
			}
			_minimizeButton = value;
			if (_minimizeButton != null)
			{
				_minimizeButton.MouseClick += value2;
				_minimizeButton.MouseLeave += value3;
				_minimizeButton.MouseDown += value4;
				_minimizeButton.MouseEnter += value5;
				_minimizeButton.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox closeButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _closeButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_closeButton != null)
			{
				_closeButton.MouseClick -= value2;
				_closeButton.MouseLeave -= value3;
				_closeButton.MouseDown -= value4;
				_closeButton.MouseEnter -= value5;
				_closeButton.MouseUp -= value6;
			}
			_closeButton = value;
			if (_closeButton != null)
			{
				_closeButton.MouseClick += value2;
				_closeButton.MouseLeave += value3;
				_closeButton.MouseDown += value4;
				_closeButton.MouseEnter += value5;
				_closeButton.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox minimizeButton_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _minimizeButton_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_minimizeButton_capL = value;
		}
	}

	internal virtual PictureBox closeButton_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _closeButton_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_closeButton_capR = value;
		}
	}

	internal virtual PictureBox menuButton_temperaturesettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_temperaturesettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_menuButton_temperaturesettings != null)
			{
				_menuButton_temperaturesettings.MouseClick -= value2;
				_menuButton_temperaturesettings.MouseLeave -= value3;
				_menuButton_temperaturesettings.MouseDown -= value4;
				_menuButton_temperaturesettings.MouseEnter -= value5;
				_menuButton_temperaturesettings.MouseUp -= value6;
			}
			_menuButton_temperaturesettings = value;
			if (_menuButton_temperaturesettings != null)
			{
				_menuButton_temperaturesettings.MouseClick += value2;
				_menuButton_temperaturesettings.MouseLeave += value3;
				_menuButton_temperaturesettings.MouseDown += value4;
				_menuButton_temperaturesettings.MouseEnter += value5;
				_menuButton_temperaturesettings.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox menuButton_fansettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _menuButton_fansettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_menuButton_fansettings != null)
			{
				_menuButton_fansettings.MouseClick -= value2;
				_menuButton_fansettings.MouseLeave -= value3;
				_menuButton_fansettings.MouseDown -= value4;
				_menuButton_fansettings.MouseEnter -= value5;
				_menuButton_fansettings.MouseUp -= value6;
			}
			_menuButton_fansettings = value;
			if (_menuButton_fansettings != null)
			{
				_menuButton_fansettings.MouseClick += value2;
				_menuButton_fansettings.MouseLeave += value3;
				_menuButton_fansettings.MouseDown += value4;
				_menuButton_fansettings.MouseEnter += value5;
				_menuButton_fansettings.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox myCheckBox_Fahrenheit
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_Fahrenheit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_Fahrenheit != null)
			{
				_myCheckBox_Fahrenheit.Click -= value2;
			}
			_myCheckBox_Fahrenheit = value;
			if (_myCheckBox_Fahrenheit != null)
			{
				_myCheckBox_Fahrenheit.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_Fahrenheit
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_Fahrenheit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_Fahrenheit = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_Minimized
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_Minimized;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_Minimized = value;
		}
	}

	internal virtual PictureBox myCheckBox_Minimized
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_Minimized;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_Minimized != null)
			{
				_myCheckBox_Minimized.Click -= value2;
			}
			_myCheckBox_Minimized = value;
			if (_myCheckBox_Minimized != null)
			{
				_myCheckBox_Minimized.Click += value2;
			}
		}
	}

	internal virtual Panel Panel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel7 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_EnableLED
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_EnableLED;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_EnableLED = value;
		}
	}

	internal virtual PictureBox myCheckBox_EnableLED
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_EnableLED;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_EnableLED != null)
			{
				_myCheckBox_EnableLED.Click -= value2;
			}
			_myCheckBox_EnableLED = value;
			if (_myCheckBox_EnableLED != null)
			{
				_myCheckBox_EnableLED.Click += value2;
			}
		}
	}

	internal virtual Panel Panel6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel6 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_EnableLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_EnableLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_EnableLog = value;
		}
	}

	internal virtual PictureBox myCheckBox_EnableLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_EnableLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_EnableLog != null)
			{
				_myCheckBox_EnableLog.Click -= value2;
			}
			_myCheckBox_EnableLog = value;
			if (_myCheckBox_EnableLog != null)
			{
				_myCheckBox_EnableLog.Click += value2;
			}
		}
	}

	internal virtual Panel Panel8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel8 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_Startup
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_Startup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_Startup = value;
		}
	}

	internal virtual PictureBox myCheckBox_Startup
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_Startup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_Startup != null)
			{
				_myCheckBox_Startup.Click -= value2;
			}
			_myCheckBox_Startup = value;
			if (_myCheckBox_Startup != null)
			{
				_myCheckBox_Startup.Click += value2;
			}
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_EnableLCD
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_EnableLCD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_EnableLCD = value;
		}
	}

	internal virtual PictureBox myCheckBox_EnableLCD
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_EnableLCD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_EnableLCD != null)
			{
				_myCheckBox_EnableLCD.Click -= value2;
			}
			_myCheckBox_EnableLCD = value;
			if (_myCheckBox_EnableLCD != null)
			{
				_myCheckBox_EnableLCD.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDT1
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDT1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDT1 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDT1
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDT1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_LCDT1 != null)
			{
				_myCheckBox_LCDT1.Click -= value2;
			}
			_myCheckBox_LCDT1 = value;
			if (_myCheckBox_LCDT1 != null)
			{
				_myCheckBox_LCDT1.Click += value2;
			}
		}
	}

	internal virtual Panel Panel11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel11 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDT2
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDT2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDT2 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDT2
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDT2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_LCDT2 != null)
			{
				_myCheckBox_LCDT2.Click -= value2;
			}
			_myCheckBox_LCDT2 = value;
			if (_myCheckBox_LCDT2 != null)
			{
				_myCheckBox_LCDT2.Click += value2;
			}
		}
	}

	internal virtual Panel Panel10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel10 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDT4
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDT4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDT4 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDT4
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDT4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBox_LCDT4 = value;
		}
	}

	internal virtual Panel Panel9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel9 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDT3
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDT3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDT3 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDT3
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDT3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBox_LCDT3 = value;
		}
	}

	internal virtual Panel Panel12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel12 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDF2
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDF2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDF2 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDF2
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDF2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_LCDF2 != null)
			{
				_myCheckBox_LCDF2.Click -= value2;
			}
			_myCheckBox_LCDF2 = value;
			if (_myCheckBox_LCDF2 != null)
			{
				_myCheckBox_LCDF2.Click += value2;
			}
		}
	}

	internal virtual Panel Panel13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel13 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDF4
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDF4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDF4 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDF4
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDF4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBox_LCDF4 = value;
		}
	}

	internal virtual Panel Panel14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel14 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDF3
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDF3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDF3 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDF3
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDF3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBox_LCDF3 = value;
		}
	}

	internal virtual Panel Panel15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel15 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_LCDF1
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_LCDF1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_LCDF1 = value;
		}
	}

	internal virtual PictureBox myCheckBox_LCDF1
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDF1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_LCDF1 != null)
			{
				_myCheckBox_LCDF1.Click -= value2;
			}
			_myCheckBox_LCDF1 = value;
			if (_myCheckBox_LCDF1 != null)
			{
				_myCheckBox_LCDF1.Click += value2;
			}
		}
	}

	internal virtual Panel Panel16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel16 = value;
		}
	}

	internal virtual TextBox myTextBox_LCDUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _myTextBox_LCDUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			EventHandler value3 = Settings_TextChanged;
			if (_myTextBox_LCDUser != null)
			{
				_myTextBox_LCDUser.TextChanged -= value2;
				_myTextBox_LCDUser.TextChanged -= value3;
			}
			_myTextBox_LCDUser = value;
			if (_myTextBox_LCDUser != null)
			{
				_myTextBox_LCDUser.TextChanged += value2;
				_myTextBox_LCDUser.TextChanged += value3;
			}
		}
	}

	internal virtual PictureBox myCheckBox_LCDUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_LCDUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_LCDUser != null)
			{
				_myCheckBox_LCDUser.Click -= value2;
			}
			_myCheckBox_LCDUser = value;
			if (_myCheckBox_LCDUser != null)
			{
				_myCheckBox_LCDUser.Click += value2;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_LogInterval
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_LogInterval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_LogInterval != null)
			{
				_myNumericUpDown_LogInterval.MouseUp -= value2;
				_myNumericUpDown_LogInterval.MouseLeave -= value3;
				_myNumericUpDown_LogInterval.MouseDown -= value4;
				_myNumericUpDown_LogInterval.MouseMove -= value5;
			}
			_myNumericUpDown_LogInterval = value;
			if (_myNumericUpDown_LogInterval != null)
			{
				_myNumericUpDown_LogInterval.MouseUp += value2;
				_myNumericUpDown_LogInterval.MouseLeave += value3;
				_myNumericUpDown_LogInterval.MouseDown += value4;
				_myNumericUpDown_LogInterval.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_LogInterval
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_LogInterval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_LogInterval != null)
			{
				_myNumericUpDownTextBox_LogInterval.KeyDown -= value2;
				_myNumericUpDownTextBox_LogInterval.LostFocus -= value3;
				_myNumericUpDownTextBox_LogInterval.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_LogInterval = value;
			if (_myNumericUpDownTextBox_LogInterval != null)
			{
				_myNumericUpDownTextBox_LogInterval.KeyDown += value2;
				_myNumericUpDownTextBox_LogInterval.LostFocus += value3;
				_myNumericUpDownTextBox_LogInterval.KeyPress += value4;
			}
		}
	}

	internal virtual Panel PanelTemperatureSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelTemperatureSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelTemperatureSettings = value;
		}
	}

	internal virtual Panel Panel22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel22 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual PictureBox myNumericUpDown_Statistics
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_Statistics;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_Statistics != null)
			{
				_myNumericUpDown_Statistics.MouseUp -= value2;
				_myNumericUpDown_Statistics.MouseLeave -= value3;
				_myNumericUpDown_Statistics.MouseDown -= value4;
				_myNumericUpDown_Statistics.MouseMove -= value5;
			}
			_myNumericUpDown_Statistics = value;
			if (_myNumericUpDown_Statistics != null)
			{
				_myNumericUpDown_Statistics.MouseUp += value2;
				_myNumericUpDown_Statistics.MouseLeave += value3;
				_myNumericUpDown_Statistics.MouseDown += value4;
				_myNumericUpDown_Statistics.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_Statistics
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_Statistics;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_Statistics != null)
			{
				_myNumericUpDownTextBox_Statistics.KeyDown -= value2;
				_myNumericUpDownTextBox_Statistics.LostFocus -= value3;
				_myNumericUpDownTextBox_Statistics.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_Statistics = value;
			if (_myNumericUpDownTextBox_Statistics != null)
			{
				_myNumericUpDownTextBox_Statistics.KeyDown += value2;
				_myNumericUpDownTextBox_Statistics.LostFocus += value3;
				_myNumericUpDownTextBox_Statistics.KeyPress += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual PictureBox myCheckBox_FanOFF
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_FanOFF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBox_FanOFF = value;
		}
	}

	internal virtual TextBox TextBox_FanName
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_FanName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_TextBox_FanName != null)
			{
				_TextBox_FanName.TextChanged -= value2;
			}
			_TextBox_FanName = value;
			if (_TextBox_FanName != null)
			{
				_TextBox_FanName.TextChanged += value2;
			}
		}
	}

	internal virtual PictureBox subMenuButton_FCapL
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_FCapL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_subMenuButton_FCapL = value;
		}
	}

	internal virtual PictureBox subMenuButton_FCapR
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_FCapR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_subMenuButton_FCapR = value;
		}
	}

	internal virtual PictureBox subMenuButton_F1
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_F1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Buttons_MouseLeave;
			MouseEventHandler value3 = Buttons_MouseDown;
			EventHandler value4 = Buttons_MouseEnter;
			MouseEventHandler value5 = subMenuButtons_MouseClick;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_subMenuButton_F1 != null)
			{
				_subMenuButton_F1.MouseLeave -= value2;
				_subMenuButton_F1.MouseDown -= value3;
				_subMenuButton_F1.MouseEnter -= value4;
				_subMenuButton_F1.MouseClick -= value5;
				_subMenuButton_F1.MouseUp -= value6;
			}
			_subMenuButton_F1 = value;
			if (_subMenuButton_F1 != null)
			{
				_subMenuButton_F1.MouseLeave += value2;
				_subMenuButton_F1.MouseDown += value3;
				_subMenuButton_F1.MouseEnter += value4;
				_subMenuButton_F1.MouseClick += value5;
				_subMenuButton_F1.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox subMenuButton_F2
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_F2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Buttons_MouseLeave;
			MouseEventHandler value3 = Buttons_MouseDown;
			EventHandler value4 = Buttons_MouseEnter;
			MouseEventHandler value5 = subMenuButtons_MouseClick;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_subMenuButton_F2 != null)
			{
				_subMenuButton_F2.MouseLeave -= value2;
				_subMenuButton_F2.MouseDown -= value3;
				_subMenuButton_F2.MouseEnter -= value4;
				_subMenuButton_F2.MouseClick -= value5;
				_subMenuButton_F2.MouseUp -= value6;
			}
			_subMenuButton_F2 = value;
			if (_subMenuButton_F2 != null)
			{
				_subMenuButton_F2.MouseLeave += value2;
				_subMenuButton_F2.MouseDown += value3;
				_subMenuButton_F2.MouseEnter += value4;
				_subMenuButton_F2.MouseClick += value5;
				_subMenuButton_F2.MouseUp += value6;
			}
		}
	}

	internal virtual GaugeContainer Slider_FanSpeed
	{
		[DebuggerNonUserCode]
		get
		{
			return _Slider_FanSpeed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Slider_FanSpeed = value;
		}
	}

	internal virtual GaugeContainer ModeKnob
	{
		[DebuggerNonUserCode]
		get
		{
			return _ModeKnob;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PointerPositionChangeEvent value2 = ModeKnob_PointerPositionChange;
			if (_ModeKnob != null)
			{
				_ModeKnob.PointerPositionChange -= value2;
			}
			_ModeKnob = value;
			if (_ModeKnob != null)
			{
				_ModeKnob.PointerPositionChange += value2;
			}
		}
	}

	internal virtual PictureBox helpButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _helpButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_helpButton != null)
			{
				_helpButton.MouseClick -= value2;
				_helpButton.MouseLeave -= value3;
				_helpButton.MouseDown -= value4;
				_helpButton.MouseEnter -= value5;
				_helpButton.MouseUp -= value6;
			}
			_helpButton = value;
			if (_helpButton != null)
			{
				_helpButton.MouseClick += value2;
				_helpButton.MouseLeave += value3;
				_helpButton.MouseDown += value4;
				_helpButton.MouseEnter += value5;
				_helpButton.MouseUp += value6;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_LogEntry
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer_LogEntry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer_LogEntry_Tick;
			if (_Timer_LogEntry != null)
			{
				_Timer_LogEntry.Tick -= value2;
			}
			_Timer_LogEntry = value;
			if (_Timer_LogEntry != null)
			{
				_Timer_LogEntry.Tick += value2;
			}
		}
	}

	internal virtual PictureBox subMenuButton_T2
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_T2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Buttons_MouseLeave;
			MouseEventHandler value3 = Buttons_MouseDown;
			EventHandler value4 = Buttons_MouseEnter;
			MouseEventHandler value5 = subMenuButtons_MouseClick;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_subMenuButton_T2 != null)
			{
				_subMenuButton_T2.MouseLeave -= value2;
				_subMenuButton_T2.MouseDown -= value3;
				_subMenuButton_T2.MouseEnter -= value4;
				_subMenuButton_T2.MouseClick -= value5;
				_subMenuButton_T2.MouseUp -= value6;
			}
			_subMenuButton_T2 = value;
			if (_subMenuButton_T2 != null)
			{
				_subMenuButton_T2.MouseLeave += value2;
				_subMenuButton_T2.MouseDown += value3;
				_subMenuButton_T2.MouseEnter += value4;
				_subMenuButton_T2.MouseClick += value5;
				_subMenuButton_T2.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox subMenuButton_T1
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_T1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Buttons_MouseLeave;
			MouseEventHandler value3 = Buttons_MouseDown;
			EventHandler value4 = Buttons_MouseEnter;
			MouseEventHandler value5 = subMenuButtons_MouseClick;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_subMenuButton_T1 != null)
			{
				_subMenuButton_T1.MouseLeave -= value2;
				_subMenuButton_T1.MouseDown -= value3;
				_subMenuButton_T1.MouseEnter -= value4;
				_subMenuButton_T1.MouseClick -= value5;
				_subMenuButton_T1.MouseUp -= value6;
			}
			_subMenuButton_T1 = value;
			if (_subMenuButton_T1 != null)
			{
				_subMenuButton_T1.MouseLeave += value2;
				_subMenuButton_T1.MouseDown += value3;
				_subMenuButton_T1.MouseEnter += value4;
				_subMenuButton_T1.MouseClick += value5;
				_subMenuButton_T1.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox subMenuButton_TCapR
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_TCapR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_subMenuButton_TCapR = value;
		}
	}

	internal virtual PictureBox subMenuButton_TCapL
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_TCapL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_subMenuButton_TCapL = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual PictureBox myCheckBox_DisplayInTaskbar
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_DisplayInTaskbar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_DisplayInTaskbar != null)
			{
				_myCheckBox_DisplayInTaskbar.Click -= value2;
			}
			_myCheckBox_DisplayInTaskbar = value;
			if (_myCheckBox_DisplayInTaskbar != null)
			{
				_myCheckBox_DisplayInTaskbar.Click += value2;
			}
		}
	}

	internal virtual Panel Panel20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel20 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual PictureBox myNumericUpDown_TempStatistics
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_TempStatistics;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myNumericUpDown_TempStatistics = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_TempStatistics
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_TempStatistics;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myNumericUpDownTextBox_TempStatistics = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual TextBox TextBox_TempName
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_TempName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_TextBox_TempName != null)
			{
				_TextBox_TempName.TextChanged -= value2;
			}
			_TextBox_TempName = value;
			if (_TextBox_TempName != null)
			{
				_TextBox_TempName.TextChanged += value2;
			}
		}
	}

	internal virtual Panel Panel34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel34 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual PictureBox myNumericUpDown_ColorB
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_ColorB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_ColorB != null)
			{
				_myNumericUpDown_ColorB.MouseUp -= value2;
				_myNumericUpDown_ColorB.MouseLeave -= value3;
				_myNumericUpDown_ColorB.MouseDown -= value4;
				_myNumericUpDown_ColorB.MouseMove -= value5;
			}
			_myNumericUpDown_ColorB = value;
			if (_myNumericUpDown_ColorB != null)
			{
				_myNumericUpDown_ColorB.MouseUp += value2;
				_myNumericUpDown_ColorB.MouseLeave += value3;
				_myNumericUpDown_ColorB.MouseDown += value4;
				_myNumericUpDown_ColorB.MouseMove += value5;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_ColorG
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_ColorG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_ColorG != null)
			{
				_myNumericUpDown_ColorG.MouseUp -= value2;
				_myNumericUpDown_ColorG.MouseLeave -= value3;
				_myNumericUpDown_ColorG.MouseDown -= value4;
				_myNumericUpDown_ColorG.MouseMove -= value5;
			}
			_myNumericUpDown_ColorG = value;
			if (_myNumericUpDown_ColorG != null)
			{
				_myNumericUpDown_ColorG.MouseUp += value2;
				_myNumericUpDown_ColorG.MouseLeave += value3;
				_myNumericUpDown_ColorG.MouseDown += value4;
				_myNumericUpDown_ColorG.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_ColorG
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_ColorG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_ColorG != null)
			{
				_myNumericUpDownTextBox_ColorG.KeyDown -= value2;
				_myNumericUpDownTextBox_ColorG.LostFocus -= value3;
				_myNumericUpDownTextBox_ColorG.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_ColorG = value;
			if (_myNumericUpDownTextBox_ColorG != null)
			{
				_myNumericUpDownTextBox_ColorG.KeyDown += value2;
				_myNumericUpDownTextBox_ColorG.LostFocus += value3;
				_myNumericUpDownTextBox_ColorG.KeyPress += value4;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_ColorR
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_ColorR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_ColorR != null)
			{
				_myNumericUpDown_ColorR.MouseUp -= value2;
				_myNumericUpDown_ColorR.MouseLeave -= value3;
				_myNumericUpDown_ColorR.MouseDown -= value4;
				_myNumericUpDown_ColorR.MouseMove -= value5;
			}
			_myNumericUpDown_ColorR = value;
			if (_myNumericUpDown_ColorR != null)
			{
				_myNumericUpDown_ColorR.MouseUp += value2;
				_myNumericUpDown_ColorR.MouseLeave += value3;
				_myNumericUpDown_ColorR.MouseDown += value4;
				_myNumericUpDown_ColorR.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_ColorR
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_ColorR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_ColorR != null)
			{
				_myNumericUpDownTextBox_ColorR.KeyDown -= value2;
				_myNumericUpDownTextBox_ColorR.LostFocus -= value3;
				_myNumericUpDownTextBox_ColorR.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_ColorR = value;
			if (_myNumericUpDownTextBox_ColorR != null)
			{
				_myNumericUpDownTextBox_ColorR.KeyDown += value2;
				_myNumericUpDownTextBox_ColorR.LostFocus += value3;
				_myNumericUpDownTextBox_ColorR.KeyPress += value4;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_ColorB
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_ColorB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_ColorB != null)
			{
				_myNumericUpDownTextBox_ColorB.KeyDown -= value2;
				_myNumericUpDownTextBox_ColorB.LostFocus -= value3;
				_myNumericUpDownTextBox_ColorB.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_ColorB = value;
			if (_myNumericUpDownTextBox_ColorB != null)
			{
				_myNumericUpDownTextBox_ColorB.KeyDown += value2;
				_myNumericUpDownTextBox_ColorB.LostFocus += value3;
				_myNumericUpDownTextBox_ColorB.KeyPress += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual Panel Panel35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel35 = value;
		}
	}

	internal virtual TextBox myTextBox_LCDUser2
	{
		[DebuggerNonUserCode]
		get
		{
			return _myTextBox_LCDUser2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_myTextBox_LCDUser2 != null)
			{
				_myTextBox_LCDUser2.TextChanged -= value2;
			}
			_myTextBox_LCDUser2 = value;
			if (_myTextBox_LCDUser2 != null)
			{
				_myTextBox_LCDUser2.TextChanged += value2;
			}
		}
	}

	internal virtual Panel PanelFWUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelFWUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelFWUpdate = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog = value;
		}
	}

	internal virtual PictureBox Button_FW_LeftCap
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button_FW_LeftCap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button_FW_LeftCap = value;
		}
	}

	internal virtual PictureBox Button_FW_RightCap
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button_FW_RightCap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button_FW_RightCap = value;
		}
	}

	internal virtual PictureBox Button_FW_SetMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button_FW_SetMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_Button_FW_SetMode != null)
			{
				_Button_FW_SetMode.Click -= value2;
				_Button_FW_SetMode.MouseLeave -= value3;
				_Button_FW_SetMode.MouseDown -= value4;
				_Button_FW_SetMode.MouseEnter -= value5;
				_Button_FW_SetMode.MouseUp -= value6;
			}
			_Button_FW_SetMode = value;
			if (_Button_FW_SetMode != null)
			{
				_Button_FW_SetMode.Click += value2;
				_Button_FW_SetMode.MouseLeave += value3;
				_Button_FW_SetMode.MouseDown += value4;
				_Button_FW_SetMode.MouseEnter += value5;
				_Button_FW_SetMode.MouseUp += value6;
			}
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_Display
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer_Display;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Timer_Display = value;
		}
	}

	internal virtual Panel Panel36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel36 = value;
		}
	}

	internal virtual System.Windows.Forms.Label myCheckBoxLabel_EnableLEDNotify
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBoxLabel_EnableLEDNotify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myCheckBoxLabel_EnableLEDNotify = value;
		}
	}

	internal virtual PictureBox myCheckBox_EnableLEDNotify
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_EnableLEDNotify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_EnableLEDNotify != null)
			{
				_myCheckBox_EnableLEDNotify.Click -= value2;
			}
			_myCheckBox_EnableLEDNotify = value;
			if (_myCheckBox_EnableLEDNotify != null)
			{
				_myCheckBox_EnableLEDNotify.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer TimerButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _TimerButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer_NumericUpDown_Tick;
			if (_TimerButton != null)
			{
				_TimerButton.Tick -= value2;
			}
			_TimerButton = value;
			if (_TimerButton != null)
			{
				_TimerButton.Tick += value2;
			}
		}
	}

	internal virtual PictureBox PictureBox_LEDColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox_LEDColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox_LEDColor = value;
		}
	}

	internal virtual GaugeContainer TempGauge1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TempGauge1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TempGauge1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual Panel Panel37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel37 = value;
		}
	}

	internal virtual PictureBox myNumericUpDown_LCDBacklight
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_LCDBacklight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_LCDBacklight != null)
			{
				_myNumericUpDown_LCDBacklight.MouseUp -= value2;
				_myNumericUpDown_LCDBacklight.MouseLeave -= value3;
				_myNumericUpDown_LCDBacklight.MouseDown -= value4;
				_myNumericUpDown_LCDBacklight.MouseMove -= value5;
			}
			_myNumericUpDown_LCDBacklight = value;
			if (_myNumericUpDown_LCDBacklight != null)
			{
				_myNumericUpDown_LCDBacklight.MouseUp += value2;
				_myNumericUpDown_LCDBacklight.MouseLeave += value3;
				_myNumericUpDown_LCDBacklight.MouseDown += value4;
				_myNumericUpDown_LCDBacklight.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_LCDBacklight
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_LCDBacklight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_myNumericUpDownTextBox_LCDBacklight != null)
			{
				_myNumericUpDownTextBox_LCDBacklight.TextChanged -= value2;
			}
			_myNumericUpDownTextBox_LCDBacklight = value;
			if (_myNumericUpDownTextBox_LCDBacklight != null)
			{
				_myNumericUpDownTextBox_LCDBacklight.TextChanged += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual Panel Panel38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel38 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual PictureBox myNumericUpDown_LCDContrast
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_LCDContrast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_LCDContrast != null)
			{
				_myNumericUpDown_LCDContrast.MouseUp -= value2;
				_myNumericUpDown_LCDContrast.MouseLeave -= value3;
				_myNumericUpDown_LCDContrast.MouseDown -= value4;
				_myNumericUpDown_LCDContrast.MouseMove -= value5;
			}
			_myNumericUpDown_LCDContrast = value;
			if (_myNumericUpDown_LCDContrast != null)
			{
				_myNumericUpDown_LCDContrast.MouseUp += value2;
				_myNumericUpDown_LCDContrast.MouseLeave += value3;
				_myNumericUpDown_LCDContrast.MouseDown += value4;
				_myNumericUpDown_LCDContrast.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_LCDContrast
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_LCDContrast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_myNumericUpDownTextBox_LCDContrast != null)
			{
				_myNumericUpDownTextBox_LCDContrast.TextChanged -= value2;
			}
			_myNumericUpDownTextBox_LCDContrast = value;
			if (_myNumericUpDownTextBox_LCDContrast != null)
			{
				_myNumericUpDownTextBox_LCDContrast.TextChanged += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_I
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_I;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_myNumericUpDownTextBox_I != null)
			{
				_myNumericUpDownTextBox_I.TextChanged -= value2;
			}
			_myNumericUpDownTextBox_I = value;
			if (_myNumericUpDownTextBox_I != null)
			{
				_myNumericUpDownTextBox_I.TextChanged += value2;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_I
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_I;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myNumericUpDown_I = value;
		}
	}

	internal virtual Panel Panel27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel27 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_P
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_P;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_myNumericUpDownTextBox_P != null)
			{
				_myNumericUpDownTextBox_P.TextChanged -= value2;
			}
			_myNumericUpDownTextBox_P = value;
			if (_myNumericUpDownTextBox_P != null)
			{
				_myNumericUpDownTextBox_P.TextChanged += value2;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_P
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_P;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myNumericUpDown_P = value;
		}
	}

	internal virtual Panel Panel26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel26 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_D
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_D;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Settings_TextChanged;
			if (_myNumericUpDownTextBox_D != null)
			{
				_myNumericUpDownTextBox_D.TextChanged -= value2;
			}
			_myNumericUpDownTextBox_D = value;
			if (_myNumericUpDownTextBox_D != null)
			{
				_myNumericUpDownTextBox_D.TextChanged += value2;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_D
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_D;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_myNumericUpDown_D = value;
		}
	}

	internal virtual Panel Panel28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel28 = value;
		}
	}

	internal virtual PictureBox SysInfoVGA_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoVGA_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoVGA_capR = value;
		}
	}

	internal virtual PictureBox SysInfoButton_VGA
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoButton_VGA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_SysInfoButton_VGA != null)
			{
				_SysInfoButton_VGA.MouseClick -= value2;
				_SysInfoButton_VGA.MouseLeave -= value3;
				_SysInfoButton_VGA.MouseDown -= value4;
				_SysInfoButton_VGA.MouseEnter -= value5;
				_SysInfoButton_VGA.MouseUp -= value6;
			}
			_SysInfoButton_VGA = value;
			if (_SysInfoButton_VGA != null)
			{
				_SysInfoButton_VGA.MouseClick += value2;
				_SysInfoButton_VGA.MouseLeave += value3;
				_SysInfoButton_VGA.MouseDown += value4;
				_SysInfoButton_VGA.MouseEnter += value5;
				_SysInfoButton_VGA.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox SysInfoVGA_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoVGA_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoVGA_capL = value;
		}
	}

	internal virtual PictureBox SysInfoSC_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoSC_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoSC_capR = value;
		}
	}

	internal virtual PictureBox SysInfoButton_SC
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoButton_SC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_SysInfoButton_SC != null)
			{
				_SysInfoButton_SC.MouseClick -= value2;
				_SysInfoButton_SC.MouseLeave -= value3;
				_SysInfoButton_SC.MouseDown -= value4;
				_SysInfoButton_SC.MouseEnter -= value5;
				_SysInfoButton_SC.MouseUp -= value6;
			}
			_SysInfoButton_SC = value;
			if (_SysInfoButton_SC != null)
			{
				_SysInfoButton_SC.MouseClick += value2;
				_SysInfoButton_SC.MouseLeave += value3;
				_SysInfoButton_SC.MouseDown += value4;
				_SysInfoButton_SC.MouseEnter += value5;
				_SysInfoButton_SC.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox SysInfoSC_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoSC_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoSC_capL = value;
		}
	}

	internal virtual PictureBox SysInfoOS_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoOS_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoOS_capR = value;
		}
	}

	internal virtual PictureBox SysInfoButton_OS
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoButton_OS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_SysInfoButton_OS != null)
			{
				_SysInfoButton_OS.MouseClick -= value2;
				_SysInfoButton_OS.MouseLeave -= value3;
				_SysInfoButton_OS.MouseDown -= value4;
				_SysInfoButton_OS.MouseEnter -= value5;
				_SysInfoButton_OS.MouseUp -= value6;
			}
			_SysInfoButton_OS = value;
			if (_SysInfoButton_OS != null)
			{
				_SysInfoButton_OS.MouseClick += value2;
				_SysInfoButton_OS.MouseLeave += value3;
				_SysInfoButton_OS.MouseDown += value4;
				_SysInfoButton_OS.MouseEnter += value5;
				_SysInfoButton_OS.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox SysInfoOS_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoOS_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoOS_capL = value;
		}
	}

	internal virtual PictureBox SysInfoMB_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoMB_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoMB_capR = value;
		}
	}

	internal virtual PictureBox SysInfoButton_MB
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoButton_MB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_SysInfoButton_MB != null)
			{
				_SysInfoButton_MB.MouseClick -= value2;
				_SysInfoButton_MB.MouseLeave -= value3;
				_SysInfoButton_MB.MouseDown -= value4;
				_SysInfoButton_MB.MouseEnter -= value5;
				_SysInfoButton_MB.MouseUp -= value6;
			}
			_SysInfoButton_MB = value;
			if (_SysInfoButton_MB != null)
			{
				_SysInfoButton_MB.MouseClick += value2;
				_SysInfoButton_MB.MouseLeave += value3;
				_SysInfoButton_MB.MouseDown += value4;
				_SysInfoButton_MB.MouseEnter += value5;
				_SysInfoButton_MB.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox SysInfoMB_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoMB_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoMB_capL = value;
		}
	}

	internal virtual PictureBox SysInfoBIOS_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoBIOS_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoBIOS_capR = value;
		}
	}

	internal virtual PictureBox SysInfoButton_BIOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoButton_BIOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_SysInfoButton_BIOS != null)
			{
				_SysInfoButton_BIOS.MouseClick -= value2;
				_SysInfoButton_BIOS.MouseLeave -= value3;
				_SysInfoButton_BIOS.MouseDown -= value4;
				_SysInfoButton_BIOS.MouseEnter -= value5;
				_SysInfoButton_BIOS.MouseUp -= value6;
			}
			_SysInfoButton_BIOS = value;
			if (_SysInfoButton_BIOS != null)
			{
				_SysInfoButton_BIOS.MouseClick += value2;
				_SysInfoButton_BIOS.MouseLeave += value3;
				_SysInfoButton_BIOS.MouseDown += value4;
				_SysInfoButton_BIOS.MouseEnter += value5;
				_SysInfoButton_BIOS.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox SysInfoBIOS_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoBIOS_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoBIOS_capL = value;
		}
	}

	internal virtual PictureBox SysInfoCPU_capR
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoCPU_capR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoCPU_capR = value;
		}
	}

	internal virtual PictureBox SysInfoButton_CPU
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoButton_CPU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_SysInfoButton_CPU != null)
			{
				_SysInfoButton_CPU.MouseClick -= value2;
				_SysInfoButton_CPU.MouseLeave -= value3;
				_SysInfoButton_CPU.MouseDown -= value4;
				_SysInfoButton_CPU.MouseEnter -= value5;
				_SysInfoButton_CPU.MouseUp -= value6;
			}
			_SysInfoButton_CPU = value;
			if (_SysInfoButton_CPU != null)
			{
				_SysInfoButton_CPU.MouseClick += value2;
				_SysInfoButton_CPU.MouseLeave += value3;
				_SysInfoButton_CPU.MouseDown += value4;
				_SysInfoButton_CPU.MouseEnter += value5;
				_SysInfoButton_CPU.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox SysInfoCPU_capL
	{
		[DebuggerNonUserCode]
		get
		{
			return _SysInfoCPU_capL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SysInfoCPU_capL = value;
		}
	}

	internal virtual ListBox InfoBoxmain
	{
		[DebuggerNonUserCode]
		get
		{
			return _InfoBoxmain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_InfoBoxmain = value;
		}
	}

	internal virtual Chart TempChart
	{
		[DebuggerNonUserCode]
		get
		{
			return _TempChart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TempChart = value;
		}
	}

	internal virtual System.Windows.Forms.Label DemoText
	{
		[DebuggerNonUserCode]
		get
		{
			return _DemoText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DemoText = value;
		}
	}

	internal virtual System.Windows.Forms.Label LabelExtreme
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelExtreme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			if (_LabelExtreme != null)
			{
				_LabelExtreme.MouseClick -= value2;
			}
			_LabelExtreme = value;
			if (_LabelExtreme != null)
			{
				_LabelExtreme.MouseClick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label LabelSilent
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelSilent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			if (_LabelSilent != null)
			{
				_LabelSilent.MouseClick -= value2;
			}
			_LabelSilent = value;
			if (_LabelSilent != null)
			{
				_LabelSilent.MouseClick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label LabelUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = MenuButtons_MouseClick;
			if (_LabelUser != null)
			{
				_LabelUser.MouseClick -= value2;
			}
			_LabelUser = value;
			if (_LabelUser != null)
			{
				_LabelUser.MouseClick += value2;
			}
		}
	}

	internal virtual ComboBox SkinSelectBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _SkinSelectBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SkinSelectionChange;
			if (_SkinSelectBox != null)
			{
				_SkinSelectBox.DropDownClosed -= value2;
			}
			_SkinSelectBox = value;
			if (_SkinSelectBox != null)
			{
				_SkinSelectBox.DropDownClosed += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label MySkinPopupLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _MySkinPopupLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MySkinPopupLabel = value;
		}
	}

	internal virtual Panel PanelFanSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelFanSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelFanSettings = value;
		}
	}

	internal virtual GroupBox GroupBoxNotification
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxNotification;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxNotification = value;
		}
	}

	internal virtual Panel Panel24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel24 = value;
		}
	}

	internal virtual Panel Panel30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel30 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label_Notifications
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label_Notifications;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label_Notifications = value;
		}
	}

	internal virtual Panel Panel32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel32 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual PictureBox myCheckBox_FanAlarmEnabled
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_FanAlarmEnabled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_FanAlarmEnabled != null)
			{
				_myCheckBox_FanAlarmEnabled.Click -= value2;
			}
			_myCheckBox_FanAlarmEnabled = value;
			if (_myCheckBox_FanAlarmEnabled != null)
			{
				_myCheckBox_FanAlarmEnabled.Click += value2;
			}
		}
	}

	internal virtual Panel Panel21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel21 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_FanAlarmHysteresis
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_FanAlarmHysteresis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_FanAlarmHysteresis != null)
			{
				_myNumericUpDownTextBox_FanAlarmHysteresis.KeyDown -= value2;
				_myNumericUpDownTextBox_FanAlarmHysteresis.LostFocus -= value3;
				_myNumericUpDownTextBox_FanAlarmHysteresis.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_FanAlarmHysteresis = value;
			if (_myNumericUpDownTextBox_FanAlarmHysteresis != null)
			{
				_myNumericUpDownTextBox_FanAlarmHysteresis.KeyDown += value2;
				_myNumericUpDownTextBox_FanAlarmHysteresis.LostFocus += value3;
				_myNumericUpDownTextBox_FanAlarmHysteresis.KeyPress += value4;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_FanAlarmHysteresis
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_FanAlarmHysteresis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_FanAlarmHysteresis != null)
			{
				_myNumericUpDown_FanAlarmHysteresis.MouseUp -= value2;
				_myNumericUpDown_FanAlarmHysteresis.MouseLeave -= value3;
				_myNumericUpDown_FanAlarmHysteresis.MouseDown -= value4;
				_myNumericUpDown_FanAlarmHysteresis.MouseMove -= value5;
			}
			_myNumericUpDown_FanAlarmHysteresis = value;
			if (_myNumericUpDown_FanAlarmHysteresis != null)
			{
				_myNumericUpDown_FanAlarmHysteresis.MouseUp += value2;
				_myNumericUpDown_FanAlarmHysteresis.MouseLeave += value3;
				_myNumericUpDown_FanAlarmHysteresis.MouseDown += value4;
				_myNumericUpDown_FanAlarmHysteresis.MouseMove += value5;
			}
		}
	}

	internal virtual Panel Panel33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel33 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual PictureBox myCheckBox_TempAlarmEnabled
	{
		[DebuggerNonUserCode]
		get
		{
			return _myCheckBox_TempAlarmEnabled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myCheckBox_Click;
			if (_myCheckBox_TempAlarmEnabled != null)
			{
				_myCheckBox_TempAlarmEnabled.Click -= value2;
			}
			_myCheckBox_TempAlarmEnabled = value;
			if (_myCheckBox_TempAlarmEnabled != null)
			{
				_myCheckBox_TempAlarmEnabled.Click += value2;
			}
		}
	}

	internal virtual Panel Panel19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel19 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label labelAlarmON
	{
		[DebuggerNonUserCode]
		get
		{
			return _labelAlarmON;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_labelAlarmON = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_TempAlarmThreshold
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_TempAlarmThreshold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_TempAlarmThreshold != null)
			{
				_myNumericUpDownTextBox_TempAlarmThreshold.KeyDown -= value2;
				_myNumericUpDownTextBox_TempAlarmThreshold.LostFocus -= value3;
				_myNumericUpDownTextBox_TempAlarmThreshold.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_TempAlarmThreshold = value;
			if (_myNumericUpDownTextBox_TempAlarmThreshold != null)
			{
				_myNumericUpDownTextBox_TempAlarmThreshold.KeyDown += value2;
				_myNumericUpDownTextBox_TempAlarmThreshold.LostFocus += value3;
				_myNumericUpDownTextBox_TempAlarmThreshold.KeyPress += value4;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_TempAlarmThreshold
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_TempAlarmThreshold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_TempAlarmThreshold != null)
			{
				_myNumericUpDown_TempAlarmThreshold.MouseUp -= value2;
				_myNumericUpDown_TempAlarmThreshold.MouseLeave -= value3;
				_myNumericUpDown_TempAlarmThreshold.MouseDown -= value4;
				_myNumericUpDown_TempAlarmThreshold.MouseMove -= value5;
			}
			_myNumericUpDown_TempAlarmThreshold = value;
			if (_myNumericUpDown_TempAlarmThreshold != null)
			{
				_myNumericUpDown_TempAlarmThreshold.MouseUp += value2;
				_myNumericUpDown_TempAlarmThreshold.MouseLeave += value3;
				_myNumericUpDown_TempAlarmThreshold.MouseDown += value4;
				_myNumericUpDown_TempAlarmThreshold.MouseMove += value5;
			}
		}
	}

	internal virtual Panel Panel17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel17 = value;
		}
	}

	internal virtual System.Windows.Forms.Label labelAlarmOFF
	{
		[DebuggerNonUserCode]
		get
		{
			return _labelAlarmOFF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_labelAlarmOFF = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_TempDelay
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_TempDelay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_TempDelay != null)
			{
				_myNumericUpDownTextBox_TempDelay.KeyDown -= value2;
				_myNumericUpDownTextBox_TempDelay.LostFocus -= value3;
				_myNumericUpDownTextBox_TempDelay.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_TempDelay = value;
			if (_myNumericUpDownTextBox_TempDelay != null)
			{
				_myNumericUpDownTextBox_TempDelay.KeyDown += value2;
				_myNumericUpDownTextBox_TempDelay.LostFocus += value3;
				_myNumericUpDownTextBox_TempDelay.KeyPress += value4;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_TempDelay
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_TempDelay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_TempDelay != null)
			{
				_myNumericUpDown_TempDelay.MouseUp -= value2;
				_myNumericUpDown_TempDelay.MouseLeave -= value3;
				_myNumericUpDown_TempDelay.MouseDown -= value4;
				_myNumericUpDown_TempDelay.MouseMove -= value5;
			}
			_myNumericUpDown_TempDelay = value;
			if (_myNumericUpDown_TempDelay != null)
			{
				_myNumericUpDown_TempDelay.MouseUp += value2;
				_myNumericUpDown_TempDelay.MouseLeave += value3;
				_myNumericUpDown_TempDelay.MouseDown += value4;
				_myNumericUpDown_TempDelay.MouseMove += value5;
			}
		}
	}

	internal virtual Panel Panel25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel25 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_FanAlarmThreshold
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_FanAlarmThreshold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_FanAlarmThreshold != null)
			{
				_myNumericUpDownTextBox_FanAlarmThreshold.KeyDown -= value2;
				_myNumericUpDownTextBox_FanAlarmThreshold.LostFocus -= value3;
				_myNumericUpDownTextBox_FanAlarmThreshold.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_FanAlarmThreshold = value;
			if (_myNumericUpDownTextBox_FanAlarmThreshold != null)
			{
				_myNumericUpDownTextBox_FanAlarmThreshold.KeyDown += value2;
				_myNumericUpDownTextBox_FanAlarmThreshold.LostFocus += value3;
				_myNumericUpDownTextBox_FanAlarmThreshold.KeyPress += value4;
			}
		}
	}

	internal virtual PictureBox myNumericUpDown_FanAlarmThreshold
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_FanAlarmThreshold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_FanAlarmThreshold != null)
			{
				_myNumericUpDown_FanAlarmThreshold.MouseUp -= value2;
				_myNumericUpDown_FanAlarmThreshold.MouseLeave -= value3;
				_myNumericUpDown_FanAlarmThreshold.MouseDown -= value4;
				_myNumericUpDown_FanAlarmThreshold.MouseMove -= value5;
			}
			_myNumericUpDown_FanAlarmThreshold = value;
			if (_myNumericUpDown_FanAlarmThreshold != null)
			{
				_myNumericUpDown_FanAlarmThreshold.MouseUp += value2;
				_myNumericUpDown_FanAlarmThreshold.MouseLeave += value3;
				_myNumericUpDown_FanAlarmThreshold.MouseDown += value4;
				_myNumericUpDown_FanAlarmThreshold.MouseMove += value5;
			}
		}
	}

	internal virtual GroupBox GroupBoxFan
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxFan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxFan = value;
		}
	}

	internal virtual Panel Panel41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel41 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual PictureBox PictureBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox3 = value;
		}
	}

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_TextBox3 != null)
			{
				_TextBox3.KeyDown -= value2;
				_TextBox3.LostFocus -= value3;
				_TextBox3.KeyPress -= value4;
			}
			_TextBox3 = value;
			if (_TextBox3 != null)
			{
				_TextBox3.KeyDown += value2;
				_TextBox3.LostFocus += value3;
				_TextBox3.KeyPress += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label_MinFanSpeed
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label_MinFanSpeed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label_MinFanSpeed = value;
		}
	}

	internal virtual Panel Panel39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel39 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_TextBox1 != null)
			{
				_TextBox1.KeyDown -= value2;
				_TextBox1.LostFocus -= value3;
				_TextBox1.KeyPress -= value4;
			}
			_TextBox1 = value;
			if (_TextBox1 != null)
			{
				_TextBox1.KeyDown += value2;
				_TextBox1.LostFocus += value3;
				_TextBox1.KeyPress += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label LabelFanRampSpeed
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelFanRampSpeed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelFanRampSpeed = value;
		}
	}

	internal virtual Panel Panel40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel40 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual PictureBox PictureBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox2 = value;
		}
	}

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_TextBox2 != null)
			{
				_TextBox2.KeyDown -= value2;
				_TextBox2.LostFocus -= value3;
				_TextBox2.KeyPress -= value4;
			}
			_TextBox2 = value;
			if (_TextBox2 != null)
			{
				_TextBox2.KeyDown += value2;
				_TextBox2.LostFocus += value3;
				_TextBox2.KeyPress += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label LabelMaxFanSpeed
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelMaxFanSpeed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelMaxFanSpeed = value;
		}
	}

	internal virtual Panel Panel29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel29 = value;
		}
	}

	internal virtual System.Windows.Forms.Label labelSetpoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _labelSetpoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_labelSetpoint = value;
		}
	}

	internal virtual PictureBox myNumericUpDown_Setpoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_Setpoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_Setpoint != null)
			{
				_myNumericUpDown_Setpoint.MouseUp -= value2;
				_myNumericUpDown_Setpoint.MouseLeave -= value3;
				_myNumericUpDown_Setpoint.MouseDown -= value4;
				_myNumericUpDown_Setpoint.MouseMove -= value5;
			}
			_myNumericUpDown_Setpoint = value;
			if (_myNumericUpDown_Setpoint != null)
			{
				_myNumericUpDown_Setpoint.MouseUp += value2;
				_myNumericUpDown_Setpoint.MouseLeave += value3;
				_myNumericUpDown_Setpoint.MouseDown += value4;
				_myNumericUpDown_Setpoint.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_Setpoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_Setpoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_Setpoint != null)
			{
				_myNumericUpDownTextBox_Setpoint.KeyDown -= value2;
				_myNumericUpDownTextBox_Setpoint.LostFocus -= value3;
				_myNumericUpDownTextBox_Setpoint.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_Setpoint = value;
			if (_myNumericUpDownTextBox_Setpoint != null)
			{
				_myNumericUpDownTextBox_Setpoint.KeyDown += value2;
				_myNumericUpDownTextBox_Setpoint.LostFocus += value3;
				_myNumericUpDownTextBox_Setpoint.KeyPress += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Panel Panel31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel31 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual PictureBox myNumericUpDown_SensorInput
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDown_SensorInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = button_NumericUpDown_MouseUp;
			EventHandler value3 = button_NumericUpDown_MouseLeave;
			MouseEventHandler value4 = button_NumericUpDown_MouseDown;
			MouseEventHandler value5 = button_NumericUpDown_MouseMove;
			if (_myNumericUpDown_SensorInput != null)
			{
				_myNumericUpDown_SensorInput.MouseUp -= value2;
				_myNumericUpDown_SensorInput.MouseLeave -= value3;
				_myNumericUpDown_SensorInput.MouseDown -= value4;
				_myNumericUpDown_SensorInput.MouseMove -= value5;
			}
			_myNumericUpDown_SensorInput = value;
			if (_myNumericUpDown_SensorInput != null)
			{
				_myNumericUpDown_SensorInput.MouseUp += value2;
				_myNumericUpDown_SensorInput.MouseLeave += value3;
				_myNumericUpDown_SensorInput.MouseDown += value4;
				_myNumericUpDown_SensorInput.MouseMove += value5;
			}
		}
	}

	internal virtual TextBox myNumericUpDownTextBox_SensorInput
	{
		[DebuggerNonUserCode]
		get
		{
			return _myNumericUpDownTextBox_SensorInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = KeyDown_NumericTextBox;
			EventHandler value3 = TextBoxSettings_FocusLoss;
			KeyPressEventHandler value4 = KeyPressValidade_NumericTextBox;
			if (_myNumericUpDownTextBox_SensorInput != null)
			{
				_myNumericUpDownTextBox_SensorInput.KeyDown -= value2;
				_myNumericUpDownTextBox_SensorInput.LostFocus -= value3;
				_myNumericUpDownTextBox_SensorInput.KeyPress -= value4;
			}
			_myNumericUpDownTextBox_SensorInput = value;
			if (_myNumericUpDownTextBox_SensorInput != null)
			{
				_myNumericUpDownTextBox_SensorInput.KeyDown += value2;
				_myNumericUpDownTextBox_SensorInput.LostFocus += value3;
				_myNumericUpDownTextBox_SensorInput.KeyPress += value4;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Panel Panel18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel18 = value;
		}
	}

	internal virtual Panel Panel23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel23 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual PictureBox subMenuButton_Reset
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_Reset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Buttons_MouseLeave;
			MouseEventHandler value3 = Buttons_MouseDown;
			EventHandler value4 = Buttons_MouseEnter;
			MouseEventHandler value5 = subMenuButtons_MouseClick;
			MouseEventHandler value6 = Buttons_MouseUp;
			if (_subMenuButton_Reset != null)
			{
				_subMenuButton_Reset.MouseLeave -= value2;
				_subMenuButton_Reset.MouseDown -= value3;
				_subMenuButton_Reset.MouseEnter -= value4;
				_subMenuButton_Reset.MouseClick -= value5;
				_subMenuButton_Reset.MouseUp -= value6;
			}
			_subMenuButton_Reset = value;
			if (_subMenuButton_Reset != null)
			{
				_subMenuButton_Reset.MouseLeave += value2;
				_subMenuButton_Reset.MouseDown += value3;
				_subMenuButton_Reset.MouseEnter += value4;
				_subMenuButton_Reset.MouseClick += value5;
				_subMenuButton_Reset.MouseUp += value6;
			}
		}
	}

	internal virtual PictureBox subMenuButton_TempReset_RightCap
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_TempReset_RightCap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_subMenuButton_TempReset_RightCap = value;
		}
	}

	internal virtual PictureBox subMenuButton_TempReset_LeftCap
	{
		[DebuggerNonUserCode]
		get
		{
			return _subMenuButton_TempReset_LeftCap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_subMenuButton_TempReset_LeftCap = value;
		}
	}

	internal virtual PictureBox FanSoundIcon
	{
		[DebuggerNonUserCode]
		get
		{
			return _FanSoundIcon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FanSoundIcon = value;
		}
	}

	public frmMain()
	{
		base.MouseDown += frmMain_MouseDown;
		base.MouseMove += frmMain_MouseMove;
		base.MouseUp += frmMain_MouseUp;
		base.Load += frmMain_Load;
		base.FormClosing += frmMain_FormClosing;
		__ENCAddToList(this);
		objIniFile = new IniFile(Application.StartupPath + "\\CCIVSettings.ini");
		msgcountdown = 0;
		myLCLC = default(myLCLCSettings);
		myGraphics = default(mySkinGraphics);
		SystrayIcons = new NotifyIcon[2];
		ProgramIsClosing = false;
		FirmwareUpdate = false;
		pointIndex = 0;
		myShutDown = false;
		shutdowntime = 10;
		myMenu = new ContextMenu();
		itemMode = new MenuItem("Mode selection...");
		itemPerformance = new MenuItem("Extreme");
		itemSilent = new MenuItem("Silent");
		itemUser = new MenuItem("Custom");
		itemSkin = new MenuItem("Skin selection...");
		itemNight = new MenuItem("Night");
		itemOcean = new MenuItem("Ocean");
		itemLine = new MenuItem("-");
		itemSystemInfo = new MenuItem("System Info...");
		itemAbout = new MenuItem("About...");
		itemHelp = new MenuItem("Help...");
		itemLine2 = new MenuItem("-");
		itemOpen = new MenuItem("Open Control Panel");
		itemRestore = new MenuItem("Restore factory default");
		itemUpdate = new MenuItem("Updates SW/FW...");
		itemLine3 = new MenuItem("-");
		itemExit = new MenuItem("Exit");
		random = new Random();
		SettingsChanged = true;
		TempGaugeCollection = new Collection();
		FanGaugeCollection = new Collection();
		MenuButtonCollection = new Collection();
		TempButtonCollection = new Collection();
		FanButtonCollection = new Collection();
		isMouseDown = false;
		nonNumberEntered = false;
		_0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init = new StaticLocalInitFlag();
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		Dundas.Gauges.WinControl.CircularGauge circularGauge = new Dundas.Gauges.WinControl.CircularGauge();
		Dundas.Gauges.WinControl.CircularPointer circularPointer = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularPointer circularPointer2 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularPointer circularPointer3 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularPointer circularPointer4 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularRange circularRange = new Dundas.Gauges.WinControl.CircularRange();
		Dundas.Gauges.WinControl.CircularScale circularScale = new Dundas.Gauges.WinControl.CircularScale();
		Dundas.Gauges.WinControl.GaugeLabel gaugeLabel = new Dundas.Gauges.WinControl.GaugeLabel();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator2 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator3 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator4 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator5 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.StateIndicator stateIndicator = new Dundas.Gauges.WinControl.StateIndicator();
		Dundas.Gauges.WinControl.State state = new Dundas.Gauges.WinControl.State();
		Dundas.Gauges.WinControl.State state2 = new Dundas.Gauges.WinControl.State();
		Dundas.Gauges.WinControl.InputValue inputValue = new Dundas.Gauges.WinControl.InputValue();
		Dundas.Gauges.WinControl.CalculatedValueMax calculatedValueMax = new Dundas.Gauges.WinControl.CalculatedValueMax();
		Dundas.Gauges.WinControl.CalculatedValueMin calculatedValueMin = new Dundas.Gauges.WinControl.CalculatedValueMin();
		Dundas.Gauges.WinControl.CalculatedValueRateOfChange calculatedValueRateOfChange = new Dundas.Gauges.WinControl.CalculatedValueRateOfChange();
		Dundas.Gauges.WinControl.CalculatedValueAverage calculatedValueAverage = new Dundas.Gauges.WinControl.CalculatedValueAverage();
		Dundas.Gauges.WinControl.CircularGauge circularGauge2 = new Dundas.Gauges.WinControl.CircularGauge();
		Dundas.Gauges.WinControl.CircularPointer circularPointer5 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularPointer circularPointer6 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularPointer circularPointer7 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularPointer circularPointer8 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularRange circularRange2 = new Dundas.Gauges.WinControl.CircularRange();
		Dundas.Gauges.WinControl.CircularScale circularScale2 = new Dundas.Gauges.WinControl.CircularScale();
		Dundas.Gauges.WinControl.GaugeLabel gaugeLabel2 = new Dundas.Gauges.WinControl.GaugeLabel();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator6 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator7 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator8 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator9 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator10 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.StateIndicator stateIndicator2 = new Dundas.Gauges.WinControl.StateIndicator();
		Dundas.Gauges.WinControl.State state3 = new Dundas.Gauges.WinControl.State();
		Dundas.Gauges.WinControl.State state4 = new Dundas.Gauges.WinControl.State();
		Dundas.Gauges.WinControl.InputValue inputValue2 = new Dundas.Gauges.WinControl.InputValue();
		Dundas.Gauges.WinControl.CalculatedValueMax calculatedValueMax2 = new Dundas.Gauges.WinControl.CalculatedValueMax();
		Dundas.Gauges.WinControl.CalculatedValueMin calculatedValueMin2 = new Dundas.Gauges.WinControl.CalculatedValueMin();
		Dundas.Gauges.WinControl.CalculatedValueRateOfChange calculatedValueRateOfChange2 = new Dundas.Gauges.WinControl.CalculatedValueRateOfChange();
		Dundas.Gauges.WinControl.CalculatedValueAverage calculatedValueAverage2 = new Dundas.Gauges.WinControl.CalculatedValueAverage();
		Dundas.Gauges.WinControl.LinearGauge linearGauge = new Dundas.Gauges.WinControl.LinearGauge();
		Dundas.Gauges.WinControl.LinearRange linearRange = new Dundas.Gauges.WinControl.LinearRange();
		Dundas.Gauges.WinControl.LinearRange linearRange2 = new Dundas.Gauges.WinControl.LinearRange();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator11 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator12 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator13 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator14 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator15 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.InputValue inputValue3 = new Dundas.Gauges.WinControl.InputValue();
		Dundas.Gauges.WinControl.CalculatedValueAverage calculatedValueAverage3 = new Dundas.Gauges.WinControl.CalculatedValueAverage();
		Dundas.Gauges.WinControl.CalculatedValueMin calculatedValueMin3 = new Dundas.Gauges.WinControl.CalculatedValueMin();
		Dundas.Gauges.WinControl.CalculatedValueMax calculatedValueMax3 = new Dundas.Gauges.WinControl.CalculatedValueMax();
		Dundas.Gauges.WinControl.LinearGauge linearGauge2 = new Dundas.Gauges.WinControl.LinearGauge();
		Dundas.Gauges.WinControl.LinearRange linearRange3 = new Dundas.Gauges.WinControl.LinearRange();
		Dundas.Gauges.WinControl.LinearRange linearRange4 = new Dundas.Gauges.WinControl.LinearRange();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator16 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator17 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator18 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator19 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.NumericIndicator numericIndicator20 = new Dundas.Gauges.WinControl.NumericIndicator();
		Dundas.Gauges.WinControl.InputValue inputValue4 = new Dundas.Gauges.WinControl.InputValue();
		Dundas.Gauges.WinControl.CalculatedValueAverage calculatedValueAverage4 = new Dundas.Gauges.WinControl.CalculatedValueAverage();
		Dundas.Gauges.WinControl.CalculatedValueMin calculatedValueMin4 = new Dundas.Gauges.WinControl.CalculatedValueMin();
		Dundas.Gauges.WinControl.CalculatedValueMax calculatedValueMax4 = new Dundas.Gauges.WinControl.CalculatedValueMax();
		Dundas.Gauges.WinControl.CalculatedValueLinear calculatedValueLinear = new Dundas.Gauges.WinControl.CalculatedValueLinear();
		Dundas.Charting.WinControl.ChartArea chartArea = new Dundas.Charting.WinControl.ChartArea();
		Dundas.Charting.WinControl.Legend legend = new Dundas.Charting.WinControl.Legend();
		Dundas.Charting.WinControl.Series series = new Dundas.Charting.WinControl.Series();
		Dundas.Charting.WinControl.Title title = new Dundas.Charting.WinControl.Title();
		Dundas.Charting.WinControl.ChartArea chartArea2 = new Dundas.Charting.WinControl.ChartArea();
		Dundas.Charting.WinControl.Legend legend2 = new Dundas.Charting.WinControl.Legend();
		Dundas.Charting.WinControl.Series series2 = new Dundas.Charting.WinControl.Series();
		Dundas.Charting.WinControl.Title title2 = new Dundas.Charting.WinControl.Title();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LCLC_Functionality.frmMain));
		Dundas.Gauges.WinControl.LinearGauge linearGauge3 = new Dundas.Gauges.WinControl.LinearGauge();
		Dundas.Gauges.WinControl.LinearPointer linearPointer = new Dundas.Gauges.WinControl.LinearPointer();
		Dundas.Gauges.WinControl.LinearScale linearScale = new Dundas.Gauges.WinControl.LinearScale();
		Dundas.Gauges.WinControl.InputValue inputValue5 = new Dundas.Gauges.WinControl.InputValue();
		Dundas.Gauges.WinControl.CircularGauge circularGauge3 = new Dundas.Gauges.WinControl.CircularGauge();
		Dundas.Gauges.WinControl.Knob knob = new Dundas.Gauges.WinControl.Knob();
		Dundas.Gauges.WinControl.CircularPointer circularPointer9 = new Dundas.Gauges.WinControl.CircularPointer();
		Dundas.Gauges.WinControl.CircularRange circularRange3 = new Dundas.Gauges.WinControl.CircularRange();
		Dundas.Gauges.WinControl.CircularScale circularScale3 = new Dundas.Gauges.WinControl.CircularScale();
		Dundas.Gauges.WinControl.GaugeLabel gaugeLabel3 = new Dundas.Gauges.WinControl.GaugeLabel();
		Dundas.Gauges.WinControl.GaugeLabel gaugeLabel4 = new Dundas.Gauges.WinControl.GaugeLabel();
		Dundas.Gauges.WinControl.GaugeLabel gaugeLabel5 = new Dundas.Gauges.WinControl.GaugeLabel();
		Dundas.Gauges.WinControl.InputValue inputValue6 = new Dundas.Gauges.WinControl.InputValue();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.PanelFanRPM = new System.Windows.Forms.Panel();
		this.FanGauge2 = new Dundas.Gauges.WinControl.GaugeContainer();
		this.FanGauge1 = new Dundas.Gauges.WinControl.GaugeContainer();
		this.PanelTemperature = new System.Windows.Forms.Panel();
		this.FanSoundIcon = new System.Windows.Forms.PictureBox();
		this.TempGauge2 = new Dundas.Gauges.WinControl.GaugeContainer();
		this.TempGauge1 = new Dundas.Gauges.WinControl.GaugeContainer();
		this.PanelGraphs = new System.Windows.Forms.Panel();
		this.FanChart = new Dundas.Charting.WinControl.Chart();
		this.TempChart = new Dundas.Charting.WinControl.Chart();
		this.PanelSettings = new System.Windows.Forms.Panel();
		this.MySkinPopupLabel = new System.Windows.Forms.Label();
		this.SkinSelectBox = new System.Windows.Forms.ComboBox();
		this.Panel38 = new System.Windows.Forms.Panel();
		this.Panel37 = new System.Windows.Forms.Panel();
		this.PictureBox_LEDColor = new System.Windows.Forms.PictureBox();
		this.Panel36 = new System.Windows.Forms.Panel();
		this.Panel35 = new System.Windows.Forms.Panel();
		this.Panel34 = new System.Windows.Forms.Panel();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.myNumericUpDown_ColorG = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_ColorG = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_ColorB = new System.Windows.Forms.PictureBox();
		this.myNumericUpDown_ColorR = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_ColorR = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_ColorB = new System.Windows.Forms.TextBox();
		this.Panel16 = new System.Windows.Forms.Panel();
		this.Panel12 = new System.Windows.Forms.Panel();
		this.Panel13 = new System.Windows.Forms.Panel();
		this.Panel14 = new System.Windows.Forms.Panel();
		this.Panel15 = new System.Windows.Forms.Panel();
		this.Panel11 = new System.Windows.Forms.Panel();
		this.Panel10 = new System.Windows.Forms.Panel();
		this.Panel22 = new System.Windows.Forms.Panel();
		this.Label6 = new System.Windows.Forms.Label();
		this.myNumericUpDown_Statistics = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_Statistics = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.myCheckBoxLabel_Minimized = new System.Windows.Forms.Label();
		this.myCheckBox_Minimized = new System.Windows.Forms.PictureBox();
		this.Panel9 = new System.Windows.Forms.Panel();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.Panel7 = new System.Windows.Forms.Panel();
		this.myCheckBoxLabel_EnableLED = new System.Windows.Forms.Label();
		this.myCheckBox_EnableLED = new System.Windows.Forms.PictureBox();
		this.Panel6 = new System.Windows.Forms.Panel();
		this.Label30 = new System.Windows.Forms.Label();
		this.myNumericUpDown_LogInterval = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_LogInterval = new System.Windows.Forms.TextBox();
		this.myCheckBoxLabel_EnableLog = new System.Windows.Forms.Label();
		this.myCheckBox_EnableLog = new System.Windows.Forms.PictureBox();
		this.Panel8 = new System.Windows.Forms.Panel();
		this.myCheckBoxLabel_Startup = new System.Windows.Forms.Label();
		this.myCheckBox_Startup = new System.Windows.Forms.PictureBox();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.myCheckBoxLabel_Fahrenheit = new System.Windows.Forms.Label();
		this.myCheckBox_Fahrenheit = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_EnableLEDNotify = new System.Windows.Forms.Label();
		this.myCheckBox_EnableLEDNotify = new System.Windows.Forms.PictureBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.myNumericUpDown_LCDContrast = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_LCDContrast = new System.Windows.Forms.TextBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.myNumericUpDown_LCDBacklight = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_LCDBacklight = new System.Windows.Forms.TextBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.myTextBox_LCDUser2 = new System.Windows.Forms.TextBox();
		this.myTextBox_LCDUser = new System.Windows.Forms.TextBox();
		this.myCheckBox_LCDUser = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDF2 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDF2 = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDF4 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDF4 = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDF3 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDF3 = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDF1 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDF1 = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDT2 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDT2 = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDT4 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDT4 = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDT3 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDT3 = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_EnableLCD = new System.Windows.Forms.Label();
		this.myCheckBox_EnableLCD = new System.Windows.Forms.PictureBox();
		this.myCheckBoxLabel_LCDT1 = new System.Windows.Forms.Label();
		this.myCheckBox_LCDT1 = new System.Windows.Forms.PictureBox();
		this.menuButton_capL = new System.Windows.Forms.PictureBox();
		this.menuButton_temperature = new System.Windows.Forms.PictureBox();
		this.menuButton_fanrpm = new System.Windows.Forms.PictureBox();
		this.menuButton_graphs = new System.Windows.Forms.PictureBox();
		this.menuButton_settings = new System.Windows.Forms.PictureBox();
		this.menuButton_capR = new System.Windows.Forms.PictureBox();
		this.minimizeButton = new System.Windows.Forms.PictureBox();
		this.closeButton = new System.Windows.Forms.PictureBox();
		this.minimizeButton_capL = new System.Windows.Forms.PictureBox();
		this.closeButton_capR = new System.Windows.Forms.PictureBox();
		this.menuButton_temperaturesettings = new System.Windows.Forms.PictureBox();
		this.menuButton_fansettings = new System.Windows.Forms.PictureBox();
		this.PanelTemperatureSettings = new System.Windows.Forms.Panel();
		this.SysInfoButton_MB = new System.Windows.Forms.PictureBox();
		this.SysInfoButton_BIOS = new System.Windows.Forms.PictureBox();
		this.SysInfoButton_CPU = new System.Windows.Forms.PictureBox();
		this.InfoBoxmain = new System.Windows.Forms.ListBox();
		this.SysInfoVGA_capR = new System.Windows.Forms.PictureBox();
		this.SysInfoButton_VGA = new System.Windows.Forms.PictureBox();
		this.SysInfoCPU_capL = new System.Windows.Forms.PictureBox();
		this.SysInfoVGA_capL = new System.Windows.Forms.PictureBox();
		this.SysInfoCPU_capR = new System.Windows.Forms.PictureBox();
		this.SysInfoBIOS_capL = new System.Windows.Forms.PictureBox();
		this.SysInfoSC_capR = new System.Windows.Forms.PictureBox();
		this.SysInfoBIOS_capR = new System.Windows.Forms.PictureBox();
		this.SysInfoButton_SC = new System.Windows.Forms.PictureBox();
		this.SysInfoMB_capL = new System.Windows.Forms.PictureBox();
		this.SysInfoSC_capL = new System.Windows.Forms.PictureBox();
		this.SysInfoMB_capR = new System.Windows.Forms.PictureBox();
		this.SysInfoOS_capL = new System.Windows.Forms.PictureBox();
		this.SysInfoOS_capR = new System.Windows.Forms.PictureBox();
		this.SysInfoButton_OS = new System.Windows.Forms.PictureBox();
		this.PanelFWUpdate = new System.Windows.Forms.Panel();
		this.Label25 = new System.Windows.Forms.Label();
		this.Button_FW_LeftCap = new System.Windows.Forms.PictureBox();
		this.Button_FW_RightCap = new System.Windows.Forms.PictureBox();
		this.Button_FW_SetMode = new System.Windows.Forms.PictureBox();
		this.Panel20 = new System.Windows.Forms.Panel();
		this.Label5 = new System.Windows.Forms.Label();
		this.myNumericUpDown_TempStatistics = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_TempStatistics = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.subMenuButton_T2 = new System.Windows.Forms.PictureBox();
		this.subMenuButton_T1 = new System.Windows.Forms.PictureBox();
		this.subMenuButton_TCapR = new System.Windows.Forms.PictureBox();
		this.subMenuButton_TCapL = new System.Windows.Forms.PictureBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.myCheckBox_DisplayInTaskbar = new System.Windows.Forms.PictureBox();
		this.TextBox_TempName = new System.Windows.Forms.TextBox();
		this.subMenuButton_F2 = new System.Windows.Forms.PictureBox();
		this.subMenuButton_F1 = new System.Windows.Forms.PictureBox();
		this.subMenuButton_FCapR = new System.Windows.Forms.PictureBox();
		this.subMenuButton_FCapL = new System.Windows.Forms.PictureBox();
		this.TextBox_FanName = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.myCheckBox_FanOFF = new System.Windows.Forms.PictureBox();
		this.Slider_FanSpeed = new Dundas.Gauges.WinControl.GaugeContainer();
		this.ModeKnob = new Dundas.Gauges.WinControl.GaugeContainer();
		this.helpButton = new System.Windows.Forms.PictureBox();
		this.Timer_LogEntry = new System.Windows.Forms.Timer(this.components);
		this.OpenFileDialog = new System.Windows.Forms.OpenFileDialog();
		this.Timer_Display = new System.Windows.Forms.Timer(this.components);
		this.TimerButton = new System.Windows.Forms.Timer(this.components);
		this.Label11 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_I = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_I = new System.Windows.Forms.PictureBox();
		this.Panel27 = new System.Windows.Forms.Panel();
		this.Label12 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_P = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_P = new System.Windows.Forms.PictureBox();
		this.Panel26 = new System.Windows.Forms.Panel();
		this.Label13 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_D = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_D = new System.Windows.Forms.PictureBox();
		this.Panel28 = new System.Windows.Forms.Panel();
		this.DemoText = new System.Windows.Forms.Label();
		this.LabelExtreme = new System.Windows.Forms.Label();
		this.LabelSilent = new System.Windows.Forms.Label();
		this.LabelUser = new System.Windows.Forms.Label();
		this.PanelFanSettings = new System.Windows.Forms.Panel();
		this.GroupBoxNotification = new System.Windows.Forms.GroupBox();
		this.Panel24 = new System.Windows.Forms.Panel();
		this.Panel30 = new System.Windows.Forms.Panel();
		this.Label_Notifications = new System.Windows.Forms.Label();
		this.Panel32 = new System.Windows.Forms.Panel();
		this.Label19 = new System.Windows.Forms.Label();
		this.myCheckBox_FanAlarmEnabled = new System.Windows.Forms.PictureBox();
		this.Panel21 = new System.Windows.Forms.Panel();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_FanAlarmHysteresis = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_FanAlarmHysteresis = new System.Windows.Forms.PictureBox();
		this.Panel33 = new System.Windows.Forms.Panel();
		this.Label20 = new System.Windows.Forms.Label();
		this.myCheckBox_TempAlarmEnabled = new System.Windows.Forms.PictureBox();
		this.Panel19 = new System.Windows.Forms.Panel();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.labelAlarmON = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_TempAlarmThreshold = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_TempAlarmThreshold = new System.Windows.Forms.PictureBox();
		this.Panel17 = new System.Windows.Forms.Panel();
		this.labelAlarmOFF = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_TempDelay = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_TempDelay = new System.Windows.Forms.PictureBox();
		this.Panel25 = new System.Windows.Forms.Panel();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.myNumericUpDownTextBox_FanAlarmThreshold = new System.Windows.Forms.TextBox();
		this.myNumericUpDown_FanAlarmThreshold = new System.Windows.Forms.PictureBox();
		this.GroupBoxFan = new System.Windows.Forms.GroupBox();
		this.Panel41 = new System.Windows.Forms.Panel();
		this.Label35 = new System.Windows.Forms.Label();
		this.PictureBox3 = new System.Windows.Forms.PictureBox();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.Label_MinFanSpeed = new System.Windows.Forms.Label();
		this.Panel39 = new System.Windows.Forms.Panel();
		this.Label9 = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.LabelFanRampSpeed = new System.Windows.Forms.Label();
		this.Panel40 = new System.Windows.Forms.Panel();
		this.Label27 = new System.Windows.Forms.Label();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.LabelMaxFanSpeed = new System.Windows.Forms.Label();
		this.Panel29 = new System.Windows.Forms.Panel();
		this.labelSetpoint = new System.Windows.Forms.Label();
		this.myNumericUpDown_Setpoint = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_Setpoint = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.Panel31 = new System.Windows.Forms.Panel();
		this.Label26 = new System.Windows.Forms.Label();
		this.myNumericUpDown_SensorInput = new System.Windows.Forms.PictureBox();
		this.myNumericUpDownTextBox_SensorInput = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Panel18 = new System.Windows.Forms.Panel();
		this.Panel23 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.subMenuButton_Reset = new System.Windows.Forms.PictureBox();
		this.subMenuButton_TempReset_RightCap = new System.Windows.Forms.PictureBox();
		this.subMenuButton_TempReset_LeftCap = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.FanGauge2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.FanGauge1).BeginInit();
		this.PanelTemperature.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.FanSoundIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.TempGauge2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.TempGauge1).BeginInit();
		this.PanelGraphs.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.FanChart).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.TempChart).BeginInit();
		this.PanelSettings.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox_LEDColor).BeginInit();
		this.Panel34.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_ColorG).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_ColorB).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_ColorR).BeginInit();
		this.Panel22.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_Statistics).BeginInit();
		this.Panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_Minimized).BeginInit();
		this.Panel7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLED).BeginInit();
		this.Panel6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_LogInterval).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLog).BeginInit();
		this.Panel8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_Startup).BeginInit();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_Fahrenheit).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLEDNotify).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_LCDContrast).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_LCDBacklight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDUser).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLCD).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_temperature).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_fanrpm).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_graphs).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_settings).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.minimizeButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.closeButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.minimizeButton_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.closeButton_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_temperaturesettings).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_fansettings).BeginInit();
		this.PanelTemperatureSettings.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_MB).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_BIOS).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_CPU).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoVGA_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_VGA).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoCPU_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoVGA_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoCPU_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoBIOS_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoSC_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoBIOS_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_SC).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoMB_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoSC_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoMB_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoOS_capL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoOS_capR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_OS).BeginInit();
		this.PanelFWUpdate.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Button_FW_LeftCap).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Button_FW_RightCap).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Button_FW_SetMode).BeginInit();
		this.Panel20.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_TempStatistics).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_T2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_T1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TCapR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TCapL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_DisplayInTaskbar).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_F2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_F1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_FCapR).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_FCapL).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_FanOFF).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Slider_FanSpeed).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ModeKnob).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.helpButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_I).BeginInit();
		this.Panel27.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_P).BeginInit();
		this.Panel26.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_D).BeginInit();
		this.Panel28.SuspendLayout();
		this.PanelFanSettings.SuspendLayout();
		this.GroupBoxNotification.SuspendLayout();
		this.Panel24.SuspendLayout();
		this.Panel32.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_FanAlarmEnabled).BeginInit();
		this.Panel21.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_FanAlarmHysteresis).BeginInit();
		this.Panel33.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_TempAlarmEnabled).BeginInit();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_TempAlarmThreshold).BeginInit();
		this.Panel17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_TempDelay).BeginInit();
		this.Panel25.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_FanAlarmThreshold).BeginInit();
		this.GroupBoxFan.SuspendLayout();
		this.Panel41.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox3).BeginInit();
		this.Panel39.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.Panel40.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		this.Panel29.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_Setpoint).BeginInit();
		this.Panel31.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_SensorInput).BeginInit();
		this.Panel18.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_Reset).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TempReset_RightCap).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TempReset_LeftCap).BeginInit();
		this.SuspendLayout();
		this.PanelFanRPM.BackColor = System.Drawing.Color.DimGray;
		System.Windows.Forms.Panel panelFanRPM = this.PanelFanRPM;
		System.Drawing.Point location = new System.Drawing.Point(510, 218);
		panelFanRPM.Location = location;
		this.PanelFanRPM.Name = "PanelFanRPM";
		System.Windows.Forms.Panel panelFanRPM2 = this.PanelFanRPM;
		System.Drawing.Size size = new System.Drawing.Size(272, 151);
		panelFanRPM2.Size = size;
		this.PanelFanRPM.TabIndex = 6;
		this.FanGauge2.AutoLayout = false;
		this.FanGauge2.BackColor = System.Drawing.Color.Transparent;
		this.FanGauge2.BackFrame.BackColor = System.Drawing.Color.Empty;
		this.FanGauge2.BackFrame.BackGradientEndColor = System.Drawing.Color.Empty;
		this.FanGauge2.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.FanGauge2.BackFrame.BorderColor = System.Drawing.Color.FromArgb(48, 48, 48);
		this.FanGauge2.BackFrame.BorderWidth = 2;
		this.FanGauge2.BackFrame.FrameColor = System.Drawing.Color.Empty;
		this.FanGauge2.BackFrame.FrameGradientEndColor = System.Drawing.Color.Empty;
		this.FanGauge2.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.FanGauge2.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.RoundedRectangular;
		this.FanGauge2.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.Edged;
		this.FanGauge2.BackFrame.FrameWidth = 0f;
		circularGauge.BackFrame.BackColor = System.Drawing.Color.FromArgb(66, 66, 66);
		circularGauge.BackFrame.BackGradientEndColor = System.Drawing.Color.Black;
		circularGauge.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.TopBottom;
		circularGauge.BackFrame.BorderWidth = 2;
		circularGauge.BackFrame.FrameColor = System.Drawing.Color.FromArgb(66, 66, 66);
		circularGauge.BackFrame.FrameGradientEndColor = System.Drawing.Color.Black;
		circularGauge.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.TopBottom;
		circularGauge.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.Circular;
		circularGauge.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.Edged;
		circularGauge.BackFrame.FrameWidth = 6f;
		circularGauge.Location.X = 35f;
		circularGauge.Location.Y = 18f;
		circularGauge.Name = "Default";
		circularGauge.PivotPoint.X = 50f;
		circularGauge.PivotPoint.Y = 50f;
		circularPointer.CapReflection = true;
		circularPointer.CapWidth = 30f;
		circularPointer.Name = "Default";
		circularPointer.ValueSource = "Default";
		circularPointer.Width = 8f;
		circularPointer2.BarStart = Dundas.Gauges.WinControl.BarStart.Zero;
		circularPointer2.MarkerLength = 15f;
		circularPointer2.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Wedge;
		circularPointer2.Name = "Min";
		circularPointer2.Type = Dundas.Gauges.WinControl.CircularPointerType.Marker;
		circularPointer2.ValueSource = "Default.Min";
		circularPointer2.Width = 8f;
		circularPointer3.MarkerLength = 15f;
		circularPointer3.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Wedge;
		circularPointer3.Name = "Max";
		circularPointer3.Type = Dundas.Gauges.WinControl.CircularPointerType.Marker;
		circularPointer3.ValueSource = "Default.Max";
		circularPointer3.Width = 8f;
		circularPointer4.MarkerLength = 15f;
		circularPointer4.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Wedge;
		circularPointer4.Name = "Average";
		circularPointer4.Type = Dundas.Gauges.WinControl.CircularPointerType.Marker;
		circularPointer4.ValueSource = "Default.Average";
		circularPointer4.Width = 8f;
		circularGauge.Pointers.Add(circularPointer);
		circularGauge.Pointers.Add(circularPointer2);
		circularGauge.Pointers.Add(circularPointer3);
		circularGauge.Pointers.Add(circularPointer4);
		circularRange.BorderWidth = 0;
		circularRange.DistanceFromScale = 5f;
		circularRange.EndValue = 500.0;
		circularRange.EndWidth = 20f;
		circularRange.FillColor = System.Drawing.Color.Red;
		circularRange.FillGradientEndColor = System.Drawing.Color.FromArgb(0, 255, 0, 0);
		circularRange.Name = "Default";
		circularRange.Placement = Dundas.Gauges.WinControl.Placement.Cross;
		circularRange.StartValue = 0.0;
		circularRange.StartWidth = 20f;
		circularGauge.Ranges.Add(circularRange);
		circularScale.FillColor = System.Drawing.Color.White;
		circularScale.Interval = 500.0;
		circularScale.LabelStyle.DistanceFromScale = 5f;
		circularScale.LabelStyle.Font = new System.Drawing.Font("Arial", 20.25f, System.Drawing.FontStyle.Bold);
		circularScale.LabelStyle.RotateLabels = false;
		circularScale.LabelStyle.TextColor = System.Drawing.Color.White;
		circularScale.MajorTickMark.BorderWidth = 0;
		circularScale.MajorTickMark.Length = 15f;
		circularScale.MajorTickMark.Shape = Dundas.Gauges.WinControl.MarkerStyle.Triangle;
		circularScale.MajorTickMark.Width = 10f;
		circularScale.Maximum = 3000.0;
		circularScale.MinorTickMark.Length = 10f;
		circularScale.Name = "Default";
		circularScale.Radius = 40f;
		circularScale.StartAngle = 30f;
		circularScale.SweepAngle = 300f;
		circularScale.Width = 0f;
		circularGauge.Scales.Add(circularScale);
		circularGauge.Size.Height = 80f;
		circularGauge.Size.Width = 85f;
		this.FanGauge2.CircularGauges.Add(circularGauge);
		this.FanGauge2.InternalBackgroundPaint = false;
		gaugeLabel.BackColor = System.Drawing.Color.Empty;
		gaugeLabel.BackGradientEndColor = System.Drawing.Color.Empty;
		gaugeLabel.Font = new System.Drawing.Font("Arial", 9.75f);
		gaugeLabel.Location.X = 35f;
		gaugeLabel.Location.Y = 58f;
		gaugeLabel.Name = "RPM";
		gaugeLabel.Parent = "CircularGauges.Default";
		gaugeLabel.Size.Height = 14f;
		gaugeLabel.Size.Width = 30f;
		gaugeLabel.Text = "RPM";
		gaugeLabel.TextAlignment = System.Drawing.ContentAlignment.TopCenter;
		gaugeLabel.TextColor = System.Drawing.Color.White;
		this.FanGauge2.Labels.Add(gaugeLabel);
		Dundas.Gauges.WinControl.GaugeContainer fanGauge = this.FanGauge2;
		location = new System.Drawing.Point(234, 3);
		fanGauge.Location = location;
		this.FanGauge2.Name = "FanGauge2";
		numericIndicator.BackColor = System.Drawing.Color.Transparent;
		numericIndicator.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator.BorderColor = System.Drawing.Color.Empty;
		numericIndicator.BorderWidth = 0;
		numericIndicator.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator.Decimals = 0;
		numericIndicator.DigitColor = System.Drawing.Color.Orange;
		numericIndicator.Digits = 4;
		numericIndicator.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold);
		numericIndicator.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator.Location.X = 2f;
		numericIndicator.Location.Y = 66.99998f;
		numericIndicator.Name = "Current";
		numericIndicator.Parent = "";
		numericIndicator.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator.Size.Height = 35f;
		numericIndicator.Size.Width = 52f;
		numericIndicator.ValueSource = "Default";
		numericIndicator2.BackColor = System.Drawing.Color.Transparent;
		numericIndicator2.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator2.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator2.BorderColor = System.Drawing.Color.Empty;
		numericIndicator2.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator2.Decimals = 0;
		numericIndicator2.DigitColor = System.Drawing.Color.Orange;
		numericIndicator2.Digits = 4;
		numericIndicator2.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator2.Location.X = 2f;
		numericIndicator2.Location.Y = 20.74074f;
		numericIndicator2.Name = "Min";
		numericIndicator2.Parent = "";
		numericIndicator2.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator2.Size.Height = 20f;
		numericIndicator2.Size.Width = 52f;
		numericIndicator2.ValueSource = "Default.Min";
		numericIndicator3.BackColor = System.Drawing.Color.Transparent;
		numericIndicator3.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator3.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator3.BorderColor = System.Drawing.Color.Empty;
		numericIndicator3.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator3.Decimals = 0;
		numericIndicator3.DigitColor = System.Drawing.Color.Orange;
		numericIndicator3.Digits = 4;
		numericIndicator3.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator3.Location.X = 2f;
		numericIndicator3.Location.Y = 35f;
		numericIndicator3.Name = "Max";
		numericIndicator3.Parent = "";
		numericIndicator3.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator3.Size.Height = 20f;
		numericIndicator3.Size.Width = 52f;
		numericIndicator3.ValueSource = "Default.Max";
		numericIndicator4.BackColor = System.Drawing.Color.Empty;
		numericIndicator4.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator4.BorderColor = System.Drawing.Color.Empty;
		numericIndicator4.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator4.Decimals = 0;
		numericIndicator4.DigitColor = System.Drawing.Color.Orange;
		numericIndicator4.Digits = 4;
		numericIndicator4.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator4.Location.X = 2f;
		numericIndicator4.Location.Y = 50f;
		numericIndicator4.Name = "Average";
		numericIndicator4.Parent = "";
		numericIndicator4.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator4.Size.Height = 20f;
		numericIndicator4.Size.Width = 52f;
		numericIndicator4.ValueSource = "Default.Average";
		numericIndicator5.BackColor = System.Drawing.Color.Empty;
		numericIndicator5.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator5.BorderWidth = 0;
		numericIndicator5.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator5.DigitColor = System.Drawing.Color.Orange;
		numericIndicator5.Digits = 20;
		numericIndicator5.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator5.Location.X = 4.999999f;
		numericIndicator5.Location.Y = 4.999999f;
		numericIndicator5.Name = "Caption";
		numericIndicator5.Parent = "";
		numericIndicator5.SeparatorColor = System.Drawing.Color.Orange;
		numericIndicator5.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator5.Size.Height = 15f;
		numericIndicator5.Size.Width = 90f;
		this.FanGauge2.NumericIndicators.Add(numericIndicator);
		this.FanGauge2.NumericIndicators.Add(numericIndicator2);
		this.FanGauge2.NumericIndicators.Add(numericIndicator3);
		this.FanGauge2.NumericIndicators.Add(numericIndicator4);
		this.FanGauge2.NumericIndicators.Add(numericIndicator5);
		Dundas.Gauges.WinControl.GaugeContainer fanGauge2 = this.FanGauge2;
		size = new System.Drawing.Size(225, 120);
		fanGauge2.Size = size;
		stateIndicator.FillColor = System.Drawing.Color.Empty;
		stateIndicator.FillGradientEndColor = System.Drawing.Color.Empty;
		stateIndicator.Location.X = 45f;
		stateIndicator.Location.Y = 75f;
		stateIndicator.Name = "StateIndicator1";
		stateIndicator.Parent = "CircularGauges.Default";
		stateIndicator.Size.Height = 10f;
		stateIndicator.Size.Width = 10f;
		state.EndValue = 800.0;
		state.FillGradientEndColor = System.Drawing.Color.Red;
		state.Name = "State1";
		state.StartValue = 0.0;
		state2.EndValue = 1000.0;
		state2.FillColor = System.Drawing.Color.Yellow;
		state2.FillGradientEndColor = System.Drawing.Color.LightGoldenrodYellow;
		state2.Name = "State2";
		state2.StartValue = 801.0;
		stateIndicator.States.Add(state);
		stateIndicator.States.Add(state2);
		stateIndicator.ValueSource = "Default";
		stateIndicator.Visible = false;
		this.FanGauge2.StateIndicators.Add(stateIndicator);
		this.FanGauge2.TabIndex = 13;
		calculatedValueMax.BaseValueName = "Default";
		calculatedValueMax.Name = "Max";
		calculatedValueMax.Period = 1L;
		calculatedValueMin.BaseValueName = "Default";
		calculatedValueMin.Name = "Min";
		calculatedValueMin.Period = 1L;
		calculatedValueRateOfChange.BaseValueName = "Default";
		calculatedValueRateOfChange.Name = "RateOfChange";
		calculatedValueRateOfChange.RateOfChangePeriod = 1.0;
		calculatedValueAverage.BaseValueName = "Default";
		calculatedValueAverage.Name = "Average";
		inputValue.CalculatedValues.Add(calculatedValueMax);
		inputValue.CalculatedValues.Add(calculatedValueMin);
		inputValue.CalculatedValues.Add(calculatedValueRateOfChange);
		inputValue.CalculatedValues.Add(calculatedValueAverage);
		inputValue.HistoryDepth = 1000L;
		inputValue.HistoryDepthType = Dundas.Gauges.WinControl.DurationType.Seconds;
		inputValue.Name = "Default";
		this.FanGauge2.Values.Add(inputValue);
		this.FanGauge1.AutoLayout = false;
		this.FanGauge1.BackColor = System.Drawing.Color.Transparent;
		this.FanGauge1.BackFrame.BackColor = System.Drawing.Color.Empty;
		this.FanGauge1.BackFrame.BackGradientEndColor = System.Drawing.Color.Empty;
		this.FanGauge1.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.FanGauge1.BackFrame.BorderColor = System.Drawing.Color.FromArgb(48, 48, 48);
		this.FanGauge1.BackFrame.BorderWidth = 2;
		this.FanGauge1.BackFrame.FrameColor = System.Drawing.Color.Empty;
		this.FanGauge1.BackFrame.FrameGradientEndColor = System.Drawing.Color.Empty;
		this.FanGauge1.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.FanGauge1.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.RoundedRectangular;
		this.FanGauge1.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.Edged;
		this.FanGauge1.BackFrame.FrameWidth = 0f;
		circularGauge2.BackFrame.BackColor = System.Drawing.Color.FromArgb(66, 66, 66);
		circularGauge2.BackFrame.BackGradientEndColor = System.Drawing.Color.Black;
		circularGauge2.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.TopBottom;
		circularGauge2.BackFrame.BorderWidth = 2;
		circularGauge2.BackFrame.FrameColor = System.Drawing.Color.FromArgb(66, 66, 66);
		circularGauge2.BackFrame.FrameGradientEndColor = System.Drawing.Color.Black;
		circularGauge2.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.TopBottom;
		circularGauge2.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.Circular;
		circularGauge2.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.Edged;
		circularGauge2.BackFrame.FrameWidth = 6f;
		circularGauge2.Location.X = 35f;
		circularGauge2.Location.Y = 18f;
		circularGauge2.Name = "Default";
		circularGauge2.PivotPoint.X = 50f;
		circularGauge2.PivotPoint.Y = 50f;
		circularPointer5.CapReflection = true;
		circularPointer5.CapWidth = 30f;
		circularPointer5.Name = "Default";
		circularPointer5.ValueSource = "Default";
		circularPointer5.Width = 8f;
		circularPointer6.BarStart = Dundas.Gauges.WinControl.BarStart.Zero;
		circularPointer6.MarkerLength = 15f;
		circularPointer6.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Wedge;
		circularPointer6.Name = "Min";
		circularPointer6.Type = Dundas.Gauges.WinControl.CircularPointerType.Marker;
		circularPointer6.ValueSource = "Default.Min";
		circularPointer6.Width = 8f;
		circularPointer7.MarkerLength = 15f;
		circularPointer7.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Wedge;
		circularPointer7.Name = "Max";
		circularPointer7.Type = Dundas.Gauges.WinControl.CircularPointerType.Marker;
		circularPointer7.ValueSource = "Default.Max";
		circularPointer7.Width = 8f;
		circularPointer8.MarkerLength = 15f;
		circularPointer8.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Wedge;
		circularPointer8.Name = "Average";
		circularPointer8.Type = Dundas.Gauges.WinControl.CircularPointerType.Marker;
		circularPointer8.ValueSource = "Default.Average";
		circularPointer8.Width = 8f;
		circularGauge2.Pointers.Add(circularPointer5);
		circularGauge2.Pointers.Add(circularPointer6);
		circularGauge2.Pointers.Add(circularPointer7);
		circularGauge2.Pointers.Add(circularPointer8);
		circularRange2.BorderWidth = 0;
		circularRange2.DistanceFromScale = 5f;
		circularRange2.EndValue = 500.0;
		circularRange2.EndWidth = 20f;
		circularRange2.FillColor = System.Drawing.Color.Red;
		circularRange2.FillGradientEndColor = System.Drawing.Color.FromArgb(0, 255, 0, 0);
		circularRange2.Name = "Default";
		circularRange2.Placement = Dundas.Gauges.WinControl.Placement.Cross;
		circularRange2.StartValue = 0.0;
		circularRange2.StartWidth = 20f;
		circularGauge2.Ranges.Add(circularRange2);
		circularScale2.FillColor = System.Drawing.Color.White;
		circularScale2.Interval = 500.0;
		circularScale2.LabelStyle.DistanceFromScale = 5f;
		circularScale2.LabelStyle.Font = new System.Drawing.Font("Arial", 20.25f, System.Drawing.FontStyle.Bold);
		circularScale2.LabelStyle.RotateLabels = false;
		circularScale2.LabelStyle.TextColor = System.Drawing.Color.White;
		circularScale2.MajorTickMark.BorderWidth = 0;
		circularScale2.MajorTickMark.Length = 15f;
		circularScale2.MajorTickMark.Shape = Dundas.Gauges.WinControl.MarkerStyle.Triangle;
		circularScale2.MajorTickMark.Width = 10f;
		circularScale2.Maximum = 3000.0;
		circularScale2.MinorTickMark.Length = 10f;
		circularScale2.Name = "Default";
		circularScale2.Radius = 40f;
		circularScale2.StartAngle = 30f;
		circularScale2.SweepAngle = 300f;
		circularScale2.Width = 0f;
		circularGauge2.Scales.Add(circularScale2);
		circularGauge2.Size.Height = 80f;
		circularGauge2.Size.Width = 85f;
		this.FanGauge1.CircularGauges.Add(circularGauge2);
		this.FanGauge1.InternalBackgroundPaint = false;
		gaugeLabel2.BackColor = System.Drawing.Color.Empty;
		gaugeLabel2.BackGradientEndColor = System.Drawing.Color.Empty;
		gaugeLabel2.Font = new System.Drawing.Font("Arial", 9.75f);
		gaugeLabel2.Location.X = 35f;
		gaugeLabel2.Location.Y = 58f;
		gaugeLabel2.Name = "RPM";
		gaugeLabel2.Parent = "CircularGauges.Default";
		gaugeLabel2.Size.Height = 14f;
		gaugeLabel2.Size.Width = 30f;
		gaugeLabel2.Text = "RPM";
		gaugeLabel2.TextAlignment = System.Drawing.ContentAlignment.TopCenter;
		gaugeLabel2.TextColor = System.Drawing.Color.White;
		this.FanGauge1.Labels.Add(gaugeLabel2);
		Dundas.Gauges.WinControl.GaugeContainer fanGauge3 = this.FanGauge1;
		location = new System.Drawing.Point(3, 3);
		fanGauge3.Location = location;
		this.FanGauge1.Name = "FanGauge1";
		numericIndicator6.BackColor = System.Drawing.Color.Transparent;
		numericIndicator6.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator6.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator6.BorderColor = System.Drawing.Color.Empty;
		numericIndicator6.BorderWidth = 0;
		numericIndicator6.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator6.Decimals = 0;
		numericIndicator6.DigitColor = System.Drawing.Color.Orange;
		numericIndicator6.Digits = 4;
		numericIndicator6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold);
		numericIndicator6.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator6.Location.X = 2f;
		numericIndicator6.Location.Y = 66.99998f;
		numericIndicator6.Name = "Current";
		numericIndicator6.Parent = "";
		numericIndicator6.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator6.Size.Height = 35f;
		numericIndicator6.Size.Width = 52f;
		numericIndicator6.ValueSource = "Default";
		numericIndicator7.BackColor = System.Drawing.Color.Transparent;
		numericIndicator7.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator7.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator7.BorderColor = System.Drawing.Color.Empty;
		numericIndicator7.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator7.Decimals = 0;
		numericIndicator7.DigitColor = System.Drawing.Color.Orange;
		numericIndicator7.Digits = 4;
		numericIndicator7.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator7.Location.X = 2f;
		numericIndicator7.Location.Y = 20.74074f;
		numericIndicator7.Name = "Min";
		numericIndicator7.Parent = "";
		numericIndicator7.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator7.Size.Height = 20f;
		numericIndicator7.Size.Width = 52f;
		numericIndicator7.ValueSource = "Default.Min";
		numericIndicator8.BackColor = System.Drawing.Color.Transparent;
		numericIndicator8.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator8.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator8.BorderColor = System.Drawing.Color.Empty;
		numericIndicator8.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator8.Decimals = 0;
		numericIndicator8.DigitColor = System.Drawing.Color.Orange;
		numericIndicator8.Digits = 4;
		numericIndicator8.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator8.Location.X = 2f;
		numericIndicator8.Location.Y = 35f;
		numericIndicator8.Name = "Max";
		numericIndicator8.Parent = "";
		numericIndicator8.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator8.Size.Height = 20f;
		numericIndicator8.Size.Width = 52f;
		numericIndicator8.ValueSource = "Default.Max";
		numericIndicator9.BackColor = System.Drawing.Color.Empty;
		numericIndicator9.BackGradientEndColor = System.Drawing.Color.Empty;
		numericIndicator9.BorderColor = System.Drawing.Color.Empty;
		numericIndicator9.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator9.Decimals = 0;
		numericIndicator9.DigitColor = System.Drawing.Color.Orange;
		numericIndicator9.Digits = 4;
		numericIndicator9.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator9.Location.X = 2f;
		numericIndicator9.Location.Y = 50f;
		numericIndicator9.Name = "Average";
		numericIndicator9.Parent = "";
		numericIndicator9.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator9.Size.Height = 20f;
		numericIndicator9.Size.Width = 52f;
		numericIndicator9.ValueSource = "Default.Average";
		numericIndicator10.BackColor = System.Drawing.Color.Empty;
		numericIndicator10.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator10.BorderWidth = 0;
		numericIndicator10.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator10.DigitColor = System.Drawing.Color.Orange;
		numericIndicator10.Digits = 20;
		numericIndicator10.LedDimColor = System.Drawing.Color.Empty;
		numericIndicator10.Location.X = 4.999999f;
		numericIndicator10.Location.Y = 4.999999f;
		numericIndicator10.Name = "Caption";
		numericIndicator10.Parent = "";
		numericIndicator10.SeparatorColor = System.Drawing.Color.Orange;
		numericIndicator10.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator10.Size.Height = 15f;
		numericIndicator10.Size.Width = 90f;
		this.FanGauge1.NumericIndicators.Add(numericIndicator6);
		this.FanGauge1.NumericIndicators.Add(numericIndicator7);
		this.FanGauge1.NumericIndicators.Add(numericIndicator8);
		this.FanGauge1.NumericIndicators.Add(numericIndicator9);
		this.FanGauge1.NumericIndicators.Add(numericIndicator10);
		Dundas.Gauges.WinControl.GaugeContainer fanGauge4 = this.FanGauge1;
		size = new System.Drawing.Size(225, 120);
		fanGauge4.Size = size;
		stateIndicator2.FillColor = System.Drawing.Color.Empty;
		stateIndicator2.FillGradientEndColor = System.Drawing.Color.Empty;
		stateIndicator2.Location.X = 45f;
		stateIndicator2.Location.Y = 75f;
		stateIndicator2.Name = "StateIndicator1";
		stateIndicator2.Parent = "CircularGauges.Default";
		stateIndicator2.Size.Height = 10f;
		stateIndicator2.Size.Width = 10f;
		state3.EndValue = 800.0;
		state3.FillGradientEndColor = System.Drawing.Color.Red;
		state3.Name = "State1";
		state3.StartValue = 0.0;
		state4.EndValue = 1000.0;
		state4.FillColor = System.Drawing.Color.Yellow;
		state4.FillGradientEndColor = System.Drawing.Color.LightGoldenrodYellow;
		state4.Name = "State2";
		state4.StartValue = 801.0;
		stateIndicator2.States.Add(state3);
		stateIndicator2.States.Add(state4);
		stateIndicator2.ValueSource = "Default";
		stateIndicator2.Visible = false;
		this.FanGauge1.StateIndicators.Add(stateIndicator2);
		this.FanGauge1.TabIndex = 12;
		calculatedValueMax2.BaseValueName = "Default";
		calculatedValueMax2.Name = "Max";
		calculatedValueMax2.Period = 1L;
		calculatedValueMin2.BaseValueName = "Default";
		calculatedValueMin2.Name = "Min";
		calculatedValueMin2.Period = 1L;
		calculatedValueRateOfChange2.BaseValueName = "Default";
		calculatedValueRateOfChange2.Name = "RateOfChange";
		calculatedValueRateOfChange2.RateOfChangePeriod = 1.0;
		calculatedValueAverage2.BaseValueName = "Default";
		calculatedValueAverage2.Name = "Average";
		inputValue2.CalculatedValues.Add(calculatedValueMax2);
		inputValue2.CalculatedValues.Add(calculatedValueMin2);
		inputValue2.CalculatedValues.Add(calculatedValueRateOfChange2);
		inputValue2.CalculatedValues.Add(calculatedValueAverage2);
		inputValue2.HistoryDepth = 1000L;
		inputValue2.HistoryDepthType = Dundas.Gauges.WinControl.DurationType.Seconds;
		inputValue2.Name = "Default";
		this.FanGauge1.Values.Add(inputValue2);
		this.PanelTemperature.BackColor = System.Drawing.Color.DimGray;
		this.PanelTemperature.Controls.Add(this.FanSoundIcon);
		this.PanelTemperature.Controls.Add(this.TempGauge2);
		this.PanelTemperature.Controls.Add(this.TempGauge1);
		this.PanelTemperature.Controls.Add(this.FanGauge1);
		this.PanelTemperature.Controls.Add(this.FanGauge2);
		System.Windows.Forms.Panel panelTemperature = this.PanelTemperature;
		location = new System.Drawing.Point(513, 79);
		panelTemperature.Location = location;
		this.PanelTemperature.Name = "PanelTemperature";
		System.Windows.Forms.Panel panelTemperature2 = this.PanelTemperature;
		size = new System.Drawing.Size(237, 118);
		panelTemperature2.Size = size;
		this.PanelTemperature.TabIndex = 13;
		this.FanSoundIcon.BackColor = System.Drawing.Color.Transparent;
		this.FanSoundIcon.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Fan_Sound_Icon;
		System.Windows.Forms.PictureBox fanSoundIcon = this.FanSoundIcon;
		location = new System.Drawing.Point(20, 170);
		fanSoundIcon.Location = location;
		this.FanSoundIcon.Name = "FanSoundIcon";
		System.Windows.Forms.PictureBox fanSoundIcon2 = this.FanSoundIcon;
		size = new System.Drawing.Size(61, 36);
		fanSoundIcon2.Size = size;
		this.FanSoundIcon.TabIndex = 43;
		this.FanSoundIcon.TabStop = false;
		this.TempGauge2.AutoLayout = false;
		this.TempGauge2.BackColor = System.Drawing.Color.Transparent;
		this.TempGauge2.BackFrame.BackColor = System.Drawing.Color.Transparent;
		this.TempGauge2.BackFrame.BackGradientEndColor = System.Drawing.Color.Black;
		this.TempGauge2.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.TempGauge2.BackFrame.BorderColor = System.Drawing.Color.FromArgb(48, 48, 48);
		this.TempGauge2.BackFrame.BorderWidth = 2;
		this.TempGauge2.BackFrame.FrameColor = System.Drawing.Color.Transparent;
		this.TempGauge2.BackFrame.FrameGradientEndColor = System.Drawing.Color.Black;
		this.TempGauge2.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.TempGauge2.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.RoundedRectangular;
		this.TempGauge2.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.Simple;
		this.TempGauge2.BackFrame.FrameWidth = 1f;
		this.TempGauge2.InternalBackgroundPaint = false;
		linearGauge.BackFrame.BorderColor = System.Drawing.Color.Transparent;
		linearGauge.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.Rectangular;
		linearGauge.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.None;
		linearGauge.BackFrame.FrameWidth = 0f;
		linearGauge.Location.X = 2f;
		linearGauge.Location.Y = 70f;
		linearGauge.Name = "Default";
		linearRange.DistanceFromScale = 0f;
		linearRange.EndValue = 10.0;
		linearRange.EndWidth = 15f;
		linearRange.FillColor = System.Drawing.Color.FromArgb(0, 0, 0, 0);
		linearRange.Name = "Positive";
		linearRange.Placement = Dundas.Gauges.WinControl.Placement.Cross;
		linearRange.StartValue = 0.0;
		linearRange.StartWidth = 15f;
		linearRange2.DistanceFromScale = 0f;
		linearRange2.EndValue = 0.0;
		linearRange2.FillColor = System.Drawing.Color.Blue;
		linearRange2.FillGradientEndColor = System.Drawing.Color.FromArgb(0, 0, 0, 0);
		linearRange2.Name = "Negative";
		linearRange2.Placement = Dundas.Gauges.WinControl.Placement.Cross;
		linearRange2.StartValue = -10.0;
		linearGauge.Ranges.Add(linearRange);
		linearGauge.Ranges.Add(linearRange2);
		linearGauge.Size.Height = 30f;
		linearGauge.Size.Width = 96f;
		this.TempGauge2.LinearGauges.Add(linearGauge);
		Dundas.Gauges.WinControl.GaugeContainer tempGauge = this.TempGauge2;
		location = new System.Drawing.Point(235, 3);
		tempGauge.Location = location;
		this.TempGauge2.Name = "TempGauge2";
		numericIndicator11.BackColor = System.Drawing.Color.Transparent;
		numericIndicator11.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator11.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator11.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator11.BorderWidth = 0;
		numericIndicator11.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator11.Decimals = 0;
		numericIndicator11.DigitColor = System.Drawing.Color.Orange;
		numericIndicator11.Digits = 4;
		numericIndicator11.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator11.Location.X = 48f;
		numericIndicator11.Location.Y = 20f;
		numericIndicator11.Name = "Current";
		numericIndicator11.Parent = "";
		numericIndicator11.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator11.Size.Height = 35f;
		numericIndicator11.Size.Width = 50f;
		numericIndicator11.ValueSource = "Default";
		numericIndicator12.BackColor = System.Drawing.Color.Transparent;
		numericIndicator12.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator12.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator12.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator12.BorderWidth = 0;
		numericIndicator12.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator12.DigitColor = System.Drawing.Color.Orange;
		numericIndicator12.Digits = 10;
		numericIndicator12.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator12.Location.X = 1.999999f;
		numericIndicator12.Location.Y = 19.99999f;
		numericIndicator12.Name = "Min";
		numericIndicator12.Parent = "";
		numericIndicator12.ShowDecimalPoint = true;
		numericIndicator12.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator12.Size.Height = 25f;
		numericIndicator12.Size.Width = 45f;
		numericIndicator12.ValueSource = "Default.Min";
		numericIndicator13.BackColor = System.Drawing.Color.Transparent;
		numericIndicator13.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator13.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator13.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator13.BorderWidth = 0;
		numericIndicator13.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator13.DigitColor = System.Drawing.Color.Orange;
		numericIndicator13.Digits = 10;
		numericIndicator13.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator13.Location.X = 1.999999f;
		numericIndicator13.Location.Y = 40.74073f;
		numericIndicator13.Name = "Max";
		numericIndicator13.Parent = "";
		numericIndicator13.ShowDecimalPoint = true;
		numericIndicator13.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator13.Size.Height = 25f;
		numericIndicator13.Size.Width = 45f;
		numericIndicator13.ValueSource = "Default.Max";
		numericIndicator14.BackColor = System.Drawing.Color.Transparent;
		numericIndicator14.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator14.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator14.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator14.BorderWidth = 0;
		numericIndicator14.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator14.DigitColor = System.Drawing.Color.Orange;
		numericIndicator14.Digits = 20;
		numericIndicator14.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator14.Location.X = 5f;
		numericIndicator14.Location.Y = 5f;
		numericIndicator14.Name = "Caption";
		numericIndicator14.Parent = "";
		numericIndicator14.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator14.Size.Height = 15f;
		numericIndicator14.Size.Width = 90f;
		numericIndicator15.BackColor = System.Drawing.Color.Transparent;
		numericIndicator15.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator15.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator15.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator15.BorderWidth = 0;
		numericIndicator15.Digits = 10;
		numericIndicator15.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator15.Location.X = 1.999999f;
		numericIndicator15.Location.Y = 59.99998f;
		numericIndicator15.Name = "Average";
		numericIndicator15.Parent = "";
		numericIndicator15.ShowDecimalPoint = true;
		numericIndicator15.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator15.Size.Height = 25f;
		numericIndicator15.Size.Width = 45f;
		numericIndicator15.ValueSource = "Default.Average";
		this.TempGauge2.NumericIndicators.Add(numericIndicator11);
		this.TempGauge2.NumericIndicators.Add(numericIndicator12);
		this.TempGauge2.NumericIndicators.Add(numericIndicator13);
		this.TempGauge2.NumericIndicators.Add(numericIndicator14);
		this.TempGauge2.NumericIndicators.Add(numericIndicator15);
		Dundas.Gauges.WinControl.GaugeContainer tempGauge2 = this.TempGauge2;
		size = new System.Drawing.Size(225, 120);
		tempGauge2.Size = size;
		this.TempGauge2.TabIndex = 12;
		calculatedValueAverage3.BaseValueName = "Default";
		calculatedValueAverage3.Name = "Average";
		calculatedValueMin3.BaseValueName = "Default";
		calculatedValueMin3.Name = "Min";
		calculatedValueMax3.BaseValueName = "Default";
		calculatedValueMax3.Name = "Max";
		inputValue3.CalculatedValues.Add(calculatedValueAverage3);
		inputValue3.CalculatedValues.Add(calculatedValueMin3);
		inputValue3.CalculatedValues.Add(calculatedValueMax3);
		inputValue3.HistoryDepth = 3600L;
		inputValue3.Name = "Default";
		this.TempGauge2.Values.Add(inputValue3);
		this.TempGauge1.AutoLayout = false;
		this.TempGauge1.BackColor = System.Drawing.Color.Transparent;
		this.TempGauge1.BackFrame.BackColor = System.Drawing.Color.Transparent;
		this.TempGauge1.BackFrame.BackGradientEndColor = System.Drawing.Color.Black;
		this.TempGauge1.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.TempGauge1.BackFrame.BorderColor = System.Drawing.Color.FromArgb(48, 48, 48);
		this.TempGauge1.BackFrame.BorderWidth = 2;
		this.TempGauge1.BackFrame.FrameColor = System.Drawing.Color.Transparent;
		this.TempGauge1.BackFrame.FrameGradientEndColor = System.Drawing.Color.Black;
		this.TempGauge1.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.TempGauge1.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.RoundedRectangular;
		this.TempGauge1.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.Simple;
		this.TempGauge1.BackFrame.FrameWidth = 1f;
		this.TempGauge1.InternalBackgroundPaint = false;
		linearGauge2.BackFrame.BorderColor = System.Drawing.Color.Transparent;
		linearGauge2.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.Rectangular;
		linearGauge2.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.None;
		linearGauge2.BackFrame.FrameWidth = 0f;
		linearGauge2.Location.X = 2f;
		linearGauge2.Location.Y = 70f;
		linearGauge2.Name = "Default";
		linearRange3.DistanceFromScale = 0f;
		linearRange3.EndValue = 10.0;
		linearRange3.EndWidth = 15f;
		linearRange3.FillColor = System.Drawing.Color.FromArgb(0, 0, 0, 0);
		linearRange3.Name = "Positive";
		linearRange3.Placement = Dundas.Gauges.WinControl.Placement.Cross;
		linearRange3.StartValue = 0.0;
		linearRange3.StartWidth = 15f;
		linearRange4.DistanceFromScale = 0f;
		linearRange4.EndValue = 0.0;
		linearRange4.FillColor = System.Drawing.Color.Blue;
		linearRange4.FillGradientEndColor = System.Drawing.Color.FromArgb(0, 0, 0, 0);
		linearRange4.Name = "Negative";
		linearRange4.Placement = Dundas.Gauges.WinControl.Placement.Cross;
		linearRange4.StartValue = -10.0;
		linearGauge2.Ranges.Add(linearRange3);
		linearGauge2.Ranges.Add(linearRange4);
		linearGauge2.Size.Height = 30f;
		linearGauge2.Size.Width = 96f;
		this.TempGauge1.LinearGauges.Add(linearGauge2);
		Dundas.Gauges.WinControl.GaugeContainer tempGauge3 = this.TempGauge1;
		location = new System.Drawing.Point(4, 5);
		tempGauge3.Location = location;
		this.TempGauge1.Name = "TempGauge1";
		numericIndicator16.BackColor = System.Drawing.Color.Transparent;
		numericIndicator16.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator16.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator16.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator16.BorderWidth = 0;
		numericIndicator16.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator16.DigitColor = System.Drawing.Color.Orange;
		numericIndicator16.Digits = 4;
		numericIndicator16.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator16.Location.X = 48f;
		numericIndicator16.Location.Y = 20f;
		numericIndicator16.Name = "Current";
		numericIndicator16.Parent = "";
		numericIndicator16.ShowDecimalPoint = true;
		numericIndicator16.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator16.Size.Height = 35f;
		numericIndicator16.Size.Width = 50f;
		numericIndicator16.ValueSource = "Default";
		numericIndicator17.BackColor = System.Drawing.Color.Transparent;
		numericIndicator17.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator17.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator17.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator17.BorderWidth = 0;
		numericIndicator17.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator17.DigitColor = System.Drawing.Color.Orange;
		numericIndicator17.Digits = 10;
		numericIndicator17.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator17.Location.X = 1.999999f;
		numericIndicator17.Location.Y = 19.99999f;
		numericIndicator17.Name = "Min";
		numericIndicator17.Parent = "";
		numericIndicator17.ShowDecimalPoint = true;
		numericIndicator17.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator17.Size.Height = 25f;
		numericIndicator17.Size.Width = 45f;
		numericIndicator17.ValueSource = "Default.Min";
		numericIndicator18.BackColor = System.Drawing.Color.Transparent;
		numericIndicator18.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator18.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator18.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator18.BorderWidth = 0;
		numericIndicator18.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator18.DigitColor = System.Drawing.Color.Orange;
		numericIndicator18.Digits = 10;
		numericIndicator18.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator18.Location.X = 1.999999f;
		numericIndicator18.Location.Y = 40.74073f;
		numericIndicator18.Name = "Max";
		numericIndicator18.Parent = "";
		numericIndicator18.ShowDecimalPoint = true;
		numericIndicator18.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator18.Size.Height = 25f;
		numericIndicator18.Size.Width = 45f;
		numericIndicator18.ValueSource = "Default.Max";
		numericIndicator19.BackColor = System.Drawing.Color.Transparent;
		numericIndicator19.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator19.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator19.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator19.BorderWidth = 0;
		numericIndicator19.DecimalColor = System.Drawing.Color.Orange;
		numericIndicator19.DigitColor = System.Drawing.Color.Orange;
		numericIndicator19.Digits = 20;
		numericIndicator19.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator19.Location.X = 5.392156f;
		numericIndicator19.Location.Y = 4.259259f;
		numericIndicator19.Name = "Caption";
		numericIndicator19.Parent = "";
		numericIndicator19.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator19.Size.Height = 15f;
		numericIndicator19.Size.Width = 90f;
		numericIndicator20.BackColor = System.Drawing.Color.Transparent;
		numericIndicator20.BackGradientEndColor = System.Drawing.Color.Transparent;
		numericIndicator20.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		numericIndicator20.BorderColor = System.Drawing.Color.Transparent;
		numericIndicator20.BorderWidth = 0;
		numericIndicator20.Digits = 10;
		numericIndicator20.LedDimColor = System.Drawing.Color.FromArgb(20, 0, 0, 0);
		numericIndicator20.Location.X = 1.999999f;
		numericIndicator20.Location.Y = 59.99998f;
		numericIndicator20.Name = "Average";
		numericIndicator20.Parent = "";
		numericIndicator20.ShowDecimalPoint = true;
		numericIndicator20.ShowSign = Dundas.Gauges.WinControl.ShowSign.None;
		numericIndicator20.Size.Height = 25f;
		numericIndicator20.Size.Width = 45f;
		numericIndicator20.ValueSource = "Default.Average";
		this.TempGauge1.NumericIndicators.Add(numericIndicator16);
		this.TempGauge1.NumericIndicators.Add(numericIndicator17);
		this.TempGauge1.NumericIndicators.Add(numericIndicator18);
		this.TempGauge1.NumericIndicators.Add(numericIndicator19);
		this.TempGauge1.NumericIndicators.Add(numericIndicator20);
		Dundas.Gauges.WinControl.GaugeContainer tempGauge4 = this.TempGauge1;
		size = new System.Drawing.Size(225, 120);
		tempGauge4.Size = size;
		this.TempGauge1.TabIndex = 11;
		calculatedValueAverage4.BaseValueName = "Default";
		calculatedValueAverage4.Name = "Average";
		calculatedValueMin4.BaseValueName = "Default";
		calculatedValueMin4.Name = "Min";
		calculatedValueMax4.BaseValueName = "Default";
		calculatedValueMax4.Name = "Max";
		calculatedValueLinear.Adder = 32.0;
		calculatedValueLinear.BaseValueName = "Default";
		calculatedValueLinear.Multiplier = 18.0;
		calculatedValueLinear.Name = "Linear4";
		inputValue4.CalculatedValues.Add(calculatedValueAverage4);
		inputValue4.CalculatedValues.Add(calculatedValueMin4);
		inputValue4.CalculatedValues.Add(calculatedValueMax4);
		inputValue4.CalculatedValues.Add(calculatedValueLinear);
		inputValue4.HistoryDepth = 3600L;
		inputValue4.Name = "Default";
		this.TempGauge1.Values.Add(inputValue4);
		this.PanelGraphs.BackColor = System.Drawing.Color.DimGray;
		this.PanelGraphs.Controls.Add(this.FanChart);
		this.PanelGraphs.Controls.Add(this.TempChart);
		System.Windows.Forms.Panel panelGraphs = this.PanelGraphs;
		location = new System.Drawing.Point(754, 349);
		panelGraphs.Location = location;
		this.PanelGraphs.Name = "PanelGraphs";
		System.Windows.Forms.Panel panelGraphs2 = this.PanelGraphs;
		size = new System.Drawing.Size(448, 223);
		panelGraphs2.Size = size;
		this.PanelGraphs.TabIndex = 14;
		this.FanChart.BackColor = System.Drawing.Color.Transparent;
		this.FanChart.BorderLineColor = System.Drawing.Color.Empty;
		this.FanChart.BorderLineWidth = 0;
		this.FanChart.BorderSkin.FrameBackColor = System.Drawing.Color.Transparent;
		this.FanChart.BorderSkin.PageColor = System.Drawing.Color.AliceBlue;
		chartArea.AxisX.LabelStyle.Format = "T";
		chartArea.AxisY.LineColor = System.Drawing.Color.White;
		chartArea.Name = "Default";
		this.FanChart.ChartAreas.Add(chartArea);
		legend.Docking = Dundas.Charting.WinControl.LegendDocking.Top;
		legend.DockToChartArea = "Default";
		legend.Enabled = false;
		legend.Name = "Default";
		this.FanChart.Legends.Add(legend);
		Dundas.Charting.WinControl.Chart fanChart = this.FanChart;
		location = new System.Drawing.Point(220, 4);
		fanChart.Location = location;
		this.FanChart.Name = "FanChart";
		series.BorderColor = System.Drawing.Color.FromArgb(64, 64, 64);
		series.BorderWidth = 2;
		series.ChartType = "Spline";
		series.Name = "Series1";
		series.PaletteCustomColors = new System.Drawing.Color[0];
		series.ShadowOffset = 1;
		series.XValueType = Dundas.Charting.WinControl.ChartValueTypes.DateTime;
		this.FanChart.Series.Add(series);
		Dundas.Charting.WinControl.Chart fanChart2 = this.FanChart;
		size = new System.Drawing.Size(220, 207);
		fanChart2.Size = size;
		this.FanChart.TabIndex = 14;
		this.FanChart.Text = "Chart1";
		title.Color = System.Drawing.Color.White;
		title.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		title.Name = "Title1";
		title.Text = "Temperature change";
		this.FanChart.Titles.Add(title);
		this.TempChart.BackColor = System.Drawing.Color.Transparent;
		this.TempChart.BorderLineColor = System.Drawing.Color.Empty;
		this.TempChart.BorderLineWidth = 0;
		this.TempChart.BorderSkin.FrameBackColor = System.Drawing.Color.Transparent;
		this.TempChart.BorderSkin.PageColor = System.Drawing.Color.AliceBlue;
		chartArea2.AxisX.LabelStyle.Format = "T";
		chartArea2.AxisY.LineColor = System.Drawing.Color.White;
		chartArea2.Name = "Default";
		this.TempChart.ChartAreas.Add(chartArea2);
		legend2.Docking = Dundas.Charting.WinControl.LegendDocking.Top;
		legend2.DockToChartArea = "Default";
		legend2.Enabled = false;
		legend2.Name = "Default";
		this.TempChart.Legends.Add(legend2);
		Dundas.Charting.WinControl.Chart tempChart = this.TempChart;
		location = new System.Drawing.Point(8, 10);
		tempChart.Location = location;
		this.TempChart.Name = "TempChart";
		series2.BorderColor = System.Drawing.Color.FromArgb(64, 64, 64);
		series2.BorderWidth = 2;
		series2.ChartType = "Spline";
		series2.Name = "Series1";
		series2.PaletteCustomColors = new System.Drawing.Color[0];
		series2.ShadowOffset = 1;
		series2.XValueType = Dundas.Charting.WinControl.ChartValueTypes.DateTime;
		this.TempChart.Series.Add(series2);
		Dundas.Charting.WinControl.Chart tempChart2 = this.TempChart;
		size = new System.Drawing.Size(222, 208);
		tempChart2.Size = size;
		this.TempChart.TabIndex = 13;
		this.TempChart.Text = "Chart1";
		title2.Color = System.Drawing.Color.White;
		title2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		title2.Name = "Title1";
		title2.Text = "Temperature change";
		this.TempChart.Titles.Add(title2);
		this.PanelSettings.BackColor = System.Drawing.Color.DimGray;
		this.PanelSettings.Controls.Add(this.MySkinPopupLabel);
		this.PanelSettings.Controls.Add(this.SkinSelectBox);
		this.PanelSettings.Controls.Add(this.Panel38);
		this.PanelSettings.Controls.Add(this.Panel37);
		this.PanelSettings.Controls.Add(this.PictureBox_LEDColor);
		this.PanelSettings.Controls.Add(this.Panel36);
		this.PanelSettings.Controls.Add(this.Panel35);
		this.PanelSettings.Controls.Add(this.Panel34);
		this.PanelSettings.Controls.Add(this.Panel16);
		this.PanelSettings.Controls.Add(this.Panel12);
		this.PanelSettings.Controls.Add(this.Panel13);
		this.PanelSettings.Controls.Add(this.Panel14);
		this.PanelSettings.Controls.Add(this.Panel15);
		this.PanelSettings.Controls.Add(this.Panel11);
		this.PanelSettings.Controls.Add(this.Panel10);
		this.PanelSettings.Controls.Add(this.Panel22);
		this.PanelSettings.Controls.Add(this.Panel3);
		this.PanelSettings.Controls.Add(this.Panel9);
		this.PanelSettings.Controls.Add(this.Panel5);
		this.PanelSettings.Controls.Add(this.Panel7);
		this.PanelSettings.Controls.Add(this.Panel6);
		this.PanelSettings.Controls.Add(this.Panel8);
		this.PanelSettings.Controls.Add(this.Panel4);
		this.PanelSettings.Controls.Add(this.Panel2);
		System.Windows.Forms.Panel panelSettings = this.PanelSettings;
		location = new System.Drawing.Point(808, 80);
		panelSettings.Location = location;
		this.PanelSettings.Name = "PanelSettings";
		System.Windows.Forms.Panel panelSettings2 = this.PanelSettings;
		size = new System.Drawing.Size(492, 247);
		panelSettings2.Size = size;
		this.PanelSettings.TabIndex = 15;
		this.MySkinPopupLabel.AutoSize = true;
		this.MySkinPopupLabel.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MySkinPopupLabel.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label mySkinPopupLabel = this.MySkinPopupLabel;
		location = new System.Drawing.Point(299, 15);
		mySkinPopupLabel.Location = location;
		this.MySkinPopupLabel.Name = "MySkinPopupLabel";
		System.Windows.Forms.Label mySkinPopupLabel2 = this.MySkinPopupLabel;
		size = new System.Drawing.Size(67, 14);
		mySkinPopupLabel2.Size = size;
		this.MySkinPopupLabel.TabIndex = 5;
		this.MySkinPopupLabel.Text = "Change Skin";
		this.SkinSelectBox.BackColor = System.Drawing.Color.Black;
		this.SkinSelectBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.SkinSelectBox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.SkinSelectBox.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SkinSelectBox.ForeColor = System.Drawing.Color.White;
		this.SkinSelectBox.FormattingEnabled = true;
		this.SkinSelectBox.Items.AddRange(new object[2] { "Night", "Ocean" });
		System.Windows.Forms.ComboBox skinSelectBox = this.SkinSelectBox;
		location = new System.Drawing.Point(302, 35);
		skinSelectBox.Location = location;
		this.SkinSelectBox.Name = "SkinSelectBox";
		System.Windows.Forms.ComboBox skinSelectBox2 = this.SkinSelectBox;
		size = new System.Drawing.Size(121, 22);
		skinSelectBox2.Size = size;
		this.SkinSelectBox.TabIndex = 38;
		this.Panel38.AutoSize = true;
		this.Panel38.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel = this.Panel38;
		location = new System.Drawing.Point(261, 220);
		panel.Location = location;
		this.Panel38.Name = "Panel38";
		System.Windows.Forms.Panel panel2 = this.Panel38;
		size = new System.Drawing.Size(0, 0);
		panel2.Size = size;
		this.Panel38.TabIndex = 37;
		this.Panel37.AutoSize = true;
		this.Panel37.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel3 = this.Panel37;
		location = new System.Drawing.Point(261, 190);
		panel3.Location = location;
		this.Panel37.Name = "Panel37";
		System.Windows.Forms.Panel panel4 = this.Panel37;
		size = new System.Drawing.Size(0, 0);
		panel4.Size = size;
		this.Panel37.TabIndex = 36;
		this.PictureBox_LEDColor.BackColor = System.Drawing.Color.Transparent;
		this.PictureBox_LEDColor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.PictureBox_LEDColor.Image = LCLC_Functionality.My.Resources.Resources.Night_LEDbar;
		System.Windows.Forms.PictureBox pictureBox_LEDColor = this.PictureBox_LEDColor;
		location = new System.Drawing.Point(10, 203);
		pictureBox_LEDColor.Location = location;
		this.PictureBox_LEDColor.Name = "PictureBox_LEDColor";
		System.Windows.Forms.PictureBox pictureBox_LEDColor2 = this.PictureBox_LEDColor;
		size = new System.Drawing.Size(230, 20);
		pictureBox_LEDColor2.Size = size;
		this.PictureBox_LEDColor.TabIndex = 35;
		this.PictureBox_LEDColor.TabStop = false;
		this.Panel36.AutoSize = true;
		this.Panel36.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel5 = this.Panel36;
		location = new System.Drawing.Point(10, 126);
		panel5.Location = location;
		this.Panel36.Name = "Panel36";
		System.Windows.Forms.Panel panel6 = this.Panel36;
		size = new System.Drawing.Size(0, 0);
		panel6.Size = size;
		this.Panel36.TabIndex = 34;
		this.Panel35.AutoSize = true;
		this.Panel35.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel7 = this.Panel35;
		location = new System.Drawing.Point(261, 162);
		panel7.Location = location;
		this.Panel35.Name = "Panel35";
		System.Windows.Forms.Panel panel8 = this.Panel35;
		size = new System.Drawing.Size(0, 0);
		panel8.Size = size;
		this.Panel35.TabIndex = 33;
		this.Panel34.AutoSize = true;
		this.Panel34.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel34.Controls.Add(this.Label23);
		this.Panel34.Controls.Add(this.Label22);
		this.Panel34.Controls.Add(this.myNumericUpDown_ColorG);
		this.Panel34.Controls.Add(this.myNumericUpDownTextBox_ColorG);
		this.Panel34.Controls.Add(this.myNumericUpDown_ColorB);
		this.Panel34.Controls.Add(this.myNumericUpDown_ColorR);
		this.Panel34.Controls.Add(this.myNumericUpDownTextBox_ColorR);
		this.Panel34.Controls.Add(this.Label21);
		this.Panel34.Controls.Add(this.myNumericUpDownTextBox_ColorB);
		System.Windows.Forms.Panel panel9 = this.Panel34;
		location = new System.Drawing.Point(10, 176);
		panel9.Location = location;
		this.Panel34.Name = "Panel34";
		System.Windows.Forms.Panel panel10 = this.Panel34;
		size = new System.Drawing.Size(230, 26);
		panel10.Size = size;
		this.Panel34.TabIndex = 32;
		this.Label23.AutoSize = true;
		this.Label23.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label23.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.Label23;
		location = new System.Drawing.Point(155, 6);
		label.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label2 = this.Label23;
		size = new System.Drawing.Size(14, 14);
		label2.Size = size;
		this.Label23.TabIndex = 12;
		this.Label23.Text = "B";
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label22.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label3 = this.Label22;
		location = new System.Drawing.Point(79, 5);
		label3.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label4 = this.Label22;
		size = new System.Drawing.Size(15, 14);
		label4.Size = size;
		this.Label22.TabIndex = 11;
		this.Label22.Text = "G";
		this.myNumericUpDown_ColorG.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		this.myNumericUpDown_ColorG.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox = this.myNumericUpDown_ColorG;
		location = new System.Drawing.Point(130, 2);
		pictureBox.Location = location;
		this.myNumericUpDown_ColorG.Name = "myNumericUpDown_ColorG";
		System.Windows.Forms.PictureBox pictureBox2 = this.myNumericUpDown_ColorG;
		size = new System.Drawing.Size(21, 21);
		pictureBox2.Size = size;
		this.myNumericUpDown_ColorG.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_ColorG.TabIndex = 8;
		this.myNumericUpDown_ColorG.TabStop = false;
		this.myNumericUpDownTextBox_ColorG.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_ColorG.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.myNumericUpDownTextBox_ColorG;
		location = new System.Drawing.Point(96, 3);
		textBox.Location = location;
		this.myNumericUpDownTextBox_ColorG.MaxLength = 3;
		this.myNumericUpDownTextBox_ColorG.Name = "myNumericUpDownTextBox_ColorG";
		System.Windows.Forms.TextBox textBox2 = this.myNumericUpDownTextBox_ColorG;
		size = new System.Drawing.Size(30, 20);
		textBox2.Size = size;
		this.myNumericUpDownTextBox_ColorG.TabIndex = 7;
		this.myNumericUpDown_ColorB.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		this.myNumericUpDown_ColorB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox3 = this.myNumericUpDown_ColorB;
		location = new System.Drawing.Point(206, 2);
		pictureBox3.Location = location;
		this.myNumericUpDown_ColorB.Name = "myNumericUpDown_ColorB";
		System.Windows.Forms.PictureBox pictureBox4 = this.myNumericUpDown_ColorB;
		size = new System.Drawing.Size(21, 21);
		pictureBox4.Size = size;
		this.myNumericUpDown_ColorB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_ColorB.TabIndex = 10;
		this.myNumericUpDown_ColorB.TabStop = false;
		this.myNumericUpDown_ColorR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		this.myNumericUpDown_ColorR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox5 = this.myNumericUpDown_ColorR;
		location = new System.Drawing.Point(54, 2);
		pictureBox5.Location = location;
		this.myNumericUpDown_ColorR.Name = "myNumericUpDown_ColorR";
		System.Windows.Forms.PictureBox pictureBox6 = this.myNumericUpDown_ColorR;
		size = new System.Drawing.Size(21, 21);
		pictureBox6.Size = size;
		this.myNumericUpDown_ColorR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_ColorR.TabIndex = 6;
		this.myNumericUpDown_ColorR.TabStop = false;
		this.myNumericUpDownTextBox_ColorR.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_ColorR.Cursor = System.Windows.Forms.Cursors.IBeam;
		this.myNumericUpDownTextBox_ColorR.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myNumericUpDownTextBox_ColorR.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox3 = this.myNumericUpDownTextBox_ColorR;
		location = new System.Drawing.Point(20, 3);
		textBox3.Location = location;
		this.myNumericUpDownTextBox_ColorR.MaxLength = 3;
		this.myNumericUpDownTextBox_ColorR.Name = "myNumericUpDownTextBox_ColorR";
		System.Windows.Forms.TextBox textBox4 = this.myNumericUpDownTextBox_ColorR;
		size = new System.Drawing.Size(30, 20);
		textBox4.Size = size;
		this.myNumericUpDownTextBox_ColorR.TabIndex = 5;
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label21.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label5 = this.Label21;
		location = new System.Drawing.Point(5, 5);
		label5.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label6 = this.Label21;
		size = new System.Drawing.Size(14, 14);
		label6.Size = size;
		this.Label21.TabIndex = 4;
		this.Label21.Text = "R";
		this.myNumericUpDownTextBox_ColorB.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_ColorB.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.myNumericUpDownTextBox_ColorB;
		location = new System.Drawing.Point(172, 3);
		textBox5.Location = location;
		this.myNumericUpDownTextBox_ColorB.MaxLength = 3;
		this.myNumericUpDownTextBox_ColorB.Name = "myNumericUpDownTextBox_ColorB";
		System.Windows.Forms.TextBox textBox6 = this.myNumericUpDownTextBox_ColorB;
		size = new System.Drawing.Size(30, 20);
		textBox6.Size = size;
		this.myNumericUpDownTextBox_ColorB.TabIndex = 9;
		this.Panel16.AutoSize = true;
		this.Panel16.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel11 = this.Panel16;
		location = new System.Drawing.Point(261, 135);
		panel11.Location = location;
		this.Panel16.Name = "Panel16";
		System.Windows.Forms.Panel panel12 = this.Panel16;
		size = new System.Drawing.Size(0, 0);
		panel12.Size = size;
		this.Panel16.TabIndex = 14;
		this.Panel12.AutoSize = true;
		this.Panel12.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel13 = this.Panel12;
		location = new System.Drawing.Point(376, 60);
		panel13.Location = location;
		this.Panel12.Name = "Panel12";
		System.Windows.Forms.Panel panel14 = this.Panel12;
		size = new System.Drawing.Size(0, 0);
		panel14.Size = size;
		this.Panel12.TabIndex = 13;
		this.Panel13.AutoSize = true;
		this.Panel13.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel15 = this.Panel13;
		location = new System.Drawing.Point(376, 110);
		panel15.Location = location;
		this.Panel13.Name = "Panel13";
		System.Windows.Forms.Panel panel16 = this.Panel13;
		size = new System.Drawing.Size(0, 0);
		panel16.Size = size;
		this.Panel13.TabIndex = 12;
		this.Panel14.AutoSize = true;
		this.Panel14.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel17 = this.Panel14;
		location = new System.Drawing.Point(376, 85);
		panel17.Location = location;
		this.Panel14.Name = "Panel14";
		System.Windows.Forms.Panel panel18 = this.Panel14;
		size = new System.Drawing.Size(0, 0);
		panel18.Size = size;
		this.Panel14.TabIndex = 11;
		this.Panel15.AutoSize = true;
		this.Panel15.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel19 = this.Panel15;
		location = new System.Drawing.Point(376, 35);
		panel19.Location = location;
		this.Panel15.Name = "Panel15";
		System.Windows.Forms.Panel panel20 = this.Panel15;
		size = new System.Drawing.Size(0, 0);
		panel20.Size = size;
		this.Panel15.TabIndex = 10;
		this.Panel11.AutoSize = true;
		this.Panel11.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel21 = this.Panel11;
		location = new System.Drawing.Point(260, 60);
		panel21.Location = location;
		this.Panel11.Name = "Panel11";
		System.Windows.Forms.Panel panel22 = this.Panel11;
		size = new System.Drawing.Size(0, 0);
		panel22.Size = size;
		this.Panel11.TabIndex = 9;
		this.Panel10.AutoSize = true;
		this.Panel10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel23 = this.Panel10;
		location = new System.Drawing.Point(261, 110);
		panel23.Location = location;
		this.Panel10.Name = "Panel10";
		System.Windows.Forms.Panel panel24 = this.Panel10;
		size = new System.Drawing.Size(0, 0);
		panel24.Size = size;
		this.Panel10.TabIndex = 8;
		this.Panel22.AutoSize = true;
		this.Panel22.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel22.Controls.Add(this.Label6);
		this.Panel22.Controls.Add(this.myNumericUpDown_Statistics);
		this.Panel22.Controls.Add(this.myNumericUpDownTextBox_Statistics);
		this.Panel22.Controls.Add(this.Label7);
		System.Windows.Forms.Panel panel25 = this.Panel22;
		location = new System.Drawing.Point(10, 92);
		panel25.Location = location;
		this.Panel22.Name = "Panel22";
		System.Windows.Forms.Panel panel26 = this.Panel22;
		size = new System.Drawing.Size(221, 28);
		panel26.Size = size;
		this.Panel22.TabIndex = 7;
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.Color.Transparent;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(192, 8);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(26, 13);
		label8.Size = size;
		this.Label6.TabIndex = 7;
		this.Label6.Text = "min.";
		this.myNumericUpDown_Statistics.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox7 = this.myNumericUpDown_Statistics;
		location = new System.Drawing.Point(169, 4);
		pictureBox7.Location = location;
		this.myNumericUpDown_Statistics.Name = "myNumericUpDown_Statistics";
		System.Windows.Forms.PictureBox pictureBox8 = this.myNumericUpDown_Statistics;
		size = new System.Drawing.Size(21, 21);
		pictureBox8.Size = size;
		this.myNumericUpDown_Statistics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_Statistics.TabIndex = 6;
		this.myNumericUpDown_Statistics.TabStop = false;
		this.myNumericUpDownTextBox_Statistics.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_Statistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.myNumericUpDownTextBox_Statistics;
		location = new System.Drawing.Point(131, 5);
		textBox7.Location = location;
		this.myNumericUpDownTextBox_Statistics.MaxLength = 3;
		this.myNumericUpDownTextBox_Statistics.Name = "myNumericUpDownTextBox_Statistics";
		System.Windows.Forms.TextBox textBox8 = this.myNumericUpDownTextBox_Statistics;
		size = new System.Drawing.Size(35, 20);
		textBox8.Size = size;
		this.myNumericUpDownTextBox_Statistics.TabIndex = 5;
		this.Label7.AutoSize = true;
		this.Label7.BackColor = System.Drawing.Color.Transparent;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label7.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(5, 8);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(123, 13);
		label10.Size = size;
		this.Label7.TabIndex = 4;
		this.Label7.Text = "Statistics performed over";
		this.Panel3.AutoSize = true;
		this.Panel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel3.Controls.Add(this.myCheckBoxLabel_Minimized);
		this.Panel3.Controls.Add(this.myCheckBox_Minimized);
		System.Windows.Forms.Panel panel27 = this.Panel3;
		location = new System.Drawing.Point(10, 35);
		panel27.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel28 = this.Panel3;
		size = new System.Drawing.Size(106, 23);
		panel28.Size = size;
		this.Panel3.TabIndex = 5;
		this.myCheckBoxLabel_Minimized.AutoSize = true;
		this.myCheckBoxLabel_Minimized.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_Minimized.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label11 = this.myCheckBoxLabel_Minimized;
		location = new System.Drawing.Point(24, 5);
		label11.Location = location;
		this.myCheckBoxLabel_Minimized.Name = "myCheckBoxLabel_Minimized";
		System.Windows.Forms.Label label12 = this.myCheckBoxLabel_Minimized;
		size = new System.Drawing.Size(79, 14);
		label12.Size = size;
		this.myCheckBoxLabel_Minimized.TabIndex = 4;
		this.myCheckBoxLabel_Minimized.Text = "Start minimized";
		this.myCheckBox_Minimized.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_Minimized.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox9 = this.myCheckBox_Minimized;
		location = new System.Drawing.Point(3, 3);
		pictureBox9.Location = location;
		this.myCheckBox_Minimized.Name = "myCheckBox_Minimized";
		System.Windows.Forms.PictureBox pictureBox10 = this.myCheckBox_Minimized;
		size = new System.Drawing.Size(17, 17);
		pictureBox10.Size = size;
		this.myCheckBox_Minimized.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_Minimized.TabIndex = 3;
		this.myCheckBox_Minimized.TabStop = false;
		this.Panel9.AutoSize = true;
		this.Panel9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel29 = this.Panel9;
		location = new System.Drawing.Point(260, 85);
		panel29.Location = location;
		this.Panel9.Name = "Panel9";
		System.Windows.Forms.Panel panel30 = this.Panel9;
		size = new System.Drawing.Size(0, 0);
		panel30.Size = size;
		this.Panel9.TabIndex = 7;
		this.Panel5.AutoSize = true;
		this.Panel5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel31 = this.Panel5;
		location = new System.Drawing.Point(260, 10);
		panel31.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel32 = this.Panel5;
		size = new System.Drawing.Size(0, 0);
		panel32.Size = size;
		this.Panel5.TabIndex = 6;
		this.Panel7.AutoSize = true;
		this.Panel7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel7.Controls.Add(this.myCheckBoxLabel_EnableLED);
		this.Panel7.Controls.Add(this.myCheckBox_EnableLED);
		System.Windows.Forms.Panel panel33 = this.Panel7;
		location = new System.Drawing.Point(10, 151);
		panel33.Location = location;
		this.Panel7.Name = "Panel7";
		System.Windows.Forms.Panel panel34 = this.Panel7;
		size = new System.Drawing.Size(109, 23);
		panel34.Size = size;
		this.Panel7.TabIndex = 6;
		this.myCheckBoxLabel_EnableLED.AutoSize = true;
		this.myCheckBoxLabel_EnableLED.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_EnableLED.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label13 = this.myCheckBoxLabel_EnableLED;
		location = new System.Drawing.Point(24, 5);
		label13.Location = location;
		this.myCheckBoxLabel_EnableLED.Name = "myCheckBoxLabel_EnableLED";
		System.Windows.Forms.Label label14 = this.myCheckBoxLabel_EnableLED;
		size = new System.Drawing.Size(82, 14);
		label14.Size = size;
		this.myCheckBoxLabel_EnableLED.TabIndex = 4;
		this.myCheckBoxLabel_EnableLED.Text = "Disable Lighting";
		this.myCheckBox_EnableLED.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_EnableLED.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox11 = this.myCheckBox_EnableLED;
		location = new System.Drawing.Point(3, 3);
		pictureBox11.Location = location;
		this.myCheckBox_EnableLED.Name = "myCheckBox_EnableLED";
		System.Windows.Forms.PictureBox pictureBox12 = this.myCheckBox_EnableLED;
		size = new System.Drawing.Size(17, 17);
		pictureBox12.Size = size;
		this.myCheckBox_EnableLED.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_EnableLED.TabIndex = 3;
		this.myCheckBox_EnableLED.TabStop = false;
		this.Panel6.AutoSize = true;
		this.Panel6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel6.Controls.Add(this.Label30);
		this.Panel6.Controls.Add(this.myNumericUpDown_LogInterval);
		this.Panel6.Controls.Add(this.myNumericUpDownTextBox_LogInterval);
		this.Panel6.Controls.Add(this.myCheckBoxLabel_EnableLog);
		this.Panel6.Controls.Add(this.myCheckBox_EnableLog);
		System.Windows.Forms.Panel panel35 = this.Panel6;
		location = new System.Drawing.Point(10, 60);
		panel35.Location = location;
		this.Panel6.Name = "Panel6";
		System.Windows.Forms.Panel panel36 = this.Panel6;
		size = new System.Drawing.Size(205, 26);
		panel36.Size = size;
		this.Panel6.TabIndex = 6;
		this.Label30.AutoSize = true;
		this.Label30.BackColor = System.Drawing.Color.Transparent;
		this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label30.ForeColor = System.Drawing.SystemColors.ControlDark;
		System.Windows.Forms.Label label15 = this.Label30;
		location = new System.Drawing.Point(175, 5);
		label15.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label16 = this.Label30;
		size = new System.Drawing.Size(27, 13);
		label16.Size = size;
		this.Label30.TabIndex = 9;
		this.Label30.Text = "sec.";
		this.myNumericUpDown_LogInterval.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		this.myNumericUpDown_LogInterval.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox13 = this.myNumericUpDown_LogInterval;
		location = new System.Drawing.Point(152, 2);
		pictureBox13.Location = location;
		this.myNumericUpDown_LogInterval.Name = "myNumericUpDown_LogInterval";
		System.Windows.Forms.PictureBox pictureBox14 = this.myNumericUpDown_LogInterval;
		size = new System.Drawing.Size(21, 21);
		pictureBox14.Size = size;
		this.myNumericUpDown_LogInterval.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_LogInterval.TabIndex = 6;
		this.myNumericUpDown_LogInterval.TabStop = false;
		this.myNumericUpDownTextBox_LogInterval.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.myNumericUpDownTextBox_LogInterval.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myNumericUpDownTextBox_LogInterval.ForeColor = System.Drawing.SystemColors.ControlDark;
		System.Windows.Forms.TextBox textBox9 = this.myNumericUpDownTextBox_LogInterval;
		location = new System.Drawing.Point(113, 2);
		textBox9.Location = location;
		this.myNumericUpDownTextBox_LogInterval.MaxLength = 5;
		this.myNumericUpDownTextBox_LogInterval.Name = "myNumericUpDownTextBox_LogInterval";
		System.Windows.Forms.TextBox textBox10 = this.myNumericUpDownTextBox_LogInterval;
		size = new System.Drawing.Size(33, 20);
		textBox10.Size = size;
		this.myNumericUpDownTextBox_LogInterval.TabIndex = 3;
		this.myCheckBoxLabel_EnableLog.AutoSize = true;
		this.myCheckBoxLabel_EnableLog.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_EnableLog.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label17 = this.myCheckBoxLabel_EnableLog;
		location = new System.Drawing.Point(24, 5);
		label17.Location = location;
		this.myCheckBoxLabel_EnableLog.Name = "myCheckBoxLabel_EnableLog";
		System.Windows.Forms.Label label18 = this.myCheckBoxLabel_EnableLog;
		size = new System.Drawing.Size(87, 14);
		label18.Size = size;
		this.myCheckBoxLabel_EnableLog.TabIndex = 4;
		this.myCheckBoxLabel_EnableLog.Text = "Enable log every";
		this.myCheckBox_EnableLog.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_EnableLog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox15 = this.myCheckBox_EnableLog;
		location = new System.Drawing.Point(3, 3);
		pictureBox15.Location = location;
		this.myCheckBox_EnableLog.Name = "myCheckBox_EnableLog";
		System.Windows.Forms.PictureBox pictureBox16 = this.myCheckBox_EnableLog;
		size = new System.Drawing.Size(17, 17);
		pictureBox16.Size = size;
		this.myCheckBox_EnableLog.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_EnableLog.TabIndex = 3;
		this.myCheckBox_EnableLog.TabStop = false;
		this.Panel8.AutoSize = true;
		this.Panel8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel8.Controls.Add(this.myCheckBoxLabel_Startup);
		this.Panel8.Controls.Add(this.myCheckBox_Startup);
		System.Windows.Forms.Panel panel37 = this.Panel8;
		location = new System.Drawing.Point(118, 35);
		panel37.Location = location;
		this.Panel8.Name = "Panel8";
		System.Windows.Forms.Panel panel38 = this.Panel8;
		size = new System.Drawing.Size(109, 23);
		panel38.Size = size;
		this.Panel8.TabIndex = 6;
		this.myCheckBoxLabel_Startup.AutoSize = true;
		this.myCheckBoxLabel_Startup.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_Startup.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label19 = this.myCheckBoxLabel_Startup;
		location = new System.Drawing.Point(24, 5);
		label19.Location = location;
		this.myCheckBoxLabel_Startup.Name = "myCheckBoxLabel_Startup";
		System.Windows.Forms.Label label20 = this.myCheckBoxLabel_Startup;
		size = new System.Drawing.Size(82, 14);
		label20.Size = size;
		this.myCheckBoxLabel_Startup.TabIndex = 4;
		this.myCheckBoxLabel_Startup.Text = "Run on start-up";
		this.myCheckBox_Startup.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_Startup.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox17 = this.myCheckBox_Startup;
		location = new System.Drawing.Point(3, 3);
		pictureBox17.Location = location;
		this.myCheckBox_Startup.Name = "myCheckBox_Startup";
		System.Windows.Forms.PictureBox pictureBox18 = this.myCheckBox_Startup;
		size = new System.Drawing.Size(17, 17);
		pictureBox18.Size = size;
		this.myCheckBox_Startup.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_Startup.TabIndex = 3;
		this.myCheckBox_Startup.TabStop = false;
		this.Panel4.AutoSize = true;
		this.Panel4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel39 = this.Panel4;
		location = new System.Drawing.Point(260, 35);
		panel39.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel40 = this.Panel4;
		size = new System.Drawing.Size(0, 0);
		panel40.Size = size;
		this.Panel4.TabIndex = 6;
		this.Panel2.AutoSize = true;
		this.Panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel2.Controls.Add(this.myCheckBoxLabel_Fahrenheit);
		this.Panel2.Controls.Add(this.myCheckBox_Fahrenheit);
		System.Windows.Forms.Panel panel41 = this.Panel2;
		location = new System.Drawing.Point(10, 10);
		panel41.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel42 = this.Panel2;
		size = new System.Drawing.Size(134, 23);
		panel42.Size = size;
		this.Panel2.TabIndex = 4;
		this.myCheckBoxLabel_Fahrenheit.AutoSize = true;
		this.myCheckBoxLabel_Fahrenheit.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_Fahrenheit.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label21 = this.myCheckBoxLabel_Fahrenheit;
		location = new System.Drawing.Point(24, 5);
		label21.Location = location;
		this.myCheckBoxLabel_Fahrenheit.Name = "myCheckBoxLabel_Fahrenheit";
		System.Windows.Forms.Label label22 = this.myCheckBoxLabel_Fahrenheit;
		size = new System.Drawing.Size(107, 14);
		label22.Size = size;
		this.myCheckBoxLabel_Fahrenheit.TabIndex = 4;
		this.myCheckBoxLabel_Fahrenheit.Text = "Display in Fahrenheit";
		this.myCheckBox_Fahrenheit.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_Fahrenheit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox19 = this.myCheckBox_Fahrenheit;
		location = new System.Drawing.Point(3, 3);
		pictureBox19.Location = location;
		this.myCheckBox_Fahrenheit.Name = "myCheckBox_Fahrenheit";
		System.Windows.Forms.PictureBox pictureBox20 = this.myCheckBox_Fahrenheit;
		size = new System.Drawing.Size(17, 17);
		pictureBox20.Size = size;
		this.myCheckBox_Fahrenheit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_Fahrenheit.TabIndex = 3;
		this.myCheckBox_Fahrenheit.TabStop = false;
		this.myCheckBoxLabel_EnableLEDNotify.AutoSize = true;
		this.myCheckBoxLabel_EnableLEDNotify.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_EnableLEDNotify.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label23 = this.myCheckBoxLabel_EnableLEDNotify;
		location = new System.Drawing.Point(24, 5);
		label23.Location = location;
		this.myCheckBoxLabel_EnableLEDNotify.Name = "myCheckBoxLabel_EnableLEDNotify";
		System.Windows.Forms.Label label24 = this.myCheckBoxLabel_EnableLEDNotify;
		size = new System.Drawing.Size(147, 14);
		label24.Size = size;
		this.myCheckBoxLabel_EnableLEDNotify.TabIndex = 4;
		this.myCheckBoxLabel_EnableLEDNotify.Text = "Enable LED Alarm notification";
		this.myCheckBox_EnableLEDNotify.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_EnableLEDNotify.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox21 = this.myCheckBox_EnableLEDNotify;
		location = new System.Drawing.Point(3, 3);
		pictureBox21.Location = location;
		this.myCheckBox_EnableLEDNotify.Name = "myCheckBox_EnableLEDNotify";
		System.Windows.Forms.PictureBox pictureBox22 = this.myCheckBox_EnableLEDNotify;
		size = new System.Drawing.Size(17, 17);
		pictureBox22.Size = size;
		this.myCheckBox_EnableLEDNotify.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_EnableLEDNotify.TabIndex = 3;
		this.myCheckBox_EnableLEDNotify.TabStop = false;
		this.Label33.AutoSize = true;
		this.Label33.BackColor = System.Drawing.Color.Transparent;
		this.Label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label33.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label25 = this.Label33;
		location = new System.Drawing.Point(134, 8);
		label25.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label26 = this.Label33;
		size = new System.Drawing.Size(15, 13);
		label26.Size = size;
		this.Label33.TabIndex = 7;
		this.Label33.Text = "%";
		this.myNumericUpDown_LCDContrast.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox23 = this.myNumericUpDown_LCDContrast;
		location = new System.Drawing.Point(112, 4);
		pictureBox23.Location = location;
		this.myNumericUpDown_LCDContrast.Name = "myNumericUpDown_LCDContrast";
		System.Windows.Forms.PictureBox pictureBox24 = this.myNumericUpDown_LCDContrast;
		size = new System.Drawing.Size(21, 21);
		pictureBox24.Size = size;
		this.myNumericUpDown_LCDContrast.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_LCDContrast.TabIndex = 6;
		this.myNumericUpDown_LCDContrast.TabStop = false;
		this.myNumericUpDownTextBox_LCDContrast.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.myNumericUpDownTextBox_LCDContrast;
		location = new System.Drawing.Point(82, 5);
		textBox11.Location = location;
		this.myNumericUpDownTextBox_LCDContrast.Name = "myNumericUpDownTextBox_LCDContrast";
		System.Windows.Forms.TextBox textBox12 = this.myNumericUpDownTextBox_LCDContrast;
		size = new System.Drawing.Size(28, 20);
		textBox12.Size = size;
		this.myNumericUpDownTextBox_LCDContrast.TabIndex = 5;
		this.Label34.AutoSize = true;
		this.Label34.BackColor = System.Drawing.Color.Transparent;
		this.Label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label34.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label27 = this.Label34;
		location = new System.Drawing.Point(5, 8);
		label27.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label28 = this.Label34;
		size = new System.Drawing.Size(69, 13);
		label28.Size = size;
		this.Label34.TabIndex = 4;
		this.Label34.Text = "LCD contrast";
		this.Label31.AutoSize = true;
		this.Label31.BackColor = System.Drawing.Color.Transparent;
		this.Label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label31.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label29 = this.Label31;
		location = new System.Drawing.Point(134, 8);
		label29.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label30 = this.Label31;
		size = new System.Drawing.Size(15, 13);
		label30.Size = size;
		this.Label31.TabIndex = 7;
		this.Label31.Text = "%";
		this.myNumericUpDown_LCDBacklight.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox25 = this.myNumericUpDown_LCDBacklight;
		location = new System.Drawing.Point(112, 4);
		pictureBox25.Location = location;
		this.myNumericUpDown_LCDBacklight.Name = "myNumericUpDown_LCDBacklight";
		System.Windows.Forms.PictureBox pictureBox26 = this.myNumericUpDown_LCDBacklight;
		size = new System.Drawing.Size(21, 21);
		pictureBox26.Size = size;
		this.myNumericUpDown_LCDBacklight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_LCDBacklight.TabIndex = 6;
		this.myNumericUpDown_LCDBacklight.TabStop = false;
		this.myNumericUpDownTextBox_LCDBacklight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.myNumericUpDownTextBox_LCDBacklight;
		location = new System.Drawing.Point(82, 5);
		textBox13.Location = location;
		this.myNumericUpDownTextBox_LCDBacklight.Name = "myNumericUpDownTextBox_LCDBacklight";
		System.Windows.Forms.TextBox textBox14 = this.myNumericUpDownTextBox_LCDBacklight;
		size = new System.Drawing.Size(28, 20);
		textBox14.Size = size;
		this.myNumericUpDownTextBox_LCDBacklight.TabIndex = 5;
		this.Label32.AutoSize = true;
		this.Label32.BackColor = System.Drawing.Color.Transparent;
		this.Label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label32.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label31 = this.Label32;
		location = new System.Drawing.Point(5, 8);
		label31.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label32 = this.Label32;
		size = new System.Drawing.Size(74, 13);
		label32.Size = size;
		this.Label32.TabIndex = 4;
		this.Label32.Text = "LCD backlight";
		this.myTextBox_LCDUser2.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.myTextBox_LCDUser2;
		location = new System.Drawing.Point(24, 2);
		textBox15.Location = location;
		this.myTextBox_LCDUser2.Name = "myTextBox_LCDUser2";
		System.Windows.Forms.TextBox textBox16 = this.myTextBox_LCDUser2;
		size = new System.Drawing.Size(155, 20);
		textBox16.Size = size;
		this.myTextBox_LCDUser2.TabIndex = 4;
		this.myTextBox_LCDUser2.Text = "User text";
		this.myTextBox_LCDUser.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.myTextBox_LCDUser;
		location = new System.Drawing.Point(24, 2);
		textBox17.Location = location;
		this.myTextBox_LCDUser.Name = "myTextBox_LCDUser";
		System.Windows.Forms.TextBox textBox18 = this.myTextBox_LCDUser;
		size = new System.Drawing.Size(155, 20);
		textBox18.Size = size;
		this.myTextBox_LCDUser.TabIndex = 4;
		this.myTextBox_LCDUser.Text = "User text";
		this.myCheckBox_LCDUser.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox27 = this.myCheckBox_LCDUser;
		location = new System.Drawing.Point(3, 3);
		pictureBox27.Location = location;
		this.myCheckBox_LCDUser.Name = "myCheckBox_LCDUser";
		System.Windows.Forms.PictureBox pictureBox28 = this.myCheckBox_LCDUser;
		size = new System.Drawing.Size(17, 17);
		pictureBox28.Size = size;
		this.myCheckBox_LCDUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDUser.TabIndex = 3;
		this.myCheckBox_LCDUser.TabStop = false;
		this.myCheckBoxLabel_LCDF2.AutoSize = true;
		this.myCheckBoxLabel_LCDF2.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDF2.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label33 = this.myCheckBoxLabel_LCDF2;
		location = new System.Drawing.Point(24, 5);
		label33.Location = location;
		this.myCheckBoxLabel_LCDF2.Name = "myCheckBoxLabel_LCDF2";
		System.Windows.Forms.Label label34 = this.myCheckBoxLabel_LCDF2;
		size = new System.Drawing.Size(40, 14);
		label34.Size = size;
		this.myCheckBoxLabel_LCDF2.TabIndex = 4;
		this.myCheckBoxLabel_LCDF2.Text = "Fan #2";
		this.myCheckBox_LCDF2.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDF2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox29 = this.myCheckBox_LCDF2;
		location = new System.Drawing.Point(3, 3);
		pictureBox29.Location = location;
		this.myCheckBox_LCDF2.Name = "myCheckBox_LCDF2";
		System.Windows.Forms.PictureBox pictureBox30 = this.myCheckBox_LCDF2;
		size = new System.Drawing.Size(17, 17);
		pictureBox30.Size = size;
		this.myCheckBox_LCDF2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDF2.TabIndex = 3;
		this.myCheckBox_LCDF2.TabStop = false;
		this.myCheckBoxLabel_LCDF4.AutoSize = true;
		this.myCheckBoxLabel_LCDF4.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDF4.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label35 = this.myCheckBoxLabel_LCDF4;
		location = new System.Drawing.Point(24, 5);
		label35.Location = location;
		this.myCheckBoxLabel_LCDF4.Name = "myCheckBoxLabel_LCDF4";
		System.Windows.Forms.Label label36 = this.myCheckBoxLabel_LCDF4;
		size = new System.Drawing.Size(40, 14);
		label36.Size = size;
		this.myCheckBoxLabel_LCDF4.TabIndex = 4;
		this.myCheckBoxLabel_LCDF4.Text = "Fan #4";
		this.myCheckBox_LCDF4.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDF4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox31 = this.myCheckBox_LCDF4;
		location = new System.Drawing.Point(3, 3);
		pictureBox31.Location = location;
		this.myCheckBox_LCDF4.Name = "myCheckBox_LCDF4";
		System.Windows.Forms.PictureBox pictureBox32 = this.myCheckBox_LCDF4;
		size = new System.Drawing.Size(17, 17);
		pictureBox32.Size = size;
		this.myCheckBox_LCDF4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDF4.TabIndex = 3;
		this.myCheckBox_LCDF4.TabStop = false;
		this.myCheckBoxLabel_LCDF3.AutoSize = true;
		this.myCheckBoxLabel_LCDF3.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDF3.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label37 = this.myCheckBoxLabel_LCDF3;
		location = new System.Drawing.Point(24, 5);
		label37.Location = location;
		this.myCheckBoxLabel_LCDF3.Name = "myCheckBoxLabel_LCDF3";
		System.Windows.Forms.Label label38 = this.myCheckBoxLabel_LCDF3;
		size = new System.Drawing.Size(40, 14);
		label38.Size = size;
		this.myCheckBoxLabel_LCDF3.TabIndex = 4;
		this.myCheckBoxLabel_LCDF3.Text = "Fan #3";
		this.myCheckBox_LCDF3.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDF3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox33 = this.myCheckBox_LCDF3;
		location = new System.Drawing.Point(3, 3);
		pictureBox33.Location = location;
		this.myCheckBox_LCDF3.Name = "myCheckBox_LCDF3";
		System.Windows.Forms.PictureBox pictureBox34 = this.myCheckBox_LCDF3;
		size = new System.Drawing.Size(17, 17);
		pictureBox34.Size = size;
		this.myCheckBox_LCDF3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDF3.TabIndex = 3;
		this.myCheckBox_LCDF3.TabStop = false;
		this.myCheckBoxLabel_LCDF1.AutoSize = true;
		this.myCheckBoxLabel_LCDF1.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDF1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label39 = this.myCheckBoxLabel_LCDF1;
		location = new System.Drawing.Point(24, 5);
		label39.Location = location;
		this.myCheckBoxLabel_LCDF1.Name = "myCheckBoxLabel_LCDF1";
		System.Windows.Forms.Label label40 = this.myCheckBoxLabel_LCDF1;
		size = new System.Drawing.Size(40, 14);
		label40.Size = size;
		this.myCheckBoxLabel_LCDF1.TabIndex = 4;
		this.myCheckBoxLabel_LCDF1.Text = "Fan #1";
		this.myCheckBox_LCDF1.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDF1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox35 = this.myCheckBox_LCDF1;
		location = new System.Drawing.Point(3, 3);
		pictureBox35.Location = location;
		this.myCheckBox_LCDF1.Name = "myCheckBox_LCDF1";
		System.Windows.Forms.PictureBox pictureBox36 = this.myCheckBox_LCDF1;
		size = new System.Drawing.Size(17, 17);
		pictureBox36.Size = size;
		this.myCheckBox_LCDF1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDF1.TabIndex = 3;
		this.myCheckBox_LCDF1.TabStop = false;
		this.myCheckBoxLabel_LCDT2.AutoSize = true;
		this.myCheckBoxLabel_LCDT2.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDT2.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label41 = this.myCheckBoxLabel_LCDT2;
		location = new System.Drawing.Point(24, 5);
		label41.Location = location;
		this.myCheckBoxLabel_LCDT2.Name = "myCheckBoxLabel_LCDT2";
		System.Windows.Forms.Label label42 = this.myCheckBoxLabel_LCDT2;
		size = new System.Drawing.Size(83, 14);
		label42.Size = size;
		this.myCheckBoxLabel_LCDT2.TabIndex = 4;
		this.myCheckBoxLabel_LCDT2.Text = "Temperature #2";
		this.myCheckBox_LCDT2.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDT2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox37 = this.myCheckBox_LCDT2;
		location = new System.Drawing.Point(3, 3);
		pictureBox37.Location = location;
		this.myCheckBox_LCDT2.Name = "myCheckBox_LCDT2";
		System.Windows.Forms.PictureBox pictureBox38 = this.myCheckBox_LCDT2;
		size = new System.Drawing.Size(17, 17);
		pictureBox38.Size = size;
		this.myCheckBox_LCDT2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDT2.TabIndex = 3;
		this.myCheckBox_LCDT2.TabStop = false;
		this.myCheckBoxLabel_LCDT4.AutoSize = true;
		this.myCheckBoxLabel_LCDT4.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDT4.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label43 = this.myCheckBoxLabel_LCDT4;
		location = new System.Drawing.Point(24, 5);
		label43.Location = location;
		this.myCheckBoxLabel_LCDT4.Name = "myCheckBoxLabel_LCDT4";
		System.Windows.Forms.Label label44 = this.myCheckBoxLabel_LCDT4;
		size = new System.Drawing.Size(83, 14);
		label44.Size = size;
		this.myCheckBoxLabel_LCDT4.TabIndex = 4;
		this.myCheckBoxLabel_LCDT4.Text = "Temperature #4";
		this.myCheckBox_LCDT4.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDT4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox39 = this.myCheckBox_LCDT4;
		location = new System.Drawing.Point(3, 3);
		pictureBox39.Location = location;
		this.myCheckBox_LCDT4.Name = "myCheckBox_LCDT4";
		System.Windows.Forms.PictureBox pictureBox40 = this.myCheckBox_LCDT4;
		size = new System.Drawing.Size(17, 17);
		pictureBox40.Size = size;
		this.myCheckBox_LCDT4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDT4.TabIndex = 3;
		this.myCheckBox_LCDT4.TabStop = false;
		this.myCheckBoxLabel_LCDT3.AutoSize = true;
		this.myCheckBoxLabel_LCDT3.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDT3.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label45 = this.myCheckBoxLabel_LCDT3;
		location = new System.Drawing.Point(24, 5);
		label45.Location = location;
		this.myCheckBoxLabel_LCDT3.Name = "myCheckBoxLabel_LCDT3";
		System.Windows.Forms.Label label46 = this.myCheckBoxLabel_LCDT3;
		size = new System.Drawing.Size(83, 14);
		label46.Size = size;
		this.myCheckBoxLabel_LCDT3.TabIndex = 4;
		this.myCheckBoxLabel_LCDT3.Text = "Temperature #3";
		this.myCheckBox_LCDT3.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDT3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox41 = this.myCheckBox_LCDT3;
		location = new System.Drawing.Point(3, 3);
		pictureBox41.Location = location;
		this.myCheckBox_LCDT3.Name = "myCheckBox_LCDT3";
		System.Windows.Forms.PictureBox pictureBox42 = this.myCheckBox_LCDT3;
		size = new System.Drawing.Size(17, 17);
		pictureBox42.Size = size;
		this.myCheckBox_LCDT3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDT3.TabIndex = 3;
		this.myCheckBox_LCDT3.TabStop = false;
		this.myCheckBoxLabel_EnableLCD.AutoSize = true;
		this.myCheckBoxLabel_EnableLCD.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_EnableLCD.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label47 = this.myCheckBoxLabel_EnableLCD;
		location = new System.Drawing.Point(24, 5);
		label47.Location = location;
		this.myCheckBoxLabel_EnableLCD.Name = "myCheckBoxLabel_EnableLCD";
		System.Windows.Forms.Label label48 = this.myCheckBoxLabel_EnableLCD;
		size = new System.Drawing.Size(62, 14);
		label48.Size = size;
		this.myCheckBoxLabel_EnableLCD.TabIndex = 4;
		this.myCheckBoxLabel_EnableLCD.Text = "Enable LCD";
		this.myCheckBox_EnableLCD.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_EnableLCD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox43 = this.myCheckBox_EnableLCD;
		location = new System.Drawing.Point(3, 3);
		pictureBox43.Location = location;
		this.myCheckBox_EnableLCD.Name = "myCheckBox_EnableLCD";
		System.Windows.Forms.PictureBox pictureBox44 = this.myCheckBox_EnableLCD;
		size = new System.Drawing.Size(17, 17);
		pictureBox44.Size = size;
		this.myCheckBox_EnableLCD.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_EnableLCD.TabIndex = 3;
		this.myCheckBox_EnableLCD.TabStop = false;
		this.myCheckBoxLabel_LCDT1.AutoSize = true;
		this.myCheckBoxLabel_LCDT1.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myCheckBoxLabel_LCDT1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label49 = this.myCheckBoxLabel_LCDT1;
		location = new System.Drawing.Point(24, 5);
		label49.Location = location;
		this.myCheckBoxLabel_LCDT1.Name = "myCheckBoxLabel_LCDT1";
		System.Windows.Forms.Label label50 = this.myCheckBoxLabel_LCDT1;
		size = new System.Drawing.Size(83, 14);
		label50.Size = size;
		this.myCheckBoxLabel_LCDT1.TabIndex = 4;
		this.myCheckBoxLabel_LCDT1.Text = "Temperature #1";
		this.myCheckBox_LCDT1.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		this.myCheckBox_LCDT1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox45 = this.myCheckBox_LCDT1;
		location = new System.Drawing.Point(3, 3);
		pictureBox45.Location = location;
		this.myCheckBox_LCDT1.Name = "myCheckBox_LCDT1";
		System.Windows.Forms.PictureBox pictureBox46 = this.myCheckBox_LCDT1;
		size = new System.Drawing.Size(17, 17);
		pictureBox46.Size = size;
		this.myCheckBox_LCDT1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_LCDT1.TabIndex = 3;
		this.myCheckBox_LCDT1.TabStop = false;
		this.menuButton_capL.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_MenuButton_LeftCap;
		this.menuButton_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox47 = this.menuButton_capL;
		location = new System.Drawing.Point(592, 37);
		pictureBox47.Location = location;
		this.menuButton_capL.Name = "menuButton_capL";
		System.Windows.Forms.PictureBox pictureBox48 = this.menuButton_capL;
		size = new System.Drawing.Size(13, 25);
		pictureBox48.Size = size;
		this.menuButton_capL.TabIndex = 16;
		this.menuButton_capL.TabStop = false;
		this.menuButton_temperature.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_temperature.BackgroundImage = (System.Drawing.Image)resources.GetObject("menuButton_temperature.BackgroundImage");
		this.menuButton_temperature.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox49 = this.menuButton_temperature;
		location = new System.Drawing.Point(611, 37);
		pictureBox49.Location = location;
		this.menuButton_temperature.Name = "menuButton_temperature";
		System.Windows.Forms.PictureBox pictureBox50 = this.menuButton_temperature;
		size = new System.Drawing.Size(65, 25);
		pictureBox50.Size = size;
		this.menuButton_temperature.TabIndex = 17;
		this.menuButton_temperature.TabStop = false;
		this.menuButton_fanrpm.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_fanrpm.BackgroundImage = (System.Drawing.Image)resources.GetObject("menuButton_fanrpm.BackgroundImage");
		this.menuButton_fanrpm.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox51 = this.menuButton_fanrpm;
		location = new System.Drawing.Point(682, 37);
		pictureBox51.Location = location;
		this.menuButton_fanrpm.Name = "menuButton_fanrpm";
		System.Windows.Forms.PictureBox pictureBox52 = this.menuButton_fanrpm;
		size = new System.Drawing.Size(65, 25);
		pictureBox52.Size = size;
		this.menuButton_fanrpm.TabIndex = 18;
		this.menuButton_fanrpm.TabStop = false;
		this.menuButton_graphs.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_graphs.BackgroundImage = (System.Drawing.Image)resources.GetObject("menuButton_graphs.BackgroundImage");
		this.menuButton_graphs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox53 = this.menuButton_graphs;
		location = new System.Drawing.Point(753, 37);
		pictureBox53.Location = location;
		this.menuButton_graphs.Name = "menuButton_graphs";
		System.Windows.Forms.PictureBox pictureBox54 = this.menuButton_graphs;
		size = new System.Drawing.Size(65, 25);
		pictureBox54.Size = size;
		this.menuButton_graphs.TabIndex = 19;
		this.menuButton_graphs.TabStop = false;
		this.menuButton_settings.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_settings.BackgroundImage = (System.Drawing.Image)resources.GetObject("menuButton_settings.BackgroundImage");
		this.menuButton_settings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox55 = this.menuButton_settings;
		location = new System.Drawing.Point(966, 37);
		pictureBox55.Location = location;
		this.menuButton_settings.Name = "menuButton_settings";
		System.Windows.Forms.PictureBox pictureBox56 = this.menuButton_settings;
		size = new System.Drawing.Size(65, 25);
		pictureBox56.Size = size;
		this.menuButton_settings.TabIndex = 21;
		this.menuButton_settings.TabStop = false;
		this.menuButton_capR.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_MenuButton_RightCap;
		this.menuButton_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox57 = this.menuButton_capR;
		location = new System.Drawing.Point(1037, 37);
		pictureBox57.Location = location;
		this.menuButton_capR.Name = "menuButton_capR";
		System.Windows.Forms.PictureBox pictureBox58 = this.menuButton_capR;
		size = new System.Drawing.Size(13, 25);
		pictureBox58.Size = size;
		this.menuButton_capR.TabIndex = 22;
		this.menuButton_capR.TabStop = false;
		this.minimizeButton.BackColor = System.Drawing.Color.Transparent;
		this.minimizeButton.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_MinimizeButton;
		this.minimizeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox59 = this.minimizeButton;
		location = new System.Drawing.Point(637, 1);
		pictureBox59.Location = location;
		this.minimizeButton.Name = "minimizeButton";
		System.Windows.Forms.PictureBox pictureBox60 = this.minimizeButton;
		size = new System.Drawing.Size(20, 16);
		pictureBox60.Size = size;
		this.minimizeButton.TabIndex = 23;
		this.minimizeButton.TabStop = false;
		this.closeButton.BackColor = System.Drawing.Color.Transparent;
		this.closeButton.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_CloseButton;
		this.closeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox61 = this.closeButton;
		location = new System.Drawing.Point(663, 1);
		pictureBox61.Location = location;
		this.closeButton.Name = "closeButton";
		System.Windows.Forms.PictureBox pictureBox62 = this.closeButton;
		size = new System.Drawing.Size(20, 16);
		pictureBox62.Size = size;
		this.closeButton.TabIndex = 24;
		this.closeButton.TabStop = false;
		this.minimizeButton_capL.BackColor = System.Drawing.Color.Transparent;
		this.minimizeButton_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_CloseButton_LeftCap;
		this.minimizeButton_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox63 = this.minimizeButton_capL;
		location = new System.Drawing.Point(597, 1);
		pictureBox63.Location = location;
		this.minimizeButton_capL.Name = "minimizeButton_capL";
		System.Windows.Forms.PictureBox pictureBox64 = this.minimizeButton_capL;
		size = new System.Drawing.Size(9, 16);
		pictureBox64.Size = size;
		this.minimizeButton_capL.TabIndex = 25;
		this.minimizeButton_capL.TabStop = false;
		this.closeButton_capR.BackColor = System.Drawing.Color.Transparent;
		this.closeButton_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_CloseButton_RightCap;
		this.closeButton_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox65 = this.closeButton_capR;
		location = new System.Drawing.Point(689, 1);
		pictureBox65.Location = location;
		this.closeButton_capR.Name = "closeButton_capR";
		System.Windows.Forms.PictureBox pictureBox66 = this.closeButton_capR;
		size = new System.Drawing.Size(9, 16);
		pictureBox66.Size = size;
		this.closeButton_capR.TabIndex = 26;
		this.closeButton_capR.TabStop = false;
		this.menuButton_temperaturesettings.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_temperaturesettings.BackgroundImage = (System.Drawing.Image)resources.GetObject("menuButton_temperaturesettings.BackgroundImage");
		this.menuButton_temperaturesettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox67 = this.menuButton_temperaturesettings;
		location = new System.Drawing.Point(895, 37);
		pictureBox67.Location = location;
		this.menuButton_temperaturesettings.Name = "menuButton_temperaturesettings";
		System.Windows.Forms.PictureBox pictureBox68 = this.menuButton_temperaturesettings;
		size = new System.Drawing.Size(65, 25);
		pictureBox68.Size = size;
		this.menuButton_temperaturesettings.TabIndex = 27;
		this.menuButton_temperaturesettings.TabStop = false;
		this.menuButton_fansettings.BackColor = System.Drawing.Color.Transparent;
		this.menuButton_fansettings.BackgroundImage = (System.Drawing.Image)resources.GetObject("menuButton_fansettings.BackgroundImage");
		this.menuButton_fansettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox69 = this.menuButton_fansettings;
		location = new System.Drawing.Point(824, 37);
		pictureBox69.Location = location;
		this.menuButton_fansettings.Name = "menuButton_fansettings";
		System.Windows.Forms.PictureBox pictureBox70 = this.menuButton_fansettings;
		size = new System.Drawing.Size(65, 25);
		pictureBox70.Size = size;
		this.menuButton_fansettings.TabIndex = 28;
		this.menuButton_fansettings.TabStop = false;
		this.PanelTemperatureSettings.BackColor = System.Drawing.Color.DimGray;
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoButton_MB);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoButton_BIOS);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoButton_CPU);
		this.PanelTemperatureSettings.Controls.Add(this.InfoBoxmain);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoVGA_capR);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoButton_VGA);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoCPU_capL);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoVGA_capL);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoCPU_capR);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoBIOS_capL);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoSC_capR);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoBIOS_capR);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoButton_SC);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoMB_capL);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoSC_capL);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoMB_capR);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoOS_capL);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoOS_capR);
		this.PanelTemperatureSettings.Controls.Add(this.SysInfoButton_OS);
		System.Windows.Forms.Panel panelTemperatureSettings = this.PanelTemperatureSettings;
		location = new System.Drawing.Point(592, 478);
		panelTemperatureSettings.Location = location;
		this.PanelTemperatureSettings.Name = "PanelTemperatureSettings";
		System.Windows.Forms.Panel panelTemperatureSettings2 = this.PanelTemperatureSettings;
		size = new System.Drawing.Size(460, 293);
		panelTemperatureSettings2.Size = size;
		this.PanelTemperatureSettings.TabIndex = 29;
		this.SysInfoButton_MB.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoButton_MB.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_Motherboard;
		this.SysInfoButton_MB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoButton_MB = this.SysInfoButton_MB;
		location = new System.Drawing.Point(19, 84);
		sysInfoButton_MB.Location = location;
		this.SysInfoButton_MB.Name = "SysInfoButton_MB";
		System.Windows.Forms.PictureBox sysInfoButton_MB2 = this.SysInfoButton_MB;
		size = new System.Drawing.Size(65, 25);
		sysInfoButton_MB2.Size = size;
		this.SysInfoButton_MB.TabIndex = 48;
		this.SysInfoButton_MB.TabStop = false;
		this.SysInfoButton_BIOS.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoButton_BIOS.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_BIOS;
		this.SysInfoButton_BIOS.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoButton_BIOS = this.SysInfoButton_BIOS;
		location = new System.Drawing.Point(19, 45);
		sysInfoButton_BIOS.Location = location;
		this.SysInfoButton_BIOS.Name = "SysInfoButton_BIOS";
		System.Windows.Forms.PictureBox sysInfoButton_BIOS2 = this.SysInfoButton_BIOS;
		size = new System.Drawing.Size(65, 25);
		sysInfoButton_BIOS2.Size = size;
		this.SysInfoButton_BIOS.TabIndex = 45;
		this.SysInfoButton_BIOS.TabStop = false;
		this.SysInfoButton_CPU.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoButton_CPU.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_CPU;
		this.SysInfoButton_CPU.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoButton_CPU = this.SysInfoButton_CPU;
		location = new System.Drawing.Point(19, 6);
		sysInfoButton_CPU.Location = location;
		this.SysInfoButton_CPU.Name = "SysInfoButton_CPU";
		System.Windows.Forms.PictureBox sysInfoButton_CPU2 = this.SysInfoButton_CPU;
		size = new System.Drawing.Size(65, 25);
		sysInfoButton_CPU2.Size = size;
		this.SysInfoButton_CPU.TabIndex = 42;
		this.SysInfoButton_CPU.TabStop = false;
		this.InfoBoxmain.BackColor = System.Drawing.Color.Black;
		this.InfoBoxmain.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.InfoBoxmain.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.InfoBoxmain.ForeColor = System.Drawing.Color.White;
		this.InfoBoxmain.FormattingEnabled = true;
		this.InfoBoxmain.ItemHeight = 15;
		System.Windows.Forms.ListBox infoBoxmain = this.InfoBoxmain;
		location = new System.Drawing.Point(117, 6);
		infoBoxmain.Location = location;
		this.InfoBoxmain.Name = "InfoBoxmain";
		this.InfoBoxmain.SelectionMode = System.Windows.Forms.SelectionMode.None;
		System.Windows.Forms.ListBox infoBoxmain2 = this.InfoBoxmain;
		size = new System.Drawing.Size(319, 225);
		infoBoxmain2.Size = size;
		this.InfoBoxmain.TabIndex = 59;
		this.InfoBoxmain.TabStop = false;
		this.SysInfoVGA_capR.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoVGA_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_RightCap;
		this.SysInfoVGA_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoVGA_capR = this.SysInfoVGA_capR;
		location = new System.Drawing.Point(83, 201);
		sysInfoVGA_capR.Location = location;
		this.SysInfoVGA_capR.Name = "SysInfoVGA_capR";
		System.Windows.Forms.PictureBox sysInfoVGA_capR2 = this.SysInfoVGA_capR;
		size = new System.Drawing.Size(13, 25);
		sysInfoVGA_capR2.Size = size;
		this.SysInfoVGA_capR.TabIndex = 58;
		this.SysInfoVGA_capR.TabStop = false;
		this.SysInfoButton_VGA.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoButton_VGA.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_VGA;
		this.SysInfoButton_VGA.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoButton_VGA = this.SysInfoButton_VGA;
		location = new System.Drawing.Point(19, 201);
		sysInfoButton_VGA.Location = location;
		this.SysInfoButton_VGA.Name = "SysInfoButton_VGA";
		System.Windows.Forms.PictureBox sysInfoButton_VGA2 = this.SysInfoButton_VGA;
		size = new System.Drawing.Size(65, 25);
		sysInfoButton_VGA2.Size = size;
		this.SysInfoButton_VGA.TabIndex = 57;
		this.SysInfoButton_VGA.TabStop = false;
		this.SysInfoCPU_capL.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoCPU_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_LeftCap;
		this.SysInfoCPU_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoCPU_capL = this.SysInfoCPU_capL;
		location = new System.Drawing.Point(7, 6);
		sysInfoCPU_capL.Location = location;
		this.SysInfoCPU_capL.Name = "SysInfoCPU_capL";
		System.Windows.Forms.PictureBox sysInfoCPU_capL2 = this.SysInfoCPU_capL;
		size = new System.Drawing.Size(13, 25);
		sysInfoCPU_capL2.Size = size;
		this.SysInfoCPU_capL.TabIndex = 41;
		this.SysInfoCPU_capL.TabStop = false;
		this.SysInfoVGA_capL.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoVGA_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_LeftCap;
		this.SysInfoVGA_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoVGA_capL = this.SysInfoVGA_capL;
		location = new System.Drawing.Point(7, 201);
		sysInfoVGA_capL.Location = location;
		this.SysInfoVGA_capL.Name = "SysInfoVGA_capL";
		System.Windows.Forms.PictureBox sysInfoVGA_capL2 = this.SysInfoVGA_capL;
		size = new System.Drawing.Size(13, 25);
		sysInfoVGA_capL2.Size = size;
		this.SysInfoVGA_capL.TabIndex = 56;
		this.SysInfoVGA_capL.TabStop = false;
		this.SysInfoCPU_capR.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoCPU_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_RightCap;
		this.SysInfoCPU_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoCPU_capR = this.SysInfoCPU_capR;
		location = new System.Drawing.Point(83, 6);
		sysInfoCPU_capR.Location = location;
		this.SysInfoCPU_capR.Name = "SysInfoCPU_capR";
		System.Windows.Forms.PictureBox sysInfoCPU_capR2 = this.SysInfoCPU_capR;
		size = new System.Drawing.Size(13, 25);
		sysInfoCPU_capR2.Size = size;
		this.SysInfoCPU_capR.TabIndex = 43;
		this.SysInfoCPU_capR.TabStop = false;
		this.SysInfoBIOS_capL.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoBIOS_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_LeftCap;
		this.SysInfoBIOS_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoBIOS_capL = this.SysInfoBIOS_capL;
		location = new System.Drawing.Point(7, 45);
		sysInfoBIOS_capL.Location = location;
		this.SysInfoBIOS_capL.Name = "SysInfoBIOS_capL";
		System.Windows.Forms.PictureBox sysInfoBIOS_capL2 = this.SysInfoBIOS_capL;
		size = new System.Drawing.Size(13, 25);
		sysInfoBIOS_capL2.Size = size;
		this.SysInfoBIOS_capL.TabIndex = 44;
		this.SysInfoBIOS_capL.TabStop = false;
		this.SysInfoSC_capR.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoSC_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_RightCap;
		this.SysInfoSC_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoSC_capR = this.SysInfoSC_capR;
		location = new System.Drawing.Point(83, 162);
		sysInfoSC_capR.Location = location;
		this.SysInfoSC_capR.Name = "SysInfoSC_capR";
		System.Windows.Forms.PictureBox sysInfoSC_capR2 = this.SysInfoSC_capR;
		size = new System.Drawing.Size(13, 25);
		sysInfoSC_capR2.Size = size;
		this.SysInfoSC_capR.TabIndex = 55;
		this.SysInfoSC_capR.TabStop = false;
		this.SysInfoBIOS_capR.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoBIOS_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_RightCap;
		this.SysInfoBIOS_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoBIOS_capR = this.SysInfoBIOS_capR;
		location = new System.Drawing.Point(83, 45);
		sysInfoBIOS_capR.Location = location;
		this.SysInfoBIOS_capR.Name = "SysInfoBIOS_capR";
		System.Windows.Forms.PictureBox sysInfoBIOS_capR2 = this.SysInfoBIOS_capR;
		size = new System.Drawing.Size(13, 25);
		sysInfoBIOS_capR2.Size = size;
		this.SysInfoBIOS_capR.TabIndex = 46;
		this.SysInfoBIOS_capR.TabStop = false;
		this.SysInfoButton_SC.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoButton_SC.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_SoundCard;
		this.SysInfoButton_SC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoButton_SC = this.SysInfoButton_SC;
		location = new System.Drawing.Point(19, 162);
		sysInfoButton_SC.Location = location;
		this.SysInfoButton_SC.Name = "SysInfoButton_SC";
		System.Windows.Forms.PictureBox sysInfoButton_SC2 = this.SysInfoButton_SC;
		size = new System.Drawing.Size(65, 25);
		sysInfoButton_SC2.Size = size;
		this.SysInfoButton_SC.TabIndex = 54;
		this.SysInfoButton_SC.TabStop = false;
		this.SysInfoMB_capL.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoMB_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_LeftCap;
		this.SysInfoMB_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoMB_capL = this.SysInfoMB_capL;
		location = new System.Drawing.Point(7, 84);
		sysInfoMB_capL.Location = location;
		this.SysInfoMB_capL.Name = "SysInfoMB_capL";
		System.Windows.Forms.PictureBox sysInfoMB_capL2 = this.SysInfoMB_capL;
		size = new System.Drawing.Size(13, 25);
		sysInfoMB_capL2.Size = size;
		this.SysInfoMB_capL.TabIndex = 47;
		this.SysInfoMB_capL.TabStop = false;
		this.SysInfoSC_capL.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoSC_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_LeftCap;
		this.SysInfoSC_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoSC_capL = this.SysInfoSC_capL;
		location = new System.Drawing.Point(7, 162);
		sysInfoSC_capL.Location = location;
		this.SysInfoSC_capL.Name = "SysInfoSC_capL";
		System.Windows.Forms.PictureBox sysInfoSC_capL2 = this.SysInfoSC_capL;
		size = new System.Drawing.Size(13, 25);
		sysInfoSC_capL2.Size = size;
		this.SysInfoSC_capL.TabIndex = 53;
		this.SysInfoSC_capL.TabStop = false;
		this.SysInfoMB_capR.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoMB_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_RightCap;
		this.SysInfoMB_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoMB_capR = this.SysInfoMB_capR;
		location = new System.Drawing.Point(83, 84);
		sysInfoMB_capR.Location = location;
		this.SysInfoMB_capR.Name = "SysInfoMB_capR";
		System.Windows.Forms.PictureBox sysInfoMB_capR2 = this.SysInfoMB_capR;
		size = new System.Drawing.Size(13, 25);
		sysInfoMB_capR2.Size = size;
		this.SysInfoMB_capR.TabIndex = 49;
		this.SysInfoMB_capR.TabStop = false;
		this.SysInfoOS_capL.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoOS_capL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_LeftCap;
		this.SysInfoOS_capL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoOS_capL = this.SysInfoOS_capL;
		location = new System.Drawing.Point(7, 123);
		sysInfoOS_capL.Location = location;
		this.SysInfoOS_capL.Name = "SysInfoOS_capL";
		System.Windows.Forms.PictureBox sysInfoOS_capL2 = this.SysInfoOS_capL;
		size = new System.Drawing.Size(13, 25);
		sysInfoOS_capL2.Size = size;
		this.SysInfoOS_capL.TabIndex = 50;
		this.SysInfoOS_capL.TabStop = false;
		this.SysInfoOS_capR.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoOS_capR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_RightCap;
		this.SysInfoOS_capR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoOS_capR = this.SysInfoOS_capR;
		location = new System.Drawing.Point(83, 123);
		sysInfoOS_capR.Location = location;
		this.SysInfoOS_capR.Name = "SysInfoOS_capR";
		System.Windows.Forms.PictureBox sysInfoOS_capR2 = this.SysInfoOS_capR;
		size = new System.Drawing.Size(13, 25);
		sysInfoOS_capR2.Size = size;
		this.SysInfoOS_capR.TabIndex = 52;
		this.SysInfoOS_capR.TabStop = false;
		this.SysInfoButton_OS.BackColor = System.Drawing.Color.Transparent;
		this.SysInfoButton_OS.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SysInfoButton_OS;
		this.SysInfoButton_OS.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox sysInfoButton_OS = this.SysInfoButton_OS;
		location = new System.Drawing.Point(19, 123);
		sysInfoButton_OS.Location = location;
		this.SysInfoButton_OS.Name = "SysInfoButton_OS";
		System.Windows.Forms.PictureBox sysInfoButton_OS2 = this.SysInfoButton_OS;
		size = new System.Drawing.Size(65, 25);
		sysInfoButton_OS2.Size = size;
		this.SysInfoButton_OS.TabIndex = 51;
		this.SysInfoButton_OS.TabStop = false;
		this.PanelFWUpdate.BackColor = System.Drawing.Color.DimGray;
		this.PanelFWUpdate.Controls.Add(this.Label25);
		this.PanelFWUpdate.Controls.Add(this.Button_FW_LeftCap);
		this.PanelFWUpdate.Controls.Add(this.Button_FW_RightCap);
		this.PanelFWUpdate.Controls.Add(this.Button_FW_SetMode);
		System.Windows.Forms.Panel panelFWUpdate = this.PanelFWUpdate;
		location = new System.Drawing.Point(58, 404);
		panelFWUpdate.Location = location;
		this.PanelFWUpdate.Name = "PanelFWUpdate";
		System.Windows.Forms.Panel panelFWUpdate2 = this.PanelFWUpdate;
		size = new System.Drawing.Size(270, 325);
		panelFWUpdate2.Size = size;
		this.PanelFWUpdate.TabIndex = 34;
		this.Label25.BackColor = System.Drawing.Color.Transparent;
		this.Label25.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label51 = this.Label25;
		location = new System.Drawing.Point(30, 19);
		label51.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label52 = this.Label25;
		size = new System.Drawing.Size(380, 149);
		label52.Size = size;
		this.Label25.TabIndex = 21;
		this.Label25.Text = resources.GetString("Label25.Text");
		this.Button_FW_LeftCap.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_LeftCap;
		this.Button_FW_LeftCap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox button_FW_LeftCap = this.Button_FW_LeftCap;
		location = new System.Drawing.Point(11, 228);
		button_FW_LeftCap.Location = location;
		this.Button_FW_LeftCap.Name = "Button_FW_LeftCap";
		System.Windows.Forms.PictureBox button_FW_LeftCap2 = this.Button_FW_LeftCap;
		size = new System.Drawing.Size(9, 16);
		button_FW_LeftCap2.Size = size;
		this.Button_FW_LeftCap.TabIndex = 10;
		this.Button_FW_LeftCap.TabStop = false;
		this.Button_FW_RightCap.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_RightCap;
		this.Button_FW_RightCap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox button_FW_RightCap = this.Button_FW_RightCap;
		location = new System.Drawing.Point(87, 228);
		button_FW_RightCap.Location = location;
		this.Button_FW_RightCap.Name = "Button_FW_RightCap";
		System.Windows.Forms.PictureBox button_FW_RightCap2 = this.Button_FW_RightCap;
		size = new System.Drawing.Size(9, 16);
		button_FW_RightCap2.Size = size;
		this.Button_FW_RightCap.TabIndex = 9;
		this.Button_FW_RightCap.TabStop = false;
		this.Button_FW_SetMode.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Button_SetMode;
		this.Button_FW_SetMode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox button_FW_SetMode = this.Button_FW_SetMode;
		location = new System.Drawing.Point(21, 228);
		button_FW_SetMode.Location = location;
		this.Button_FW_SetMode.Name = "Button_FW_SetMode";
		System.Windows.Forms.PictureBox button_FW_SetMode2 = this.Button_FW_SetMode;
		size = new System.Drawing.Size(60, 16);
		button_FW_SetMode2.Size = size;
		this.Button_FW_SetMode.TabIndex = 8;
		this.Button_FW_SetMode.TabStop = false;
		this.Panel20.AutoSize = true;
		this.Panel20.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel20.Controls.Add(this.Label5);
		this.Panel20.Controls.Add(this.myNumericUpDown_TempStatistics);
		this.Panel20.Controls.Add(this.myNumericUpDownTextBox_TempStatistics);
		this.Panel20.Controls.Add(this.Label4);
		System.Windows.Forms.Panel panel43 = this.Panel20;
		location = new System.Drawing.Point(15, 16);
		panel43.Location = location;
		this.Panel20.Name = "Panel20";
		System.Windows.Forms.Panel panel44 = this.Panel20;
		size = new System.Drawing.Size(227, 43);
		panel44.Size = size;
		this.Panel20.TabIndex = 43;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label53 = this.Label5;
		location = new System.Drawing.Point(198, 6);
		label53.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label54 = this.Label5;
		size = new System.Drawing.Size(26, 14);
		label54.Size = size;
		this.Label5.TabIndex = 7;
		this.Label5.Text = "min.";
		this.myNumericUpDown_TempStatistics.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox71 = this.myNumericUpDown_TempStatistics;
		location = new System.Drawing.Point(172, 3);
		pictureBox71.Location = location;
		this.myNumericUpDown_TempStatistics.Name = "myNumericUpDown_TempStatistics";
		System.Windows.Forms.PictureBox pictureBox72 = this.myNumericUpDown_TempStatistics;
		size = new System.Drawing.Size(21, 21);
		pictureBox72.Size = size;
		this.myNumericUpDown_TempStatistics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_TempStatistics.TabIndex = 6;
		this.myNumericUpDown_TempStatistics.TabStop = false;
		this.myNumericUpDownTextBox_TempStatistics.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.myNumericUpDownTextBox_TempStatistics;
		location = new System.Drawing.Point(137, 20);
		textBox19.Location = location;
		this.myNumericUpDownTextBox_TempStatistics.Name = "myNumericUpDownTextBox_TempStatistics";
		System.Windows.Forms.TextBox textBox20 = this.myNumericUpDownTextBox_TempStatistics;
		size = new System.Drawing.Size(33, 20);
		textBox20.Size = size;
		this.myNumericUpDownTextBox_TempStatistics.TabIndex = 5;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label55 = this.Label4;
		location = new System.Drawing.Point(5, 7);
		label55.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label56 = this.Label4;
		size = new System.Drawing.Size(129, 14);
		label56.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Statistics performed over";
		this.subMenuButton_T2.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_T2.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_2;
		this.subMenuButton_T2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox73 = this.subMenuButton_T2;
		location = new System.Drawing.Point(281, 208);
		pictureBox73.Location = location;
		this.subMenuButton_T2.Name = "subMenuButton_T2";
		System.Windows.Forms.PictureBox pictureBox74 = this.subMenuButton_T2;
		size = new System.Drawing.Size(20, 16);
		pictureBox74.Size = size;
		this.subMenuButton_T2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_T2.TabIndex = 49;
		this.subMenuButton_T2.TabStop = false;
		this.subMenuButton_T1.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_T1.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_1;
		this.subMenuButton_T1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox75 = this.subMenuButton_T1;
		location = new System.Drawing.Point(255, 208);
		pictureBox75.Location = location;
		this.subMenuButton_T1.Name = "subMenuButton_T1";
		System.Windows.Forms.PictureBox pictureBox76 = this.subMenuButton_T1;
		size = new System.Drawing.Size(20, 16);
		pictureBox76.Size = size;
		this.subMenuButton_T1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_T1.TabIndex = 48;
		this.subMenuButton_T1.TabStop = false;
		this.subMenuButton_TCapR.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_TCapR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_RightCap;
		this.subMenuButton_TCapR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox77 = this.subMenuButton_TCapR;
		location = new System.Drawing.Point(359, 208);
		pictureBox77.Location = location;
		this.subMenuButton_TCapR.Name = "subMenuButton_TCapR";
		System.Windows.Forms.PictureBox pictureBox78 = this.subMenuButton_TCapR;
		size = new System.Drawing.Size(9, 16);
		pictureBox78.Size = size;
		this.subMenuButton_TCapR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_TCapR.TabIndex = 47;
		this.subMenuButton_TCapR.TabStop = false;
		this.subMenuButton_TCapL.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_TCapL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_LeftCap;
		this.subMenuButton_TCapL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox79 = this.subMenuButton_TCapL;
		location = new System.Drawing.Point(239, 208);
		pictureBox79.Location = location;
		this.subMenuButton_TCapL.Name = "subMenuButton_TCapL";
		System.Windows.Forms.PictureBox pictureBox80 = this.subMenuButton_TCapL;
		size = new System.Drawing.Size(9, 16);
		pictureBox80.Size = size;
		this.subMenuButton_TCapL.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_TCapL.TabIndex = 46;
		this.subMenuButton_TCapL.TabStop = false;
		this.Label17.AutoSize = true;
		this.Label17.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label17.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label57 = this.Label17;
		location = new System.Drawing.Point(24, 5);
		label57.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label58 = this.Label17;
		size = new System.Drawing.Size(113, 14);
		label58.Size = size;
		this.Label17.TabIndex = 4;
		this.Label17.Text = "Display in system tray";
		this.myCheckBox_DisplayInTaskbar.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		System.Windows.Forms.PictureBox pictureBox81 = this.myCheckBox_DisplayInTaskbar;
		location = new System.Drawing.Point(3, 3);
		pictureBox81.Location = location;
		this.myCheckBox_DisplayInTaskbar.Name = "myCheckBox_DisplayInTaskbar";
		System.Windows.Forms.PictureBox pictureBox82 = this.myCheckBox_DisplayInTaskbar;
		size = new System.Drawing.Size(17, 17);
		pictureBox82.Size = size;
		this.myCheckBox_DisplayInTaskbar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_DisplayInTaskbar.TabIndex = 3;
		this.myCheckBox_DisplayInTaskbar.TabStop = false;
		this.TextBox_TempName.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox_TempName = this.TextBox_TempName;
		location = new System.Drawing.Point(78, 3);
		textBox_TempName.Location = location;
		this.TextBox_TempName.Name = "TextBox_TempName";
		System.Windows.Forms.TextBox textBox_TempName2 = this.TextBox_TempName;
		size = new System.Drawing.Size(116, 20);
		textBox_TempName2.Size = size;
		this.TextBox_TempName.TabIndex = 2;
		this.subMenuButton_F2.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_F2.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_2;
		this.subMenuButton_F2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox83 = this.subMenuButton_F2;
		location = new System.Drawing.Point(53, 208);
		pictureBox83.Location = location;
		this.subMenuButton_F2.Name = "subMenuButton_F2";
		System.Windows.Forms.PictureBox pictureBox84 = this.subMenuButton_F2;
		size = new System.Drawing.Size(20, 16);
		pictureBox84.Size = size;
		this.subMenuButton_F2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_F2.TabIndex = 29;
		this.subMenuButton_F2.TabStop = false;
		this.subMenuButton_F1.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_F1.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_1;
		this.subMenuButton_F1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox85 = this.subMenuButton_F1;
		location = new System.Drawing.Point(27, 208);
		pictureBox85.Location = location;
		this.subMenuButton_F1.Name = "subMenuButton_F1";
		System.Windows.Forms.PictureBox pictureBox86 = this.subMenuButton_F1;
		size = new System.Drawing.Size(20, 16);
		pictureBox86.Size = size;
		this.subMenuButton_F1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_F1.TabIndex = 28;
		this.subMenuButton_F1.TabStop = false;
		this.subMenuButton_FCapR.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_FCapR.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_RightCap;
		this.subMenuButton_FCapR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox87 = this.subMenuButton_FCapR;
		location = new System.Drawing.Point(131, 208);
		pictureBox87.Location = location;
		this.subMenuButton_FCapR.Name = "subMenuButton_FCapR";
		System.Windows.Forms.PictureBox pictureBox88 = this.subMenuButton_FCapR;
		size = new System.Drawing.Size(9, 16);
		pictureBox88.Size = size;
		this.subMenuButton_FCapR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_FCapR.TabIndex = 27;
		this.subMenuButton_FCapR.TabStop = false;
		this.subMenuButton_FCapL.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_FCapL.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_LeftCap;
		this.subMenuButton_FCapL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox89 = this.subMenuButton_FCapL;
		location = new System.Drawing.Point(12, 208);
		pictureBox89.Location = location;
		this.subMenuButton_FCapL.Name = "subMenuButton_FCapL";
		System.Windows.Forms.PictureBox pictureBox90 = this.subMenuButton_FCapL;
		size = new System.Drawing.Size(9, 16);
		pictureBox90.Size = size;
		this.subMenuButton_FCapL.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_FCapL.TabIndex = 26;
		this.subMenuButton_FCapL.TabStop = false;
		this.TextBox_FanName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox_FanName = this.TextBox_FanName;
		location = new System.Drawing.Point(61, 3);
		textBox_FanName.Location = location;
		this.TextBox_FanName.Name = "TextBox_FanName";
		System.Windows.Forms.TextBox textBox_FanName2 = this.TextBox_FanName;
		size = new System.Drawing.Size(135, 20);
		textBox_FanName2.Size = size;
		this.TextBox_FanName.TabIndex = 2;
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.Color.Transparent;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label8.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label59 = this.Label8;
		location = new System.Drawing.Point(24, 5);
		label59.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label60 = this.Label8;
		size = new System.Drawing.Size(48, 13);
		label60.Size = size;
		this.Label8.TabIndex = 4;
		this.Label8.Text = "Fan OFF";
		this.myCheckBox_FanOFF.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		System.Windows.Forms.PictureBox pictureBox91 = this.myCheckBox_FanOFF;
		location = new System.Drawing.Point(3, 3);
		pictureBox91.Location = location;
		this.myCheckBox_FanOFF.Name = "myCheckBox_FanOFF";
		System.Windows.Forms.PictureBox pictureBox92 = this.myCheckBox_FanOFF;
		size = new System.Drawing.Size(17, 17);
		pictureBox92.Size = size;
		this.myCheckBox_FanOFF.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_FanOFF.TabIndex = 3;
		this.myCheckBox_FanOFF.TabStop = false;
		this.Slider_FanSpeed.BackFrame.BackColor = System.Drawing.Color.Transparent;
		this.Slider_FanSpeed.BackFrame.BackGradientEndColor = System.Drawing.Color.FromArgb(26, 59, 105);
		this.Slider_FanSpeed.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.Slider_FanSpeed.BackFrame.FrameColor = System.Drawing.Color.DarkGray;
		this.Slider_FanSpeed.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.Slider_FanSpeed.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.Rectangular;
		this.Slider_FanSpeed.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.None;
		this.Slider_FanSpeed.BackFrame.FrameWidth = 0f;
		this.Slider_FanSpeed.InternalBackgroundPaint = false;
		linearGauge3.BackFrame.BackColor = System.Drawing.Color.Transparent;
		linearGauge3.BackFrame.BackGradientEndColor = System.Drawing.Color.FromArgb(5, 100, 146);
		linearGauge3.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		linearGauge3.BackFrame.FrameColor = System.Drawing.Color.Silver;
		linearGauge3.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		linearGauge3.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.Rectangular;
		linearGauge3.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.Edged;
		linearGauge3.BackFrame.FrameWidth = 0f;
		linearGauge3.Location.X = 0f;
		linearGauge3.Location.Y = 0f;
		linearGauge3.Name = "Default";
		linearGauge3.Orientation = Dundas.Gauges.WinControl.GaugeOrientation.Horizontal;
		linearPointer.BorderWidth = 0;
		linearPointer.DistanceFromScale = 5f;
		linearPointer.FillColor = System.Drawing.Color.FromArgb(170, 170, 170);
		linearPointer.FillGradientEndColor = System.Drawing.Color.WhiteSmoke;
		linearPointer.Interactive = true;
		linearPointer.MarkerLength = 30f;
		linearPointer.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Wedge;
		linearPointer.Name = "Default";
		linearPointer.ShadowOffset = 0f;
		linearPointer.SnappingEnabled = true;
		linearPointer.SnappingInterval = 1.0;
		linearPointer.ThermometerBackColor = System.Drawing.Color.Empty;
		linearPointer.ThermometerBackGradientEndColor = System.Drawing.Color.Empty;
		linearPointer.Width = 15f;
		linearGauge3.Pointers.Add(linearPointer);
		linearScale.BorderColor = System.Drawing.Color.White;
		linearScale.EndMargin = 5f;
		linearScale.FillColor = System.Drawing.Color.White;
		linearScale.Interval = 10.0;
		linearScale.LabelStyle.DistanceFromScale = 0f;
		linearScale.LabelStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		linearScale.LabelStyle.FontUnit = Dundas.Gauges.WinControl.FontUnit.Default;
		linearScale.LabelStyle.TextColor = System.Drawing.Color.White;
		linearScale.MajorTickMark.BorderWidth = 0;
		linearScale.MajorTickMark.FillColor = System.Drawing.Color.White;
		linearScale.MajorTickMark.Placement = Dundas.Gauges.WinControl.Placement.Inside;
		linearScale.MajorTickMark.Shape = Dundas.Gauges.WinControl.MarkerStyle.None;
		linearScale.MajorTickMark.Width = 2f;
		linearScale.MinorTickMark.BorderWidth = 0;
		linearScale.MinorTickMark.DistanceFromScale = 5f;
		linearScale.MinorTickMark.FillColor = System.Drawing.Color.White;
		linearScale.MinorTickMark.Length = 10f;
		linearScale.MinorTickMark.Width = 1.5f;
		linearScale.Name = "Default";
		linearScale.ShadowOffset = 0f;
		linearScale.StartMargin = 5f;
		linearScale.Width = 0f;
		linearGauge3.Scales.Add(linearScale);
		linearGauge3.Size.Height = 100f;
		linearGauge3.Size.Width = 100f;
		this.Slider_FanSpeed.LinearGauges.Add(linearGauge3);
		Dundas.Gauges.WinControl.GaugeContainer slider_FanSpeed = this.Slider_FanSpeed;
		location = new System.Drawing.Point(495, 397);
		slider_FanSpeed.Location = location;
		this.Slider_FanSpeed.Name = "Slider_FanSpeed";
		Dundas.Gauges.WinControl.GaugeContainer slider_FanSpeed2 = this.Slider_FanSpeed;
		size = new System.Drawing.Size(224, 40);
		slider_FanSpeed2.Size = size;
		this.Slider_FanSpeed.TabIndex = 38;
		inputValue5.Name = "Default";
		this.Slider_FanSpeed.Values.Add(inputValue5);
		this.ModeKnob.AutoLayout = false;
		this.ModeKnob.BackColor = System.Drawing.Color.Transparent;
		this.ModeKnob.BackFrame.BackColor = System.Drawing.Color.Transparent;
		this.ModeKnob.BackFrame.BackGradientEndColor = System.Drawing.Color.Transparent;
		this.ModeKnob.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.ModeKnob.BackFrame.BorderColor = System.Drawing.Color.Transparent;
		this.ModeKnob.BackFrame.FrameColor = System.Drawing.Color.DarkGray;
		this.ModeKnob.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		this.ModeKnob.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.Rectangular;
		this.ModeKnob.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.None;
		this.ModeKnob.BackFrame.FrameWidth = 0f;
		circularGauge3.BackFrame.BackColor = System.Drawing.Color.Transparent;
		circularGauge3.BackFrame.BackGradientEndColor = System.Drawing.Color.Transparent;
		circularGauge3.BackFrame.BackGradientType = Dundas.Gauges.WinControl.GradientType.None;
		circularGauge3.BackFrame.BorderColor = System.Drawing.Color.Transparent;
		circularGauge3.BackFrame.FrameColor = System.Drawing.Color.Transparent;
		circularGauge3.BackFrame.FrameGradientEndColor = System.Drawing.Color.Transparent;
		circularGauge3.BackFrame.FrameGradientType = Dundas.Gauges.WinControl.GradientType.None;
		circularGauge3.BackFrame.FrameShape = Dundas.Gauges.WinControl.BackFrameShape.CustomCircular3;
		circularGauge3.BackFrame.FrameStyle = Dundas.Gauges.WinControl.BackFrameStyle.None;
		circularGauge3.BackFrame.FrameWidth = 0f;
		knob.BorderColor = System.Drawing.Color.DimGray;
		knob.CapFillColor = System.Drawing.Color.DimGray;
		knob.CapFillGradientEndColor = System.Drawing.Color.Black;
		knob.CapFillGradientType = Dundas.Gauges.WinControl.GradientType.Center;
		knob.CapShadowOffset = 1f;
		knob.CapWidth = 70f;
		knob.FillColor = System.Drawing.Color.DimGray;
		knob.FillGradientEndColor = System.Drawing.Color.Silver;
		knob.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
		knob.MarkerFillColor = System.Drawing.Color.White;
		knob.MarkerFillGradientType = Dundas.Gauges.WinControl.GradientType.None;
		knob.MarkerLength = 10f;
		knob.MarkerPosition = 40f;
		knob.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.Circle;
		knob.Name = "Default";
		knob.ShadowOffset = 0f;
		knob.SnappingEnabled = true;
		knob.SnappingInterval = 1.0;
		knob.Value = 1.0;
		knob.ValueSource = "Default";
		knob.Width = 85f;
		circularGauge3.Knobs.Add(knob);
		circularGauge3.Location.X = 50f;
		circularGauge3.Location.Y = 25f;
		circularGauge3.Name = "Default";
		circularGauge3.PivotPoint.X = 70f;
		circularGauge3.PivotPoint.Y = 50f;
		circularPointer9.BorderWidth = 0;
		circularPointer9.DistanceFromScale = 25f;
		circularPointer9.FillColor = System.Drawing.Color.Brown;
		circularPointer9.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
		circularPointer9.Interactive = true;
		circularPointer9.MarkerLength = 0f;
		circularPointer9.MarkerStyle = Dundas.Gauges.WinControl.MarkerStyle.None;
		circularPointer9.Name = "Default";
		circularPointer9.Placement = Dundas.Gauges.WinControl.Placement.Inside;
		circularPointer9.SnappingEnabled = true;
		circularPointer9.SnappingInterval = 1.0;
		circularPointer9.Type = Dundas.Gauges.WinControl.CircularPointerType.Marker;
		circularPointer9.Value = 1.0;
		circularPointer9.ValueSource = "Default";
		circularPointer9.Width = 0f;
		circularGauge3.Pointers.Add(circularPointer9);
		circularRange3.BorderColor = System.Drawing.Color.Gray;
		circularRange3.BorderWidth = 0;
		circularRange3.DistanceFromScale = 0f;
		circularRange3.EndValue = 80.0;
		circularRange3.EndWidth = 10f;
		circularRange3.FillColor = System.Drawing.Color.White;
		circularRange3.FillGradientEndColor = System.Drawing.Color.DimGray;
		circularRange3.Name = "Range";
		circularRange3.Placement = Dundas.Gauges.WinControl.Placement.Outside;
		circularRange3.StartValue = 0.0;
		circularRange3.StartWidth = 10f;
		circularGauge3.Ranges.Add(circularRange3);
		circularScale3.BorderColor = System.Drawing.Color.White;
		circularScale3.FillColor = System.Drawing.Color.White;
		circularScale3.Interval = 1.0;
		circularScale3.LabelStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20f);
		circularScale3.LabelStyle.Placement = Dundas.Gauges.WinControl.Placement.Outside;
		circularScale3.LabelStyle.TextColor = System.Drawing.Color.Transparent;
		circularScale3.MajorTickMark.BorderColor = System.Drawing.Color.FromArgb(60, 255, 255, 255);
		circularScale3.MajorTickMark.FillColor = System.Drawing.Color.DimGray;
		circularScale3.MajorTickMark.Length = 20f;
		circularScale3.MajorTickMark.Placement = Dundas.Gauges.WinControl.Placement.Outside;
		circularScale3.MajorTickMark.Shape = Dundas.Gauges.WinControl.MarkerStyle.Rectangle;
		circularScale3.MajorTickMark.Width = 2f;
		circularScale3.Maximum = 2.0;
		circularScale3.MinorTickMark.Length = 15f;
		circularScale3.MinorTickMark.Placement = Dundas.Gauges.WinControl.Placement.Outside;
		circularScale3.MinorTickMark.Visible = false;
		circularScale3.MinorTickMark.Width = 1f;
		circularScale3.Name = "Default";
		circularScale3.Radius = 35f;
		circularScale3.ShadowOffset = 0f;
		circularScale3.StartAngle = 45f;
		circularScale3.SweepAngle = 90f;
		circularScale3.Width = 0f;
		circularGauge3.Scales.Add(circularScale3);
		circularGauge3.Size.Height = 50f;
		circularGauge3.Size.Width = 50f;
		this.ModeKnob.CircularGauges.Add(circularGauge3);
		this.ModeKnob.InternalBackgroundPaint = false;
		gaugeLabel3.Angle = 360f;
		gaugeLabel3.BackColor = System.Drawing.Color.Empty;
		gaugeLabel3.BackGradientEndColor = System.Drawing.Color.Empty;
		gaugeLabel3.Font = new System.Drawing.Font("Arial", 15.75f, System.Drawing.FontStyle.Bold);
		gaugeLabel3.Location.X = 3.388476f;
		gaugeLabel3.Location.Y = 30.3125f;
		gaugeLabel3.Name = "Performance";
		gaugeLabel3.Parent = "";
		gaugeLabel3.Size.Height = 12f;
		gaugeLabel3.Size.Width = 66f;
		gaugeLabel3.Text = "";
		gaugeLabel3.TextAlignment = System.Drawing.ContentAlignment.TopRight;
		gaugeLabel3.TextColor = System.Drawing.Color.White;
		gaugeLabel4.Angle = 360f;
		gaugeLabel4.BackColor = System.Drawing.Color.Empty;
		gaugeLabel4.BackGradientEndColor = System.Drawing.Color.Empty;
		gaugeLabel4.Font = new System.Drawing.Font("Arial", 15.75f, System.Drawing.FontStyle.Bold);
		gaugeLabel4.Location.X = 13.78697f;
		gaugeLabel4.Location.Y = 44.09715f;
		gaugeLabel4.Name = "Silent";
		gaugeLabel4.Parent = "";
		gaugeLabel4.Size.Height = 12f;
		gaugeLabel4.Size.Width = 50f;
		gaugeLabel4.Text = "";
		gaugeLabel4.TextAlignment = System.Drawing.ContentAlignment.TopRight;
		gaugeLabel4.TextColor = System.Drawing.Color.White;
		gaugeLabel5.Angle = 360f;
		gaugeLabel5.BackColor = System.Drawing.Color.Empty;
		gaugeLabel5.BackGradientEndColor = System.Drawing.Color.Empty;
		gaugeLabel5.Font = new System.Drawing.Font("Arial", 15.75f, System.Drawing.FontStyle.Bold);
		gaugeLabel5.Location.X = 18.42466f;
		gaugeLabel5.Location.Y = 58.24736f;
		gaugeLabel5.Name = "User";
		gaugeLabel5.Parent = "";
		gaugeLabel5.Size.Height = 12f;
		gaugeLabel5.Size.Width = 50f;
		gaugeLabel5.Text = "";
		gaugeLabel5.TextAlignment = System.Drawing.ContentAlignment.TopRight;
		gaugeLabel5.TextColor = System.Drawing.Color.White;
		this.ModeKnob.Labels.Add(gaugeLabel3);
		this.ModeKnob.Labels.Add(gaugeLabel4);
		this.ModeKnob.Labels.Add(gaugeLabel5);
		Dundas.Gauges.WinControl.GaugeContainer modeKnob = this.ModeKnob;
		location = new System.Drawing.Point(318, -35);
		modeKnob.Location = location;
		this.ModeKnob.Name = "ModeKnob";
		Dundas.Gauges.WinControl.GaugeContainer modeKnob2 = this.ModeKnob;
		size = new System.Drawing.Size(150, 150);
		modeKnob2.Size = size;
		this.ModeKnob.TabIndex = 31;
		inputValue6.Name = "Default";
		inputValue6.Value = 1.0;
		this.ModeKnob.Values.Add(inputValue6);
		this.helpButton.BackColor = System.Drawing.Color.Transparent;
		this.helpButton.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_HelpButton;
		this.helpButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox93 = this.helpButton;
		location = new System.Drawing.Point(611, 1);
		pictureBox93.Location = location;
		this.helpButton.Name = "helpButton";
		System.Windows.Forms.PictureBox pictureBox94 = this.helpButton;
		size = new System.Drawing.Size(20, 16);
		pictureBox94.Size = size;
		this.helpButton.TabIndex = 33;
		this.helpButton.TabStop = false;
		this.Timer_LogEntry.Interval = 500;
		this.OpenFileDialog.FileName = "OpenFileDialog1";
		this.TimerButton.Interval = 150;
		this.Label11.AutoSize = true;
		this.Label11.BackColor = System.Drawing.Color.Transparent;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label11.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label61 = this.Label11;
		location = new System.Drawing.Point(5, 7);
		label61.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label62 = this.Label11;
		size = new System.Drawing.Size(10, 13);
		label62.Size = size;
		this.Label11.TabIndex = 4;
		this.Label11.Text = "I";
		this.myNumericUpDownTextBox_I.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.myNumericUpDownTextBox_I;
		location = new System.Drawing.Point(23, 3);
		textBox21.Location = location;
		this.myNumericUpDownTextBox_I.Name = "myNumericUpDownTextBox_I";
		System.Windows.Forms.TextBox textBox22 = this.myNumericUpDownTextBox_I;
		size = new System.Drawing.Size(35, 20);
		textBox22.Size = size;
		this.myNumericUpDownTextBox_I.TabIndex = 5;
		this.myNumericUpDown_I.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox95 = this.myNumericUpDown_I;
		location = new System.Drawing.Point(62, 2);
		pictureBox95.Location = location;
		this.myNumericUpDown_I.Name = "myNumericUpDown_I";
		System.Windows.Forms.PictureBox pictureBox96 = this.myNumericUpDown_I;
		size = new System.Drawing.Size(21, 21);
		pictureBox96.Size = size;
		this.myNumericUpDown_I.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_I.TabIndex = 6;
		this.myNumericUpDown_I.TabStop = false;
		this.Panel27.AutoSize = true;
		this.Panel27.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel27.Controls.Add(this.myNumericUpDown_I);
		this.Panel27.Controls.Add(this.myNumericUpDownTextBox_I);
		this.Panel27.Controls.Add(this.Label11);
		System.Windows.Forms.Panel panel45 = this.Panel27;
		location = new System.Drawing.Point(372, 471);
		panel45.Location = location;
		this.Panel27.Name = "Panel27";
		System.Windows.Forms.Panel panel46 = this.Panel27;
		size = new System.Drawing.Size(86, 26);
		panel46.Size = size;
		this.Panel27.TabIndex = 9;
		this.Label12.AutoSize = true;
		this.Label12.BackColor = System.Drawing.Color.Transparent;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label12.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label63 = this.Label12;
		location = new System.Drawing.Point(5, 7);
		label63.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label64 = this.Label12;
		size = new System.Drawing.Size(14, 13);
		label64.Size = size;
		this.Label12.TabIndex = 4;
		this.Label12.Text = "P";
		this.myNumericUpDownTextBox_P.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.myNumericUpDownTextBox_P;
		location = new System.Drawing.Point(24, 4);
		textBox23.Location = location;
		this.myNumericUpDownTextBox_P.Name = "myNumericUpDownTextBox_P";
		System.Windows.Forms.TextBox textBox24 = this.myNumericUpDownTextBox_P;
		size = new System.Drawing.Size(35, 20);
		textBox24.Size = size;
		this.myNumericUpDownTextBox_P.TabIndex = 5;
		this.myNumericUpDown_P.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox97 = this.myNumericUpDown_P;
		location = new System.Drawing.Point(63, 3);
		pictureBox97.Location = location;
		this.myNumericUpDown_P.Name = "myNumericUpDown_P";
		System.Windows.Forms.PictureBox pictureBox98 = this.myNumericUpDown_P;
		size = new System.Drawing.Size(21, 21);
		pictureBox98.Size = size;
		this.myNumericUpDown_P.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_P.TabIndex = 6;
		this.myNumericUpDown_P.TabStop = false;
		this.Panel26.AutoSize = true;
		this.Panel26.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel26.Controls.Add(this.myNumericUpDown_P);
		this.Panel26.Controls.Add(this.myNumericUpDownTextBox_P);
		this.Panel26.Controls.Add(this.Label12);
		System.Windows.Forms.Panel panel47 = this.Panel26;
		location = new System.Drawing.Point(371, 441);
		panel47.Location = location;
		this.Panel26.Name = "Panel26";
		System.Windows.Forms.Panel panel48 = this.Panel26;
		size = new System.Drawing.Size(87, 27);
		panel48.Size = size;
		this.Panel26.TabIndex = 8;
		this.Label13.AutoSize = true;
		this.Label13.BackColor = System.Drawing.Color.Transparent;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label13.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label65 = this.Label13;
		location = new System.Drawing.Point(3, 6);
		label65.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label66 = this.Label13;
		size = new System.Drawing.Size(15, 13);
		label66.Size = size;
		this.Label13.TabIndex = 4;
		this.Label13.Text = "D";
		this.myNumericUpDownTextBox_D.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.myNumericUpDownTextBox_D;
		location = new System.Drawing.Point(23, 3);
		textBox25.Location = location;
		this.myNumericUpDownTextBox_D.Name = "myNumericUpDownTextBox_D";
		System.Windows.Forms.TextBox textBox26 = this.myNumericUpDownTextBox_D;
		size = new System.Drawing.Size(35, 20);
		textBox26.Size = size;
		this.myNumericUpDownTextBox_D.TabIndex = 5;
		this.myNumericUpDown_D.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox99 = this.myNumericUpDown_D;
		location = new System.Drawing.Point(62, 3);
		pictureBox99.Location = location;
		this.myNumericUpDown_D.Name = "myNumericUpDown_D";
		System.Windows.Forms.PictureBox pictureBox100 = this.myNumericUpDown_D;
		size = new System.Drawing.Size(21, 21);
		pictureBox100.Size = size;
		this.myNumericUpDown_D.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_D.TabIndex = 6;
		this.myNumericUpDown_D.TabStop = false;
		this.Panel28.AutoSize = true;
		this.Panel28.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel28.Controls.Add(this.myNumericUpDown_D);
		this.Panel28.Controls.Add(this.myNumericUpDownTextBox_D);
		this.Panel28.Controls.Add(this.Label13);
		System.Windows.Forms.Panel panel49 = this.Panel28;
		location = new System.Drawing.Point(372, 499);
		panel49.Location = location;
		this.Panel28.Name = "Panel28";
		System.Windows.Forms.Panel panel50 = this.Panel28;
		size = new System.Drawing.Size(86, 27);
		panel50.Size = size;
		this.Panel28.TabIndex = 10;
		this.DemoText.AutoSize = true;
		this.DemoText.BackColor = System.Drawing.Color.Transparent;
		this.DemoText.Font = new System.Drawing.Font("Arial", 13f, System.Drawing.FontStyle.Bold);
		this.DemoText.ForeColor = System.Drawing.Color.DarkRed;
		System.Windows.Forms.Label demoText = this.DemoText;
		location = new System.Drawing.Point(170, 10);
		demoText.Location = location;
		System.Windows.Forms.Label demoText2 = this.DemoText;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		demoText2.Margin = margin;
		this.DemoText.Name = "DemoText";
		System.Windows.Forms.Label demoText3 = this.DemoText;
		size = new System.Drawing.Size(138, 21);
		demoText3.Size = size;
		this.DemoText.TabIndex = 4;
		this.DemoText.Text = "In Demo mode";
		this.LabelExtreme.BackColor = System.Drawing.Color.Transparent;
		this.LabelExtreme.Font = new System.Drawing.Font("Arial", 7.75f, System.Drawing.FontStyle.Bold);
		this.LabelExtreme.ForeColor = System.Drawing.Color.DimGray;
		System.Windows.Forms.Label labelExtreme = this.LabelExtreme;
		location = new System.Drawing.Point(373, 27);
		labelExtreme.Location = location;
		this.LabelExtreme.Name = "LabelExtreme";
		System.Windows.Forms.Label labelExtreme2 = this.LabelExtreme;
		size = new System.Drawing.Size(53, 12);
		labelExtreme2.Size = size;
		this.LabelExtreme.TabIndex = 39;
		this.LabelExtreme.Text = "Extreme";
		this.LabelExtreme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.LabelSilent.BackColor = System.Drawing.Color.Transparent;
		this.LabelSilent.Font = new System.Drawing.Font("Arial", 7.75f, System.Drawing.FontStyle.Bold);
		this.LabelSilent.ForeColor = System.Drawing.Color.DimGray;
		System.Windows.Forms.Label labelSilent = this.LabelSilent;
		location = new System.Drawing.Point(375, 44);
		labelSilent.Location = location;
		this.LabelSilent.Name = "LabelSilent";
		System.Windows.Forms.Label labelSilent2 = this.LabelSilent;
		size = new System.Drawing.Size(45, 12);
		labelSilent2.Size = size;
		this.LabelSilent.TabIndex = 40;
		this.LabelSilent.Text = "Silent";
		this.LabelSilent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.LabelUser.BackColor = System.Drawing.Color.Transparent;
		this.LabelUser.Font = new System.Drawing.Font("Arial", 7.75f, System.Drawing.FontStyle.Bold);
		this.LabelUser.ForeColor = System.Drawing.Color.DimGray;
		System.Windows.Forms.Label labelUser = this.LabelUser;
		location = new System.Drawing.Point(374, 61);
		labelUser.Location = location;
		this.LabelUser.Name = "LabelUser";
		System.Windows.Forms.Label labelUser2 = this.LabelUser;
		size = new System.Drawing.Size(51, 12);
		labelUser2.Size = size;
		this.LabelUser.TabIndex = 41;
		this.LabelUser.Text = "Custom";
		this.LabelUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.PanelFanSettings.BackColor = System.Drawing.Color.DimGray;
		this.PanelFanSettings.Controls.Add(this.GroupBoxNotification);
		this.PanelFanSettings.Controls.Add(this.GroupBoxFan);
		this.PanelFanSettings.Controls.Add(this.subMenuButton_Reset);
		this.PanelFanSettings.Controls.Add(this.subMenuButton_TempReset_RightCap);
		this.PanelFanSettings.Controls.Add(this.subMenuButton_TempReset_LeftCap);
		System.Windows.Forms.Panel panelFanSettings = this.PanelFanSettings;
		location = new System.Drawing.Point(12, 82);
		panelFanSettings.Location = location;
		this.PanelFanSettings.Name = "PanelFanSettings";
		System.Windows.Forms.Panel panelFanSettings2 = this.PanelFanSettings;
		size = new System.Drawing.Size(456, 243);
		panelFanSettings2.Size = size;
		this.PanelFanSettings.TabIndex = 42;
		this.GroupBoxNotification.Controls.Add(this.Panel24);
		this.GroupBoxNotification.Controls.Add(this.Panel32);
		this.GroupBoxNotification.Controls.Add(this.Panel21);
		this.GroupBoxNotification.Controls.Add(this.Panel33);
		this.GroupBoxNotification.Controls.Add(this.Panel19);
		this.GroupBoxNotification.Controls.Add(this.Panel1);
		this.GroupBoxNotification.Controls.Add(this.Panel17);
		this.GroupBoxNotification.Controls.Add(this.Panel25);
		System.Windows.Forms.GroupBox groupBoxNotification = this.GroupBoxNotification;
		location = new System.Drawing.Point(3, 120);
		groupBoxNotification.Location = location;
		this.GroupBoxNotification.Name = "GroupBoxNotification";
		System.Windows.Forms.GroupBox groupBoxNotification2 = this.GroupBoxNotification;
		size = new System.Drawing.Size(450, 122);
		groupBoxNotification2.Size = size;
		this.GroupBoxNotification.TabIndex = 57;
		this.GroupBoxNotification.TabStop = false;
		this.Panel24.AutoSize = true;
		this.Panel24.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel24.BackColor = System.Drawing.Color.Transparent;
		this.Panel24.Controls.Add(this.Panel30);
		this.Panel24.Controls.Add(this.Label_Notifications);
		System.Windows.Forms.Panel panel51 = this.Panel24;
		location = new System.Drawing.Point(98, 8);
		panel51.Location = location;
		System.Windows.Forms.Panel panel52 = this.Panel24;
		margin = new System.Windows.Forms.Padding(0);
		panel52.Margin = margin;
		this.Panel24.Name = "Panel24";
		System.Windows.Forms.Panel panel53 = this.Panel24;
		size = new System.Drawing.Size(181, 24);
		panel53.Size = size;
		this.Panel24.TabIndex = 44;
		this.Panel30.AutoSize = true;
		this.Panel30.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel30.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel54 = this.Panel30;
		location = new System.Drawing.Point(5, 5);
		panel54.Location = location;
		System.Windows.Forms.Panel panel55 = this.Panel30;
		margin = new System.Windows.Forms.Padding(0);
		panel55.Margin = margin;
		this.Panel30.Name = "Panel30";
		System.Windows.Forms.Panel panel56 = this.Panel30;
		size = new System.Drawing.Size(0, 0);
		panel56.Size = size;
		this.Panel30.TabIndex = 43;
		this.Label_Notifications.AutoSize = true;
		this.Label_Notifications.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label_Notifications.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label_Notifications = this.Label_Notifications;
		location = new System.Drawing.Point(76, 5);
		label_Notifications.Location = location;
		System.Windows.Forms.Label label_Notifications2 = this.Label_Notifications;
		margin = new System.Windows.Forms.Padding(0);
		label_Notifications2.Margin = margin;
		this.Label_Notifications.Name = "Label_Notifications";
		System.Windows.Forms.Label label_Notifications3 = this.Label_Notifications;
		size = new System.Drawing.Size(105, 19);
		label_Notifications3.Size = size;
		this.Label_Notifications.TabIndex = 3;
		this.Label_Notifications.Text = "Notifications";
		this.Panel32.AutoSize = true;
		this.Panel32.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel32.Controls.Add(this.Label19);
		this.Panel32.Controls.Add(this.myCheckBox_FanAlarmEnabled);
		System.Windows.Forms.Panel panel57 = this.Panel32;
		location = new System.Drawing.Point(241, 35);
		panel57.Location = location;
		this.Panel32.Name = "Panel32";
		System.Windows.Forms.Panel panel58 = this.Panel32;
		size = new System.Drawing.Size(178, 23);
		panel58.Size = size;
		this.Panel32.TabIndex = 41;
		this.Label19.AutoSize = true;
		this.Label19.BackColor = System.Drawing.Color.Transparent;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label19.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label67 = this.Label19;
		location = new System.Drawing.Point(24, 5);
		label67.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label68 = this.Label19;
		size = new System.Drawing.Size(151, 13);
		label68.Size = size;
		this.Label19.TabIndex = 4;
		this.Label19.Text = "Enable Fan Speed Notification";
		this.myCheckBox_FanAlarmEnabled.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		System.Windows.Forms.PictureBox pictureBox101 = this.myCheckBox_FanAlarmEnabled;
		location = new System.Drawing.Point(3, 3);
		pictureBox101.Location = location;
		this.myCheckBox_FanAlarmEnabled.Name = "myCheckBox_FanAlarmEnabled";
		System.Windows.Forms.PictureBox pictureBox102 = this.myCheckBox_FanAlarmEnabled;
		size = new System.Drawing.Size(17, 17);
		pictureBox102.Size = size;
		this.myCheckBox_FanAlarmEnabled.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_FanAlarmEnabled.TabIndex = 3;
		this.myCheckBox_FanAlarmEnabled.TabStop = false;
		this.Panel21.AutoSize = true;
		this.Panel21.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel21.BackColor = System.Drawing.Color.Transparent;
		this.Panel21.Controls.Add(this.Label28);
		this.Panel21.Controls.Add(this.Label3);
		this.Panel21.Controls.Add(this.myNumericUpDownTextBox_FanAlarmHysteresis);
		this.Panel21.Controls.Add(this.myNumericUpDown_FanAlarmHysteresis);
		System.Windows.Forms.Panel panel59 = this.Panel21;
		location = new System.Drawing.Point(241, 91);
		panel59.Location = location;
		System.Windows.Forms.Panel panel60 = this.Panel21;
		margin = new System.Windows.Forms.Padding(0);
		panel60.Margin = margin;
		this.Panel21.Name = "Panel21";
		System.Windows.Forms.Panel panel61 = this.Panel21;
		size = new System.Drawing.Size(194, 28);
		panel61.Size = size;
		this.Panel21.TabIndex = 39;
		this.Label28.AutoSize = true;
		this.Label28.BackColor = System.Drawing.Color.Transparent;
		this.Label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label28.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label69 = this.Label28;
		location = new System.Drawing.Point(141, 7);
		label69.Location = location;
		System.Windows.Forms.Label label70 = this.Label28;
		margin = new System.Windows.Forms.Padding(0);
		label70.Margin = margin;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label71 = this.Label28;
		size = new System.Drawing.Size(24, 13);
		label71.Size = size;
		this.Label28.TabIndex = 5;
		this.Label28.Text = "rpm";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label72 = this.Label3;
		location = new System.Drawing.Point(5, 6);
		label72.Location = location;
		System.Windows.Forms.Label label73 = this.Label3;
		margin = new System.Windows.Forms.Padding(0);
		label73.Margin = margin;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label74 = this.Label3;
		size = new System.Drawing.Size(55, 13);
		label74.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "Tolerance";
		this.myNumericUpDownTextBox_FanAlarmHysteresis.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_FanAlarmHysteresis.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.myNumericUpDownTextBox_FanAlarmHysteresis.ForeColor = System.Drawing.SystemColors.WindowText;
		System.Windows.Forms.TextBox textBox27 = this.myNumericUpDownTextBox_FanAlarmHysteresis;
		location = new System.Drawing.Point(103, 4);
		textBox27.Location = location;
		this.myNumericUpDownTextBox_FanAlarmHysteresis.MaxLength = 4;
		this.myNumericUpDownTextBox_FanAlarmHysteresis.Name = "myNumericUpDownTextBox_FanAlarmHysteresis";
		System.Windows.Forms.TextBox textBox28 = this.myNumericUpDownTextBox_FanAlarmHysteresis;
		size = new System.Drawing.Size(35, 20);
		textBox28.Size = size;
		this.myNumericUpDownTextBox_FanAlarmHysteresis.TabIndex = 2;
		this.myNumericUpDown_FanAlarmHysteresis.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox103 = this.myNumericUpDown_FanAlarmHysteresis;
		location = new System.Drawing.Point(170, 4);
		pictureBox103.Location = location;
		this.myNumericUpDown_FanAlarmHysteresis.Name = "myNumericUpDown_FanAlarmHysteresis";
		System.Windows.Forms.PictureBox pictureBox104 = this.myNumericUpDown_FanAlarmHysteresis;
		size = new System.Drawing.Size(21, 21);
		pictureBox104.Size = size;
		this.myNumericUpDown_FanAlarmHysteresis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_FanAlarmHysteresis.TabIndex = 1;
		this.myNumericUpDown_FanAlarmHysteresis.TabStop = false;
		this.Panel33.AutoSize = true;
		this.Panel33.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel33.Controls.Add(this.Label20);
		this.Panel33.Controls.Add(this.myCheckBox_TempAlarmEnabled);
		System.Windows.Forms.Panel panel62 = this.Panel33;
		location = new System.Drawing.Point(10, 35);
		panel62.Location = location;
		this.Panel33.Name = "Panel33";
		System.Windows.Forms.Panel panel63 = this.Panel33;
		size = new System.Drawing.Size(182, 23);
		panel63.Size = size;
		this.Panel33.TabIndex = 52;
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label20.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label75 = this.Label20;
		location = new System.Drawing.Point(25, 5);
		label75.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label76 = this.Label20;
		size = new System.Drawing.Size(154, 14);
		label76.Size = size;
		this.Label20.TabIndex = 4;
		this.Label20.Text = "Enable Liquid Temp Notification";
		this.myCheckBox_TempAlarmEnabled.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Checkbox;
		System.Windows.Forms.PictureBox pictureBox105 = this.myCheckBox_TempAlarmEnabled;
		location = new System.Drawing.Point(3, 3);
		pictureBox105.Location = location;
		this.myCheckBox_TempAlarmEnabled.Name = "myCheckBox_TempAlarmEnabled";
		System.Windows.Forms.PictureBox pictureBox106 = this.myCheckBox_TempAlarmEnabled;
		size = new System.Drawing.Size(17, 17);
		pictureBox106.Size = size;
		this.myCheckBox_TempAlarmEnabled.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myCheckBox_TempAlarmEnabled.TabIndex = 3;
		this.myCheckBox_TempAlarmEnabled.TabStop = false;
		this.Panel19.AutoSize = true;
		this.Panel19.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		System.Windows.Forms.Panel panel64 = this.Panel19;
		location = new System.Drawing.Point(10, 47);
		panel64.Location = location;
		this.Panel19.Name = "Panel19";
		System.Windows.Forms.Panel panel65 = this.Panel19;
		size = new System.Drawing.Size(0, 0);
		panel65.Size = size;
		this.Panel19.TabIndex = 45;
		this.Panel1.AutoSize = true;
		this.Panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.Controls.Add(this.labelAlarmON);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.myNumericUpDownTextBox_TempAlarmThreshold);
		this.Panel1.Controls.Add(this.myNumericUpDown_TempAlarmThreshold);
		System.Windows.Forms.Panel panel66 = this.Panel1;
		location = new System.Drawing.Point(10, 61);
		panel66.Location = location;
		System.Windows.Forms.Panel panel67 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel67.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel68 = this.Panel1;
		size = new System.Drawing.Size(199, 27);
		panel68.Size = size;
		this.Panel1.TabIndex = 41;
		this.labelAlarmON.AutoSize = true;
		this.labelAlarmON.BackColor = System.Drawing.Color.Transparent;
		this.labelAlarmON.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.labelAlarmON.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label77 = this.labelAlarmON;
		location = new System.Drawing.Point(153, 7);
		label77.Location = location;
		System.Windows.Forms.Label label78 = this.labelAlarmON;
		margin = new System.Windows.Forms.Padding(0);
		label78.Margin = margin;
		this.labelAlarmON.Name = "labelAlarmON";
		System.Windows.Forms.Label label79 = this.labelAlarmON;
		size = new System.Drawing.Size(18, 13);
		label79.Size = size;
		this.labelAlarmON.TabIndex = 5;
		this.labelAlarmON.Text = "°C";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label80 = this.Label1;
		location = new System.Drawing.Point(4, 5);
		label80.Location = location;
		System.Windows.Forms.Label label81 = this.Label1;
		margin = new System.Windows.Forms.Padding(0);
		label81.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label82 = this.Label1;
		size = new System.Drawing.Size(88, 14);
		label82.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "Notification Temp";
		this.myNumericUpDownTextBox_TempAlarmThreshold.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_TempAlarmThreshold.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox29 = this.myNumericUpDownTextBox_TempAlarmThreshold;
		location = new System.Drawing.Point(117, 3);
		textBox29.Location = location;
		this.myNumericUpDownTextBox_TempAlarmThreshold.MaxLength = 3;
		this.myNumericUpDownTextBox_TempAlarmThreshold.Name = "myNumericUpDownTextBox_TempAlarmThreshold";
		System.Windows.Forms.TextBox textBox30 = this.myNumericUpDownTextBox_TempAlarmThreshold;
		size = new System.Drawing.Size(35, 20);
		textBox30.Size = size;
		this.myNumericUpDownTextBox_TempAlarmThreshold.TabIndex = 2;
		this.myNumericUpDown_TempAlarmThreshold.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox107 = this.myNumericUpDown_TempAlarmThreshold;
		location = new System.Drawing.Point(175, 3);
		pictureBox107.Location = location;
		this.myNumericUpDown_TempAlarmThreshold.Name = "myNumericUpDown_TempAlarmThreshold";
		System.Windows.Forms.PictureBox pictureBox108 = this.myNumericUpDown_TempAlarmThreshold;
		size = new System.Drawing.Size(21, 21);
		pictureBox108.Size = size;
		this.myNumericUpDown_TempAlarmThreshold.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_TempAlarmThreshold.TabIndex = 1;
		this.myNumericUpDown_TempAlarmThreshold.TabStop = false;
		this.Panel17.AutoSize = true;
		this.Panel17.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel17.BackColor = System.Drawing.Color.Transparent;
		this.Panel17.Controls.Add(this.labelAlarmOFF);
		this.Panel17.Controls.Add(this.Label16);
		this.Panel17.Controls.Add(this.myNumericUpDownTextBox_TempDelay);
		this.Panel17.Controls.Add(this.myNumericUpDown_TempDelay);
		System.Windows.Forms.Panel panel69 = this.Panel17;
		location = new System.Drawing.Point(10, 91);
		panel69.Location = location;
		System.Windows.Forms.Panel panel70 = this.Panel17;
		margin = new System.Windows.Forms.Padding(0);
		panel70.Margin = margin;
		this.Panel17.Name = "Panel17";
		System.Windows.Forms.Panel panel71 = this.Panel17;
		size = new System.Drawing.Size(199, 27);
		panel71.Size = size;
		this.Panel17.TabIndex = 44;
		this.labelAlarmOFF.AutoSize = true;
		this.labelAlarmOFF.BackColor = System.Drawing.Color.Transparent;
		this.labelAlarmOFF.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.labelAlarmOFF.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label83 = this.labelAlarmOFF;
		location = new System.Drawing.Point(153, 7);
		label83.Location = location;
		System.Windows.Forms.Label label84 = this.labelAlarmOFF;
		margin = new System.Windows.Forms.Padding(0);
		label84.Margin = margin;
		this.labelAlarmOFF.Name = "labelAlarmOFF";
		System.Windows.Forms.Label label85 = this.labelAlarmOFF;
		size = new System.Drawing.Size(18, 13);
		label85.Size = size;
		this.labelAlarmOFF.TabIndex = 5;
		this.labelAlarmOFF.Text = "°C";
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label16.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label86 = this.Label16;
		location = new System.Drawing.Point(4, 5);
		label86.Location = location;
		System.Windows.Forms.Label label87 = this.Label16;
		margin = new System.Windows.Forms.Padding(0);
		label87.Margin = margin;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label88 = this.Label16;
		size = new System.Drawing.Size(54, 14);
		label88.Size = size;
		this.Label16.TabIndex = 3;
		this.Label16.Text = "Tolerance";
		this.myNumericUpDownTextBox_TempDelay.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_TempDelay.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox31 = this.myNumericUpDownTextBox_TempDelay;
		location = new System.Drawing.Point(117, 3);
		textBox31.Location = location;
		this.myNumericUpDownTextBox_TempDelay.MaxLength = 3;
		this.myNumericUpDownTextBox_TempDelay.Name = "myNumericUpDownTextBox_TempDelay";
		System.Windows.Forms.TextBox textBox32 = this.myNumericUpDownTextBox_TempDelay;
		size = new System.Drawing.Size(35, 20);
		textBox32.Size = size;
		this.myNumericUpDownTextBox_TempDelay.TabIndex = 2;
		this.myNumericUpDown_TempDelay.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox109 = this.myNumericUpDown_TempDelay;
		location = new System.Drawing.Point(175, 3);
		pictureBox109.Location = location;
		this.myNumericUpDown_TempDelay.Name = "myNumericUpDown_TempDelay";
		System.Windows.Forms.PictureBox pictureBox110 = this.myNumericUpDown_TempDelay;
		size = new System.Drawing.Size(21, 21);
		pictureBox110.Size = size;
		this.myNumericUpDown_TempDelay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_TempDelay.TabIndex = 1;
		this.myNumericUpDown_TempDelay.TabStop = false;
		this.Panel25.AutoSize = true;
		this.Panel25.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel25.BackColor = System.Drawing.Color.Transparent;
		this.Panel25.Controls.Add(this.Label24);
		this.Panel25.Controls.Add(this.Label10);
		this.Panel25.Controls.Add(this.myNumericUpDownTextBox_FanAlarmThreshold);
		this.Panel25.Controls.Add(this.myNumericUpDown_FanAlarmThreshold);
		System.Windows.Forms.Panel panel72 = this.Panel25;
		location = new System.Drawing.Point(241, 61);
		panel72.Location = location;
		System.Windows.Forms.Panel panel73 = this.Panel25;
		margin = new System.Windows.Forms.Padding(0);
		panel73.Margin = margin;
		this.Panel25.Name = "Panel25";
		System.Windows.Forms.Panel panel74 = this.Panel25;
		size = new System.Drawing.Size(194, 28);
		panel74.Size = size;
		this.Panel25.TabIndex = 4;
		this.Label24.AutoSize = true;
		this.Label24.BackColor = System.Drawing.Color.Transparent;
		this.Label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label24.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label89 = this.Label24;
		location = new System.Drawing.Point(141, 7);
		label89.Location = location;
		System.Windows.Forms.Label label90 = this.Label24;
		margin = new System.Windows.Forms.Padding(0);
		label90.Margin = margin;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label91 = this.Label24;
		size = new System.Drawing.Size(24, 13);
		label91.Size = size;
		this.Label24.TabIndex = 4;
		this.Label24.Text = "rpm";
		this.Label10.AutoSize = true;
		this.Label10.BackColor = System.Drawing.Color.Transparent;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label92 = this.Label10;
		location = new System.Drawing.Point(5, 6);
		label92.Location = location;
		System.Windows.Forms.Label label93 = this.Label10;
		margin = new System.Windows.Forms.Padding(0);
		label93.Margin = margin;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label94 = this.Label10;
		size = new System.Drawing.Size(94, 13);
		label94.Size = size;
		this.Label10.TabIndex = 3;
		this.Label10.Text = "Notification Speed";
		this.myNumericUpDownTextBox_FanAlarmThreshold.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_FanAlarmThreshold.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox33 = this.myNumericUpDownTextBox_FanAlarmThreshold;
		location = new System.Drawing.Point(103, 4);
		textBox33.Location = location;
		this.myNumericUpDownTextBox_FanAlarmThreshold.MaxLength = 4;
		this.myNumericUpDownTextBox_FanAlarmThreshold.Name = "myNumericUpDownTextBox_FanAlarmThreshold";
		System.Windows.Forms.TextBox textBox34 = this.myNumericUpDownTextBox_FanAlarmThreshold;
		size = new System.Drawing.Size(35, 20);
		textBox34.Size = size;
		this.myNumericUpDownTextBox_FanAlarmThreshold.TabIndex = 2;
		this.myNumericUpDown_FanAlarmThreshold.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox111 = this.myNumericUpDown_FanAlarmThreshold;
		location = new System.Drawing.Point(170, 4);
		pictureBox111.Location = location;
		this.myNumericUpDown_FanAlarmThreshold.Name = "myNumericUpDown_FanAlarmThreshold";
		System.Windows.Forms.PictureBox pictureBox112 = this.myNumericUpDown_FanAlarmThreshold;
		size = new System.Drawing.Size(21, 21);
		pictureBox112.Size = size;
		this.myNumericUpDown_FanAlarmThreshold.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_FanAlarmThreshold.TabIndex = 1;
		this.myNumericUpDown_FanAlarmThreshold.TabStop = false;
		this.GroupBoxFan.Controls.Add(this.Panel41);
		this.GroupBoxFan.Controls.Add(this.Panel39);
		this.GroupBoxFan.Controls.Add(this.Panel40);
		this.GroupBoxFan.Controls.Add(this.Panel29);
		this.GroupBoxFan.Controls.Add(this.Panel31);
		this.GroupBoxFan.Controls.Add(this.Panel18);
		System.Windows.Forms.GroupBox groupBoxFan = this.GroupBoxFan;
		location = new System.Drawing.Point(3, -4);
		groupBoxFan.Location = location;
		this.GroupBoxFan.Name = "GroupBoxFan";
		System.Windows.Forms.GroupBox groupBoxFan2 = this.GroupBoxFan;
		size = new System.Drawing.Size(450, 122);
		groupBoxFan2.Size = size;
		this.GroupBoxFan.TabIndex = 56;
		this.GroupBoxFan.TabStop = false;
		this.Panel41.AutoSize = true;
		this.Panel41.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel41.Controls.Add(this.Label35);
		this.Panel41.Controls.Add(this.PictureBox3);
		this.Panel41.Controls.Add(this.TextBox3);
		this.Panel41.Controls.Add(this.Label_MinFanSpeed);
		System.Windows.Forms.Panel panel75 = this.Panel41;
		location = new System.Drawing.Point(241, 33);
		panel75.Location = location;
		this.Panel41.Name = "Panel41";
		System.Windows.Forms.Panel panel76 = this.Panel41;
		size = new System.Drawing.Size(199, 27);
		panel76.Size = size;
		this.Panel41.TabIndex = 12;
		this.Panel41.Visible = false;
		this.Label35.AutoSize = true;
		this.Label35.BackColor = System.Drawing.Color.Transparent;
		this.Label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label35.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label95 = this.Label35;
		location = new System.Drawing.Point(157, 7);
		label95.Location = location;
		System.Windows.Forms.Label label96 = this.Label35;
		margin = new System.Windows.Forms.Padding(0);
		label96.Margin = margin;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label97 = this.Label35;
		size = new System.Drawing.Size(15, 13);
		label97.Size = size;
		this.Label35.TabIndex = 7;
		this.Label35.Text = "%";
		this.PictureBox3.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox113 = this.PictureBox3;
		location = new System.Drawing.Point(175, 3);
		pictureBox113.Location = location;
		this.PictureBox3.Name = "PictureBox3";
		System.Windows.Forms.PictureBox pictureBox114 = this.PictureBox3;
		size = new System.Drawing.Size(21, 21);
		pictureBox114.Size = size;
		this.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.PictureBox3.TabIndex = 6;
		this.PictureBox3.TabStop = false;
		this.TextBox3.BackColor = System.Drawing.SystemColors.Window;
		this.TextBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox35 = this.TextBox3;
		location = new System.Drawing.Point(121, 4);
		textBox35.Location = location;
		this.TextBox3.MaxLength = 3;
		this.TextBox3.Name = "TextBox3";
		this.TextBox3.ReadOnly = true;
		System.Windows.Forms.TextBox textBox36 = this.TextBox3;
		size = new System.Drawing.Size(35, 20);
		textBox36.Size = size;
		this.TextBox3.TabIndex = 5;
		this.Label_MinFanSpeed.AutoSize = true;
		this.Label_MinFanSpeed.BackColor = System.Drawing.Color.Transparent;
		this.Label_MinFanSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label_MinFanSpeed.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label_MinFanSpeed = this.Label_MinFanSpeed;
		location = new System.Drawing.Point(5, 7);
		label_MinFanSpeed.Location = location;
		this.Label_MinFanSpeed.Name = "Label_MinFanSpeed";
		System.Windows.Forms.Label label_MinFanSpeed2 = this.Label_MinFanSpeed;
		size = new System.Drawing.Size(79, 13);
		label_MinFanSpeed2.Size = size;
		this.Label_MinFanSpeed.TabIndex = 4;
		this.Label_MinFanSpeed.Text = "Min Fan Speed";
		this.Panel39.AutoSize = true;
		this.Panel39.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel39.Controls.Add(this.Label9);
		this.Panel39.Controls.Add(this.PictureBox1);
		this.Panel39.Controls.Add(this.TextBox1);
		this.Panel39.Controls.Add(this.LabelFanRampSpeed);
		System.Windows.Forms.Panel panel77 = this.Panel39;
		location = new System.Drawing.Point(241, 62);
		panel77.Location = location;
		this.Panel39.Name = "Panel39";
		System.Windows.Forms.Panel panel78 = this.Panel39;
		size = new System.Drawing.Size(199, 27);
		panel78.Size = size;
		this.Panel39.TabIndex = 41;
		this.Panel39.Visible = false;
		this.Label9.AutoSize = true;
		this.Label9.BackColor = System.Drawing.Color.Transparent;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label98 = this.Label9;
		location = new System.Drawing.Point(157, 7);
		label98.Location = location;
		System.Windows.Forms.Label label99 = this.Label9;
		margin = new System.Windows.Forms.Padding(0);
		label99.Margin = margin;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label100 = this.Label9;
		size = new System.Drawing.Size(15, 13);
		label100.Size = size;
		this.Label9.TabIndex = 7;
		this.Label9.Text = "%";
		this.PictureBox1.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox115 = this.PictureBox1;
		location = new System.Drawing.Point(175, 3);
		pictureBox115.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox116 = this.PictureBox1;
		size = new System.Drawing.Size(21, 21);
		pictureBox116.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.PictureBox1.TabIndex = 6;
		this.PictureBox1.TabStop = false;
		this.TextBox1.BackColor = System.Drawing.SystemColors.Window;
		this.TextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox37 = this.TextBox1;
		location = new System.Drawing.Point(121, 4);
		textBox37.Location = location;
		this.TextBox1.MaxLength = 3;
		this.TextBox1.Name = "TextBox1";
		this.TextBox1.ReadOnly = true;
		System.Windows.Forms.TextBox textBox38 = this.TextBox1;
		size = new System.Drawing.Size(35, 20);
		textBox38.Size = size;
		this.TextBox1.TabIndex = 5;
		this.LabelFanRampSpeed.AutoSize = true;
		this.LabelFanRampSpeed.BackColor = System.Drawing.Color.Transparent;
		this.LabelFanRampSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelFanRampSpeed.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelFanRampSpeed = this.LabelFanRampSpeed;
		location = new System.Drawing.Point(5, 7);
		labelFanRampSpeed.Location = location;
		this.LabelFanRampSpeed.Name = "LabelFanRampSpeed";
		System.Windows.Forms.Label labelFanRampSpeed2 = this.LabelFanRampSpeed;
		size = new System.Drawing.Size(115, 13);
		labelFanRampSpeed2.Size = size;
		this.LabelFanRampSpeed.TabIndex = 4;
		this.LabelFanRampSpeed.Text = "Fan Ramp Start Speed";
		this.Panel40.AutoSize = true;
		this.Panel40.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel40.Controls.Add(this.Label27);
		this.Panel40.Controls.Add(this.PictureBox2);
		this.Panel40.Controls.Add(this.TextBox2);
		this.Panel40.Controls.Add(this.LabelMaxFanSpeed);
		System.Windows.Forms.Panel panel79 = this.Panel40;
		location = new System.Drawing.Point(241, 91);
		panel79.Location = location;
		this.Panel40.Name = "Panel40";
		System.Windows.Forms.Panel panel80 = this.Panel40;
		size = new System.Drawing.Size(199, 27);
		panel80.Size = size;
		this.Panel40.TabIndex = 42;
		this.Panel40.Visible = false;
		this.Label27.AutoSize = true;
		this.Label27.BackColor = System.Drawing.Color.Transparent;
		this.Label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label27.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label101 = this.Label27;
		location = new System.Drawing.Point(157, 7);
		label101.Location = location;
		System.Windows.Forms.Label label102 = this.Label27;
		margin = new System.Windows.Forms.Padding(0);
		label102.Margin = margin;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label103 = this.Label27;
		size = new System.Drawing.Size(15, 13);
		label103.Size = size;
		this.Label27.TabIndex = 8;
		this.Label27.Text = "%";
		this.PictureBox2.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox117 = this.PictureBox2;
		location = new System.Drawing.Point(175, 3);
		pictureBox117.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox118 = this.PictureBox2;
		size = new System.Drawing.Size(21, 21);
		pictureBox118.Size = size;
		this.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.PictureBox2.TabIndex = 6;
		this.PictureBox2.TabStop = false;
		this.TextBox2.BackColor = System.Drawing.SystemColors.Window;
		this.TextBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox39 = this.TextBox2;
		location = new System.Drawing.Point(121, 4);
		textBox39.Location = location;
		this.TextBox2.MaxLength = 3;
		this.TextBox2.Name = "TextBox2";
		this.TextBox2.ReadOnly = true;
		System.Windows.Forms.TextBox textBox40 = this.TextBox2;
		size = new System.Drawing.Size(35, 20);
		textBox40.Size = size;
		this.TextBox2.TabIndex = 5;
		this.LabelMaxFanSpeed.AutoSize = true;
		this.LabelMaxFanSpeed.BackColor = System.Drawing.Color.Transparent;
		this.LabelMaxFanSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelMaxFanSpeed.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelMaxFanSpeed = this.LabelMaxFanSpeed;
		location = new System.Drawing.Point(5, 8);
		labelMaxFanSpeed.Location = location;
		this.LabelMaxFanSpeed.Name = "LabelMaxFanSpeed";
		System.Windows.Forms.Label labelMaxFanSpeed2 = this.LabelMaxFanSpeed;
		size = new System.Drawing.Size(82, 13);
		labelMaxFanSpeed2.Size = size;
		this.LabelMaxFanSpeed.TabIndex = 4;
		this.LabelMaxFanSpeed.Text = "Max Fan Speed";
		this.Panel29.AutoSize = true;
		this.Panel29.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel29.Controls.Add(this.labelSetpoint);
		this.Panel29.Controls.Add(this.myNumericUpDown_Setpoint);
		this.Panel29.Controls.Add(this.myNumericUpDownTextBox_Setpoint);
		this.Panel29.Controls.Add(this.Label14);
		System.Windows.Forms.Panel panel81 = this.Panel29;
		location = new System.Drawing.Point(10, 62);
		panel81.Location = location;
		this.Panel29.Name = "Panel29";
		System.Windows.Forms.Panel panel82 = this.Panel29;
		size = new System.Drawing.Size(199, 27);
		panel82.Size = size;
		this.Panel29.TabIndex = 11;
		this.labelSetpoint.AutoSize = true;
		this.labelSetpoint.BackColor = System.Drawing.Color.Transparent;
		this.labelSetpoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.labelSetpoint.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label104 = this.labelSetpoint;
		location = new System.Drawing.Point(154, 7);
		label104.Location = location;
		System.Windows.Forms.Label label105 = this.labelSetpoint;
		margin = new System.Windows.Forms.Padding(0);
		label105.Margin = margin;
		this.labelSetpoint.Name = "labelSetpoint";
		System.Windows.Forms.Label label106 = this.labelSetpoint;
		size = new System.Drawing.Size(18, 13);
		label106.Size = size;
		this.labelSetpoint.TabIndex = 7;
		this.labelSetpoint.Text = "°C";
		this.myNumericUpDown_Setpoint.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox119 = this.myNumericUpDown_Setpoint;
		location = new System.Drawing.Point(175, 3);
		pictureBox119.Location = location;
		this.myNumericUpDown_Setpoint.Name = "myNumericUpDown_Setpoint";
		System.Windows.Forms.PictureBox pictureBox120 = this.myNumericUpDown_Setpoint;
		size = new System.Drawing.Size(21, 21);
		pictureBox120.Size = size;
		this.myNumericUpDown_Setpoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_Setpoint.TabIndex = 6;
		this.myNumericUpDown_Setpoint.TabStop = false;
		this.myNumericUpDownTextBox_Setpoint.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_Setpoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox41 = this.myNumericUpDownTextBox_Setpoint;
		location = new System.Drawing.Point(118, 4);
		textBox41.Location = location;
		this.myNumericUpDownTextBox_Setpoint.MaxLength = 3;
		this.myNumericUpDownTextBox_Setpoint.Name = "myNumericUpDownTextBox_Setpoint";
		System.Windows.Forms.TextBox textBox42 = this.myNumericUpDownTextBox_Setpoint;
		size = new System.Drawing.Size(35, 20);
		textBox42.Size = size;
		this.myNumericUpDownTextBox_Setpoint.TabIndex = 5;
		this.Label14.AutoSize = true;
		this.Label14.BackColor = System.Drawing.Color.Transparent;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label14.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label107 = this.Label14;
		location = new System.Drawing.Point(5, 7);
		label107.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label108 = this.Label14;
		size = new System.Drawing.Size(111, 13);
		label108.Size = size;
		this.Label14.TabIndex = 4;
		this.Label14.Text = "Fan Ramp Start Temp";
		this.Panel31.AutoSize = true;
		this.Panel31.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel31.Controls.Add(this.Label26);
		this.Panel31.Controls.Add(this.myNumericUpDown_SensorInput);
		this.Panel31.Controls.Add(this.myNumericUpDownTextBox_SensorInput);
		this.Panel31.Controls.Add(this.Label18);
		System.Windows.Forms.Panel panel83 = this.Panel31;
		location = new System.Drawing.Point(10, 91);
		panel83.Location = location;
		this.Panel31.Name = "Panel31";
		System.Windows.Forms.Panel panel84 = this.Panel31;
		size = new System.Drawing.Size(199, 27);
		panel84.Size = size;
		this.Panel31.TabIndex = 40;
		this.Label26.AutoSize = true;
		this.Label26.BackColor = System.Drawing.Color.Transparent;
		this.Label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label26.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label109 = this.Label26;
		location = new System.Drawing.Point(154, 7);
		label109.Location = location;
		System.Windows.Forms.Label label110 = this.Label26;
		margin = new System.Windows.Forms.Padding(0);
		label110.Margin = margin;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label111 = this.Label26;
		size = new System.Drawing.Size(18, 13);
		label111.Size = size;
		this.Label26.TabIndex = 8;
		this.Label26.Text = "°C";
		this.myNumericUpDown_SensorInput.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_NumericUpDownButton;
		System.Windows.Forms.PictureBox pictureBox121 = this.myNumericUpDown_SensorInput;
		location = new System.Drawing.Point(175, 3);
		pictureBox121.Location = location;
		this.myNumericUpDown_SensorInput.Name = "myNumericUpDown_SensorInput";
		System.Windows.Forms.PictureBox pictureBox122 = this.myNumericUpDown_SensorInput;
		size = new System.Drawing.Size(21, 21);
		pictureBox122.Size = size;
		this.myNumericUpDown_SensorInput.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.myNumericUpDown_SensorInput.TabIndex = 6;
		this.myNumericUpDown_SensorInput.TabStop = false;
		this.myNumericUpDownTextBox_SensorInput.BackColor = System.Drawing.SystemColors.Window;
		this.myNumericUpDownTextBox_SensorInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox43 = this.myNumericUpDownTextBox_SensorInput;
		location = new System.Drawing.Point(118, 4);
		textBox43.Location = location;
		this.myNumericUpDownTextBox_SensorInput.MaxLength = 3;
		this.myNumericUpDownTextBox_SensorInput.Name = "myNumericUpDownTextBox_SensorInput";
		System.Windows.Forms.TextBox textBox44 = this.myNumericUpDownTextBox_SensorInput;
		size = new System.Drawing.Size(35, 20);
		textBox44.Size = size;
		this.myNumericUpDownTextBox_SensorInput.TabIndex = 5;
		this.Label18.AutoSize = true;
		this.Label18.BackColor = System.Drawing.Color.Transparent;
		this.Label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label18.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label112 = this.Label18;
		location = new System.Drawing.Point(5, 8);
		label112.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label113 = this.Label18;
		size = new System.Drawing.Size(108, 13);
		label113.Size = size;
		this.Label18.TabIndex = 4;
		this.Label18.Text = "Full Fan Speed Temp";
		this.Panel18.AutoSize = true;
		this.Panel18.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel18.BackColor = System.Drawing.Color.Transparent;
		this.Panel18.Controls.Add(this.Panel23);
		this.Panel18.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel85 = this.Panel18;
		location = new System.Drawing.Point(98, 11);
		panel85.Location = location;
		System.Windows.Forms.Panel panel86 = this.Panel18;
		margin = new System.Windows.Forms.Padding(0);
		panel86.Margin = margin;
		this.Panel18.Name = "Panel18";
		System.Windows.Forms.Panel panel87 = this.Panel18;
		size = new System.Drawing.Size(264, 19);
		panel87.Size = size;
		this.Panel18.TabIndex = 42;
		this.Panel23.AutoSize = true;
		this.Panel23.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.Panel23.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel88 = this.Panel23;
		location = new System.Drawing.Point(5, 5);
		panel88.Location = location;
		System.Windows.Forms.Panel panel89 = this.Panel23;
		margin = new System.Windows.Forms.Padding(0);
		panel89.Margin = margin;
		this.Panel23.Name = "Panel23";
		System.Windows.Forms.Panel panel90 = this.Panel23;
		size = new System.Drawing.Size(0, 0);
		panel90.Size = size;
		this.Panel23.TabIndex = 43;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.ControlLight;
		System.Windows.Forms.Label label114 = this.Label2;
		location = new System.Drawing.Point(4, 0);
		label114.Location = location;
		System.Windows.Forms.Label label115 = this.Label2;
		margin = new System.Windows.Forms.Padding(0);
		label115.Margin = margin;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label116 = this.Label2;
		size = new System.Drawing.Size(260, 19);
		label116.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Liquid Temperature Fan Controls";
		this.subMenuButton_Reset.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_Reset.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_Reset;
		this.subMenuButton_Reset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox123 = this.subMenuButton_Reset;
		location = new System.Drawing.Point(402, 224);
		pictureBox123.Location = location;
		this.subMenuButton_Reset.Name = "subMenuButton_Reset";
		System.Windows.Forms.PictureBox pictureBox124 = this.subMenuButton_Reset;
		size = new System.Drawing.Size(36, 16);
		pictureBox124.Size = size;
		this.subMenuButton_Reset.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_Reset.TabIndex = 55;
		this.subMenuButton_Reset.TabStop = false;
		this.subMenuButton_TempReset_RightCap.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_TempReset_RightCap.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_RightCap;
		this.subMenuButton_TempReset_RightCap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox125 = this.subMenuButton_TempReset_RightCap;
		location = new System.Drawing.Point(444, 224);
		pictureBox125.Location = location;
		this.subMenuButton_TempReset_RightCap.Name = "subMenuButton_TempReset_RightCap";
		System.Windows.Forms.PictureBox pictureBox126 = this.subMenuButton_TempReset_RightCap;
		size = new System.Drawing.Size(9, 16);
		pictureBox126.Size = size;
		this.subMenuButton_TempReset_RightCap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_TempReset_RightCap.TabIndex = 54;
		this.subMenuButton_TempReset_RightCap.TabStop = false;
		this.subMenuButton_TempReset_LeftCap.BackColor = System.Drawing.Color.Transparent;
		this.subMenuButton_TempReset_LeftCap.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_SubmenuButton_LeftCap;
		this.subMenuButton_TempReset_LeftCap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox127 = this.subMenuButton_TempReset_LeftCap;
		location = new System.Drawing.Point(387, 224);
		pictureBox127.Location = location;
		this.subMenuButton_TempReset_LeftCap.Name = "subMenuButton_TempReset_LeftCap";
		System.Windows.Forms.PictureBox pictureBox128 = this.subMenuButton_TempReset_LeftCap;
		size = new System.Drawing.Size(9, 16);
		pictureBox128.Size = size;
		this.subMenuButton_TempReset_LeftCap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.subMenuButton_TempReset_LeftCap.TabIndex = 53;
		this.subMenuButton_TempReset_LeftCap.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		size = new System.Drawing.Size(1292, 800);
		this.ClientSize = size;
		this.Controls.Add(this.PanelFanSettings);
		this.Controls.Add(this.LabelUser);
		this.Controls.Add(this.LabelSilent);
		this.Controls.Add(this.LabelExtreme);
		this.Controls.Add(this.helpButton);
		this.Controls.Add(this.closeButton_capR);
		this.Controls.Add(this.minimizeButton_capL);
		this.Controls.Add(this.closeButton);
		this.Controls.Add(this.minimizeButton);
		this.Controls.Add(this.ModeKnob);
		this.Controls.Add(this.DemoText);
		this.Controls.Add(this.PanelFWUpdate);
		this.Controls.Add(this.Panel28);
		this.Controls.Add(this.Panel26);
		this.Controls.Add(this.Panel27);
		this.Controls.Add(this.Slider_FanSpeed);
		this.Controls.Add(this.menuButton_fansettings);
		this.Controls.Add(this.PanelSettings);
		this.Controls.Add(this.menuButton_temperaturesettings);
		this.Controls.Add(this.menuButton_capR);
		this.Controls.Add(this.menuButton_settings);
		this.Controls.Add(this.menuButton_graphs);
		this.Controls.Add(this.menuButton_fanrpm);
		this.Controls.Add(this.menuButton_temperature);
		this.Controls.Add(this.menuButton_capL);
		this.Controls.Add(this.PanelGraphs);
		this.Controls.Add(this.PanelTemperature);
		this.Controls.Add(this.PanelFanRPM);
		this.Controls.Add(this.PanelTemperatureSettings);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Icon = LCLC_Functionality.My.Resources.Resources.Antec_ccv_icon;
		this.MaximizeBox = false;
		this.Name = "frmMain";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "ChillControl V";
		this.TransparencyKey = System.Drawing.Color.FromArgb(255, 170, 170);
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		((System.ComponentModel.ISupportInitialize)this.FanGauge2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.FanGauge1).EndInit();
		this.PanelTemperature.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.FanSoundIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.TempGauge2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.TempGauge1).EndInit();
		this.PanelGraphs.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.FanChart).EndInit();
		((System.ComponentModel.ISupportInitialize)this.TempChart).EndInit();
		this.PanelSettings.ResumeLayout(false);
		this.PanelSettings.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox_LEDColor).EndInit();
		this.Panel34.ResumeLayout(false);
		this.Panel34.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_ColorG).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_ColorB).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_ColorR).EndInit();
		this.Panel22.ResumeLayout(false);
		this.Panel22.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_Statistics).EndInit();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_Minimized).EndInit();
		this.Panel7.ResumeLayout(false);
		this.Panel7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLED).EndInit();
		this.Panel6.ResumeLayout(false);
		this.Panel6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_LogInterval).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLog).EndInit();
		this.Panel8.ResumeLayout(false);
		this.Panel8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_Startup).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_Fahrenheit).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLEDNotify).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_LCDContrast).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_LCDBacklight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDUser).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDF1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_EnableLCD).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_LCDT1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_temperature).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_fanrpm).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_graphs).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_settings).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.minimizeButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this.closeButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this.minimizeButton_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.closeButton_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_temperaturesettings).EndInit();
		((System.ComponentModel.ISupportInitialize)this.menuButton_fansettings).EndInit();
		this.PanelTemperatureSettings.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_MB).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_BIOS).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_CPU).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoVGA_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_VGA).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoCPU_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoVGA_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoCPU_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoBIOS_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoSC_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoBIOS_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_SC).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoMB_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoSC_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoMB_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoOS_capL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoOS_capR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SysInfoButton_OS).EndInit();
		this.PanelFWUpdate.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.Button_FW_LeftCap).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Button_FW_RightCap).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Button_FW_SetMode).EndInit();
		this.Panel20.ResumeLayout(false);
		this.Panel20.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_TempStatistics).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_T2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_T1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TCapR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TCapL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_DisplayInTaskbar).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_F2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_F1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_FCapR).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_FCapL).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_FanOFF).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Slider_FanSpeed).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ModeKnob).EndInit();
		((System.ComponentModel.ISupportInitialize)this.helpButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_I).EndInit();
		this.Panel27.ResumeLayout(false);
		this.Panel27.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_P).EndInit();
		this.Panel26.ResumeLayout(false);
		this.Panel26.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_D).EndInit();
		this.Panel28.ResumeLayout(false);
		this.Panel28.PerformLayout();
		this.PanelFanSettings.ResumeLayout(false);
		this.PanelFanSettings.PerformLayout();
		this.GroupBoxNotification.ResumeLayout(false);
		this.GroupBoxNotification.PerformLayout();
		this.Panel24.ResumeLayout(false);
		this.Panel24.PerformLayout();
		this.Panel32.ResumeLayout(false);
		this.Panel32.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_FanAlarmEnabled).EndInit();
		this.Panel21.ResumeLayout(false);
		this.Panel21.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_FanAlarmHysteresis).EndInit();
		this.Panel33.ResumeLayout(false);
		this.Panel33.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myCheckBox_TempAlarmEnabled).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_TempAlarmThreshold).EndInit();
		this.Panel17.ResumeLayout(false);
		this.Panel17.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_TempDelay).EndInit();
		this.Panel25.ResumeLayout(false);
		this.Panel25.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_FanAlarmThreshold).EndInit();
		this.GroupBoxFan.ResumeLayout(false);
		this.GroupBoxFan.PerformLayout();
		this.Panel41.ResumeLayout(false);
		this.Panel41.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox3).EndInit();
		this.Panel39.ResumeLayout(false);
		this.Panel39.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.Panel40.ResumeLayout(false);
		this.Panel40.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		this.Panel29.ResumeLayout(false);
		this.Panel29.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_Setpoint).EndInit();
		this.Panel31.ResumeLayout(false);
		this.Panel31.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.myNumericUpDown_SensorInput).EndInit();
		this.Panel18.ResumeLayout(false);
		this.Panel18.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_Reset).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TempReset_RightCap).EndInit();
		((System.ComponentModel.ISupportInitialize)this.subMenuButton_TempReset_LeftCap).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	[DllImport("user32.dll")]
	private static extern bool DestroyIcon(IntPtr handle);

	private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			Timer1.Enabled = false;
			Timer_LogEntry.Enabled = false;
			int num = 1;
			int num2;
			int num3;
			do
			{
				SystrayIcons[num].Visible = false;
				SystrayIcons[num].Dispose();
				num = checked(num + 1);
				num2 = num;
				num3 = 1;
			}
			while (num2 <= num3);
			if (Convert.ToDouble(USB.hUSBDevice) != 0.0)
			{
				USB.SI_Close(USB.hUSBDevice);
			}
			SaveMySettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMain_MouseDown(object sender, MouseEventArgs e)
	{
		checked
		{
			try
			{
				if (e.Button == MouseButtons.Left)
				{
					int num = -e.X - SystemInformation.FrameBorderSize.Width;
					int num2 = -e.Y - SystemInformation.CaptionHeight - SystemInformation.FrameBorderSize.Height;
					ref Point reference = ref mouseOffset;
					reference = new Point(num, num2);
					isMouseDown = true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void frmMain_MouseMove(object sender, MouseEventArgs e)
	{
		checked
		{
			try
			{
				if (isMouseDown)
				{
					Point mousePosition = Control.MousePosition;
					mousePosition.Offset(mouseOffset.X + 4, mouseOffset.Y + 30);
					Location = mousePosition;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void frmMain_MouseUp(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.Button == MouseButtons.Left)
			{
				isMouseDown = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMain_Load(object sender, EventArgs e)
	{
		try
		{
			string text = "-devicename=";
			string value = "-debug";
			string text2 = "";
			foreach (string commandLineArg in MyProject.Application.CommandLineArgs)
			{
				if (commandLineArg.ToLower().StartsWith(text))
				{
					define.myDeviceNameStr = commandLineArg.Remove(0, text.Length);
				}
				else if (commandLineArg.ToLower().StartsWith(value))
				{
					define.myDebugBool = true;
				}
			}
			Debug.Print(define.myDeviceNameStr);
			Debug.Print("Debugmode: " + Conversions.ToString(define.myDebugBool));
			Timer1.Enabled = false;
			Timer1.Interval = 1000;
			DemoText.Visible = false;
			TempGaugeCollection.Add(TempGauge1);
			TempGaugeCollection.Add(TempGauge2);
			FanGaugeCollection.Add(FanGauge1);
			FanGaugeCollection.Add(FanGauge2);
			MenuButtonCollection.Add(menuButton_temperature);
			MenuButtonCollection.Add(menuButton_fanrpm);
			MenuButtonCollection.Add(menuButton_graphs);
			MenuButtonCollection.Add(menuButton_fansettings);
			MenuButtonCollection.Add(menuButton_settings);
			MenuButtonCollection.Add(menuButton_temperaturesettings);
			FanButtonCollection.Add(subMenuButton_F1);
			FanButtonCollection.Add(subMenuButton_F2);
			TempButtonCollection.Add(subMenuButton_T1);
			TempButtonCollection.Add(subMenuButton_T2);
			Stopwatch.StartNew();
			WriteToErrorLog(0, "");
			myLCLC.Temperature = new myTempSettings[3];
			myLCLC.Fan = new myFanSettings[3];
			myLCLC.Software.LCDLEDDisplays.LCDShow_Fan = new bool[3];
			myLCLC.Software.LCDLEDDisplays.LCDShow_Temp = new bool[3];
			myLCLC.Software.LCDLEDDisplays.LEDShow = new bool[3];
			LoadMySettings();
			InitializeSkin();
			InitializeSysTrayIcons();
			ConnectToUSBDevice();
			InitializePanels();
			InitializeButtons();
			InitializeGraphicControls();
			InitializeDundas();
			InitializeSkinChangeBox();
			UpdateFanSettings();
			UpdateTempSettings();
			UpdateSoftwareSettings();
			UpdateDundasControls();
			UpdateKnob();
			UpdateLEDColor();
			if (myLCLC.Software.EnableLog)
			{
				Timer_LogEntry.Enabled = myLCLC.Software.EnableLog;
				Timer_LogEntry.Interval = checked(myLCLC.Software.LogInterval * 1000);
				WriteToLog(0);
			}
			Debug.Print(Conversions.ToString(myLCLC.Software.RunMinimized));
			if (!myLCLC.Software.RunMinimized)
			{
				WindowState = FormWindowState.Normal;
			}
			else
			{
				Hide();
			}
			SettingsChanged = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void ConnectToUSBDevice()
	{
		try
		{
			byte[] array = new byte[257];
			USB.Status = USB.SI_SetTimeouts(10000, 10000);
			if (USB.Status == 0)
			{
				int lpwdNumDevices = default(int);
				USB.Status = USB.SI_GetNumDevices(ref lpwdNumDevices);
				Debug.Print("DevNum = ", Conversion.Val(lpwdNumDevices));
				int num2 = default(int);
				checked
				{
					if (USB.Status == 0)
					{
						int num = lpwdNumDevices - 1;
						num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							USB.Status = USB.SI_GetProductString(num2, ref array[0], 0);
							if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(USB.ConvertToVBString(array), define.myDeviceNameStr, TextCompare: false), Operators.CompareObjectEqual(USB.ConvertToVBString(array), define.myDeviceNameStr + "~", TextCompare: false))))
							{
								USB.hUSBDevice = Convert.ToUInt32(0);
								USB.Status = USB.SI_Open(Convert.ToUInt32(num2), ref USB.hUSBDevice);
								if ((USB.Status != 0) | (Convert.ToDouble(USB.hUSBDevice) == 0.0))
								{
									ProgramIsClosing = true;
									SystrayIcons[1].Visible = false;
									Timer1.Enabled = true;
								}
								else if (Operators.CompareString(Strings.Mid(Conversions.ToString(USB.ConvertToVBString(array)), Strings.Len(RuntimeHelpers.GetObjectValue(USB.ConvertToVBString(array)))), "~", TextCompare: false) == 0)
								{
									FirmwareUpdate = true;
									NotifyMsg("USB device is in firmware update mode.", Resources.iconInfo);
									Process.Start("USBBootloader.exe");
								}
								else
								{
									Timer1.Enabled = true;
								}
								return;
							}
							num2++;
						}
					}
				}
				if (num2 >= checked(lpwdNumDevices - 1) || lpwdNumDevices == 0)
				{
					if (!define.myDebugBool)
					{
						DemoText.Visible = false;
						SystrayIcons[1].Visible = false;
						ProgramIsClosing = true;
					}
					else
					{
						DemoText.Visible = true;
						NotifyMsg("Cannot connect to \"" + define.myDeviceNameStr + "\" Chill Control device. Check USB connection on device and restart Chill Control. Application is entering Demo Mode and displaying random data.", Resources.iconWarning);
					}
					Timer1.Enabled = true;
					return;
				}
			}
			Timer1.Enabled = true;
			ProgramIsClosing = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void SendReceive(bool boolBootload)
	{
		checked
		{
			try
			{
				int num = 36;
				byte[] data = new byte[num + 1];
				int lpdwBytesWritten = 0;
				int BytesWriteRequest = num - 4;
				int num2 = num - 4;
				if (boolBootload)
				{
					data[0] = 16;
					data[1] = 0;
					data[2] = byte.MaxValue;
					data[3] = 0;
					switch (myLCLC.Software.RunningMode)
					{
					case 2:
						data[6] = 0;
						break;
					case 1:
						data[6] = 1;
						break;
					case 0:
						if (0 == objIniFile.GetInteger("OEM", "OEM", 0))
						{
							data[6] = 2;
							data[4] = 100;
							data[5] = 100;
						}
						else
						{
							data[6] = 1;
							data[4] = 100;
							data[5] = 100;
						}
						break;
					}
					data[7] = 153;
					USB.Status = USB.SI_Write(USB.hUSBDevice, ref data[0], BytesWriteRequest, ref lpdwBytesWritten, 0);
					Process.Start("USBBootloader.exe");
					Close();
				}
				Thread.Sleep(20);
				USB.Status = Datagram_pc2scp_runtimesettings(ref USB.hUSBDevice, ref data, ref BytesWriteRequest, ref lpdwBytesWritten);
				if ((lpdwBytesWritten != num2) | (USB.Status != 0))
				{
					Timer1.Stop();
					Close();
				}
				int num3 = 0;
				Monitor.Enter(_0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init);
				try
				{
					if (_0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init.State == 0)
					{
						_0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init.State = 2;
						_0024STATIC_0024SendReceive_002420112_0024dispmode = 1;
					}
					else if (_0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init.State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					_0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init.State = 1;
					Monitor.Exit(_0024STATIC_0024SendReceive_002420112_0024dispmode_0024Init);
				}
				string[] array = new string[11];
				string[] array2 = new string[11];
				string text = " RPM";
				string text2 = Conversions.ToString(Operators.ConcatenateObject(" \u0001", Interaction.IIf(myLCLC.Software.ConvertToFahrenheit, "F", "C")));
				int num4 = 1;
				int num5;
				int num6;
				do
				{
					if (myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[num4])
					{
						num3++;
						array[num3] = myLCLC.Fan[num4].Name;
						string text3 = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(FanGaugeCollection[num4], null, "Values", new object[1] { "Default" }, null, null, null), null, "Value", new object[0], null, null, null)), 0) + text;
						string text4 = Strings.FormatNumber(myLCLC.Fan[num4].Alarm.Threshold, 0) + text;
						array2[num3] = text3 + Strings.StrDup(9 - Strings.Len(text3), " ") + "//" + Strings.StrDup(9 - Strings.Len(text4), " ") + text4;
					}
					num4++;
					num5 = num4;
					num6 = 2;
				}
				while (num5 <= num6);
				num4 = 1;
				int num7;
				do
				{
					if (myLCLC.Software.LCDLEDDisplays.LCDShow_Temp[num4])
					{
						num3++;
						array[num3] = myLCLC.Temperature[num4].Name;
						string text3 = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(TempGaugeCollection[num4], null, "Values", new object[1] { "Default" }, null, null, null), null, "Value", new object[0], null, null, null)), 1) + text2;
						string text4 = Strings.FormatNumber(myLCLC.Temperature[num4].Alarm.Threshold, 1) + text2;
						array2[num3] = text3 + Strings.StrDup(9 - Strings.Len(text3), " ") + "//" + Strings.StrDup(9 - Strings.Len(text4), " ") + text4;
					}
					num4++;
					num7 = num4;
					num6 = 2;
				}
				while (num7 <= num6);
				if (myLCLC.Software.LCDLEDDisplays.LCDShow_User)
				{
					num3++;
					array[num3] = myLCLC.Software.LCDLEDDisplays.LCDText0_19;
					array2[num3] = myLCLC.Software.LCDLEDDisplays.LCDText20_39;
				}
				if (_0024STATIC_0024SendReceive_002420112_0024dispmode > num3)
				{
					_0024STATIC_0024SendReceive_002420112_0024dispmode = 1;
				}
				if (myLCLC.Software.LCDLEDDisplays.LCDActive)
				{
					Thread.Sleep(20);
					USB.Status = Datagram_pc2scp_displine(ref USB.hUSBDevice, ref data, ref BytesWriteRequest, ref lpdwBytesWritten, 0, array[_0024STATIC_0024SendReceive_002420112_0024dispmode]);
					Thread.Sleep(20);
					USB.Status = Datagram_pc2scp_displine(ref USB.hUSBDevice, ref data, ref BytesWriteRequest, ref lpdwBytesWritten, 1, array2[_0024STATIC_0024SendReceive_002420112_0024dispmode]);
					_0024STATIC_0024SendReceive_002420112_0024dispmode++;
				}
				lpdwBytesWritten = 0;
				MemSet(data, 0, num);
				Thread.Sleep(20);
				USB.Status = USB.SI_Read(USB.hUSBDevice, ref data[0], num2, ref lpdwBytesWritten, 0);
				if ((lpdwBytesWritten != num2) | (USB.Status != 0))
				{
					WriteToErrorLog(1, "Try again");
					WriteToErrorLog(1, "BytesSucceed" + Conversion.Str(lpdwBytesWritten));
					WriteToErrorLog(1, "BytesReadRequest" + Conversion.Str(num2));
					WriteToErrorLog(1, "Status" + Conversion.Str(USB.Status));
					WriteToErrorLog(1, "SI_SUCCESS" + Conversion.Str(0));
					lpdwBytesWritten = 0;
					MemSet(data, 0, num);
					Thread.Sleep(20);
					USB.Status = USB.SI_Read(USB.hUSBDevice, ref data[0], num2, ref lpdwBytesWritten, 0);
					Debug.Print("1");
					Debug.Print(Conversions.ToString(lpdwBytesWritten));
					Debug.Print(Conversions.ToString(num2));
					Debug.Print(Conversions.ToString(USB.Status));
					Debug.Print(Conversions.ToString(0));
					WriteToErrorLog(1, "BytesSucceed" + Conversion.Str(lpdwBytesWritten));
					WriteToErrorLog(1, "BytesReadRequest" + Conversion.Str(num2));
					WriteToErrorLog(1, "Status" + Conversion.Str(USB.Status));
					WriteToErrorLog(1, "SI_SUCCESS" + Conversion.Str(0));
					if ((lpdwBytesWritten != num2) | (USB.Status != 0))
					{
						Timer1.Stop();
						Debug.Print("2");
						Debug.Print(Conversions.ToString(lpdwBytesWritten));
						Debug.Print(Conversions.ToString(num2));
						Debug.Print(Conversions.ToString(USB.Status));
						Debug.Print(Conversions.ToString(0));
						WriteToErrorLog(1, "BytesSucceed" + Conversion.Str(lpdwBytesWritten));
						WriteToErrorLog(1, "BytesReadRequest" + Conversion.Str(num2));
						WriteToErrorLog(1, "Status" + Conversion.Str(USB.Status));
						WriteToErrorLog(1, "SI_SUCCESS" + Conversion.Str(0));
						NotifyMsg("Error reading USB. Read " + Conversion.Str(lpdwBytesWritten) + " of " + Conversion.Str(num2) + " bytes. Application is aborting. Reset hardware and try again.", Resources.iconError);
						Close();
					}
				}
				else
				{
					FanGauge1.Values["Default"].Value = unchecked((long)data[0]) * 256L + data[1];
					FanGauge2.Values["Default"].Value = unchecked((long)data[8]) * 256L + data[9];
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						num4 = 1;
						int num9;
						do
						{
							float num8 = (float)(Conversions.ToDouble(Strings.Trim(Conversion.Str(data[9 + num4]))) + Conversions.ToDouble(Strings.Trim(Conversion.Str(data[13 + num4]))) / 10.0);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(TempGaugeCollection[num4], null, "values", new object[1] { "Default" }, null, null, null), null, "value", new object[1] { 1.8 * (double)num8 + 32.0 }, null, null, OptimisticSet: false, RValueBase: true);
							num4++;
							num9 = num4;
							num6 = 1;
						}
						while (num9 <= num6);
					}
					else
					{
						num4 = 1;
						int num10;
						do
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(TempGaugeCollection[num4], null, "values", new object[1] { "Default" }, null, null, null), null, "value", new object[1] { (float)(Conversions.ToDouble(Strings.Trim(Conversion.Str(data[9 + num4]))) + Conversions.ToDouble(Strings.Trim(Conversion.Str(data[13 + num4]))) / 10.0) }, null, null, OptimisticSet: false, RValueBase: true);
							num4++;
							num10 = num4;
							num6 = 1;
						}
						while (num10 <= num6);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(TempGaugeCollection[2], null, "values", new object[1] { "Default" }, null, null, null), null, "value", new object[1] { FanGauge1.Values["Default"].Value * 0.0128 + 12.531 }, null, null, OptimisticSet: false, RValueBase: true);
				}
				if (SettingsChanged)
				{
					SettingsChanged = false;
					Thread.Sleep(20);
					USB.Status = Datagram_pc2scp_userprofile(ref USB.hUSBDevice, ref data, ref BytesWriteRequest, ref lpdwBytesWritten);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in a " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ReadRandomData()
	{
		try
		{
			if (myLCLC.Software.ConvertToFahrenheit)
			{
				double value = random.Next(1200, 1500);
				double value2 = random.Next(2600, 2700);
				double num = random.Next(770, 860);
				double num2 = random.Next(200, 300);
				FanGauge1.Values["Default"].Value = value;
				FanGauge2.Values["Default"].Value = value2;
				TempGauge1.Values["Default"].Value = num / 10.0;
				TempGauge2.Values["Default"].Value = FanGauge1.Values["Default"].Value * 0.021 + 2.6;
			}
			else
			{
				double value3 = random.Next(1200, 1500);
				double value4 = random.Next(2000, 2100);
				double num3 = random.Next(250, 300);
				double num4 = random.Next(250, 300);
				FanGauge1.Values["Default"].Value = value3;
				FanGauge2.Values["Default"].Value = value4;
				TempGauge1.Values["Default"].Value = num3 / 10.0;
				TempGauge2.Values["Default"].Value = FanGauge1.Values["Default"].Value * 0.021 + 2.6;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Datagram_FLUSH(ref byte[] data)
	{
		checked
		{
			try
			{
				int num = data.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						data[num2] = 0;
						num2++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message + " testnote in end of *Datagram_FLUSH", Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private int Datagram_pc2scp_runtimesettings(ref uint handle, ref byte[] data, ref int BytesWriteRequest, ref int BytesSucceed)
	{
		int num = default(int);
		try
		{
			Datagram_FLUSH(ref data);
			data[0] = 16;
			checked
			{
				if (1 == objIniFile.GetInteger("OEM", "OEM", 0))
				{
					data[1] = (byte)objIniFile.GetInteger("LEDSettings", "LEDRed", 25);
					data[2] = (byte)objIniFile.GetInteger("LEDSettings", "LEDGreen", 25);
					data[3] = (byte)objIniFile.GetInteger("LEDSettings", "LEDBlue", 255);
				}
				else if (myLCLC.Software.LCDLEDDisplays.LEDActive)
				{
					data[1] = 0;
					data[2] = 0;
					data[3] = 0;
				}
				else
				{
					data[1] = (byte)myLCLC.Software.LCDLEDDisplays.LED_ColorR;
					data[2] = (byte)myLCLC.Software.LCDLEDDisplays.LED_ColorG;
					data[3] = (byte)myLCLC.Software.LCDLEDDisplays.LED_ColorB;
				}
				switch (myLCLC.Software.RunningMode)
				{
				case 2:
					data[6] = 0;
					break;
				case 1:
					data[6] = 1;
					break;
				case 0:
					if (0 == objIniFile.GetInteger("OEM", "OEM", 0))
					{
						data[6] = 2;
						if (myLCLC.Software.LCDLEDDisplays.LCDActive)
						{
							data[4] = 100;
							data[5] = 100;
						}
						else
						{
							data[4] = 100;
							data[5] = 100;
						}
					}
					else
					{
						data[6] = 1;
						data[4] = 100;
						data[5] = 100;
					}
					break;
				}
				data[7] = 0;
				num = USB.SI_Write(handle, ref data[0], BytesWriteRequest, ref BytesSucceed, 0);
			}
			if (BytesSucceed != BytesWriteRequest || num != 0)
			{
				Timer1.Stop();
				WriteToErrorLog(1, "BytesSucceed" + Conversion.Str(BytesSucceed));
				WriteToErrorLog(1, "BytesWriteRequest" + Conversion.Str(BytesWriteRequest));
				WriteToErrorLog(1, "Status" + Conversion.Str(USB.Status));
				WriteToErrorLog(1, "SI_SUCCESS" + Conversion.Str(0));
				NotifyMsg("Error writing runtime settings to device. Wrote " + Conversion.Str(BytesSucceed) + " of " + Conversion.Str(BytesWriteRequest) + " bytes. Application is aborting. Reset hardware and try again.", Resources.iconError);
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
		return num;
	}

	private int Datagram_pc2scp_displine(ref uint handle, ref byte[] data, ref int BytesWriteRequest, ref int BytesSucceed, byte lineno, string text)
	{
		int num2 = default(int);
		try
		{
			Datagram_FLUSH(ref data);
			data[0] = 17;
			data[1] = lineno;
			checked
			{
				if (text.Length < 20)
				{
					text += Strings.StrDup(20 - text.Length, " ");
				}
				byte b = 1;
				byte num;
				byte b2;
				do
				{
					data[b + 1] = (byte)Strings.Asc(Strings.Mid(text, b, 1));
					b = (byte)unchecked((uint)(b + 1));
					num = b;
					b2 = 20;
				}
				while (unchecked((uint)num <= (uint)b2));
				num2 = USB.SI_Write(handle, ref data[0], BytesWriteRequest, ref BytesSucceed, 0);
			}
			if (BytesSucceed != BytesWriteRequest || num2 != 0)
			{
				Timer1.Stop();
				NotifyMsg("Error writing display characters to device. Wrote " + Conversion.Str(BytesSucceed) + " of " + Conversion.Str(BytesWriteRequest) + " bytes. Application is aborting. Reset hardware and try again. testnote in *Datagram_pc2scp_displine", Resources.iconError);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in Datagram_pc2scp_displine, " + ex2.Message + " testnote in end of *Datagram_pc2scp_displine", Resources.iconError);
			ProjectData.ClearProjectError();
		}
		return num2;
	}

	private int Datagram_pc2scp_userprofile(ref uint handle, ref byte[] data, ref int BytesWriteRequest, ref int BytesSucceed)
	{
		int num = default(int);
		try
		{
			Datagram_FLUSH(ref data);
			data[0] = 18;
			data[1] = Conversions.ToByte(Interaction.IIf(myLCLC.Software.ConvertToFahrenheit, (double)(myLCLC.Fan[1].Regulation.Setpoint - 32f) / 1.8, myLCLC.Fan[1].Regulation.Setpoint));
			data[2] = 45;
			data[3] = 45;
			data[4] = 45;
			switch (myLCLC.Software.RunningMode)
			{
			case 2:
				data[5] = 0;
				break;
			case 1:
				data[5] = 1;
				break;
			case 0:
				if (0 == objIniFile.GetInteger("OEM", "OEM", 0))
				{
					data[5] = 2;
				}
				else
				{
					data[5] = 1;
				}
				break;
			}
			if ((float)myLCLC.Fan[1].Regulation.SensorInput <= myLCLC.Fan[1].Regulation.Setpoint)
			{
				data[6] = 1;
			}
			else
			{
				data[6] = Conversions.ToByte(Interaction.IIf(myLCLC.Software.ConvertToFahrenheit, (double)myLCLC.Fan[1].Regulation.SensorInput / 1.8 - (double)myLCLC.Fan[1].Regulation.Setpoint / 1.8, (float)myLCLC.Fan[1].Regulation.SensorInput - myLCLC.Fan[1].Regulation.Setpoint));
			}
			data[7] = 2;
			data[8] = 3;
			data[9] = 4;
			num = USB.SI_Write(handle, ref data[0], BytesWriteRequest, ref BytesSucceed, 0);
			if (BytesSucceed != BytesWriteRequest || num != 0)
			{
				Timer1.Stop();
				NotifyMsg("Error writing user profile to device. Wrote " + Conversion.Str(BytesSucceed) + " of " + Conversion.Str(BytesWriteRequest) + " bytes. Application is aborting. Reset hardware and try again. testnote in*Datagram_pc2scp_userprofile", Resources.iconError);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message + " testnote in end of *Datagram_pc2scp_userprofile", Resources.iconError);
			ProjectData.ClearProjectError();
		}
		return num;
	}

	protected override void WndProc(ref Message m)
	{
		try
		{
			base.WndProc(ref m);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	public void MemSet(byte[] Buffer, byte Value, long Amount)
	{
		object CounterResult = default(object);
		object LoopForResult = default(object);
		if (ObjectFlowControl.ForLoopControl.ForLoopInitObj(CounterResult, 0, checked(Amount - 1), 1, ref LoopForResult, ref CounterResult))
		{
			do
			{
				Buffer[Conversions.ToInteger(CounterResult)] = Value;
			}
			while (ObjectFlowControl.ForLoopControl.ForNextCheckObj(CounterResult, LoopForResult, ref CounterResult));
		}
	}

	private void MenuButtons_MouseClick(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), minimizeButton.Name, TextCompare: false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), helpButton.Name, TextCompare: false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), LabelExtreme.Name, TextCompare: false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), LabelSilent.Name, TextCompare: false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), LabelUser.Name, TextCompare: false))))
			{
				PanelTemperature.Visible = false;
				PanelFanRPM.Visible = false;
				PanelGraphs.Visible = false;
				PanelFanSettings.Visible = false;
				PanelSettings.Visible = false;
				PanelFWUpdate.Visible = false;
			}
			object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
			if (Operators.ConditionalCompareObjectEqual(left, helpButton.Name, TextCompare: false))
			{
				OpenHelp();
			}
			else if (Operators.ConditionalCompareObjectEqual(left, minimizeButton.Name, TextCompare: false))
			{
				Hide();
			}
			else if (Operators.ConditionalCompareObjectEqual(left, closeButton.Name, TextCompare: false))
			{
				SendReceive(boolBootload: false);
				Close();
			}
			else if (Operators.ConditionalCompareObjectEqual(left, Button_FW_SetMode.Name, TextCompare: false))
			{
				SendReceive(boolBootload: true);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, menuButton_temperature.Name, TextCompare: false))
			{
				PanelTemperature.Visible = true;
				myLCLC.Software.MenuButtonIndex = 1;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, menuButton_fanrpm.Name, TextCompare: false))
			{
				PanelFanRPM.Visible = true;
				myLCLC.Software.MenuButtonIndex = 2;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, menuButton_graphs.Name, TextCompare: false))
			{
				PanelGraphs.Visible = true;
				myLCLC.Software.MenuButtonIndex = 3;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, menuButton_fansettings.Name, TextCompare: false))
			{
				PanelFanSettings.Visible = true;
				myLCLC.Software.MenuButtonIndex = 4;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, menuButton_settings.Name, TextCompare: false))
			{
				PanelSettings.Visible = true;
				myLCLC.Software.MenuButtonIndex = 5;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, menuButton_temperaturesettings.Name, TextCompare: false))
			{
				PanelTemperatureSettings.Visible = true;
				myLCLC.Software.MenuButtonIndex = 6;
				InfoBoxmain.Items.Clear();
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add("Access system data via buttons on the left...");
			}
			else if (Operators.ConditionalCompareObjectEqual(left, SysInfoButton_BIOS.Name, TextCompare: false))
			{
				Timer1.Enabled = false;
				PanelTemperatureSettings.Visible = true;
				InfoBoxmain.Items.Clear();
				InfoBoxmain.Items.Add("Please wait...");
				InfoBoxmain.Update();
				GetSystemInfo_BIOS();
				Timer1.Enabled = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, SysInfoButton_CPU.Name, TextCompare: false))
			{
				Timer1.Enabled = false;
				PanelTemperatureSettings.Visible = true;
				InfoBoxmain.Items.Clear();
				InfoBoxmain.Items.Add("Please wait...");
				InfoBoxmain.Update();
				GetSystemInfo_CPU();
				Timer1.Enabled = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, SysInfoButton_MB.Name, TextCompare: false))
			{
				Timer1.Enabled = false;
				PanelTemperatureSettings.Visible = true;
				InfoBoxmain.Items.Clear();
				InfoBoxmain.Items.Add("Please wait...");
				InfoBoxmain.Update();
				GetSystemInfo_MB();
				Timer1.Enabled = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, SysInfoButton_OS.Name, TextCompare: false))
			{
				Timer1.Enabled = false;
				PanelTemperatureSettings.Visible = true;
				InfoBoxmain.Items.Clear();
				InfoBoxmain.Items.Add("Please wait...");
				InfoBoxmain.Update();
				GetSystemInfo_OS();
				Timer1.Enabled = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, SysInfoButton_SC.Name, TextCompare: false))
			{
				Timer1.Enabled = false;
				PanelTemperatureSettings.Visible = true;
				InfoBoxmain.Items.Clear();
				InfoBoxmain.Items.Add("Please wait...");
				InfoBoxmain.Update();
				GetSystemInfo_SOUND();
				Timer1.Enabled = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, SysInfoButton_VGA.Name, TextCompare: false))
			{
				Timer1.Enabled = false;
				PanelTemperatureSettings.Visible = true;
				InfoBoxmain.Items.Clear();
				InfoBoxmain.Items.Add("Please wait...");
				InfoBoxmain.Update();
				GetSystemInfo_VGA();
				Timer1.Enabled = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, LabelExtreme.Name, TextCompare: false))
			{
				myLCLC.Software.RunningMode = 2;
				ClearMenuSelection(0);
				UpdateSysTrayMenu(0);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, LabelSilent.Name, TextCompare: false))
			{
				myLCLC.Software.RunningMode = 1;
				ClearMenuSelection(0);
				UpdateSysTrayMenu(0);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, LabelUser.Name, TextCompare: false))
			{
				myLCLC.Software.RunningMode = 0;
				ClearMenuSelection(0);
				UpdateSysTrayMenu(0);
			}
			int num = 1;
			int num2;
			int num3;
			do
			{
				NewLateBinding.LateSetComplex(MenuButtonCollection[num], null, "image", new object[1] { null }, null, null, OptimisticSet: false, RValueBase: true);
				num = checked(num + 1);
				num2 = num;
				num3 = 5;
			}
			while (num2 <= num3);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Buttons_MouseLeave(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_F1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_F2.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					int num = 1;
					int num2;
					int num3;
					do
					{
						NewLateBinding.LateSetComplex(FanButtonCollection[num], null, "image", new object[1] { null }, null, null, OptimisticSet: false, RValueBase: true);
						num++;
						num2 = num;
						num3 = 2;
					}
					while (num2 <= num3);
					NewLateBinding.LateSetComplex(FanButtonCollection[myLCLC.Software.FanIndex], null, "image", new object[1] { myGraphics.Buttons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_T1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_T2.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					int num = 1;
					int num4;
					int num3;
					do
					{
						NewLateBinding.LateSetComplex(TempButtonCollection[num], null, "image", new object[1] { null }, null, null, OptimisticSet: false, RValueBase: true);
						num++;
						num4 = num;
						num3 = 2;
					}
					while (num4 <= num3);
					NewLateBinding.LateSetComplex(TempButtonCollection[myLCLC.Software.TemperatureIndex], null, "image", new object[1] { myGraphics.Buttons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, menuButton_temperature.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, menuButton_fanrpm.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, menuButton_graphs.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, menuButton_fansettings.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, menuButton_settings.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, menuButton_temperaturesettings.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					int num = 1;
					int num5;
					int num3;
					do
					{
						NewLateBinding.LateSetComplex(MenuButtonCollection[num], null, "image", new object[1] { null }, null, null, OptimisticSet: false, RValueBase: true);
						num++;
						num5 = num;
						num3 = 6;
					}
					while (num5 <= num3);
					NewLateBinding.LateSetComplex(MenuButtonCollection[myLCLC.Software.MenuButtonIndex], null, "image", new object[1] { myGraphics.MenuButtons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else if (Operators.ConditionalCompareObjectEqual(left, subMenuButton_Reset.Name, TextCompare: false))
				{
					NewLateBinding.LateSet(sender, null, "image", new object[1] { null }, null, null);
				}
				else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_BIOS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_CPU.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_MB.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_OS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_SC.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_VGA.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					NewLateBinding.LateSet(sender, null, "image", new object[1] { null }, null, null);
				}
				else
				{
					NewLateBinding.LateSet(sender, null, "image", new object[1] { null }, null, null);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Buttons_MouseUp(object sender, EventArgs e)
	{
		try
		{
			object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
			if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, helpButton.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, closeButton.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, minimizeButton.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_F1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_F2.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_T1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_T2.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.Hover }, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, subMenuButton_Reset.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.HoverReset }, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, Button_FW_SetMode.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.HoverFW }, null, null);
			}
			else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_BIOS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_CPU.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_MB.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_OS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_SC.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_VGA.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { Resources.Night_MenuButton_Hover }, null, null);
			}
			else
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.MenuButtons.Hover }, null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Buttons_MouseEnter(object sender, EventArgs e)
	{
		try
		{
			object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
			if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, "helpButton", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "closeButton", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "minimizeButton", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "subMenuButton_F1", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "subMenuButton_F2", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "subMenuButton_T1", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "subMenuButton_T2", TextCompare: false))) ? ((object)true) : ((object)false)))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.Hover }, null, null);
			}
			else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, "Button_FW_Reset", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, Button_FW_SetMode.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.HoverFW }, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, subMenuButton_Reset.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.HoverReset }, null, null);
			}
			else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_BIOS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_CPU.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_MB.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_OS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_SC.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_VGA.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.MenuButtons.Hover }, null, null);
			}
			else
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.MenuButtons.Hover }, null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Buttons_MouseDown(object sender, EventArgs e)
	{
		try
		{
			object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
			if (Operators.ConditionalCompareObjectEqual(left, helpButton.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.ClickHelp }, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, closeButton.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.ClickClose }, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, minimizeButton.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.ClickMinimize }, null, null);
			}
			else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_F1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_F2.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_T1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, subMenuButton_T2.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.Click }, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, subMenuButton_Reset.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.ClickReset }, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, Button_FW_SetMode.Name, TextCompare: false))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.ClickFW }, null, null);
			}
			else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_BIOS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_CPU.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_MB.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_OS.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_SC.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, SysInfoButton_VGA.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.MenuButtons.Click }, null, null);
			}
			else
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.MenuButtons.Click }, null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void subMenuButtons_MouseClick(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Operators.ConditionalCompareObjectEqual(left, subMenuButton_Reset.Name, TextCompare: false))
				{
					NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.ClickReset }, null, null);
				}
				else
				{
					NewLateBinding.LateSet(sender, null, "image", new object[1] { myGraphics.Buttons.Click }, null, null);
				}
				object left2 = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Operators.ConditionalCompareObjectEqual(left2, "subMenuButton_F1", TextCompare: false))
				{
					myLCLC.Software.FanIndex = 1;
					UpdateFanSettings();
				}
				else if (Operators.ConditionalCompareObjectEqual(left2, "subMenuButton_F2", TextCompare: false))
				{
					myLCLC.Software.FanIndex = 2;
					UpdateFanSettings();
				}
				else if (Operators.ConditionalCompareObjectEqual(left2, "subMenuButton_T1", TextCompare: false))
				{
					myLCLC.Software.TemperatureIndex = 1;
					UpdateTempSettings();
				}
				else if (Operators.ConditionalCompareObjectEqual(left2, "subMenuButton_T2", TextCompare: false))
				{
					myLCLC.Software.TemperatureIndex = 2;
					UpdateTempSettings();
				}
				else if (Operators.ConditionalCompareObjectEqual(left2, subMenuButton_Reset.Name, TextCompare: false))
				{
					LoadDefaultSettings(1);
					LoadDefaultSettings(0);
					UpdateTempSettings();
					UpdateFanSettings();
					SettingsChanged = true;
				}
				object left3 = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left3, subMenuButton_F1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, subMenuButton_F2.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					int num = 1;
					int num2;
					int num3;
					do
					{
						NewLateBinding.LateSetComplex(FanButtonCollection[num], null, "image", new object[1] { null }, null, null, OptimisticSet: false, RValueBase: true);
						num++;
						num2 = num;
						num3 = 2;
					}
					while (num2 <= num3);
					NewLateBinding.LateSetComplex(FanButtonCollection[myLCLC.Software.FanIndex], null, "image", new object[1] { myGraphics.Buttons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left3, subMenuButton_T1.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left3, subMenuButton_T2.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					int num = 1;
					int num4;
					int num3;
					do
					{
						NewLateBinding.LateSetComplex(TempButtonCollection[num], null, "image", new object[1] { null }, null, null, OptimisticSet: false, RValueBase: true);
						num++;
						num4 = num;
						num3 = 2;
					}
					while (num4 <= num3);
					NewLateBinding.LateSetComplex(TempButtonCollection[myLCLC.Software.TemperatureIndex], null, "image", new object[1] { myGraphics.Buttons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void button_NumericUpDown_MouseMove(object sender, MouseEventArgs e)
	{
		try
		{
			if (!ButtonPressed.Active)
			{
				NewLateBinding.LateSet(sender, null, "image", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(e.Y <= 11, myGraphics.NumericUpDown.HoverUp, myGraphics.NumericUpDown.HoverDown)) }, null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void button_NumericUpDown_MouseDown(object sender, MouseEventArgs e)
	{
		checked
		{
			try
			{
				ButtonPressed.Active = true;
				ButtonPressed.sender = RuntimeHelpers.GetObjectValue(sender);
				ButtonPressed.e = e;
				TimerButton.Enabled = true;
				NewLateBinding.LateSet(sender, null, "image", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(e.Y <= 11, myGraphics.NumericUpDown.ClickUp, myGraphics.NumericUpDown.ClickDown)) }, null, null);
				int num = Conversions.ToInteger(Interaction.IIf(e.Y <= 11, 1, -1));
				object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDown_LogInterval.Name, TextCompare: false))
				{
					float variable = myLCLC.Software.LogInterval;
					Change_NumericUpDown(ref variable, 100f, 1f, num);
					myLCLC.Software.LogInterval = (int)Math.Round(variable);
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDown_Statistics.Name, TextCompare: false))
				{
					float variable = myLCLC.Software.Statistics;
					Change_NumericUpDown(ref variable, 100f, 1f, num);
					myLCLC.Software.Statistics = (int)Math.Round(variable);
					UpdateDundasControls();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDown_ColorR.Name, TextCompare: false))
				{
					float variable = myLCLC.Software.LCDLEDDisplays.LED_ColorR;
					Change_NumericUpDown(ref variable, 255f, 0f, 5 * num);
					myLCLC.Software.LCDLEDDisplays.LED_ColorR = (int)Math.Round(variable);
					UpdateLEDColor();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDown_ColorG.Name, TextCompare: false))
				{
					float variable = myLCLC.Software.LCDLEDDisplays.LED_ColorG;
					Change_NumericUpDown(ref variable, 255f, 0f, 5 * num);
					myLCLC.Software.LCDLEDDisplays.LED_ColorG = (int)Math.Round(variable);
					UpdateLEDColor();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDown_ColorB.Name, TextCompare: false))
				{
					float variable = myLCLC.Software.LCDLEDDisplays.LED_ColorB;
					Change_NumericUpDown(ref variable, 255f, 0f, 5 * num);
					myLCLC.Software.LCDLEDDisplays.LED_ColorB = (int)Math.Round(variable);
					UpdateLEDColor();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDown_LCDBacklight.Name, TextCompare: false))
				{
					float variable = unchecked((int)myLCLC.Software.LCDLEDDisplays.LCDBacklight);
					Change_NumericUpDown(ref variable, 100f, 0f, num);
					myLCLC.Software.LCDLEDDisplays.LCDBacklight = (byte)Math.Round(variable);
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDown_LCDContrast.Name, TextCompare: false))
				{
					float variable = unchecked((int)myLCLC.Software.LCDLEDDisplays.LCDContrast);
					Change_NumericUpDown(ref variable, 100f, 0f, num);
					myLCLC.Software.LCDLEDDisplays.LCDContrast = (byte)Math.Round(variable);
				}
				object left2 = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Operators.ConditionalCompareObjectEqual(left2, myNumericUpDown_TempAlarmThreshold.Name, TextCompare: false))
				{
					myTempSettings[] temperature = myLCLC.Temperature;
					myTempSettings[] array = temperature;
					int temperatureIndex = myLCLC.Software.TemperatureIndex;
					float variable = array[temperatureIndex].Alarm.Threshold;
					Change_NumericUpDown(ref variable, define.TEMP_ALARM_ON_HIGH, define.TEMP_ALARM_ON_LOW, num);
					temperature[temperatureIndex].Alarm.Threshold = (int)Math.Round(variable);
					temperature = myLCLC.Temperature;
					myTempSettings[] array2 = temperature;
					temperatureIndex = myLCLC.Software.TemperatureIndex;
					variable = array2[temperatureIndex].Alarm.Delay;
					Change_NumericUpDown(ref variable, (float)myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Threshold - define.TEMP_ALARM_ON_LOW, 0f, 0f);
					temperature[temperatureIndex].Alarm.Delay = (int)Math.Round(variable);
				}
				else if (Operators.ConditionalCompareObjectEqual(left2, myNumericUpDown_TempDelay.Name, TextCompare: false))
				{
					myTempSettings[] temperature = myLCLC.Temperature;
					myTempSettings[] array3 = temperature;
					int temperatureIndex = myLCLC.Software.TemperatureIndex;
					float variable = array3[temperatureIndex].Alarm.Delay;
					Change_NumericUpDown(ref variable, (float)myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Threshold - define.TEMP_ALARM_ON_LOW, 0f, num);
					temperature[temperatureIndex].Alarm.Delay = (int)Math.Round(variable);
				}
				object left3 = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Operators.ConditionalCompareObjectEqual(left3, myNumericUpDown_FanAlarmThreshold.Name, TextCompare: false))
				{
					myFanSettings[] fan = myLCLC.Fan;
					myFanSettings[] array4 = fan;
					int temperatureIndex = myLCLC.Software.FanIndex;
					float variable = array4[temperatureIndex].Alarm.Threshold;
					Change_NumericUpDown(ref variable, define.FAN_ALARM_ON_HIGH, define.FAN_ALARM_ON_LOW, 10 * num);
					fan[temperatureIndex].Alarm.Threshold = (int)Math.Round(variable);
					fan = myLCLC.Fan;
					myFanSettings[] array5 = fan;
					temperatureIndex = myLCLC.Software.FanIndex;
					variable = array5[temperatureIndex].Alarm.Delay;
					Change_NumericUpDown(ref variable, myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Threshold, 0f, 0f);
					fan[temperatureIndex].Alarm.Delay = (int)Math.Round(variable);
				}
				else if (Operators.ConditionalCompareObjectEqual(left3, myNumericUpDown_FanAlarmHysteresis.Name, TextCompare: false))
				{
					myFanSettings[] fan = myLCLC.Fan;
					myFanSettings[] array6 = fan;
					int temperatureIndex = myLCLC.Software.FanIndex;
					float variable = array6[temperatureIndex].Alarm.Delay;
					Change_NumericUpDown(ref variable, myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Threshold, 0f, 5 * num);
					fan[temperatureIndex].Alarm.Delay = (int)Math.Round(variable);
				}
				else if (Operators.ConditionalCompareObjectEqual(left3, myNumericUpDown_Setpoint.Name, TextCompare: false))
				{
					Change_NumericUpDown(ref myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint, define.TEMP_SETPOINT_HIGH, define.TEMP_SETPOINT_LOW, num);
					myFanSettings[] fan = myLCLC.Fan;
					myFanSettings[] array7 = fan;
					int temperatureIndex = myLCLC.Software.FanIndex;
					float variable = array7[temperatureIndex].Regulation.SensorInput;
					Change_NumericUpDown(ref variable, define.TEMP_SENSORINPUT_HIGH + myLCLC.Fan[1].Regulation.Setpoint, define.TEMP_SENSORINPUT_LOW + myLCLC.Fan[1].Regulation.Setpoint, 0f);
					fan[temperatureIndex].Regulation.SensorInput = (int)Math.Round(variable);
				}
				else if (Operators.ConditionalCompareObjectEqual(left3, myNumericUpDown_SensorInput.Name, TextCompare: false))
				{
					myFanSettings[] fan = myLCLC.Fan;
					myFanSettings[] array8 = fan;
					int temperatureIndex = myLCLC.Software.FanIndex;
					float variable = array8[temperatureIndex].Regulation.SensorInput;
					Change_NumericUpDown(ref variable, define.TEMP_SENSORINPUT_HIGH + myLCLC.Fan[1].Regulation.Setpoint, define.TEMP_SENSORINPUT_LOW + myLCLC.Fan[1].Regulation.Setpoint, num);
					fan[temperatureIndex].Regulation.SensorInput = (int)Math.Round(variable);
				}
				UpdateFanSettings();
				UpdateTempSettings();
				UpdateSoftwareSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void button_NumericUpDown_MouseLeave(object sender, EventArgs e)
	{
		try
		{
			NewLateBinding.LateSet(sender, null, "image", new object[1] { null }, null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void button_NumericUpDown_MouseUp(object sender, EventArgs e)
	{
		try
		{
			TimerButton.Enabled = false;
			TimerButton.Interval = 250;
			ButtonPressed.Active = false;
			ButtonPressed.sender = RuntimeHelpers.GetObjectValue(sender);
			ButtonPressed.e = (MouseEventArgs)e;
			NewLateBinding.LateSet(sender, null, "image", new object[1] { null }, null, null);
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), myNumericUpDown_Setpoint.Name, TextCompare: false))
			{
				SettingsChanged = true;
			}
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), myNumericUpDown_SensorInput.Name, TextCompare: false))
			{
				SettingsChanged = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Change_NumericUpDown(ref float variable, float upperlimit, float lowerlimit, float stepchange)
	{
		try
		{
			if (variable + stepchange > upperlimit)
			{
				variable = upperlimit;
			}
			else if (variable + stepchange < lowerlimit)
			{
				variable = lowerlimit;
			}
			else
			{
				variable += stepchange;
			}
			variable = (float)Math.Round(variable, 0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Change_NumericTextBox(ref float Variable, ref float TestValue, float UpperLimit, float LowerLimit)
	{
		try
		{
			if (TestValue > UpperLimit)
			{
				Variable = UpperLimit;
			}
			else if (TestValue < LowerLimit)
			{
				Variable = LowerLimit;
			}
			else
			{
				Variable = TestValue;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Timer_NumericUpDown_Tick(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (ButtonPressed.Active)
				{
					button_NumericUpDown_MouseDown(RuntimeHelpers.GetObjectValue(ButtonPressed.sender), ButtonPressed.e);
					if (TimerButton.Interval >= 50)
					{
						TimerButton.Interval -= 25;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ModeKnob_PointerPositionChange(object sender, PointerPositionChangeArg e)
	{
		try
		{
			myLCLC.Software.RunningMode = checked((int)Math.Round(ModeKnob.CircularGauges["Default"].Knobs["Default"].Value));
			Debug.Print("Mode = " + Conversions.ToString(myLCLC.Software.RunningMode));
			ClearMenuSelection(0);
			UpdateSysTrayMenu(0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void SkinSelectionChange(object sender, EventArgs e)
	{
		try
		{
			object selectedItem = SkinSelectBox.SelectedItem;
			if (Operators.ConditionalCompareObjectEqual(selectedItem, "Night", TextCompare: false))
			{
				if (myLCLC.Software.SelectedSkin != 1)
				{
					ClearMenuSelection(1);
					myLCLC.Software.SelectedSkin = 1;
					Application.Restart();
				}
				else if (SkinSelectBox.Focused)
				{
					SendKeys.Send("{TAB}");
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(selectedItem, "Ocean", TextCompare: false))
			{
				if (myLCLC.Software.SelectedSkin != 2)
				{
					ClearMenuSelection(1);
					myLCLC.Software.SelectedSkin = 2;
					Application.Restart();
				}
				else if (SkinSelectBox.Focused)
				{
					SendKeys.Send("{TAB}");
				}
			}
			else
			{
				Debug.Print("No such skin");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void myCheckBox_Click(object sender, EventArgs e)
	{
		try
		{
			bool flag = Conversions.ToBoolean(Interaction.IIf(NewLateBinding.LateGet(sender, null, "image", new object[0], null, null, null) == null, true, false));
			NewLateBinding.LateSet(sender, null, "image", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(NewLateBinding.LateGet(sender, null, "image", new object[0], null, null, null) == null, myGraphics.CheckBox.TickMark, null)) }, null, null);
			object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
			if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_DisplayInTaskbar.Name, TextCompare: false))
			{
				myLCLC.Temperature[myLCLC.Software.TemperatureIndex].VisibleInSystemTray = flag;
				if (!myLCLC.Temperature[myLCLC.Software.TemperatureIndex].VisibleInSystemTray)
				{
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_TempAlarmEnabled.Name, TextCompare: false))
			{
				myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Enabled = flag;
				UpdateTempSettings();
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_FanAlarmEnabled.Name, TextCompare: false))
			{
				myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Enabled = flag;
				UpdateFanSettings();
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_Fahrenheit.Name, TextCompare: false))
			{
				myLCLC.Software.ConvertToFahrenheit = flag;
				ConvertTemperatureSettings();
				Application.Restart();
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_Minimized.Name, TextCompare: false))
			{
				myLCLC.Software.RunMinimized = flag;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_Startup.Name, TextCompare: false))
			{
				myLCLC.Software.RunOnStartup = flag;
				RegistryKey currentUser = Registry.CurrentUser;
				RegistryKey registryKey = currentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
				string name = "LCLC Control Panel";
				if (myLCLC.Software.RunOnStartup)
				{
					registryKey.SetValue(name, Application.ExecutablePath);
				}
				else
				{
					registryKey.DeleteValue(name);
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_EnableLog.Name, TextCompare: false))
			{
				myLCLC.Software.EnableLog = flag;
				myNumericUpDownTextBox_LogInterval.Text = Conversions.ToString(myLCLC.Software.LogInterval);
				if (!myLCLC.Software.EnableLog)
				{
					Label30.ForeColor = SystemColors.ControlDark;
					myNumericUpDownTextBox_LogInterval.BackColor = SystemColors.ActiveBorder;
					myNumericUpDownTextBox_LogInterval.ForeColor = SystemColors.ControlDark;
				}
				else
				{
					Label30.ForeColor = SystemColors.ControlLight;
					myNumericUpDownTextBox_LogInterval.BackColor = SystemColors.Window;
					myNumericUpDownTextBox_LogInterval.ForeColor = SystemColors.WindowText;
				}
				Timer_LogEntry.Enabled = myLCLC.Software.EnableLog;
				WriteToLog(0);
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_EnableLED.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LEDActive = flag;
				myNumericUpDownTextBox_ColorR.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LED_ColorR);
				myNumericUpDownTextBox_ColorG.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LED_ColorG);
				myNumericUpDownTextBox_ColorB.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LED_ColorB);
				UpdateLEDColor();
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_EnableLEDNotify.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LEDNotify = flag;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_EnableLCD.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LCDActive = flag;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_LCDF1.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[1] = flag;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_LCDF2.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[2] = flag;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_LCDT1.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LCDShow_Temp[1] = flag;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_LCDT2.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LCDShow_Temp[2] = flag;
			}
			else if (Operators.ConditionalCompareObjectEqual(left, myCheckBox_LCDUser.Name, TextCompare: false))
			{
				myLCLC.Software.LCDLEDDisplays.LCDShow_User = flag;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Non-critical error. Try delete setting.lclc file if problem persists", Resources.iconWarning);
			ProjectData.ClearProjectError();
		}
	}

	private Image myTickmark(bool @checked)
	{
		Image result = default(Image);
		try
		{
			if (@checked)
			{
				result = myGraphics.CheckBox.TickMark;
				return result;
			}
			result = null;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void InitializeSkin()
	{
		Debug.Print(Conversions.ToString(myLCLC.Software.SelectedSkin));
		try
		{
			switch (myLCLC.Software.SelectedSkin)
			{
			case 1:
				InitializeSkin_NIGHT();
				break;
			case 2:
				InitializeSkin_OCEAN();
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeSkin_NIGHT()
	{
		try
		{
			myGraphics.Buttons.LeftCap = Resources.Night_SubmenuButton_LeftCap;
			myGraphics.Buttons.RightCap = Resources.Night_SubmenuButton_RightCap;
			myGraphics.Buttons.LeftCapTransparency = Resources.Night_CloseButton_LeftCap;
			myGraphics.Buttons.RightCapTransparency = Resources.Night_CloseButton_RightCap;
			myGraphics.Buttons.Click = Resources.SubmenuButton_Click;
			myGraphics.Buttons.ClickClose = Resources.Night_Close_Click;
			myGraphics.Buttons.ClickHelp = Resources.Night_Help_Click;
			myGraphics.Buttons.ClickMinimize = Resources.Night_Minimize_Click;
			myGraphics.Buttons.ClickNotify = Resources.Close_Notify_Click;
			myGraphics.Buttons.Hover = Resources.SubmenuButton_Hover;
			myGraphics.Buttons.HoverNotify = Resources.Close_Notify_Hover;
			myGraphics.Buttons.Temperature1 = Resources.Night_SubmenuButton_1;
			myGraphics.Buttons.Temperature2 = Resources.Night_SubmenuButton_2;
			myGraphics.Buttons.TemperatureReset = Resources.Night_SubmenuButton_Reset;
			myGraphics.Buttons.Fan1 = Resources.Night_SubmenuButton_1;
			myGraphics.Buttons.Fan2 = Resources.Night_SubmenuButton_2;
			myGraphics.Buttons.FanReset = Resources.Night_SubmenuButton_Reset;
			myGraphics.Buttons.ClickReset = Resources.SubmenuButton_Click_Reset;
			myGraphics.Buttons.HoverReset = Resources.SubmenuButton_Hover_Reset;
			myGraphics.Buttons.FWBrowse = Resources.Night_Button_____;
			myGraphics.Buttons.FWMode = Resources.Night_Button_SetMode;
			myGraphics.Buttons.FWReset = Resources.Night_Button_Reset;
			myGraphics.Buttons.FWUpdate = Resources.Night_Button_Update;
			myGraphics.Buttons.HoverFW = Resources.Night_Button_FW_Hover;
			myGraphics.Buttons.ClickFW = Resources.Night_Button_FW_Click;
			myGraphics.Buttons.Close = Resources.Night_CloseButton;
			myGraphics.Buttons.Minimize = Resources.Night_MinimizeButton;
			myGraphics.Buttons.Help = Resources.Night_HelpButton;
			myGraphics.Buttons.Notify = Resources.Night_Close_Notify;
			myGraphics.MenuButtons.LeftCap = Resources.Night_MenuButton_LeftCap;
			myGraphics.MenuButtons.RightCap = Resources.Night_MenuButton_RightCap;
			myGraphics.MenuButtons.Hover = Resources.Night_MenuButton_Hover;
			myGraphics.MenuButtons.Click = Resources.Night_MenuButton_Click;
			myGraphics.MenuButtons.Temperature = Resources.Night_MenuButton_Dashboard;
			myGraphics.MenuButtons.FanRPM = Resources.Night_MenuButton_FanRPM;
			myGraphics.MenuButtons.Graphs = Resources.Night_MenuButton_Graphs;
			myGraphics.MenuButtons.FanSetup = Resources.Night_MenuButton_Fan_Control;
			myGraphics.MenuButtons.TemperatureSetup = Resources.Night_MenuButton_SystemInfo;
			myGraphics.MenuButtons.SoftwareSetup = Resources.Night_MenuButton_Settings;
			myGraphics.CheckBox.CheckBox = Resources.Night_Checkbox;
			myGraphics.CheckBox.TickMark = Resources.Night_Checkmark;
			myGraphics.NumericUpDown.HoverDown = Resources.Night_NumericDown_Hover;
			myGraphics.NumericUpDown.HoverUp = Resources.Night_NumericUp_Hover;
			myGraphics.NumericUpDown.ClickDown = Resources.Night_NumericDown_Click;
			myGraphics.NumericUpDown.ClickUp = Resources.Night_NumericUp_Click;
			myGraphics.NumericUpDown.NumericUpDown = Resources.Night_NumericUpDownButton;
			myGraphics.SysInfoButtons.LeftCap = Resources.Night_SysInfoButton_LeftCap;
			myGraphics.SysInfoButtons.RightCap = Resources.Night_SysInfoButton_RightCap;
			myGraphics.SysInfoButtons.CPU = Resources.Night_SysInfoButton_CPU;
			myGraphics.SysInfoButtons.BIOS = Resources.Night_SysInfoButton_BIOS;
			myGraphics.SysInfoButtons.OS = Resources.Night_SysInfoButton_OS;
			myGraphics.SysInfoButtons.MB = Resources.Night_SysInfoButton_Motherboard;
			myGraphics.SysInfoButtons.VGA = Resources.Night_SysInfoButton_VGA;
			myGraphics.SysInfoButtons.SC = Resources.Night_SysInfoButton_SoundCard;
			myGraphics.ColorScheme.Font = new Font("Verdana", 10f, FontStyle.Regular);
			myGraphics.ColorScheme.General.Background.Color = Color.Black;
			myGraphics.ColorScheme.General.Text.Color = Color.White;
			myGraphics.ColorScheme.Fan.Container.Border.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Fan.Container.Background.Color = Color.Empty;
			myGraphics.ColorScheme.Fan.Gauge.Border.Color = Color.Empty;
			myGraphics.ColorScheme.Fan.Gauge.BackgroundEnd.Color = Color.Black;
			myGraphics.ColorScheme.Fan.Gauge.BackgroundFill.Color = Color.Black;
			myGraphics.ColorScheme.Fan.Gauge.BackFrameFill.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Fan.Gauge.BackFrameEnd.Color = Color.Black;
			myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color = Color.White;
			myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Fan.Pointer.Border.Color = Color.Gray;
			myGraphics.ColorScheme.Fan.Pointer.PointerFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Pointer.PointerEnd.Color = Color.White;
			myGraphics.ColorScheme.Fan.Pointer.PointerCapFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Pointer.PointerCapEnd.Color = Color.Black;
			myGraphics.ColorScheme.Fan.Scale.MajorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.MajorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.MinorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.MinorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.Label.Color = Color.White;
			myGraphics.ColorScheme.Fan.Label.Text.Color = Color.White;
			myGraphics.ColorScheme.Temperature.Container.Border.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Temperature.Container.Background.Color = Color.Empty;
			myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color = Color.White;
			myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Temperature.NumericDisplay.RangeOK.Color = Color.Green;
			myGraphics.ColorScheme.Temperature.NumericDisplay.RangeCaution.Color = Color.Yellow;
			myGraphics.ColorScheme.Temperature.NumericDisplay.RangeAlert.Color = Color.Red;
			myGraphics.ColorScheme.Chart.Background.Color = Color.Transparent;
			myGraphics.ColorScheme.Chart.Axis.Color = Color.White;
			myGraphics.ColorScheme.Chart.AxisText.Color = Color.White;
			myGraphics.ColorScheme.Chart.LegendBackground.Color = Color.Transparent;
			myGraphics.ColorScheme.Chart.LegendText.Color = Color.White;
			myGraphics.ColorScheme.Chart.ChartSeries1Color.Color = Color.FromArgb(-256);
			myGraphics.ColorScheme.Chart.ChartSeriesShadow.Color = Color.White;
			myGraphics.ColorScheme.Knob.Text.Color = Color.White;
			myGraphics.ColorScheme.Knob.TextDimmed.Color = Color.FromArgb(-10066330);
			myGraphics.ColorScheme.Knob.KnobFill.Color = Color.FromArgb(-10066330);
			myGraphics.ColorScheme.Knob.KnobEnd.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Knob.KnobCapFill.Color = Color.FromArgb(-10066330);
			myGraphics.ColorScheme.Knob.KnobCapEnd.Color = Color.Black;
			myGraphics.ColorScheme.Knob.RangeFill.Color = Color.DarkGray;
			myGraphics.ColorScheme.Knob.RangeEnd.Color = Color.DarkGray;
			myGraphics.ColorScheme.Knob.RangeBorder.Color = Color.DarkGray;
			myGraphics.ColorScheme.Knob.Scale.MajorTickBorder.Color = Color.DarkGray;
			myGraphics.ColorScheme.Knob.Scale.MajorTickFill.Color = Color.DarkGray;
			myGraphics.ColorScheme.Knob.Scale.MinorTickBorder.Color = Color.DarkGray;
			myGraphics.ColorScheme.Knob.Scale.MinorTickFill.Color = Color.DarkGray;
			myGraphics.ColorScheme.Knob.Scale.Label.Color = Color.DarkGray;
			myGraphics.ColorScheme.Slider.Container.Background.Color = Color.Black;
			myGraphics.ColorScheme.Slider.Container.Border.Color = Color.Black;
			myGraphics.ColorScheme.Slider.Pointer.Border.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerCapEnd.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerCapFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerEnd.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MajorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MajorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MinorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MinorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.Label.Color = Color.White;
			myGraphics.ColorScheme.SysTray.NotifyIconColor.Color = Color.Black;
			myGraphics.ColorScheme.SysTray.NotifyIconFrame.Color = Color.DarkGray;
			myGraphics.ColorScheme.SysInfo.Background.Color = Color.Black;
			myGraphics.ColorScheme.SysInfo.Text.Color = Color.White;
			myGraphics.Frame = Resources.Night_Frame_Main_ChillControlIV;
			myGraphics.FrameAbout = Resources.Frame_small;
			myGraphics.FrameNotify = Resources.Night_Frame_Notify;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeSkin_OCEAN()
	{
		try
		{
			myGraphics.Buttons.LeftCap = Resources.Ocean_SubmenuButton_LeftCap;
			myGraphics.Buttons.RightCap = Resources.Ocean_SubmenuButton_RightCap;
			myGraphics.Buttons.LeftCapTransparency = Resources.Ocean_CloseButton_LeftCap;
			myGraphics.Buttons.RightCapTransparency = Resources.Ocean_CloseButton_RightCap;
			myGraphics.Buttons.Hover = Resources.SubmenuButton_Hover;
			myGraphics.Buttons.Click = Resources.SubmenuButton_Click;
			myGraphics.Buttons.ClickClose = Resources.Night_Close_Click;
			myGraphics.Buttons.ClickHelp = Resources.Night_Help_Click;
			myGraphics.Buttons.ClickMinimize = Resources.Night_Minimize_Click;
			myGraphics.Buttons.Notify = Resources.Ocean_Close_Notify;
			myGraphics.Buttons.ClickNotify = Resources.Close_Notify_Click;
			myGraphics.Buttons.HoverNotify = Resources.Close_Notify_Hover;
			myGraphics.Buttons.Temperature1 = Resources.Ocean_SubmenuButton_1;
			myGraphics.Buttons.Temperature2 = Resources.Ocean_SubmenuButton_2;
			myGraphics.Buttons.TemperatureReset = Resources.Ocean_SubmenuButton_Reset;
			myGraphics.Buttons.Fan1 = Resources.Ocean_SubmenuButton_1;
			myGraphics.Buttons.Fan2 = Resources.Ocean_SubmenuButton_2;
			myGraphics.Buttons.FanReset = Resources.Ocean_SubmenuButton_Reset;
			myGraphics.Buttons.ClickReset = Resources.SubmenuButton_Click_Reset;
			myGraphics.Buttons.HoverReset = Resources.SubmenuButton_Hover_Reset;
			myGraphics.Buttons.FWBrowse = Resources.Ocean_Button_____;
			myGraphics.Buttons.FWMode = Resources.Ocean_Button_SetMode;
			myGraphics.Buttons.FWReset = Resources.Ocean_Button_Reset;
			myGraphics.Buttons.FWUpdate = Resources.Ocean_Button_Update;
			myGraphics.Buttons.HoverFW = Resources.Night_Button_FW_Hover;
			myGraphics.Buttons.ClickFW = Resources.Night_Button_FW_Click;
			myGraphics.Buttons.Close = Resources.Ocean_CloseButton;
			myGraphics.Buttons.Minimize = Resources.Ocean_MinimizeButton;
			myGraphics.Buttons.Help = Resources.Ocean_HelpButton;
			myGraphics.MenuButtons.LeftCap = Resources.Ocean_MenuButton_LeftCap;
			myGraphics.MenuButtons.RightCap = Resources.Ocean_MenuButton_RightCap;
			myGraphics.MenuButtons.Hover = Resources.Night_MenuButton_Hover;
			myGraphics.MenuButtons.Click = Resources.Night_MenuButton_Click;
			myGraphics.MenuButtons.Temperature = Resources.Ocean_SysInfoButton_Dashboard;
			myGraphics.MenuButtons.FanRPM = Resources.Ocean_MenuButton_FanRPM;
			myGraphics.MenuButtons.Graphs = Resources.Ocean_MenuButton_Graphs;
			myGraphics.MenuButtons.FanSetup = Resources.Ocean_SysInfoButton_Fan_Control;
			myGraphics.MenuButtons.TemperatureSetup = Resources.Ocean_MenuButton_SystemInfo;
			myGraphics.MenuButtons.SoftwareSetup = Resources.Ocean_MenuButton_Settings;
			myGraphics.CheckBox.CheckBox = Resources.Ocean_Checkbox;
			myGraphics.CheckBox.TickMark = Resources.Ocean_Checkmark;
			myGraphics.NumericUpDown.HoverDown = Resources.Night_NumericDown_Hover;
			myGraphics.NumericUpDown.HoverUp = Resources.Night_NumericUp_Hover;
			myGraphics.NumericUpDown.ClickDown = Resources.Night_NumericDown_Click;
			myGraphics.NumericUpDown.ClickUp = Resources.Night_NumericUp_Click;
			myGraphics.NumericUpDown.NumericUpDown = Resources.Ocean_NumericUpDownButton;
			myGraphics.SysInfoButtons.LeftCap = Resources.Ocean_SysInfoButton_LeftCap;
			myGraphics.SysInfoButtons.RightCap = Resources.Ocean_SysInfoButton_RightCap;
			myGraphics.SysInfoButtons.CPU = Resources.Ocean_SysInfoButton_CPU;
			myGraphics.SysInfoButtons.BIOS = Resources.Ocean_SysInfoButton_BIOS;
			myGraphics.SysInfoButtons.OS = Resources.Ocean_SysInfoButton_OS;
			myGraphics.SysInfoButtons.MB = Resources.Ocean_SysInfoButton_Motherboard;
			myGraphics.SysInfoButtons.VGA = Resources.Ocean_SysInfoButton_VGA;
			myGraphics.SysInfoButtons.SC = Resources.Ocean_SysInfoButton_SoundCard;
			myGraphics.ColorScheme.Font = new Font("Verdana", 10f, FontStyle.Regular);
			myGraphics.ColorScheme.General.Background.Color = Color.FromArgb(-16764007);
			myGraphics.ColorScheme.General.Text.Color = Color.White;
			myGraphics.ColorScheme.Fan.Container.Border.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Fan.Container.Background.Color = Color.Empty;
			myGraphics.ColorScheme.Fan.Gauge.Border.Color = Color.Empty;
			myGraphics.ColorScheme.Fan.Gauge.BackgroundEnd.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.Fan.Gauge.BackgroundFill.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.Fan.Gauge.BackFrameFill.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.Fan.Gauge.BackFrameEnd.Color = Color.FromArgb(-4993537);
			myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color = Color.White;
			myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.Fan.Pointer.Border.Color = Color.Gray;
			myGraphics.ColorScheme.Fan.Pointer.PointerFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Pointer.PointerEnd.Color = Color.White;
			myGraphics.ColorScheme.Fan.Pointer.PointerCapFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Pointer.PointerCapEnd.Color = Color.Black;
			myGraphics.ColorScheme.Fan.Scale.MajorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.MajorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.MinorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.MinorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Fan.Scale.Label.Color = Color.White;
			myGraphics.ColorScheme.Fan.Label.Text.Color = Color.White;
			myGraphics.ColorScheme.Temperature.Container.Border.Color = Color.FromArgb(-13421773);
			myGraphics.ColorScheme.Temperature.Container.Background.Color = Color.Empty;
			myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color = Color.White;
			myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.Temperature.NumericDisplay.RangeOK.Color = Color.Green;
			myGraphics.ColorScheme.Temperature.NumericDisplay.RangeCaution.Color = Color.Yellow;
			myGraphics.ColorScheme.Temperature.NumericDisplay.RangeAlert.Color = Color.Red;
			myGraphics.ColorScheme.Chart.Background.Color = Color.Transparent;
			myGraphics.ColorScheme.Chart.Axis.Color = Color.White;
			myGraphics.ColorScheme.Chart.AxisText.Color = Color.White;
			myGraphics.ColorScheme.Chart.LegendBackground.Color = Color.Transparent;
			myGraphics.ColorScheme.Chart.LegendText.Color = Color.White;
			myGraphics.ColorScheme.Chart.ChartSeries1Color.Color = Color.FromArgb(-256);
			myGraphics.ColorScheme.Chart.ChartSeriesShadow.Color = Color.White;
			myGraphics.ColorScheme.Knob.Text.Color = Color.White;
			myGraphics.ColorScheme.Knob.TextDimmed.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.Knob.KnobFill.Color = Color.FromArgb(-8344577);
			myGraphics.ColorScheme.Knob.KnobEnd.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.Knob.KnobCapFill.Color = Color.FromArgb(-1);
			myGraphics.ColorScheme.Knob.KnobCapEnd.Color = Color.FromArgb(-16764007);
			myGraphics.ColorScheme.Knob.RangeFill.Color = Color.White;
			myGraphics.ColorScheme.Knob.RangeEnd.Color = Color.White;
			myGraphics.ColorScheme.Knob.RangeBorder.Color = Color.White;
			myGraphics.ColorScheme.Knob.Scale.MajorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Knob.Scale.MajorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Knob.Scale.MinorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Knob.Scale.MinorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Knob.Scale.Label.Color = Color.White;
			myGraphics.ColorScheme.Slider.Container.Background.Color = Color.Black;
			myGraphics.ColorScheme.Slider.Container.Border.Color = Color.Black;
			myGraphics.ColorScheme.Slider.Pointer.Border.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerCapEnd.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerCapFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerEnd.Color = Color.White;
			myGraphics.ColorScheme.Slider.Pointer.PointerFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MajorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MajorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MinorTickFill.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.MinorTickBorder.Color = Color.White;
			myGraphics.ColorScheme.Slider.Scale.Label.Color = Color.White;
			myGraphics.ColorScheme.SysTray.NotifyIconColor.Color = Color.FromArgb(-16759604);
			myGraphics.ColorScheme.SysTray.NotifyIconFrame.Color = Color.FromArgb(-16764007);
			myGraphics.ColorScheme.SysInfo.Background.Color = Color.FromArgb(-16764007);
			myGraphics.ColorScheme.SysInfo.Text.Color = Color.White;
			InfoBoxmain.BackColor = Color.FromArgb(-16764007);
			myGraphics.Frame = Resources.Ocean_Frame_Main_ChillControlIV;
			myGraphics.FrameAbout = Resources.Frame_small_ocean;
			myGraphics.FrameNotify = Resources.Ocean_Frame_Notify;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializePanels()
	{
		try
		{
			foreach (object control in Controls)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(control);
				object left = NewLateBinding.LateGet(objectValue, null, "name", new object[0], null, null, null);
				if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PanelTemperature", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PanelFanRPM", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PanelGraphs", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PanelSettings", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PanelFanSettings", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PanelTemperatureSettings", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "PanelFWUpdate", TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, "InfoBox", TextCompare: false))) ? ((object)true) : ((object)false)))
				{
					object instance = objectValue;
					NewLateBinding.LateSet(instance, null, "BackColor", new object[1] { Color.Transparent }, null, null);
					NewLateBinding.LateSet(instance, null, "Width", new object[1] { 460 }, null, null);
					NewLateBinding.LateSet(instance, null, "Height", new object[1] { 260 }, null, null);
					NewLateBinding.LateSet(instance, null, "Top", new object[1] { 84 }, null, null);
					NewLateBinding.LateSet(instance, null, "Left", new object[1] { 9 }, null, null);
					NewLateBinding.LateCall(instance, null, "hide", new object[0], null, null, null, IgnoreReturn: true);
					instance = null;
				}
				NewLateBinding.LateSet(objectValue, null, "backcolor", new object[1] { Color.Transparent }, null, null);
			}
			foreach (object control2 in PanelSettings.Controls)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(control2);
				object instance2 = objectValue2;
				NewLateBinding.LateSet(instance2, null, "forecolor", new object[1] { myGraphics.ColorScheme.General.Text.Color }, null, null);
				instance2 = null;
			}
			PanelTemperature.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeButtons()
	{
		Point location = default(Point);
		checked
		{
			try
			{
				SysInfoBIOS_capL.BackgroundImage = myGraphics.SysInfoButtons.LeftCap;
				SysInfoOS_capL.BackgroundImage = myGraphics.SysInfoButtons.LeftCap;
				SysInfoCPU_capL.BackgroundImage = myGraphics.SysInfoButtons.LeftCap;
				SysInfoMB_capL.BackgroundImage = myGraphics.SysInfoButtons.LeftCap;
				SysInfoVGA_capL.BackgroundImage = myGraphics.SysInfoButtons.LeftCap;
				SysInfoSC_capL.BackgroundImage = myGraphics.SysInfoButtons.LeftCap;
				SysInfoBIOS_capR.BackgroundImage = myGraphics.SysInfoButtons.RightCap;
				SysInfoOS_capR.BackgroundImage = myGraphics.SysInfoButtons.RightCap;
				SysInfoCPU_capR.BackgroundImage = myGraphics.SysInfoButtons.RightCap;
				SysInfoMB_capR.BackgroundImage = myGraphics.SysInfoButtons.RightCap;
				SysInfoVGA_capR.BackgroundImage = myGraphics.SysInfoButtons.RightCap;
				SysInfoSC_capR.BackgroundImage = myGraphics.SysInfoButtons.RightCap;
				SysInfoButton_BIOS.BackgroundImage = myGraphics.SysInfoButtons.BIOS;
				SysInfoButton_CPU.BackgroundImage = myGraphics.SysInfoButtons.CPU;
				SysInfoButton_OS.BackgroundImage = myGraphics.SysInfoButtons.OS;
				SysInfoButton_MB.BackgroundImage = myGraphics.SysInfoButtons.MB;
				SysInfoButton_SC.BackgroundImage = myGraphics.SysInfoButtons.SC;
				SysInfoButton_VGA.BackgroundImage = myGraphics.SysInfoButtons.VGA;
				frmMain frmMain2 = this;
				frmMain2.Height = 380;
				frmMain2.Width = 480;
				frmMain2.BackgroundImageLayout = ImageLayout.Center;
				frmMain2.BackgroundImage = myGraphics.Frame;
				frmMain2.BackColor = Color.FromArgb(-21846);
				frmMain2.FormBorderStyle = FormBorderStyle.None;
				frmMain2 = null;
				location.X = 370;
				location.Y = 2;
				PictureBox pictureBox = minimizeButton_capL;
				pictureBox.BackgroundImage = myGraphics.Buttons.LeftCapTransparency;
				pictureBox.Location = location;
				location.X += pictureBox.Width - 1;
				pictureBox = null;
				PictureBox pictureBox2 = helpButton;
				pictureBox2.BackgroundImage = myGraphics.Buttons.Help;
				pictureBox2.Location = location;
				location.X += pictureBox2.Width - 1;
				pictureBox2 = null;
				PictureBox pictureBox3 = minimizeButton;
				pictureBox3.BackgroundImage = myGraphics.Buttons.Minimize;
				pictureBox3.Location = location;
				location.X += pictureBox3.Width - 1;
				pictureBox3 = null;
				PictureBox pictureBox4 = closeButton;
				pictureBox4.BackgroundImage = myGraphics.Buttons.Close;
				pictureBox4.Location = location;
				location.X += pictureBox4.Width - 1;
				pictureBox4 = null;
				PictureBox pictureBox5 = closeButton_capR;
				pictureBox5.BackgroundImage = myGraphics.Buttons.RightCapTransparency;
				pictureBox5.Location = location;
				pictureBox5 = null;
				location.X = 10;
				location.Y = 225;
				PictureBox pictureBox6 = subMenuButton_FCapL;
				pictureBox6.BackgroundImage = myGraphics.Buttons.LeftCap;
				pictureBox6.Location = location;
				location.X += pictureBox6.Width - 2;
				pictureBox6 = null;
				PictureBox pictureBox7 = subMenuButton_F1;
				pictureBox7.BackgroundImage = myGraphics.Buttons.Fan1;
				pictureBox7.Location = location;
				location.X += pictureBox7.Width - 1;
				pictureBox7 = null;
				PictureBox pictureBox8 = subMenuButton_F2;
				pictureBox8.BackgroundImage = myGraphics.Buttons.Fan2;
				pictureBox8.Location = location;
				location.X += pictureBox8.Width - 1;
				pictureBox8 = null;
				PictureBox pictureBox9 = subMenuButton_FCapR;
				pictureBox9.BackgroundImage = myGraphics.Buttons.RightCap;
				pictureBox9.Location = location;
				location.X += pictureBox9.Width + 10;
				pictureBox9 = null;
				location.X = 320;
				location.Y = 245;
				PictureBox pictureBox10 = subMenuButton_TCapL;
				pictureBox10.BackgroundImage = myGraphics.Buttons.LeftCap;
				pictureBox10.Location = location;
				location.X += pictureBox10.Width - 1;
				pictureBox10 = null;
				PictureBox pictureBox11 = subMenuButton_T1;
				pictureBox11.BackgroundImage = myGraphics.Buttons.Temperature1;
				pictureBox11.Location = location;
				location.X += pictureBox11.Width - 1;
				pictureBox11 = null;
				PictureBox pictureBox12 = subMenuButton_T2;
				pictureBox12.BackgroundImage = myGraphics.Buttons.Temperature2;
				pictureBox12.Location = location;
				location.X += pictureBox12.Width - 1;
				pictureBox12 = null;
				PictureBox pictureBox13 = subMenuButton_TCapR;
				pictureBox13.BackgroundImage = myGraphics.Buttons.RightCap;
				pictureBox13.Location = location;
				location.X += pictureBox13.Width + 10;
				pictureBox13 = null;
				PictureBox pictureBox14 = subMenuButton_TempReset_LeftCap;
				pictureBox14.BackgroundImage = myGraphics.Buttons.LeftCap;
				pictureBox14.Location = location;
				location.X += pictureBox14.Width - 1;
				pictureBox14 = null;
				PictureBox pictureBox15 = subMenuButton_Reset;
				pictureBox15.BackgroundImage = myGraphics.Buttons.TemperatureReset;
				pictureBox15.Location = location;
				location.X += pictureBox15.Width - 1;
				pictureBox15 = null;
				PictureBox pictureBox16 = subMenuButton_TempReset_RightCap;
				pictureBox16.BackgroundImage = myGraphics.Buttons.RightCap;
				pictureBox16.Location = location;
				pictureBox16 = null;
				location.X = subMenuButton_FCapL.Location.X;
				location.Y = subMenuButton_FCapL.Location.Y;
				PictureBox button_FW_LeftCap = Button_FW_LeftCap;
				button_FW_LeftCap.BackgroundImage = myGraphics.Buttons.LeftCap;
				button_FW_LeftCap.Location = location;
				location.X += button_FW_LeftCap.Width - 1;
				button_FW_LeftCap = null;
				PictureBox button_FW_SetMode = Button_FW_SetMode;
				button_FW_SetMode.BackgroundImage = myGraphics.Buttons.FWMode;
				button_FW_SetMode.Location = location;
				location.X += button_FW_SetMode.Width - 1;
				button_FW_SetMode = null;
				PictureBox button_FW_RightCap = Button_FW_RightCap;
				button_FW_RightCap.BackgroundImage = myGraphics.Buttons.RightCap;
				button_FW_RightCap.Location = location;
				button_FW_RightCap = null;
				Debug.Print(Conversions.ToString(0 == objIniFile.GetInteger("OEM", "OEM", 1)));
				if (0 == objIniFile.GetInteger("OEM", "OEM", 0))
				{
					location.X = 35;
					location.Y = 355;
					location.X += 33;
					location.X += 32;
					PictureBox pictureBox17 = menuButton_capL;
					pictureBox17.BackgroundImage = myGraphics.MenuButtons.LeftCap;
					pictureBox17.Location = location;
					location.X += pictureBox17.Width - 1;
					pictureBox17 = null;
					PictureBox pictureBox18 = menuButton_temperature;
					pictureBox18.BackgroundImage = myGraphics.MenuButtons.Temperature;
					pictureBox18.Location = location;
					location.X += pictureBox18.Width - 1;
					pictureBox18 = null;
					PictureBox pictureBox19 = menuButton_graphs;
					pictureBox19.BackgroundImage = myGraphics.MenuButtons.Graphs;
					pictureBox19.Location = location;
					location.X += pictureBox19.Width - 1;
					pictureBox19 = null;
					PictureBox pictureBox20 = menuButton_fansettings;
					pictureBox20.BackgroundImage = myGraphics.MenuButtons.FanSetup;
					pictureBox20.Location = location;
					location.X += pictureBox20.Width - 1;
					pictureBox20 = null;
					PictureBox pictureBox21 = menuButton_settings;
					pictureBox21.BackgroundImage = myGraphics.MenuButtons.SoftwareSetup;
					pictureBox21.Location = location;
					location.X += pictureBox21.Width - 1;
					pictureBox21 = null;
					PictureBox pictureBox22 = menuButton_capR;
					pictureBox22.BackgroundImage = myGraphics.MenuButtons.RightCap;
					pictureBox22.Location = location;
					pictureBox22 = null;
				}
				else
				{
					location.X = 35;
					location.Y = 355;
					if (1 != objIniFile.GetInteger("MainButtons", "TemperatureButton", 1))
					{
						location.X += 33;
					}
					if (1 != objIniFile.GetInteger("MainButtons", "FanRPMButton", 0))
					{
						location.X += 32;
					}
					if (1 != objIniFile.GetInteger("MainButtons", "StatisticGrafButton", 1))
					{
						location.X += 33;
					}
					if (1 != objIniFile.GetInteger("MainButtons", "FanSensorSettingButton", 0))
					{
						location.X += 32;
					}
					if (1 != objIniFile.GetInteger("MainButtons", "SettingsButton", 0))
					{
						location.X += 33;
					}
					if (1 != objIniFile.GetInteger("MainButtons", "SystemInfoButton", 0))
					{
						location.X += 32;
					}
					PictureBox pictureBox23 = menuButton_capL;
					pictureBox23.BackgroundImage = myGraphics.MenuButtons.LeftCap;
					pictureBox23.Location = location;
					location.X += pictureBox23.Width - 1;
					pictureBox23 = null;
					if (0 != objIniFile.GetInteger("MainButtons", "TemperatureButton", 1))
					{
						PictureBox pictureBox24 = menuButton_temperature;
						pictureBox24.BackgroundImage = myGraphics.MenuButtons.Temperature;
						pictureBox24.Location = location;
						location.X += pictureBox24.Width - 1;
						pictureBox24 = null;
					}
					if (0 != objIniFile.GetInteger("MainButtons", "FanRPMButton", 1))
					{
						PictureBox pictureBox25 = menuButton_fanrpm;
						pictureBox25.BackgroundImage = myGraphics.MenuButtons.FanRPM;
						pictureBox25.Location = location;
						location.X += pictureBox25.Width - 1;
						pictureBox25 = null;
					}
					if (0 != objIniFile.GetInteger("MainButtons", "StatisticGrafButton", 1))
					{
						PictureBox pictureBox26 = menuButton_graphs;
						pictureBox26.BackgroundImage = myGraphics.MenuButtons.Graphs;
						pictureBox26.Location = location;
						location.X += pictureBox26.Width - 1;
						pictureBox26 = null;
					}
					if (1 == objIniFile.GetInteger("MainButtons", "FanSensorSettingButton", 0))
					{
						PictureBox pictureBox27 = menuButton_fansettings;
						pictureBox27.BackgroundImage = myGraphics.MenuButtons.FanSetup;
						pictureBox27.Location = location;
						location.X += pictureBox27.Width - 1;
						pictureBox27 = null;
					}
					if (1 == objIniFile.GetInteger("MainButtons", "SettingsButton", 0))
					{
						PictureBox pictureBox28 = menuButton_settings;
						pictureBox28.BackgroundImage = myGraphics.MenuButtons.SoftwareSetup;
						pictureBox28.Location = location;
						location.X += pictureBox28.Width - 1;
						pictureBox28 = null;
					}
					if (0 != objIniFile.GetInteger("MainButtons", "SystemInfoButton", 1))
					{
						PictureBox pictureBox29 = menuButton_temperaturesettings;
						pictureBox29.BackgroundImage = myGraphics.MenuButtons.TemperatureSetup;
						pictureBox29.Location = location;
						location.X += pictureBox29.Width - 1;
						pictureBox29 = null;
					}
					PictureBox pictureBox30 = menuButton_capR;
					pictureBox30.BackgroundImage = myGraphics.MenuButtons.RightCap;
					pictureBox30.Location = location;
					pictureBox30 = null;
				}
				Debug.Print("start");
				myLCLC.Software.MenuButtonIndex = 1;
				myLCLC.Software.FanIndex = 1;
				Debug.Print("start1");
				NewLateBinding.LateSetComplex(MenuButtonCollection[myLCLC.Software.MenuButtonIndex], null, "image", new object[1] { myGraphics.MenuButtons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				Debug.Print("start2");
				NewLateBinding.LateSetComplex(FanButtonCollection[myLCLC.Software.FanIndex], null, "image", new object[1] { myGraphics.Buttons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				Debug.Print("start3");
				NewLateBinding.LateSetComplex(TempButtonCollection[myLCLC.Software.TemperatureIndex], null, "image", new object[1] { myGraphics.Buttons.Click }, null, null, OptimisticSet: false, RValueBase: true);
				Debug.Print("start4");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Debug.Print("stop");
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void InitializeGraphicControls()
	{
		try
		{
			foreach (object control in Controls)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(control);
				foreach (object item in (IEnumerable)NewLateBinding.LateGet(objectValue, null, "controls", new object[0], null, null, null))
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(item);
					foreach (object item2 in (IEnumerable)NewLateBinding.LateGet(objectValue2, null, "controls", new object[0], null, null, null))
					{
						object objectValue3 = RuntimeHelpers.GetObjectValue(item2);
						if (Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(objectValue3, null, "name", new object[0], null, null, null)), 16), "myNumericUpDown_", TextCompare: false) == 0)
						{
							NewLateBinding.LateSet(objectValue3, null, "backgroundimage", new object[1] { myGraphics.NumericUpDown.NumericUpDown }, null, null);
						}
						if (Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(objectValue3, null, "name", new object[0], null, null, null)), 11), "myCheckBox_", TextCompare: false) == 0)
						{
							NewLateBinding.LateSet(objectValue3, null, "backgroundimage", new object[1] { myGraphics.CheckBox.CheckBox }, null, null);
						}
					}
					foreach (object item3 in (IEnumerable)NewLateBinding.LateGet(objectValue2, null, "controls", new object[0], null, null, null))
					{
						object objectValue4 = RuntimeHelpers.GetObjectValue(item3);
						foreach (object item4 in (IEnumerable)NewLateBinding.LateGet(objectValue4, null, "controls", new object[0], null, null, null))
						{
							object objectValue5 = RuntimeHelpers.GetObjectValue(item4);
							if (Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(objectValue5, null, "name", new object[0], null, null, null)), 16), "myNumericUpDown_", TextCompare: false) == 0)
							{
								NewLateBinding.LateSet(objectValue5, null, "backgroundimage", new object[1] { myGraphics.NumericUpDown.NumericUpDown }, null, null);
							}
							if (Operators.CompareString(Strings.Left(Conversions.ToString(NewLateBinding.LateGet(objectValue5, null, "name", new object[0], null, null, null)), 11), "myCheckBox_", TextCompare: false) == 0)
							{
								NewLateBinding.LateSet(objectValue5, null, "backgroundimage", new object[1] { myGraphics.CheckBox.CheckBox }, null, null);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeDundas()
	{
		try
		{
			InitializeDundasTemperature();
			InitializeDundasFan();
			InitializeDundasChart();
			InitializeDundasKnob();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeDundasKnob()
	{
		try
		{
			GaugeContainer modeKnob = ModeKnob;
			modeKnob.Left = 340;
			modeKnob.Top = -10;
			modeKnob.Width = 125;
			modeKnob.Height = modeKnob.Width;
			modeKnob.Labels["Performance"].TextColor = myGraphics.ColorScheme.Knob.TextDimmed.Color;
			modeKnob.Labels["Silent"].TextColor = myGraphics.ColorScheme.Knob.TextDimmed.Color;
			modeKnob.Labels["User"].TextColor = myGraphics.ColorScheme.Knob.TextDimmed.Color;
			modeKnob.CircularGauges["Default"].Knobs["Default"].FillColor = myGraphics.ColorScheme.Knob.KnobFill.Color;
			modeKnob.CircularGauges["Default"].Knobs["Default"].FillGradientEndColor = myGraphics.ColorScheme.Knob.KnobEnd.Color;
			modeKnob.CircularGauges["Default"].Knobs["Default"].CapFillColor = myGraphics.ColorScheme.Knob.KnobCapFill.Color;
			modeKnob.CircularGauges["Default"].Knobs["Default"].CapFillGradientEndColor = myGraphics.ColorScheme.Knob.KnobCapEnd.Color;
			modeKnob.CircularGauges["Default"].Scales["Default"].MajorTickMark.FillColor = myGraphics.ColorScheme.Knob.Scale.MajorTickFill.Color;
			modeKnob.CircularGauges["Default"].Scales["Default"].MajorTickMark.BorderColor = myGraphics.ColorScheme.Knob.Scale.MajorTickBorder.Color;
			modeKnob.CircularGauges["Default"].Ranges[0].BorderColor = myGraphics.ColorScheme.Knob.RangeBorder.Color;
			modeKnob.CircularGauges["Default"].Ranges[0].FillColor = myGraphics.ColorScheme.Knob.RangeFill.Color;
			modeKnob.CircularGauges["Default"].Ranges[0].FillGradientEndColor = myGraphics.ColorScheme.Knob.RangeEnd.Color;
			modeKnob = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeDundasTemperature()
	{
		checked
		{
			try
			{
				TempGauge1.Left = 5;
				TempGauge1.Top = 5;
				TempGauge2.Left = 5;
				TempGauge2.Top = 130;
				InitializeTemperatureUnit();
				GaugeContainer tempGauge = TempGauge1;
				tempGauge.AntiAliasing = Dundas.Gauges.WinControl.AntiAliasing.All;
				tempGauge.TextAntiAliasingQuality = Dundas.Gauges.WinControl.TextAntiAliasingQuality.High;
				tempGauge.Width = 225;
				tempGauge.Height = 120;
				tempGauge.BackFrame.BackColor = myGraphics.ColorScheme.Temperature.Container.Background.Color;
				tempGauge.BackFrame.BorderColor = myGraphics.ColorScheme.Temperature.Container.Border.Color;
				NumericIndicator numericIndicator = TempGauge1.NumericIndicators["Average"];
				numericIndicator.Font = new Font("Agency FB", 8.26f);
				numericIndicator.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator.DecimalColor = numericIndicator.DigitColor;
				numericIndicator.SeparatorColor = Color.Transparent;
				numericIndicator.OffString = "OFF";
				numericIndicator.OutOfRangeString = "N/A";
				numericIndicator.FormatString = Conversions.ToString(Operators.ConcatenateObject("AVG ###.0", Interaction.IIf(myLCLC.Software.ConvertToFahrenheit, "F", "C")));
				numericIndicator = null;
				NumericIndicator numericIndicator2 = TempGauge1.NumericIndicators["Min"];
				numericIndicator2.Font = new Font("Agency FB", 8.26f);
				numericIndicator2.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator2.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator2.DecimalColor = numericIndicator2.DigitColor;
				numericIndicator2.SeparatorColor = Color.Transparent;
				numericIndicator2.OffString = "OFF";
				numericIndicator2.OutOfRangeString = "TOO LOW";
				numericIndicator2.FormatString = Conversions.ToString(Operators.ConcatenateObject("MIN ###.0", Interaction.IIf(myLCLC.Software.ConvertToFahrenheit, "F", "C")));
				numericIndicator2 = null;
				NumericIndicator numericIndicator3 = TempGauge1.NumericIndicators["Max"];
				numericIndicator3.Font = new Font("Agency FB", 8.26f);
				numericIndicator3.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator3.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator3.DecimalColor = numericIndicator3.DigitColor;
				numericIndicator3.SeparatorColor = Color.Transparent;
				numericIndicator3.OffString = "OFF";
				numericIndicator3.OutOfRangeString = "TOO HIGH";
				numericIndicator3.FormatString = Conversions.ToString(Operators.ConcatenateObject("MAX ###.0", Interaction.IIf(myLCLC.Software.ConvertToFahrenheit, "F", "C")));
				numericIndicator3 = null;
				NumericIndicator numericIndicator4 = TempGauge1.NumericIndicators["Current"];
				numericIndicator4.Font = new Font("Agency FB", 8.26f);
				numericIndicator4.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator4.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator4.DecimalColor = numericIndicator4.DigitColor;
				numericIndicator4.SeparatorColor = Color.Transparent;
				numericIndicator4.OffString = "OFF";
				numericIndicator4.OutOfRangeString = "RANGE";
				numericIndicator4.FormatString = Conversions.ToString(Operators.ConcatenateObject("###.0", Interaction.IIf(myLCLC.Software.ConvertToFahrenheit, "F", "C")));
				numericIndicator4 = null;
				NumericIndicator numericIndicator5 = TempGauge1.NumericIndicators["Caption"];
				numericIndicator5.Font = new Font("Agency FB", 8.26f);
				numericIndicator5.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator5.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator5.DecimalColor = numericIndicator5.DigitColor;
				numericIndicator5.SeparatorColor = Color.Transparent;
				numericIndicator5.OffString = "SENSOR NAME" + Strings.StrDup(9, " ");
				numericIndicator5 = null;
				int num4;
				if (myLCLC.Software.ConvertToFahrenheit)
				{
					int num = 0;
					int num3;
					do
					{
						float num2 = (float)(Math.Exp((double)num / 1.6 / 30.0 - 3.25) * 65.0) + 5f;
						StateIndicator stateIndicator = new StateIndicator();
						TempGauge1.StateIndicators.Add(stateIndicator);
						stateIndicator.IndicatorStyle = StateIndicatorStyle.RectangularLed;
						stateIndicator.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
						stateIndicator.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
						stateIndicator.ShadowOffset = 0f;
						stateIndicator.Parent = "";
						stateIndicator.Location.X = (float)((double)((float)num * 1.2f + 2f) / 1.65);
						stateIndicator.Location.Y = (float)(95.0 - Math.Round(num2));
						stateIndicator.Size.Width = 2.25f;
						stateIndicator.Size.Height = (float)Math.Round(num2);
						stateIndicator.ValueSource = "Default";
						State state = new State();
						state.Name = "StateLevel" + num;
						state.StartValue = (float)num * 0.6716f + define.TEMP_HUD_LOW;
						state.EndValue = 1000.0;
						stateIndicator.States.Add(state);
						state.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.RangeOK.Color;
						state.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
						if ((state.StartValue > (double)define.TEMP_HUD_CAUTION) & (state.StartValue < (double)define.TEMP_HUD_WARNING))
						{
							state.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.RangeCaution.Color;
						}
						else if (state.StartValue >= (double)define.TEMP_HUD_WARNING)
						{
							state.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.RangeAlert.Color;
						}
						num += 3;
						num3 = num;
						num4 = 131;
					}
					while (num3 <= num4);
				}
				else
				{
					int num5 = 0;
					int num7;
					do
					{
						float num6 = (float)(Math.Exp((double)num5 / 30.0 - 3.25) * 65.0) + 5f;
						StateIndicator stateIndicator2 = new StateIndicator();
						TempGauge1.StateIndicators.Add(stateIndicator2);
						stateIndicator2.IndicatorStyle = StateIndicatorStyle.RectangularLed;
						stateIndicator2.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
						stateIndicator2.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
						stateIndicator2.ShadowOffset = 0f;
						stateIndicator2.Parent = "";
						stateIndicator2.Location.X = (float)num5 * 1.2f + 2f;
						stateIndicator2.Location.Y = (float)(95.0 - Math.Round(num6));
						stateIndicator2.Size.Width = 2.25f;
						stateIndicator2.Size.Height = (float)Math.Round(num6);
						stateIndicator2.ValueSource = "Default";
						State state2 = new State();
						state2.Name = "StateLevel" + num5;
						state2.StartValue = (float)num5 * 0.625f + define.TEMP_HUD_LOW;
						state2.EndValue = 1000.0;
						stateIndicator2.States.Add(state2);
						state2.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.RangeOK.Color;
						state2.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
						if ((state2.StartValue > (double)define.TEMP_HUD_CAUTION) & (state2.StartValue < (double)define.TEMP_HUD_WARNING))
						{
							state2.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.RangeCaution.Color;
						}
						else if (state2.StartValue >= (double)define.TEMP_HUD_WARNING)
						{
							state2.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.RangeAlert.Color;
						}
						num5 += 2;
						num7 = num5;
						num4 = 78;
					}
					while (num7 <= num4);
				}
				tempGauge = null;
				GaugeContainer tempGauge2 = TempGauge2;
				tempGauge2.AntiAliasing = Dundas.Gauges.WinControl.AntiAliasing.All;
				tempGauge2.TextAntiAliasingQuality = Dundas.Gauges.WinControl.TextAntiAliasingQuality.High;
				tempGauge2.Width = 225;
				tempGauge2.Height = 120;
				tempGauge2.BackFrame.BackColor = myGraphics.ColorScheme.Temperature.Container.Background.Color;
				tempGauge2.BackFrame.BorderColor = myGraphics.ColorScheme.Temperature.Container.Border.Color;
				NumericIndicator numericIndicator6 = TempGauge2.NumericIndicators["Average"];
				numericIndicator6.Visible = false;
				numericIndicator6.Font = new Font("Agency FB", 8.26f);
				numericIndicator6.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator6.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator6.DecimalColor = numericIndicator6.DigitColor;
				numericIndicator6.SeparatorColor = Color.Transparent;
				numericIndicator6.OffString = "OFF";
				numericIndicator6.OutOfRangeString = "N/A";
				numericIndicator6.FormatString = "AVG ###   ";
				numericIndicator6 = null;
				NumericIndicator numericIndicator7 = TempGauge2.NumericIndicators["Min"];
				numericIndicator7.Visible = false;
				numericIndicator7.Font = new Font("Agency FB", 8.26f);
				numericIndicator7.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator7.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator7.DecimalColor = numericIndicator7.DigitColor;
				numericIndicator7.SeparatorColor = Color.Transparent;
				numericIndicator7.OffString = "OFF";
				numericIndicator7.OutOfRangeString = "TOO LOW";
				numericIndicator7.FormatString = "MIN ###   ";
				numericIndicator7 = null;
				NumericIndicator numericIndicator8 = TempGauge2.NumericIndicators["Max"];
				numericIndicator8.Visible = false;
				numericIndicator8.Font = new Font("Agency FB", 8.26f);
				numericIndicator8.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator8.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator8.DecimalColor = numericIndicator8.DigitColor;
				numericIndicator8.SeparatorColor = Color.Transparent;
				numericIndicator8.OffString = "OFF";
				numericIndicator8.OutOfRangeString = "TOO HIGH";
				numericIndicator8.FormatString = "MAX ###   ";
				numericIndicator8 = null;
				NumericIndicator numericIndicator9 = TempGauge2.NumericIndicators["Current"];
				numericIndicator9.Visible = false;
				numericIndicator9.Font = new Font("Agency FB", 8.26f);
				numericIndicator9.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator9.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator9.DecimalColor = numericIndicator9.DigitColor;
				numericIndicator9.SeparatorColor = Color.Transparent;
				numericIndicator9.OffString = "    dB";
				numericIndicator9.OutOfRangeString = "RANGE";
				numericIndicator9.FormatString = "    dB";
				numericIndicator9 = null;
				NumericIndicator numericIndicator10 = TempGauge2.NumericIndicators["Caption"];
				numericIndicator10.Font = new Font("Agency FB", 8.26f);
				numericIndicator10.LedDimColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
				numericIndicator10.DigitColor = myGraphics.ColorScheme.Temperature.NumericDisplay.Text.Color;
				numericIndicator10.DecimalColor = numericIndicator10.DigitColor;
				numericIndicator10.SeparatorColor = Color.Transparent;
				numericIndicator10.OffString = "SENSOR NAME" + Strings.StrDup(9, " ");
				numericIndicator10 = null;
				int num8 = 0;
				int num10;
				do
				{
					float num9 = (float)(Math.Exp((double)num8 / 30.0 - 3.25) * 65.0) + 5f;
					StateIndicator stateIndicator3 = new StateIndicator();
					TempGauge2.StateIndicators.Add(stateIndicator3);
					stateIndicator3.IndicatorStyle = StateIndicatorStyle.RectangularLed;
					stateIndicator3.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
					stateIndicator3.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.TextDimmed.Color;
					stateIndicator3.ShadowOffset = 0f;
					stateIndicator3.Parent = "";
					stateIndicator3.Location.X = (float)num8 * 1.2f + 2f;
					stateIndicator3.Location.Y = (float)(95.0 - Math.Round(num9));
					stateIndicator3.Size.Width = 2.25f;
					stateIndicator3.Size.Height = (float)Math.Round(num9);
					stateIndicator3.ValueSource = "Default";
					State state3 = new State();
					state3.Name = "StateLevel" + num8;
					state3.StartValue = (float)num8 * 0.3875f + define.NOISE_HUD_LOW;
					state3.EndValue = 1000.0;
					stateIndicator3.States.Add(state3);
					state3.FillColor = myGraphics.ColorScheme.Temperature.NumericDisplay.RangeOK.Color;
					state3.FillGradientType = Dundas.Gauges.WinControl.GradientType.None;
					num8 += 2;
					num10 = num8;
					num4 = 78;
				}
				while (num10 <= num4);
				tempGauge2 = null;
				FanGauge1.Left = 235;
				FanGauge1.Top = 5;
				FanGauge2.Left = 235;
				FanGauge2.Top = 130;
				GaugeContainer fanGauge = FanGauge1;
				fanGauge.AntiAliasing = Dundas.Gauges.WinControl.AntiAliasing.All;
				fanGauge.TextAntiAliasingQuality = Dundas.Gauges.WinControl.TextAntiAliasingQuality.High;
				fanGauge.Width = 225;
				fanGauge.Height = 120;
				fanGauge.BackColor = Color.Empty;
				fanGauge.BackFrame.BackColor = myGraphics.ColorScheme.Fan.Container.Background.Color;
				fanGauge.BackFrame.FrameColor = myGraphics.ColorScheme.Fan.Container.Border.Color;
				fanGauge.CircularGauges["Default"].BackFrame.BackColor = myGraphics.ColorScheme.Fan.Gauge.BackgroundFill.Color;
				fanGauge.CircularGauges["Default"].BackFrame.BackGradientEndColor = myGraphics.ColorScheme.Fan.Gauge.BackgroundEnd.Color;
				fanGauge.CircularGauges["Default"].BackFrame.FrameColor = myGraphics.ColorScheme.Fan.Gauge.BackFrameFill.Color;
				fanGauge.CircularGauges["Default"].BackFrame.FrameGradientEndColor = myGraphics.ColorScheme.Fan.Gauge.BackFrameEnd.Color;
				fanGauge.CircularGauges["Default"].BackFrame.BorderColor = myGraphics.ColorScheme.Fan.Gauge.Border.Color;
				fanGauge.CircularGauges["Default"].Pointers["Default"].BorderColor = myGraphics.ColorScheme.Fan.Pointer.Border.Color;
				fanGauge.CircularGauges["Default"].Pointers["Default"].FillColor = myGraphics.ColorScheme.Fan.Pointer.PointerFill.Color;
				fanGauge.CircularGauges["Default"].Pointers["Default"].FillGradientEndColor = myGraphics.ColorScheme.Fan.Pointer.PointerEnd.Color;
				fanGauge.CircularGauges["Default"].Pointers["Default"].CapFillColor = myGraphics.ColorScheme.Fan.Pointer.PointerCapFill.Color;
				fanGauge.CircularGauges["Default"].Pointers["Default"].CapFillGradientEndColor = myGraphics.ColorScheme.Fan.Pointer.PointerCapEnd.Color;
				fanGauge.CircularGauges["Default"].Scales["Default"].MajorTickMark.BorderColor = myGraphics.ColorScheme.Fan.Scale.MajorTickBorder.Color;
				fanGauge.CircularGauges["Default"].Scales["Default"].MajorTickMark.FillColor = myGraphics.ColorScheme.Fan.Scale.MajorTickFill.Color;
				fanGauge.CircularGauges["Default"].Scales["Default"].MajorTickMark.BorderWidth = 0;
				fanGauge.CircularGauges["Default"].Scales["Default"].MinorTickMark.BorderColor = myGraphics.ColorScheme.Fan.Scale.MinorTickBorder.Color;
				fanGauge.CircularGauges["Default"].Scales["Default"].MinorTickMark.FillColor = myGraphics.ColorScheme.Fan.Scale.MinorTickFill.Color;
				fanGauge.CircularGauges["Default"].Scales["Default"].MinorTickMark.BorderWidth = 0;
				fanGauge.CircularGauges["Default"].Scales["Default"].LabelStyle.TextColor = myGraphics.ColorScheme.Fan.Scale.Label.Color;
				fanGauge.Labels["RPM"].TextColor = myGraphics.ColorScheme.Fan.Label.Text.Color;
				NumericIndicator numericIndicator11 = FanGauge1.NumericIndicators["Min"];
				numericIndicator11.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator11.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator11.SeparatorColor = Color.Transparent;
				numericIndicator11.Font = new Font("Agency FB", 8.26f);
				numericIndicator11.OffString = "OFF";
				numericIndicator11.OutOfRangeString = "LIMIT";
				numericIndicator11.FormatString = "MIN 0### RPM";
				numericIndicator11 = null;
				NumericIndicator numericIndicator12 = FanGauge1.NumericIndicators["Max"];
				numericIndicator12.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator12.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator12.SeparatorColor = Color.Transparent;
				numericIndicator12.Font = new Font("Agency FB", 8.26f);
				numericIndicator12.OffString = "OFF";
				numericIndicator12.OutOfRangeString = "LIMIT";
				numericIndicator12.FormatString = "MAX 0### RPM";
				numericIndicator12 = null;
				NumericIndicator numericIndicator13 = FanGauge1.NumericIndicators["Average"];
				numericIndicator13.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator13.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator13.SeparatorColor = Color.Transparent;
				numericIndicator13.Font = new Font("Agency FB", 8.26f);
				numericIndicator13.OffString = "OFF";
				numericIndicator13.OutOfRangeString = "LIMIT";
				numericIndicator13.FormatString = "AVG 0### RPM";
				numericIndicator13 = null;
				NumericIndicator numericIndicator14 = FanGauge1.NumericIndicators["Current"];
				numericIndicator14.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator14.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator14.SeparatorColor = Color.Transparent;
				numericIndicator14.Font = new Font("Agency FB", 8.26f);
				numericIndicator14.OffString = "OFF";
				numericIndicator14.OutOfRangeString = "LIMIT";
				numericIndicator14.FormatString = "0### RPM";
				numericIndicator14 = null;
				NumericIndicator numericIndicator15 = FanGauge1.NumericIndicators["Caption"];
				numericIndicator15.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator15.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator15.SeparatorColor = Color.Transparent;
				numericIndicator15.Font = new Font("Agency FB", 8.26f);
				numericIndicator15.OffString = "FAN NAME" + Strings.StrDup(12, " ");
				numericIndicator15 = null;
				fanGauge = null;
				CalculatedValueAverage calculatedValueAverage = new CalculatedValueAverage();
				calculatedValueAverage.Name = "PumpSpeed";
				FanGauge2.Values["Default"].CalculatedValues.Add(calculatedValueAverage);
				calculatedValueAverage.Period = Conversions.ToLong(define.AVERAGE_TIME);
				calculatedValueAverage.PeriodType = DurationType.Seconds;
				GaugeContainer fanGauge2 = FanGauge2;
				fanGauge2.AntiAliasing = Dundas.Gauges.WinControl.AntiAliasing.All;
				fanGauge2.TextAntiAliasingQuality = Dundas.Gauges.WinControl.TextAntiAliasingQuality.High;
				fanGauge2.Width = 225;
				fanGauge2.Height = 120;
				fanGauge2.BackColor = Color.Empty;
				fanGauge2.BackFrame.BackColor = myGraphics.ColorScheme.Fan.Container.Background.Color;
				fanGauge2.BackFrame.FrameColor = myGraphics.ColorScheme.Fan.Container.Border.Color;
				fanGauge2.CircularGauges["Default"].BackFrame.BackColor = myGraphics.ColorScheme.Fan.Gauge.BackgroundFill.Color;
				fanGauge2.CircularGauges["Default"].BackFrame.BackGradientEndColor = myGraphics.ColorScheme.Fan.Gauge.BackgroundEnd.Color;
				fanGauge2.CircularGauges["Default"].BackFrame.FrameColor = myGraphics.ColorScheme.Fan.Gauge.BackFrameFill.Color;
				fanGauge2.CircularGauges["Default"].BackFrame.FrameGradientEndColor = myGraphics.ColorScheme.Fan.Gauge.BackFrameEnd.Color;
				fanGauge2.CircularGauges["Default"].BackFrame.BorderColor = myGraphics.ColorScheme.Fan.Gauge.Border.Color;
				fanGauge2.CircularGauges["Default"].Pointers["Default"].BorderColor = myGraphics.ColorScheme.Fan.Pointer.Border.Color;
				fanGauge2.CircularGauges["Default"].Pointers["Default"].FillColor = myGraphics.ColorScheme.Fan.Pointer.PointerFill.Color;
				fanGauge2.CircularGauges["Default"].Pointers["Default"].FillGradientEndColor = myGraphics.ColorScheme.Fan.Pointer.PointerEnd.Color;
				fanGauge2.CircularGauges["Default"].Pointers["Default"].CapFillColor = myGraphics.ColorScheme.Fan.Pointer.PointerCapFill.Color;
				fanGauge2.CircularGauges["Default"].Pointers["Default"].CapFillGradientEndColor = myGraphics.ColorScheme.Fan.Pointer.PointerCapEnd.Color;
				fanGauge2.CircularGauges["Default"].Scales["Default"].MajorTickMark.BorderColor = myGraphics.ColorScheme.Fan.Scale.MajorTickBorder.Color;
				fanGauge2.CircularGauges["Default"].Scales["Default"].MajorTickMark.FillColor = myGraphics.ColorScheme.Fan.Scale.MajorTickFill.Color;
				fanGauge2.CircularGauges["Default"].Scales["Default"].MajorTickMark.BorderWidth = 0;
				fanGauge2.CircularGauges["Default"].Scales["Default"].MinorTickMark.BorderColor = myGraphics.ColorScheme.Fan.Scale.MinorTickBorder.Color;
				fanGauge2.CircularGauges["Default"].Scales["Default"].MinorTickMark.FillColor = myGraphics.ColorScheme.Fan.Scale.MinorTickFill.Color;
				fanGauge2.CircularGauges["Default"].Scales["Default"].MinorTickMark.BorderWidth = 0;
				fanGauge2.CircularGauges["Default"].Scales["Default"].LabelStyle.TextColor = myGraphics.ColorScheme.Fan.Scale.Label.Color;
				fanGauge2.Labels["RPM"].TextColor = myGraphics.ColorScheme.Fan.Label.Text.Color;
				fanGauge2.CircularGauges["Default"].Pointers["Default"].ValueSource = "Default.PumpSpeed";
				NumericIndicator numericIndicator16 = FanGauge2.NumericIndicators["Min"];
				numericIndicator16.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator16.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator16.SeparatorColor = Color.Transparent;
				numericIndicator16.Font = new Font("Agency FB", 8.26f);
				numericIndicator16.OffString = "OFF";
				numericIndicator16.OutOfRangeString = "LIMIT";
				numericIndicator16.FormatString = "MIN 0### RPM";
				numericIndicator16 = null;
				NumericIndicator numericIndicator17 = FanGauge2.NumericIndicators["Max"];
				numericIndicator17.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator17.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator17.SeparatorColor = Color.Transparent;
				numericIndicator17.Font = new Font("Agency FB", 8.26f);
				numericIndicator17.OffString = "OFF";
				numericIndicator17.OutOfRangeString = "LIMIT";
				numericIndicator17.FormatString = "MAX 0### RPM";
				numericIndicator17 = null;
				NumericIndicator numericIndicator18 = FanGauge2.NumericIndicators["Average"];
				numericIndicator18.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator18.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator18.SeparatorColor = Color.Transparent;
				numericIndicator18.Font = new Font("Agency FB", 8.26f);
				numericIndicator18.OffString = "OFF";
				numericIndicator18.OutOfRangeString = "LIMIT";
				numericIndicator18.FormatString = "AVG 0### RPM";
				numericIndicator18 = null;
				NumericIndicator numericIndicator19 = FanGauge2.NumericIndicators["Current"];
				numericIndicator19.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator19.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator19.SeparatorColor = Color.Transparent;
				numericIndicator19.Font = new Font("Agency FB", 8.26f);
				numericIndicator19.OffString = "OFF";
				numericIndicator19.OutOfRangeString = "LIMIT";
				numericIndicator19.FormatString = "0### RPM";
				numericIndicator19.ValueSource = "Default.PumpSpeed";
				numericIndicator19 = null;
				NumericIndicator numericIndicator20 = FanGauge2.NumericIndicators["Caption"];
				numericIndicator20.LedDimColor = myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color;
				numericIndicator20.DigitColor = myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color;
				numericIndicator20.SeparatorColor = Color.Transparent;
				numericIndicator20.Font = new Font("Agency FB", 8.26f);
				numericIndicator20.OffString = "FAN NAME" + Strings.StrDup(12, " ");
				numericIndicator20 = null;
				fanGauge2 = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void InitializeDundasFan()
	{
		try
		{
			FanGauge1.Left = 235;
			FanGauge1.Top = 5;
			FanGauge2.Left = 235;
			FanGauge2.Top = 130;
			foreach (object control in PanelFanRPM.Controls)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(control);
				object instance = objectValue;
				NewLateBinding.LateSet(instance, null, "AntiAliasing", new object[1] { Dundas.Gauges.WinControl.AntiAliasing.All }, null, null);
				NewLateBinding.LateSet(instance, null, "TextAntiAliasingQuality", new object[1] { Dundas.Gauges.WinControl.TextAntiAliasingQuality.High }, null, null);
				NewLateBinding.LateSet(instance, null, "width", new object[1] { 225 }, null, null);
				NewLateBinding.LateSet(instance, null, "height", new object[1] { 120 }, null, null);
				NewLateBinding.LateSet(instance, null, "BackColor", new object[1] { Color.Empty }, null, null);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "BackFrame", new object[0], null, null, null), null, "BackColor", new object[1] { myGraphics.ColorScheme.Fan.Container.Background.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "BackFrame", new object[0], null, null, null), null, "FrameColor", new object[1] { myGraphics.ColorScheme.Fan.Container.Border.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "BackFrame", new object[0], null, null, null), null, "BackColor", new object[1] { myGraphics.ColorScheme.Fan.Gauge.BackgroundFill.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "BackFrame", new object[0], null, null, null), null, "BackGradientEndColor", new object[1] { myGraphics.ColorScheme.Fan.Gauge.BackgroundEnd.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "BackFrame", new object[0], null, null, null), null, "FrameColor", new object[1] { myGraphics.ColorScheme.Fan.Gauge.BackFrameFill.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "BackFrame", new object[0], null, null, null), null, "FrameGradientEndColor", new object[1] { myGraphics.ColorScheme.Fan.Gauge.BackFrameEnd.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "BackFrame", new object[0], null, null, null), null, "BorderColor", new object[1] { myGraphics.ColorScheme.Fan.Gauge.Border.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Pointers", new object[1] { "Default" }, null, null, null), null, "BorderColor", new object[1] { myGraphics.ColorScheme.Fan.Pointer.Border.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Pointers", new object[1] { "Default" }, null, null, null), null, "FillColor", new object[1] { myGraphics.ColorScheme.Fan.Pointer.PointerFill.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Pointers", new object[1] { "Default" }, null, null, null), null, "FillGradientEndColor", new object[1] { myGraphics.ColorScheme.Fan.Pointer.PointerEnd.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Pointers", new object[1] { "Default" }, null, null, null), null, "CapFillColor", new object[1] { myGraphics.ColorScheme.Fan.Pointer.PointerCapFill.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Pointers", new object[1] { "Default" }, null, null, null), null, "CapFillGradientEndColor", new object[1] { myGraphics.ColorScheme.Fan.Pointer.PointerCapEnd.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Scales", new object[1] { "Default" }, null, null, null), null, "MajorTickMark", new object[0], null, null, null), null, "BorderColor", new object[1] { myGraphics.ColorScheme.Fan.Scale.MajorTickBorder.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Scales", new object[1] { "Default" }, null, null, null), null, "MajorTickMark", new object[0], null, null, null), null, "FillColor", new object[1] { myGraphics.ColorScheme.Fan.Scale.MajorTickFill.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Scales", new object[1] { "Default" }, null, null, null), null, "MajorTickMark", new object[0], null, null, null), null, "BorderWidth", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Scales", new object[1] { "Default" }, null, null, null), null, "MinorTickMark", new object[0], null, null, null), null, "BorderColor", new object[1] { myGraphics.ColorScheme.Fan.Scale.MinorTickBorder.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Scales", new object[1] { "Default" }, null, null, null), null, "MinorTickMark", new object[0], null, null, null), null, "FillColor", new object[1] { myGraphics.ColorScheme.Fan.Scale.MinorTickFill.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Scales", new object[1] { "Default" }, null, null, null), null, "MinorTickMark", new object[0], null, null, null), null, "BorderWidth", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "CircularGauges", new object[1] { "Default" }, null, null, null), null, "Scales", new object[1] { "Default" }, null, null, null), null, "LabelStyle", new object[0], null, null, null), null, "TextColor", new object[1] { myGraphics.ColorScheme.Fan.Scale.Label.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Labels", new object[1] { "RPM" }, null, null, null), null, "TextColor", new object[1] { myGraphics.ColorScheme.Fan.Label.Text.Color }, null, null, OptimisticSet: false, RValueBase: true);
				object instance2 = NewLateBinding.LateGet(instance, null, "numericindicators", new object[1] { "Min" }, null, null, null);
				NewLateBinding.LateSetComplex(instance2, null, "LedDimColor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance2, null, "digitcolor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance2, null, "OffString", new object[1] { "OFF" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance2, null, "OutOfRangeString", new object[1] { "LIMIT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance2, null, "FormatString", new object[1] { "MIN 0### RPM" }, null, null, OptimisticSet: false, RValueBase: true);
				instance2 = null;
				object instance3 = NewLateBinding.LateGet(instance, null, "numericindicators", new object[1] { "Max" }, null, null, null);
				NewLateBinding.LateSetComplex(instance3, null, "LedDimColor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "digitcolor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "OffString", new object[1] { "OFF" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "OutOfRangeString", new object[1] { "LIMIT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "FormatString", new object[1] { "MAX 0### RPM" }, null, null, OptimisticSet: false, RValueBase: true);
				instance3 = null;
				object instance4 = NewLateBinding.LateGet(instance, null, "numericindicators", new object[1] { "Average" }, null, null, null);
				NewLateBinding.LateSetComplex(instance4, null, "LedDimColor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance4, null, "digitcolor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance4, null, "OffString", new object[1] { "OFF" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance4, null, "OutOfRangeString", new object[1] { "LIMIT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance4, null, "FormatString", new object[1] { "AVG 0### RPM" }, null, null, OptimisticSet: false, RValueBase: true);
				instance4 = null;
				object instance5 = NewLateBinding.LateGet(instance, null, "numericindicators", new object[1] { "Current" }, null, null, null);
				NewLateBinding.LateSetComplex(instance5, null, "LedDimColor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance5, null, "digitcolor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance5, null, "OffString", new object[1] { "OFF" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance5, null, "OutOfRangeString", new object[1] { "LIMIT" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance5, null, "FormatString", new object[1] { "0### RPM" }, null, null, OptimisticSet: false, RValueBase: true);
				instance5 = null;
				object instance6 = NewLateBinding.LateGet(instance, null, "numericindicators", new object[1] { "Caption" }, null, null, null);
				NewLateBinding.LateSetComplex(instance6, null, "LedDimColor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.TextDimmed.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance6, null, "digitcolor", new object[1] { myGraphics.ColorScheme.Fan.NumericDisplay.Text.Color }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance6, null, "offstring", new object[1] { "FAN NAME" + Strings.StrDup(12, " ") }, null, null, OptimisticSet: false, RValueBase: true);
				instance6 = null;
				instance = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeDundasChart()
	{
		checked
		{
			try
			{
				int num = 1;
				int num2;
				int num3;
				do
				{
					TempChart.Series[num - 1].LegendText = myLCLC.Temperature[num].Name;
					FanChart.Series[num - 1].LegendText = myLCLC.Fan[num].Name;
					num++;
					num2 = num;
					num3 = 1;
				}
				while (num2 <= num3);
				TempChart.ChartAreas["Default"].AxisY.LabelStyle.FontAngle = 45;
				TempChart.Legends["Default"].Font = new Font("Arial", 6f, FontStyle.Regular);
				foreach (object control in PanelGraphs.Controls)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(control);
					object instance = objectValue;
					NewLateBinding.LateSet(instance, null, "AntiAliasing", new object[1] { Dundas.Charting.WinControl.AntiAliasing.All }, null, null);
					NewLateBinding.LateSet(instance, null, "TextAntiAliasingQuality", new object[1] { Dundas.Charting.WinControl.TextAntiAliasingQuality.High }, null, null);
					NewLateBinding.LateSet(instance, null, "Height", new object[1] { 240 }, null, null);
					NewLateBinding.LateSet(instance, null, "Width", new object[1] { 230 }, null, null);
					NewLateBinding.LateSet(instance, null, "BorderWidth", new object[1] { 0 }, null, null);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Titles", new object[1] { 0 }, null, null, null), null, "Font", new object[1]
					{
						new Font("Arial", 8f, FontStyle.Bold)
					}, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Titles", new object[1] { 0 }, null, null, null), null, "Color", new object[1] { myGraphics.ColorScheme.General.Text.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "BorderSkin", new object[0], null, null, null), null, "SkinStyle", new object[1] { BorderSkinStyle.None }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSet(instance, null, "BackColor", new object[1] { Color.Transparent }, null, null);
					NewLateBinding.LateSet(instance, null, "BorderColor", new object[1] { Color.White }, null, null);
					NewLateBinding.LateSet(instance, null, "BorderStyle", new object[1] { ChartDashStyle.Solid }, null, null);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "InnerPlotPosition", new object[0], null, null, null), null, "Auto", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "InnerPlotPosition", new object[0], null, null, null), null, "X", new object[1] { 12 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "InnerPlotPosition", new object[0], null, null, null), null, "Y", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "InnerPlotPosition", new object[0], null, null, null), null, "Height", new object[1] { 90 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "InnerPlotPosition", new object[0], null, null, null), null, "Width", new object[1] { 80 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "BackColor", new object[1] { myGraphics.ColorScheme.Chart.Background.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisX", new object[0], null, null, null), null, "LineColor", new object[1] { myGraphics.ColorScheme.Chart.Axis.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisX", new object[0], null, null, null), null, "MajorTickMark", new object[0], null, null, null), null, "LineColor", new object[1] { myGraphics.ColorScheme.Chart.Axis.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisX", new object[0], null, null, null), null, "LabelStyle", new object[0], null, null, null), null, "FontColor", new object[1] { myGraphics.ColorScheme.Chart.AxisText.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisX", new object[0], null, null, null), null, "LineWidth", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisX", new object[0], null, null, null), null, "MajorGrid", new object[0], null, null, null), null, "Enabled", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisX", new object[0], null, null, null), null, "LabelStyle", new object[0], null, null, null), null, "Enabled", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisX", new object[0], null, null, null), null, "MajorTickMark", new object[0], null, null, null), null, "Enabled", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisY", new object[0], null, null, null), null, "LineColor", new object[1] { myGraphics.ColorScheme.Chart.Axis.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisY", new object[0], null, null, null), null, "MajorTickMark", new object[0], null, null, null), null, "LineColor", new object[1] { myGraphics.ColorScheme.Chart.Axis.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisY", new object[0], null, null, null), null, "LabelStyle", new object[0], null, null, null), null, "FontColor", new object[1] { myGraphics.ColorScheme.Chart.AxisText.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "AxisY", new object[0], null, null, null), null, "LineWidth", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "BorderStyle", new object[1] { ChartDashStyle.Solid }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "BorderWidth", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null), null, "BorderColor", new object[1] { Color.White }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Legends", new object[1] { "Default" }, null, null, null), null, "BackColor", new object[1] { myGraphics.ColorScheme.Chart.LegendBackground.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Legends", new object[1] { "Default" }, null, null, null), null, "FontColor", new object[1] { myGraphics.ColorScheme.Chart.LegendText.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Legends", new object[1] { "Default" }, null, null, null), null, "LegendStyle", new object[1] { LegendStyle.Column }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Legends", new object[1] { "Default" }, null, null, null), null, "Font", new object[1]
					{
						new Font("Arial", 6f, FontStyle.Regular)
					}, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Series", new object[1] { "Series1" }, null, null, null), null, "Color", new object[1] { myGraphics.ColorScheme.Chart.ChartSeries1Color.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Series", new object[1] { "Series1" }, null, null, null), null, "ShadowColor", new object[1] { myGraphics.ColorScheme.Chart.ChartSeriesShadow.Color }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Series", new object[1] { "Series1" }, null, null, null), null, "ShadowOffset", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					object instance2 = NewLateBinding.LateGet(instance, null, "ChartAreas", new object[1] { "Default" }, null, null, null);
					object instance3 = NewLateBinding.LateGet(instance2, null, "AxisX", new object[0], null, null, null);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "LabelStyle", new object[0], null, null, null), null, "Font", new object[1]
					{
						new Font("Arial", 8f, FontStyle.Regular)
					}, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "labelstyle", new object[0], null, null, null), null, "fontangle", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance3, null, "IntervalAutoMode", new object[1] { IntervalAutoMode.FixedCount }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance3, null, "IntervalType", new object[1] { DateTimeIntervalType.Minutes }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance3, null, "interval", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "View", new object[0], null, null, null), null, "Zoomable", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "Enabled", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "PositionInside", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "MajorGrid", new object[0], null, null, null), null, "Interval", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "MajorGrid", new object[0], null, null, null), null, "LineColor", new object[1] { Color.DarkGray }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "MajorGrid", new object[0], null, null, null), null, "LineStyle", new object[1] { ChartDashStyle.Dash }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "MajorGrid", new object[0], null, null, null), null, "LineWidth", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance3, null, "Crossing", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "View", new object[0], null, null, null), null, "Zoomable", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "Enabled", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "PositionInside", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "Size", new object[1] { 10 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "Buttons", new object[1] { ScrollBarButtonStyle.SmallScroll }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "BackColor", new object[1] { Color.LightGray }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "ButtonColor", new object[1] { Color.Gray }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "ScrollBar", new object[0], null, null, null), null, "LineColor", new object[1] { Color.Black }, null, null, OptimisticSet: false, RValueBase: true);
					instance3 = null;
					object instance4 = NewLateBinding.LateGet(instance2, null, "AxisY", new object[0], null, null, null);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "LabelStyle", new object[0], null, null, null), null, "Font", new object[1]
					{
						new Font("Arial", 8f, FontStyle.Regular)
					}, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "labelstyle", new object[0], null, null, null), null, "fontangle", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance4, null, "Maximum", new object[1] { double.NaN }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance4, null, "Minimum", new object[1] { double.NaN }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "View", new object[0], null, null, null), null, "Zoomable", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "ScrollBar", new object[0], null, null, null), null, "Enabled", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "ScrollBar", new object[0], null, null, null), null, "PositionInside", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "MajorGrid", new object[0], null, null, null), null, "LineColor", new object[1] { Color.DarkGray }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "MajorGrid", new object[0], null, null, null), null, "LineStyle", new object[1] { ChartDashStyle.Dash }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "MajorGrid", new object[0], null, null, null), null, "LineWidth", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					instance4 = null;
					object instance5 = NewLateBinding.LateGet(instance2, null, "CursorX", new object[0], null, null, null);
					NewLateBinding.LateSetComplex(instance5, null, "AutoScroll", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					instance5 = null;
					object instance6 = NewLateBinding.LateGet(instance2, null, "CursorY", new object[0], null, null, null);
					NewLateBinding.LateSetComplex(instance6, null, "AutoScroll", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					instance6 = null;
					instance2 = null;
					instance = null;
				}
				Chart tempChart = TempChart;
				tempChart.Left = 5;
				tempChart.Top = 10;
				tempChart.Titles[0].Text = "Liquid Temperature";
				Axis axisY = tempChart.ChartAreas["Default"].AxisY;
				if (myLCLC.Software.ConvertToFahrenheit)
				{
					axisY.Interval = 10.0;
					axisY.Maximum = 160.0;
					axisY.Minimum = 60.0;
					axisY.MajorGrid.Interval = 20.0;
				}
				else
				{
					axisY.Interval = 5.0;
					axisY.Maximum = 70.0;
					axisY.Minimum = 20.0;
					axisY.MajorGrid.Interval = 10.0;
				}
				axisY = null;
				tempChart = null;
				Chart fanChart = FanChart;
				fanChart.Left = 220;
				fanChart.Top = 10;
				fanChart.Titles[0].Text = "Fan Speed";
				Axis axisY2 = fanChart.ChartAreas["Default"].AxisY;
				axisY2.Interval = 500.0;
				axisY2.Maximum = 2500.0;
				axisY2.Minimum = 500.0;
				axisY2.MajorGrid.Interval = 500.0;
				axisY2 = null;
				fanChart = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void InitializeSkinChangeBox()
	{
		try
		{
			switch (myLCLC.Software.SelectedSkin)
			{
			case 1:
				SkinSelectBox.BackColor = myGraphics.ColorScheme.General.Background.Color;
				SkinSelectBox.Text = "Night";
				break;
			case 2:
				SkinSelectBox.BackColor = myGraphics.ColorScheme.General.Background.Color;
				SkinSelectBox.Text = "Ocean";
				break;
			default:
				Debug.Print("No such skin");
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeTemperatureUnit()
	{
		if (myLCLC.Software.ConvertToFahrenheit)
		{
			define.TEMP_ALARM_ON_HIGH = (float)((double)define.TEMP_ALARM_ON_HIGH * 1.8 + 32.0);
			define.TEMP_ALARM_ON_LOW = (float)((double)define.TEMP_ALARM_ON_LOW * 1.8 + 32.0);
			define.TEMP_ALARM_OFF_HIGH = (float)((double)define.TEMP_ALARM_OFF_HIGH * 1.8 + 32.0);
			define.TEMP_ALARM_OFF_LOW = (float)((double)define.TEMP_ALARM_OFF_LOW * 1.8 + 32.0);
			define.TEMP_SETPOINT_HIGH = (float)((double)define.TEMP_SETPOINT_HIGH * 1.8 + 32.0);
			define.TEMP_SETPOINT_LOW = (float)((double)define.TEMP_SETPOINT_LOW * 1.8 + 32.0);
			define.TEMP_SENSORINPUT_HIGH = (float)((double)define.TEMP_SENSORINPUT_HIGH * 1.8);
			define.TEMP_SENSORINPUT_LOW = (float)((double)define.TEMP_SENSORINPUT_LOW * 1.8);
			define.TEMP_HUD_LOW = (float)((double)define.TEMP_HUD_LOW * 1.8 + 32.0);
			define.TEMP_HUD_CAUTION = (float)((double)define.TEMP_HUD_CAUTION * 1.8 + 32.0);
			define.TEMP_HUD_WARNING = (float)((double)define.TEMP_HUD_WARNING * 1.8 + 32.0);
			define.TEMP_HUD_HIGH = (float)((double)define.TEMP_HUD_HIGH * 1.8 + 32.0);
			labelAlarmOFF.Text = "°F";
			labelAlarmON.Text = "°F";
			labelSetpoint.Text = "°F";
			Label26.Text = "°F";
		}
		else
		{
			labelAlarmOFF.Text = "°C";
			labelAlarmON.Text = "°C";
			labelSetpoint.Text = "°C";
			Label26.Text = "°C";
		}
		UpdateFanSettings();
		UpdateTempSettings();
	}

	private void UpdateSoftwareSettings()
	{
		try
		{
			myCheckBox_Fahrenheit.Image = myTickmark(myLCLC.Software.ConvertToFahrenheit);
			myCheckBox_Minimized.Image = myTickmark(myLCLC.Software.RunMinimized);
			myCheckBox_Startup.Image = myTickmark(myLCLC.Software.RunOnStartup);
			myCheckBox_EnableLog.Image = myTickmark(myLCLC.Software.EnableLog);
			myNumericUpDownTextBox_LogInterval.Text = Conversions.ToString(myLCLC.Software.LogInterval);
			myNumericUpDownTextBox_Statistics.Text = Conversions.ToString(myLCLC.Software.Statistics);
			myCheckBox_EnableLED.Image = myTickmark(myLCLC.Software.LCDLEDDisplays.LEDActive);
			myNumericUpDownTextBox_ColorR.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LED_ColorR);
			myNumericUpDownTextBox_ColorG.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LED_ColorG);
			myNumericUpDownTextBox_ColorB.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LED_ColorB);
			myNumericUpDownTextBox_LCDBacklight.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LCDBacklight);
			myNumericUpDownTextBox_LCDContrast.Text = Conversions.ToString(myLCLC.Software.LCDLEDDisplays.LCDContrast);
			myTextBox_LCDUser.Text = myLCLC.Software.LCDLEDDisplays.LCDText0_19;
			myTextBox_LCDUser2.Text = myLCLC.Software.LCDLEDDisplays.LCDText20_39;
			myCheckBox_EnableLCD.Image = myTickmark(myLCLC.Software.LCDLEDDisplays.LCDActive);
			myCheckBox_LCDF1.Image = myTickmark(myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[1]);
			myCheckBox_LCDF2.Image = myTickmark(myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[2]);
			myCheckBox_LCDT1.Image = myTickmark(myLCLC.Software.LCDLEDDisplays.LCDShow_Temp[1]);
			myCheckBox_LCDT2.Image = myTickmark(myLCLC.Software.LCDLEDDisplays.LCDShow_Temp[2]);
			myCheckBox_LCDUser.Image = myTickmark(myLCLC.Software.LCDLEDDisplays.LCDShow_User);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateLEDColor()
	{
		try
		{
			if (myLCLC.Software.LCDLEDDisplays.LEDActive)
			{
				Label21.ForeColor = SystemColors.ControlDark;
				Label22.ForeColor = SystemColors.ControlDark;
				Label23.ForeColor = SystemColors.ControlDark;
				myNumericUpDownTextBox_ColorR.BackColor = SystemColors.ActiveBorder;
				myNumericUpDownTextBox_ColorR.ForeColor = SystemColors.ControlDark;
				myNumericUpDownTextBox_ColorG.BackColor = SystemColors.ActiveBorder;
				myNumericUpDownTextBox_ColorG.ForeColor = SystemColors.ControlDark;
				myNumericUpDownTextBox_ColorB.BackColor = SystemColors.ActiveBorder;
				myNumericUpDownTextBox_ColorB.ForeColor = SystemColors.ControlDark;
			}
			else
			{
				Label21.ForeColor = SystemColors.ControlLight;
				Label22.ForeColor = SystemColors.ControlLight;
				Label23.ForeColor = SystemColors.ControlLight;
				myNumericUpDownTextBox_ColorR.BackColor = SystemColors.Window;
				myNumericUpDownTextBox_ColorR.ForeColor = SystemColors.WindowText;
				myNumericUpDownTextBox_ColorG.BackColor = SystemColors.Window;
				myNumericUpDownTextBox_ColorG.ForeColor = SystemColors.WindowText;
				myNumericUpDownTextBox_ColorB.BackColor = SystemColors.Window;
				myNumericUpDownTextBox_ColorB.ForeColor = SystemColors.WindowText;
			}
			SolidBrush brush = new SolidBrush(Color.FromArgb(255, 128, 128, 128));
			SolidBrush brush2 = new SolidBrush(Color.FromArgb(255, myLCLC.Software.LCDLEDDisplays.LED_ColorR, myLCLC.Software.LCDLEDDisplays.LED_ColorG, myLCLC.Software.LCDLEDDisplays.LED_ColorB));
			Bitmap bitmap = new Bitmap(230, 20);
			Rectangle rect = new Rectangle(0, 0, 230, 20);
			Region region = new Region(rect);
			Graphics graphics = Graphics.FromImage(bitmap);
			if (myLCLC.Software.LCDLEDDisplays.LEDActive)
			{
				graphics.FillRegion(brush, region);
			}
			else
			{
				graphics.FillRegion(brush2, region);
			}
			PictureBox_LEDColor.BackgroundImage = bitmap;
			PictureBox_LEDColor.Refresh();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			WriteToErrorLog(1, ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateFanSettings()
	{
		try
		{
			TextBox_FanName.Text = myLCLC.Fan[myLCLC.Software.FanIndex].Name;
			myNumericUpDownTextBox_FanAlarmThreshold.Text = Conversions.ToString(myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Threshold);
			myNumericUpDownTextBox_FanAlarmHysteresis.Text = Conversions.ToString(myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Delay);
			myNumericUpDownTextBox_Setpoint.Text = Conversions.ToString(myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint);
			myNumericUpDownTextBox_SensorInput.Text = Conversions.ToString(myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.SensorInput);
			myCheckBox_FanAlarmEnabled.Image = myTickmark(myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Enabled);
			if (myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Enabled)
			{
				Label10.ForeColor = SystemColors.ControlLight;
				Label3.ForeColor = SystemColors.ControlLight;
				Label24.ForeColor = SystemColors.ControlLight;
				Label28.ForeColor = SystemColors.ControlLight;
				myNumericUpDownTextBox_FanAlarmThreshold.BackColor = SystemColors.Window;
				myNumericUpDownTextBox_FanAlarmHysteresis.BackColor = SystemColors.Window;
				myNumericUpDownTextBox_FanAlarmThreshold.ForeColor = SystemColors.WindowText;
				myNumericUpDownTextBox_FanAlarmHysteresis.ForeColor = SystemColors.WindowText;
			}
			else
			{
				Label10.ForeColor = SystemColors.ControlDark;
				Label3.ForeColor = SystemColors.ControlDark;
				Label24.ForeColor = SystemColors.ControlDark;
				Label28.ForeColor = SystemColors.ControlDark;
				myNumericUpDownTextBox_FanAlarmThreshold.BackColor = SystemColors.ActiveBorder;
				myNumericUpDownTextBox_FanAlarmHysteresis.BackColor = SystemColors.ActiveBorder;
				myNumericUpDownTextBox_FanAlarmThreshold.ForeColor = SystemColors.ControlDark;
				myNumericUpDownTextBox_FanAlarmHysteresis.ForeColor = SystemColors.ControlDark;
			}
			UpdateDundasControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateTempSettings()
	{
		try
		{
			TextBox_TempName.Text = myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Name;
			myNumericUpDownTextBox_TempAlarmThreshold.Text = Conversions.ToString(myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Threshold);
			myNumericUpDownTextBox_TempDelay.Text = Conversions.ToString(myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Delay);
			myCheckBox_DisplayInTaskbar.Image = myTickmark(myLCLC.Temperature[myLCLC.Software.TemperatureIndex].VisibleInSystemTray);
			myCheckBox_TempAlarmEnabled.Image = myTickmark(myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Enabled);
			if (myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Enabled)
			{
				Label1.ForeColor = SystemColors.ControlLight;
				Label16.ForeColor = SystemColors.ControlLight;
				labelAlarmOFF.ForeColor = SystemColors.ControlLight;
				labelAlarmON.ForeColor = SystemColors.ControlLight;
				myNumericUpDownTextBox_TempDelay.BackColor = SystemColors.Window;
				myNumericUpDownTextBox_TempAlarmThreshold.BackColor = SystemColors.Window;
				myNumericUpDownTextBox_TempDelay.ForeColor = SystemColors.WindowText;
				myNumericUpDownTextBox_TempAlarmThreshold.ForeColor = SystemColors.WindowText;
			}
			else
			{
				Label1.ForeColor = SystemColors.ControlDark;
				Label16.ForeColor = SystemColors.ControlDark;
				labelAlarmON.ForeColor = SystemColors.ControlDark;
				labelAlarmOFF.ForeColor = SystemColors.ControlDark;
				myNumericUpDownTextBox_TempDelay.BackColor = SystemColors.ActiveBorder;
				myNumericUpDownTextBox_TempAlarmThreshold.BackColor = SystemColors.ActiveBorder;
				myNumericUpDownTextBox_TempDelay.ForeColor = SystemColors.ControlDark;
				myNumericUpDownTextBox_TempAlarmThreshold.ForeColor = SystemColors.ControlDark;
			}
			UpdateDundasControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateDundasControls()
	{
		checked
		{
			try
			{
				int num = 1;
				int num2;
				int num3;
				do
				{
					object instance = TempGaugeCollection[num];
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "NumericIndicators", new object[1] { "Caption" }, null, null, null), null, "OffString", new object[1] { myLCLC.Temperature[num].Name + Strings.StrDup(20, " ") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Values", new object[1] { "Default" }, null, null, null), null, "CalculatedValues", new object[1] { "Min" }, null, null, null), null, "Period", new object[1] { myLCLC.Software.Statistics }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "values", new object[1] { "Default" }, null, null, null), null, "calculatedValues", new object[1] { "Min" }, null, null, null), null, "periodtype", new object[1] { DurationType.Minutes }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Values", new object[1] { "Default" }, null, null, null), null, "CalculatedValues", new object[1] { "Max" }, null, null, null), null, "Period", new object[1] { myLCLC.Software.Statistics }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "values", new object[1] { "Default" }, null, null, null), null, "calculatedValues", new object[1] { "Max" }, null, null, null), null, "periodtype", new object[1] { DurationType.Minutes }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Values", new object[1] { "Default" }, null, null, null), null, "CalculatedValues", new object[1] { "Average" }, null, null, null), null, "Period", new object[1] { myLCLC.Software.Statistics }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "values", new object[1] { "Default" }, null, null, null), null, "calculatedValues", new object[1] { "Average" }, null, null, null), null, "periodtype", new object[1] { DurationType.Minutes }, null, null, OptimisticSet: false, RValueBase: true);
					instance = null;
					object instance2 = FanGaugeCollection[num];
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(FanGaugeCollection[num], null, "NumericIndicators", new object[1] { "Caption" }, null, null, null), null, "OffString", new object[1] { myLCLC.Fan[num].Name + Strings.StrDup(20, " ") }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance2, null, "Values", new object[1] { "Default" }, null, null, null), null, "CalculatedValues", new object[1] { "Min" }, null, null, null), null, "Period", new object[1] { myLCLC.Software.Statistics }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance2, null, "values", new object[1] { "Default" }, null, null, null), null, "calculatedValues", new object[1] { "Min" }, null, null, null), null, "periodtype", new object[1] { DurationType.Minutes }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance2, null, "Values", new object[1] { "Default" }, null, null, null), null, "CalculatedValues", new object[1] { "Max" }, null, null, null), null, "Period", new object[1] { myLCLC.Software.Statistics }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance2, null, "values", new object[1] { "Default" }, null, null, null), null, "calculatedValues", new object[1] { "Max" }, null, null, null), null, "periodtype", new object[1] { DurationType.Minutes }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance2, null, "Values", new object[1] { "Default" }, null, null, null), null, "CalculatedValues", new object[1] { "Average" }, null, null, null), null, "Period", new object[1] { myLCLC.Software.Statistics }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance2, null, "values", new object[1] { "Default" }, null, null, null), null, "calculatedValues", new object[1] { "Average" }, null, null, null), null, "periodtype", new object[1] { DurationType.Minutes }, null, null, OptimisticSet: false, RValueBase: true);
					instance2 = null;
					num++;
					num2 = num;
					num3 = 2;
				}
				while (num2 <= num3);
				num = 1;
				int num4;
				do
				{
					TempChart.Series[num - 1].LegendText = myLCLC.Temperature[num].Name;
					FanChart.Series[num - 1].LegendText = myLCLC.Fan[num].Name;
					num++;
					num4 = num;
					num3 = 1;
				}
				while (num4 <= num3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void UpdateLEDSettings(int index)
	{
		try
		{
			switch (index)
			{
			case 1:
				break;
			case 2:
				break;
			case 3:
				break;
			case 4:
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateChart()
	{
		checked
		{
			try
			{
				DataTable data = TempGauge1.Values["Default"].GetData();
				DataTable data2 = TempGauge2.Values["Default"].GetData();
				DataTable data3 = FanGauge1.Values["Default"].GetData();
				DataTable data4 = FanGauge2.Values["Default"].GetData();
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(data);
				dataSet.Tables.Add(data2);
				dataSet.Tables.Add(data3);
				dataSet.Tables.Add(data4);
				int num = 0;
				int num2;
				int num3;
				do
				{
					DataView dataView = new DataView(dataSet.Tables[num]);
					TempChart.Series[num].Points.Clear();
					TempChart.Series[num].Points.DataBindXY(dataView, "DateStamp", dataView, "Value");
					num++;
					num2 = num;
					num3 = 0;
				}
				while (num2 <= num3);
				num = 0;
				int num4;
				do
				{
					DataView dataView2 = new DataView(dataSet.Tables[num + 2]);
					FanChart.Series[num].Points.Clear();
					FanChart.Series[num].Points.DataBindXY(dataView2, "DateStamp", dataView2, "Value");
					num++;
					num4 = num;
					num3 = 0;
				}
				while (num4 <= num3);
				TempChart.ChartAreas["Default"].AxisX.Maximum = DateTime.Now.ToOADate();
				TempChart.ChartAreas["Default"].AxisX.Minimum = DateTime.Now.AddMinutes(-1.0).ToOADate();
				FanChart.ChartAreas["Default"].AxisX.Maximum = DateTime.Now.ToOADate();
				FanChart.ChartAreas["Default"].AxisX.Minimum = DateTime.Now.AddMinutes(-1.0).ToOADate();
				TempChart.ChartAreas[0].ReCalc();
				TempChart.Invalidate();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void UpdateKnob()
	{
		try
		{
			ModeKnob.Labels["Performance"].TextColor = myGraphics.ColorScheme.Knob.TextDimmed.Color;
			ModeKnob.Labels["Silent"].TextColor = myGraphics.ColorScheme.Knob.TextDimmed.Color;
			ModeKnob.Labels["User"].TextColor = myGraphics.ColorScheme.Knob.TextDimmed.Color;
			LabelExtreme.ForeColor = Color.DimGray;
			LabelSilent.ForeColor = Color.DimGray;
			LabelUser.ForeColor = Color.DimGray;
			switch (myLCLC.Software.RunningMode)
			{
			case 0:
				ModeKnob.Labels["User"].TextColor = myGraphics.ColorScheme.Knob.Text.Color;
				LabelUser.ForeColor = Color.White;
				break;
			case 1:
				ModeKnob.Labels["Silent"].TextColor = myGraphics.ColorScheme.Knob.Text.Color;
				LabelSilent.ForeColor = Color.White;
				break;
			case 2:
				ModeKnob.Labels["Performance"].TextColor = myGraphics.ColorScheme.Knob.Text.Color;
				LabelExtreme.ForeColor = Color.White;
				break;
			}
			ModeKnob.CircularGauges["Default"].Pointers["Default"].Value = myLCLC.Software.RunningMode;
			ModeKnob.CircularGauges["Default"].Knobs["Default"].Value = myLCLC.Software.RunningMode;
			SettingsChanged = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void SaveMySettings()
	{
		try
		{
			FileStream fileStream = new FileStream(Application.StartupPath + "\\settings.lclc", FileMode.Create);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(fileStream, myLCLC);
			fileStream.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadMySettings()
	{
		try
		{
			FileStream fileStream = new FileStream(Application.StartupPath + "\\settings.lclc", FileMode.Open);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			object obj = binaryFormatter.Deserialize(fileStream);
			myLCLCSettings myLCLCSettings2 = default(myLCLCSettings);
			myLCLC = ((obj != null) ? ((myLCLCSettings)obj) : myLCLCSettings2);
			fileStream.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			LoadFactoryDefaults();
			ProjectData.ClearProjectError();
		}
	}

	private void LoadFactoryDefaults()
	{
		checked
		{
			if (0 == objIniFile.GetInteger("OEM", "OEM", 0))
			{
				myLCLC.Software.ConvertToFahrenheit = false;
				int num = 1;
				int num3;
				int num4;
				do
				{
					myFanSettings[] fan = myLCLC.Fan;
					int num2 = num;
					fan[num2].Alarm.Enabled = false;
					fan[num2].Alarm.Threshold = 200;
					fan[num2].Alarm.Delay = 50;
					fan[num2].Regulation.ConstantValue = 50;
					fan[num2].Regulation.AutoControl = false;
					fan[num2].Regulation.P = 0f;
					fan[num2].Regulation.I = 0f;
					fan[num2].Regulation.D = 0f;
					fan[num2].Regulation.SensorInput = 50;
					fan[num2].Regulation.Setpoint = 40f;
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						fan[num2].Regulation.Setpoint = (float)((double)fan[num2].Regulation.Setpoint * 1.8 + 32.0);
						fan[num2].Regulation.SensorInput = (int)Math.Round((double)fan[num2].Regulation.SensorInput * 1.8 + 32.0);
					}
					num++;
					num3 = num;
					num4 = 1;
				}
				while (num3 <= num4);
				num = 1;
				int num6;
				do
				{
					myTempSettings[] temperature = myLCLC.Temperature;
					int num5 = num;
					temperature[num5].Alarm.Enabled = false;
					temperature[num5].Alarm.Threshold = 60;
					temperature[num5].Alarm.Delay = 5;
					temperature[num5].VisibleInSystemTray = true;
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						temperature[num5].Alarm.Delay = (int)Math.Round((double)temperature[num5].Alarm.Delay * 1.8);
						temperature[num5].Alarm.Threshold = (int)Math.Round((double)temperature[num5].Alarm.Threshold * 1.8 + 32.0);
					}
					num++;
					num6 = num;
					num4 = 1;
				}
				while (num6 <= num4);
				myLCLC.Software.SelectedSkin = 1;
				myLCLC.Software.RunningMode = 0;
				myLCLC.Software.RunMinimized = false;
				myLCLC.Software.RunOnStartup = false;
				myLCLC.Software.EnableLog = false;
				myLCLC.Software.LogInterval = 1;
				myLCLC.Software.Statistics = 1;
				myLCLC.Software.LCDLEDDisplays.LCDActive = false;
				num = 1;
				int num7;
				do
				{
					myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[num] = false;
					myLCLC.Software.LCDLEDDisplays.LCDShow_Temp[num] = false;
					num++;
					num7 = num;
					num4 = 2;
				}
				while (num7 <= num4);
				myLCLC.Software.LCDLEDDisplays.LCDShow_User = false;
				myLCLC.Software.LCDLEDDisplays.LEDActive = false;
				num = 1;
				int num8;
				do
				{
					myLCLC.Software.LCDLEDDisplays.LEDShow[num] = false;
					num++;
					num8 = num;
					num4 = 2;
				}
				while (num8 <= num4);
				myLCLC.Software.LCDLEDDisplays.LCDText0_19 = "    Asetek Inc.      ";
				myLCLC.Software.LCDLEDDisplays.LCDText20_39 = "  ChillControl IV   ";
				myLCLC.Software.LCDLEDDisplays.LCDBacklight = 100;
				myLCLC.Software.LCDLEDDisplays.LCDContrast = 100;
				myLCLC.Software.LCDLEDDisplays.LED_ColorR = 25;
				myLCLC.Software.LCDLEDDisplays.LED_ColorG = 25;
				myLCLC.Software.LCDLEDDisplays.LED_ColorB = 255;
				ref myFanSettings reference = ref myLCLC.Fan[1];
				reference = myLCLC.Fan[1];
				myLCLC.Fan[1].Name = "FAN SPEED";
				ref myTempSettings reference2 = ref myLCLC.Temperature[1];
				reference2 = myLCLC.Temperature[1];
				myLCLC.Temperature[1].Name = "LIQUID TEMPERATURE";
				ref myFanSettings reference3 = ref myLCLC.Fan[2];
				reference3 = myLCLC.Fan[2];
				myLCLC.Fan[2].Name = "PUMP SPEED";
				ref myTempSettings reference4 = ref myLCLC.Temperature[2];
				reference4 = myLCLC.Temperature[2];
				myLCLC.Temperature[2].Name = "SOUND LEVEL";
			}
			else
			{
				if (2 == objIniFile.GetInteger("Layout", "LayoutSkin", 1))
				{
					myLCLC.Software.SelectedSkin = 2;
				}
				else
				{
					myLCLC.Software.SelectedSkin = 1;
				}
				myLCLC.Software.RunningMode = objIniFile.GetInteger("Layout", "StartUpState", 1);
				myLCLC.Software.ConvertToFahrenheit = objIniFile.GetInteger("Layout", "TemperatureScale", 0) != 0;
				ref myFanSettings reference5 = ref myLCLC.Fan[1];
				reference5 = myLCLC.Fan[1];
				myLCLC.Fan[1].Name = objIniFile.GetString("FanSettings", "FanName1", "FAN SPEED");
				ref myFanSettings reference6 = ref myLCLC.Fan[2];
				reference6 = myLCLC.Fan[2];
				myLCLC.Fan[2].Name = objIniFile.GetString("FanSettings", "FanName2", "PUMP SPEED");
				ref myTempSettings reference7 = ref myLCLC.Temperature[1];
				reference7 = myLCLC.Temperature[1];
				myLCLC.Temperature[1].Name = objIniFile.GetString("SensorSettings", "SensorName1", "LIQUID TEMPERATURE");
				myLCLC.Fan[1].Alarm.Threshold = objIniFile.GetInteger("FanSettings", "FanAlarmOnThreshold1", Conversions.ToInteger("200"));
				myLCLC.Fan[2].Alarm.Threshold = objIniFile.GetInteger("FanSettings", "FanAlarmOnThreshold2", Conversions.ToInteger("200"));
				myLCLC.Fan[1].Alarm.Delay = objIniFile.GetInteger("FanSettings", "Fan1AlarmHysteresisValue", Conversions.ToInteger("50"));
				myLCLC.Fan[2].Alarm.Delay = objIniFile.GetInteger("FanSettings", "Fan2AlarmHysteresisValue", Conversions.ToInteger("50"));
				myLCLC.Fan[1].Alarm.Enabled = objIniFile.GetBoolean("FanSettings", "FanEnableSurveillance1", Default: false);
				myLCLC.Fan[2].Alarm.Enabled = objIniFile.GetBoolean("FanSettings", "FanEnableSurveillance2", Default: false);
				myLCLC.Fan[1].Regulation.SensorInput = objIniFile.GetInteger("FanSettings", "Fan1ConnectedToSensor ", 50);
				myLCLC.Fan[2].Regulation.SensorInput = objIniFile.GetInteger("FanSettings", "Fan2ConnectedToSensor ", 10);
				myLCLC.Temperature[1].Alarm.Threshold = objIniFile.GetInteger("SensorSettings", "SensorAlarmOnThreshold1 ", 140);
				myLCLC.Temperature[1].Alarm.Delay = objIniFile.GetInteger("SensorSettings", "SensorAlarmHysteresisValue1 ", 4);
				myLCLC.Temperature[1].Alarm.Enabled = objIniFile.GetBoolean("SensorSettings", "SensorEnableSurveillance1 ", Default: false);
				myLCLC.Temperature[1].VisibleInSystemTray = objIniFile.GetBoolean("RuntimeSettings", "Temperature1DisplayInTray ", Default: true);
				myLCLC.Fan[1].Regulation.Setpoint = objIniFile.GetInteger("SensorSettings", "Fan1UserSP", 104);
				myLCLC.Software.RunMinimized = objIniFile.GetBoolean("RuntimeSettings", "StartUpMinimized ", Default: false);
				myLCLC.Software.RunOnStartup = objIniFile.GetBoolean("RuntimeSettings", "RunOnStartup ", Default: false);
				myLCLC.Software.EnableLog = objIniFile.GetBoolean("RuntimeSettings", "EnableLog ", Default: false);
				myLCLC.Software.LogInterval = objIniFile.GetInteger("RuntimeSettings", "LogFrequency ", 10);
				myLCLC.Software.Statistics = objIniFile.GetInteger("RuntimeSettings", "StatisticalCalculationTime ", 1);
				myLCLC.Software.LCDLEDDisplays.LEDNotify = objIniFile.GetBoolean("LEDSettings", "EnableLEDNotification ", Default: false);
				myLCLC.Software.LCDLEDDisplays.LEDActive = objIniFile.GetBoolean("LEDSettings", "CustomLED", Default: false);
				myLCLC.Software.LCDLEDDisplays.LED_ColorR = objIniFile.GetInteger("LEDSettings", "LEDRed", 25);
				myLCLC.Software.LCDLEDDisplays.LED_ColorG = objIniFile.GetInteger("LEDSettings", "LEDGreen", 25);
				myLCLC.Software.LCDLEDDisplays.LED_ColorB = objIniFile.GetInteger("LEDSettings", "LEDBlue", 255);
				myLCLC.Software.LCDLEDDisplays.LCDActive = objIniFile.GetBoolean("DisplaySettings", "EnableLCDDisplay ", Default: true);
				myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[1] = objIniFile.GetBoolean("DisplaySettings", "ShowFan1 ", Default: true);
				myLCLC.Software.LCDLEDDisplays.LCDShow_Fan[2] = objIniFile.GetBoolean("DisplaySettings", "ShowFan2 ", Default: true);
				myLCLC.Software.LCDLEDDisplays.LCDShow_Temp[1] = objIniFile.GetBoolean("DisplaySettings", "ShowTemp1 ", Default: true);
				myLCLC.Software.LCDLEDDisplays.LCDShow_User = objIniFile.GetBoolean("DisplaySettings", "ShowCustomName ", Default: true);
				myLCLC.Software.LCDLEDDisplays.LCDText0_19 = objIniFile.GetString("DisplaySettings", "CustomTextLine1 ", "    OEM Text.       ");
				myLCLC.Software.LCDLEDDisplays.LCDText20_39 = objIniFile.GetString("DisplaySettings", "CustomTextLine2 ", "  ChillControl IV   ");
				myLCLC.Software.LCDLEDDisplays.LCDBacklight = (byte)objIniFile.GetInteger("DisplaySettings", "LCDBacklightValue  ", 100);
				myLCLC.Software.LCDLEDDisplays.LCDContrast = (byte)objIniFile.GetInteger("DisplaySettings", "LCDContrastValue ", 100);
			}
			myLCLC.Software.FanIndex = 1;
			myLCLC.Software.TemperatureIndex = 1;
		}
	}

	private void WriteToLog(int index)
	{
		try
		{
			if (myLCLC.Software.EnableLog)
			{
				switch (index)
				{
				case 0:
				{
					DateTime now = DateTime.Now;
					myLogFile = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(now.Year, Interaction.IIf(now.Month < 10, "0" + Conversions.ToString(now.Month), now.Month)), Interaction.IIf(now.Day < 10, "0" + Conversions.ToString(now.Day), now.Day)), Interaction.IIf(now.Hour < 10, "0" + Conversions.ToString(now.Hour), now.Hour)), Interaction.IIf(now.Minute < 10, "0" + Conversions.ToString(now.Minute), now.Minute)), Interaction.IIf(now.Second < 10, "0" + Conversions.ToString(now.Second), now.Second)), ".log"));
					MyProject.Computer.FileSystem.WriteAllText(myLogFile, "Date\t   Time\t\tLiquid Temperature\tNoise\tFan Speed\tPump Speed\r\n", append: false);
					break;
				}
				case 1:
					MyProject.Computer.FileSystem.WriteAllText(myLogFile, Conversions.ToString(DateTime.Now.ToLocalTime()) + "\t" + Strings.FormatNumber(TempGauge1.Values["Default"].Value, 1) + "\t\t\t" + Strings.FormatNumber(TempGauge2.Values["Default"].Value, 1) + "\t" + Strings.FormatNumber(FanGauge1.Values["Default"].Value, 0) + "\t\t" + Strings.FormatNumber(FanGauge2.Values["Default"].Value, 0) + "\r\n", append: true);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void WriteToErrorLog(int index, string text)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadDefaultSettings(int index)
	{
		checked
		{
			try
			{
				switch (index)
				{
				case 0:
				{
					myTempSettings[] temperature = myLCLC.Temperature;
					int num2 = 1;
					temperature[num2].Alarm.Delay = 5;
					temperature[num2].Alarm.Enabled = false;
					temperature[num2].Alarm.Threshold = 60;
					temperature[num2].VisibleInSystemTray = true;
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						temperature[num2].Alarm.Delay = (int)Math.Round((double)temperature[num2].Alarm.Delay * 1.8);
						temperature[num2].Alarm.Threshold = (int)Math.Round((double)temperature[num2].Alarm.Threshold * 1.8 + 32.0);
					}
					myFanSettings[] fan2 = myLCLC.Fan;
					int num3 = 1;
					fan2[num3].Regulation.SensorInput = 50;
					fan2[num3].Regulation.Setpoint = 40f;
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						fan2[num3].Regulation.Setpoint = (float)((double)fan2[num3].Regulation.Setpoint * 1.8 + 32.0);
						fan2[num3].Regulation.SensorInput = (int)Math.Round((double)fan2[num3].Regulation.SensorInput * 1.8 + 32.0);
					}
					break;
				}
				case 1:
				{
					myFanSettings[] fan = myLCLC.Fan;
					int num = 1;
					fan[num].Alarm.Delay = 50;
					fan[num].Alarm.Enabled = false;
					fan[num].Alarm.Threshold = 200;
					break;
				}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ConvertTemperatureSettings()
	{
		checked
		{
			if (myLCLC.Software.ConvertToFahrenheit)
			{
				int num = 1;
				int num2;
				int num3;
				do
				{
					myLCLC.Fan[num].Regulation.Setpoint = (float)((double)myLCLC.Fan[num].Regulation.Setpoint * 1.8 + 32.0);
					myLCLC.Temperature[num].Alarm.Threshold = (int)Math.Round((double)myLCLC.Temperature[num].Alarm.Threshold * 1.8 + 32.0);
					myLCLC.Temperature[num].Alarm.Delay = (int)Math.Round((double)myLCLC.Temperature[num].Alarm.Delay * 1.8);
					myLCLC.Fan[num].Regulation.SensorInput = (int)Math.Round((double)myLCLC.Fan[num].Regulation.SensorInput * 1.8 + 32.0);
					define.TEMP_ALARM_ON_HIGH = (float)((double)define.TEMP_ALARM_ON_HIGH * 1.8 + 32.0);
					define.TEMP_ALARM_ON_LOW = (float)((double)define.TEMP_ALARM_ON_LOW * 1.8 + 32.0);
					define.TEMP_ALARM_OFF_HIGH = (float)((double)define.TEMP_ALARM_OFF_HIGH * 1.8 + 32.0);
					define.TEMP_ALARM_OFF_LOW = (float)((double)define.TEMP_ALARM_OFF_LOW * 1.8 + 32.0);
					define.TEMP_SETPOINT_HIGH = (float)((double)define.TEMP_SETPOINT_HIGH * 1.8 + 32.0);
					define.TEMP_SETPOINT_LOW = (float)((double)define.TEMP_SETPOINT_LOW * 1.8 + 32.0);
					define.TEMP_SENSORINPUT_HIGH = (float)((double)define.TEMP_SENSORINPUT_HIGH * 1.8);
					define.TEMP_SENSORINPUT_LOW = (float)((double)define.TEMP_SENSORINPUT_LOW * 1.8);
					define.TEMP_HUD_LOW = (float)((double)define.TEMP_HUD_LOW * 1.8 + 32.0);
					define.TEMP_HUD_CAUTION = (float)((double)define.TEMP_HUD_CAUTION * 1.8 + 32.0);
					define.TEMP_HUD_WARNING = (float)((double)define.TEMP_HUD_WARNING * 1.8 + 32.0);
					define.TEMP_HUD_HIGH = (float)((double)define.TEMP_HUD_HIGH * 1.8 + 32.0);
					num++;
					num2 = num;
					num3 = 1;
				}
				while (num2 <= num3);
				labelAlarmOFF.Text = "°F";
				labelAlarmON.Text = "°F";
				labelSetpoint.Text = "°F";
				Label26.Text = "°F";
			}
			else
			{
				int num = 1;
				int num4;
				int num3;
				do
				{
					myLCLC.Fan[num].Regulation.Setpoint = (float)((double)(myLCLC.Fan[num].Regulation.Setpoint - 32f) / 1.8);
					myLCLC.Temperature[num].Alarm.Threshold = (int)Math.Round((double)(myLCLC.Temperature[num].Alarm.Threshold - 32) / 1.8);
					myLCLC.Temperature[num].Alarm.Delay = (int)Math.Round((double)myLCLC.Temperature[num].Alarm.Delay / 1.8);
					myLCLC.Fan[num].Regulation.SensorInput = (int)Math.Round((double)(myLCLC.Fan[num].Regulation.SensorInput - 32) / 1.8);
					define.TEMP_ALARM_ON_HIGH = define.TEMP_ALARM_ON_HIGH;
					define.TEMP_ALARM_ON_LOW = define.TEMP_ALARM_ON_LOW;
					define.TEMP_ALARM_OFF_HIGH = define.TEMP_ALARM_OFF_HIGH;
					define.TEMP_ALARM_OFF_LOW = define.TEMP_ALARM_OFF_LOW;
					define.TEMP_SETPOINT_HIGH = define.TEMP_SETPOINT_HIGH;
					define.TEMP_SETPOINT_LOW = define.TEMP_SETPOINT_LOW;
					define.TEMP_SENSORINPUT_HIGH = define.TEMP_SENSORINPUT_HIGH;
					define.TEMP_SENSORINPUT_LOW = define.TEMP_SENSORINPUT_LOW;
					define.TEMP_HUD_LOW = define.TEMP_HUD_LOW;
					define.TEMP_HUD_CAUTION = define.TEMP_HUD_CAUTION;
					define.TEMP_HUD_WARNING = define.TEMP_HUD_WARNING;
					define.TEMP_HUD_HIGH = define.TEMP_HUD_HIGH;
					num++;
					num4 = num;
					num3 = 1;
				}
				while (num4 <= num3);
				labelAlarmOFF.Text = "°C";
				labelAlarmON.Text = "°C";
				labelSetpoint.Text = "°C";
				Label26.Text = "°C";
			}
			UpdateFanSettings();
			UpdateTempSettings();
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		try
		{
			if (Convert.ToDouble(USB.hUSBDevice) == 0.0)
			{
				if (!define.myDebugBool)
				{
					Timer1.Enabled = false;
					while (Interaction.MsgBox("Cannot connect to Chill Control device.\rCheck USB connection on device and\rrestart the Chill Control Application", MsgBoxStyle.Exclamation, Text) != MsgBoxResult.Ok)
					{
					}
					Close();
				}
				else
				{
					ReadRandomData();
				}
			}
			else
			{
				SendReceive(boolBootload: false);
			}
			CheckAlarmSettings();
			UpdateChart();
			UpdateSysTrayIcons();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void CheckAlarmSettings()
	{
		checked
		{
			try
			{
				myShutDown = false;
				if (msgcountdown > 0)
				{
					msgcountdown++;
					if (msgcountdown == 5)
					{
						msgcountdown = 0;
					}
				}
				else if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(TempGaugeCollection[1], null, "values", new object[1] { "Default" }, null, null, null), null, "Value", new object[0], null, null, null), myLCLC.Temperature[1].Alarm.Threshold + myLCLC.Temperature[1].Alarm.Delay, TextCompare: false), myLCLC.Temperature[1].Alarm.Enabled)))
				{
					NotifyMsg("Liquid Temperature has registered upper alarm limit.", Resources.iconWarning);
					msgcountdown++;
				}
				else if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectLess(NewLateBinding.LateGet(NewLateBinding.LateGet(FanGaugeCollection[1], null, "Values", new object[1] { "Default" }, null, null, null), null, "Value", new object[0], null, null, null), myLCLC.Fan[1].Alarm.Threshold - myLCLC.Fan[1].Alarm.Delay, TextCompare: false), myLCLC.Fan[1].Alarm.Enabled)))
				{
					NotifyMsg("Fan Speed has gone below alarm limit.", Resources.iconWarning);
					msgcountdown++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void KeyDown_NumericTextBox(object sender, KeyEventArgs e)
	{
		nonNumberEntered = false;
		try
		{
			if ((e.KeyCode < Keys.D0) | (e.KeyCode > Keys.D9))
			{
				if ((e.KeyCode < Keys.NumPad0) | (e.KeyCode > Keys.NumPad9))
				{
					if (e.KeyCode != Keys.Back)
					{
						nonNumberEntered = true;
					}
					else
					{
						TextBox_Mark(RuntimeHelpers.GetObjectValue(sender), Mark: true);
					}
				}
				else
				{
					TextBox_Mark(RuntimeHelpers.GetObjectValue(sender), Mark: true);
				}
			}
			else
			{
				TextBox_Mark(RuntimeHelpers.GetObjectValue(sender), Mark: true);
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void KeyPressValidade_NumericTextBox(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (nonNumberEntered)
			{
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void TextBoxSettings_FocusLoss(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), "", TextCompare: false))
				{
					NewLateBinding.LateSet(sender, null, "text", new object[1] { 0 }, null, null);
				}
				object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_ColorR.Name, TextCompare: false))
				{
					float Variable = myLCLC.Software.LCDLEDDisplays.LED_ColorR;
					TextBox textBox = myNumericUpDownTextBox_ColorR;
					float TestValue = Conversions.ToSingle(textBox.Text);
					Change_NumericTextBox(ref Variable, ref TestValue, 255f, 0f);
					textBox.Text = Conversions.ToString(TestValue);
					myLCLC.Software.LCDLEDDisplays.LED_ColorR = (int)Math.Round(Variable);
					UpdateLEDColor();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_ColorG.Name, TextCompare: false))
				{
					float TestValue = myLCLC.Software.LCDLEDDisplays.LED_ColorG;
					TextBox textBox = myNumericUpDownTextBox_ColorG;
					float Variable = Conversions.ToSingle(textBox.Text);
					Change_NumericTextBox(ref TestValue, ref Variable, 255f, 0f);
					textBox.Text = Conversions.ToString(Variable);
					myLCLC.Software.LCDLEDDisplays.LED_ColorG = (int)Math.Round(TestValue);
					UpdateLEDColor();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_ColorB.Name, TextCompare: false))
				{
					float TestValue = myLCLC.Software.LCDLEDDisplays.LED_ColorB;
					TextBox textBox = myNumericUpDownTextBox_ColorB;
					float Variable = Conversions.ToSingle(textBox.Text);
					Change_NumericTextBox(ref TestValue, ref Variable, 255f, 0f);
					textBox.Text = Conversions.ToString(Variable);
					myLCLC.Software.LCDLEDDisplays.LED_ColorB = (int)Math.Round(TestValue);
					UpdateLEDColor();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_TempDelay.Name, TextCompare: false))
				{
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						myTempSettings[] temperature = myLCLC.Temperature;
						myTempSettings[] array = temperature;
						int temperatureIndex = myLCLC.Software.TemperatureIndex;
						float TestValue = array[temperatureIndex].Alarm.Delay;
						TextBox textBox = myNumericUpDownTextBox_TempDelay;
						float Variable = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref TestValue, ref Variable, (float)((double)myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Threshold - 36.0), 0f);
						textBox.Text = Conversions.ToString(Variable);
						temperature[temperatureIndex].Alarm.Delay = (int)Math.Round(TestValue);
					}
					else
					{
						myTempSettings[] temperature = myLCLC.Temperature;
						myTempSettings[] array2 = temperature;
						int temperatureIndex = myLCLC.Software.TemperatureIndex;
						float TestValue = array2[temperatureIndex].Alarm.Delay;
						TextBox textBox = myNumericUpDownTextBox_TempDelay;
						float Variable = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref TestValue, ref Variable, myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Threshold - 20, 0f);
						textBox.Text = Conversions.ToString(Variable);
						temperature[temperatureIndex].Alarm.Delay = (int)Math.Round(TestValue);
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_TempAlarmThreshold.Name, TextCompare: false))
				{
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						myTempSettings[] temperature = myLCLC.Temperature;
						myTempSettings[] array3 = temperature;
						int temperatureIndex = myLCLC.Software.TemperatureIndex;
						float TestValue = array3[temperatureIndex].Alarm.Threshold;
						TextBox textBox = myNumericUpDownTextBox_TempAlarmThreshold;
						float Variable = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref TestValue, ref Variable, 158f, 68f);
						textBox.Text = Conversions.ToString(Variable);
						temperature[temperatureIndex].Alarm.Threshold = (int)Math.Round(TestValue);
					}
					else
					{
						myTempSettings[] temperature = myLCLC.Temperature;
						myTempSettings[] array4 = temperature;
						int temperatureIndex = myLCLC.Software.TemperatureIndex;
						float TestValue = array4[temperatureIndex].Alarm.Threshold;
						TextBox textBox = myNumericUpDownTextBox_TempAlarmThreshold;
						float Variable = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref TestValue, ref Variable, 70f, 20f);
						textBox.Text = Conversions.ToString(Variable);
						temperature[temperatureIndex].Alarm.Threshold = (int)Math.Round(TestValue);
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_Setpoint.Name, TextCompare: false))
				{
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						ref float setpoint = ref myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint;
						TextBox textBox = myNumericUpDownTextBox_Setpoint;
						float TestValue = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref setpoint, ref TestValue, 140f, 68f);
						textBox.Text = Conversions.ToString(TestValue);
					}
					else
					{
						ref float setpoint2 = ref myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint;
						TextBox textBox = myNumericUpDownTextBox_Setpoint;
						float TestValue = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref setpoint2, ref TestValue, 60f, 20f);
						textBox.Text = Conversions.ToString(TestValue);
					}
					SettingsChanged = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_SensorInput.Name, TextCompare: false))
				{
					if (myLCLC.Software.ConvertToFahrenheit)
					{
						myFanSettings[] fan = myLCLC.Fan;
						myFanSettings[] array5 = fan;
						int temperatureIndex = myLCLC.Software.FanIndex;
						float TestValue = array5[temperatureIndex].Regulation.SensorInput;
						TextBox textBox = myNumericUpDownTextBox_SensorInput;
						float Variable = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref TestValue, ref Variable, (float)((double)myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint + 45.0), (float)((double)myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint + 9.0));
						textBox.Text = Conversions.ToString(Variable);
						fan[temperatureIndex].Regulation.SensorInput = (int)Math.Round(TestValue);
					}
					else
					{
						myFanSettings[] fan = myLCLC.Fan;
						myFanSettings[] array6 = fan;
						int temperatureIndex = myLCLC.Software.FanIndex;
						float TestValue = array6[temperatureIndex].Regulation.SensorInput;
						TextBox textBox = myNumericUpDownTextBox_SensorInput;
						float Variable = Conversions.ToSingle(textBox.Text);
						Change_NumericTextBox(ref TestValue, ref Variable, myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint + 25f, myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint + 5f);
						textBox.Text = Conversions.ToString(Variable);
						fan[temperatureIndex].Regulation.SensorInput = (int)Math.Round(TestValue);
					}
					SettingsChanged = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_FanAlarmThreshold.Name, TextCompare: false))
				{
					myFanSettings[] fan = myLCLC.Fan;
					myFanSettings[] array7 = fan;
					int temperatureIndex = myLCLC.Software.FanIndex;
					float TestValue = array7[temperatureIndex].Alarm.Threshold;
					TextBox textBox = myNumericUpDownTextBox_FanAlarmThreshold;
					float Variable = Conversions.ToSingle(textBox.Text);
					Change_NumericTextBox(ref TestValue, ref Variable, 6000f, 0f);
					textBox.Text = Conversions.ToString(Variable);
					fan[temperatureIndex].Alarm.Threshold = (int)Math.Round(TestValue);
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_FanAlarmHysteresis.Name, TextCompare: false))
				{
					myFanSettings[] fan = myLCLC.Fan;
					myFanSettings[] array8 = fan;
					int temperatureIndex = myLCLC.Software.FanIndex;
					float TestValue = array8[temperatureIndex].Alarm.Delay;
					TextBox textBox = myNumericUpDownTextBox_FanAlarmHysteresis;
					float Variable = Conversions.ToSingle(textBox.Text);
					Change_NumericTextBox(ref TestValue, ref Variable, myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Threshold, 0f);
					textBox.Text = Conversions.ToString(Variable);
					fan[temperatureIndex].Alarm.Delay = (int)Math.Round(TestValue);
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_Statistics.Name, TextCompare: false))
				{
					float TestValue = myLCLC.Software.Statistics;
					TextBox textBox = myNumericUpDownTextBox_Statistics;
					float Variable = Conversions.ToSingle(textBox.Text);
					Change_NumericTextBox(ref TestValue, ref Variable, 100f, 1f);
					textBox.Text = Conversions.ToString(Variable);
					myLCLC.Software.Statistics = (int)Math.Round(TestValue);
					UpdateDundasControls();
				}
				else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_LogInterval.Name, TextCompare: false))
				{
					float TestValue = myLCLC.Software.LogInterval;
					TextBox textBox = myNumericUpDownTextBox_LogInterval;
					float Variable = Conversions.ToSingle(textBox.Text);
					Change_NumericTextBox(ref TestValue, ref Variable, 100f, 1f);
					textBox.Text = Conversions.ToString(Variable);
					myLCLC.Software.LogInterval = (int)Math.Round(TestValue);
				}
				TextBox_Mark(RuntimeHelpers.GetObjectValue(sender), Mark: false);
				UpdateFanSettings();
				UpdateTempSettings();
				UpdateSoftwareSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void TextBox_Mark(object Sender, bool Mark)
	{
		object obj = ((!Mark) ? ((object)SystemColors.Window) : ((object)Color.OrangeRed));
		object left = NewLateBinding.LateGet(Sender, null, "name", new object[0], null, null, null);
		if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, myNumericUpDownTextBox_ColorR.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, myNumericUpDownTextBox_ColorG.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, myNumericUpDownTextBox_ColorB.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
		{
			if (!myLCLC.Software.LCDLEDDisplays.LEDActive)
			{
				NewLateBinding.LateSet(Sender, null, "BackColor", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null);
			}
		}
		else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, myNumericUpDownTextBox_TempDelay.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, myNumericUpDownTextBox_TempAlarmThreshold.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
		{
			if (myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Enabled)
			{
				NewLateBinding.LateSet(Sender, null, "BackColor", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null);
			}
		}
		else if (Conversions.ToBoolean((Conversions.ToBoolean(Operators.CompareObjectEqual(left, myNumericUpDownTextBox_FanAlarmThreshold.Name, TextCompare: false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(left, myNumericUpDownTextBox_FanAlarmHysteresis.Name, TextCompare: false))) ? ((object)true) : ((object)false)))
		{
			if (myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Enabled)
			{
				NewLateBinding.LateSet(Sender, null, "BackColor", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null);
			}
		}
		else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_LogInterval.Name, TextCompare: false))
		{
			if (myLCLC.Software.EnableLog)
			{
				NewLateBinding.LateSet(Sender, null, "BackColor", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null);
			}
		}
		else
		{
			NewLateBinding.LateSet(Sender, null, "BackColor", new object[1] { RuntimeHelpers.GetObjectValue(obj) }, null, null);
		}
	}

	private void Settings_TextChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				if (!Operators.ConditionalCompareObjectEqual(left, null, TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectEqual(left, TextBox_TempName.Name, TextCompare: false))
					{
						myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Name = TextBox_TempName.Text;
						UpdateDundasControls();
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_TempAlarmThreshold.Name, TextCompare: false))
					{
						myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Threshold = (int)Math.Round(Conversion.Val(myNumericUpDownTextBox_TempAlarmThreshold.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_TempDelay.Name, TextCompare: false))
					{
						myLCLC.Temperature[myLCLC.Software.TemperatureIndex].Alarm.Delay = (int)Math.Round(Conversion.Val(myNumericUpDownTextBox_TempDelay.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, TextBox_FanName.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Name = TextBox_FanName.Text;
						UpdateDundasControls();
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_FanAlarmThreshold.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Threshold = (int)Math.Round(Conversion.Val(myNumericUpDownTextBox_FanAlarmThreshold.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_FanAlarmHysteresis.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Alarm.Delay = (int)Math.Round(Conversion.Val(myNumericUpDownTextBox_FanAlarmHysteresis.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_Setpoint.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.Setpoint = (float)Conversion.Val(myNumericUpDownTextBox_Setpoint.Text);
						SettingsChanged = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_SensorInput.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.SensorInput = (int)Math.Round(Conversion.Val(myNumericUpDownTextBox_SensorInput.Text));
						SettingsChanged = true;
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_P.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.P = (float)Conversion.Val(myNumericUpDownTextBox_P.Text);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_I.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.I = (float)Conversion.Val(myNumericUpDownTextBox_I.Text);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_D.Name, TextCompare: false))
					{
						myLCLC.Fan[myLCLC.Software.FanIndex].Regulation.D = (float)Conversion.Val(myNumericUpDownTextBox_D.Text);
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_LogInterval.Name, TextCompare: false))
					{
						myLCLC.Software.LogInterval = (int)Math.Round(Conversion.Val(myNumericUpDownTextBox_LogInterval.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_Statistics.Name, TextCompare: false))
					{
						myLCLC.Software.Statistics = (int)Math.Round(Conversion.Val(myNumericUpDownTextBox_Statistics.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_LCDBacklight.Name, TextCompare: false))
					{
						myLCLC.Software.LCDLEDDisplays.LCDBacklight = (byte)Math.Round(Conversion.Val(myNumericUpDownTextBox_LCDBacklight.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myNumericUpDownTextBox_LCDContrast.Name, TextCompare: false))
					{
						myLCLC.Software.LCDLEDDisplays.LCDContrast = (byte)Math.Round(Conversion.Val(myNumericUpDownTextBox_LCDContrast.Text));
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myTextBox_LCDUser.Name, TextCompare: false))
					{
						myLCLC.Software.LCDLEDDisplays.LCDText0_19 = myTextBox_LCDUser.Text;
					}
					else if (Operators.ConditionalCompareObjectEqual(left, myTextBox_LCDUser2.Name, TextCompare: false))
					{
						myLCLC.Software.LCDLEDDisplays.LCDText20_39 = myTextBox_LCDUser2.Text;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void NotifyMsg(string txt, Image img)
	{
		try
		{
			WriteToErrorLog(1, txt);
			MyProject.Forms.frmNotification.NotifyMsgIcon.Image = img;
			MyProject.Forms.frmNotification.lblNotifyMessage.Text = txt;
			MyProject.Forms.frmNotification.BackgroundImage = myGraphics.FrameNotify;
			MyProject.Forms.frmNotification.myNOTIFYSHOW = 1000;
			MyProject.Forms.frmNotification.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void Timer_LogEntry_Tick(object sender, EventArgs e)
	{
		try
		{
			Timer_LogEntry.Interval = Conversions.ToInteger(Interaction.IIf(myLCLC.Software.LogInterval < 1, 1000, checked(myLCLC.Software.LogInterval * 1000)));
			WriteToLog(1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private static void OpenHelp()
	{
		Process.Start("http://www.asetek.com/ccvhelp");
	}

	private void ClearMenuSelection(int index)
	{
		try
		{
			switch (index)
			{
			case 0:
				itemPerformance.Checked = false;
				itemSilent.Checked = false;
				itemUser.Checked = false;
				break;
			case 1:
				itemNight.Checked = false;
				itemOcean.Checked = false;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private static void SysTray_MenuClick(object sender, EventArgs e)
	{
		try
		{
			if (sender.ToString().Contains("Extreme"))
			{
				MyProject.Forms.frmMain.ClearMenuSelection(0);
				MyProject.Forms.frmMain.myLCLC.Software.RunningMode = 2;
			}
			if (sender.ToString().Contains("Silent"))
			{
				MyProject.Forms.frmMain.ClearMenuSelection(0);
				MyProject.Forms.frmMain.myLCLC.Software.RunningMode = 1;
			}
			if (sender.ToString().Contains("Custom"))
			{
				MyProject.Forms.frmMain.ClearMenuSelection(0);
				MyProject.Forms.frmMain.myLCLC.Software.RunningMode = 0;
			}
			MyProject.Forms.frmMain.UpdateSysTrayMenu(0);
			if (sender.ToString().Contains("Ocean") && MyProject.Forms.frmMain.myLCLC.Software.SelectedSkin != 2)
			{
				MyProject.Forms.frmMain.ClearMenuSelection(1);
				MyProject.Forms.frmMain.myLCLC.Software.SelectedSkin = 2;
				Application.Restart();
			}
			if (sender.ToString().Contains("Night") && MyProject.Forms.frmMain.myLCLC.Software.SelectedSkin != 1)
			{
				MyProject.Forms.frmMain.ClearMenuSelection(1);
				MyProject.Forms.frmMain.myLCLC.Software.SelectedSkin = 1;
				Application.Restart();
			}
			MyProject.Forms.frmMain.UpdateSysTrayMenu(1);
			if (sender.ToString().Contains("System Info..."))
			{
			}
			if (sender.ToString().Contains("About..."))
			{
				MyProject.Forms.frmAbout.Show();
			}
			if (sender.ToString().Contains("Help..."))
			{
				OpenHelp();
			}
			if (sender.ToString().Contains("Open Control Panel"))
			{
				MyProject.Forms.frmMain.Show();
			}
			if (sender.ToString().Contains("Restore factory default"))
			{
				MyProject.Forms.frmMain.LoadFactoryDefaults();
				MyProject.Forms.frmMain.SaveMySettings();
				Application.Restart();
			}
			if (sender.ToString().Contains("Updates SW/FW..."))
			{
				MyProject.Forms.frmMain.PanelTemperature.Hide();
				MyProject.Forms.frmMain.PanelFanRPM.Hide();
				MyProject.Forms.frmMain.PanelGraphs.Hide();
				MyProject.Forms.frmMain.PanelFanSettings.Hide();
				MyProject.Forms.frmMain.PanelTemperatureSettings.Hide();
				MyProject.Forms.frmMain.PanelSettings.Hide();
				MyProject.Forms.frmMain.PanelFWUpdate.Show();
			}
			if (sender.ToString().Contains("Exit"))
			{
				Application.Exit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MyProject.Forms.frmMain.NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private static void SysTray_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmMain.Show();
			MyProject.Forms.frmMain.WindowState = FormWindowState.Normal;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MyProject.Forms.frmMain.NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void InitializeSysTrayIcons()
	{
		try
		{
			SystrayIcons[1] = new NotifyIcon();
			SystrayIcons[1].Visible = myLCLC.Temperature[1].VisibleInSystemTray;
			SystrayIcons[1].DoubleClick += SysTray_DoubleClick;
			UpdateSysTrayIcons();
			itemPerformance.Click += SysTray_MenuClick;
			itemSilent.Click += SysTray_MenuClick;
			itemUser.Click += SysTray_MenuClick;
			itemNight.Click += SysTray_MenuClick;
			itemOcean.Click += SysTray_MenuClick;
			itemSystemInfo.Click += SysTray_MenuClick;
			itemAbout.Click += SysTray_MenuClick;
			itemHelp.Click += SysTray_MenuClick;
			itemOpen.Click += SysTray_MenuClick;
			itemRestore.Click += SysTray_MenuClick;
			itemUpdate.Click += SysTray_MenuClick;
			itemExit.Click += SysTray_MenuClick;
			myMenu.MenuItems.Add(itemMode);
			itemMode.MenuItems.Add(itemPerformance);
			itemMode.MenuItems.Add(itemSilent);
			itemMode.MenuItems.Add(itemUser);
			myMenu.MenuItems.Add(itemSkin);
			itemSkin.MenuItems.Add(itemNight);
			itemSkin.MenuItems.Add(itemOcean);
			myMenu.MenuItems.Add(itemLine);
			myMenu.MenuItems.Add(itemAbout);
			myMenu.MenuItems.Add(itemHelp);
			myMenu.MenuItems.Add(itemLine2);
			myMenu.MenuItems.Add(itemOpen);
			myMenu.MenuItems.Add(itemRestore);
			myMenu.MenuItems.Add(itemUpdate);
			myMenu.MenuItems.Add(itemLine3);
			myMenu.MenuItems.Add(itemExit);
			SystrayIcons[1].ContextMenu = myMenu;
			UpdateSysTrayMenu(0);
			UpdateSysTrayMenu(1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateSysTrayIcons()
	{
		try
		{
			string s = "xx";
			double num = default(double);
			SolidBrush brush = new SolidBrush(myGraphics.ColorScheme.SysTray.NotifyIconColor.Color);
			Pen pen = new Pen(myGraphics.ColorScheme.SysTray.NotifyIconFrame.Color);
			SystrayIcons[1].Visible = myLCLC.Temperature[1].VisibleInSystemTray;
			if (myLCLC.Temperature[1].VisibleInSystemTray)
			{
				SystrayIcons[1].Text = myLCLC.Temperature[1].Name;
				Bitmap bitmap = new Bitmap(16, 16);
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.DrawRectangle(pen, 0, 0, 15, 15);
				num = Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(TempGaugeCollection[1], null, "NumericIndicators", new object[1] { "Current" }, null, null, null), null, "Value", new object[0], null, null, null));
				Font font = ((!(num > 99.0)) ? new Font("Verdana", 8f, FontStyle.Regular) : new Font("Verdana", 6f, FontStyle.Regular));
				if (double.IsNaN(num) || num < 0.0)
				{
					graphics.DrawString(s, font, brush, -1f, 1f);
				}
				else
				{
					graphics.DrawString(Conversions.ToString(Math.Round(num)), font, brush, -1f, 1f);
				}
				IntPtr hicon = bitmap.GetHicon();
				Icon icon = Icon.FromHandle(hicon);
				SystrayIcons[1].Icon = icon;
				DestroyIcon(icon.Handle);
				bitmap.Dispose();
				graphics.Dispose();
				icon.Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			WriteToErrorLog(1, ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateSysTrayMenu(int index)
	{
		try
		{
			switch (index)
			{
			case 1:
				Debug.Print(Conversions.ToString(myLCLC.Software.SelectedSkin));
				switch (myLCLC.Software.SelectedSkin)
				{
				case 1:
					itemNight.Checked = true;
					break;
				case 2:
					itemOcean.Checked = true;
					break;
				}
				break;
			case 0:
				switch (myLCLC.Software.RunningMode)
				{
				case 2:
					itemPerformance.Checked = true;
					break;
				case 1:
					itemSilent.Checked = true;
					break;
				case 0:
					itemUser.Checked = true;
					break;
				}
				UpdateKnob();
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			NotifyMsg("Error in " + MethodBase.GetCurrentMethod().Name + ", " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSystemInfo_BIOS()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");
			InfoBoxmain.Items.Clear();
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(" Win32 BIOS Information... ");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add("");
				if (item["BIOSVersion"] == null)
				{
					InfoBoxmain.Items.Add(Operators.ConcatenateObject("BIOSVersion: ", item["BIOSVersion"]));
				}
				else
				{
					string[] array = (string[])item["BIOSVersion"];
					string[] array2 = array;
					foreach (string text in array2)
					{
						InfoBoxmain.Items.Add("BIOSVersion: " + text);
					}
				}
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("BuildNumber: ", item["BuildNumber"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentLanguage: ", item["CurrentLanguage"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Description: ", item["Description"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InstallableLanguages: ", item["InstallableLanguages"]));
				if (item["ListOfLanguages"] == null)
				{
					InfoBoxmain.Items.Add(Operators.ConcatenateObject("ListOfLanguages: ", item["ListOfLanguages"]));
				}
				else
				{
					string[] array3 = (string[])item["ListOfLanguages"];
					string[] array4 = array3;
					foreach (string text2 in array4)
					{
						InfoBoxmain.Items.Add("ListOfLanguages: " + text2);
					}
				}
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Manufacturer: ", item["Manufacturer"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Name: ", item["Name"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("OtherTargetOS: ", item["OtherTargetOS"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PrimaryBIOS: ", item["PrimaryBIOS"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ReleaseDate: ", item["ReleaseDate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SerialNumber: ", item["SerialNumber"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SMBIOSBIOSVersion: ", item["SMBIOSBIOSVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SMBIOSMajorVersion: ", item["SMBIOSMajorVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SMBIOSMinorVersion: ", item["SMBIOSMinorVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SMBIOSPresent: ", item["SMBIOSPresent"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SoftwareElementID: ", item["SoftwareElementID"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SoftwareElementState: ", item["SoftwareElementState"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Status: ", item["Status"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("TargetOperatingSystem: ", item["TargetOperatingSystem"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Version: ", item["Version"]));
			}
		}
		catch (ManagementException ex)
		{
			ProjectData.SetProjectError(ex);
			ManagementException ex2 = ex;
			NotifyMsg("An error occurred while querying for WMI data in " + MethodBase.GetCurrentMethod().Name + "\r\nError message: " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSystemInfo_CPU()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Processor");
			InfoBoxmain.Items.Clear();
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(" Win32 Processor Information... ");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Caption: ", item["Caption"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CpuStatus: ", item["CpuStatus"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentClockSpeed: ", item["CurrentClockSpeed"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentVoltage: ", item["CurrentVoltage"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DataWidth: ", item["DataWidth"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DeviceID: ", item["DeviceID"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ExtClock: ", item["ExtClock"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Family: ", item["Family"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("L2CacheSize: ", item["L2CacheSize"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("L2CacheSpeed: ", item["L2CacheSpeed"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("LoadPercentage: ", item["LoadPercentage"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Manufacturer: ", item["Manufacturer"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MaxClockSpeed: ", item["MaxClockSpeed"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Name: ", item["Name"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ProcessorId: ", item["ProcessorId"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ProcessorType: ", item["ProcessorType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Revision: ", item["Revision"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SocketDesignation: ", item["SocketDesignation"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("UpgradeMethod: ", item["UpgradeMethod"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("VoltageCaps: ", item["VoltageCaps"]));
			}
		}
		catch (ManagementException ex)
		{
			ProjectData.SetProjectError(ex);
			ManagementException ex2 = ex;
			NotifyMsg("An error occurred while querying for WMI data in " + MethodBase.GetCurrentMethod().Name + "\r\nError message: " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSystemInfo_MB()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard");
			InfoBoxmain.Items.Clear();
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(" Win32 Motherboard Information... ");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Caption: ", item["Caption"]));
				if (item["ConfigOptions"] == null)
				{
					InfoBoxmain.Items.Add(Operators.ConcatenateObject("ConfigOptions: ", item["ConfigOptions"]));
				}
				else
				{
					string[] array = (string[])item["ConfigOptions"];
					string[] array2 = array;
					foreach (string text in array2)
					{
						InfoBoxmain.Items.Add("ConfigOptions: " + text);
					}
				}
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CreationClassName: ", item["CreationClassName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Depth: ", item["Depth"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Description: ", item["Description"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Height: ", item["Height"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("HostingBoard: ", item["HostingBoard"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("HotSwappable: ", item["HotSwappable"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InstallDate: ", item["InstallDate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Manufacturer: ", item["Manufacturer"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Model: ", item["Model"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Name: ", item["Name"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("OtherIdentifyingInfo: ", item["OtherIdentifyingInfo"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PartNumber: ", item["PartNumber"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PoweredOn: ", item["PoweredOn"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Product: ", item["Product"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Removable: ", item["Removable"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Replaceable: ", item["Replaceable"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("RequirementsDescription: ", item["RequirementsDescription"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("RequiresDaughterBoard: ", item["RequiresDaughterBoard"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SerialNumber: ", item["SerialNumber"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SKU: ", item["SKU"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SlotLayout: ", item["SlotLayout"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SpecialRequirements: ", item["SpecialRequirements"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Status: ", item["Status"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Tag: ", item["Tag"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Version: ", item["Version"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Weight: ", item["Weight"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Width: ", item["Width"]));
			}
		}
		catch (ManagementException ex)
		{
			ProjectData.SetProjectError(ex);
			ManagementException ex2 = ex;
			NotifyMsg("An error occurred while querying for WMI data in " + MethodBase.GetCurrentMethod().Name + "\r\nError message: " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSystemInfo_OS()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_OperatingSystem");
			InfoBoxmain.Items.Clear();
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(" Win32 Operating System Information... ");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("BootDevice: ", item["BootDevice"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("BuildNumber: ", item["BuildNumber"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("BuildType: ", item["BuildType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Caption: ", item["Caption"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CodeSet: ", item["CodeSet"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CountryCode: ", item["CountryCode"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CreationClassName: ", item["CreationClassName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CSCreationClassName: ", item["CSCreationClassName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CSDVersion: ", item["CSDVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CSName: ", item["CSName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentTimeZone: ", item["CurrentTimeZone"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DataExecutionPrevention_32BitApplications: ", item["DataExecutionPrevention_32BitApplications"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DataExecutionPrevention_Available: ", item["DataExecutionPrevention_Available"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DataExecutionPrevention_Drivers: ", item["DataExecutionPrevention_Drivers"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DataExecutionPrevention_SupportPolicy: ", item["DataExecutionPrevention_SupportPolicy"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Debug: ", item["Debug"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Description: ", item["Description"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Distributed: ", item["Distributed"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("EncryptionLevel: ", item["EncryptionLevel"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ForegroundApplicationBoost: ", item["ForegroundApplicationBoost"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("FreePhysicalMemory: ", item["FreePhysicalMemory"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("FreeSpaceInPagingFiles: ", item["FreeSpaceInPagingFiles"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("FreeVirtualMemory: ", item["FreeVirtualMemory"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InstallDate: ", item["InstallDate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("LargeSystemCache: ", item["LargeSystemCache"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("LastBootUpTime: ", item["LastBootUpTime"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("LocalDateTime: ", item["LocalDateTime"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Locale: ", item["Locale"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Manufacturer: ", item["Manufacturer"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MaxNumberOfProcesses: ", item["MaxNumberOfProcesses"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MaxProcessMemorySize: ", item["MaxProcessMemorySize"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Name: ", item["Name"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("NumberOfLicensedUsers: ", item["NumberOfLicensedUsers"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("NumberOfProcesses: ", item["NumberOfProcesses"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("NumberOfUsers: ", item["NumberOfUsers"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Organization: ", item["Organization"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("OSLanguage: ", item["OSLanguage"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("OSProductSuite: ", item["OSProductSuite"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("OSType: ", item["OSType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("OtherTypeDescription: ", item["OtherTypeDescription"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PlusProductID: ", item["PlusProductID"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PlusVersionNumber: ", item["PlusVersionNumber"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Primary: ", item["Primary"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ProductType: ", item["ProductType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("QuantumLength: ", item["QuantumLength"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("QuantumType: ", item["QuantumType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("RegisteredUser: ", item["RegisteredUser"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SerialNumber: ", item["SerialNumber"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ServicePackMajorVersion: ", item["ServicePackMajorVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ServicePackMinorVersion: ", item["ServicePackMinorVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SizeStoredInPagingFiles: ", item["SizeStoredInPagingFiles"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Status: ", item["Status"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SuiteMask: ", item["SuiteMask"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemDevice: ", item["SystemDevice"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemDirectory: ", item["SystemDirectory"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemDrive: ", item["SystemDrive"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("TotalSwapSpaceSize: ", item["TotalSwapSpaceSize"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("TotalVirtualMemorySize: ", item["TotalVirtualMemorySize"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("TotalVisibleMemorySize: ", item["TotalVisibleMemorySize"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Version: ", item["Version"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("WindowsDirectory: ", item["WindowsDirectory"]));
			}
		}
		catch (ManagementException ex)
		{
			ProjectData.SetProjectError(ex);
			ManagementException ex2 = ex;
			NotifyMsg("An error occurred while querying for WMI data in " + MethodBase.GetCurrentMethod().Name + "\r\nError message: " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSystemInfo_VGA()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_VideoController");
			InfoBoxmain.Items.Clear();
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(" Win32 Video Controller Information... ");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add("");
				if (item["AcceleratorCapabilities"] == null)
				{
					InfoBoxmain.Items.Add(Operators.ConcatenateObject("AcceleratorCapabilities: ", item["AcceleratorCapabilities"]));
				}
				else
				{
					ushort[] array = (ushort[])item["AcceleratorCapabilities"];
					ushort[] array2 = array;
					foreach (ushort num in array2)
					{
						InfoBoxmain.Items.Add("AcceleratorCapabilities: " + Conversions.ToString((uint)num));
					}
				}
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("AdapterCompatibility: ", item["AdapterCompatibility"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("AdapterDACType: ", item["AdapterDACType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("AdapterRAM: ", item["AdapterRAM"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Availability: ", item["Availability"]));
				if (item["CapabilityDescriptions"] == null)
				{
					InfoBoxmain.Items.Add(Operators.ConcatenateObject("CapabilityDescriptions: ", item["CapabilityDescriptions"]));
				}
				else
				{
					string[] array3 = (string[])item["CapabilityDescriptions"];
					string[] array4 = array3;
					foreach (string text in array4)
					{
						InfoBoxmain.Items.Add("CapabilityDescriptions: " + text);
					}
				}
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Caption: ", item["Caption"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ColorTableEntries: ", item["ColorTableEntries"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ConfigManagerErrorCode: ", item["ConfigManagerErrorCode"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ConfigManagerUserConfig: ", item["ConfigManagerUserConfig"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CreationClassName: ", item["CreationClassName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentBitsPerPixel: ", item["CurrentBitsPerPixel"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentHorizontalResolution: ", item["CurrentHorizontalResolution"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentNumberOfColors: ", item["CurrentNumberOfColors"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentNumberOfColumns: ", item["CurrentNumberOfColumns"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentNumberOfRows: ", item["CurrentNumberOfRows"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentRefreshRate: ", item["CurrentRefreshRate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentScanMode: ", item["CurrentScanMode"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CurrentVerticalResolution: ", item["CurrentVerticalResolution"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Description: ", item["Description"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DeviceID: ", item["DeviceID"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DeviceSpecificPens: ", item["DeviceSpecificPens"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DitherType: ", item["DitherType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DriverDate: ", item["DriverDate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DriverVersion: ", item["DriverVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ErrorCleared: ", item["ErrorCleared"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ErrorDescription: ", item["ErrorDescription"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ICMIntent: ", item["ICMIntent"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ICMMethod: ", item["ICMMethod"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InfFilename: ", item["InfFilename"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InfSection: ", item["InfSection"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InstallDate: ", item["InstallDate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InstalledDisplayDrivers: ", item["InstalledDisplayDrivers"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("LastErrorCode: ", item["LastErrorCode"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MaxMemorySupported: ", item["MaxMemorySupported"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MaxNumberControlled: ", item["MaxNumberControlled"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MaxRefreshRate: ", item["MaxRefreshRate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MinRefreshRate: ", item["MinRefreshRate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Monochrome: ", item["Monochrome"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Name: ", item["Name"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("NumberOfColorPlanes: ", item["NumberOfColorPlanes"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("NumberOfVideoPages: ", item["NumberOfVideoPages"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PNPDeviceID: ", item["PNPDeviceID"]));
				if (item["PowerManagementCapabilities"] == null)
				{
					InfoBoxmain.Items.Add(Operators.ConcatenateObject("PowerManagementCapabilities: ", item["PowerManagementCapabilities"]));
				}
				else
				{
					ushort[] array5 = (ushort[])item["PowerManagementCapabilities"];
					ushort[] array6 = array5;
					foreach (ushort num2 in array6)
					{
						InfoBoxmain.Items.Add("PowerManagementCapabilities: " + Conversions.ToString((uint)num2));
					}
				}
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PowerManagementSupported: ", item["PowerManagementSupported"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ProtocolSupported: ", item["ProtocolSupported"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ReservedSystemPaletteEntries: ", item["ReservedSystemPaletteEntries"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SpecificationVersion: ", item["SpecificationVersion"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Status: ", item["Status"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("StatusInfo: ", item["StatusInfo"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemCreationClassName: ", item["SystemCreationClassName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemName: ", item["SystemName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemPaletteEntries: ", item["SystemPaletteEntries"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("TimeOfLastReset: ", item["TimeOfLastReset"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("VideoArchitecture: ", item["VideoArchitecture"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("VideoMemoryType: ", item["VideoMemoryType"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("VideoMode: ", item["VideoMode"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("VideoModeDescription: ", item["VideoModeDescription"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("VideoProcessor: ", item["VideoProcessor"]));
			}
		}
		catch (ManagementException ex)
		{
			ProjectData.SetProjectError(ex);
			ManagementException ex2 = ex;
			NotifyMsg("An error occurred while querying for WMI data in " + MethodBase.GetCurrentMethod().Name + "\r\nError message: " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSystemInfo_SOUND()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_SoundDevice");
			InfoBoxmain.Items.Clear();
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(" Win32 Sound Device Information... ");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add("");
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Availability: ", item["Availability"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Caption: ", item["Caption"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ConfigManagerErrorCode: ", item["ConfigManagerErrorCode"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ConfigManagerUserConfig: ", item["ConfigManagerUserConfig"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("CreationClassName: ", item["CreationClassName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Description: ", item["Description"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DeviceID: ", item["DeviceID"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("DMABufferSize: ", item["DMABufferSize"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ErrorCleared: ", item["ErrorCleared"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ErrorDescription: ", item["ErrorDescription"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("InstallDate: ", item["InstallDate"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("LastErrorCode: ", item["LastErrorCode"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Manufacturer: ", item["Manufacturer"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("MPU401Address: ", item["MPU401Address"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Name: ", item["Name"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PNPDeviceID: ", item["PNPDeviceID"]));
				if (item["PowerManagementCapabilities"] == null)
				{
					InfoBoxmain.Items.Add(Operators.ConcatenateObject("PowerManagementCapabilities: ", item["PowerManagementCapabilities"]));
				}
				else
				{
					ushort[] array = (ushort[])item["PowerManagementCapabilities"];
					ushort[] array2 = array;
					foreach (ushort num in array2)
					{
						InfoBoxmain.Items.Add("PowerManagementCapabilities: " + Conversions.ToString((uint)num));
					}
				}
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("PowerManagementSupported: ", item["PowerManagementSupported"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("ProductName: ", item["ProductName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("Status: ", item["Status"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("StatusInfo: ", item["StatusInfo"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemCreationClassName: ", item["SystemCreationClassName"]));
				InfoBoxmain.Items.Add(Operators.ConcatenateObject("SystemName: ", item["SystemName"]));
			}
		}
		catch (ManagementException ex)
		{
			ProjectData.SetProjectError(ex);
			ManagementException ex2 = ex;
			NotifyMsg("An error occurred while querying for WMI data in " + MethodBase.GetCurrentMethod().Name + "\r\nError message: " + ex2.Message, Resources.iconError);
			ProjectData.ClearProjectError();
		}
	}
}
