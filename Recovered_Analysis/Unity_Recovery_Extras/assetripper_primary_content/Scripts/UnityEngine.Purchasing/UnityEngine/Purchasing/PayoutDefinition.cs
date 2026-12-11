using System;

namespace UnityEngine.Purchasing;

[Serializable]
public class PayoutDefinition
{
	[SerializeField]
	private PayoutType m_Type;

	[SerializeField]
	private string m_Subtype;

	[SerializeField]
	private double m_Quantity;

	[SerializeField]
	private string m_Data;

	public const int MaxSubtypeLength = 64;

	public const int MaxDataLength = 1024;
}
