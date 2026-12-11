namespace System.Security.Permissions;

[Serializable]
[Obsolete]
public enum SecurityAction
{
	Demand = 2,
	Assert = 3,
	[Obsolete]
	Deny = 4,
	PermitOnly = 5,
	LinkDemand = 6,
	InheritanceDemand = 7,
	[Obsolete]
	RequestMinimum = 8,
	[Obsolete]
	RequestOptional = 9,
	[Obsolete]
	RequestRefuse = 10
}
