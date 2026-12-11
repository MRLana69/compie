using UnityEngine;

namespace SYBO.CrossPromo.Data;

public abstract class StringReceiver : MonoBehaviour
{
	public abstract void InitWith(CrossPromoPresenter presenter, string str);
}
