using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x02000146 RID: 326
	public sealed class SpanDebugView<T> : Object
	{
		// Token: 0x060010C4 RID: 4292 RVA: 0x000651F4 File Offset: 0x000633F4
		// Note: this type is marked as 'beforefieldinit'.
		static SpanDebugView()
		{
			Il2CppClassPointerStore<SpanDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "SpanDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpanDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0000215C File Offset: 0x0000035C
		public SpanDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
