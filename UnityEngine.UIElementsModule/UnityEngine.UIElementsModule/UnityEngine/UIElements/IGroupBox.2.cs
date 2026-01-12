using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000038 RID: 56
	public class IGroupBox<T> : Il2CppObjectBase
	{
		// Token: 0x06000270 RID: 624 RVA: 0x0000CE84 File Offset: 0x0000B084
		// Note: this type is marked as 'beforefieldinit'.
		static IGroupBox()
		{
			Il2CppClassPointerStore<IGroupBox<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IGroupBox`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IGroupBox(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
