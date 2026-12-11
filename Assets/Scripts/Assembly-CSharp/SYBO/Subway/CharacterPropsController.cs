using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterPropsController : MonoBehaviour
	{
		[SerializeField]
		private CharacterEffectsController _effectsController;

		[SerializeField]
		private string _propsPool;

		[SerializeField]
		private ModelAttachPointType _jetpackAttachPoint;

		[SerializeField]
		private GameObject _attacheableJetpackPrefab;

		[SerializeField]
		private ModelAttachPointType _pogostickAttachPoint;

		[SerializeField]
		private GameObject _attacheablePogostickPrefab;

		[SerializeField]
		private ModelAttachPointType _hoverboardAttachPoint;

		[SerializeField]
		private ModelAttachPointType _magnetAttachPoint;

		[SerializeField]
		private GameObject _attacheableMagnetPrefab;

		[SerializeField]
		private ModelAttachPointType _sprayCanAttachPoint;

		[SerializeField]
		private GameObject _sprayCanPrefab;

		[SerializeField]
		private GameObject _sneakersModel;

		private GameObject _hoverboard;

		private GameObject _randomHoverboard;

		private GameObject _jetpack;

		private GameObject _pogostick;

		private GameObject _magnet;

		private GameObject _sprayCan;

		private BoardController _boardController;

		private List<object> _sneakerOwners;

		private GameObject _lastHoverboardPrefab;

		private List<ICharacterAnimationEventListener> _eventListeners;

		private Action _callback;

		private HoverboardLoader _boardLoader;

		public ModelAttachPoints CharacterAttachPoints { get; set; }

		public GameObject CurrentHoverboard => null;

		public BoardController BoardController { get; private set; }

		private void OnDestroy()
		{
		}

		public void AddSneakerOwner(object owner)
		{
		}

		public void RemoveSneakerOwner(object owner)
		{
		}

		public void ShowSneakers(bool show)
		{
		}

		public void ShowJetpack(bool show)
		{
		}

		public void ShowPogostick(bool show)
		{
		}

		public void ShowMagnet(bool show)
		{
		}

		public void LoadAndSpawnHoverboard(string boardId, BoardPurpose purpose, string[] upgrades, Action success)
		{
		}

		public void LoadHoverboard(string boardId, BoardPurpose purpose, string[] upgrades, Action success, Action failed)
		{
		}

		public void CleanLoadRequest()
		{
		}

		public void SpawnBoardWithUpgrades(string[] upgrades)
		{
		}

		public void SpawnRandomHoverboard(HoverboardLoader loader)
		{
		}

		private void SpawnLoadedHoverboard()
		{
		}

		private void SpawnLoadedHoverboard(HoverboardLoader loader, bool randomBoard, BoardUpgradeConfig[] upgrades = null)
		{
		}

		private void PutHoverboardInUI3DLayer()
		{
		}

		public void ShowHoverboard(bool randomBoard)
		{
		}

		public void HideHoverboard()
		{
		}

		public void ShowSprayCan(bool show, GameObject prefab = null, ModelAttachPointType attachPoint = null)
		{
		}

		public void CleanupCustomProps()
		{
		}

		public Renderer[] GetCurrentHoverboardRenderers()
		{
			return null;
		}

		public void OnAnimationEventTriggered(CharacterAnimationEventType eventType)
		{
		}

		private GameObject InstantiateProp(GameObject prefab, ModelAttachPointType attachPointType)
		{
			return null;
		}
	}
}
