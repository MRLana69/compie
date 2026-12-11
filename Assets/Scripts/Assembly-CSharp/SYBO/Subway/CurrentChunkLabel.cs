using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CurrentChunkLabel : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _chunkText;

		[SerializeField]
		private string _textFormat;

		[SerializeField]
		private float _refreshRate;

		private RouteGenerationSystem _routeSystem;

		private MainCharacterSystem _characterSystem;

		private float _timer;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void DisplayChunkName()
		{
		}
	}
}
