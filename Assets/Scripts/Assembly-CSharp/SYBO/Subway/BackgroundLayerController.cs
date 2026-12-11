using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BackgroundLayerController : IDisposable
	{
		protected delegate BackgroundLayerObject LayerObjectPickerDelegate(List<BackgroundLayerObject> input, out int index);

		private const int SkylineFirstDrawQueue = 1900;

		protected readonly List<BackgroundLayerObject> _objects;

		protected readonly List<BackgroundLayerObject> _depthObjects;

		protected Transform _parent;

		protected BackgroundLayer _config;

		protected Material _sharedMaterial;

		protected Vector2 _limits;

		protected LayerObjectPickerDelegate _objectSelector;

		protected int _objectSelectorIndex;

		protected bool _forceInFront;

		protected BackgroundLayerController(Transform parent, BackgroundLayer layerConfig, Material baseMaterial)
		{
		}

		public void Prepare(Vector2 limits)
		{
		}

		public void ForceSkylineToBack(Material depthMaterial, int queueOffset)
		{
		}

		protected virtual void OnSkylineToBack()
		{
		}

		protected abstract void Prepare_Internal();

		public abstract void Update(float delta);

		public virtual void Dispose()
		{
		}

		public static BackgroundLayerController CreateLayerController(Transform parent, BackgroundLayer layerConfig, Material baseMaterial)
		{
			return null;
		}

		protected BackgroundLayerObject RandomObjectSelector(List<BackgroundLayerObject> objectPool, out int index)
		{
			index = default;
			return null;
		}

		protected BackgroundLayerObject SequentialObjectSelector(List<BackgroundLayerObject> objectPool, out int index)
		{
			index = default;
			return null;
		}
	}
}
