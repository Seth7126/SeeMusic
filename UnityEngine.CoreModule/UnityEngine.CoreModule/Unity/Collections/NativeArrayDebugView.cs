using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x02000078 RID: 120
	public sealed class NativeArrayDebugView<T> : Object where T : new()
	{
		// Token: 0x06000254 RID: 596 RVA: 0x00008DBC File Offset: 0x00006FBC
		// Note: this type is marked as 'beforefieldinit'.
		static NativeArrayDebugView()
		{
			Il2CppClassPointerStore<NativeArrayDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeArrayDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeArrayDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000039F2 File Offset: 0x00001BF2
		public NativeArrayDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
