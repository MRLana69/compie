using System.Collections.Generic;
using UnityEngine;

namespace SYBO.CrossPromo.Data;

public abstract class RewardsReceiver : MonoBehaviour
{
	public abstract void InitWith(CrossPromoPresenter presenter, List<Reward> rewards);
}
