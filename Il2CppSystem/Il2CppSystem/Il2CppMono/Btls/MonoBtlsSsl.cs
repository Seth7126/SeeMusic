using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x0200007F RID: 127
	public class MonoBtlsSsl : MonoBtlsObject
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x00019858 File Offset: 0x00017A58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564133, XrefRangeEnd = 564135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_destroy(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_destroy_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000198A0 File Offset: 0x00017AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564135, XrefRangeEnd = 564137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_ssl_new(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_new_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000198F4 File Offset: 0x00017AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564137, XrefRangeEnd = 564139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_use_certificate(IntPtr handle, IntPtr x509)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x509;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_use_certificate_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001995C File Offset: 0x00017B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564139, XrefRangeEnd = 564141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_use_private_key(IntPtr handle, IntPtr key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_use_private_key_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000199C4 File Offset: 0x00017BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564141, XrefRangeEnd = 564143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_add_chain_certificate(IntPtr handle, IntPtr x509)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x509;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_add_chain_certificate_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00019A2C File Offset: 0x00017C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564143, XrefRangeEnd = 564145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_accept(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_accept_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00019A80 File Offset: 0x00017C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564145, XrefRangeEnd = 564147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_connect(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_connect_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00019AD4 File Offset: 0x00017CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564147, XrefRangeEnd = 564149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_handshake(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_handshake_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00019B28 File Offset: 0x00017D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564149, XrefRangeEnd = 564151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_close(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_close_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00019B70 File Offset: 0x00017D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564151, XrefRangeEnd = 564153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_shutdown(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_shutdown_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00019BC4 File Offset: 0x00017DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564153, XrefRangeEnd = 564155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_set_quiet_shutdown(IntPtr handle, int mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_quiet_shutdown_Private_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00019C1C File Offset: 0x00017E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564155, XrefRangeEnd = 564157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_set_bio(IntPtr handle, IntPtr bio)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bio;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_bio_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00019C74 File Offset: 0x00017E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564157, XrefRangeEnd = 564159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_read(IntPtr handle, IntPtr data, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_read_Private_Static_Int32_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00019CF0 File Offset: 0x00017EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564159, XrefRangeEnd = 564161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_write(IntPtr handle, IntPtr data, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_write_Private_Static_Int32_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00019D6C File Offset: 0x00017F6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564163, RefRangeEnd = 564165, XrefRangeStart = 564161, XrefRangeEnd = 564163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_get_error(IntPtr handle, int ret_code)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ret_code;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_error_Private_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00019DD4 File Offset: 0x00017FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564165, XrefRangeEnd = 564167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_get_version(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_version_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00019E28 File Offset: 0x00018028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564167, XrefRangeEnd = 564169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_get_cipher(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_cipher_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00019E7C File Offset: 0x0001807C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564169, XrefRangeEnd = 564171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_ssl_get_peer_certificate(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_peer_certificate_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00019ED0 File Offset: 0x000180D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564171, XrefRangeEnd = 564173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_print_errors_cb(IntPtr func, IntPtr ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref func;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_print_errors_cb_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00019F28 File Offset: 0x00018128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564173, XrefRangeEnd = 564175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_set_server_name(IntPtr handle, IntPtr name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_server_name_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00019F90 File Offset: 0x00018190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564175, XrefRangeEnd = 564177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_ssl_get_server_name(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_server_name_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00019FE4 File Offset: 0x000181E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564177, XrefRangeEnd = 564179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_set_renegotiate_mode(IntPtr handle, int mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_renegotiate_mode_Private_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001A03C File Offset: 0x0001823C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564179, XrefRangeEnd = 564181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_renegotiate_pending(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_renegotiate_pending_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001A090 File Offset: 0x00018290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564181, XrefRangeEnd = 564191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsSsl.BoringSslHandle Create_internal(MonoBtlsSslCtx ctx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_Create_internal_Private_Static_BoringSslHandle_MonoBtlsSslCtx_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsSsl.BoringSslHandle>(intPtr3) : null;
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001A0F0 File Offset: 0x000182F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564219, RefRangeEnd = 564220, XrefRangeStart = 564191, XrefRangeEnd = 564219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSsl(MonoBtlsSslCtx ctx)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr__ctor_Public_Void_MonoBtlsSslCtx_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0001A154 File Offset: 0x00018354
		public new unsafe MonoBtlsSsl.BoringSslHandle Handle
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 564223, RefRangeEnd = 564245, XrefRangeStart = 564220, XrefRangeEnd = 564223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_get_Handle_Internal_get_BoringSslHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsSsl.BoringSslHandle>(intPtr3) : null;
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001A1AC File Offset: 0x000183AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564251, RefRangeEnd = 564252, XrefRangeStart = 564245, XrefRangeEnd = 564251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBio(MonoBtlsBio bio)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bio);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_SetBio_Public_Void_MonoBtlsBio_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001A208 File Offset: 0x00018408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564252, XrefRangeEnd = 564282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception ThrowError(string callerName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(callerName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_ThrowError_Private_Exception_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001A278 File Offset: 0x00018478
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 564289, RefRangeEnd = 564293, XrefRangeStart = 564282, XrefRangeEnd = 564289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslError GetError(int ret_code)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ret_code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_GetError_Private_MonoBtlsSslError_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001A2DC File Offset: 0x000184DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564298, RefRangeEnd = 564299, XrefRangeStart = 564293, XrefRangeEnd = 564298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCertificate(MonoBtlsX509 x509)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x509);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_SetCertificate_Public_Void_MonoBtlsX509_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001A338 File Offset: 0x00018538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564304, RefRangeEnd = 564305, XrefRangeStart = 564299, XrefRangeEnd = 564304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPrivateKey(MonoBtlsKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_SetPrivateKey_Public_Void_MonoBtlsKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001A394 File Offset: 0x00018594
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564310, RefRangeEnd = 564312, XrefRangeStart = 564305, XrefRangeEnd = 564310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddIntermediateCertificate(MonoBtlsX509 x509)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x509);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_AddIntermediateCertificate_Public_Void_MonoBtlsX509_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001A3F0 File Offset: 0x000185F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564318, RefRangeEnd = 564320, XrefRangeStart = 564312, XrefRangeEnd = 564318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslError Accept()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_Accept_Public_MonoBtlsSslError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001A440 File Offset: 0x00018640
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564326, RefRangeEnd = 564328, XrefRangeStart = 564320, XrefRangeEnd = 564326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslError Connect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_Connect_Public_MonoBtlsSslError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001A490 File Offset: 0x00018690
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564334, RefRangeEnd = 564336, XrefRangeStart = 564328, XrefRangeEnd = 564334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslError Handshake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_Handshake_Public_MonoBtlsSslError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001A4E0 File Offset: 0x000186E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564336, XrefRangeEnd = 564347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PrintErrorsCallback(IntPtr str, IntPtr len, IntPtr ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref str;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_PrintErrorsCallback_Private_Static_Int32_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001A55C File Offset: 0x0001875C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564360, RefRangeEnd = 564362, XrefRangeStart = 564347, XrefRangeEnd = 564360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetErrors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_GetErrors_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001A5A8 File Offset: 0x000187A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564371, RefRangeEnd = 564372, XrefRangeStart = 564362, XrefRangeEnd = 564371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrintErrors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_PrintErrors_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001A5EC File Offset: 0x000187EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564377, RefRangeEnd = 564378, XrefRangeStart = 564372, XrefRangeEnd = 564377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslError Read(IntPtr data, ref int dataSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_Read_Public_MonoBtlsSslError_IntPtr_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001A664 File Offset: 0x00018864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564384, RefRangeEnd = 564385, XrefRangeStart = 564378, XrefRangeEnd = 564384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslError Write(IntPtr data, ref int dataSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_Write_Public_MonoBtlsSslError_IntPtr_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001A6DC File Offset: 0x000188DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564389, RefRangeEnd = 564390, XrefRangeStart = 564385, XrefRangeEnd = 564389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_GetVersion_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001A72C File Offset: 0x0001892C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564397, RefRangeEnd = 564398, XrefRangeStart = 564390, XrefRangeEnd = 564397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCipher()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_GetCipher_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001A77C File Offset: 0x0001897C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564413, RefRangeEnd = 564414, XrefRangeStart = 564398, XrefRangeEnd = 564413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509 GetPeerCertificate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_GetPeerCertificate_Public_MonoBtlsX509_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509>(intPtr3) : null;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0001A7D4 File Offset: 0x000189D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564430, RefRangeEnd = 564431, XrefRangeStart = 564414, XrefRangeEnd = 564430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetServerName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_SetServerName_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001A830 File Offset: 0x00018A30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564442, RefRangeEnd = 564444, XrefRangeStart = 564431, XrefRangeEnd = 564442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetServerName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_GetServerName_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001A87C File Offset: 0x00018A7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564448, RefRangeEnd = 564449, XrefRangeStart = 564444, XrefRangeEnd = 564448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Shutdown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_Shutdown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001A8C0 File Offset: 0x00018AC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564453, RefRangeEnd = 564454, XrefRangeStart = 564449, XrefRangeEnd = 564453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetQuietShutdown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_SetQuietShutdown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001A904 File Offset: 0x00018B04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564454, XrefRangeEnd = 564458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsSsl.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001A954 File Offset: 0x00018B54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564462, RefRangeEnd = 564463, XrefRangeStart = 564458, XrefRangeEnd = 564462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenegotiateMode(MonoBtlsSslRenegotiateMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_SetRenegotiateMode_Public_Void_MonoBtlsSslRenegotiateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001A9A8 File Offset: 0x00018BA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564466, RefRangeEnd = 564467, XrefRangeStart = 564463, XrefRangeEnd = 564466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RenegotiatePending()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.NativeMethodInfoPtr_RenegotiatePending_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001A9F8 File Offset: 0x00018BF8
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsSsl()
		{
			Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsSsl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr);
			MonoBtlsSsl.NativeFieldInfoPtr_bio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, "bio");
			MonoBtlsSsl.NativeFieldInfoPtr_printErrorsFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, "printErrorsFunc");
			MonoBtlsSsl.NativeFieldInfoPtr_printErrorsFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, "printErrorsFuncPtr");
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_destroy_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663826);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_new_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663827);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_use_certificate_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663828);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_use_private_key_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663829);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_add_chain_certificate_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663830);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_accept_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663831);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_connect_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663832);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_handshake_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663833);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_close_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663834);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_shutdown_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663835);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_quiet_shutdown_Private_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663836);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_bio_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663837);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_read_Private_Static_Int32_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663838);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_write_Private_Static_Int32_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663839);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_error_Private_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663840);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_version_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663841);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_cipher_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663842);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_peer_certificate_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663843);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_print_errors_cb_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663844);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_server_name_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663845);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_get_server_name_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663846);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_set_renegotiate_mode_Private_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663847);
			MonoBtlsSsl.NativeMethodInfoPtr_mono_btls_ssl_renegotiate_pending_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663848);
			MonoBtlsSsl.NativeMethodInfoPtr_Create_internal_Private_Static_BoringSslHandle_MonoBtlsSslCtx_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663849);
			MonoBtlsSsl.NativeMethodInfoPtr__ctor_Public_Void_MonoBtlsSslCtx_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663850);
			MonoBtlsSsl.NativeMethodInfoPtr_get_Handle_Internal_get_BoringSslHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663851);
			MonoBtlsSsl.NativeMethodInfoPtr_SetBio_Public_Void_MonoBtlsBio_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663852);
			MonoBtlsSsl.NativeMethodInfoPtr_ThrowError_Private_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663853);
			MonoBtlsSsl.NativeMethodInfoPtr_GetError_Private_MonoBtlsSslError_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663854);
			MonoBtlsSsl.NativeMethodInfoPtr_SetCertificate_Public_Void_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663855);
			MonoBtlsSsl.NativeMethodInfoPtr_SetPrivateKey_Public_Void_MonoBtlsKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663856);
			MonoBtlsSsl.NativeMethodInfoPtr_AddIntermediateCertificate_Public_Void_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663857);
			MonoBtlsSsl.NativeMethodInfoPtr_Accept_Public_MonoBtlsSslError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663858);
			MonoBtlsSsl.NativeMethodInfoPtr_Connect_Public_MonoBtlsSslError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663859);
			MonoBtlsSsl.NativeMethodInfoPtr_Handshake_Public_MonoBtlsSslError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663860);
			MonoBtlsSsl.NativeMethodInfoPtr_PrintErrorsCallback_Private_Static_Int32_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663861);
			MonoBtlsSsl.NativeMethodInfoPtr_GetErrors_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663862);
			MonoBtlsSsl.NativeMethodInfoPtr_PrintErrors_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663863);
			MonoBtlsSsl.NativeMethodInfoPtr_Read_Public_MonoBtlsSslError_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663864);
			MonoBtlsSsl.NativeMethodInfoPtr_Write_Public_MonoBtlsSslError_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663865);
			MonoBtlsSsl.NativeMethodInfoPtr_GetVersion_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663866);
			MonoBtlsSsl.NativeMethodInfoPtr_GetCipher_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663867);
			MonoBtlsSsl.NativeMethodInfoPtr_GetPeerCertificate_Public_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663868);
			MonoBtlsSsl.NativeMethodInfoPtr_SetServerName_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663869);
			MonoBtlsSsl.NativeMethodInfoPtr_GetServerName_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663870);
			MonoBtlsSsl.NativeMethodInfoPtr_Shutdown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663871);
			MonoBtlsSsl.NativeMethodInfoPtr_SetQuietShutdown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663872);
			MonoBtlsSsl.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663873);
			MonoBtlsSsl.NativeMethodInfoPtr_SetRenegotiateMode_Public_Void_MonoBtlsSslRenegotiateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663874);
			MonoBtlsSsl.NativeMethodInfoPtr_RenegotiatePending_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, 100663875);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsSsl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0001AE4C File Offset: 0x0001904C
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x0001AE80 File Offset: 0x00019080
		public unsafe MonoBtlsBio bio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSsl.NativeFieldInfoPtr_bio);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsBio>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSsl.NativeFieldInfoPtr_bio), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001AEA8 File Offset: 0x000190A8
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0001AEDC File Offset: 0x000190DC
		public unsafe MonoBtlsSsl.PrintErrorsCallbackFunc printErrorsFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSsl.NativeFieldInfoPtr_printErrorsFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsSsl.PrintErrorsCallbackFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSsl.NativeFieldInfoPtr_printErrorsFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001AF04 File Offset: 0x00019104
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0001AF2C File Offset: 0x0001912C
		public unsafe IntPtr printErrorsFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSsl.NativeFieldInfoPtr_printErrorsFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSsl.NativeFieldInfoPtr_printErrorsFuncPtr)) = value;
			}
		}

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeFieldInfoPtr_bio;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeFieldInfoPtr_printErrorsFunc;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_printErrorsFuncPtr;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_destroy_Private_Static_Void_IntPtr_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_new_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_use_certificate_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_use_private_key_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_add_chain_certificate_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_accept_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_connect_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_handshake_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_close_Private_Static_Void_IntPtr_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_shutdown_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_set_quiet_shutdown_Private_Static_Void_IntPtr_Int32_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_set_bio_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_read_Private_Static_Int32_IntPtr_IntPtr_Int32_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_write_Private_Static_Int32_IntPtr_IntPtr_Int32_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_get_error_Private_Static_Int32_IntPtr_Int32_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_get_version_Private_Static_Int32_IntPtr_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_get_cipher_Private_Static_Int32_IntPtr_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_get_peer_certificate_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_print_errors_cb_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_set_server_name_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_get_server_name_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_set_renegotiate_mode_Private_Static_Void_IntPtr_Int32_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_renegotiate_pending_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_Create_internal_Private_Static_BoringSslHandle_MonoBtlsSslCtx_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MonoBtlsSslCtx_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringSslHandle_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_SetBio_Public_Void_MonoBtlsBio_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_ThrowError_Private_Exception_String_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_GetError_Private_MonoBtlsSslError_Int32_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_SetCertificate_Public_Void_MonoBtlsX509_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_SetPrivateKey_Public_Void_MonoBtlsKey_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_AddIntermediateCertificate_Public_Void_MonoBtlsX509_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_Accept_Public_MonoBtlsSslError_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_MonoBtlsSslError_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_Handshake_Public_MonoBtlsSslError_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_PrintErrorsCallback_Private_Static_Int32_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_GetErrors_Public_String_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_PrintErrors_Public_Void_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_MonoBtlsSslError_IntPtr_byref_Int32_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_MonoBtlsSslError_IntPtr_byref_Int32_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_GetVersion_Public_Int32_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_GetCipher_Public_Int32_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_GetPeerCertificate_Public_MonoBtlsX509_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_SetServerName_Public_Void_String_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_GetServerName_Public_String_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_Shutdown_Public_Void_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_SetQuietShutdown_Public_Void_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Virtual_Void_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_SetRenegotiateMode_Public_Void_MonoBtlsSslRenegotiateMode_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_RenegotiatePending_Public_Boolean_0;

		// Token: 0x02000080 RID: 128
		public class BoringSslHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x0600050A RID: 1290 RVA: 0x0001AF50 File Offset: 0x00019150
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564123, XrefRangeEnd = 564127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsSsl.BoringSslHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600050B RID: 1291 RVA: 0x0001AFAB File Offset: 0x000191AB
			// Note: this type is marked as 'beforefieldinit'.
			static BoringSslHandle()
			{
				Il2CppClassPointerStore<MonoBtlsSsl.BoringSslHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, "BoringSslHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsSsl.BoringSslHandle>.NativeClassPtr);
				MonoBtlsSsl.BoringSslHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl.BoringSslHandle>.NativeClassPtr, 100663877);
			}

			// Token: 0x0600050C RID: 1292 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringSslHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400036D RID: 877
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}

		// Token: 0x02000081 RID: 129
		public sealed class PrintErrorsCallbackFunc : MulticastDelegate
		{
			// Token: 0x0600050D RID: 1293 RVA: 0x0001AFE0 File Offset: 0x000191E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564127, XrefRangeEnd = 564133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrintErrorsCallbackFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSsl.PrintErrorsCallbackFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.PrintErrorsCallbackFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600050E RID: 1294 RVA: 0x0001B058 File Offset: 0x00019258
			[CallerCount(0)]
			public unsafe int Invoke(IntPtr str, IntPtr len, IntPtr ctx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref str;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSsl.PrintErrorsCallbackFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600050F RID: 1295 RVA: 0x0001B0E0 File Offset: 0x000192E0
			// Note: this type is marked as 'beforefieldinit'.
			static PrintErrorsCallbackFunc()
			{
				Il2CppClassPointerStore<MonoBtlsSsl.PrintErrorsCallbackFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsSsl>.NativeClassPtr, "PrintErrorsCallbackFunc");
				MonoBtlsSsl.PrintErrorsCallbackFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl.PrintErrorsCallbackFunc>.NativeClassPtr, 100663878);
				MonoBtlsSsl.PrintErrorsCallbackFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSsl.PrintErrorsCallbackFunc>.NativeClassPtr, 100663879);
			}

			// Token: 0x06000510 RID: 1296 RVA: 0x00003A93 File Offset: 0x00001C93
			public PrintErrorsCallbackFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000511 RID: 1297 RVA: 0x0001B11E File Offset: 0x0001931E
			public static implicit operator MonoBtlsSsl.PrintErrorsCallbackFunc(Func<IntPtr, IntPtr, IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MonoBtlsSsl.PrintErrorsCallbackFunc>(A_0);
			}

			// Token: 0x06000512 RID: 1298 RVA: 0x0001B126 File Offset: 0x00019326
			public static MonoBtlsSsl.PrintErrorsCallbackFunc operator +(MonoBtlsSsl.PrintErrorsCallbackFunc A_0, MonoBtlsSsl.PrintErrorsCallbackFunc A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MonoBtlsSsl.PrintErrorsCallbackFunc>();
			}

			// Token: 0x06000513 RID: 1299 RVA: 0x0001B134 File Offset: 0x00019334
			public static MonoBtlsSsl.PrintErrorsCallbackFunc operator -(MonoBtlsSsl.PrintErrorsCallbackFunc A_0, MonoBtlsSsl.PrintErrorsCallbackFunc A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MonoBtlsSsl.PrintErrorsCallbackFunc>();
				}
				return delegate2;
			}

			// Token: 0x0400036E RID: 878
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400036F RID: 879
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_IntPtr_0;
		}
	}
}
