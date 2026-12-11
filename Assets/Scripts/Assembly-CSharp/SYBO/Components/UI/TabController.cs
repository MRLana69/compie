using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class TabController : MonoBehaviour
	{
		private class IndexedPane
		{
			public int Index;

			public GameObject Pane;

			public IndexedPane(int index, GameObject pane)
			{
			}
		}

		[SerializeField]
		private bool _initializeOnAwake;

		[Space]
		[SerializeField]
		private bool _silentInitialize;

		[SerializeField]
		private int _silentInitializeIndex;

		[SerializeField]
		[Space]
		private GameObject _displayRoot;

		[SerializeField]
		private bool _chacheNonCurrentDisplays;

		[SerializeField]
		private List<GameObject> _tabDisplayPrefabs;

		private bool _isInitialized;

		private RadioGroup _radioGroup;

		private List<IndexedPane> _cache;

		private GameObject _currentDisplay;

		private void Awake()
		{
		}

		public void Initialize()
		{
		}

		private void HandleIndexChosen(int index)
		{
		}

		private void SetDefaultPane()
		{
		}
	}
}
