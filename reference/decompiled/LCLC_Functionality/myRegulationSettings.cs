using System;

namespace LCLC_Functionality;

[Serializable]
internal struct myRegulationSettings
{
	public bool AutoControl;

	public int RegulationMethod;

	public int SensorInput;

	public int ConstantValue;

	public float Setpoint;

	public float P;

	public float I;

	public float D;

	public myRegulationStep[] ControlPoint;
}
