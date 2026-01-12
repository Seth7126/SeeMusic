using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x0200019F RID: 415
	public sealed class VolumeStack : Object
	{
		// Token: 0x06001311 RID: 4881 RVA: 0x0005D978 File Offset: 0x0005BB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939357, XrefRangeEnd = 939366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeStack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeStack.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0005D9C4 File Offset: 0x0005BBC4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 939415, RefRangeEnd = 939419, XrefRangeStart = 939366, XrefRangeEnd = 939415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reload(List<VolumeComponent> componentDefaultStates)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentDefaultStates);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeStack.NativeMethodInfoPtr_Reload_Internal_Void_List_1_VolumeComponent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0005DA20 File Offset: 0x0005BC20
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 939425, RefRangeEnd = 939448, XrefRangeStart = 939419, XrefRangeEnd = 939425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetComponent<T>() where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeStack.MethodInfoStoreGeneric_GetComponent_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0005DA70 File Offset: 0x0005BC70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 939451, RefRangeEnd = 939453, XrefRangeStart = 939448, XrefRangeEnd = 939451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeComponent GetComponent(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeStack.NativeMethodInfoPtr_GetComponent_Public_VolumeComponent_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeComponent>(intPtr3) : null;
			}
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0005DAE0 File Offset: 0x0005BCE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 939481, RefRangeEnd = 939485, XrefRangeStart = 939453, XrefRangeEnd = 939481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeStack.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0005DB24 File Offset: 0x0005BD24
		// Note: this type is marked as 'beforefieldinit'.
		static VolumeStack()
		{
			Il2CppClassPointerStore<VolumeStack>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "VolumeStack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr);
			VolumeStack.NativeFieldInfoPtr_components = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, "components");
			VolumeStack.NativeFieldInfoPtr_defaultParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, "defaultParameters");
			VolumeStack.NativeFieldInfoPtr_requiresReset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, "requiresReset");
			VolumeStack.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, 100665367);
			VolumeStack.NativeMethodInfoPtr_Reload_Internal_Void_List_1_VolumeComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, 100665368);
			VolumeStack.NativeMethodInfoPtr_GetComponent_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, 100665369);
			VolumeStack.NativeMethodInfoPtr_GetComponent_Public_VolumeComponent_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, 100665370);
			VolumeStack.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeStack>.NativeClassPtr, 100665371);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public VolumeStack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x0005DBF4 File Offset: 0x0005BDF4
		// (set) Token: 0x06001319 RID: 4889 RVA: 0x0005DC28 File Offset: 0x0005BE28
		public unsafe Dictionary<Type, VolumeComponent> components
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeStack.NativeFieldInfoPtr_components);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, VolumeComponent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeStack.NativeFieldInfoPtr_components), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x0005DC50 File Offset: 0x0005BE50
		// (set) Token: 0x0600131B RID: 4891 RVA: 0x0005DC84 File Offset: 0x0005BE84
		public unsafe Il2CppReferenceArray<ValueTuple<VolumeParameter, VolumeParameter>> defaultParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeStack.NativeFieldInfoPtr_defaultParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ValueTuple<VolumeParameter, VolumeParameter>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeStack.NativeFieldInfoPtr_defaultParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x0005DCAC File Offset: 0x0005BEAC
		// (set) Token: 0x0600131D RID: 4893 RVA: 0x0005DCD4 File Offset: 0x0005BED4
		public unsafe bool requiresReset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeStack.NativeFieldInfoPtr_requiresReset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeStack.NativeFieldInfoPtr_requiresReset)) = value;
			}
		}

		// Token: 0x04000DE6 RID: 3558
		private static readonly IntPtr NativeFieldInfoPtr_components;

		// Token: 0x04000DE7 RID: 3559
		private static readonly IntPtr NativeFieldInfoPtr_defaultParameters;

		// Token: 0x04000DE8 RID: 3560
		private static readonly IntPtr NativeFieldInfoPtr_requiresReset;

		// Token: 0x04000DE9 RID: 3561
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000DEA RID: 3562
		private static readonly IntPtr NativeMethodInfoPtr_Reload_Internal_Void_List_1_VolumeComponent_0;

		// Token: 0x04000DEB RID: 3563
		private static readonly IntPtr NativeMethodInfoPtr_GetComponent_Public_T_0;

		// Token: 0x04000DEC RID: 3564
		private static readonly IntPtr NativeMethodInfoPtr_GetComponent_Public_VolumeComponent_Type_0;

		// Token: 0x04000DED RID: 3565
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x020001A0 RID: 416
		private sealed class MethodInfoStoreGeneric_GetComponent_Public_T_0<T>
		{
			// Token: 0x04000DEE RID: 3566
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeStack.NativeMethodInfoPtr_GetComponent_Public_T_0, Il2CppClassPointerStore<VolumeStack>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
