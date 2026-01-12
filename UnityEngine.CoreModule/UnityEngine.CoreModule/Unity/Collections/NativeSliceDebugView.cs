using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x0200007F RID: 127
	public sealed class NativeSliceDebugView<T> : Object where T : new()
	{
		// Token: 0x06000289 RID: 649 RVA: 0x00009FB8 File Offset: 0x000081B8
		// Note: this type is marked as 'beforefieldinit'.
		static NativeSliceDebugView()
		{
			Il2CppClassPointerStore<NativeSliceDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeSliceDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeSliceDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x000039F2 File Offset: 0x00001BF2
		public NativeSliceDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
