using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200002A RID: 42
	public class VFXInputMouseBinder : VFXBinderBase
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000CAB8 File Offset: 0x0000ACB8
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000CB04 File Offset: 0x0000AD04
		public unsafe string MouseLeftClickProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_get_MouseLeftClickProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_set_MouseLeftClickProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000CB60 File Offset: 0x0000AD60
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000CBAC File Offset: 0x0000ADAC
		public unsafe string MouseRightClickProperty
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 591646, RefRangeEnd = 591651, XrefRangeStart = 591646, XrefRangeEnd = 591651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_get_MouseRightClickProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_set_MouseRightClickProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000CC08 File Offset: 0x0000AE08
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000CC54 File Offset: 0x0000AE54
		public unsafe string PositionProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_get_PositionProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138841, XrefRangeEnd = 1138843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_set_PositionProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000CCFC File Offset: 0x0000AEFC
		public unsafe string VelocityProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_get_VelocityProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138843, XrefRangeEnd = 1138845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_set_VelocityProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000CD58 File Offset: 0x0000AF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138845, XrefRangeEnd = 1138854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputMouseBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138854, XrefRangeEnd = 1138874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputMouseBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000CE30 File Offset: 0x0000B030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138874, XrefRangeEnd = 1138875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRightClickPressed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_IsRightClickPressed_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000CE80 File Offset: 0x0000B080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138875, XrefRangeEnd = 1138876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLeftClickPressed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_IsLeftClickPressed_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000CED0 File Offset: 0x0000B0D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetMousePosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr_GetMousePosition_Private_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000CF20 File Offset: 0x0000B120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138876, XrefRangeEnd = 1138888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputMouseBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000CF78 File Offset: 0x0000B178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138888, XrefRangeEnd = 1138905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXInputMouseBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputMouseBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
		// Note: this type is marked as 'beforefieldinit'.
		static VFXInputMouseBinder()
		{
			Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXInputMouseBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr);
			VFXInputMouseBinder.NativeFieldInfoPtr_m_MouseLeftClickProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "m_MouseLeftClickProperty");
			VFXInputMouseBinder.NativeFieldInfoPtr_m_MouseRightClickProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "m_MouseRightClickProperty");
			VFXInputMouseBinder.NativeFieldInfoPtr_m_PositionProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "m_PositionProperty");
			VFXInputMouseBinder.NativeFieldInfoPtr_m_VelocityProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "m_VelocityProperty");
			VFXInputMouseBinder.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "Target");
			VFXInputMouseBinder.NativeFieldInfoPtr_Distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "Distance");
			VFXInputMouseBinder.NativeFieldInfoPtr_SetVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "SetVelocity");
			VFXInputMouseBinder.NativeFieldInfoPtr_CheckLeftClick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "CheckLeftClick");
			VFXInputMouseBinder.NativeFieldInfoPtr_CheckRightClick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "CheckRightClick");
			VFXInputMouseBinder.NativeFieldInfoPtr_m_PreviousPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, "m_PreviousPosition");
			VFXInputMouseBinder.NativeMethodInfoPtr_get_MouseLeftClickProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663489);
			VFXInputMouseBinder.NativeMethodInfoPtr_set_MouseLeftClickProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663490);
			VFXInputMouseBinder.NativeMethodInfoPtr_get_MouseRightClickProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663491);
			VFXInputMouseBinder.NativeMethodInfoPtr_set_MouseRightClickProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663492);
			VFXInputMouseBinder.NativeMethodInfoPtr_get_PositionProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663493);
			VFXInputMouseBinder.NativeMethodInfoPtr_set_PositionProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663494);
			VFXInputMouseBinder.NativeMethodInfoPtr_get_VelocityProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663495);
			VFXInputMouseBinder.NativeMethodInfoPtr_set_VelocityProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663496);
			VFXInputMouseBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663497);
			VFXInputMouseBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663498);
			VFXInputMouseBinder.NativeMethodInfoPtr_IsRightClickPressed_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663499);
			VFXInputMouseBinder.NativeMethodInfoPtr_IsLeftClickPressed_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663500);
			VFXInputMouseBinder.NativeMethodInfoPtr_GetMousePosition_Private_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663501);
			VFXInputMouseBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663502);
			VFXInputMouseBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputMouseBinder>.NativeClassPtr, 100663503);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXInputMouseBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000D21C File Offset: 0x0000B41C
		public unsafe ExposedProperty m_MouseLeftClickProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_MouseLeftClickProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_MouseLeftClickProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000D244 File Offset: 0x0000B444
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0000D278 File Offset: 0x0000B478
		public unsafe ExposedProperty m_MouseRightClickProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_MouseRightClickProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_MouseRightClickProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000D2A0 File Offset: 0x0000B4A0
		// (set) Token: 0x060002CC RID: 716 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
		public unsafe ExposedProperty m_PositionProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_PositionProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_PositionProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000D2FC File Offset: 0x0000B4FC
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000D330 File Offset: 0x0000B530
		public unsafe ExposedProperty m_VelocityProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_VelocityProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_VelocityProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000D358 File Offset: 0x0000B558
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000D38C File Offset: 0x0000B58C
		public unsafe Camera Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000D3B4 File Offset: 0x0000B5B4
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000D3DC File Offset: 0x0000B5DC
		public unsafe float Distance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_Distance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_Distance)) = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000D400 File Offset: 0x0000B600
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000D428 File Offset: 0x0000B628
		public unsafe bool SetVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_SetVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_SetVelocity)) = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000D44C File Offset: 0x0000B64C
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000D474 File Offset: 0x0000B674
		public unsafe bool CheckLeftClick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_CheckLeftClick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_CheckLeftClick)) = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000D498 File Offset: 0x0000B698
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
		public unsafe bool CheckRightClick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_CheckRightClick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_CheckRightClick)) = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000D4E4 File Offset: 0x0000B6E4
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000D50C File Offset: 0x0000B70C
		public unsafe Vector3 m_PreviousPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_PreviousPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputMouseBinder.NativeFieldInfoPtr_m_PreviousPosition)) = value;
			}
		}

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseLeftClickProperty;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseRightClickProperty;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeFieldInfoPtr_m_PositionProperty;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_m_VelocityProperty;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeFieldInfoPtr_Distance;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr_SetVelocity;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr_CheckLeftClick;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeFieldInfoPtr_CheckRightClick;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousPosition;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_get_MouseLeftClickProperty_Public_get_String_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_set_MouseLeftClickProperty_Public_set_Void_String_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_get_MouseRightClickProperty_Public_get_String_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_set_MouseRightClickProperty_Public_set_Void_String_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionProperty_Public_get_String_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_set_PositionProperty_Public_set_Void_String_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_get_VelocityProperty_Public_get_String_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_set_VelocityProperty_Public_set_Void_String_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_IsRightClickPressed_Private_Boolean_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_IsLeftClickPressed_Private_Boolean_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_GetMousePosition_Private_Vector2_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
