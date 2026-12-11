using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class StringInList : PropertyAttribute
	{
		public delegate string[] GetStringList();

		public string[] List { get; private set; }

		public StringInList(params string[] list)
		{
		}

		public StringInList(Type type, string methodName)
		{
		}
	}
}
