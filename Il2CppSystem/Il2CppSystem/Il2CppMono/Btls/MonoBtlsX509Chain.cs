using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Btls
{
	// Token: 0x0200008D RID: 141
	public class MonoBtlsX509Chain : MonoBtlsObject
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0001D518 File Offset: 0x0001B718
		public new unsafe MonoBtlsX509Chain.BoringX509ChainHandle Handle
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 565132, RefRangeEnd = 565138, XrefRangeStart = 565129, XrefRangeEnd = 565132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509ChainHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Chain.BoringX509ChainHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001D570 File Offset: 0x0001B770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565138, XrefRangeEnd = 565140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_chain_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001D5B4 File Offset: 0x0001B7B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565140, XrefRangeEnd = 565142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_chain_get_count(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_get_count_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001D608 File Offset: 0x0001B808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565142, XrefRangeEnd = 565144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_chain_get_cert(IntPtr Handle, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_get_cert_Private_Static_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001D670 File Offset: 0x0001B870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565144, XrefRangeEnd = 565146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_chain_add_cert(IntPtr chain, IntPtr x509)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chain;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x509;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_add_cert_Private_Static_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001D6D8 File Offset: 0x0001B8D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565146, XrefRangeEnd = 565148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_chain_up_ref(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_up_ref_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001D72C File Offset: 0x0001B92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565148, XrefRangeEnd = 565150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_x509_chain_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001D774 File Offset: 0x0001B974
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565158, RefRangeEnd = 565159, XrefRangeStart = 565150, XrefRangeEnd = 565158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Chain()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001D7C0 File Offset: 0x0001B9C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Chain(MonoBtlsX509Chain.BoringX509ChainHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509ChainHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001D824 File Offset: 0x0001BA24
		public unsafe int Count
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 565162, RefRangeEnd = 565165, XrefRangeStart = 565159, XrefRangeEnd = 565162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001D874 File Offset: 0x0001BA74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 565183, RefRangeEnd = 565185, XrefRangeStart = 565165, XrefRangeEnd = 565183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509 GetCertificate(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_GetCertificate_Public_MonoBtlsX509_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509>(intPtr3) : null;
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001D8DC File Offset: 0x0001BADC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 565189, RefRangeEnd = 565192, XrefRangeStart = 565185, XrefRangeEnd = 565189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCertificate(MonoBtlsX509 x509)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x509);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_AddCertificate_Public_Void_MonoBtlsX509_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001D938 File Offset: 0x0001BB38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565192, XrefRangeEnd = 565209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509Chain Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509Chain.NativeMethodInfoPtr_Copy_Internal_MonoBtlsX509Chain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Chain>(intPtr3) : null;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001D990 File Offset: 0x0001BB90
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509Chain()
		{
			Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509Chain");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr);
			MonoBtlsX509Chain.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509ChainHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663942);
			MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663943);
			MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_get_count_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663944);
			MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_get_cert_Private_Static_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663945);
			MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_add_cert_Private_Static_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663946);
			MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_up_ref_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663947);
			MonoBtlsX509Chain.NativeMethodInfoPtr_mono_btls_x509_chain_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663948);
			MonoBtlsX509Chain.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663949);
			MonoBtlsX509Chain.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509ChainHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663950);
			MonoBtlsX509Chain.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663951);
			MonoBtlsX509Chain.NativeMethodInfoPtr_GetCertificate_Public_MonoBtlsX509_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663952);
			MonoBtlsX509Chain.NativeMethodInfoPtr_AddCertificate_Public_Void_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663953);
			MonoBtlsX509Chain.NativeMethodInfoPtr_Copy_Internal_MonoBtlsX509Chain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, 100663954);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsX509Chain(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509ChainHandle_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_chain_new_Private_Static_IntPtr_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_chain_get_count_Private_Static_Int32_IntPtr_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_chain_get_cert_Private_Static_IntPtr_IntPtr_Int32_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_chain_add_cert_Private_Static_Int32_IntPtr_IntPtr_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_chain_up_ref_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_chain_free_Private_Static_Void_IntPtr_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringX509ChainHandle_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_GetCertificate_Public_MonoBtlsX509_Int32_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_AddCertificate_Public_Void_MonoBtlsX509_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_MonoBtlsX509Chain_0;

		// Token: 0x0200008E RID: 142
		public class BoringX509ChainHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x06000593 RID: 1427 RVA: 0x0001DAC4 File Offset: 0x0001BCC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565127, XrefRangeEnd = 565129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509Chain.BoringX509ChainHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000594 RID: 1428 RVA: 0x0001DB1F File Offset: 0x0001BD1F
			// Note: this type is marked as 'beforefieldinit'.
			static BoringX509ChainHandle()
			{
				Il2CppClassPointerStore<MonoBtlsX509Chain.BoringX509ChainHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509Chain>.NativeClassPtr, "BoringX509ChainHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509Chain.BoringX509ChainHandle>.NativeClassPtr);
				MonoBtlsX509Chain.BoringX509ChainHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509Chain.BoringX509ChainHandle>.NativeClassPtr, 100663956);
			}

			// Token: 0x06000595 RID: 1429 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringX509ChainHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040003D8 RID: 984
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
