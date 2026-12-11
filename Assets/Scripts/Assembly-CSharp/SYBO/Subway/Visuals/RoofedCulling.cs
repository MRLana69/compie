using System;
using System.Collections.Generic;
using SYBO.Subway.Level;
using SYBO.Subway.Routes;
using SYBO.Subway.Themes;
using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public class RoofedCulling
	{
		[Serializable]
		public class CustomRoofedCulling
		{
			public EnvironmentType EnvironmentType;

			public Vector4 CullingBounds;
		}

		private class CullingBlock
		{
			private Vector4 _value;

			public bool Low;

			public bool Finalized;

			public float CullStartGameZ
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public float CullStartGameY
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public float CullEndGameZ
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public float CullEndGameY
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public Vector4 ToVector4()
			{
				return default;
			}
		}

		private const string CurrentCullingKeyword = "_RoofedCullCurrent";

		private const string NextCullingKeyword = "_RoofedCullNext";

		private const string GamePositionOffsetZKeyword = "_RoofedCullingGamePositionOffsetZ";

		private LinkedList<CullingBlock> _cullingBlockList;

		private CullingBlock _currentCullingBlock;

		private CullingBlock _nextCullingBlock;

		private CullingBlock _emptyCullingblock;

		private CullingBlock _menuCullingblock;

		private Theme _theme;

		private CullingBlock CurrentCullingBlock
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private CullingBlock NextCullingBlock
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void Initialize()
		{
		}

		private void Game_OnGameStarted()
		{
		}

		private void Game_OnGameEnded()
		{
		}

		public void UpdateCulling()
		{
		}

		private void RouteChunk_OnEnvironmentSegmentSpawned(EnvironmentKind environmentKind, int gamePositionZ, Route route)
		{
		}

		private void EvaluateEnvironment(EnvironmentType environmentType, out bool cullEnvironment, ref bool cullLow, ref bool cullCustom, ref Vector4 customCullingBounds)
		{
			cullEnvironment = default;
		}

		private CullingBlock GenerateCullingBlock(float gamePosZ, bool low)
		{
			return null;
		}

		private CullingBlock GenerateCustomCullingBlock(float gamePosZ, Vector4 customCullingBounds)
		{
			return null;
		}
	}
}
