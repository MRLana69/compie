using UnityEngine;

namespace SYBO.Build;

public class Details : ScriptableObject
{
	private static Details _instance;

	[SerializeField]
	private string _buildIdentifier;

	[SerializeField]
	private int _buildNumber;

	public static Details Instance => null;

	public string BuildIdentifier
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int BuildNumber
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private static Details GetNewInstance()
	{
		return null;
	}
}
