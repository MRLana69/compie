using UnityEngine;

namespace SYBO.Ads.Conditionals;

public abstract class ClientCappingConditional : ScriptableObject
{
	public abstract bool IsPlacementCapped();
}
