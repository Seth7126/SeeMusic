using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x02000113 RID: 275
	public sealed class LazyDebugView<T> : Object
	{
		// Token: 0x06000E45 RID: 3653 RVA: 0x000558C8 File Offset: 0x00053AC8
		// Note: this type is marked as 'beforefieldinit'.
		static LazyDebugView()
		{
			Il2CppClassPointerStore<LazyDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "LazyDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LazyDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0000215C File Offset: 0x0000035C
		public LazyDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
