using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000024 RID: 36
	public class VFXHierarchyAttributeMapBinder : VFXBinderBase
	{
		// Token: 0x0600024A RID: 586 RVA: 0x0000AEC0 File Offset: 0x000090C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138559, XrefRangeEnd = 1138561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000AF10 File Offset: 0x00009110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138561, XrefRangeEnd = 1138562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000AF54 File Offset: 0x00009154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1138580, RefRangeEnd = 1138582, XrefRangeStart = 1138562, XrefRangeEnd = 1138580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateHierarchy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_UpdateHierarchy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000AF98 File Offset: 0x00009198
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1138620, RefRangeEnd = 1138622, XrefRangeStart = 1138582, XrefRangeEnd = 1138620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<VFXHierarchyAttributeMapBinder.Bone> ChildrenOf(Transform source, uint depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_ChildrenOf_Private_List_1_Bone_Transform_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<VFXHierarchyAttributeMapBinder.Bone>>(intPtr3) : null;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000B018 File Offset: 0x00009218
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1138666, RefRangeEnd = 1138668, XrefRangeStart = 1138622, XrefRangeEnd = 1138666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_UpdateData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000B05C File Offset: 0x0000925C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138668, XrefRangeEnd = 1138681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000B0D0 File Offset: 0x000092D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138681, XrefRangeEnd = 1138724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000B134 File Offset: 0x00009334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138724, XrefRangeEnd = 1138736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000B18C File Offset: 0x0000938C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138736, XrefRangeEnd = 1138753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXHierarchyAttributeMapBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000B1D8 File Offset: 0x000093D8
		// Note: this type is marked as 'beforefieldinit'.
		static VFXHierarchyAttributeMapBinder()
		{
			Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXHierarchyAttributeMapBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr);
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_BoneCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "m_BoneCount");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_PositionMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "m_PositionMap");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_TargetPositionMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "m_TargetPositionMap");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_RadiusPositionMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "m_RadiusPositionMap");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_HierarchyRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "HierarchyRoot");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_DefaultRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "DefaultRadius");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_MaximumDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "MaximumDepth");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_Radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "Radius");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "position");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_targetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "targetPosition");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "radius");
			VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_bones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "bones");
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663456);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663457);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_UpdateHierarchy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663458);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_ChildrenOf_Private_List_1_Bone_Transform_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663459);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_UpdateData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663460);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663461);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663462);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663463);
			VFXHierarchyAttributeMapBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, 100663464);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXHierarchyAttributeMapBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000B3AC File Offset: 0x000095AC
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000B3E0 File Offset: 0x000095E0
		public unsafe ExposedProperty m_BoneCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_BoneCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_BoneCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000B408 File Offset: 0x00009608
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000B43C File Offset: 0x0000963C
		public unsafe ExposedProperty m_PositionMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_PositionMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_PositionMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000B464 File Offset: 0x00009664
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000B498 File Offset: 0x00009698
		public unsafe ExposedProperty m_TargetPositionMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_TargetPositionMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_TargetPositionMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000B4C0 File Offset: 0x000096C0
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0000B4F4 File Offset: 0x000096F4
		public unsafe ExposedProperty m_RadiusPositionMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_RadiusPositionMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_m_RadiusPositionMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000B51C File Offset: 0x0000971C
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000B550 File Offset: 0x00009750
		public unsafe Transform HierarchyRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_HierarchyRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_HierarchyRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000B578 File Offset: 0x00009778
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000B5A0 File Offset: 0x000097A0
		public unsafe float DefaultRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_DefaultRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_DefaultRadius)) = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000B5C4 File Offset: 0x000097C4
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000B5EC File Offset: 0x000097EC
		public unsafe uint MaximumDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_MaximumDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_MaximumDepth)) = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000B610 File Offset: 0x00009810
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000B638 File Offset: 0x00009838
		public unsafe VFXHierarchyAttributeMapBinder.RadiusMode Radius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_Radius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_Radius)) = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000B65C File Offset: 0x0000985C
		// (set) Token: 0x06000266 RID: 614 RVA: 0x0000B690 File Offset: 0x00009890
		public unsafe Texture2D position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_position);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_position), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000B6B8 File Offset: 0x000098B8
		// (set) Token: 0x06000268 RID: 616 RVA: 0x0000B6EC File Offset: 0x000098EC
		public unsafe Texture2D targetPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_targetPosition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_targetPosition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000B714 File Offset: 0x00009914
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000B748 File Offset: 0x00009948
		public unsafe Texture2D radius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_radius);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_radius), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000B770 File Offset: 0x00009970
		// (set) Token: 0x0600026C RID: 620 RVA: 0x0000B7A4 File Offset: 0x000099A4
		public unsafe List<VFXHierarchyAttributeMapBinder.Bone> bones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_bones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VFXHierarchyAttributeMapBinder.Bone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.NativeFieldInfoPtr_bones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeFieldInfoPtr_m_BoneCount;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeFieldInfoPtr_m_PositionMap;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetPositionMap;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeFieldInfoPtr_m_RadiusPositionMap;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeFieldInfoPtr_HierarchyRoot;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeFieldInfoPtr_DefaultRadius;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeFieldInfoPtr_MaximumDepth;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr_Radius;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr_targetPosition;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeFieldInfoPtr_radius;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeFieldInfoPtr_bones;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_UpdateHierarchy_Private_Void_0;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_ChildrenOf_Private_List_1_Bone_Transform_UInt32_0;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_UpdateData_Private_Void_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000025 RID: 37
		public enum RadiusMode
		{
			// Token: 0x04000192 RID: 402
			Fixed,
			// Token: 0x04000193 RID: 403
			Interpolate
		}

		// Token: 0x02000026 RID: 38
		public sealed class Bone : ValueType
		{
			// Token: 0x0600026D RID: 621 RVA: 0x0000B7CC File Offset: 0x000099CC
			// Note: this type is marked as 'beforefieldinit'.
			static Bone()
			{
				Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder.Bone>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder>.NativeClassPtr, "Bone");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder.Bone>.NativeClassPtr);
				VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder.Bone>.NativeClassPtr, "source");
				VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_sourceRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder.Bone>.NativeClassPtr, "sourceRadius");
				VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder.Bone>.NativeClassPtr, "target");
				VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_targetRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder.Bone>.NativeClassPtr, "targetRadius");
			}

			// Token: 0x0600026E RID: 622 RVA: 0x000024F3 File Offset: 0x000006F3
			public Bone(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600026F RID: 623 RVA: 0x0000B847 File Offset: 0x00009A47
			public Bone()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXHierarchyAttributeMapBinder.Bone>.NativeClassPtr))
			{
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000270 RID: 624 RVA: 0x0000B85C File Offset: 0x00009A5C
			// (set) Token: 0x06000271 RID: 625 RVA: 0x0000B890 File Offset: 0x00009A90
			public unsafe Transform source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000272 RID: 626 RVA: 0x0000B8B8 File Offset: 0x00009AB8
			// (set) Token: 0x06000273 RID: 627 RVA: 0x0000B8E0 File Offset: 0x00009AE0
			public unsafe float sourceRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_sourceRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_sourceRadius)) = value;
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000274 RID: 628 RVA: 0x0000B904 File Offset: 0x00009B04
			// (set) Token: 0x06000275 RID: 629 RVA: 0x0000B938 File Offset: 0x00009B38
			public unsafe Transform target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_target);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000276 RID: 630 RVA: 0x0000B960 File Offset: 0x00009B60
			// (set) Token: 0x06000277 RID: 631 RVA: 0x0000B988 File Offset: 0x00009B88
			public unsafe float targetRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_targetRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXHierarchyAttributeMapBinder.Bone.NativeFieldInfoPtr_targetRadius)) = value;
				}
			}

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeFieldInfoPtr_sourceRadius;

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeFieldInfoPtr_target;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeFieldInfoPtr_targetRadius;
		}
	}
}
