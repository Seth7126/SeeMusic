using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Btls
{
	// Token: 0x02000099 RID: 153
	public class MonoBtlsX509Name : MonoBtlsObject
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x0001EF74 File Offset: 0x0001D174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565478, XrefRangeEnd = 565480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long mono_btls_x509_name_hash(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_hash_Private_Static_Int64_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001EFC8 File Offset: 0x0001D1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565480, XrefRangeEnd = 565482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_name_get_entry_count(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_count_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001F01C File Offset: 0x0001D21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565482, XrefRangeEnd = 565484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509NameEntryType mono_btls_x509_name_get_entry_type(IntPtr name, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_type_Private_Static_MonoBtlsX509NameEntryType_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001F084 File Offset: 0x0001D284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565484, XrefRangeEnd = 565486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_name_get_entry_oid(IntPtr name, int index, IntPtr buffer, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_oid_Private_Static_Int32_IntPtr_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001F110 File Offset: 0x0001D310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565486, XrefRangeEnd = 565488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_name_get_entry_oid_data(IntPtr name, int index, out IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_oid_data_Private_Static_Int32_IntPtr_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001F18C File Offset: 0x0001D38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565488, XrefRangeEnd = 565490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_name_get_entry_value(IntPtr name, int index, out int tag, out IntPtr str)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tag;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &str;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_value_Private_Static_Int32_IntPtr_Int32_byref_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001F21C File Offset: 0x0001D41C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565490, XrefRangeEnd = 565492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_name_from_data(void* data, int len, int use_canon_enc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use_canon_enc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_from_data_Private_Static_IntPtr_ptr_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001F29C File Offset: 0x0001D49C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565492, XrefRangeEnd = 565494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_x509_name_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0001F2E4 File Offset: 0x0001D4E4
		public new unsafe MonoBtlsX509Name.BoringX509NameHandle Handle
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 565497, RefRangeEnd = 565505, XrefRangeStart = 565494, XrefRangeEnd = 565497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509NameHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Name.BoringX509NameHandle>(intPtr3) : null;
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001F33C File Offset: 0x0001D53C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Name(MonoBtlsX509Name.BoringX509NameHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509NameHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001F3A0 File Offset: 0x0001D5A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 565508, RefRangeEnd = 565510, XrefRangeStart = 565505, XrefRangeEnd = 565508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_GetHash_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001F3F0 File Offset: 0x0001D5F0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 565513, RefRangeEnd = 565518, XrefRangeStart = 565510, XrefRangeEnd = 565513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetEntryCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001F440 File Offset: 0x0001D640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565518, XrefRangeEnd = 565522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509NameEntryType GetEntryType(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryType_Public_MonoBtlsX509NameEntryType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565543, RefRangeEnd = 565544, XrefRangeStart = 565522, XrefRangeEnd = 565543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetEntryOid(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryOid_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001F504 File Offset: 0x0001D704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565544, XrefRangeEnd = 565557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetEntryOidData(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryOidData_Public_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001F56C File Offset: 0x0001D76C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565575, RefRangeEnd = 565576, XrefRangeStart = 565557, XrefRangeEnd = 565575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetEntryValue(int index, out int tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryValue_Public_String_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001F5E0 File Offset: 0x0001D7E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565576, XrefRangeEnd = 565590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509Name CreateFromData(Il2CppStructArray<byte> data, bool use_canon_enc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use_canon_enc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.NativeMethodInfoPtr_CreateFromData_Public_Static_MonoBtlsX509Name_Il2CppStructArray_1_Byte_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Name>(intPtr3) : null;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001F654 File Offset: 0x0001D854
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509Name()
		{
			Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509Name");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_hash_Private_Static_Int64_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663990);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_count_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663991);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_type_Private_Static_MonoBtlsX509NameEntryType_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663992);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_oid_Private_Static_Int32_IntPtr_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663993);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_oid_data_Private_Static_Int32_IntPtr_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663994);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_get_entry_value_Private_Static_Int32_IntPtr_Int32_byref_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663995);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_from_data_Private_Static_IntPtr_ptr_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663996);
			MonoBtlsX509Name.NativeMethodInfoPtr_mono_btls_x509_name_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663997);
			MonoBtlsX509Name.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509NameHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663998);
			MonoBtlsX509Name.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509NameHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100663999);
			MonoBtlsX509Name.NativeMethodInfoPtr_GetHash_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100664000);
			MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100664001);
			MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryType_Public_MonoBtlsX509NameEntryType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100664002);
			MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryOid_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100664003);
			MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryOidData_Public_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100664004);
			MonoBtlsX509Name.NativeMethodInfoPtr_GetEntryValue_Public_String_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100664005);
			MonoBtlsX509Name.NativeMethodInfoPtr_CreateFromData_Public_Static_MonoBtlsX509Name_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, 100664006);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsX509Name(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_hash_Private_Static_Int64_IntPtr_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_get_entry_count_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_get_entry_type_Private_Static_MonoBtlsX509NameEntryType_IntPtr_Int32_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_get_entry_oid_Private_Static_Int32_IntPtr_Int32_IntPtr_Int32_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_get_entry_oid_data_Private_Static_Int32_IntPtr_Int32_byref_IntPtr_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_get_entry_value_Private_Static_Int32_IntPtr_Int32_byref_Int32_byref_IntPtr_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_from_data_Private_Static_IntPtr_ptr_Void_Int32_Int32_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_name_free_Private_Static_Void_IntPtr_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509NameHandle_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringX509NameHandle_0;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_GetHash_Public_Int64_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr_GetEntryCount_Public_Int32_0;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeMethodInfoPtr_GetEntryType_Public_MonoBtlsX509NameEntryType_Int32_0;

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeMethodInfoPtr_GetEntryOid_Public_String_Int32_0;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeMethodInfoPtr_GetEntryOidData_Public_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeMethodInfoPtr_GetEntryValue_Public_String_Int32_byref_Int32_0;

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromData_Public_Static_MonoBtlsX509Name_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x0200009A RID: 154
		public class BoringX509NameHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060005EC RID: 1516 RVA: 0x0001F7D8 File Offset: 0x0001D9D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565475, XrefRangeEnd = 565476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BoringX509NameHandle(IntPtr handle, bool ownsHandle)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509Name.BoringX509NameHandle>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref handle;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ownsHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Name.BoringX509NameHandle.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005ED RID: 1517 RVA: 0x0001F848 File Offset: 0x0001DA48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565476, XrefRangeEnd = 565478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509Name.BoringX509NameHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x0001F8A4 File Offset: 0x0001DAA4
			// Note: this type is marked as 'beforefieldinit'.
			static BoringX509NameHandle()
			{
				Il2CppClassPointerStore<MonoBtlsX509Name.BoringX509NameHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509Name>.NativeClassPtr, "BoringX509NameHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509Name.BoringX509NameHandle>.NativeClassPtr);
				MonoBtlsX509Name.BoringX509NameHandle.NativeFieldInfoPtr_dontFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509Name.BoringX509NameHandle>.NativeClassPtr, "dontFree");
				MonoBtlsX509Name.BoringX509NameHandle.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name.BoringX509NameHandle>.NativeClassPtr, 100664007);
				MonoBtlsX509Name.BoringX509NameHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Name.BoringX509NameHandle>.NativeClassPtr, 100664008);
			}

			// Token: 0x060005EF RID: 1519 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringX509NameHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0001F90C File Offset: 0x0001DB0C
			// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0001F934 File Offset: 0x0001DB34
			public unsafe bool dontFree
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Name.BoringX509NameHandle.NativeFieldInfoPtr_dontFree);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509Name.BoringX509NameHandle.NativeFieldInfoPtr_dontFree)) = value;
				}
			}

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeFieldInfoPtr_dontFree;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0;

			// Token: 0x04000463 RID: 1123
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
