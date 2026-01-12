using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Unity.Profiling;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x0200025B RID: 603
	public class UIRRepaintUpdater : BaseVisualTreeUpdater
	{
		// Token: 0x06001F25 RID: 7973 RVA: 0x00092064 File Offset: 0x00090264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654301, XrefRangeEnd = 654310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIRRepaintUpdater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x000920B0 File Offset: 0x000902B0
		public unsafe override ProfilerMarker profilerMarker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654310, XrefRangeEnd = 654314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIRRepaintUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06001F27 RID: 7975 RVA: 0x0009210C File Offset: 0x0009030C
		// (set) Token: 0x06001F4A RID: 8010 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe bool drawStats
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_get_drawStats_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x0009215C File Offset: 0x0009035C
		// (set) Token: 0x06001F4B RID: 8011 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe bool breakBatches
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_get_breakBatches_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x000921AC File Offset: 0x000903AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654314, XrefRangeEnd = 654320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIRRepaintUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x00092224 File Offset: 0x00090424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654320, XrefRangeEnd = 654325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIRRepaintUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x00092274 File Offset: 0x00090474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654325, XrefRangeEnd = 654330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual UnityEngine.UIElements.UIR.RenderChain CreateRenderChain()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIRRepaintUpdater.NativeMethodInfoPtr_CreateRenderChain_Protected_Virtual_New_RenderChain_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.RenderChain>(intPtr3) : null;
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x000922D8 File Offset: 0x000904D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654330, XrefRangeEnd = 654352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnGraphicsResourcesRecreate(bool recreate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recreate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_OnGraphicsResourcesRecreate_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x00092320 File Offset: 0x00090520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654352, XrefRangeEnd = 654354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPanelChanged(BaseVisualElementPanel obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelChanged_Private_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x0009237C File Offset: 0x0009057C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 654387, RefRangeEnd = 654388, XrefRangeStart = 654354, XrefRangeEnd = 654387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachToPanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_AttachToPanel_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x000923C0 File Offset: 0x000905C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 654416, RefRangeEnd = 654418, XrefRangeStart = 654388, XrefRangeEnd = 654416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetachFromPanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_DetachFromPanel_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x00092404 File Offset: 0x00090604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 654467, RefRangeEnd = 654468, XrefRangeStart = 654418, XrefRangeEnd = 654467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitRenderChain()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_InitRenderChain_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x00092448 File Offset: 0x00090648
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 654474, RefRangeEnd = 654478, XrefRangeStart = 654468, XrefRangeEnd = 654474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyRenderChain()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_DestroyRenderChain_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0009248C File Offset: 0x0009068C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654478, XrefRangeEnd = 654479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPanelAtlasChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelAtlasChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000924D0 File Offset: 0x000906D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654479, XrefRangeEnd = 654482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPanelHierarchyChanged(VisualElement ve, HierarchyChangeType changeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref changeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelHierarchyChanged_Private_Void_VisualElement_HierarchyChangeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x0009253C File Offset: 0x0009073C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654482, XrefRangeEnd = 654505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPanelStandardShaderChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelStandardShaderChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x00092580 File Offset: 0x00090780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654505, XrefRangeEnd = 654528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPanelStandardWorldSpaceShaderChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelStandardWorldSpaceShaderChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x000925C4 File Offset: 0x000907C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 654532, RefRangeEnd = 654534, XrefRangeStart = 654528, XrefRangeEnd = 654532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetAllElementsDataRecursive(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_ResetAllElementsDataRecursive_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06001F37 RID: 7991 RVA: 0x00092620 File Offset: 0x00090820
		// (set) Token: 0x06001F38 RID: 7992 RVA: 0x00092670 File Offset: 0x00090870
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRRepaintUpdater.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x000926C4 File Offset: 0x000908C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654534, XrefRangeEnd = 654535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIRRepaintUpdater.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x00092724 File Offset: 0x00090924
		// Note: this type is marked as 'beforefieldinit'.
		static UIRRepaintUpdater()
		{
			Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIRRepaintUpdater");
			UIRRepaintUpdater.NativeFieldInfoPtr_attachedPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, "attachedPanel");
			UIRRepaintUpdater.NativeFieldInfoPtr_renderChain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, "renderChain");
			UIRRepaintUpdater.NativeFieldInfoPtr_s_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, "s_Description");
			UIRRepaintUpdater.NativeFieldInfoPtr_s_ProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, "s_ProfilerMarker");
			UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, "<drawStats>k__BackingField");
			UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, "<breakBatches>k__BackingField");
			UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, "<disposed>k__BackingField");
			UIRRepaintUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666867);
			UIRRepaintUpdater.NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666868);
			UIRRepaintUpdater.NativeMethodInfoPtr_get_drawStats_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666869);
			UIRRepaintUpdater.NativeMethodInfoPtr_get_breakBatches_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666870);
			UIRRepaintUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666871);
			UIRRepaintUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666872);
			UIRRepaintUpdater.NativeMethodInfoPtr_CreateRenderChain_Protected_Virtual_New_RenderChain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666873);
			UIRRepaintUpdater.NativeMethodInfoPtr_OnGraphicsResourcesRecreate_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666875);
			UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelChanged_Private_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666876);
			UIRRepaintUpdater.NativeMethodInfoPtr_AttachToPanel_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666877);
			UIRRepaintUpdater.NativeMethodInfoPtr_DetachFromPanel_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666878);
			UIRRepaintUpdater.NativeMethodInfoPtr_InitRenderChain_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666879);
			UIRRepaintUpdater.NativeMethodInfoPtr_DestroyRenderChain_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666880);
			UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelAtlasChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666881);
			UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelHierarchyChanged_Private_Void_VisualElement_HierarchyChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666882);
			UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelStandardShaderChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666883);
			UIRRepaintUpdater.NativeMethodInfoPtr_OnPanelStandardWorldSpaceShaderChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666884);
			UIRRepaintUpdater.NativeMethodInfoPtr_ResetAllElementsDataRecursive_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666885);
			UIRRepaintUpdater.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666886);
			UIRRepaintUpdater.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666887);
			UIRRepaintUpdater.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRRepaintUpdater>.NativeClassPtr, 100666888);
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x0003B4C4 File Offset: 0x000396C4
		public UIRRepaintUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x0009297C File Offset: 0x00090B7C
		// (set) Token: 0x06001F3D RID: 7997 RVA: 0x000929B0 File Offset: 0x00090BB0
		public unsafe BaseVisualElementPanel attachedPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_attachedPanel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseVisualElementPanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_attachedPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x000929D8 File Offset: 0x00090BD8
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x00092A0C File Offset: 0x00090C0C
		public unsafe UnityEngine.UIElements.UIR.RenderChain renderChain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_renderChain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.RenderChain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_renderChain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x00092A34 File Offset: 0x00090C34
		// (set) Token: 0x06001F41 RID: 8001 RVA: 0x00092A54 File Offset: 0x00090C54
		public unsafe static string s_Description
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIRRepaintUpdater.NativeFieldInfoPtr_s_Description, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRRepaintUpdater.NativeFieldInfoPtr_s_Description, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x00092A6C File Offset: 0x00090C6C
		// (set) Token: 0x06001F43 RID: 8003 RVA: 0x00092A8A File Offset: 0x00090C8A
		public unsafe static ProfilerMarker s_ProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIRRepaintUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRRepaintUpdater.NativeFieldInfoPtr_s_ProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x00092A9C File Offset: 0x00090C9C
		// (set) Token: 0x06001F45 RID: 8005 RVA: 0x00092AC4 File Offset: 0x00090CC4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x00092AE8 File Offset: 0x00090CE8
		// (set) Token: 0x06001F47 RID: 8007 RVA: 0x00092B10 File Offset: 0x00090D10
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x00092B34 File Offset: 0x00090D34
		// (set) Token: 0x06001F49 RID: 8009 RVA: 0x00092B5C File Offset: 0x00090D5C
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRRepaintUpdater.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x04001557 RID: 5463
		private static readonly IntPtr NativeFieldInfoPtr_attachedPanel;

		// Token: 0x04001558 RID: 5464
		private static readonly IntPtr NativeFieldInfoPtr_renderChain;

		// Token: 0x04001559 RID: 5465
		private static readonly IntPtr NativeFieldInfoPtr_s_Description;

		// Token: 0x0400155A RID: 5466
		private static readonly IntPtr NativeFieldInfoPtr_s_ProfilerMarker;

		// Token: 0x0400155B RID: 5467
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400155C RID: 5468
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400155D RID: 5469
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400155E RID: 5470
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400155F RID: 5471
		private static readonly IntPtr NativeMethodInfoPtr_get_profilerMarker_Public_Virtual_get_ProfilerMarker_0;

		// Token: 0x04001560 RID: 5472
		private static readonly IntPtr NativeMethodInfoPtr_get_drawStats_Public_get_Boolean_0;

		// Token: 0x04001561 RID: 5473
		private static readonly IntPtr NativeMethodInfoPtr_get_breakBatches_Public_get_Boolean_0;

		// Token: 0x04001562 RID: 5474
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x04001563 RID: 5475
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x04001564 RID: 5476
		private static readonly IntPtr NativeMethodInfoPtr_CreateRenderChain_Protected_Virtual_New_RenderChain_0;

		// Token: 0x04001565 RID: 5477
		private static readonly IntPtr NativeMethodInfoPtr_OnGraphicsResourcesRecreate_Private_Static_Void_Boolean_0;

		// Token: 0x04001566 RID: 5478
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelChanged_Private_Void_BaseVisualElementPanel_0;

		// Token: 0x04001567 RID: 5479
		private static readonly IntPtr NativeMethodInfoPtr_AttachToPanel_Private_Void_0;

		// Token: 0x04001568 RID: 5480
		private static readonly IntPtr NativeMethodInfoPtr_DetachFromPanel_Private_Void_0;

		// Token: 0x04001569 RID: 5481
		private static readonly IntPtr NativeMethodInfoPtr_InitRenderChain_Private_Void_0;

		// Token: 0x0400156A RID: 5482
		private static readonly IntPtr NativeMethodInfoPtr_DestroyRenderChain_Internal_Void_0;

		// Token: 0x0400156B RID: 5483
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelAtlasChanged_Private_Void_0;

		// Token: 0x0400156C RID: 5484
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelHierarchyChanged_Private_Void_VisualElement_HierarchyChangeType_0;

		// Token: 0x0400156D RID: 5485
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelStandardShaderChanged_Private_Void_0;

		// Token: 0x0400156E RID: 5486
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelStandardWorldSpaceShaderChanged_Private_Void_0;

		// Token: 0x0400156F RID: 5487
		private static readonly IntPtr NativeMethodInfoPtr_ResetAllElementsDataRecursive_Private_Void_VisualElement_0;

		// Token: 0x04001570 RID: 5488
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001571 RID: 5489
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001572 RID: 5490
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;
	}
}
