using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200010C RID: 268
	public class VisualTreeBindingsUpdater : BaseVisualTreeHierarchyTrackerUpdater
	{
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0003EFC4 File Offset: 0x0003D1C4
		public unsafe override ProfilerMarker profilerMarker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635267, XrefRangeEnd = 635271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeBindingsUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0003F020 File Offset: 0x0003D220
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 635289, RefRangeEnd = 635293, XrefRangeStart = 635271, XrefRangeEnd = 635289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IBinding GetBindingObjectFromElement(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_GetBindingObjectFromElement_Private_IBinding_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBinding>(intPtr3) : null;
			}
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0003F090 File Offset: 0x0003D290
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 635300, RefRangeEnd = 635302, XrefRangeStart = 635293, XrefRangeEnd = 635300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartTracking(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_StartTracking_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0003F0EC File Offset: 0x0003D2EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 635309, RefRangeEnd = 635312, XrefRangeStart = 635302, XrefRangeEnd = 635309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopTracking(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_StopTracking_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x0003F148 File Offset: 0x0003D348
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe Dictionary<Object, Object> temporaryObjectCache
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_get_temporaryObjectCache_Public_get_Dictionary_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<Object, Object>>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0003F1A0 File Offset: 0x0003D3A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635312, XrefRangeEnd = 635321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBinding GetAdditionalBinding(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_GetAdditionalBinding_Public_Static_IBinding_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBinding>(intPtr3) : null;
			}
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0003F200 File Offset: 0x0003D400
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 635334, RefRangeEnd = 635336, XrefRangeStart = 635321, XrefRangeEnd = 635334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartTrackingRecursive(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_StartTrackingRecursive_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0003F25C File Offset: 0x0003D45C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635348, RefRangeEnd = 635349, XrefRangeStart = 635336, XrefRangeEnd = 635348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopTrackingRecursive(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_StopTrackingRecursive_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0003F2B8 File Offset: 0x0003D4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635349, XrefRangeEnd = 635362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref versionChangeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeBindingsUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0003F330 File Offset: 0x0003D530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635362, XrefRangeEnd = 635363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnHierarchyChange(VisualElement ve, HierarchyChangeType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeBindingsUpdater.NativeMethodInfoPtr_OnHierarchyChange_Protected_Virtual_Void_VisualElement_HierarchyChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0003F3A8 File Offset: 0x0003D5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635363, XrefRangeEnd = 635367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long CurrentTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_CurrentTime_Private_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0003F3EC File Offset: 0x0003D5EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635403, RefRangeEnd = 635404, XrefRangeStart = 635367, XrefRangeEnd = 635403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformTrackingOperations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_PerformTrackingOperations_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0003F430 File Offset: 0x0003D630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635404, XrefRangeEnd = 635487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeBindingsUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0003F480 File Offset: 0x0003D680
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635543, RefRangeEnd = 635544, XrefRangeStart = 635487, XrefRangeEnd = 635543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateBindings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr_UpdateBindings_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0003F4C4 File Offset: 0x0003D6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635544, XrefRangeEnd = 635582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeBindingsUpdater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeBindingsUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0003F510 File Offset: 0x0003D710
		// Note: this type is marked as 'beforefieldinit'.
		static VisualTreeBindingsUpdater()
		{
			Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualTreeBindingsUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr);
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_BindingRequestObjectVEPropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "s_BindingRequestObjectVEPropertyName");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_AdditionalBindingObjectVEPropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "s_AdditionalBindingObjectVEPropertyName");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "s_Description");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_ProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "s_ProfilerMarker");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_ProfilerBindingRequestsMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "s_ProfilerBindingRequestsMarker");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_MarkerUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "s_MarkerUpdate");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_MarkerPoll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "s_MarkerPoll");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "<disableBindingsThrottling>k__BackingField");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsWithBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "m_ElementsWithBindings");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToAdd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "m_ElementsToAdd");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToRemove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "m_ElementsToRemove");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_LastUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "m_LastUpdateTime");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToBind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "m_ElementsToBind");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_field_Private_Dictionary_2_Object_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "<temporaryObjectCache>k__BackingField");
			VisualTreeBindingsUpdater.NativeFieldInfoPtr_updatedBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, "updatedBindings");
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664838);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_GetBindingObjectFromElement_Private_IBinding_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664839);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_StartTracking_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664840);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_StopTracking_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664841);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_get_temporaryObjectCache_Public_get_Dictionary_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664842);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_GetAdditionalBinding_Public_Static_IBinding_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664843);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_StartTrackingRecursive_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664844);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_StopTrackingRecursive_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664845);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664846);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_OnHierarchyChange_Protected_Virtual_Void_VisualElement_HierarchyChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664847);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_CurrentTime_Private_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664848);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_PerformTrackingOperations_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664849);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664850);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr_UpdateBindings_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664851);
			VisualTreeBindingsUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeBindingsUpdater>.NativeClassPtr, 100664852);
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0003F798 File Offset: 0x0003D998
		public VisualTreeBindingsUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x0003F7A4 File Offset: 0x0003D9A4
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x0003F7C2 File Offset: 0x0003D9C2
		public unsafe static PropertyName s_BindingRequestObjectVEPropertyName
		{
			get
			{
				PropertyName propertyName;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_BindingRequestObjectVEPropertyName, (void*)(&propertyName));
				return propertyName;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_BindingRequestObjectVEPropertyName, (void*)(&value));
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0003F7D4 File Offset: 0x0003D9D4
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x0003F7F2 File Offset: 0x0003D9F2
		public unsafe static PropertyName s_AdditionalBindingObjectVEPropertyName
		{
			get
			{
				PropertyName propertyName;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_AdditionalBindingObjectVEPropertyName, (void*)(&propertyName));
				return propertyName;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_AdditionalBindingObjectVEPropertyName, (void*)(&value));
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0003F804 File Offset: 0x0003DA04
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x0003F824 File Offset: 0x0003DA24
		public unsafe static string s_Description
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_Description, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_Description, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0003F83C File Offset: 0x0003DA3C
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x0003F85A File Offset: 0x0003DA5A
		public unsafe static ProfilerMarker s_ProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0003F86C File Offset: 0x0003DA6C
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x0003F88A File Offset: 0x0003DA8A
		public unsafe static ProfilerMarker s_ProfilerBindingRequestsMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_ProfilerBindingRequestsMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_ProfilerBindingRequestsMarker, (void*)(&value));
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0003F89C File Offset: 0x0003DA9C
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x0003F8BA File Offset: 0x0003DABA
		public unsafe static ProfilerMarker s_MarkerUpdate
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_MarkerUpdate, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_MarkerUpdate, (void*)(&value));
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0003F8CC File Offset: 0x0003DACC
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x0003F8EA File Offset: 0x0003DAEA
		public unsafe static ProfilerMarker s_MarkerPoll
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_MarkerPoll, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_s_MarkerPoll, (void*)(&value));
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x0003F8FC File Offset: 0x0003DAFC
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x0003F91A File Offset: 0x0003DB1A
		public unsafe static bool field_Private_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeBindingsUpdater.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0003F92C File Offset: 0x0003DB2C
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x0003F960 File Offset: 0x0003DB60
		public unsafe HashSet<VisualElement> m_ElementsWithBindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsWithBindings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsWithBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0003F988 File Offset: 0x0003DB88
		// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x0003F9BC File Offset: 0x0003DBBC
		public unsafe HashSet<VisualElement> m_ElementsToAdd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToAdd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToAdd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x0003F9E4 File Offset: 0x0003DBE4
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x0003FA18 File Offset: 0x0003DC18
		public unsafe HashSet<VisualElement> m_ElementsToRemove
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToRemove);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToRemove), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0003FA40 File Offset: 0x0003DC40
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x0003FA68 File Offset: 0x0003DC68
		public unsafe long m_LastUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_LastUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_LastUpdateTime)) = value;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0003FA8C File Offset: 0x0003DC8C
		// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x0003FAC0 File Offset: 0x0003DCC0
		public unsafe HashSet<VisualElement> m_ElementsToBind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToBind);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_m_ElementsToBind), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0003FAE8 File Offset: 0x0003DCE8
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x0003FB1C File Offset: 0x0003DD1C
		public unsafe Dictionary<Object, Object> field_Private_Dictionary_2_Object_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_field_Private_Dictionary_2_Object_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_field_Private_Dictionary_2_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x0003FB44 File Offset: 0x0003DD44
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x0003FB78 File Offset: 0x0003DD78
		public unsafe List<IBinding> updatedBindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_updatedBindings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IBinding>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeBindingsUpdater.NativeFieldInfoPtr_updatedBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x00003789 File Offset: 0x00001989
		public static bool disableBindingsThrottling
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0003FBA0 File Offset: 0x0003DDA0
		public static void SetAdditionalBinding(VisualElement ve, IBinding b)
		{
			IBinding additionalBinding = VisualTreeBindingsUpdater.GetAdditionalBinding(ve);
			if (additionalBinding != null)
			{
				additionalBinding.Release();
			}
			ve.SetProperty(VisualTreeBindingsUpdater.s_AdditionalBindingObjectVEPropertyName, b);
			ve.IncrementVersion(VersionChangeType.Bindings);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0003FBD6 File Offset: 0x0003DDD6
		public static void ClearAdditionalBinding(VisualElement ve)
		{
			VisualTreeBindingsUpdater.SetAdditionalBinding(ve, null);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00003789 File Offset: 0x00001989
		public static void AddBindingRequest(VisualElement ve, IBindingRequest req)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00003789 File Offset: 0x00001989
		public static void RemoveBindingRequest(VisualElement ve, IBindingRequest req)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00003789 File Offset: 0x00001989
		public static void ClearBindingRequests(VisualElement ve)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0003FBE4 File Offset: 0x0003DDE4
		public static bool ShouldThrottle(long startTime)
		{
			return !VisualTreeBindingsUpdater.disableBindingsThrottling && VisualTreeBindingsUpdater.CurrentTime() - startTime < 100L;
		}

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeFieldInfoPtr_s_BindingRequestObjectVEPropertyName;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeFieldInfoPtr_s_AdditionalBindingObjectVEPropertyName;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeFieldInfoPtr_s_Description;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeFieldInfoPtr_s_ProfilerMarker;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeFieldInfoPtr_s_ProfilerBindingRequestsMarker;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerUpdate;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerPoll;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeFieldInfoPtr_m_ElementsWithBindings;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeFieldInfoPtr_m_ElementsToAdd;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeFieldInfoPtr_m_ElementsToRemove;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeFieldInfoPtr_m_LastUpdateTime;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeFieldInfoPtr_m_ElementsToBind;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Object_Object_0;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeFieldInfoPtr_updatedBindings;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0;

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeMethodInfoPtr_GetBindingObjectFromElement_Private_IBinding_VisualElement_0;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeMethodInfoPtr_StartTracking_Private_Void_VisualElement_0;

		// Token: 0x04000921 RID: 2337
		private static readonly IntPtr NativeMethodInfoPtr_StopTracking_Private_Void_VisualElement_0;

		// Token: 0x04000922 RID: 2338
		private static readonly IntPtr NativeMethodInfoPtr_get_temporaryObjectCache_Public_get_Dictionary_2_Object_Object_0;

		// Token: 0x04000923 RID: 2339
		private static readonly IntPtr NativeMethodInfoPtr_GetAdditionalBinding_Public_Static_IBinding_VisualElement_0;

		// Token: 0x04000924 RID: 2340
		private static readonly IntPtr NativeMethodInfoPtr_StartTrackingRecursive_Private_Void_VisualElement_0;

		// Token: 0x04000925 RID: 2341
		private static readonly IntPtr NativeMethodInfoPtr_StopTrackingRecursive_Private_Void_VisualElement_0;

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeMethodInfoPtr_OnHierarchyChange_Protected_Virtual_Void_VisualElement_HierarchyChangeType_0;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeMethodInfoPtr_CurrentTime_Private_Static_Int64_0;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeMethodInfoPtr_PerformTrackingOperations_Public_Void_0;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBindings_Private_Void_0;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200010D RID: 269
		public class RequestObjectListPool : ObjectListPool<IBindingRequest>
		{
		}
	}
}
