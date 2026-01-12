using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x0200009E RID: 158
	public class MonoBtlsX509StoreCtx : MonoBtlsObject
	{
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00020084 File Offset: 0x0001E284
		public new unsafe MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle Handle
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 565789, RefRangeEnd = 565799, XrefRangeStart = 565786, XrefRangeEnd = 565789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509StoreCtxHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x000200DC File Offset: 0x0001E2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565799, XrefRangeEnd = 565801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_store_ctx_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00020120 File Offset: 0x0001E320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565801, XrefRangeEnd = 565803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_store_ctx_from_ptr(IntPtr ctx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ctx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_from_ptr_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00020174 File Offset: 0x0001E374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565803, XrefRangeEnd = 565805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509Error mono_btls_x509_store_ctx_get_error(IntPtr handle, out IntPtr error_string)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error_string;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_error_Private_Static_MonoBtlsX509Error_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000201DC File Offset: 0x0001E3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565805, XrefRangeEnd = 565807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_store_ctx_get_chain(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_chain_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00020230 File Offset: 0x0001E430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565807, XrefRangeEnd = 565809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_store_ctx_init(IntPtr handle, IntPtr store, IntPtr chain)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref store;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chain;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_init_Private_Static_Int32_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000202AC File Offset: 0x0001E4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565809, XrefRangeEnd = 565811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_store_ctx_set_param(IntPtr handle, IntPtr param)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_set_param_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00020314 File Offset: 0x0001E514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565811, XrefRangeEnd = 565813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_store_ctx_verify_cert(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_verify_cert_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00020368 File Offset: 0x0001E568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565813, XrefRangeEnd = 565815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_store_ctx_get_untrusted(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_untrusted_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000203BC File Offset: 0x0001E5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565815, XrefRangeEnd = 565817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_store_ctx_up_ref(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_up_ref_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00020410 File Offset: 0x0001E610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565817, XrefRangeEnd = 565819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_x509_store_ctx_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00020458 File Offset: 0x0001E658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565827, RefRangeEnd = 565828, XrefRangeStart = 565819, XrefRangeEnd = 565827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509StoreCtx()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000204A4 File Offset: 0x0001E6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565828, XrefRangeEnd = 565837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle Create_internal(IntPtr store_ctx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref store_ctx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Create_internal_Private_Static_BoringX509StoreCtxHandle_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00020500 File Offset: 0x0001E700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565837, XrefRangeEnd = 565850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509StoreCtx(int preverify_ok, IntPtr store_ctx)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref preverify_ok;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref store_ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr__ctor_Internal_Void_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00020570 File Offset: 0x0001E770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565850, XrefRangeEnd = 565851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509StoreCtx(MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle ptr, Nullable<int> verifyResult)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr))
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(verifyResult));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509StoreCtxHandle_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000205F0 File Offset: 0x0001E7F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565854, RefRangeEnd = 565855, XrefRangeStart = 565851, XrefRangeEnd = 565854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Error GetError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_GetError_Public_MonoBtlsX509Error_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00020640 File Offset: 0x0001E840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565855, XrefRangeEnd = 565872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Chain GetChain()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_GetChain_Public_MonoBtlsX509Chain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Chain>(intPtr3) : null;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00020698 File Offset: 0x0001E898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565872, XrefRangeEnd = 565889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Chain GetUntrusted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_GetUntrusted_Public_MonoBtlsX509Chain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Chain>(intPtr3) : null;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x000206F0 File Offset: 0x0001E8F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565898, RefRangeEnd = 565899, XrefRangeStart = 565889, XrefRangeEnd = 565898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(MonoBtlsX509Store store, MonoBtlsX509Chain chain)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Initialize_Public_Void_MonoBtlsX509Store_MonoBtlsX509Chain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00020764 File Offset: 0x0001E964
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565907, RefRangeEnd = 565908, XrefRangeStart = 565899, XrefRangeEnd = 565907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVerifyParam(MonoBtlsX509VerifyParam param)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_SetVerifyParam_Public_Void_MonoBtlsX509VerifyParam_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x000207C0 File Offset: 0x0001E9C0
		public unsafe int VerifyResult
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565908, XrefRangeEnd = 565918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_get_VerifyResult_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00020810 File Offset: 0x0001EA10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565927, RefRangeEnd = 565928, XrefRangeStart = 565918, XrefRangeEnd = 565927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Verify()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Verify_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00020860 File Offset: 0x0001EA60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565928, XrefRangeEnd = 565945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509StoreCtx Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Copy_Public_MonoBtlsX509StoreCtx_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509StoreCtx>(intPtr3) : null;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000208B8 File Offset: 0x0001EAB8
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509StoreCtx()
		{
			Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509StoreCtx");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr);
			MonoBtlsX509StoreCtx.NativeFieldInfoPtr_verifyResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, "verifyResult");
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509StoreCtxHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664025);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664026);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_from_ptr_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664027);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_error_Private_Static_MonoBtlsX509Error_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664028);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_chain_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664029);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_init_Private_Static_Int32_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664030);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_set_param_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664031);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_verify_cert_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664032);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_untrusted_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664033);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_up_ref_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664034);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_mono_btls_x509_store_ctx_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664035);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664036);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Create_internal_Private_Static_BoringX509StoreCtxHandle_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664037);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr__ctor_Internal_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664038);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509StoreCtxHandle_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664039);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_GetError_Public_MonoBtlsX509Error_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664040);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_GetChain_Public_MonoBtlsX509Chain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664041);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_GetUntrusted_Public_MonoBtlsX509Chain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664042);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Initialize_Public_Void_MonoBtlsX509Store_MonoBtlsX509Chain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664043);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_SetVerifyParam_Public_Void_MonoBtlsX509VerifyParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664044);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_get_VerifyResult_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664045);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Verify_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664046);
			MonoBtlsX509StoreCtx.NativeMethodInfoPtr_Copy_Public_MonoBtlsX509StoreCtx_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, 100664047);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsX509StoreCtx(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00020AC8 File Offset: 0x0001ECC8
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00020AFA File Offset: 0x0001ECFA
		public Nullable<int> verifyResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509StoreCtx.NativeFieldInfoPtr_verifyResult);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509StoreCtx.NativeFieldInfoPtr_verifyResult), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeFieldInfoPtr_verifyResult;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509StoreCtxHandle_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_new_Private_Static_IntPtr_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_from_ptr_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_error_Private_Static_MonoBtlsX509Error_IntPtr_byref_IntPtr_0;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_chain_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_init_Private_Static_Int32_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_set_param_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_verify_cert_Private_Static_Int32_IntPtr_0;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_get_untrusted_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_up_ref_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_store_ctx_free_Private_Static_Void_IntPtr_0;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_Create_internal_Private_Static_BoringX509StoreCtxHandle_IntPtr_0;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_IntPtr_0;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringX509StoreCtxHandle_Nullable_1_Int32_0;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeMethodInfoPtr_GetError_Public_MonoBtlsX509Error_0;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeMethodInfoPtr_GetChain_Public_MonoBtlsX509Chain_0;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeMethodInfoPtr_GetUntrusted_Public_MonoBtlsX509Chain_0;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_MonoBtlsX509Store_MonoBtlsX509Chain_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_SetVerifyParam_Public_Void_MonoBtlsX509VerifyParam_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_get_VerifyResult_Public_get_Int32_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr_Verify_Public_Int32_0;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_MonoBtlsX509StoreCtx_0;

		// Token: 0x0200009F RID: 159
		public class BoringX509StoreCtxHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x06000622 RID: 1570 RVA: 0x00020B30 File Offset: 0x0001ED30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BoringX509StoreCtxHandle(IntPtr handle, bool ownsHandle = true)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref handle;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ownsHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000623 RID: 1571 RVA: 0x00020BA0 File Offset: 0x0001EDA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565784, XrefRangeEnd = 565786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000624 RID: 1572 RVA: 0x00020BFC File Offset: 0x0001EDFC
			// Note: this type is marked as 'beforefieldinit'.
			static BoringX509StoreCtxHandle()
			{
				Il2CppClassPointerStore<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509StoreCtx>.NativeClassPtr, "BoringX509StoreCtxHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>.NativeClassPtr);
				MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle.NativeFieldInfoPtr_dontFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>.NativeClassPtr, "dontFree");
				MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>.NativeClassPtr, 100664048);
				MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle>.NativeClassPtr, 100664049);
			}

			// Token: 0x06000625 RID: 1573 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringX509StoreCtxHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x06000626 RID: 1574 RVA: 0x00020C64 File Offset: 0x0001EE64
			// (set) Token: 0x06000627 RID: 1575 RVA: 0x00020C8C File Offset: 0x0001EE8C
			public unsafe bool dontFree
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle.NativeFieldInfoPtr_dontFree);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509StoreCtx.BoringX509StoreCtxHandle.NativeFieldInfoPtr_dontFree)) = value;
				}
			}

			// Token: 0x0400049E RID: 1182
			private static readonly IntPtr NativeFieldInfoPtr_dontFree;

			// Token: 0x0400049F RID: 1183
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0;

			// Token: 0x040004A0 RID: 1184
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
