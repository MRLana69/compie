using UnityEngine;

public class CharacterModelPreview : MonoBehaviour
{
	[SerializeField]
	private GameObject _rigPrefab;

	private SkinnedMeshRenderer[] _renderes;

	public SkinnedMeshRenderer[] Renderes => null;

	private void Awake()
	{
	}

	private void BuildRig()
	{
	}
}
