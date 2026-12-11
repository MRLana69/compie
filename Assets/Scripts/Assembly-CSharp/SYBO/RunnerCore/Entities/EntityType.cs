using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Entities
{
	[CreateAssetMenu]
	public class EntityType : KeyScriptableObject
	{
		public ImpactType ImpactType;

		public bool ShouldClearOnRevive;
	}
}
