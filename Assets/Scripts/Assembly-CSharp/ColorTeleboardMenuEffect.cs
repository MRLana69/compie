using System.Collections.Generic;
using UnityEngine;

public class ColorTeleboardMenuEffect : BatTeleboardMenuEffect
{
	[SerializeField]
	private int colorNumber;

	private List<Material> materials;

	private void OnDisable()
	{
	}

	public override void StartTeleboardEffect(float duration, CharacterModel characterModel)
	{
	}

	private List<Material> CollectMaterials(CharacterModel characterModel)
	{
		return null;
	}

	private void AddChildrenMaterials(Transform rootTransform, ref List<Material> materials)
	{
	}
}
