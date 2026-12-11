using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class OutfitRunConfig : OutfitBaseConfig, ICharacterOutfitRunConfig, ICharacterOutfitConfig
	{
		private const string MenuName = "Outfit Run Config";

		[SerializeField]
		private RuntimeAnimatorController _runAnimator;

		[SerializeField]
		private List<CharacterAnimatorStateEvents> _runAnimatorStateEvents;

		[SerializeField]
		private ModelAttachPointType _sprayCanAttachPoint;

		[SerializeField]
		private GameObject _sprayCanPrefab;

		public RuntimeAnimatorController RunAnimator
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<CharacterAnimatorStateEvents> RunAnimatorStateEvents => null;

		public ModelAttachPointType SprayCanAttachPoint => null;

		public GameObject SprayCanPrefab => null;
	}
}
