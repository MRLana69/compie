using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
public abstract class Type : MemberInfo, _Type
{
	public static readonly MemberFilter FilterAttribute;

	public static readonly MemberFilter FilterName;

	public static readonly MemberFilter FilterNameIgnoreCase;

	public static readonly object Missing;

	public static readonly char Delimiter;

	public static readonly Type[] EmptyTypes;

	private static Binder defaultBinder;

	private const BindingFlags DefaultLookup = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

	internal const BindingFlags DeclaredOnlyLookup = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	internal RuntimeTypeHandle _impl;

	public override MemberTypes MemberType => (MemberTypes)0;

	public override Type DeclaringType => null;

	public virtual MethodBase DeclaringMethod => null;

	public override Type ReflectedType => null;

	public abstract Guid GUID { get; }

	public static Binder DefaultBinder => null;

	public abstract override Module Module { get; }

	public abstract Assembly Assembly { get; }

	public virtual RuntimeTypeHandle TypeHandle => default;

	public abstract string FullName { get; }

	public abstract string Namespace { get; }

	public abstract string AssemblyQualifiedName { get; }

	public abstract Type BaseType { get; }

	public bool IsNested => false;

	public TypeAttributes Attributes => TypeAttributes.NotPublic;

	public virtual GenericParameterAttributes GenericParameterAttributes => GenericParameterAttributes.None;

	public bool IsVisible => false;

	public bool IsNotPublic => false;

	public bool IsPublic => false;

	public bool IsNestedPublic => false;

	public bool IsNestedAssembly => false;

	public bool IsExplicitLayout => false;

	public bool IsClass => false;

	public bool IsInterface => false;

	public bool IsValueType => false;

	public bool IsAbstract => false;

	public bool IsSealed => false;

	public virtual bool IsEnum => false;

	public virtual bool IsSerializable => false;

	public bool IsArray => false;

	internal virtual bool IsSzArray => false;

	public virtual bool IsGenericType => false;

	public virtual bool IsGenericTypeDefinition => false;

	public virtual bool IsConstructedGenericType => false;

	public virtual bool IsGenericParameter => false;

	public virtual int GenericParameterPosition => 0;

	public virtual bool ContainsGenericParameters => false;

	public bool IsByRef => false;

	public bool IsPointer => false;

	public bool IsPrimitive => false;

	public bool IsCOMObject => false;

	public bool HasElementType => false;

	public bool IsContextful => false;

	public bool IsMarshalByRef => false;

	public virtual Type[] GenericTypeArguments => null;

	public abstract Type UnderlyingSystemType { get; }

	public virtual bool IsSZArray => false;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError)
	{
		return null;
	}

	public virtual Type MakePointerType()
	{
		return null;
	}

	public virtual Type MakeByRefType()
	{
		return null;
	}

	public virtual Type MakeArrayType()
	{
		return null;
	}

	public virtual Type MakeArrayType(int rank)
	{
		return null;
	}

	public static Type GetTypeFromCLSID(Guid clsid)
	{
		return null;
	}

	public static TypeCode GetTypeCode(Type type)
	{
		return TypeCode.Empty;
	}

	protected virtual TypeCode GetTypeCodeImpl()
	{
		return TypeCode.Empty;
	}

	private static void CreateBinder()
	{
	}

	public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

	public static RuntimeTypeHandle GetTypeHandle(object o)
	{
		return default;
	}

	public virtual int GetArrayRank()
	{
		return 0;
	}

	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public ConstructorInfo GetConstructor(Type[] types)
	{
		return null;
	}

	protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	public ConstructorInfo[] GetConstructors()
	{
		return null;
	}

	public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public MethodInfo GetMethod(string name, Type[] types)
	{
		return null;
	}

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr)
	{
		return null;
	}

	public MethodInfo GetMethod(string name)
	{
		return null;
	}

	protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	public MethodInfo[] GetMethods()
	{
		return null;
	}

	public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr);

	public abstract FieldInfo GetField(string name, BindingFlags bindingAttr);

	public FieldInfo GetField(string name)
	{
		return null;
	}

	public FieldInfo[] GetFields()
	{
		return null;
	}

	public abstract FieldInfo[] GetFields(BindingFlags bindingAttr);

	public Type GetInterface(string name)
	{
		return null;
	}

	public abstract Type GetInterface(string name, bool ignoreCase);

	public abstract Type[] GetInterfaces();

	public EventInfo GetEvent(string name)
	{
		return null;
	}

	public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr);

	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name, Type returnType, Type[] types)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name, Type returnType)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name)
	{
		return null;
	}

	protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

	public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr);

	public PropertyInfo[] GetProperties()
	{
		return null;
	}

	public abstract Type GetNestedType(string name, BindingFlags bindingAttr);

	public MemberInfo[] GetMember(string name)
	{
		return null;
	}

	public virtual MemberInfo[] GetMember(string name, BindingFlags bindingAttr)
	{
		return null;
	}

	public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
	{
		return null;
	}

	public virtual Type[] GetGenericParameterConstraints()
	{
		return null;
	}

	protected virtual bool IsValueTypeImpl()
	{
		return false;
	}

	protected abstract TypeAttributes GetAttributeFlagsImpl();

	protected abstract bool IsArrayImpl();

	protected abstract bool IsByRefImpl();

	protected abstract bool IsPointerImpl();

	protected abstract bool IsPrimitiveImpl();

	protected abstract bool IsCOMObjectImpl();

	public virtual Type MakeGenericType(params Type[] typeArguments)
	{
		return null;
	}

	protected virtual bool IsContextfulImpl()
	{
		return false;
	}

	protected virtual bool IsMarshalByRefImpl()
	{
		return false;
	}

	public abstract Type GetElementType();

	public virtual Type[] GetGenericArguments()
	{
		return null;
	}

	public virtual Type GetGenericTypeDefinition()
	{
		return null;
	}

	protected abstract bool HasElementTypeImpl();

	internal Type GetRootElementType()
	{
		return null;
	}

	public virtual string[] GetEnumNames()
	{
		return null;
	}

	public virtual Array GetEnumValues()
	{
		return null;
	}

	private Array GetEnumRawConstantValues()
	{
		return null;
	}

	private void GetEnumData(out string[] enumNames, out Array enumValues)
	{
		enumNames = null;
		enumValues = null;
	}

	public virtual Type GetEnumUnderlyingType()
	{
		return null;
	}

	public virtual bool IsEnumDefined(object value)
	{
		return false;
	}

	public virtual string GetEnumName(object value)
	{
		return null;
	}

	private static int BinarySearch(Array array, object value)
	{
		return 0;
	}

	internal static bool IsIntegerType(Type t)
	{
		return false;
	}

	public virtual bool IsSubclassOf(Type c)
	{
		return false;
	}

	public virtual bool IsInstanceOfType(object o)
	{
		return false;
	}

	public virtual bool IsAssignableFrom(Type c)
	{
		return false;
	}

	public virtual bool IsEquivalentTo(Type other)
	{
		return false;
	}

	internal bool ImplementInterface(Type ifaceType)
	{
		return false;
	}

	internal string FormatTypeName()
	{
		return null;
	}

	internal virtual string FormatTypeName(bool serialization)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public virtual bool Equals(Type o)
	{
		return false;
	}

	public static bool operator ==(Type left, Type right)
	{
		return false;
	}

	public static bool operator !=(Type left, Type right)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public new Type GetType()
	{
		return null;
	}

	private static Type internal_from_name(string name, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	public static Type GetType(string typeName)
	{
		return null;
	}

	public static Type GetType(string typeName, bool throwOnError)
	{
		return null;
	}

	public static Type GetType(string typeName, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	public static Type GetTypeFromHandle(RuntimeTypeHandle handle)
	{
		return null;
	}

	private static Type internal_from_handle(IntPtr handle)
	{
		return null;
	}
}
