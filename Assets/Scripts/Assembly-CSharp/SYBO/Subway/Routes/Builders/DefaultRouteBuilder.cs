using System;
using System.Collections.Generic;
using SYBO.Common.Utilities;
using SYBO.Subway.Level;
using UnityEngine;

namespace SYBO.Subway.Routes.Builders
{
	[Serializable]
	public class DefaultRouteBuilder : RouteBuilder
	{
		public static readonly int ChunkLengthForcingEnvironmentSwitch;

		[SerializeField]
		private RouteSection _tutorialSection;

		[SerializeField]
		private EnvironmentKindRepeatConfig[] _environmentRepeatSettings;

		private SemiRandomlyOrderedList<EnvironmentKindRepeatConfig> _randomizedEnvironmentRepeatConfigs;

		[SerializeField]
		private RouteSection _jetpackEndSection;

		private EnvironmentKindRepeatConfig _currentEnvironmentRepeatConfig;

		private int _desiredEnvironmentChangeDistance;

		public RouteSection TutorialSection => null;

		public RouteSection JetpackEndSection => null;

		public override void Initialize(RouteManager routeManager, Route route, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, RouteType previousRouteType, SyboRandom randomGenerator)
		{
		}

		public override void Destruct()
		{
		}

		public override bool WillChangeEnvironment(int addedDistance)
		{
			return false;
		}

		protected override EnvironmentKind EvalNextChunkDesiredEnvironment(RouteChunk spawnedChunk)
		{
			return null;
		}

		public override void ConnectBuilder(RouteBuilder builderToConnect)
		{
		}

		public override void DisconnectBuilder(RouteBuilder builderToDisconnect)
		{
		}

		public override void Validate(Route route)
		{
		}

		public void EnqueueJetpackEndSection(int gamePositionZ)
		{
		}

		protected override bool CanSpawnSection(RouteSection section)
		{
			return false;
		}

		protected override RouteSection GetTransitionSectionPrefab(List<TransitionSectionInfo> transitionSections, RouteType transitionRouteType)
		{
			return null;
		}

		private void ConstrainingRouteBuilder_OnReachedLengthVisibleFromEntry(object sender, EventArgs args)
		{
		}

		private void ConstrainingRouteBuilder_OnCompletedLayingSections(object sender, EventArgs args)
		{
		}
	}
}
