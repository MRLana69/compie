using UnityEngine;

public class AssignTextureAndMaterial : MonoBehaviour
{
	[SerializeField]
	private string _textureName;

	[SerializeField]
	private bool _replaceInChildren;

	private Material _material;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}
}
