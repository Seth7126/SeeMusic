using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Btls
{
	// Token: 0x0200008B RID: 139
	public class MonoBtlsX509 : MonoBtlsObject
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0001CC94 File Offset: 0x0001AE94
		public new unsafe MonoBtlsX509.BoringX509Handle Handle
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 564956, RefRangeEnd = 564970, XrefRangeStart = 564953, XrefRangeEnd = 564956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509Handle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509.BoringX509Handle>(intPtr3) : null;
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001CCEC File Offset: 0x0001AEEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509(MonoBtlsX509.BoringX509Handle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509Handle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001CD50 File Offset: 0x0001AF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564970, XrefRangeEnd = 564972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_up_ref(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_up_ref_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001CDA4 File Offset: 0x0001AFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564972, XrefRangeEnd = 564974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_from_data(IntPtr data, int len, MonoBtlsX509Format format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_from_data_Private_Static_IntPtr_IntPtr_Int32_MonoBtlsX509Format_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001CE20 File Offset: 0x0001B020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564974, XrefRangeEnd = 564976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_get_subject_name(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_get_subject_name_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001CE74 File Offset: 0x0001B074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564976, XrefRangeEnd = 564978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_get_raw_data(IntPtr handle, IntPtr bio, MonoBtlsX509Format format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bio;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_get_raw_data_Private_Static_Int32_IntPtr_IntPtr_MonoBtlsX509Format_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001CEF0 File Offset: 0x0001B0F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564978, XrefRangeEnd = 564980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_cmp(IntPtr a, IntPtr b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_cmp_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001CF58 File Offset: 0x0001B158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564980, XrefRangeEnd = 564982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_x509_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001CFA0 File Offset: 0x0001B1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564982, XrefRangeEnd = 564984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_add_explicit_trust(IntPtr handle, MonoBtlsX509TrustKind kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_add_explicit_trust_Private_Static_Int32_IntPtr_MonoBtlsX509TrustKind_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001D008 File Offset: 0x0001B208
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 565001, RefRangeEnd = 565011, XrefRangeStart = 564984, XrefRangeEnd = 565001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509 Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_Copy_Internal_MonoBtlsX509_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509>(intPtr3) : null;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001D060 File Offset: 0x0001B260
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 565040, RefRangeEnd = 565051, XrefRangeStart = 565011, XrefRangeEnd = 565040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509 LoadFromData(Il2CppStructArray<byte> buffer, MonoBtlsX509Format format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_LoadFromData_Public_Static_MonoBtlsX509_Il2CppStructArray_1_Byte_MonoBtlsX509Format_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509>(intPtr3) : null;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565051, XrefRangeEnd = 565068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Name GetSubjectName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_GetSubjectName_Public_MonoBtlsX509Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Name>(intPtr3) : null;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001D12C File Offset: 0x0001B32C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565093, RefRangeEnd = 565094, XrefRangeStart = 565068, XrefRangeEnd = 565093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetSubjectNameHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_GetSubjectNameHash_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001D17C File Offset: 0x0001B37C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 565112, RefRangeEnd = 565114, XrefRangeStart = 565094, XrefRangeEnd = 565112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetRawData(MonoBtlsX509Format format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_GetRawData_Public_Il2CppStructArray_1_Byte_MonoBtlsX509Format_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001D1E4 File Offset: 0x0001B3E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565118, RefRangeEnd = 565119, XrefRangeStart = 565114, XrefRangeEnd = 565118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(MonoBtlsX509 a, MonoBtlsX509 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_Compare_Public_Static_Int32_MonoBtlsX509_MonoBtlsX509_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001D254 File Offset: 0x0001B454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565119, XrefRangeEnd = 565127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddExplicitTrust(MonoBtlsX509TrustKind kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.NativeMethodInfoPtr_AddExplicitTrust_Public_Void_MonoBtlsX509TrustKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001D2A8 File Offset: 0x0001B4A8
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509()
		{
			Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr);
			MonoBtlsX509.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509Handle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663923);
			MonoBtlsX509.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509Handle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663924);
			MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_up_ref_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663925);
			MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_from_data_Private_Static_IntPtr_IntPtr_Int32_MonoBtlsX509Format_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663926);
			MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_get_subject_name_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663927);
			MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_get_raw_data_Private_Static_Int32_IntPtr_IntPtr_MonoBtlsX509Format_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663928);
			MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_cmp_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663929);
			MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663930);
			MonoBtlsX509.NativeMethodInfoPtr_mono_btls_x509_add_explicit_trust_Private_Static_Int32_IntPtr_MonoBtlsX509TrustKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663931);
			MonoBtlsX509.NativeMethodInfoPtr_Copy_Internal_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663932);
			MonoBtlsX509.NativeMethodInfoPtr_LoadFromData_Public_Static_MonoBtlsX509_Il2CppStructArray_1_Byte_MonoBtlsX509Format_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663933);
			MonoBtlsX509.NativeMethodInfoPtr_GetSubjectName_Public_MonoBtlsX509Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663934);
			MonoBtlsX509.NativeMethodInfoPtr_GetSubjectNameHash_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663935);
			MonoBtlsX509.NativeMethodInfoPtr_GetRawData_Public_Il2CppStructArray_1_Byte_MonoBtlsX509Format_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663936);
			MonoBtlsX509.NativeMethodInfoPtr_Compare_Public_Static_Int32_MonoBtlsX509_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663937);
			MonoBtlsX509.NativeMethodInfoPtr_AddExplicitTrust_Public_Void_MonoBtlsX509TrustKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, 100663938);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsX509(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509Handle_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringX509Handle_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_up_ref_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_from_data_Private_Static_IntPtr_IntPtr_Int32_MonoBtlsX509Format_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_get_subject_name_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_get_raw_data_Private_Static_Int32_IntPtr_IntPtr_MonoBtlsX509Format_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_cmp_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_free_Private_Static_Void_IntPtr_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_add_explicit_trust_Private_Static_Int32_IntPtr_MonoBtlsX509TrustKind_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_MonoBtlsX509_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_LoadFromData_Public_Static_MonoBtlsX509_Il2CppStructArray_1_Byte_MonoBtlsX509Format_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_GetSubjectName_Public_MonoBtlsX509Name_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_GetSubjectNameHash_Public_Int64_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_GetRawData_Public_Il2CppStructArray_1_Byte_MonoBtlsX509Format_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_MonoBtlsX509_MonoBtlsX509_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_AddExplicitTrust_Public_Void_MonoBtlsX509TrustKind_0;

		// Token: 0x0200008C RID: 140
		public class BoringX509Handle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x06000580 RID: 1408 RVA: 0x0001D418 File Offset: 0x0001B618
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564945, XrefRangeEnd = 564950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509.BoringX509Handle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000581 RID: 1409 RVA: 0x0001D474 File Offset: 0x0001B674
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564950, XrefRangeEnd = 564953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntPtr StealHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509.BoringX509Handle.NativeMethodInfoPtr_StealHandle_Public_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000582 RID: 1410 RVA: 0x0001D4C4 File Offset: 0x0001B6C4
			// Note: this type is marked as 'beforefieldinit'.
			static BoringX509Handle()
			{
				Il2CppClassPointerStore<MonoBtlsX509.BoringX509Handle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509>.NativeClassPtr, "BoringX509Handle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509.BoringX509Handle>.NativeClassPtr);
				MonoBtlsX509.BoringX509Handle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509.BoringX509Handle>.NativeClassPtr, 100663940);
				MonoBtlsX509.BoringX509Handle.NativeMethodInfoPtr_StealHandle_Public_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509.BoringX509Handle>.NativeClassPtr, 100663941);
			}

			// Token: 0x06000583 RID: 1411 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringX509Handle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040003C9 RID: 969
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;

			// Token: 0x040003CA RID: 970
			private static readonly IntPtr NativeMethodInfoPtr_StealHandle_Public_IntPtr_0;
		}
	}
}
