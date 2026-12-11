using SYBO.Subway.Pickups.Pickers;

namespace SYBO.Subway.Pickups.Picker.Pickers
{
	public class LetterHuntDailyPicker : BasePicker, IPicker
	{
		void IPicker.Add(PickupManager pickupManager)
		{
		}

		bool IPicker.UpdatePicker()
		{
			return false;
		}
	}
}
