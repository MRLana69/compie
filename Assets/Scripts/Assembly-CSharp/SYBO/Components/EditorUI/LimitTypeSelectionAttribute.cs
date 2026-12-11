using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.EditorUI
{
	public class LimitTypeSelectionAttribute : PropertyAttribute
	{
		public readonly Type BaseType;

		public LimitTypeSelectionAttribute(Type baseType)
		{
		}

		public IEnumerable<Type> GetApplicableTypes()
		{
			return null;
		}
	}
}
