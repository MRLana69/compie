using SYBO.Common;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class CharacterAnimationConfig : ScriptableObject
	{
		[SerializeField]
		private float _startTransitionDuration;

		[SerializeField]
		private int _guardCatchLayer;

		[SerializeField]
		private float _catchLayerWeightSmoothTime;

		[SerializeField]
		private AnimationOverrideSet _superSneakersOverride;

		[SerializeField]
		private AnimationOverrideSet _pogostickOverride;

		[SerializeField]
		private AnimationOverrideSet _jetpackOverride;

		[SerializeField]
		private AnimationOverrideSet _hoverboardOverride;

		[SerializeField]
		private BlockConfig _trainConfig;

		[SerializeField]
		[Space]
		private EventChannel _magnetEnabled;

		[SerializeField]
		private EventChannel _magnetDisabled;

		[SerializeField]
		[Space]
		private EventChannel _pogostickEnabled;

		[SerializeField]
		private EventChannel _pogostickDisabled;

		[SerializeField]
		[Space]
		private EventChannel _superSneakersEnabled;

		[SerializeField]
		private EventChannel _superSneakersDisabled;

		[SerializeField]
		[Space]
		private EventChannel _hoverboardEnabled;

		[SerializeField]
		private EventChannel _hoverboardDisabled;

		public float StartTransitionDuration => 0f;

		public AnimationOverrideSet SuperSneakersOverride => null;

		public AnimationOverrideSet PogostickOverride => null;

		public AnimationOverrideSet JetpackOverride => null;

		public AnimationOverrideSet HoverboardOverride => null;

		public EventChannel MagnetEnabled => null;

		public EventChannel MagnetDisabled => null;

		public EventChannel PogostickEnabled => null;

		public EventChannel PogostickDisabled => null;

		public EventChannel SuperSneakersEnabled => null;

		public EventChannel SuperSneakersDisabled => null;

		public EventChannel HoverboardEnabled => null;

		public EventChannel HoverboardDisabled => null;

		public BlockConfig TrainConfig => null;

		public int GuardCatchLayer => 0;

		public float CatchLayerWeightSmoothTime => 0f;
	}
}
