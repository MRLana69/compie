using System.Reflection;

namespace System;

[Serializable]
public delegate Assembly ResolveEventHandler(object sender, ResolveEventArgs args);
