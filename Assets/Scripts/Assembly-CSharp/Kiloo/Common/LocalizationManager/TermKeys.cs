using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace Kiloo.Common.LocalizationManager
{
	[CreateAssetMenu]
	public class TermKeys : ScriptableObject
	{
		[ReorderableList]
		public List<string> keys;
	}
}
