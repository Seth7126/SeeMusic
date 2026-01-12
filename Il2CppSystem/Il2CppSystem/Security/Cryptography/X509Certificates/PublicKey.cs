using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200014C RID: 332
	public sealed class PublicKey : Object
	{
		// Token: 0x060012C4 RID: 4804 RVA: 0x0006109C File Offset: 0x0005F29C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584975, RefRangeEnd = 584976, XrefRangeStart = 584936, XrefRangeEnd = 584975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PublicKey(Oid oid, AsnEncodedData parameters, AsnEncodedData keyValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PublicKey>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oid);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr__ctor_Public_Void_Oid_AsnEncodedData_AsnEncodedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x00061130 File Offset: 0x0005F330
		public unsafe AsnEncodedData EncodedKeyValue
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr_get_EncodedKeyValue_Public_get_AsnEncodedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsnEncodedData>(intPtr3) : null;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x00061188 File Offset: 0x0005F388
		public unsafe AsnEncodedData EncodedParameters
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr_get_EncodedParameters_Public_get_AsnEncodedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsnEncodedData>(intPtr3) : null;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x000611E0 File Offset: 0x0005F3E0
		public unsafe AsymmetricAlgorithm Key
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 585005, RefRangeEnd = 585010, XrefRangeStart = 584976, XrefRangeEnd = 585005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr_get_Key_Public_get_AsymmetricAlgorithm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithm>(intPtr3) : null;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x00061238 File Offset: 0x0005F438
		public unsafe Oid Oid
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr_get_Oid_Public_get_Oid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Oid>(intPtr3) : null;
			}
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00061290 File Offset: 0x0005F490
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 585014, RefRangeEnd = 585018, XrefRangeStart = 585010, XrefRangeEnd = 585014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetUnsignedBigInteger(Il2CppStructArray<byte> integer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(integer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr_GetUnsignedBigInteger_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x000612F0 File Offset: 0x0005F4F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585057, RefRangeEnd = 585058, XrefRangeStart = 585018, XrefRangeEnd = 585057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique DecodeDSA(Il2CppStructArray<byte> rawPublicKey, Il2CppStructArray<byte> rawParameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawPublicKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawParameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr_DecodeDSA_Internal_Static_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>(intPtr3) : null;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00061368 File Offset: 0x0005F568
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585077, RefRangeEnd = 585078, XrefRangeStart = 585058, XrefRangeEnd = 585077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique DecodeRSA(Il2CppStructArray<byte> rawPublicKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawPublicKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublicKey.NativeMethodInfoPtr_DecodeRSA_Internal_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>(intPtr3) : null;
			}
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000613C8 File Offset: 0x0005F5C8
		// Note: this type is marked as 'beforefieldinit'.
		static PublicKey()
		{
			Il2CppClassPointerStore<PublicKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "PublicKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PublicKey>.NativeClassPtr);
			PublicKey.NativeFieldInfoPtr__keyValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, "_keyValue");
			PublicKey.NativeFieldInfoPtr__params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, "_params");
			PublicKey.NativeFieldInfoPtr__oid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, "_oid");
			PublicKey.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, "Empty");
			PublicKey.NativeMethodInfoPtr__ctor_Public_Void_Oid_AsnEncodedData_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665706);
			PublicKey.NativeMethodInfoPtr_get_EncodedKeyValue_Public_get_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665707);
			PublicKey.NativeMethodInfoPtr_get_EncodedParameters_Public_get_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665708);
			PublicKey.NativeMethodInfoPtr_get_Key_Public_get_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665709);
			PublicKey.NativeMethodInfoPtr_get_Oid_Public_get_Oid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665710);
			PublicKey.NativeMethodInfoPtr_GetUnsignedBigInteger_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665711);
			PublicKey.NativeMethodInfoPtr_DecodeDSA_Internal_Static_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665712);
			PublicKey.NativeMethodInfoPtr_DecodeRSA_Internal_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublicKey>.NativeClassPtr, 100665713);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0000257C File Offset: 0x0000077C
		public PublicKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x000614E8 File Offset: 0x0005F6E8
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x0006151C File Offset: 0x0005F71C
		public unsafe AsnEncodedData _keyValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PublicKey.NativeFieldInfoPtr__keyValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsnEncodedData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PublicKey.NativeFieldInfoPtr__keyValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x00061544 File Offset: 0x0005F744
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x00061578 File Offset: 0x0005F778
		public unsafe AsnEncodedData _params
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PublicKey.NativeFieldInfoPtr__params);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsnEncodedData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PublicKey.NativeFieldInfoPtr__params), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000615A0 File Offset: 0x0005F7A0
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x000615D4 File Offset: 0x0005F7D4
		public unsafe Oid _oid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PublicKey.NativeFieldInfoPtr__oid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Oid>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PublicKey.NativeFieldInfoPtr__oid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x000615FC File Offset: 0x0005F7FC
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x00061627 File Offset: 0x0005F827
		public unsafe static Il2CppStructArray<byte> Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PublicKey.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PublicKey.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F6C RID: 3948
		private static readonly IntPtr NativeFieldInfoPtr__keyValue;

		// Token: 0x04000F6D RID: 3949
		private static readonly IntPtr NativeFieldInfoPtr__params;

		// Token: 0x04000F6E RID: 3950
		private static readonly IntPtr NativeFieldInfoPtr__oid;

		// Token: 0x04000F6F RID: 3951
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04000F70 RID: 3952
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Oid_AsnEncodedData_AsnEncodedData_0;

		// Token: 0x04000F71 RID: 3953
		private static readonly IntPtr NativeMethodInfoPtr_get_EncodedKeyValue_Public_get_AsnEncodedData_0;

		// Token: 0x04000F72 RID: 3954
		private static readonly IntPtr NativeMethodInfoPtr_get_EncodedParameters_Public_get_AsnEncodedData_0;

		// Token: 0x04000F73 RID: 3955
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_get_AsymmetricAlgorithm_0;

		// Token: 0x04000F74 RID: 3956
		private static readonly IntPtr NativeMethodInfoPtr_get_Oid_Public_get_Oid_0;

		// Token: 0x04000F75 RID: 3957
		private static readonly IntPtr NativeMethodInfoPtr_GetUnsignedBigInteger_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F76 RID: 3958
		private static readonly IntPtr NativeMethodInfoPtr_DecodeDSA_Internal_Static_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F77 RID: 3959
		private static readonly IntPtr NativeMethodInfoPtr_DecodeRSA_Internal_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_Il2CppStructArray_1_Byte_0;
	}
}
