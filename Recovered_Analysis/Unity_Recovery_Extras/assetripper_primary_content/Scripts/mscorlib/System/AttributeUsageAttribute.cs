namespace System;

[Serializable]
public sealed class AttributeUsageAttribute : Attribute
{
	internal AttributeTargets m_attributeTarget;

	internal bool m_allowMultiple;

	internal bool m_inherited;

	internal static AttributeUsageAttribute Default;

	public bool AllowMultiple
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool Inherited
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public AttributeUsageAttribute(AttributeTargets validOn)
	{
	}
}
