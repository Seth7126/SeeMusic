using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Cryptography;

namespace Il2CppMono.Btls
{
	// Token: 0x02000075 RID: 117
	public class MonoBtlsKey : MonoBtlsObject
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x0001716C File Offset: 0x0001536C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563446, XrefRangeEnd = 563448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_key_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000171B0 File Offset: 0x000153B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563448, XrefRangeEnd = 563450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_key_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000171F8 File Offset: 0x000153F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563450, XrefRangeEnd = 563452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_key_up_ref(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_up_ref_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001724C File Offset: 0x0001544C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563452, XrefRangeEnd = 563454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_key_get_bytes(IntPtr handle, out IntPtr data, out int size, int include_private_bits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref include_private_bits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_get_bytes_Private_Static_Int32_IntPtr_byref_IntPtr_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000172DC File Offset: 0x000154DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563454, XrefRangeEnd = 563456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_key_assign_rsa_private_key(IntPtr handle, Il2CppStructArray<byte> der, int der_length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(der);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref der_length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_assign_rsa_private_key_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0001735C File Offset: 0x0001555C
		public new unsafe MonoBtlsKey.BoringKeyHandle Handle
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 563459, RefRangeEnd = 563463, XrefRangeStart = 563456, XrefRangeEnd = 563459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_get_Handle_Internal_get_BoringKeyHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsKey.BoringKeyHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000173B4 File Offset: 0x000155B4
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsKey(MonoBtlsKey.BoringKeyHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr__ctor_Internal_Void_BoringKeyHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00017418 File Offset: 0x00015618
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563478, RefRangeEnd = 563480, XrefRangeStart = 563463, XrefRangeEnd = 563478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetBytes(bool include_private_bits)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref include_private_bits;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_GetBytes_Public_Il2CppStructArray_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00017480 File Offset: 0x00015680
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563499, RefRangeEnd = 563501, XrefRangeStart = 563480, XrefRangeEnd = 563499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsKey Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_Copy_Public_MonoBtlsKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsKey>(intPtr3) : null;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000174D8 File Offset: 0x000156D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 563516, RefRangeEnd = 563517, XrefRangeStart = 563501, XrefRangeEnd = 563516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsKey CreateFromRSAPrivateKey(AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique privateKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(privateKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsKey.NativeMethodInfoPtr_CreateFromRSAPrivateKey_Public_Static_MonoBtlsKey_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsKey>(intPtr3) : null;
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00017538 File Offset: 0x00015738
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsKey()
		{
			Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr);
			MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663750);
			MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663751);
			MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_up_ref_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663752);
			MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_get_bytes_Private_Static_Int32_IntPtr_byref_IntPtr_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663753);
			MonoBtlsKey.NativeMethodInfoPtr_mono_btls_key_assign_rsa_private_key_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663754);
			MonoBtlsKey.NativeMethodInfoPtr_get_Handle_Internal_get_BoringKeyHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663755);
			MonoBtlsKey.NativeMethodInfoPtr__ctor_Internal_Void_BoringKeyHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663756);
			MonoBtlsKey.NativeMethodInfoPtr_GetBytes_Public_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663757);
			MonoBtlsKey.NativeMethodInfoPtr_Copy_Public_MonoBtlsKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663758);
			MonoBtlsKey.NativeMethodInfoPtr_CreateFromRSAPrivateKey_Public_Static_MonoBtlsKey_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, 100663759);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_key_new_Private_Static_IntPtr_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_key_free_Private_Static_Void_IntPtr_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_key_up_ref_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_key_get_bytes_Private_Static_Int32_IntPtr_byref_IntPtr_byref_Int32_Int32_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_key_assign_rsa_private_key_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringKeyHandle_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringKeyHandle_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_MonoBtlsKey_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromRSAPrivateKey_Public_Static_MonoBtlsKey_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0;

		// Token: 0x02000076 RID: 118
		public class BoringKeyHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x0600046F RID: 1135 RVA: 0x00017630 File Offset: 0x00015830
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563444, XrefRangeEnd = 563446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsKey.BoringKeyHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x0001768B File Offset: 0x0001588B
			// Note: this type is marked as 'beforefieldinit'.
			static BoringKeyHandle()
			{
				Il2CppClassPointerStore<MonoBtlsKey.BoringKeyHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsKey>.NativeClassPtr, "BoringKeyHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsKey.BoringKeyHandle>.NativeClassPtr);
				MonoBtlsKey.BoringKeyHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsKey.BoringKeyHandle>.NativeClassPtr, 100663761);
			}

			// Token: 0x06000471 RID: 1137 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringKeyHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040002F5 RID: 757
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
