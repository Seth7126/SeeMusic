using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020000FB RID: 251
	public class BaseVisualTreeHierarchyTrackerUpdater : BaseVisualTreeUpdater
	{
		// Token: 0x06000BB6 RID: 2998 RVA: 0x0003B754 File Offset: 0x00039954
		[CallerCount(0)]
		public unsafe virtual void OnHierarchyChange(VisualElement ve, HierarchyChangeType type)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_OnHierarchyChange_Protected_Abstract_Virtual_New_Void_VisualElement_HierarchyChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0003B7CC File Offset: 0x000399CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634309, RefRangeEnd = 634310, XrefRangeStart = 634291, XrefRangeEnd = 634309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0003B844 File Offset: 0x00039A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634310, XrefRangeEnd = 634317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0003B894 File Offset: 0x00039A94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634321, RefRangeEnd = 634323, XrefRangeStart = 634317, XrefRangeEnd = 634321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessNewChange(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_ProcessNewChange_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0003B8F0 File Offset: 0x00039AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634323, XrefRangeEnd = 634328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessAddOrMove(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_ProcessAddOrMove_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0003B94C File Offset: 0x00039B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634328, XrefRangeEnd = 634330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessRemove(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_ProcessRemove_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0003B9A8 File Offset: 0x00039BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634330, XrefRangeEnd = 634331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseVisualTreeHierarchyTrackerUpdater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0003B9F4 File Offset: 0x00039BF4
		// Note: this type is marked as 'beforefieldinit'.
		static BaseVisualTreeHierarchyTrackerUpdater()
		{
			Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseVisualTreeHierarchyTrackerUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr);
			BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_State = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, "m_State");
			BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_CurrentChangeElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, "m_CurrentChangeElement");
			BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_CurrentChangeParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, "m_CurrentChangeParent");
			BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_OnHierarchyChange_Protected_Abstract_Virtual_New_Void_VisualElement_HierarchyChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, 100664753);
			BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, 100664754);
			BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, 100664755);
			BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_ProcessNewChange_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, 100664756);
			BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_ProcessAddOrMove_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, 100664757);
			BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr_ProcessRemove_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, 100664758);
			BaseVisualTreeHierarchyTrackerUpdater.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualTreeHierarchyTrackerUpdater>.NativeClassPtr, 100664759);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0003B4C4 File Offset: 0x000396C4
		public BaseVisualTreeHierarchyTrackerUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0003BAEC File Offset: 0x00039CEC
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x0003BB14 File Offset: 0x00039D14
		public unsafe BaseVisualTreeHierarchyTrackerUpdater.State m_State
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_State);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_State)) = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x0003BB38 File Offset: 0x00039D38
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x0003BB6C File Offset: 0x00039D6C
		public unsafe VisualElement m_CurrentChangeElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_CurrentChangeElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_CurrentChangeElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x0003BB94 File Offset: 0x00039D94
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x0003BBC8 File Offset: 0x00039DC8
		public unsafe VisualElement m_CurrentChangeParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_CurrentChangeParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualTreeHierarchyTrackerUpdater.NativeFieldInfoPtr_m_CurrentChangeParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeFieldInfoPtr_m_State;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentChangeElement;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentChangeParent;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr_OnHierarchyChange_Protected_Abstract_Virtual_New_Void_VisualElement_HierarchyChangeType_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeMethodInfoPtr_ProcessNewChange_Private_Void_VisualElement_0;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeMethodInfoPtr_ProcessAddOrMove_Private_Void_VisualElement_0;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeMethodInfoPtr_ProcessRemove_Private_Void_VisualElement_0;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x020000FC RID: 252
		public enum State
		{
			// Token: 0x04000891 RID: 2193
			Waiting,
			// Token: 0x04000892 RID: 2194
			TrackingAddOrMove,
			// Token: 0x04000893 RID: 2195
			TrackingRemove
		}
	}
}
