using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;

namespace Il2CppMono.Btls
{
	// Token: 0x02000079 RID: 121
	public class MonoBtlsPkcs12 : MonoBtlsObject
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00017ED8 File Offset: 0x000160D8
		public new unsafe MonoBtlsPkcs12.BoringPkcs12Handle Handle
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 563695, RefRangeEnd = 563702, XrefRangeStart = 563692, XrefRangeEnd = 563695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_get_Handle_Internal_get_BoringPkcs12Handle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsPkcs12.BoringPkcs12Handle>(intPtr3) : null;
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00017F30 File Offset: 0x00016130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563702, XrefRangeEnd = 563704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_pkcs12_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00017F78 File Offset: 0x00016178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563704, XrefRangeEnd = 563706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_pkcs12_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00017FBC File Offset: 0x000161BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563706, XrefRangeEnd = 563708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_pkcs12_get_count(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_get_count_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00018010 File Offset: 0x00016210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563708, XrefRangeEnd = 563710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_pkcs12_get_cert(IntPtr Handle, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_get_cert_Private_Static_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00018078 File Offset: 0x00016278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563710, XrefRangeEnd = 563713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_pkcs12_import(IntPtr chain, void* data, int len, SafePasswordHandle password)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chain;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_import_Private_Static_Int32_IntPtr_ptr_Void_Int32_SafePasswordHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00018110 File Offset: 0x00016310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563713, XrefRangeEnd = 563715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_pkcs12_has_private_key(IntPtr pkcs12)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pkcs12;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_has_private_key_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00018164 File Offset: 0x00016364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563715, XrefRangeEnd = 563717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_pkcs12_get_private_key(IntPtr pkcs12)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pkcs12;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_get_private_key_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000181B8 File Offset: 0x000163B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 563726, RefRangeEnd = 563727, XrefRangeStart = 563717, XrefRangeEnd = 563726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsPkcs12()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00018204 File Offset: 0x00016404
		public unsafe int Count
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 563730, RefRangeEnd = 563732, XrefRangeStart = 563727, XrefRangeEnd = 563730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00018254 File Offset: 0x00016454
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563752, RefRangeEnd = 563754, XrefRangeStart = 563732, XrefRangeEnd = 563752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509 GetCertificate(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_GetCertificate_Public_MonoBtlsX509_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509>(intPtr3) : null;
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000182BC File Offset: 0x000164BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 563765, RefRangeEnd = 563768, XrefRangeStart = 563754, XrefRangeEnd = 563765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Import(Il2CppStructArray<byte> buffer, SafePasswordHandle password)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_Import_Public_Void_Il2CppStructArray_1_Byte_SafePasswordHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00018330 File Offset: 0x00016530
		public unsafe bool HasPrivateKey
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 563771, RefRangeEnd = 563772, XrefRangeStart = 563768, XrefRangeEnd = 563771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_get_HasPrivateKey_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00018380 File Offset: 0x00016580
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 563794, RefRangeEnd = 563795, XrefRangeStart = 563772, XrefRangeEnd = 563794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsKey GetPrivateKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsPkcs12.NativeMethodInfoPtr_GetPrivateKey_Public_MonoBtlsKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsKey>(intPtr3) : null;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000183D8 File Offset: 0x000165D8
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsPkcs12()
		{
			Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsPkcs12");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr);
			MonoBtlsPkcs12.NativeFieldInfoPtr_privateKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, "privateKey");
			MonoBtlsPkcs12.NativeMethodInfoPtr_get_Handle_Internal_get_BoringPkcs12Handle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663778);
			MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663779);
			MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663780);
			MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_get_count_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663781);
			MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_get_cert_Private_Static_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663782);
			MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_import_Private_Static_Int32_IntPtr_ptr_Void_Int32_SafePasswordHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663783);
			MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_has_private_key_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663784);
			MonoBtlsPkcs12.NativeMethodInfoPtr_mono_btls_pkcs12_get_private_key_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663785);
			MonoBtlsPkcs12.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663786);
			MonoBtlsPkcs12.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663787);
			MonoBtlsPkcs12.NativeMethodInfoPtr_GetCertificate_Public_MonoBtlsX509_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663788);
			MonoBtlsPkcs12.NativeMethodInfoPtr_Import_Public_Void_Il2CppStructArray_1_Byte_SafePasswordHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663789);
			MonoBtlsPkcs12.NativeMethodInfoPtr_get_HasPrivateKey_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663790);
			MonoBtlsPkcs12.NativeMethodInfoPtr_GetPrivateKey_Public_MonoBtlsKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, 100663791);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsPkcs12(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00018534 File Offset: 0x00016734
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00018568 File Offset: 0x00016768
		public unsafe MonoBtlsKey privateKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsPkcs12.NativeFieldInfoPtr_privateKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsKey>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsPkcs12.NativeFieldInfoPtr_privateKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeFieldInfoPtr_privateKey;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringPkcs12Handle_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_pkcs12_free_Private_Static_Void_IntPtr_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_pkcs12_new_Private_Static_IntPtr_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_pkcs12_get_count_Private_Static_Int32_IntPtr_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_pkcs12_get_cert_Private_Static_IntPtr_IntPtr_Int32_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_pkcs12_import_Private_Static_Int32_IntPtr_ptr_Void_Int32_SafePasswordHandle_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_pkcs12_has_private_key_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_pkcs12_get_private_key_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_GetCertificate_Public_MonoBtlsX509_Int32_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Void_Il2CppStructArray_1_Byte_SafePasswordHandle_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_get_HasPrivateKey_Public_get_Boolean_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_GetPrivateKey_Public_MonoBtlsKey_0;

		// Token: 0x0200007A RID: 122
		public class BoringPkcs12Handle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x0600049C RID: 1180 RVA: 0x00018590 File Offset: 0x00016790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563690, XrefRangeEnd = 563692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsPkcs12.BoringPkcs12Handle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600049D RID: 1181 RVA: 0x000185EB File Offset: 0x000167EB
			// Note: this type is marked as 'beforefieldinit'.
			static BoringPkcs12Handle()
			{
				Il2CppClassPointerStore<MonoBtlsPkcs12.BoringPkcs12Handle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsPkcs12>.NativeClassPtr, "BoringPkcs12Handle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsPkcs12.BoringPkcs12Handle>.NativeClassPtr);
				MonoBtlsPkcs12.BoringPkcs12Handle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsPkcs12.BoringPkcs12Handle>.NativeClassPtr, 100663793);
			}

			// Token: 0x0600049E RID: 1182 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringPkcs12Handle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000317 RID: 791
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
