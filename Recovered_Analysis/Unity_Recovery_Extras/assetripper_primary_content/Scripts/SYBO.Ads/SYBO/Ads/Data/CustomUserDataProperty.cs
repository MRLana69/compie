using System;
using UnityEngine;

namespace SYBO.Ads.Data;

[Serializable]
public class CustomUserDataProperty
{
	[SerializeField]
	private string _key;

	[SerializeField]
	private string _value;

	public string Key => null;

	public string Value => null;

	public CustomUserDataProperty(string key, string value)
	{
	}
}
