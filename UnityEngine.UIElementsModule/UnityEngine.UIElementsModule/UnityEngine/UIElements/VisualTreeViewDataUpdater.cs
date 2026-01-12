using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200010A RID: 266
	public class VisualTreeViewDataUpdater : BaseVisualTreeUpdater
	{
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0003EA20 File Offset: 0x0003CC20
		public unsafe override ProfilerMarker profilerMarker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635205, XrefRangeEnd = 635209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeViewDataUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0003EA7C File Offset: 0x0003CC7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635209, XrefRangeEnd = 635217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeViewDataUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0003EAF4 File Offset: 0x0003CCF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635217, XrefRangeEnd = 635231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeViewDataUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0003EB44 File Offset: 0x0003CD44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 635246, RefRangeEnd = 635248, XrefRangeStart = 635231, XrefRangeEnd = 635246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateViewDataOnSubTree(VisualElement ve, bool enablePersistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enablePersistence;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeViewDataUpdater.NativeMethodInfoPtr_ValidateViewDataOnSubTree_Private_Void_VisualElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0003EBB0 File Offset: 0x0003CDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635248, XrefRangeEnd = 635253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PropagateToParents(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeViewDataUpdater.NativeMethodInfoPtr_PropagateToParents_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0003EC0C File Offset: 0x0003CE0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635253, XrefRangeEnd = 635267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeViewDataUpdater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeViewDataUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0003EC58 File Offset: 0x0003CE58
		// Note: this type is marked as 'beforefieldinit'.
		static VisualTreeViewDataUpdater()
		{
			Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualTreeViewDataUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr);
			VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_UpdateList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, "m_UpdateList");
			VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_ParentList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, "m_ParentList");
			VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, "m_Version");
			VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_LastVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, "m_LastVersion");
			VisualTreeViewDataUpdater.NativeFieldInfoPtr_s_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, "s_Description");
			VisualTreeViewDataUpdater.NativeFieldInfoPtr_s_ProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, "s_ProfilerMarker");
			VisualTreeViewDataUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, 100664830);
			VisualTreeViewDataUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, 100664831);
			VisualTreeViewDataUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, 100664832);
			VisualTreeViewDataUpdater.NativeMethodInfoPtr_ValidateViewDataOnSubTree_Private_Void_VisualElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, 100664833);
			VisualTreeViewDataUpdater.NativeMethodInfoPtr_PropagateToParents_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, 100664834);
			VisualTreeViewDataUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeViewDataUpdater>.NativeClassPtr, 100664835);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0003B4C4 File Offset: 0x000396C4
		public VisualTreeViewDataUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0003ED78 File Offset: 0x0003CF78
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x0003EDAC File Offset: 0x0003CFAC
		public unsafe HashSet<VisualElement> m_UpdateList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_UpdateList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_UpdateList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0003EDD4 File Offset: 0x0003CFD4
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x0003EE08 File Offset: 0x0003D008
		public unsafe HashSet<VisualElement> m_ParentList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_ParentList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_ParentList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0003EE30 File Offset: 0x0003D030
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x0003EE58 File Offset: 0x0003D058
		public unsafe uint m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0003EE7C File Offset: 0x0003D07C
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x0003EEA4 File Offset: 0x0003D0A4
		public unsafe uint m_LastVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_LastVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeViewDataUpdater.NativeFieldInfoPtr_m_LastVersion)) = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0003EEC8 File Offset: 0x0003D0C8
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x0003EEE8 File Offset: 0x0003D0E8
		public unsafe static string s_Description
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeViewDataUpdater.NativeFieldInfoPtr_s_Description, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeViewDataUpdater.NativeFieldInfoPtr_s_Description, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x0003EF00 File Offset: 0x0003D100
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x0003EF1E File Offset: 0x0003D11E
		public unsafe static ProfilerMarker s_ProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeViewDataUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeViewDataUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeFieldInfoPtr_m_UpdateList;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeFieldInfoPtr_m_ParentList;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeFieldInfoPtr_m_LastVersion;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeFieldInfoPtr_s_Description;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeFieldInfoPtr_s_ProfilerMarker;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeMethodInfoPtr_ValidateViewDataOnSubTree_Private_Void_VisualElement_Boolean_0;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeMethodInfoPtr_PropagateToParents_Private_Void_VisualElement_0;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
