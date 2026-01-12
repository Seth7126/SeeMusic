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
	// Token: 0x02000196 RID: 406
	public sealed class VolumeProfile : ScriptableObject
	{
		// Token: 0x060012EA RID: 4842 RVA: 0x0005CBAC File Offset: 0x0005ADAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939163, XrefRangeEnd = 939182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0005CBF0 File Offset: 0x0005ADF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939182, XrefRangeEnd = 939194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_OnDisable_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0005CC34 File Offset: 0x0005AE34
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0005CC78 File Offset: 0x0005AE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939194, XrefRangeEnd = 939200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Add<T>(bool overrides = false) where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref overrides;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.MethodInfoStoreGeneric_Add_Public_T_Boolean_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0005CCD8 File Offset: 0x0005AED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 939209, RefRangeEnd = 939210, XrefRangeStart = 939200, XrefRangeEnd = 939209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeComponent Add(Type type, bool overrides = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_Add_Public_VolumeComponent_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeComponent>(intPtr3) : null;
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0005CD58 File Offset: 0x0005AF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939210, XrefRangeEnd = 939215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove<T>() where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.MethodInfoStoreGeneric_Remove_Public_Void_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0005CD9C File Offset: 0x0005AF9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 939228, RefRangeEnd = 939229, XrefRangeStart = 939215, XrefRangeEnd = 939228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_Remove_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0005CDF8 File Offset: 0x0005AFF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939229, XrefRangeEnd = 939234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Has<T>() where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.MethodInfoStoreGeneric_Has_Public_Boolean_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0005CE48 File Offset: 0x0005B048
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 939249, RefRangeEnd = 939251, XrefRangeStart = 939234, XrefRangeEnd = 939249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Has(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_Has_Public_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0005CEB0 File Offset: 0x0005B0B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939251, XrefRangeEnd = 939262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSubclassOf(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_HasSubclassOf_Public_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0005CF18 File Offset: 0x0005B118
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 939266, RefRangeEnd = 939271, XrefRangeStart = 939262, XrefRangeEnd = 939266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGet<T>(out T component) where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref component;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.MethodInfoStoreGeneric_TryGet_Public_Boolean_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(T).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					component = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0005CFCC File Offset: 0x0005B1CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939271, XrefRangeEnd = 939292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGet<T>(Type type, out T component) where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref component;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.MethodInfoStoreGeneric_TryGet_Public_Boolean_Type_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				component = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0005D098 File Offset: 0x0005B298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939292, XrefRangeEnd = 939309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetSubclassOf<T>(Type type, out T component) where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref component;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.MethodInfoStoreGeneric_TryGetSubclassOf_Public_Boolean_Type_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				component = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0005D164 File Offset: 0x0005B364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939309, XrefRangeEnd = 939326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetAllSubclassOf<T>(Type type, List<T> result) where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.MethodInfoStoreGeneric_TryGetAllSubclassOf_Public_Boolean_Type_List_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0005D1E4 File Offset: 0x0005B3E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939326, XrefRangeEnd = 939331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0005D234 File Offset: 0x0005B434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939331, XrefRangeEnd = 939337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetComponentListHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_GetComponentListHashCode_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0005D284 File Offset: 0x0005B484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939337, XrefRangeEnd = 939348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Sanitize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr_Sanitize_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0005D2C8 File Offset: 0x0005B4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939348, XrefRangeEnd = 939357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeProfile()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0005D314 File Offset: 0x0005B514
		// Note: this type is marked as 'beforefieldinit'.
		static VolumeProfile()
		{
			Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "VolumeProfile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr);
			VolumeProfile.NativeFieldInfoPtr_components = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, "components");
			VolumeProfile.NativeFieldInfoPtr_isDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, "isDirty");
			VolumeProfile.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665346);
			VolumeProfile.NativeMethodInfoPtr_OnDisable_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665347);
			VolumeProfile.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665348);
			VolumeProfile.NativeMethodInfoPtr_Add_Public_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665349);
			VolumeProfile.NativeMethodInfoPtr_Add_Public_VolumeComponent_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665350);
			VolumeProfile.NativeMethodInfoPtr_Remove_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665351);
			VolumeProfile.NativeMethodInfoPtr_Remove_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665352);
			VolumeProfile.NativeMethodInfoPtr_Has_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665353);
			VolumeProfile.NativeMethodInfoPtr_Has_Public_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665354);
			VolumeProfile.NativeMethodInfoPtr_HasSubclassOf_Public_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665355);
			VolumeProfile.NativeMethodInfoPtr_TryGet_Public_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665356);
			VolumeProfile.NativeMethodInfoPtr_TryGet_Public_Boolean_Type_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665357);
			VolumeProfile.NativeMethodInfoPtr_TryGetSubclassOf_Public_Boolean_Type_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665358);
			VolumeProfile.NativeMethodInfoPtr_TryGetAllSubclassOf_Public_Boolean_Type_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665359);
			VolumeProfile.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665360);
			VolumeProfile.NativeMethodInfoPtr_GetComponentListHashCode_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665361);
			VolumeProfile.NativeMethodInfoPtr_Sanitize_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665362);
			VolumeProfile.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, 100665363);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0000C200 File Offset: 0x0000A400
		public VolumeProfile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x0005D4D4 File Offset: 0x0005B6D4
		// (set) Token: 0x060012FF RID: 4863 RVA: 0x0005D508 File Offset: 0x0005B708
		public unsafe List<VolumeComponent> components
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeProfile.NativeFieldInfoPtr_components);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VolumeComponent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeProfile.NativeFieldInfoPtr_components), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x0005D530 File Offset: 0x0005B730
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x0005D558 File Offset: 0x0005B758
		public unsafe bool isDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeProfile.NativeFieldInfoPtr_isDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeProfile.NativeFieldInfoPtr_isDirty)) = value;
			}
		}

		// Token: 0x04000DC7 RID: 3527
		private static readonly IntPtr NativeFieldInfoPtr_components;

		// Token: 0x04000DC8 RID: 3528
		private static readonly IntPtr NativeFieldInfoPtr_isDirty;

		// Token: 0x04000DC9 RID: 3529
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000DCA RID: 3530
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Internal_Void_0;

		// Token: 0x04000DCB RID: 3531
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000DCC RID: 3532
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_T_Boolean_0;

		// Token: 0x04000DCD RID: 3533
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_VolumeComponent_Type_Boolean_0;

		// Token: 0x04000DCE RID: 3534
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_0;

		// Token: 0x04000DCF RID: 3535
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_Type_0;

		// Token: 0x04000DD0 RID: 3536
		private static readonly IntPtr NativeMethodInfoPtr_Has_Public_Boolean_0;

		// Token: 0x04000DD1 RID: 3537
		private static readonly IntPtr NativeMethodInfoPtr_Has_Public_Boolean_Type_0;

		// Token: 0x04000DD2 RID: 3538
		private static readonly IntPtr NativeMethodInfoPtr_HasSubclassOf_Public_Boolean_Type_0;

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeMethodInfoPtr_TryGet_Public_Boolean_byref_T_0;

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeMethodInfoPtr_TryGet_Public_Boolean_Type_byref_T_0;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeMethodInfoPtr_TryGetSubclassOf_Public_Boolean_Type_byref_T_0;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeMethodInfoPtr_TryGetAllSubclassOf_Public_Boolean_Type_List_1_T_0;

		// Token: 0x04000DD7 RID: 3543
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000DD8 RID: 3544
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentListHashCode_Internal_Int32_0;

		// Token: 0x04000DD9 RID: 3545
		private static readonly IntPtr NativeMethodInfoPtr_Sanitize_Internal_Void_0;

		// Token: 0x04000DDA RID: 3546
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000197 RID: 407
		[ObfuscatedName("UnityEngine.Rendering.VolumeProfile/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique : Object
		{
			// Token: 0x06001302 RID: 4866 RVA: 0x0005D57C File Offset: 0x0005B77C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001303 RID: 4867 RVA: 0x0005D5C8 File Offset: 0x0005B7C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939159, XrefRangeEnd = 939163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _OnEnable_b__2_0(VolumeComponent x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeMethodInfoPtr__OnEnable_b__2_0_Internal_Boolean_VolumeComponent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001304 RID: 4868 RVA: 0x0005D630 File Offset: 0x0005B830
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique()
			{
				Il2CppClassPointerStore<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>.NativeClassPtr);
				VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>.NativeClassPtr, "<>9");
				VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>.NativeClassPtr, "<>9__2_0");
				VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>.NativeClassPtr, 100665365);
				VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeMethodInfoPtr__OnEnable_b__2_0_Internal_Boolean_VolumeComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>.NativeClassPtr, 100665366);
			}

			// Token: 0x06001305 RID: 4869 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000541 RID: 1345
			// (get) Token: 0x06001306 RID: 4870 RVA: 0x0005D6AC File Offset: 0x0005B8AC
			// (set) Token: 0x06001307 RID: 4871 RVA: 0x0005D6D7 File Offset: 0x0005B8D7
			public unsafe static VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000542 RID: 1346
			// (get) Token: 0x06001308 RID: 4872 RVA: 0x0005D6EC File Offset: 0x0005B8EC
			// (set) Token: 0x06001309 RID: 4873 RVA: 0x0005D717 File Offset: 0x0005B917
			public unsafe static Predicate<VolumeComponent> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<VolumeComponent>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VolumeProfile.ObjectCompilerGeneratedNPrivateSealedObPr1VoUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000DDB RID: 3547
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000DDC RID: 3548
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x04000DDD RID: 3549
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000DDE RID: 3550
			private static readonly IntPtr NativeMethodInfoPtr__OnEnable_b__2_0_Internal_Boolean_VolumeComponent_0;
		}

		// Token: 0x02000198 RID: 408
		private sealed class MethodInfoStoreGeneric_Add_Public_T_Boolean_0<T>
		{
			// Token: 0x04000DDF RID: 3551
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeProfile.NativeMethodInfoPtr_Add_Public_T_Boolean_0, Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000199 RID: 409
		private sealed class MethodInfoStoreGeneric_Remove_Public_Void_0<T>
		{
			// Token: 0x04000DE0 RID: 3552
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeProfile.NativeMethodInfoPtr_Remove_Public_Void_0, Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200019A RID: 410
		private sealed class MethodInfoStoreGeneric_Has_Public_Boolean_0<T>
		{
			// Token: 0x04000DE1 RID: 3553
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeProfile.NativeMethodInfoPtr_Has_Public_Boolean_0, Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200019B RID: 411
		private sealed class MethodInfoStoreGeneric_TryGet_Public_Boolean_byref_T_0<T>
		{
			// Token: 0x04000DE2 RID: 3554
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeProfile.NativeMethodInfoPtr_TryGet_Public_Boolean_byref_T_0, Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200019C RID: 412
		private sealed class MethodInfoStoreGeneric_TryGet_Public_Boolean_Type_byref_T_0<T>
		{
			// Token: 0x04000DE3 RID: 3555
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeProfile.NativeMethodInfoPtr_TryGet_Public_Boolean_Type_byref_T_0, Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200019D RID: 413
		private sealed class MethodInfoStoreGeneric_TryGetSubclassOf_Public_Boolean_Type_byref_T_0<T>
		{
			// Token: 0x04000DE4 RID: 3556
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeProfile.NativeMethodInfoPtr_TryGetSubclassOf_Public_Boolean_Type_byref_T_0, Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200019E RID: 414
		private sealed class MethodInfoStoreGeneric_TryGetAllSubclassOf_Public_Boolean_Type_List_1_T_0<T>
		{
			// Token: 0x04000DE5 RID: 3557
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeProfile.NativeMethodInfoPtr_TryGetAllSubclassOf_Public_Boolean_Type_List_1_T_0, Il2CppClassPointerStore<VolumeProfile>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
