using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200004E RID: 78
	public class GoogleProductMetadata : ProductMetadata
	{
		// Token: 0x170000B9 RID: 185
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000F46C File Offset: 0x0000D66C
		public unsafe string originalJson
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleProductMetadata.NativeMethodInfoPtr_set_originalJson_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (set) Token: 0x060002FD RID: 765 RVA: 0x0000F4C8 File Offset: 0x0000D6C8
		public unsafe string subscriptionPeriod
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleProductMetadata.NativeMethodInfoPtr_set_subscriptionPeriod_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000F524 File Offset: 0x0000D724
		public unsafe string freeTrialPeriod
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleProductMetadata.NativeMethodInfoPtr_set_freeTrialPeriod_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BC RID: 188
		// (set) Token: 0x060002FF RID: 767 RVA: 0x0000F580 File Offset: 0x0000D780
		public unsafe string introductoryPrice
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleProductMetadata.NativeMethodInfoPtr_set_introductoryPrice_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		public unsafe string introductoryPricePeriod
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleProductMetadata.NativeMethodInfoPtr_set_introductoryPricePeriod_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (set) Token: 0x06000301 RID: 769 RVA: 0x0000F638 File Offset: 0x0000D838
		public unsafe int introductoryPriceCycles
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 521105, RefRangeEnd = 521116, XrefRangeStart = 521105, XrefRangeEnd = 521116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleProductMetadata.NativeMethodInfoPtr_set_introductoryPriceCycles_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000F68C File Offset: 0x0000D88C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1063994, RefRangeEnd = 1063995, XrefRangeStart = 1063993, XrefRangeEnd = 1063994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleProductMetadata(string priceString, string title, string description, string currencyCode, Decimal localizedPrice)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(priceString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(description);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(currencyCode);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref localizedPrice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleProductMetadata.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_String_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000F74C File Offset: 0x0000D94C
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleProductMetadata()
		{
			Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleProductMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr);
			GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, "<originalJson>k__BackingField");
			GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, "<subscriptionPeriod>k__BackingField");
			GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, "<freeTrialPeriod>k__BackingField");
			GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, "<introductoryPrice>k__BackingField");
			GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, "<introductoryPricePeriod>k__BackingField");
			GoogleProductMetadata.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, "<introductoryPriceCycles>k__BackingField");
			GoogleProductMetadata.NativeMethodInfoPtr_set_originalJson_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, 100663560);
			GoogleProductMetadata.NativeMethodInfoPtr_set_subscriptionPeriod_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, 100663561);
			GoogleProductMetadata.NativeMethodInfoPtr_set_freeTrialPeriod_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, 100663562);
			GoogleProductMetadata.NativeMethodInfoPtr_set_introductoryPrice_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, 100663563);
			GoogleProductMetadata.NativeMethodInfoPtr_set_introductoryPricePeriod_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, 100663564);
			GoogleProductMetadata.NativeMethodInfoPtr_set_introductoryPriceCycles_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, 100663565);
			GoogleProductMetadata.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_String_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleProductMetadata>.NativeClassPtr, 100663566);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000F880 File Offset: 0x0000DA80
		public GoogleProductMetadata(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000F88C File Offset: 0x0000DA8C
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000F8B5 File Offset: 0x0000DAB5
		public new unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000F8DC File Offset: 0x0000DADC
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000F905 File Offset: 0x0000DB05
		public new unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000F92C File Offset: 0x0000DB2C
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000F955 File Offset: 0x0000DB55
		public new unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000F97C File Offset: 0x0000DB7C
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000F9A5 File Offset: 0x0000DBA5
		public new unsafe string field_Private_String_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000F9CC File Offset: 0x0000DBCC
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000F9F5 File Offset: 0x0000DBF5
		public unsafe string field_Private_String_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_4);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_String_4), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000FA1C File Offset: 0x0000DC1C
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000FA44 File Offset: 0x0000DC44
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleProductMetadata.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_4;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_set_originalJson_Internal_set_Void_String_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_set_subscriptionPeriod_Internal_set_Void_String_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_set_freeTrialPeriod_Internal_set_Void_String_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_set_introductoryPrice_Internal_set_Void_String_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_set_introductoryPricePeriod_Internal_set_Void_String_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_set_introductoryPriceCycles_Internal_set_Void_Int32_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_String_Decimal_0;
	}
}
