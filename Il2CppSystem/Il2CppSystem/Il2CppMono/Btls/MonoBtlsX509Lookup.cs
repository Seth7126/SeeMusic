using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMono.Btls
{
	// Token: 0x02000092 RID: 146
	public class MonoBtlsX509Lookup : MonoBtlsObject
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001DB54 File Offset: 0x0001BD54
		public new unsafe MonoBtlsX509Lookup.BoringX509LookupHandle Handle
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 565214, RefRangeEnd = 565219, XrefRangeStart = 565211, XrefRangeEnd = 565214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509LookupHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Lookup.BoringX509LookupHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001DBAC File Offset: 0x0001BDAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565219, XrefRangeEnd = 565221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_lookup_new(IntPtr store, MonoBtlsX509LookupType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref store;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_new_Private_Static_IntPtr_IntPtr_MonoBtlsX509LookupType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001DC14 File Offset: 0x0001BE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565221, XrefRangeEnd = 565223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_lookup_add_dir(IntPtr handle, IntPtr dir, MonoBtlsX509FileType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dir;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_add_dir_Private_Static_Int32_IntPtr_IntPtr_MonoBtlsX509FileType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001DC90 File Offset: 0x0001BE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565223, XrefRangeEnd = 565225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_lookup_add_mono(IntPtr handle, IntPtr monoLookup)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref monoLookup;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_add_mono_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001DCF8 File Offset: 0x0001BEF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565225, XrefRangeEnd = 565227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_x509_lookup_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001DD40 File Offset: 0x0001BF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565227, XrefRangeEnd = 565229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_lookup_peek_lookup(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_peek_lookup_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001DD94 File Offset: 0x0001BF94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565229, XrefRangeEnd = 565239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509Lookup.BoringX509LookupHandle Create_internal(MonoBtlsX509Store store, MonoBtlsX509LookupType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_Create_internal_Private_Static_BoringX509LookupHandle_MonoBtlsX509Store_MonoBtlsX509LookupType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Lookup.BoringX509LookupHandle>(intPtr3) : null;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001DE08 File Offset: 0x0001C008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 565251, RefRangeEnd = 565254, XrefRangeStart = 565239, XrefRangeEnd = 565251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Lookup(MonoBtlsX509Store store, MonoBtlsX509LookupType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr__ctor_Internal_Void_MonoBtlsX509Store_MonoBtlsX509LookupType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001DE80 File Offset: 0x0001C080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565254, XrefRangeEnd = 565257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetNativeLookup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_GetNativeLookup_Internal_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001DED0 File Offset: 0x0001C0D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565272, RefRangeEnd = 565273, XrefRangeStart = 565257, XrefRangeEnd = 565272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDirectory(string dir, MonoBtlsX509FileType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dir);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_AddDirectory_Public_Void_String_MonoBtlsX509FileType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001DF3C File Offset: 0x0001C13C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565304, RefRangeEnd = 565305, XrefRangeStart = 565273, XrefRangeEnd = 565304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMono(MonoBtlsX509LookupMono monoLookup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(monoLookup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_AddMono_Internal_Void_MonoBtlsX509LookupMono_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001DF98 File Offset: 0x0001C198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565305, XrefRangeEnd = 565313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCertificate(MonoBtlsX509 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Lookup.NativeMethodInfoPtr_AddCertificate_Internal_Void_MonoBtlsX509_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001DFF4 File Offset: 0x0001C1F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565313, XrefRangeEnd = 565332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509Lookup.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001E044 File Offset: 0x0001C244
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509Lookup()
		{
			Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509Lookup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr);
			MonoBtlsX509Lookup.NativeFieldInfoPtr_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, "store");
			MonoBtlsX509Lookup.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, "type");
			MonoBtlsX509Lookup.NativeFieldInfoPtr_monoLookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, "monoLookups");
			MonoBtlsX509Lookup.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509LookupHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663957);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_new_Private_Static_IntPtr_IntPtr_MonoBtlsX509LookupType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663958);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_add_dir_Private_Static_Int32_IntPtr_IntPtr_MonoBtlsX509FileType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663959);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_add_mono_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663960);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663961);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_mono_btls_x509_lookup_peek_lookup_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663962);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_Create_internal_Private_Static_BoringX509LookupHandle_MonoBtlsX509Store_MonoBtlsX509LookupType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663963);
			MonoBtlsX509Lookup.NativeMethodInfoPtr__ctor_Internal_Void_MonoBtlsX509Store_MonoBtlsX509LookupType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663964);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_GetNativeLookup_Internal_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663965);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_AddDirectory_Public_Void_String_MonoBtlsX509FileType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663966);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_AddMono_Internal_Void_MonoBtlsX509LookupMono_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663967);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_AddCertificate_Internal_Void_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663968);
			MonoBtlsX509Lookup.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, 100663969);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsX509Lookup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001E1B4 File Offset: 0x0001C3B4
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0001E1E8 File Offset: 0x0001C3E8
		public unsafe MonoBtlsX509Store store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Lookup.NativeFieldInfoPtr_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Lookup.NativeFieldInfoPtr_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001E210 File Offset: 0x0001C410
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0001E238 File Offset: 0x0001C438
		public unsafe MonoBtlsX509LookupType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Lookup.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Lookup.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001E25C File Offset: 0x0001C45C
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0001E290 File Offset: 0x0001C490
		public unsafe List<MonoBtlsX509LookupMono> monoLookups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Lookup.NativeFieldInfoPtr_monoLookups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MonoBtlsX509LookupMono>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Lookup.NativeFieldInfoPtr_monoLookups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeFieldInfoPtr_store;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeFieldInfoPtr_monoLookups;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509LookupHandle_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_new_Private_Static_IntPtr_IntPtr_MonoBtlsX509LookupType_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_add_dir_Private_Static_Int32_IntPtr_IntPtr_MonoBtlsX509FileType_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_add_mono_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_free_Private_Static_Void_IntPtr_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_peek_lookup_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_Create_internal_Private_Static_BoringX509LookupHandle_MonoBtlsX509Store_MonoBtlsX509LookupType_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_MonoBtlsX509Store_MonoBtlsX509LookupType_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeLookup_Internal_IntPtr_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_AddDirectory_Public_Void_String_MonoBtlsX509FileType_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_AddMono_Internal_Void_MonoBtlsX509LookupMono_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_AddCertificate_Internal_Void_MonoBtlsX509_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Virtual_Void_0;

		// Token: 0x02000093 RID: 147
		public class BoringX509LookupHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060005AB RID: 1451 RVA: 0x0001E2B8 File Offset: 0x0001C4B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565209, XrefRangeEnd = 565211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509Lookup.BoringX509LookupHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x0001E313 File Offset: 0x0001C513
			// Note: this type is marked as 'beforefieldinit'.
			static BoringX509LookupHandle()
			{
				Il2CppClassPointerStore<MonoBtlsX509Lookup.BoringX509LookupHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509Lookup>.NativeClassPtr, "BoringX509LookupHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509Lookup.BoringX509LookupHandle>.NativeClassPtr);
				MonoBtlsX509Lookup.BoringX509LookupHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Lookup.BoringX509LookupHandle>.NativeClassPtr, 100663971);
			}

			// Token: 0x060005AD RID: 1453 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringX509LookupHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000430 RID: 1072
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
