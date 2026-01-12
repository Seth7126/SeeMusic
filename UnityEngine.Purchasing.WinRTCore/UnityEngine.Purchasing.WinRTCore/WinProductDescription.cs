using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Default
{
	// Token: 0x02000004 RID: 4
	public class WinProductDescription : Object
	{
		// Token: 0x1700000A RID: 10
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000022F0 File Offset: 0x000004F0
		public unsafe string platformSpecificID
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_platformSpecificID_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x0600000B RID: 11 RVA: 0x0000234C File Offset: 0x0000054C
		public unsafe string price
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_price_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000023A8 File Offset: 0x000005A8
		public unsafe string title
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_title_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002404 File Offset: 0x00000604
		public unsafe string description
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_description_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002460 File Offset: 0x00000660
		public unsafe string ISOCurrencyCode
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_ISOCurrencyCode_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000024BC File Offset: 0x000006BC
		public unsafe Decimal priceDecimal
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_priceDecimal_Private_set_Void_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002510 File Offset: 0x00000710
		public unsafe string receipt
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_receipt_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000256C File Offset: 0x0000076C
		public unsafe string transactionID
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_transactionID_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000025C8 File Offset: 0x000007C8
		public unsafe bool consumable
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr_set_consumable_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000261C File Offset: 0x0000081C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186016, RefRangeEnd = 1186017, XrefRangeStart = 1186008, XrefRangeEnd = 1186016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WinProductDescription(string id, string price, string title, string description, string isoCode, Decimal priceD, string receipt = null, string transactionId = null, bool consumable = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(price);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(description);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(isoCode);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref priceD;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref consumable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinProductDescription.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Decimal_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002738 File Offset: 0x00000938
		// Note: this type is marked as 'beforefieldinit'.
		static WinProductDescription()
		{
			Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.WinRTCore.dll", "UnityEngine.Purchasing.Default", "WinProductDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr);
			WinProductDescription.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<platformSpecificID>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<price>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<title>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<description>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_String_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<ISOCurrencyCode>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_Decimal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<priceDecimal>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_String_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<receipt>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_String_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<transactionID>k__BackingField");
			WinProductDescription.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, "<consumable>k__BackingField");
			WinProductDescription.NativeMethodInfoPtr_set_platformSpecificID_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663302);
			WinProductDescription.NativeMethodInfoPtr_set_price_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663303);
			WinProductDescription.NativeMethodInfoPtr_set_title_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663304);
			WinProductDescription.NativeMethodInfoPtr_set_description_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663305);
			WinProductDescription.NativeMethodInfoPtr_set_ISOCurrencyCode_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663306);
			WinProductDescription.NativeMethodInfoPtr_set_priceDecimal_Private_set_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663307);
			WinProductDescription.NativeMethodInfoPtr_set_receipt_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663308);
			WinProductDescription.NativeMethodInfoPtr_set_transactionID_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663309);
			WinProductDescription.NativeMethodInfoPtr_set_consumable_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663310);
			WinProductDescription.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Decimal_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinProductDescription>.NativeClassPtr, 100663311);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000028E4 File Offset: 0x00000AE4
		public WinProductDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000028F0 File Offset: 0x00000AF0
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002919 File Offset: 0x00000B19
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002969 File Offset: 0x00000B69
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002990 File Offset: 0x00000B90
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000029B9 File Offset: 0x00000BB9
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000029E0 File Offset: 0x00000BE0
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002A09 File Offset: 0x00000C09
		public unsafe string field_Private_String_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002A30 File Offset: 0x00000C30
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002A59 File Offset: 0x00000C59
		public unsafe string field_Private_String_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_4);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_4), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002A80 File Offset: 0x00000C80
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002AA8 File Offset: 0x00000CA8
		public unsafe Decimal field_Private_Decimal_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_Decimal_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_Decimal_0)) = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002ACC File Offset: 0x00000CCC
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002AF5 File Offset: 0x00000CF5
		public unsafe string field_Private_String_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_5);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_5), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002B1C File Offset: 0x00000D1C
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002B45 File Offset: 0x00000D45
		public unsafe string field_Private_String_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_6);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_String_6), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002B6C File Offset: 0x00000D6C
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002B94 File Offset: 0x00000D94
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinProductDescription.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_4;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Decimal_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_5;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_6;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_set_platformSpecificID_Private_set_Void_String_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_set_price_Private_set_Void_String_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_set_title_Private_set_Void_String_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_set_description_Private_set_Void_String_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_set_ISOCurrencyCode_Private_set_Void_String_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_set_priceDecimal_Private_set_Void_Decimal_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_set_receipt_Private_set_Void_String_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_set_transactionID_Private_set_Void_String_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_set_consumable_Private_set_Void_Boolean_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Decimal_String_String_Boolean_0;
	}
}
