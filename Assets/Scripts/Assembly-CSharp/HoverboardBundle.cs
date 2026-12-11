using System;
using Info;
using UnityEngine;

public class HoverboardBundle : MonoBehaviour
{
	[Serializable]
	public class CustomSet
	{
		public Hoverboard.BoardAbility ability;

		public GameObject baseModelPrefab;

		public GameObject modelPrefab;

		public GameObject VanityFxPrefab;

		public GameObject VanityMenuFxPrefab;

		public bool useDefaultmodel;

		public bool useSuperSneakers;

		public GameObject ExtraFXPrefab;

		public GameObject ExtraMenuFXPrefab;
	}

	[SerializeField]
	private CustomSet[] customSets;

	private bool converted;

	private Boards.BoardId _boardId;

	[SerializeField]
	private string _serializedBoardId;

	[SerializeField]
	private GameObject modelPrefab;

	[SerializeField]
	private GameObject previewModelPrefab;

	private CharacterModel _charactermodel;

	public CustomSet[] CustomSets => null;

	public Boards.BoardId boardId => Boards.BoardId.normal;

	public CharacterModel Charactermodel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GameObject GetPrefab()
	{
		return null;
	}

	public void AddModel(bool isMenu)
	{
	}

	public void AddCustomPreviewModel()
	{
	}

	public void AddCustomBaseModel(int customSet, bool isMenu)
	{
	}

	public void AddCustomSetModelAndEffect(int customSet, bool isMenu, bool addEffect)
	{
	}

	private GameObject InstatiateAndParentModelPrefab(GameObject prefab)
	{
		return null;
	}
}
