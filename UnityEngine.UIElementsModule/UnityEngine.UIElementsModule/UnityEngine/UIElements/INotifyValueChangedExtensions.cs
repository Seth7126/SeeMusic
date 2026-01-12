using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x0200014F RID: 335
	public static class INotifyValueChangedExtensions : Object
	{
		// Token: 0x06001157 RID: 4439 RVA: 0x000559C0 File Offset: 0x00053BC0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 640753, RefRangeEnd = 640757, XrefRangeStart = 640751, XrefRangeEnd = 640753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RegisterValueChangedCallback<T>(this INotifyValueChanged<T> control, EventCallback<ChangeEvent<T>> callback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(control);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(INotifyValueChangedExtensions.MethodInfoStoreGeneric_RegisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x00055A30 File Offset: 0x00053C30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 640759, RefRangeEnd = 640760, XrefRangeStart = 640757, XrefRangeEnd = 640759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnregisterValueChangedCallback<T>(this INotifyValueChanged<T> control, EventCallback<ChangeEvent<T>> callback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(control);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(INotifyValueChangedExtensions.MethodInfoStoreGeneric_UnregisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00055AA0 File Offset: 0x00053CA0
		// Note: this type is marked as 'beforefieldinit'.
		static INotifyValueChangedExtensions()
		{
			Il2CppClassPointerStore<INotifyValueChangedExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "INotifyValueChangedExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<INotifyValueChangedExtensions>.NativeClassPtr);
			INotifyValueChangedExtensions.NativeMethodInfoPtr_RegisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INotifyValueChangedExtensions>.NativeClassPtr, 100665371);
			INotifyValueChangedExtensions.NativeMethodInfoPtr_UnregisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INotifyValueChangedExtensions>.NativeClassPtr, 100665372);
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x000022B4 File Offset: 0x000004B4
		public INotifyValueChangedExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C44 RID: 3140
		private static readonly IntPtr NativeMethodInfoPtr_RegisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0;

		// Token: 0x04000C45 RID: 3141
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0;

		// Token: 0x02000150 RID: 336
		private sealed class MethodInfoStoreGeneric_RegisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0<T>
		{
			// Token: 0x04000C46 RID: 3142
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(INotifyValueChangedExtensions.NativeMethodInfoPtr_RegisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0, Il2CppClassPointerStore<INotifyValueChangedExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000151 RID: 337
		private sealed class MethodInfoStoreGeneric_UnregisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0<T>
		{
			// Token: 0x04000C47 RID: 3143
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(INotifyValueChangedExtensions.NativeMethodInfoPtr_UnregisterValueChangedCallback_Public_Static_Boolean_INotifyValueChanged_1_T_EventCallback_1_ChangeEvent_1_T_0, Il2CppClassPointerStore<INotifyValueChangedExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
