using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppMono.Btls
{
	// Token: 0x02000082 RID: 130
	public class MonoBtlsSslCtx : MonoBtlsObject
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0001B148 File Offset: 0x00019348
		public new unsafe MonoBtlsSslCtx.BoringSslCtxHandle Handle
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 564491, RefRangeEnd = 564501, XrefRangeStart = 564488, XrefRangeEnd = 564491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_get_Handle_Internal_get_BoringSslCtxHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsSslCtx.BoringSslCtxHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001B1A0 File Offset: 0x000193A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564501, XrefRangeEnd = 564503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_ssl_ctx_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001B1E4 File Offset: 0x000193E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564503, XrefRangeEnd = 564505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_ctx_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_free_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001B238 File Offset: 0x00019438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564505, XrefRangeEnd = 564507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_ctx_initialize(IntPtr handle, IntPtr instance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_initialize_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001B290 File Offset: 0x00019490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564507, XrefRangeEnd = 564509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_ctx_set_cert_verify_callback(IntPtr handle, IntPtr func, int cert_required)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref func;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cert_required;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_cert_verify_callback_Private_Static_Void_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001B2FC File Offset: 0x000194FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564509, XrefRangeEnd = 564511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_ctx_set_cert_select_callback(IntPtr handle, IntPtr func)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref func;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_cert_select_callback_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001B354 File Offset: 0x00019554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564511, XrefRangeEnd = 564513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_ctx_set_min_version(IntPtr handle, int version)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_min_version_Private_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001B3AC File Offset: 0x000195AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564513, XrefRangeEnd = 564515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_ctx_set_max_version(IntPtr handle, int version)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_max_version_Private_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001B404 File Offset: 0x00019604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564515, XrefRangeEnd = 564517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_ctx_set_ciphers(IntPtr handle, int count, IntPtr data, int allow_unsupported)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allow_unsupported;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_ciphers_Private_Static_Int32_IntPtr_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001B490 File Offset: 0x00019690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564517, XrefRangeEnd = 564519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_ctx_set_verify_param(IntPtr handle, IntPtr param)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_verify_param_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001B4F8 File Offset: 0x000196F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564519, XrefRangeEnd = 564521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_ssl_ctx_set_client_ca_list(IntPtr handle, int count, IntPtr sizes, IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_client_ca_list_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001B584 File Offset: 0x00019784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564521, XrefRangeEnd = 564523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_ssl_ctx_set_server_name_callback(IntPtr handle, IntPtr func)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref func;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_server_name_callback_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001B5DC File Offset: 0x000197DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564531, RefRangeEnd = 564532, XrefRangeStart = 564523, XrefRangeEnd = 564531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslCtx()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001B628 File Offset: 0x00019828
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564610, RefRangeEnd = 564611, XrefRangeStart = 564532, XrefRangeEnd = 564610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsSslCtx(MonoBtlsSslCtx.BoringSslCtxHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr__ctor_Internal_Void_BoringSslCtxHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001B68C File Offset: 0x0001988C
		public unsafe MonoBtlsX509Store CertificateStore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_get_CertificateStore_Public_get_MonoBtlsX509Store_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Store>(intPtr3) : null;
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001B6E4 File Offset: 0x000198E4
		[CallerCount(0)]
		public unsafe int VerifyCallback(bool preverify_ok, MonoBtlsX509StoreCtx ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref preverify_ok;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_VerifyCallback_Private_Int32_Boolean_MonoBtlsX509StoreCtx_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001B760 File Offset: 0x00019960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564611, XrefRangeEnd = 564635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NativeVerifyCallback(IntPtr instance, int preverify_ok, IntPtr store_ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preverify_ok;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref store_ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_NativeVerifyCallback_Private_Static_Int32_IntPtr_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001B7DC File Offset: 0x000199DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564635, XrefRangeEnd = 564644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NativeSelectCallback(IntPtr instance, int count, IntPtr sizes, IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_NativeSelectCallback_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001B868 File Offset: 0x00019A68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564699, RefRangeEnd = 564700, XrefRangeStart = 564644, XrefRangeEnd = 564699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray CopyIssuers(int count, IntPtr sizesPtr, IntPtr dataPtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizesPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_CopyIssuers_Private_Static_Il2CppStringArray_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001B8E8 File Offset: 0x00019AE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564705, RefRangeEnd = 564706, XrefRangeStart = 564700, XrefRangeEnd = 564705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVerifyCallback(MonoBtlsVerifyCallback callback, bool client_cert_required)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref client_cert_required;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetVerifyCallback_Public_Void_MonoBtlsVerifyCallback_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001B954 File Offset: 0x00019B54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564711, RefRangeEnd = 564712, XrefRangeStart = 564706, XrefRangeEnd = 564711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSelectCallback(MonoBtlsSelectCallback callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetSelectCallback_Public_Void_MonoBtlsSelectCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001B9B0 File Offset: 0x00019BB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564716, RefRangeEnd = 564717, XrefRangeStart = 564712, XrefRangeEnd = 564716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMinVersion(int version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref version;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetMinVersion_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001BA04 File Offset: 0x00019C04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564721, RefRangeEnd = 564722, XrefRangeStart = 564717, XrefRangeEnd = 564721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMaxVersion(int version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref version;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetMaxVersion_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001BA58 File Offset: 0x00019C58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564743, RefRangeEnd = 564744, XrefRangeStart = 564722, XrefRangeEnd = 564743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCiphers(Il2CppStructArray<short> ciphers, bool allow_unsupported)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ciphers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allow_unsupported;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetCiphers_Public_Void_Il2CppStructArray_1_Int16_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001BAC4 File Offset: 0x00019CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564753, RefRangeEnd = 564754, XrefRangeStart = 564744, XrefRangeEnd = 564753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVerifyParam(MonoBtlsX509VerifyParam param)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetVerifyParam_Public_Void_MonoBtlsX509VerifyParam_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001BB20 File Offset: 0x00019D20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564793, RefRangeEnd = 564794, XrefRangeStart = 564754, XrefRangeEnd = 564793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetClientCertificateIssuers(Il2CppStringArray acceptableIssuers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(acceptableIssuers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetClientCertificateIssuers_Public_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001BB7C File Offset: 0x00019D7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564799, RefRangeEnd = 564800, XrefRangeStart = 564794, XrefRangeEnd = 564799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetServerNameCallback(MonoBtlsServerNameCallback callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_SetServerNameCallback_Public_Void_MonoBtlsServerNameCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001BBD8 File Offset: 0x00019DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564800, XrefRangeEnd = 564806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NativeServerNameCallback(IntPtr instance)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeMethodInfoPtr_NativeServerNameCallback_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001BC2C File Offset: 0x00019E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564806, XrefRangeEnd = 564811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsSslCtx.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001BC7C File Offset: 0x00019E7C
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsSslCtx()
		{
			Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsSslCtx");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr);
			MonoBtlsSslCtx.NativeFieldInfoPtr_verifyFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "verifyFunc");
			MonoBtlsSslCtx.NativeFieldInfoPtr_selectFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "selectFunc");
			MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "serverNameFunc");
			MonoBtlsSslCtx.NativeFieldInfoPtr_verifyFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "verifyFuncPtr");
			MonoBtlsSslCtx.NativeFieldInfoPtr_selectFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "selectFuncPtr");
			MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "serverNameFuncPtr");
			MonoBtlsSslCtx.NativeFieldInfoPtr_verifyCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "verifyCallback");
			MonoBtlsSslCtx.NativeFieldInfoPtr_selectCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "selectCallback");
			MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "serverNameCallback");
			MonoBtlsSslCtx.NativeFieldInfoPtr_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "store");
			MonoBtlsSslCtx.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "instance");
			MonoBtlsSslCtx.NativeFieldInfoPtr_instancePtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "instancePtr");
			MonoBtlsSslCtx.NativeMethodInfoPtr_get_Handle_Internal_get_BoringSslCtxHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663880);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663881);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_free_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663882);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_initialize_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663883);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_cert_verify_callback_Private_Static_Void_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663884);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_cert_select_callback_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663885);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_min_version_Private_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663886);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_max_version_Private_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663887);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_ciphers_Private_Static_Int32_IntPtr_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663888);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_verify_param_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663889);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_client_ca_list_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663890);
			MonoBtlsSslCtx.NativeMethodInfoPtr_mono_btls_ssl_ctx_set_server_name_callback_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663891);
			MonoBtlsSslCtx.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663892);
			MonoBtlsSslCtx.NativeMethodInfoPtr__ctor_Internal_Void_BoringSslCtxHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663893);
			MonoBtlsSslCtx.NativeMethodInfoPtr_get_CertificateStore_Public_get_MonoBtlsX509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663894);
			MonoBtlsSslCtx.NativeMethodInfoPtr_VerifyCallback_Private_Int32_Boolean_MonoBtlsX509StoreCtx_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663895);
			MonoBtlsSslCtx.NativeMethodInfoPtr_NativeVerifyCallback_Private_Static_Int32_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663896);
			MonoBtlsSslCtx.NativeMethodInfoPtr_NativeSelectCallback_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663897);
			MonoBtlsSslCtx.NativeMethodInfoPtr_CopyIssuers_Private_Static_Il2CppStringArray_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663898);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetVerifyCallback_Public_Void_MonoBtlsVerifyCallback_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663899);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetSelectCallback_Public_Void_MonoBtlsSelectCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663900);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetMinVersion_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663901);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetMaxVersion_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663902);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetCiphers_Public_Void_Il2CppStructArray_1_Int16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663903);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetVerifyParam_Public_Void_MonoBtlsX509VerifyParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663904);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetClientCertificateIssuers_Public_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663905);
			MonoBtlsSslCtx.NativeMethodInfoPtr_SetServerNameCallback_Public_Void_MonoBtlsServerNameCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663906);
			MonoBtlsSslCtx.NativeMethodInfoPtr_NativeServerNameCallback_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663907);
			MonoBtlsSslCtx.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, 100663908);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsSslCtx(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001BFE0 File Offset: 0x0001A1E0
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0001C014 File Offset: 0x0001A214
		public unsafe MonoBtlsSslCtx.NativeVerifyFunc verifyFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_verifyFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsSslCtx.NativeVerifyFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_verifyFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0001C03C File Offset: 0x0001A23C
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0001C070 File Offset: 0x0001A270
		public unsafe MonoBtlsSslCtx.NativeSelectFunc selectFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_selectFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsSslCtx.NativeSelectFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_selectFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001C098 File Offset: 0x0001A298
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001C0CC File Offset: 0x0001A2CC
		public unsafe MonoBtlsSslCtx.NativeServerNameFunc serverNameFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsSslCtx.NativeServerNameFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001C0F4 File Offset: 0x0001A2F4
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001C11C File Offset: 0x0001A31C
		public unsafe IntPtr verifyFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_verifyFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_verifyFuncPtr)) = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001C140 File Offset: 0x0001A340
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0001C168 File Offset: 0x0001A368
		public unsafe IntPtr selectFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_selectFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_selectFuncPtr)) = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001C18C File Offset: 0x0001A38C
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x0001C1B4 File Offset: 0x0001A3B4
		public unsafe IntPtr serverNameFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameFuncPtr)) = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x0001C20C File Offset: 0x0001A40C
		public unsafe MonoBtlsVerifyCallback verifyCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_verifyCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsVerifyCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_verifyCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0001C234 File Offset: 0x0001A434
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x0001C268 File Offset: 0x0001A468
		public unsafe MonoBtlsSelectCallback selectCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_selectCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsSelectCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_selectCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0001C290 File Offset: 0x0001A490
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x0001C2C4 File Offset: 0x0001A4C4
		public unsafe MonoBtlsServerNameCallback serverNameCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsServerNameCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_serverNameCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001C2EC File Offset: 0x0001A4EC
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x0001C320 File Offset: 0x0001A520
		public unsafe MonoBtlsX509Store store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001C348 File Offset: 0x0001A548
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0001C370 File Offset: 0x0001A570
		public unsafe GCHandle instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_instance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_instance)) = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001C394 File Offset: 0x0001A594
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001C3BC File Offset: 0x0001A5BC
		public unsafe IntPtr instancePtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_instancePtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsSslCtx.NativeFieldInfoPtr_instancePtr)) = value;
			}
		}

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeFieldInfoPtr_verifyFunc;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeFieldInfoPtr_selectFunc;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeFieldInfoPtr_serverNameFunc;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeFieldInfoPtr_verifyFuncPtr;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeFieldInfoPtr_selectFuncPtr;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeFieldInfoPtr_serverNameFuncPtr;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeFieldInfoPtr_verifyCallback;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeFieldInfoPtr_selectCallback;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeFieldInfoPtr_serverNameCallback;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeFieldInfoPtr_store;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeFieldInfoPtr_instancePtr;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringSslCtxHandle_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_new_Private_Static_IntPtr_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_free_Private_Static_Int32_IntPtr_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_initialize_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_cert_verify_callback_Private_Static_Void_IntPtr_IntPtr_Int32_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_cert_select_callback_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_min_version_Private_Static_Void_IntPtr_Int32_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_max_version_Private_Static_Void_IntPtr_Int32_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_ciphers_Private_Static_Int32_IntPtr_Int32_IntPtr_Int32_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_verify_param_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_client_ca_list_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_ssl_ctx_set_server_name_callback_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringSslCtxHandle_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateStore_Public_get_MonoBtlsX509Store_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_VerifyCallback_Private_Int32_Boolean_MonoBtlsX509StoreCtx_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_NativeVerifyCallback_Private_Static_Int32_IntPtr_Int32_IntPtr_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_NativeSelectCallback_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_CopyIssuers_Private_Static_Il2CppStringArray_Int32_IntPtr_IntPtr_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_SetVerifyCallback_Public_Void_MonoBtlsVerifyCallback_Boolean_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_SetSelectCallback_Public_Void_MonoBtlsSelectCallback_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_SetMinVersion_Public_Void_Int32_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_SetMaxVersion_Public_Void_Int32_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_SetCiphers_Public_Void_Il2CppStructArray_1_Int16_Boolean_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_SetVerifyParam_Public_Void_MonoBtlsX509VerifyParam_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_SetClientCertificateIssuers_Public_Void_Il2CppStringArray_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_SetServerNameCallback_Public_Void_MonoBtlsServerNameCallback_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_NativeServerNameCallback_Private_Static_Int32_IntPtr_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Virtual_Void_0;

		// Token: 0x02000083 RID: 131
		public class BoringSslCtxHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x0600054B RID: 1355 RVA: 0x0001C3E0 File Offset: 0x0001A5E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564467, XrefRangeEnd = 564469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsSslCtx.BoringSslCtxHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600054C RID: 1356 RVA: 0x0001C43B File Offset: 0x0001A63B
			// Note: this type is marked as 'beforefieldinit'.
			static BoringSslCtxHandle()
			{
				Il2CppClassPointerStore<MonoBtlsSslCtx.BoringSslCtxHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "BoringSslCtxHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsSslCtx.BoringSslCtxHandle>.NativeClassPtr);
				MonoBtlsSslCtx.BoringSslCtxHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx.BoringSslCtxHandle>.NativeClassPtr, 100663910);
			}

			// Token: 0x0600054D RID: 1357 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringSslCtxHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000399 RID: 921
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}

		// Token: 0x02000084 RID: 132
		public sealed class NativeVerifyFunc : MulticastDelegate
		{
			// Token: 0x0600054E RID: 1358 RVA: 0x0001C470 File Offset: 0x0001A670
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 564475, RefRangeEnd = 564476, XrefRangeStart = 564469, XrefRangeEnd = 564475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NativeVerifyFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeVerifyFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeVerifyFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600054F RID: 1359 RVA: 0x0001C4E8 File Offset: 0x0001A6E8
			[CallerCount(0)]
			public unsafe int Invoke(IntPtr instance, int preverify_ok, IntPtr ctx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preverify_ok;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeVerifyFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000550 RID: 1360 RVA: 0x0001C570 File Offset: 0x0001A770
			// Note: this type is marked as 'beforefieldinit'.
			static NativeVerifyFunc()
			{
				Il2CppClassPointerStore<MonoBtlsSslCtx.NativeVerifyFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "NativeVerifyFunc");
				MonoBtlsSslCtx.NativeVerifyFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeVerifyFunc>.NativeClassPtr, 100663911);
				MonoBtlsSslCtx.NativeVerifyFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeVerifyFunc>.NativeClassPtr, 100663912);
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x00003A93 File Offset: 0x00001C93
			public NativeVerifyFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x0001C5AE File Offset: 0x0001A7AE
			public static implicit operator MonoBtlsSslCtx.NativeVerifyFunc(Func<IntPtr, int, IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MonoBtlsSslCtx.NativeVerifyFunc>(A_0);
			}

			// Token: 0x06000553 RID: 1363 RVA: 0x0001C5B6 File Offset: 0x0001A7B6
			public static MonoBtlsSslCtx.NativeVerifyFunc operator +(MonoBtlsSslCtx.NativeVerifyFunc A_0, MonoBtlsSslCtx.NativeVerifyFunc A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MonoBtlsSslCtx.NativeVerifyFunc>();
			}

			// Token: 0x06000554 RID: 1364 RVA: 0x0001C5C4 File Offset: 0x0001A7C4
			public static MonoBtlsSslCtx.NativeVerifyFunc operator -(MonoBtlsSslCtx.NativeVerifyFunc A_0, MonoBtlsSslCtx.NativeVerifyFunc A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MonoBtlsSslCtx.NativeVerifyFunc>();
				}
				return delegate2;
			}

			// Token: 0x0400039A RID: 922
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400039B RID: 923
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_0;
		}

		// Token: 0x02000085 RID: 133
		public sealed class NativeSelectFunc : MulticastDelegate
		{
			// Token: 0x06000555 RID: 1365 RVA: 0x0001C5D8 File Offset: 0x0001A7D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564476, XrefRangeEnd = 564482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NativeSelectFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeSelectFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeSelectFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000556 RID: 1366 RVA: 0x0001C650 File Offset: 0x0001A850
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Invoke(IntPtr instance, int count, IntPtr sizes, IntPtr data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizes;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeSelectFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x0001C6EB File Offset: 0x0001A8EB
			// Note: this type is marked as 'beforefieldinit'.
			static NativeSelectFunc()
			{
				Il2CppClassPointerStore<MonoBtlsSslCtx.NativeSelectFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "NativeSelectFunc");
				MonoBtlsSslCtx.NativeSelectFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeSelectFunc>.NativeClassPtr, 100663913);
				MonoBtlsSslCtx.NativeSelectFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeSelectFunc>.NativeClassPtr, 100663914);
			}

			// Token: 0x06000558 RID: 1368 RVA: 0x00003A93 File Offset: 0x00001C93
			public NativeSelectFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000559 RID: 1369 RVA: 0x0001C729 File Offset: 0x0001A929
			public static implicit operator MonoBtlsSslCtx.NativeSelectFunc(Func<IntPtr, int, IntPtr, IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MonoBtlsSslCtx.NativeSelectFunc>(A_0);
			}

			// Token: 0x0600055A RID: 1370 RVA: 0x0001C731 File Offset: 0x0001A931
			public static MonoBtlsSslCtx.NativeSelectFunc operator +(MonoBtlsSslCtx.NativeSelectFunc A_0, MonoBtlsSslCtx.NativeSelectFunc A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MonoBtlsSslCtx.NativeSelectFunc>();
			}

			// Token: 0x0600055B RID: 1371 RVA: 0x0001C73F File Offset: 0x0001A93F
			public static MonoBtlsSslCtx.NativeSelectFunc operator -(MonoBtlsSslCtx.NativeSelectFunc A_0, MonoBtlsSslCtx.NativeSelectFunc A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MonoBtlsSslCtx.NativeSelectFunc>();
				}
				return delegate2;
			}

			// Token: 0x0400039C RID: 924
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400039D RID: 925
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_IntPtr_0;
		}

		// Token: 0x02000086 RID: 134
		public sealed class NativeServerNameFunc : MulticastDelegate
		{
			// Token: 0x0600055C RID: 1372 RVA: 0x0001C750 File Offset: 0x0001A950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564482, XrefRangeEnd = 564488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NativeServerNameFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeServerNameFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeServerNameFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600055D RID: 1373 RVA: 0x0001C7C8 File Offset: 0x0001A9C8
			[CallerCount(0)]
			public unsafe int Invoke(IntPtr instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsSslCtx.NativeServerNameFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600055E RID: 1374 RVA: 0x0001C82A File Offset: 0x0001AA2A
			// Note: this type is marked as 'beforefieldinit'.
			static NativeServerNameFunc()
			{
				Il2CppClassPointerStore<MonoBtlsSslCtx.NativeServerNameFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsSslCtx>.NativeClassPtr, "NativeServerNameFunc");
				MonoBtlsSslCtx.NativeServerNameFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeServerNameFunc>.NativeClassPtr, 100663915);
				MonoBtlsSslCtx.NativeServerNameFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsSslCtx.NativeServerNameFunc>.NativeClassPtr, 100663916);
			}

			// Token: 0x0600055F RID: 1375 RVA: 0x00003A93 File Offset: 0x00001C93
			public NativeServerNameFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000560 RID: 1376 RVA: 0x0001C868 File Offset: 0x0001AA68
			public static implicit operator MonoBtlsSslCtx.NativeServerNameFunc(Func<IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MonoBtlsSslCtx.NativeServerNameFunc>(A_0);
			}

			// Token: 0x06000561 RID: 1377 RVA: 0x0001C870 File Offset: 0x0001AA70
			public static MonoBtlsSslCtx.NativeServerNameFunc operator +(MonoBtlsSslCtx.NativeServerNameFunc A_0, MonoBtlsSslCtx.NativeServerNameFunc A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MonoBtlsSslCtx.NativeServerNameFunc>();
			}

			// Token: 0x06000562 RID: 1378 RVA: 0x0001C87E File Offset: 0x0001AA7E
			public static MonoBtlsSslCtx.NativeServerNameFunc operator -(MonoBtlsSslCtx.NativeServerNameFunc A_0, MonoBtlsSslCtx.NativeServerNameFunc A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MonoBtlsSslCtx.NativeServerNameFunc>();
				}
				return delegate2;
			}

			// Token: 0x0400039E RID: 926
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400039F RID: 927
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_0;
		}
	}
}
