using System;
using UnityEngine;

namespace SYBO.Build.Signing;

[Serializable]
public class IOSSigning
{
	public const string SigningIdEnterprise = "enterprise";

	public const string SigningIdAdHoc = "adhoc";

	public const string SigningIdStore = "store";

	public const string AppleAccountSYBO2 = "SYBO2";

	public const string AppleAccountSYBO = "SYBO";

	public const string ProfileEnterprise = "enterprise";

	public const string ProfileAdHoc = "adhoc";

	public const string ProfileStore = "store";

	public const string ExportMethodEnterprise = "enterprise";

	public const string ExportMethodAdHoc = "ad-hoc";

	public const string ExportMethodAppStore = "app-store";

	public const string TeamIdSYBO2 = "U2ZEU6NRRQ";

	public const string TeamIdSYBO = "U2TFSMC8G4";

	public const string InvalidSigningID = "_INVALID_";

	public static readonly IOSSigning EnterpriseSigning;

	public static readonly IOSSigning AdHocSigning;

	public static readonly IOSSigning StoreSigning;

	[SerializeField]
	private string id;

	[SerializeField]
	private string profile;

	[SerializeField]
	private string teamId;

	[SerializeField]
	private string account;

	[SerializeField]
	private string exportMethod;

	public string Id => null;

	public string Profile => null;

	public string TeamId => null;

	public string Account => null;

	public string ExportMethod => null;

	public IOSSigning()
	{
	}

	public IOSSigning(string id, string account, string teamId, string profile, string exportMethod)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public static explicit operator string(IOSSigning account)
	{
		return null;
	}
}
