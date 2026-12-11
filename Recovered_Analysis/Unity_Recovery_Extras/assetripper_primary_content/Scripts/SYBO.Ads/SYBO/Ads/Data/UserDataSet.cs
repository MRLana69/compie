using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Ads.Data;

[Serializable]
public class UserDataSet
{
	[SerializeField]
	private string _name;

	[SerializeField]
	private int _level;

	[SerializeField]
	private int _age;

	[SerializeField]
	private bool _consent;

	[SerializeField]
	private int _numberOfIAPs;

	[SerializeField]
	private List<CustomUserDataProperty> _customProperties;

	private AdUserData _data;

	public string Name => null;

	public AdUserData Data => null;

	private static string RandomUserId()
	{
		return null;
	}

	private Dictionary<string, object> GenerateCustomPropertiesDict()
	{
		return null;
	}
}
