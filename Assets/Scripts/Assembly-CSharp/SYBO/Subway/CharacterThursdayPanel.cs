using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterThursdayPanel : DailyEventPanel
	{
		[SerializeField]
		private SYBOButton _syboButton;

		[SerializeField]
		private AddedMultiplierWidget _scoreMultiplier;

		[SerializeField]
		private RenderImage _eventRender;

		[SerializeField]
		private MenuCharacter _eventCharacter;

		private Transform _modelsRoot;

		private TemporaryMultiplierData _eventMultiplierData;

		private void Awake()
		{
		}

		public override void SetData(string eventId)
		{
		}

		public override void Cleanup()
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelsRoot)
		{
		}

		private void TryGetEventMultiplier()
		{
		}

		protected override string GetDescriptionText()
		{
			return null;
		}

		private void ShowMultiplierCharacter()
		{
		}

		private void OnCharacterLoader()
		{
		}

		public void NavigateToMultiplierCharacterScreen()
		{
		}

		private void NavigateToCharacterView(string characterId)
		{
		}
	}
}
