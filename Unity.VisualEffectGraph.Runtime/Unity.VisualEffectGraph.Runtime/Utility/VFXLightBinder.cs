using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200002C RID: 44
	public class VFXLightBinder : VFXBinderBase
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000DE18 File Offset: 0x0000C018
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000DE64 File Offset: 0x0000C064
		public unsafe string ColorProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXLightBinder.NativeMethodInfoPtr_get_ColorProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXLightBinder.NativeMethodInfoPtr_set_ColorProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000DF0C File Offset: 0x0000C10C
		public unsafe string BrightnessProperty
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 591646, RefRangeEnd = 591651, XrefRangeStart = 591646, XrefRangeEnd = 591651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXLightBinder.NativeMethodInfoPtr_get_BrightnessProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXLightBinder.NativeMethodInfoPtr_set_BrightnessProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000DF68 File Offset: 0x0000C168
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000DFB4 File Offset: 0x0000C1B4
		public unsafe string RadiusProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXLightBinder.NativeMethodInfoPtr_get_RadiusProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXLightBinder.NativeMethodInfoPtr_set_RadiusProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000E010 File Offset: 0x0000C210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138973, XrefRangeEnd = 1138979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXLightBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000E084 File Offset: 0x0000C284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138979, XrefRangeEnd = 1138985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXLightBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000E0E8 File Offset: 0x0000C2E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138985, XrefRangeEnd = 1138997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXLightBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000E140 File Offset: 0x0000C340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138997, XrefRangeEnd = 1139010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXLightBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXLightBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000E18C File Offset: 0x0000C38C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXLightBinder()
		{
			Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXLightBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr);
			VFXLightBinder.NativeFieldInfoPtr_m_ColorProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, "m_ColorProperty");
			VFXLightBinder.NativeFieldInfoPtr_m_BrightnessProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, "m_BrightnessProperty");
			VFXLightBinder.NativeFieldInfoPtr_m_RadiusProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, "m_RadiusProperty");
			VFXLightBinder.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, "Target");
			VFXLightBinder.NativeFieldInfoPtr_BindColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, "BindColor");
			VFXLightBinder.NativeFieldInfoPtr_BindBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, "BindBrightness");
			VFXLightBinder.NativeFieldInfoPtr_BindRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, "BindRadius");
			VFXLightBinder.NativeMethodInfoPtr_get_ColorProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663516);
			VFXLightBinder.NativeMethodInfoPtr_set_ColorProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663517);
			VFXLightBinder.NativeMethodInfoPtr_get_BrightnessProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663518);
			VFXLightBinder.NativeMethodInfoPtr_set_BrightnessProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663519);
			VFXLightBinder.NativeMethodInfoPtr_get_RadiusProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663520);
			VFXLightBinder.NativeMethodInfoPtr_set_RadiusProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663521);
			VFXLightBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663522);
			VFXLightBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663523);
			VFXLightBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663524);
			VFXLightBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXLightBinder>.NativeClassPtr, 100663525);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXLightBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000E310 File Offset: 0x0000C510
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000E344 File Offset: 0x0000C544
		public unsafe ExposedProperty m_ColorProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_m_ColorProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_m_ColorProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000E36C File Offset: 0x0000C56C
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		public unsafe ExposedProperty m_BrightnessProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_m_BrightnessProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_m_BrightnessProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000E3C8 File Offset: 0x0000C5C8
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000E3FC File Offset: 0x0000C5FC
		public unsafe ExposedProperty m_RadiusProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_m_RadiusProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_m_RadiusProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000E424 File Offset: 0x0000C624
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000E458 File Offset: 0x0000C658
		public unsafe Light Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000E480 File Offset: 0x0000C680
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
		public unsafe bool BindColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_BindColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_BindColor)) = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000E4F4 File Offset: 0x0000C6F4
		public unsafe bool BindBrightness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_BindBrightness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_BindBrightness)) = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000E518 File Offset: 0x0000C718
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000E540 File Offset: 0x0000C740
		public unsafe bool BindRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_BindRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXLightBinder.NativeFieldInfoPtr_BindRadius)) = value;
			}
		}

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorProperty;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeFieldInfoPtr_m_BrightnessProperty;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeFieldInfoPtr_m_RadiusProperty;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeFieldInfoPtr_BindColor;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeFieldInfoPtr_BindBrightness;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeFieldInfoPtr_BindRadius;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeMethodInfoPtr_get_ColorProperty_Public_get_String_0;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeMethodInfoPtr_set_ColorProperty_Public_set_Void_String_0;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeMethodInfoPtr_get_BrightnessProperty_Public_get_String_0;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeMethodInfoPtr_set_BrightnessProperty_Public_set_Void_String_0;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeMethodInfoPtr_get_RadiusProperty_Public_get_String_0;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeMethodInfoPtr_set_RadiusProperty_Public_set_Void_String_0;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
