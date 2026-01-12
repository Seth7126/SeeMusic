using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F9 RID: 249
	public class VisualElementAnimationSystem : BaseVisualTreeUpdater
	{
		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x0003B008 File Offset: 0x00039208
		public unsafe override ProfilerMarker profilerMarker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634174, XrefRangeEnd = 634178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElementAnimationSystem.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x0003B064 File Offset: 0x00039264
		public unsafe static ProfilerMarker stylePropertyAnimationProfilerMarker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634178, XrefRangeEnd = 634182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAnimationSystem.NativeMethodInfoPtr_get_stylePropertyAnimationProfilerMarker_Private_Static_get_ProfilerMarker_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0003B0A8 File Offset: 0x000392A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634185, RefRangeEnd = 634186, XrefRangeStart = 634182, XrefRangeEnd = 634185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterAnimation(UnityEngine.UIElements.Experimental.IValueAnimationUpdate anim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anim);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAnimationSystem.NativeMethodInfoPtr_UnregisterAnimation_Public_Void_IValueAnimationUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0003B104 File Offset: 0x00039304
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634203, RefRangeEnd = 634205, XrefRangeStart = 634186, XrefRangeEnd = 634203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterAnimations(List<UnityEngine.UIElements.Experimental.IValueAnimationUpdate> anims)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anims);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAnimationSystem.NativeMethodInfoPtr_UnregisterAnimations_Public_Void_List_1_IValueAnimationUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0003B160 File Offset: 0x00039360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634208, RefRangeEnd = 634209, XrefRangeStart = 634205, XrefRangeEnd = 634208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterAnimation(UnityEngine.UIElements.Experimental.IValueAnimationUpdate anim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anim);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAnimationSystem.NativeMethodInfoPtr_RegisterAnimation_Public_Void_IValueAnimationUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0003B1BC File Offset: 0x000393BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634226, RefRangeEnd = 634228, XrefRangeStart = 634209, XrefRangeEnd = 634226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterAnimations(List<UnityEngine.UIElements.Experimental.IValueAnimationUpdate> anims)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anims);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAnimationSystem.NativeMethodInfoPtr_RegisterAnimations_Public_Void_List_1_IValueAnimationUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0003B218 File Offset: 0x00039418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634228, XrefRangeEnd = 634275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElementAnimationSystem.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0003B268 File Offset: 0x00039468
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElementAnimationSystem.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0003B2E0 File Offset: 0x000394E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634275, XrefRangeEnd = 634291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElementAnimationSystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAnimationSystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0003B32C File Offset: 0x0003952C
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementAnimationSystem()
		{
			Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementAnimationSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr);
			VisualElementAnimationSystem.NativeFieldInfoPtr_m_Animations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "m_Animations");
			VisualElementAnimationSystem.NativeFieldInfoPtr_m_IterationList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "m_IterationList");
			VisualElementAnimationSystem.NativeFieldInfoPtr_m_HasNewAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "m_HasNewAnimations");
			VisualElementAnimationSystem.NativeFieldInfoPtr_m_IterationListDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "m_IterationListDirty");
			VisualElementAnimationSystem.NativeFieldInfoPtr_s_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "s_Description");
			VisualElementAnimationSystem.NativeFieldInfoPtr_s_ProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "s_ProfilerMarker");
			VisualElementAnimationSystem.NativeFieldInfoPtr_s_StylePropertyAnimationDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "s_StylePropertyAnimationDescription");
			VisualElementAnimationSystem.NativeFieldInfoPtr_s_StylePropertyAnimationProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "s_StylePropertyAnimationProfilerMarker");
			VisualElementAnimationSystem.NativeFieldInfoPtr_lastUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, "lastUpdate");
			VisualElementAnimationSystem.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664743);
			VisualElementAnimationSystem.NativeMethodInfoPtr_get_stylePropertyAnimationProfilerMarker_Private_Static_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664744);
			VisualElementAnimationSystem.NativeMethodInfoPtr_UnregisterAnimation_Public_Void_IValueAnimationUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664745);
			VisualElementAnimationSystem.NativeMethodInfoPtr_UnregisterAnimations_Public_Void_List_1_IValueAnimationUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664746);
			VisualElementAnimationSystem.NativeMethodInfoPtr_RegisterAnimation_Public_Void_IValueAnimationUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664747);
			VisualElementAnimationSystem.NativeMethodInfoPtr_RegisterAnimations_Public_Void_List_1_IValueAnimationUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664748);
			VisualElementAnimationSystem.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664749);
			VisualElementAnimationSystem.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664750);
			VisualElementAnimationSystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAnimationSystem>.NativeClassPtr, 100664751);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0003B4C4 File Offset: 0x000396C4
		public VisualElementAnimationSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0003B4D0 File Offset: 0x000396D0
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x0003B504 File Offset: 0x00039704
		public unsafe HashSet<UnityEngine.UIElements.Experimental.IValueAnimationUpdate> m_Animations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_Animations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<UnityEngine.UIElements.Experimental.IValueAnimationUpdate>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_Animations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x0003B52C File Offset: 0x0003972C
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0003B560 File Offset: 0x00039760
		public unsafe List<UnityEngine.UIElements.Experimental.IValueAnimationUpdate> m_IterationList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_IterationList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.Experimental.IValueAnimationUpdate>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_IterationList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0003B588 File Offset: 0x00039788
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0003B5B0 File Offset: 0x000397B0
		public unsafe bool m_HasNewAnimations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_HasNewAnimations);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_HasNewAnimations)) = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0003B5D4 File Offset: 0x000397D4
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0003B5FC File Offset: 0x000397FC
		public unsafe bool m_IterationListDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_IterationListDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_m_IterationListDirty)) = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0003B620 File Offset: 0x00039820
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x0003B640 File Offset: 0x00039840
		public unsafe static string s_Description
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_Description, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_Description, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0003B658 File Offset: 0x00039858
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x0003B676 File Offset: 0x00039876
		public unsafe static ProfilerMarker s_ProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x0003B688 File Offset: 0x00039888
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x0003B6A8 File Offset: 0x000398A8
		public unsafe static string s_StylePropertyAnimationDescription
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_StylePropertyAnimationDescription, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_StylePropertyAnimationDescription, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x0003B6C0 File Offset: 0x000398C0
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x0003B6DE File Offset: 0x000398DE
		public unsafe static ProfilerMarker s_StylePropertyAnimationProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_StylePropertyAnimationProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementAnimationSystem.NativeFieldInfoPtr_s_StylePropertyAnimationProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0003B6F0 File Offset: 0x000398F0
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x0003B718 File Offset: 0x00039918
		public unsafe long lastUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_lastUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAnimationSystem.NativeFieldInfoPtr_lastUpdate)) = value;
			}
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0003B73C File Offset: 0x0003993C
		public long CurrentTimeMs()
		{
			return Panel.TimeSinceStartupMs();
		}

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeFieldInfoPtr_m_Animations;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeFieldInfoPtr_m_IterationList;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeFieldInfoPtr_m_HasNewAnimations;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeFieldInfoPtr_m_IterationListDirty;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeFieldInfoPtr_s_Description;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeFieldInfoPtr_s_ProfilerMarker;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeFieldInfoPtr_s_StylePropertyAnimationDescription;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeFieldInfoPtr_s_StylePropertyAnimationProfilerMarker;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeFieldInfoPtr_lastUpdate;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_get_stylePropertyAnimationProfilerMarker_Private_Static_get_ProfilerMarker_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterAnimation_Public_Void_IValueAnimationUpdate_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterAnimations_Public_Void_List_1_IValueAnimationUpdate_0;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr_RegisterAnimation_Public_Void_IValueAnimationUpdate_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr_RegisterAnimations_Public_Void_List_1_IValueAnimationUpdate_0;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
