namespace System.Reflection;

[Serializable]
public delegate bool MemberFilter(MemberInfo m, object filterCriteria);
