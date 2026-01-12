using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000286 RID: 646
	public class IStyleValue<T> : Il2CppObjectBase
	{
		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x060022EF RID: 8943 RVA: 0x000A4D14 File Offset: 0x000A2F14
		public unsafe virtual T value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStyleValue<T>.NativeMethodInfoPtr_get_value_Public_Abstract_Virtual_New_get_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x060022F0 RID: 8944 RVA: 0x000A4D6C File Offset: 0x000A2F6C
		public unsafe virtual StyleKeyword keyword
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStyleValue<T>.NativeMethodInfoPtr_get_keyword_Public_Abstract_Virtual_New_get_StyleKeyword_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000A4DC8 File Offset: 0x000A2FC8
		// Note: this type is marked as 'beforefieldinit'.
		static IStyleValue()
		{
			Il2CppClassPointerStore<IStyleValue<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IStyleValue`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IStyleValue<T>.NativeMethodInfoPtr_get_value_Public_Abstract_Virtual_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStyleValue<T>>.NativeClassPtr, 100667394);
			IStyleValue<T>.NativeMethodInfoPtr_get_keyword_Public_Abstract_Virtual_New_get_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStyleValue<T>>.NativeClassPtr, 100667395);
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IStyleValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001824 RID: 6180
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Abstract_Virtual_New_get_T_0;

		// Token: 0x04001825 RID: 6181
		private static readonly IntPtr NativeMethodInfoPtr_get_keyword_Public_Abstract_Virtual_New_get_StyleKeyword_0;
	}
}
