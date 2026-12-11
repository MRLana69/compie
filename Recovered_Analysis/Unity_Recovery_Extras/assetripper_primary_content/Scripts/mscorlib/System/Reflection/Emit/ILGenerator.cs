namespace System.Reflection.Emit;

public class ILGenerator
{
	public virtual LocalBuilder DeclareLocal(Type localType)
	{
		return null;
	}

	public virtual LocalBuilder DeclareLocal(Type localType, bool pinned)
	{
		return null;
	}

	public virtual Label DefineLabel()
	{
		return default;
	}

	public virtual void Emit(OpCode opcode)
	{
	}

	public virtual void Emit(OpCode opcode, byte arg)
	{
	}

	public virtual void Emit(OpCode opcode, short arg)
	{
	}

	public virtual void Emit(OpCode opcode, int arg)
	{
	}

	public virtual void Emit(OpCode opcode, long arg)
	{
	}

	public virtual void Emit(OpCode opcode, ConstructorInfo con)
	{
	}

	public virtual void Emit(OpCode opcode, Label label)
	{
	}

	public virtual void Emit(OpCode opcode, LocalBuilder local)
	{
	}

	public virtual void Emit(OpCode opcode, FieldInfo field)
	{
	}

	public virtual void Emit(OpCode opcode, MethodInfo meth)
	{
	}

	public void Emit(OpCode opcode, sbyte arg)
	{
	}

	public virtual void Emit(OpCode opcode, string str)
	{
	}

	public virtual void Emit(OpCode opcode, Type cls)
	{
	}

	public virtual void MarkLabel(Label loc)
	{
	}
}
