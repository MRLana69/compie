using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Utilities;
using SYBO.Subway.Level;
using SYBO.Subway.Routes.Builders;
using SYBO.Subway.Themes;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public class RouteChunk : MonoBehaviour
	{
		public class ChunkBlockConstraint
		{
			public readonly EnvironmentKind EnvironmentKind;

			public readonly EnvironmentBaseKind EnvironmentBaseKind;

			public static readonly ChunkBlockConstraint None;

			public ChunkBlockConstraint(EnvironmentKind envKind, EnvironmentBaseKind envBaseKind)
			{
			}

			public static bool operator ==(ChunkBlockConstraint c1, ChunkBlockConstraint c2)
			{
				return false;
			}

			public static bool operator !=(ChunkBlockConstraint c1, ChunkBlockConstraint c2)
			{
				return false;
			}

			public override bool Equals(object other)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		public const int TrackLaneWidth = 20;

		public const int TrackWidth = 60;

		public const int TrackHeight = 90;

		public const int BlockLength = 90;

		public const int BlockCountMin = 2;

		public const int MinChunkLength = 180;

		private const float BaseColliderCenterY = -9.4f;

		private const float BaseColliderSizeY = 20f;

		private readonly Vector3 LogicHideOffset;

		public static Action<EnvironmentKind, int, Route> OnEnvironmentSegmentSpawned;

		[SerializeField]
		private bool _isRepeatableInSections;

		[SerializeField]
		private int _blockCount;

		[SerializeField]
		private bool _generateEnvironment;

		[SerializeField]
		private bool _generateEnvironmentBase;

		[SerializeField]
		private EnvironmentKind[] _limitedAllowedEnvironmentKinds;

		[SerializeField]
		[HideInInspector]
		private List<TrackObject> _trackObjects;

		private List<TrackObject> _environmentTrackObjects;

		[HideInInspector]
		[SerializeField]
		private EnvironmentBase[] _forcedEnvironmentBases;

		[SerializeField]
		[HideInInspector]
		private SYBO.Subway.Level.Environment[] _forcedEnvironments;

		[HideInInspector]
		[SerializeField]
		private List<Selector> _selectors;

		private List<Selector> _environmentSelectors;

		[SerializeField]
		private RouteTransitionTrigger _routeTransitionTrigger;

		public RouteChunk Previous;

		public RouteChunk Next;

		[SerializeField]
		private string _reportedName;

		[HideInInspector]
		[SerializeField]
		public int PreviewEnvironmentIndex;

		private Transform _transform;

		private Transform _environmentTransform;

		private List<ChunkBlockConstraint> _blockConstraints;

		private LogicAssetsManager _logicAssetManager;

		private ThemeManager _themeManager;

		private bool _built;

		private Dictionary<Transform, Vector3> _hiddenObstacles;

		private RouteBuilder _builder;

		internal RouteSection _section;

		private RouteChunk _sourcePrefab;

		[CompilerGenerated]
		private Action m_OnDeactivate;

		public bool GenerateEnvironmentBase => false;

		public List<Selector> Selectors => null;

		public List<Selector> EnvironmentSelectors => null;

		public Transform EnvironmentTransform => null;

		public bool IsRepeatableInSections => false;

		public bool IsBuilt => false;

		public int Length => 0;

		public int BlockCount => 0;

		public bool GenerateEnvironment => false;

		public IList<EnvironmentKind> LimitedAllowedEnvironmentKinds => null;

		public Bounds TrackBounds => default;

		public float GamePositionStartZ => 0f;

		public Vector3 GamePositionStart => default;

		public Vector3 GamePositionEnd => default;

		public RouteBuilder RouteBuilder => null;

		public RouteSection Section => null;

		public string ReportedName => null;

		public RouteTransitionTrigger RouteTransitionTrigger => null;

		public event Action OnDeactivate
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Initialize(RouteBuilder builder, RouteSection section, RouteChunk sourcePrefab)
		{
		}

		protected void Awake()
		{
		}

		public IEnumerator Destruct()
		{
			return null;
		}

		private void OnDrawGizmos()
		{
		}

		public void DrawSegments(Vector3 from, float length, float ySize, float zStep, Color startColor, Color midColor, Color endColor)
		{
		}

		public bool SupportsAnyEnvironmentOf(IList<EnvironmentKind> environmentKinds)
		{
			return false;
		}

		public bool SupportsEnvironment(EnvironmentKind environmentKind)
		{
			return false;
		}

		public EnvironmentKind GetRandomAllowedEnvironmentKind(SyboRandom random)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public IEnumerator ActivateTrackObjectsASync()
		{
			return null;
		}

		public IEnumerator DeactivateTrackObjects()
		{
			return null;
		}

		public void Build(EnvironmentKind routeDesiredEnvironmentKind, EnvironmentKind previousDesiredEnvironmentKind)
		{
		}

		public void HideLogic(float untilGamePositionZ)
		{
		}

		private void HideLogicRecursive(Transform target, float maxGamePositionZ)
		{
		}

		public void RestoreHiddenLogic()
		{
		}

		private EnvironmentBaseKind GetEnvironmentBaseKindToPlace(EnvironmentKind envKind, EnvironmentKind previousEnvKind, EnvironmentKind routeDesiredEnvironment, EnvironmentBaseKind envBaseKindConstraint, EnvironmentBaseKind nextConstraint, int blockIndex, int envKindEndBlock)
		{
			return default;
		}

		private EnvironmentBaseKind GetStartEnvironmentBase(int numTracks)
		{
			return default;
		}

		private EnvironmentBaseKind GetEndEnvironmentBase(int numTracks)
		{
			return default;
		}

		private EnvironmentBaseKind GetDefaultEnvironmentBaseKind(RouteType routeType)
		{
			return default;
		}

		private int GetCurrentEnvironmentEndBlock(int currentBlockIndex)
		{
			return 0;
		}

		private ChunkBlockConstraint GetEnvironmentConstraintFromIndex(int blockIndex)
		{
			return null;
		}

		private ChunkBlockConstraint GetNextEnvironmentConstraint(int currentBlockIndex)
		{
			return null;
		}

		private int CreateEnvironmentBase(int blockIndex, EnvironmentBaseKind baseKind, EnvironmentBaseKind baseKindNext, EnvironmentKind envKind)
		{
			return 0;
		}

		private EnvironmentSequence EvalNextEnvironmentSequence(int nextEnvBlockIndex, int envEndBlockIndex, EnvironmentInfo environmentInfo, bool shouldStartCurrentEnvironment, bool shouldEndCurrentEnvironment)
		{
			return EnvironmentSequence.None;
		}

		private int CreateEnvironmentSegment(int blockIndex, EnvironmentInfo environmentInfo, EnvironmentSequence sequence, ref int prevSegmentVariation)
		{
			return 0;
		}

		private void CreateEnvironmentLogic(EnvironmentType envType, EnvironmentSequence sequence, float positionZ)
		{
		}

		private int CreateEnvironmentModel(EnvironmentInfo environmentInfo, EnvironmentSequence sequence, int prevVariation, float positionZ)
		{
			return 0;
		}

		private void PlaceEnvironmentModel(EnvironmentKind envTypeInfo, EnvironmentSequence sequence, EnvironmentSide side, int variation, float positionZ)
		{
		}

		private void EvaluateEnvironmentConstraints()
		{
		}

		private SYBO.Subway.Level.Environment GetEnvironmentConstraint(int blockIndex)
		{
			return null;
		}

		private EnvironmentBase GetEnvironmentBaseConstraint(int blockIndex)
		{
			return null;
		}

		public static EnvironmentBaseKind EnvironentBaseToBaseKind(EnvironmentBase envBase)
		{
			return default;
		}

		public static int GetBlockIndexFromLocalPosition(Vector3 localPos)
		{
			return 0;
		}

		public static float GetBaseColliderOffsetY()
		{
			return 0f;
		}

		public static bool HasParentRouteChunk(Transform childTransform)
		{
			return false;
		}

		public static RouteChunk GetParentRouteChunk(Transform childTransform)
		{
			return null;
		}
	}
}
