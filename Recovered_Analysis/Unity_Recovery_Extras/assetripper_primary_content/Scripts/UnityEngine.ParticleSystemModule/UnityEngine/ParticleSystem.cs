using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.ParticleSystemJobs;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public sealed class ParticleSystem : Component
{
	public struct MainModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public float duration => 0f;

		public bool loop
		{
			get
			{
				return false;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startDelayMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startLifetimeMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public MinMaxCurve startSpeed
		{
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startSpeedMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startSizeMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public MinMaxCurve startSizeX
		{
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startRotationMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startRotationXMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startRotationYMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float startRotationZMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public MinMaxGradient startColor
		{
			get
			{
				return default;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float gravityModifierMultiplier
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public ParticleSystemSimulationSpace simulationSpace
		{
			get
			{
				return ParticleSystemSimulationSpace.Local;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float simulationSpeed
		{
			get
			{
				return 0f;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public ParticleSystemScalingMode scalingMode
		{
			get
			{
				return ParticleSystemScalingMode.Hierarchy;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public bool playOnAwake
		{
			get
			{
				return false;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public int maxParticles
		{
			get
			{
				return 0;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		internal MainModule(ParticleSystem particleSystem)
		{
		}

		[SpecialName]
		private static float get_duration_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static bool get_loop_Injected(ref MainModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static void set_loop_Injected(ref MainModule _unity_self, bool value)
		{
		}

		[SpecialName]
		private static float get_startDelayMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startDelayMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startLifetimeMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startLifetimeMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static void set_startSpeed_Injected(ref MainModule _unity_self, ref MinMaxCurve value)
		{
		}

		[SpecialName]
		private static float get_startSpeedMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startSpeedMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startSizeMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startSizeMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static void set_startSizeX_Injected(ref MainModule _unity_self, ref MinMaxCurve value)
		{
		}

		[SpecialName]
		private static float get_startRotationMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startRotationXMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationXMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startRotationYMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationYMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static float get_startRotationZMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_startRotationZMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static void get_startColor_Injected(ref MainModule _unity_self, out MinMaxGradient ret)
		{
			ret = default;
		}

		[SpecialName]
		private static void set_startColor_Injected(ref MainModule _unity_self, ref MinMaxGradient value)
		{
		}

		[SpecialName]
		private static float get_gravityModifierMultiplier_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_gravityModifierMultiplier_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static ParticleSystemSimulationSpace get_simulationSpace_Injected(ref MainModule _unity_self)
		{
			return ParticleSystemSimulationSpace.Local;
		}

		[SpecialName]
		private static void set_simulationSpace_Injected(ref MainModule _unity_self, ParticleSystemSimulationSpace value)
		{
		}

		[SpecialName]
		private static float get_simulationSpeed_Injected(ref MainModule _unity_self)
		{
			return 0f;
		}

		[SpecialName]
		private static void set_simulationSpeed_Injected(ref MainModule _unity_self, float value)
		{
		}

		[SpecialName]
		private static ParticleSystemScalingMode get_scalingMode_Injected(ref MainModule _unity_self)
		{
			return ParticleSystemScalingMode.Hierarchy;
		}

		[SpecialName]
		private static void set_scalingMode_Injected(ref MainModule _unity_self, ParticleSystemScalingMode value)
		{
		}

		[SpecialName]
		private static bool get_playOnAwake_Injected(ref MainModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static void set_playOnAwake_Injected(ref MainModule _unity_self, bool value)
		{
		}

		[SpecialName]
		private static int get_maxParticles_Injected(ref MainModule _unity_self)
		{
			return 0;
		}

		[SpecialName]
		private static void set_maxParticles_Injected(ref MainModule _unity_self, int value)
		{
		}
	}

	public struct EmissionModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public bool enabled
		{
			get
			{
				return false;
			}
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public MinMaxCurve rateOverTime
		{
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public float rateOverTimeMultiplier => 0f;

		internal EmissionModule(ParticleSystem particleSystem)
		{
		}

		[SpecialName]
		private static bool get_enabled_Injected(ref EmissionModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static void set_enabled_Injected(ref EmissionModule _unity_self, bool value)
		{
		}

		[SpecialName]
		private static void set_rateOverTime_Injected(ref EmissionModule _unity_self, ref MinMaxCurve value)
		{
		}

		[SpecialName]
		private static float get_rateOverTimeMultiplier_Injected(ref EmissionModule _unity_self)
		{
			return 0f;
		}
	}

	public struct ShapeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ShapeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct CollisionModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal CollisionModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct TriggerModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal TriggerModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct SubEmittersModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal SubEmittersModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct TextureSheetAnimationModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public bool enabled => false;

		public ParticleSystemAnimationMode mode => ParticleSystemAnimationMode.Grid;

		public UVChannelFlags uvChannelMask
		{
			[UnityEngine.Bindings.NativeThrows]
			set
			{
			}
		}

		public int spriteCount => 0;

		internal TextureSheetAnimationModule(ParticleSystem particleSystem)
		{
		}

		[UnityEngine.Bindings.NativeThrows]
		public Sprite GetSprite(int index)
		{
			return null;
		}

		[SpecialName]
		private static bool get_enabled_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return false;
		}

		[SpecialName]
		private static ParticleSystemAnimationMode get_mode_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return ParticleSystemAnimationMode.Grid;
		}

		[SpecialName]
		private static void set_uvChannelMask_Injected(ref TextureSheetAnimationModule _unity_self, UVChannelFlags value)
		{
		}

		[SpecialName]
		private static int get_spriteCount_Injected(ref TextureSheetAnimationModule _unity_self)
		{
			return 0;
		}

		private static Sprite GetSprite_Injected(ref TextureSheetAnimationModule _unity_self, int index)
		{
			return null;
		}
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct Particle
	{
		private Vector3 m_Position;

		private Vector3 m_Velocity;

		private Vector3 m_AnimatedVelocity;

		private Vector3 m_InitialVelocity;

		private Vector3 m_AxisOfRotation;

		private Vector3 m_Rotation;

		private Vector3 m_AngularVelocity;

		private Vector3 m_StartSize;

		private Color32 m_StartColor;

		private uint m_RandomSeed;

		private uint m_ParentRandomSeed;

		private float m_Lifetime;

		private float m_StartLifetime;

		private int m_MeshIndex;

		private float m_EmitAccumulator0;

		private float m_EmitAccumulator1;

		private uint m_Flags;

		[Obsolete]
		public float lifetime
		{
			set
			{
			}
		}

		public Vector3 position
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 velocity
		{
			set
			{
			}
		}

		public float remainingLifetime
		{
			set
			{
			}
		}

		public float startLifetime
		{
			set
			{
			}
		}

		public Color32 startColor
		{
			set
			{
			}
		}

		public uint randomSeed
		{
			set
			{
			}
		}

		public float startSize
		{
			set
			{
			}
		}

		public Vector3 rotation3D
		{
			set
			{
			}
		}

		public Vector3 angularVelocity3D
		{
			set
			{
			}
		}
	}

	[Serializable]
	[UnityEngine.Bindings.NativeType]
	public struct MinMaxCurve(float constant)
	{
		[SerializeField]
		private ParticleSystemCurveMode m_Mode = ParticleSystemCurveMode.Constant;

		[SerializeField]
		private float m_CurveMultiplier = 0f;

		[SerializeField]
		private AnimationCurve m_CurveMin = null;

		[SerializeField]
		private AnimationCurve m_CurveMax = null;

		[SerializeField]
		private float m_ConstantMin = 0f;

		[SerializeField]
		private float m_ConstantMax = 0f;

		public static implicit operator MinMaxCurve(float constant)
		{
			return default;
		}
	}

	[Serializable]
	[UnityEngine.Bindings.NativeType]
	public struct MinMaxGradient(Color color)
	{
		[SerializeField]
		private ParticleSystemGradientMode m_Mode = ParticleSystemGradientMode.Color;

		[SerializeField]
		private Gradient m_GradientMin = null;

		[SerializeField]
		private Gradient m_GradientMax = null;

		[SerializeField]
		private Color m_ColorMin = default;

		[SerializeField]
		private Color m_ColorMax = default;

		public Color colorMax
		{
			set
			{
			}
		}

		public Color colorMin
		{
			set
			{
			}
		}

		public Color color => default;

		public static implicit operator MinMaxGradient(Color color)
		{
			return default;
		}
	}

	public struct EmitParams
	{
		private Particle m_Particle;

		private bool m_PositionSet;

		private bool m_VelocitySet;

		private bool m_AxisOfRotationSet;

		private bool m_RotationSet;

		private bool m_AngularVelocitySet;

		private bool m_StartSizeSet;

		private bool m_StartColorSet;

		private bool m_RandomSeedSet;

		private bool m_StartLifetimeSet;

		private bool m_MeshIndexSet;

		private bool m_ApplyShapeToPosition;
	}

	public struct PlaybackState
	{
		internal struct Seed
		{
			public uint x;

			public uint y;

			public uint z;

			public uint w;
		}

		internal struct Seed4
		{
			public Seed x;

			public Seed y;

			public Seed z;

			public Seed w;
		}

		internal struct Emission
		{
			public float m_ParticleSpacing;

			public float m_ToEmitAccumulator;

			public Seed m_Random;
		}

		internal struct Initial
		{
			public Seed4 m_Random;
		}

		internal struct Shape
		{
			public Seed4 m_Random;

			public float m_RadiusTimer;

			public float m_RadiusTimerPrev;

			public float m_ArcTimer;

			public float m_ArcTimerPrev;

			public float m_MeshSpawnTimer;

			public float m_MeshSpawnTimerPrev;

			public int m_OrderedMeshVertexIndex;
		}

		internal struct Force
		{
			public Seed4 m_Random;
		}

		internal struct Collision
		{
			public Seed4 m_Random;
		}

		internal struct Noise
		{
			public float m_ScrollOffset;
		}

		internal struct Lights
		{
			public Seed m_Random;

			public float m_ParticleEmissionCounter;
		}

		internal struct Trail
		{
			public float m_Timer;
		}

		internal float m_AccumulatedDt;

		internal float m_StartDelay;

		internal float m_PlaybackTime;

		internal int m_RingBufferIndex;

		internal Emission m_Emission;

		internal Initial m_Initial;

		internal Shape m_Shape;

		internal Force m_Force;

		internal Collision m_Collision;

		internal Noise m_Noise;

		internal Lights m_Lights;

		internal Trail m_Trail;
	}

	[UnityEngine.Bindings.NativeType]
	public struct Trails
	{
		internal List<Vector4> positions;

		internal List<int> frontPositions;

		internal List<int> backPositions;

		internal List<int> positionCounts;

		internal int maxTrailCount;

		internal int maxPositionsPerTrailCount;

		internal void Allocate()
		{
		}
	}

	public struct VelocityOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal VelocityOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct LimitVelocityOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal LimitVelocityOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct InheritVelocityModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal InheritVelocityModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct LifetimeByEmitterSpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal LifetimeByEmitterSpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ForceOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ForceOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ColorOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ColorOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ColorBySpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ColorBySpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct SizeOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal SizeOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct SizeBySpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal SizeBySpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct RotationOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal RotationOverLifetimeModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct RotationBySpeedModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal RotationBySpeedModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct ExternalForcesModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal ExternalForcesModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct NoiseModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal NoiseModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct LightsModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal LightsModule(ParticleSystem particleSystem)
		{
		}
	}

	public struct TrailModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		public bool enabled => false;

		internal TrailModule(ParticleSystem particleSystem)
		{
		}

		[SpecialName]
		private static bool get_enabled_Injected(ref TrailModule _unity_self)
		{
			return false;
		}
	}

	public struct CustomDataModule
	{
		internal ParticleSystem m_ParticleSystem = null;

		internal CustomDataModule(ParticleSystem particleSystem)
		{
		}
	}

	[Obsolete]
	public float startDelay
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool loop
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool playOnAwake
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete]
	public float duration => 0f;

	[Obsolete]
	public float playbackSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool enableEmission
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete]
	public float emissionRate
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public float startSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public float startSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public Color startColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[Obsolete]
	public float startRotation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public Vector3 startRotation3D
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[Obsolete]
	public float startLifetime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public float gravityModifier
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public int maxParticles
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Obsolete]
	public ParticleSystemSimulationSpace simulationSpace
	{
		get
		{
			return ParticleSystemSimulationSpace.Local;
		}
		set
		{
		}
	}

	[Obsolete]
	public ParticleSystemScalingMode scalingMode
	{
		get
		{
			return ParticleSystemScalingMode.Hierarchy;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool automaticCullingEnabled => false;

	public bool isPlaying => false;

	public bool isEmitting => false;

	public bool isStopped => false;

	public bool isPaused => false;

	public int particleCount => 0;

	public float time
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public uint randomSeed
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public bool useAutoRandomSeed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool proceduralSimulationSupported => false;

	public MainModule main => default;

	public EmissionModule emission => default;

	public ShapeModule shape => default;

	public VelocityOverLifetimeModule velocityOverLifetime => default;

	public LimitVelocityOverLifetimeModule limitVelocityOverLifetime => default;

	public InheritVelocityModule inheritVelocity => default;

	public LifetimeByEmitterSpeedModule lifetimeByEmitterSpeed => default;

	public ForceOverLifetimeModule forceOverLifetime => default;

	public ColorOverLifetimeModule colorOverLifetime => default;

	public ColorBySpeedModule colorBySpeed => default;

	public SizeOverLifetimeModule sizeOverLifetime => default;

	public SizeBySpeedModule sizeBySpeed => default;

	public RotationOverLifetimeModule rotationOverLifetime => default;

	public RotationBySpeedModule rotationBySpeed => default;

	public ExternalForcesModule externalForces => default;

	public NoiseModule noise => default;

	public CollisionModule collision => default;

	public TriggerModule trigger => default;

	public SubEmittersModule subEmitters => default;

	public TextureSheetAnimationModule textureSheetAnimation => default;

	public LightsModule lights => default;

	public TrailModule trails => default;

	public CustomDataModule customData => default;

	[Obsolete]
	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
	{
	}

	[Obsolete]
	public void Emit(Particle particle)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal float GetParticleCurrentSize(ref Particle particle)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Vector3 GetParticleCurrentSize3D(ref Particle particle)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Color32 GetParticleCurrentColor(ref Particle particle)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal int GetParticleMeshIndex(ref Particle particle)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetParticles([Out] Particle[] particles, int size, int offset)
	{
	}

	public void SetParticles([Out] Particle[] particles, int size)
	{
	}

	public void SetParticles([Out] Particle[] particles)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset)
	{
	}

	public void SetParticles([Out] NativeArray<Particle> particles, int size, int offset)
	{
	}

	public void SetParticles([Out] NativeArray<Particle> particles, int size)
	{
	}

	public void SetParticles([Out] NativeArray<Particle> particles)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public int GetParticles([Out] Particle[] particles, int size, int offset)
	{
		return 0;
	}

	public int GetParticles([Out] Particle[] particles, int size)
	{
		return 0;
	}

	public int GetParticles([Out] Particle[] particles)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset)
	{
		return 0;
	}

	public int GetParticles([Out] NativeArray<Particle> particles, int size, int offset)
	{
		return 0;
	}

	public int GetParticles([Out] NativeArray<Particle> particles, int size)
	{
		return 0;
	}

	public int GetParticles([Out] NativeArray<Particle> particles)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public int GetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex)
	{
		return 0;
	}

	public PlaybackState GetPlaybackState()
	{
		return default;
	}

	public void SetPlaybackState(PlaybackState playbackState)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetTrailDataInternal(ref Trails trailData)
	{
	}

	public Trails GetTrails()
	{
		return default;
	}

	public int GetTrails(ref Trails trailData)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetTrails(Trails trailData)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep)
	{
	}

	public void Simulate(float t, bool withChildren, bool restart)
	{
	}

	public void Simulate(float t, bool withChildren)
	{
	}

	public void Simulate(float t)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Play(bool withChildren)
	{
	}

	public void Play()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Pause(bool withChildren)
	{
	}

	public void Pause()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior)
	{
	}

	public void Stop(bool withChildren)
	{
	}

	public void Stop()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Clear(bool withChildren)
	{
	}

	public void Clear()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool IsAlive(bool withChildren)
	{
		return false;
	}

	public bool IsAlive()
	{
		return false;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public void Emit(int count)
	{
	}

	private void Emit_Internal(int count)
	{
	}

	public void Emit(EmitParams emitParams, int count)
	{
	}

	private void EmitOld_Internal(ref Particle particle)
	{
	}

	public void TriggerSubEmitter(int subEmitterIndex)
	{
	}

	public void TriggerSubEmitter(int subEmitterIndex, ref Particle particle)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void TriggerSubEmitterForParticle(int subEmitterIndex, Particle particle)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void TriggerSubEmitter(int subEmitterIndex, List<Particle> particles)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void ResetPreMappedBufferMemory()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void SetMaximumPreMappedBufferCounts(int vertexBuffersCount, int indexBuffersCount)
	{
	}

	public void AllocateAxisOfRotationAttribute()
	{
	}

	public void AllocateMeshIndexAttribute()
	{
	}

	public void AllocateCustomDataAttribute(ParticleSystemCustomData stream)
	{
	}

	internal unsafe void* GetManagedJobData()
	{
		return null;
	}

	internal JobHandle GetManagedJobHandle()
	{
		return default;
	}

	internal void SetManagedJobHandle(JobHandle handle)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal unsafe static JobHandle ScheduleManagedJob(ref JobsUtility.JobScheduleParameters parameters, void* additionalData)
	{
		return default;
	}

	[UnityEngine.Bindings.ThreadSafe]
	internal unsafe static void CopyManagedJobData(void* systemPtr, out NativeParticleData particleData)
	{
		particleData = default;
	}

	private void GetParticleCurrentSize3D_Injected(ref Particle particle, out Vector3 ret)
	{
		ret = default;
	}

	private void GetParticleCurrentColor_Injected(ref Particle particle, out Color32 ret)
	{
		ret = default;
	}

	private void GetPlaybackState_Injected(out PlaybackState ret)
	{
		ret = default;
	}

	private void SetPlaybackState_Injected(ref PlaybackState playbackState)
	{
	}

	private void SetTrails_Injected(ref Trails trailData)
	{
	}

	private void Emit_Injected(ref EmitParams emitParams, int count)
	{
	}

	private void TriggerSubEmitterForParticle_Injected(int subEmitterIndex, ref Particle particle)
	{
	}

	private void GetManagedJobHandle_Injected(out JobHandle ret)
	{
		ret = default;
	}

	private void SetManagedJobHandle_Injected(ref JobHandle handle)
	{
	}

	private unsafe static void ScheduleManagedJob_Injected(ref JobsUtility.JobScheduleParameters parameters, void* additionalData, out JobHandle ret)
	{
		ret = default;
	}
}
