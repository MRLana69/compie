using System;
using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.State;
using UnityEngine;

namespace SYBO.Subway
{
	public class AndroidBackHandler : MonoBehaviour
	{
		[Serializable]
		private class ViewHandling
		{
			public ViewConfigId ViewId;

			public BackHandling Handling;
		}

		[SerializeField]
		private List<ViewHandling> _backHandlingOverrides;

		private NavigationManager _navigationManager;

		private LegacyEventLibrary _eventLibrary;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void PrepareandShowQuitView()
		{
		}
	}
}
