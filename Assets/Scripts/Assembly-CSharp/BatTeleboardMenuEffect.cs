using System.Collections;
using UnityEngine;

public class BatTeleboardMenuEffect : ATeleboardMenuEffect
{
	[SerializeField]
	private EffectPlayer _poof1;

	[SerializeField]
	private EffectPlayer _poof2;

	private bool _lastWas1;

	private Renderer[] _cachedRenderers;

	private float _reappearDelay;

	[SerializeField]
	private float _offsetDistance;

	[SerializeField]
	private float _scale;

	private Camera _camera;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public override void Initialize(Transform root, bool boardOnly = false)
	{
	}

	private void SetRenderersActive(CharacterModel characterModel, bool state)
	{
	}

	public override void StartTeleboardEffect(float duration, CharacterModel characterModel)
	{
	}

	public override void EndTeleboardEffect(float duration, CharacterModel characterModel)
	{
	}

	private IEnumerator DelayEndPoof(float duration, CharacterModel characterModel)
	{
		return null;
	}

	private void UpdatePoofs(CharacterModel characterModel)
	{
	}
}
