using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000103 RID: 259
	public class VisualTreeTransformClipUpdater : BaseVisualTreeUpdater
	{
		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0003D6DC File Offset: 0x0003B8DC
		public unsafe override ProfilerMarker profilerMarker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634907, XrefRangeEnd = 634911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeTransformClipUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0003D738 File Offset: 0x0003B938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634911, XrefRangeEnd = 634924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeTransformClipUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0003D7B0 File Offset: 0x0003B9B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634935, RefRangeEnd = 634937, XrefRangeStart = 634924, XrefRangeEnd = 634935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DirtyHierarchy(VisualElement ve, bool mustDirtyWorldTransform, bool mustDirtyWorldClip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mustDirtyWorldTransform;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mustDirtyWorldClip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeTransformClipUpdater.NativeMethodInfoPtr_DirtyHierarchy_Private_Static_Void_VisualElement_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0003D820 File Offset: 0x0003BA20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634937, XrefRangeEnd = 634942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DirtyBoundingBoxHierarchy(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeTransformClipUpdater.NativeMethodInfoPtr_DirtyBoundingBoxHierarchy_Private_Static_Void_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0003D86C File Offset: 0x0003BA6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634942, XrefRangeEnd = 634944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeTransformClipUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0003D8BC File Offset: 0x0003BABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634944, XrefRangeEnd = 634945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeTransformClipUpdater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeTransformClipUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0003D908 File Offset: 0x0003BB08
		// Note: this type is marked as 'beforefieldinit'.
		static VisualTreeTransformClipUpdater()
		{
			Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualTreeTransformClipUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr);
			VisualTreeTransformClipUpdater.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, "m_Version");
			VisualTreeTransformClipUpdater.NativeFieldInfoPtr_m_LastVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, "m_LastVersion");
			VisualTreeTransformClipUpdater.NativeFieldInfoPtr_s_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, "s_Description");
			VisualTreeTransformClipUpdater.NativeFieldInfoPtr_s_ProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, "s_ProfilerMarker");
			VisualTreeTransformClipUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, 100664797);
			VisualTreeTransformClipUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, 100664798);
			VisualTreeTransformClipUpdater.NativeMethodInfoPtr_DirtyHierarchy_Private_Static_Void_VisualElement_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, 100664799);
			VisualTreeTransformClipUpdater.NativeMethodInfoPtr_DirtyBoundingBoxHierarchy_Private_Static_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, 100664800);
			VisualTreeTransformClipUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, 100664801);
			VisualTreeTransformClipUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeTransformClipUpdater>.NativeClassPtr, 100664802);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0003B4C4 File Offset: 0x000396C4
		public VisualTreeTransformClipUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x0003DA00 File Offset: 0x0003BC00
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x0003DA28 File Offset: 0x0003BC28
		public unsafe uint m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x0003DA4C File Offset: 0x0003BC4C
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x0003DA74 File Offset: 0x0003BC74
		public unsafe uint m_LastVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_m_LastVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_m_LastVersion)) = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x0003DA98 File Offset: 0x0003BC98
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x0003DAB8 File Offset: 0x0003BCB8
		public unsafe static string s_Description
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_s_Description, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_s_Description, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x0003DAD0 File Offset: 0x0003BCD0
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x0003DAEE File Offset: 0x0003BCEE
		public unsafe static ProfilerMarker s_ProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeTransformClipUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeFieldInfoPtr_m_LastVersion;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeFieldInfoPtr_s_Description;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeFieldInfoPtr_s_ProfilerMarker;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_DirtyHierarchy_Private_Static_Void_VisualElement_Boolean_Boolean_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_DirtyBoundingBoxHierarchy_Private_Static_Void_VisualElement_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
