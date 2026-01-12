using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Security.Cryptography;

namespace Il2CppMono.Security.X509
{
	// Token: 0x0200000F RID: 15
	[DefaultMember("Item")]
	public class X509Crl : Object
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00007348 File Offset: 0x00005548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1104059, XrefRangeEnd = 1104078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Crl(Il2CppStructArray<byte> crl)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Crl>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(crl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000073AC File Offset: 0x000055AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1104155, RefRangeEnd = 1104157, XrefRangeStart = 1104078, XrefRangeEnd = 1104155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Parse(Il2CppStructArray<byte> crl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(crl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_Parse_Private_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00007408 File Offset: 0x00005608
		public unsafe X509ExtensionCollection Extensions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509ExtensionCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00007460 File Offset: 0x00005660
		public unsafe Il2CppStructArray<byte> Hash
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1104174, RefRangeEnd = 1104177, XrefRangeStart = 1104157, XrefRangeEnd = 1104174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_get_Hash_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000074B8 File Offset: 0x000056B8
		public unsafe string IssuerName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_get_IssuerName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00007504 File Offset: 0x00005704
		public unsafe DateTime NextUpdate
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_get_NextUpdate_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007554 File Offset: 0x00005754
		[CallerCount(0)]
		public unsafe bool Compare(Il2CppStructArray<byte> array1, Il2CppStructArray<byte> array2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_Compare_Private_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000075D4 File Offset: 0x000057D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1104185, RefRangeEnd = 1104186, XrefRangeStart = 1104177, XrefRangeEnd = 1104185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Crl.X509CrlEntry GetCrlEntry(X509Certificate x509)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x509);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_GetCrlEntry_Public_X509CrlEntry_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Crl.X509CrlEntry>(intPtr3) : null;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00007644 File Offset: 0x00005844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1104194, RefRangeEnd = 1104195, XrefRangeStart = 1104186, XrefRangeEnd = 1104194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Crl.X509CrlEntry GetCrlEntry(Il2CppStructArray<byte> serialNumber)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serialNumber);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_GetCrlEntry_Public_X509CrlEntry_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Crl.X509CrlEntry>(intPtr3) : null;
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000076B4 File Offset: 0x000058B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1104225, RefRangeEnd = 1104226, XrefRangeStart = 1104195, XrefRangeEnd = 1104225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool VerifySignature(AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique dsa)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dsa);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_VerifySignature_Internal_Boolean_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000771C File Offset: 0x0000591C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1104226, XrefRangeEnd = 1104236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool VerifySignature(AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique rsa)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rsa);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_VerifySignature_Internal_Boolean_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007784 File Offset: 0x00005984
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1104270, RefRangeEnd = 1104271, XrefRangeStart = 1104236, XrefRangeEnd = 1104270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool VerifySignature(AsymmetricAlgorithm aa)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aa);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.NativeMethodInfoPtr_VerifySignature_Public_Boolean_AsymmetricAlgorithm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000077EC File Offset: 0x000059EC
		// Note: this type is marked as 'beforefieldinit'.
		static X509Crl()
		{
			Il2CppClassPointerStore<X509Crl>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.X509", "X509Crl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Crl>.NativeClassPtr);
			X509Crl.NativeFieldInfoPtr_issuer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "issuer");
			X509Crl.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "version");
			X509Crl.NativeFieldInfoPtr_thisUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "thisUpdate");
			X509Crl.NativeFieldInfoPtr_nextUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "nextUpdate");
			X509Crl.NativeFieldInfoPtr_entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "entries");
			X509Crl.NativeFieldInfoPtr_signatureOID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "signatureOID");
			X509Crl.NativeFieldInfoPtr_signature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "signature");
			X509Crl.NativeFieldInfoPtr_extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "extensions");
			X509Crl.NativeFieldInfoPtr_encoded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "encoded");
			X509Crl.NativeFieldInfoPtr_hash_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "hash_value");
			X509Crl.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663421);
			X509Crl.NativeMethodInfoPtr_Parse_Private_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663422);
			X509Crl.NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663423);
			X509Crl.NativeMethodInfoPtr_get_Hash_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663424);
			X509Crl.NativeMethodInfoPtr_get_IssuerName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663425);
			X509Crl.NativeMethodInfoPtr_get_NextUpdate_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663426);
			X509Crl.NativeMethodInfoPtr_Compare_Private_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663427);
			X509Crl.NativeMethodInfoPtr_GetCrlEntry_Public_X509CrlEntry_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663428);
			X509Crl.NativeMethodInfoPtr_GetCrlEntry_Public_X509CrlEntry_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663429);
			X509Crl.NativeMethodInfoPtr_VerifySignature_Internal_Boolean_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663430);
			X509Crl.NativeMethodInfoPtr_VerifySignature_Internal_Boolean_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663431);
			X509Crl.NativeMethodInfoPtr_VerifySignature_Public_Boolean_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, 100663432);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002190 File Offset: 0x00000390
		public X509Crl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000079D4 File Offset: 0x00005BD4
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000079FD File Offset: 0x00005BFD
		public unsafe string issuer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_issuer);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_issuer), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00007A24 File Offset: 0x00005C24
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00007A4C File Offset: 0x00005C4C
		public unsafe byte version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_version)) = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00007A70 File Offset: 0x00005C70
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00007A98 File Offset: 0x00005C98
		public unsafe DateTime thisUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_thisUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_thisUpdate)) = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00007ABC File Offset: 0x00005CBC
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00007AE4 File Offset: 0x00005CE4
		public unsafe DateTime nextUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_nextUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_nextUpdate)) = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00007B08 File Offset: 0x00005D08
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00007B3C File Offset: 0x00005D3C
		public unsafe ArrayList entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00007B64 File Offset: 0x00005D64
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00007B8D File Offset: 0x00005D8D
		public unsafe string signatureOID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_signatureOID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_signatureOID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00007BB4 File Offset: 0x00005DB4
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00007BE8 File Offset: 0x00005DE8
		public unsafe Il2CppStructArray<byte> signature
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_signature);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_signature), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00007C10 File Offset: 0x00005E10
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00007C44 File Offset: 0x00005E44
		public unsafe X509ExtensionCollection extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509ExtensionCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00007C6C File Offset: 0x00005E6C
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00007CA0 File Offset: 0x00005EA0
		public unsafe Il2CppStructArray<byte> encoded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_encoded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_encoded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00007CC8 File Offset: 0x00005EC8
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00007CFC File Offset: 0x00005EFC
		public unsafe Il2CppStructArray<byte> hash_value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_hash_value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.NativeFieldInfoPtr_hash_value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeFieldInfoPtr_issuer;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr_thisUpdate;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeFieldInfoPtr_nextUpdate;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr_entries;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_signatureOID;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr_signature;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr_extensions;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr_encoded;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr_hash_value;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Private_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_get_Hash_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_get_IssuerName_Public_get_String_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_get_NextUpdate_Public_get_DateTime_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Private_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_GetCrlEntry_Public_X509CrlEntry_X509Certificate_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_GetCrlEntry_Public_X509CrlEntry_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_VerifySignature_Internal_Boolean_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_VerifySignature_Internal_Boolean_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_VerifySignature_Public_Boolean_AsymmetricAlgorithm_0;

		// Token: 0x02000010 RID: 16
		public class X509CrlEntry : Object
		{
			// Token: 0x0600012F RID: 303 RVA: 0x00007D24 File Offset: 0x00005F24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1104040, XrefRangeEnd = 1104056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe X509CrlEntry(ASN1 entry)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.X509CrlEntry.NativeMethodInfoPtr__ctor_Internal_Void_ASN1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000130 RID: 304 RVA: 0x00007D88 File Offset: 0x00005F88
			public unsafe Il2CppStructArray<byte> SerialNumber
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1104056, XrefRangeEnd = 1104059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.X509CrlEntry.NativeMethodInfoPtr_get_SerialNumber_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000131 RID: 305 RVA: 0x00007DE0 File Offset: 0x00005FE0
			public unsafe DateTime RevocationDate
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.X509CrlEntry.NativeMethodInfoPtr_get_RevocationDate_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000132 RID: 306 RVA: 0x00007E30 File Offset: 0x00006030
			public unsafe X509ExtensionCollection Extensions
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Crl.X509CrlEntry.NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509ExtensionCollection>(intPtr3) : null;
				}
			}

			// Token: 0x06000133 RID: 307 RVA: 0x00007E88 File Offset: 0x00006088
			// Note: this type is marked as 'beforefieldinit'.
			static X509CrlEntry()
			{
				Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<X509Crl>.NativeClassPtr, "X509CrlEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr);
				X509Crl.X509CrlEntry.NativeFieldInfoPtr_sn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr, "sn");
				X509Crl.X509CrlEntry.NativeFieldInfoPtr_revocationDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr, "revocationDate");
				X509Crl.X509CrlEntry.NativeFieldInfoPtr_extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr, "extensions");
				X509Crl.X509CrlEntry.NativeMethodInfoPtr__ctor_Internal_Void_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr, 100663433);
				X509Crl.X509CrlEntry.NativeMethodInfoPtr_get_SerialNumber_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr, 100663434);
				X509Crl.X509CrlEntry.NativeMethodInfoPtr_get_RevocationDate_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr, 100663435);
				X509Crl.X509CrlEntry.NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Crl.X509CrlEntry>.NativeClassPtr, 100663436);
			}

			// Token: 0x06000134 RID: 308 RVA: 0x00002190 File Offset: 0x00000390
			public X509CrlEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000135 RID: 309 RVA: 0x00007F40 File Offset: 0x00006140
			// (set) Token: 0x06000136 RID: 310 RVA: 0x00007F74 File Offset: 0x00006174
			public unsafe Il2CppStructArray<byte> sn
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.X509CrlEntry.NativeFieldInfoPtr_sn);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.X509CrlEntry.NativeFieldInfoPtr_sn), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000137 RID: 311 RVA: 0x00007F9C File Offset: 0x0000619C
			// (set) Token: 0x06000138 RID: 312 RVA: 0x00007FC4 File Offset: 0x000061C4
			public unsafe DateTime revocationDate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.X509CrlEntry.NativeFieldInfoPtr_revocationDate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.X509CrlEntry.NativeFieldInfoPtr_revocationDate)) = value;
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000139 RID: 313 RVA: 0x00007FE8 File Offset: 0x000061E8
			// (set) Token: 0x0600013A RID: 314 RVA: 0x0000801C File Offset: 0x0000621C
			public unsafe X509ExtensionCollection extensions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.X509CrlEntry.NativeFieldInfoPtr_extensions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509ExtensionCollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Crl.X509CrlEntry.NativeFieldInfoPtr_extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeFieldInfoPtr_sn;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr_revocationDate;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr_extensions;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ASN1_0;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeMethodInfoPtr_get_SerialNumber_Public_get_Il2CppStructArray_1_Byte_0;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeMethodInfoPtr_get_RevocationDate_Public_get_DateTime_0;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0;
		}
	}
}
