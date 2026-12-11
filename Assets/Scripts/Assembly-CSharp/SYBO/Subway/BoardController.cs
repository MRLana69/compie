using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BoardController : MonoBehaviour, IModelOffsetProvider
	{
		[SerializeField]
		private GameObject _optionalBaseModel;

		[SerializeField]
		private Transform _root;

		protected BoardUpgradeConfig[] _activeConfigs;

		private List<GameObject> _currentAdditions;

		public virtual List<MenuModelTransformOffset> Offsets => null;

		public void Initialize(BoardUpgradeConfig[] newConfigs)
		{
		}

		public void Refresh()
		{
		}

		private void Clean()
		{
		}

		protected void RefreshModel()
		{
		}

		protected void AddFromAddition(BoardAddition addition)
		{
		}

		private void AddFromPrefab(GameObject prefab, Vector3 position, Quaternion rotation)
		{
		}

		private bool ShouldDisplayOptionalBaseModel()
		{
			return false;
		}

		public bool NeedsRefresh(BoardUpgradeConfig[] newConfigs)
		{
			return false;
		}

		protected virtual void RefreshPurposeSpecificAdditions()
		{
		}

		protected virtual void RefreshLogic()
		{
		}

		public void ApplyModelOffsetForScreen(MenuModelPlacement screenPlacement)
		{
		}
	}
}
