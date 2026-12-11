namespace NaughtyAttributes
{
	public class ValidateInputAttribute : ValidatorAttribute
	{
		private string callbackName;

		private string message;

		public string CallbackName => null;

		public string Message => null;

		public ValidateInputAttribute(string callbackName, string message = null)
		{
		}
	}
}
