using System;
using System.Collections.Generic;
using SYBO.Subway.Info;
using UI;
using UI.RenderTexture;
using UnityEngine;

[Serializable]
public class CharacterRenderTextureSetup : RenderTextureSetupBase
{
	[Serializable]
	public abstract class EventModelInfo
	{
		public Vector3 position;

		public Vector3 rotation;

		public Vector3 scale;

		public bool useWideCellSettings;

		public Vector3 secondaryPosition;

		public Vector3 secondaryRotation;

		public Vector3 secondaryScale;

		public virtual RenderTextureObject GetRenderTextureObject(bool isWideContainer = false)
		{
			return null;
		}

		public abstract GameObject GetPrefab();
	}

	[Serializable]
	public class EventModelCharacter : EventModelInfo
	{
		public Characters.CharacterId charID;

		public int charOutfitIndex;

		public AnimationClip animationClip;

		public override RenderTextureObject GetRenderTextureObject(bool isWideContainer = false)
		{
			return null;
		}

		public override GameObject GetPrefab()
		{
			return null;
		}
	}

	private Characters.CharacterId _character;

	private int _outfitIndex;

	private CharacterModel _characterModel;

	public void Setup(Characters.CharacterId characterId, int outfitIndex, UITexture texture, List<RenderTextureObject> renderTextureObjects, CameraSettings overrideCameraSettings = null, bool copySettings = true)
	{
	}

	protected override void OnSetup()
	{
	}

	public override void Setup(UITexture texture, List<RenderTextureObject> renderTextureObjects, CameraSettings overrideCameraSettings = null, bool copySettings = true)
	{
	}

	public override void Setup(CameraSettings overrideCameraSettings = null, bool copySettings = true)
	{
	}
}
