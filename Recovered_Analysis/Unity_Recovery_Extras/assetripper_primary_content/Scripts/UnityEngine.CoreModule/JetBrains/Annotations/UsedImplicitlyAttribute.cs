using System;

namespace JetBrains.Annotations;

public sealed class UsedImplicitlyAttribute : Attribute
{
	private readonly ImplicitUseKindFlags UseKindFlags;

	private readonly ImplicitUseTargetFlags TargetFlags;

	public UsedImplicitlyAttribute()
	{
	}

	public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
	{
	}
}
