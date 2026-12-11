using System;

namespace UnityEngineInternal;

[Serializable]
public class TypeInferenceRuleAttribute : Attribute
{
	private readonly string _rule;

	public TypeInferenceRuleAttribute(TypeInferenceRules rule)
	{
	}

	public TypeInferenceRuleAttribute(string rule)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
