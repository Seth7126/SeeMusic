using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000028 RID: 40
	public class VFXInputButtonBinder : VFXBinderBase
	{
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000BE0C File Offset: 0x0000A00C
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000BE58 File Offset: 0x0000A058
		public unsafe string ButtonProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputButtonBinder.NativeMethodInfoPtr_get_ButtonProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputButtonBinder.NativeMethodInfoPtr_set_ButtonProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000BEB4 File Offset: 0x0000A0B4
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0000BF00 File Offset: 0x0000A100
		public unsafe string ButtonSmoothProperty
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 591646, RefRangeEnd = 591651, XrefRangeStart = 591646, XrefRangeEnd = 591651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputButtonBinder.NativeMethodInfoPtr_get_ButtonSmoothProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputButtonBinder.NativeMethodInfoPtr_set_ButtonSmoothProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000BF5C File Offset: 0x0000A15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138781, XrefRangeEnd = 1138784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputButtonBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000BFD0 File Offset: 0x0000A1D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138784, XrefRangeEnd = 1138785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputButtonBinder.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000C014 File Offset: 0x0000A214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138785, XrefRangeEnd = 1138795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputButtonBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000C078 File Offset: 0x0000A278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138795, XrefRangeEnd = 1138799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputButtonBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000C0D0 File Offset: 0x0000A2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138799, XrefRangeEnd = 1138812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXInputButtonBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputButtonBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000C11C File Offset: 0x0000A31C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXInputButtonBinder()
		{
			Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXInputButtonBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr);
			VFXInputButtonBinder.NativeFieldInfoPtr_m_ButtonProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, "m_ButtonProperty");
			VFXInputButtonBinder.NativeFieldInfoPtr_m_ButtonSmoothProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, "m_ButtonSmoothProperty");
			VFXInputButtonBinder.NativeFieldInfoPtr_ButtonName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, "ButtonName");
			VFXInputButtonBinder.NativeFieldInfoPtr_SmoothSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, "SmoothSpeed");
			VFXInputButtonBinder.NativeFieldInfoPtr_UseButtonSmooth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, "UseButtonSmooth");
			VFXInputButtonBinder.NativeFieldInfoPtr_m_CachedSmoothValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, "m_CachedSmoothValue");
			VFXInputButtonBinder.NativeMethodInfoPtr_get_ButtonProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663471);
			VFXInputButtonBinder.NativeMethodInfoPtr_set_ButtonProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663472);
			VFXInputButtonBinder.NativeMethodInfoPtr_get_ButtonSmoothProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663473);
			VFXInputButtonBinder.NativeMethodInfoPtr_set_ButtonSmoothProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663474);
			VFXInputButtonBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663475);
			VFXInputButtonBinder.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663476);
			VFXInputButtonBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663477);
			VFXInputButtonBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663478);
			VFXInputButtonBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputButtonBinder>.NativeClassPtr, 100663479);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXInputButtonBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000C278 File Offset: 0x0000A478
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000C2AC File Offset: 0x0000A4AC
		public unsafe ExposedProperty m_ButtonProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_m_ButtonProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_m_ButtonProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000C2D4 File Offset: 0x0000A4D4
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000C308 File Offset: 0x0000A508
		public unsafe ExposedProperty m_ButtonSmoothProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_m_ButtonSmoothProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_m_ButtonSmoothProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000C330 File Offset: 0x0000A530
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000C359 File Offset: 0x0000A559
		public unsafe string ButtonName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_ButtonName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_ButtonName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000C380 File Offset: 0x0000A580
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
		public unsafe float SmoothSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_SmoothSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_SmoothSpeed)) = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000C3CC File Offset: 0x0000A5CC
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
		public unsafe bool UseButtonSmooth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_UseButtonSmooth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_UseButtonSmooth)) = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000C418 File Offset: 0x0000A618
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000C440 File Offset: 0x0000A640
		public unsafe float m_CachedSmoothValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_m_CachedSmoothValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputButtonBinder.NativeFieldInfoPtr_m_CachedSmoothValue)) = value;
			}
		}

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeFieldInfoPtr_m_ButtonProperty;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeFieldInfoPtr_m_ButtonSmoothProperty;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeFieldInfoPtr_ButtonName;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeFieldInfoPtr_SmoothSpeed;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeFieldInfoPtr_UseButtonSmooth;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedSmoothValue;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_get_ButtonProperty_Public_get_String_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_set_ButtonProperty_Public_set_Void_String_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_get_ButtonSmoothProperty_Public_get_String_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_set_ButtonSmoothProperty_Public_set_Void_String_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
