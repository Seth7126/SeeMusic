using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x020000FE RID: 254
	public class VisualTreeStyleUpdater : BaseVisualTreeUpdater
	{
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x0003C040 File Offset: 0x0003A240
		public unsafe override ProfilerMarker profilerMarker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634412, XrefRangeEnd = 634416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeStyleUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0003C09C File Offset: 0x0003A29C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634416, XrefRangeEnd = 634423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeStyleUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0003C114 File Offset: 0x0003A314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634423, XrefRangeEnd = 634475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeStyleUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0003C164 File Offset: 0x0003A364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634475, XrefRangeEnd = 634481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdater.NativeMethodInfoPtr_ApplyStyles_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0003C1A8 File Offset: 0x0003A3A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634481, XrefRangeEnd = 634500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeStyleUpdater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0003C1F4 File Offset: 0x0003A3F4
		// Note: this type is marked as 'beforefieldinit'.
		static VisualTreeStyleUpdater()
		{
			Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualTreeStyleUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr);
			VisualTreeStyleUpdater.NativeFieldInfoPtr_m_ApplyStyleUpdateList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "m_ApplyStyleUpdateList");
			VisualTreeStyleUpdater.NativeFieldInfoPtr_m_TransitionPropertyUpdateList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "m_TransitionPropertyUpdateList");
			VisualTreeStyleUpdater.NativeFieldInfoPtr_m_IsApplyingStyles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "m_IsApplyingStyles");
			VisualTreeStyleUpdater.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "m_Version");
			VisualTreeStyleUpdater.NativeFieldInfoPtr_m_LastVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "m_LastVersion");
			VisualTreeStyleUpdater.NativeFieldInfoPtr_m_StyleContextHierarchyTraversal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "m_StyleContextHierarchyTraversal");
			VisualTreeStyleUpdater.NativeFieldInfoPtr_s_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "s_Description");
			VisualTreeStyleUpdater.NativeFieldInfoPtr_s_ProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, "s_ProfilerMarker");
			VisualTreeStyleUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, 100664767);
			VisualTreeStyleUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, 100664768);
			VisualTreeStyleUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, 100664769);
			VisualTreeStyleUpdater.NativeMethodInfoPtr_ApplyStyles_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, 100664770);
			VisualTreeStyleUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdater>.NativeClassPtr, 100664771);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0003B4C4 File Offset: 0x000396C4
		public VisualTreeStyleUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0003C328 File Offset: 0x0003A528
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x0003C35C File Offset: 0x0003A55C
		public unsafe HashSet<VisualElement> m_ApplyStyleUpdateList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_ApplyStyleUpdateList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_ApplyStyleUpdateList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0003C384 File Offset: 0x0003A584
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x0003C3B8 File Offset: 0x0003A5B8
		public unsafe HashSet<VisualElement> m_TransitionPropertyUpdateList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_TransitionPropertyUpdateList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_TransitionPropertyUpdateList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x0003C3E0 File Offset: 0x0003A5E0
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x0003C408 File Offset: 0x0003A608
		public unsafe bool m_IsApplyingStyles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_IsApplyingStyles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_IsApplyingStyles)) = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x0003C42C File Offset: 0x0003A62C
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x0003C454 File Offset: 0x0003A654
		public unsafe uint m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0003C478 File Offset: 0x0003A678
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x0003C4A0 File Offset: 0x0003A6A0
		public unsafe uint m_LastVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_LastVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_LastVersion)) = value;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x0003C4C4 File Offset: 0x0003A6C4
		// (set) Token: 0x06000BE6 RID: 3046 RVA: 0x0003C4F8 File Offset: 0x0003A6F8
		public unsafe VisualTreeStyleUpdaterTraversal m_StyleContextHierarchyTraversal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_StyleContextHierarchyTraversal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeStyleUpdaterTraversal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdater.NativeFieldInfoPtr_m_StyleContextHierarchyTraversal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0003C520 File Offset: 0x0003A720
		// (set) Token: 0x06000BE8 RID: 3048 RVA: 0x0003C540 File Offset: 0x0003A740
		public unsafe static string s_Description
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeStyleUpdater.NativeFieldInfoPtr_s_Description, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeStyleUpdater.NativeFieldInfoPtr_s_Description, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x0003C558 File Offset: 0x0003A758
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x0003C576 File Offset: 0x0003A776
		public unsafe static ProfilerMarker s_ProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeStyleUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeStyleUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x0003C586 File Offset: 0x0003A786
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x0003C58E File Offset: 0x0003A78E
		public VisualTreeStyleUpdaterTraversal traversal
		{
			get
			{
				return this.m_StyleContextHierarchyTraversal;
			}
			set
			{
				this.m_StyleContextHierarchyTraversal = value;
				BaseVisualElementPanel panel = base.panel;
				if (panel != null)
				{
					panel.visualTree.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Transform);
				}
			}
		}

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeFieldInfoPtr_m_ApplyStyleUpdateList;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeFieldInfoPtr_m_TransitionPropertyUpdateList;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeFieldInfoPtr_m_IsApplyingStyles;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeFieldInfoPtr_m_LastVersion;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleContextHierarchyTraversal;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeFieldInfoPtr_s_Description;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeFieldInfoPtr_s_ProfilerMarker;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyles_Private_Void_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
