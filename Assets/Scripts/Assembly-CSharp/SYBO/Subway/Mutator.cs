namespace SYBO.Subway
{
	public class Mutator
	{
		public MutatorKind Kind { get; protected set; }

		public string ID { get; private set; }

		public Mutator(string id)
		{
		}

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
		}
	}
}
