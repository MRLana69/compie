using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class BackgroundLayer
	{
		public string Name;

		public BackgroundObject[] SingleObjectPrefabs;

		public BackgroundObject[] SkylineFillObjectPrefabs;

		[SerializeField]
		private bool _dontRandomizeSingleObjectSpawnPosition;

		[SerializeField]
		private float _speed;

		public int LayerIndex;

		[SerializeField]
		private Vector3 _offsetFromLayerDefault;

		[SerializeField]
		private DeviceInfo.PerformanceLevel _requiredPerformanceLevel;

		[SerializeField]
		private bool _useCommonMaterial;

		[SerializeField]
		private Color _commonMaterialTintColor;

		private readonly List<BackgroundObject> _backgroundObjects;

		private readonly List<BackgroundObject> _movingSingleObjects;

		private readonly List<BackgroundObject> _movingSkylineFillObjects;

		public float Speed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color CommonMaterialTintColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public DeviceInfo.PerformanceLevel RequiredPerformanceLevel => DeviceInfo.PerformanceLevel.Low;

		public bool UseCommonMaterial => false;

		public bool DontRandomizeSingleObjectSpawnPosition => false;

		public Vector3 OffsetFromLayerDefault => default;

		public int NextSingleObjectSpawnIndex { get; set; }

		public Material MaterialInstance { get; set; }

		public List<BackgroundObject> BackgroundObjects => null;

		public List<BackgroundObject> MovingSingleObjects => null;

		public List<BackgroundObject> MovingSkylineFillObjects => null;

		public BackgroundLayer()
		{
		}

		public BackgroundLayer(BackgroundLayer layerToCopy)
		{
		}
	}
}
