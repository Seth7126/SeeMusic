using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000DD RID: 221
	public sealed class CollectionDebuggerProxy<T> : Object
	{
		// Token: 0x060009A3 RID: 2467 RVA: 0x00032A30 File Offset: 0x00030C30
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionDebuggerProxy()
		{
			Il2CppClassPointerStore<CollectionDebuggerProxy<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "CollectionDebuggerProxy`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionDebuggerProxy<T>>.NativeClassPtr);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0000257C File Offset: 0x0000077C
		public CollectionDebuggerProxy(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
