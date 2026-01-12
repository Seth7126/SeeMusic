using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000029 RID: 41
	public class VFXInputKeyBinder : VFXBinderBase
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000C464 File Offset: 0x0000A664
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		public unsafe string KeyProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputKeyBinder.NativeMethodInfoPtr_get_KeyProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputKeyBinder.NativeMethodInfoPtr_set_KeyProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000C50C File Offset: 0x0000A70C
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000C558 File Offset: 0x0000A758
		public unsafe string KeySmoothProperty
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 591646, RefRangeEnd = 591651, XrefRangeStart = 591646, XrefRangeEnd = 591651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputKeyBinder.NativeMethodInfoPtr_get_KeySmoothProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputKeyBinder.NativeMethodInfoPtr_set_KeySmoothProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000C5B4 File Offset: 0x0000A7B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138812, XrefRangeEnd = 1138815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputKeyBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000C628 File Offset: 0x0000A828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138815, XrefRangeEnd = 1138816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputKeyBinder.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000C66C File Offset: 0x0000A86C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138816, XrefRangeEnd = 1138826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputKeyBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138826, XrefRangeEnd = 1138832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputKeyBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000C728 File Offset: 0x0000A928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138832, XrefRangeEnd = 1138841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXInputKeyBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputKeyBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000C774 File Offset: 0x0000A974
		// Note: this type is marked as 'beforefieldinit'.
		static VFXInputKeyBinder()
		{
			Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXInputKeyBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr);
			VFXInputKeyBinder.NativeFieldInfoPtr_m_KeyProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, "m_KeyProperty");
			VFXInputKeyBinder.NativeFieldInfoPtr_m_KeySmoothProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, "m_KeySmoothProperty");
			VFXInputKeyBinder.NativeFieldInfoPtr_Key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, "Key");
			VFXInputKeyBinder.NativeFieldInfoPtr_SmoothSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, "SmoothSpeed");
			VFXInputKeyBinder.NativeFieldInfoPtr_UseKeySmooth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, "UseKeySmooth");
			VFXInputKeyBinder.NativeFieldInfoPtr_m_CachedSmoothValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, "m_CachedSmoothValue");
			VFXInputKeyBinder.NativeMethodInfoPtr_get_KeyProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663480);
			VFXInputKeyBinder.NativeMethodInfoPtr_set_KeyProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663481);
			VFXInputKeyBinder.NativeMethodInfoPtr_get_KeySmoothProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663482);
			VFXInputKeyBinder.NativeMethodInfoPtr_set_KeySmoothProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663483);
			VFXInputKeyBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663484);
			VFXInputKeyBinder.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663485);
			VFXInputKeyBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663486);
			VFXInputKeyBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663487);
			VFXInputKeyBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputKeyBinder>.NativeClassPtr, 100663488);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXInputKeyBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000C904 File Offset: 0x0000AB04
		public unsafe ExposedProperty m_KeyProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_m_KeyProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_m_KeyProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000C92C File Offset: 0x0000AB2C
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000C960 File Offset: 0x0000AB60
		public unsafe ExposedProperty m_KeySmoothProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_m_KeySmoothProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_m_KeySmoothProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000C988 File Offset: 0x0000AB88
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
		public unsafe KeyCode Key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_Key);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_Key)) = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000C9D4 File Offset: 0x0000ABD4
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000C9FC File Offset: 0x0000ABFC
		public unsafe float SmoothSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_SmoothSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_SmoothSpeed)) = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000CA20 File Offset: 0x0000AC20
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000CA48 File Offset: 0x0000AC48
		public unsafe bool UseKeySmooth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_UseKeySmooth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_UseKeySmooth)) = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000CA94 File Offset: 0x0000AC94
		public unsafe float m_CachedSmoothValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_m_CachedSmoothValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputKeyBinder.NativeFieldInfoPtr_m_CachedSmoothValue)) = value;
			}
		}

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeFieldInfoPtr_m_KeyProperty;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeFieldInfoPtr_m_KeySmoothProperty;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeFieldInfoPtr_Key;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeFieldInfoPtr_SmoothSpeed;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeFieldInfoPtr_UseKeySmooth;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedSmoothValue;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyProperty_Public_get_String_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_set_KeyProperty_Public_set_Void_String_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_get_KeySmoothProperty_Public_get_String_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_set_KeySmoothProperty_Public_set_Void_String_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
