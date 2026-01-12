using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Principal
{
	// Token: 0x020003EC RID: 1004
	public class WellKnownAccount : Object
	{
		// Token: 0x17000A72 RID: 2674
		// (set) Token: 0x06003106 RID: 12550 RVA: 0x00113D54 File Offset: 0x00111F54
		public unsafe WellKnownSidType WellKnownValue
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_set_WellKnownValue_Public_set_Void_WellKnownSidType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x00113DA8 File Offset: 0x00111FA8
		// (set) Token: 0x06003108 RID: 12552 RVA: 0x00113DF8 File Offset: 0x00111FF8
		public unsafe bool IsAbsolute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_get_IsAbsolute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_set_IsAbsolute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06003109 RID: 12553 RVA: 0x00113E4C File Offset: 0x0011204C
		// (set) Token: 0x0600310A RID: 12554 RVA: 0x00113E98 File Offset: 0x00112098
		public unsafe string Sid
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_get_Sid_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_set_Sid_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (set) Token: 0x0600310B RID: 12555 RVA: 0x00113EF4 File Offset: 0x001120F4
		public unsafe string Rid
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_set_Rid_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x00113F50 File Offset: 0x00112150
		// (set) Token: 0x0600310D RID: 12557 RVA: 0x00113F9C File Offset: 0x0011219C
		public unsafe string Name
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x00113FF8 File Offset: 0x001121F8
		// (set) Token: 0x0600310F RID: 12559 RVA: 0x00114044 File Offset: 0x00112244
		public unsafe string SddlForm
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_get_SddlForm_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_set_SddlForm_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x001140A0 File Offset: 0x001122A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316408, XrefRangeEnd = 1316414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WellKnownAccount LookupBySid(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_LookupBySid_Public_Static_WellKnownAccount_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WellKnownAccount>(intPtr3) : null;
			}
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x00114100 File Offset: 0x00112300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316414, XrefRangeEnd = 1316420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WellKnownAccount LookupByName(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_LookupByName_Public_Static_WellKnownAccount_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WellKnownAccount>(intPtr3) : null;
			}
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x00114160 File Offset: 0x00112360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316420, XrefRangeEnd = 1316426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WellKnownAccount LookupBySddlForm(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr_LookupBySddlForm_Public_Static_WellKnownAccount_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WellKnownAccount>(intPtr3) : null;
			}
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x001141C0 File Offset: 0x001123C0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WellKnownAccount()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WellKnownAccount.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x0011420C File Offset: 0x0011240C
		// Note: this type is marked as 'beforefieldinit'.
		static WellKnownAccount()
		{
			Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Principal", "WellKnownAccount");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr);
			WellKnownAccount.NativeFieldInfoPtr_field_Private_WellKnownSidType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, "<WellKnownValue>k__BackingField");
			WellKnownAccount.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, "<IsAbsolute>k__BackingField");
			WellKnownAccount.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, "<Sid>k__BackingField");
			WellKnownAccount.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, "<Rid>k__BackingField");
			WellKnownAccount.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, "<Name>k__BackingField");
			WellKnownAccount.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, "<SddlForm>k__BackingField");
			WellKnownAccount.NativeFieldInfoPtr_accounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, "accounts");
			WellKnownAccount.NativeMethodInfoPtr_set_WellKnownValue_Public_set_Void_WellKnownSidType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670217);
			WellKnownAccount.NativeMethodInfoPtr_get_IsAbsolute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670218);
			WellKnownAccount.NativeMethodInfoPtr_set_IsAbsolute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670219);
			WellKnownAccount.NativeMethodInfoPtr_get_Sid_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670220);
			WellKnownAccount.NativeMethodInfoPtr_set_Sid_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670221);
			WellKnownAccount.NativeMethodInfoPtr_set_Rid_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670222);
			WellKnownAccount.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670223);
			WellKnownAccount.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670224);
			WellKnownAccount.NativeMethodInfoPtr_get_SddlForm_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670225);
			WellKnownAccount.NativeMethodInfoPtr_set_SddlForm_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670226);
			WellKnownAccount.NativeMethodInfoPtr_LookupBySid_Public_Static_WellKnownAccount_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670227);
			WellKnownAccount.NativeMethodInfoPtr_LookupByName_Public_Static_WellKnownAccount_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670228);
			WellKnownAccount.NativeMethodInfoPtr_LookupBySddlForm_Public_Static_WellKnownAccount_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670229);
			WellKnownAccount.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WellKnownAccount>.NativeClassPtr, 100670230);
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x0000215C File Offset: 0x0000035C
		public WellKnownAccount(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06003116 RID: 12566 RVA: 0x001143E0 File Offset: 0x001125E0
		// (set) Token: 0x06003117 RID: 12567 RVA: 0x00114408 File Offset: 0x00112608
		public unsafe WellKnownSidType field_Private_WellKnownSidType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_WellKnownSidType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_WellKnownSidType_0)) = value;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06003118 RID: 12568 RVA: 0x0011442C File Offset: 0x0011262C
		// (set) Token: 0x06003119 RID: 12569 RVA: 0x00114454 File Offset: 0x00112654
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x0600311A RID: 12570 RVA: 0x00114478 File Offset: 0x00112678
		// (set) Token: 0x0600311B RID: 12571 RVA: 0x001144A1 File Offset: 0x001126A1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x0600311C RID: 12572 RVA: 0x001144C8 File Offset: 0x001126C8
		// (set) Token: 0x0600311D RID: 12573 RVA: 0x001144F1 File Offset: 0x001126F1
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x0600311E RID: 12574 RVA: 0x00114518 File Offset: 0x00112718
		// (set) Token: 0x0600311F RID: 12575 RVA: 0x00114541 File Offset: 0x00112741
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06003120 RID: 12576 RVA: 0x00114568 File Offset: 0x00112768
		// (set) Token: 0x06003121 RID: 12577 RVA: 0x00114591 File Offset: 0x00112791
		public unsafe string field_Private_String_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WellKnownAccount.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06003122 RID: 12578 RVA: 0x001145B8 File Offset: 0x001127B8
		// (set) Token: 0x06003123 RID: 12579 RVA: 0x001145E3 File Offset: 0x001127E3
		public unsafe static Il2CppReferenceArray<WellKnownAccount> accounts
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WellKnownAccount.NativeFieldInfoPtr_accounts, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<WellKnownAccount>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WellKnownAccount.NativeFieldInfoPtr_accounts, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002AA9 RID: 10921
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_WellKnownSidType_0;

		// Token: 0x04002AAA RID: 10922
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04002AAB RID: 10923
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04002AAC RID: 10924
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04002AAD RID: 10925
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x04002AAE RID: 10926
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

		// Token: 0x04002AAF RID: 10927
		private static readonly IntPtr NativeFieldInfoPtr_accounts;

		// Token: 0x04002AB0 RID: 10928
		private static readonly IntPtr NativeMethodInfoPtr_set_WellKnownValue_Public_set_Void_WellKnownSidType_0;

		// Token: 0x04002AB1 RID: 10929
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAbsolute_Public_get_Boolean_0;

		// Token: 0x04002AB2 RID: 10930
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAbsolute_Public_set_Void_Boolean_0;

		// Token: 0x04002AB3 RID: 10931
		private static readonly IntPtr NativeMethodInfoPtr_get_Sid_Public_get_String_0;

		// Token: 0x04002AB4 RID: 10932
		private static readonly IntPtr NativeMethodInfoPtr_set_Sid_Public_set_Void_String_0;

		// Token: 0x04002AB5 RID: 10933
		private static readonly IntPtr NativeMethodInfoPtr_set_Rid_Public_set_Void_String_0;

		// Token: 0x04002AB6 RID: 10934
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04002AB7 RID: 10935
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x04002AB8 RID: 10936
		private static readonly IntPtr NativeMethodInfoPtr_get_SddlForm_Public_get_String_0;

		// Token: 0x04002AB9 RID: 10937
		private static readonly IntPtr NativeMethodInfoPtr_set_SddlForm_Public_set_Void_String_0;

		// Token: 0x04002ABA RID: 10938
		private static readonly IntPtr NativeMethodInfoPtr_LookupBySid_Public_Static_WellKnownAccount_String_0;

		// Token: 0x04002ABB RID: 10939
		private static readonly IntPtr NativeMethodInfoPtr_LookupByName_Public_Static_WellKnownAccount_String_0;

		// Token: 0x04002ABC RID: 10940
		private static readonly IntPtr NativeMethodInfoPtr_LookupBySddlForm_Public_Static_WellKnownAccount_String_0;

		// Token: 0x04002ABD RID: 10941
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
