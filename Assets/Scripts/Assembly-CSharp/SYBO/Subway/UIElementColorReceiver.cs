using SYBO.Components.UI.Effects;
using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public abstract class UIElementColorReceiver : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		protected string _defaultColorSchemaID;

		[HideInInspector]
		[SerializeField]
		protected int _defaultColorSchemaIndex;

		private string _activeColorSchemaID;

		public string DefaultColorSchemaId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int ChoiceIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public virtual void ApplySchema(string schemaID)
		{
		}

		public virtual void ApplySchema(UIColorSchema schema)
		{
		}

		public virtual void ApplyColorData(ColorData data)
		{
		}

		public virtual void ApplyStateColorData(StateColorData[] data, SkinState currentState)
		{
		}

		protected void ApplyColor(Graphic graphic, Color color)
		{
		}

		protected void ApplyColor(SquareRepeatImageEffect graphic, Color color)
		{
		}

		protected void ApplyColors(Graphic[] graphics, Color color)
		{
		}

		protected void ApplySprite(Image image, Sprite sprite)
		{
		}

		protected void ApplyGradients(GradientImageEffect gradientBg, Color colorTop, Color colorBottom)
		{
		}

		protected void ApplyFontStyle(TextMeshProUGUI text, Color fontColor, Material fontMaterial)
		{
		}

		protected void ApplyFontStyle(TextMeshProUGUI text, LabelFontData fontData)
		{
		}

		protected void ApplyReceiverData(UIElementColorReceiver receiver, ColorData data)
		{
		}

		protected T GetSchema<T>(string schemaID) where T : UIColorSchema
		{
			return null;
		}
	}
}
