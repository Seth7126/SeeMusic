using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.X509;
using Il2CppSystem;
using Il2CppSystem.Security.Cryptography;

namespace Il2CppMono.Security.Authenticode
{
	// Token: 0x02000054 RID: 84
	public class AuthenticodeDeformatter : AuthenticodeBase
	{
		// Token: 0x0600042F RID: 1071 RVA: 0x00015B5C File Offset: 0x00013D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107574, XrefRangeEnd = 1107589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AuthenticodeDeformatter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00015BA8 File Offset: 0x00013DA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1107605, RefRangeEnd = 1107607, XrefRangeStart = 1107589, XrefRangeEnd = 1107605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AuthenticodeDeformatter(Il2CppStructArray<byte> rawData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000174 RID: 372
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00015C0C File Offset: 0x00013E0C
		public unsafe Il2CppStructArray<byte> RawData
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1107622, RefRangeEnd = 1107623, XrefRangeStart = 1107607, XrefRangeEnd = 1107622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr_set_RawData_Public_set_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00015C68 File Offset: 0x00013E68
		public unsafe X509Certificate SigningCertificate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr_get_SigningCertificate_Public_get_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00015CC0 File Offset: 0x00013EC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1107758, RefRangeEnd = 1107759, XrefRangeStart = 1107623, XrefRangeEnd = 1107758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckSignature()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr_CheckSignature_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00015D10 File Offset: 0x00013F10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1107761, RefRangeEnd = 1107763, XrefRangeStart = 1107759, XrefRangeEnd = 1107761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CompareIssuerSerial(string issuer, Il2CppStructArray<byte> serial, X509Certificate x509)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(issuer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serial);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x509);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr_CompareIssuerSerial_Private_Boolean_String_Il2CppStructArray_1_Byte_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00015DA8 File Offset: 0x00013FA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1107859, RefRangeEnd = 1107860, XrefRangeStart = 1107763, XrefRangeEnd = 1107859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool VerifySignature(PKCS7.SignedData sd, Il2CppStructArray<byte> calculatedMessageDigest, HashAlgorithm ha)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(calculatedMessageDigest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ha);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr_VerifySignature_Private_Boolean_SignedData_Il2CppStructArray_1_Byte_HashAlgorithm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00015E40 File Offset: 0x00014040
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1107951, RefRangeEnd = 1107952, XrefRangeStart = 1107860, XrefRangeEnd = 1107951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool VerifyCounterSignature(PKCS7.SignerInfo cs, Il2CppStructArray<byte> signature)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr_VerifyCounterSignature_Private_Boolean_SignerInfo_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00015EC0 File Offset: 0x000140C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107952, XrefRangeEnd = 1107964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeDeformatter.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00015F04 File Offset: 0x00014104
		// Note: this type is marked as 'beforefieldinit'.
		static AuthenticodeDeformatter()
		{
			Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Authenticode", "AuthenticodeDeformatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr);
			AuthenticodeDeformatter.NativeFieldInfoPtr_filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "filename");
			AuthenticodeDeformatter.NativeFieldInfoPtr_rawdata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "rawdata");
			AuthenticodeDeformatter.NativeFieldInfoPtr_hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "hash");
			AuthenticodeDeformatter.NativeFieldInfoPtr_coll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "coll");
			AuthenticodeDeformatter.NativeFieldInfoPtr_signedHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "signedHash");
			AuthenticodeDeformatter.NativeFieldInfoPtr_timestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "timestamp");
			AuthenticodeDeformatter.NativeFieldInfoPtr_signingCertificate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "signingCertificate");
			AuthenticodeDeformatter.NativeFieldInfoPtr_reason = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "reason");
			AuthenticodeDeformatter.NativeFieldInfoPtr_trustedRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "trustedRoot");
			AuthenticodeDeformatter.NativeFieldInfoPtr_trustedTimestampRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "trustedTimestampRoot");
			AuthenticodeDeformatter.NativeFieldInfoPtr_entry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "entry");
			AuthenticodeDeformatter.NativeFieldInfoPtr_signerChain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "signerChain");
			AuthenticodeDeformatter.NativeFieldInfoPtr_timestampChain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, "timestampChain");
			AuthenticodeDeformatter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663767);
			AuthenticodeDeformatter.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663768);
			AuthenticodeDeformatter.NativeMethodInfoPtr_set_RawData_Public_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663769);
			AuthenticodeDeformatter.NativeMethodInfoPtr_get_SigningCertificate_Public_get_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663770);
			AuthenticodeDeformatter.NativeMethodInfoPtr_CheckSignature_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663771);
			AuthenticodeDeformatter.NativeMethodInfoPtr_CompareIssuerSerial_Private_Boolean_String_Il2CppStructArray_1_Byte_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663772);
			AuthenticodeDeformatter.NativeMethodInfoPtr_VerifySignature_Private_Boolean_SignedData_Il2CppStructArray_1_Byte_HashAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663773);
			AuthenticodeDeformatter.NativeMethodInfoPtr_VerifyCounterSignature_Private_Boolean_SignerInfo_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663774);
			AuthenticodeDeformatter.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeDeformatter>.NativeClassPtr, 100663775);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000160EC File Offset: 0x000142EC
		public AuthenticodeDeformatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x000160F8 File Offset: 0x000142F8
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x00016121 File Offset: 0x00014321
		public unsafe string filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_filename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_filename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00016148 File Offset: 0x00014348
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0001617C File Offset: 0x0001437C
		public unsafe Il2CppStructArray<byte> rawdata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_rawdata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_rawdata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x000161A4 File Offset: 0x000143A4
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x000161D8 File Offset: 0x000143D8
		public unsafe Il2CppStructArray<byte> hash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_hash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_hash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00016200 File Offset: 0x00014400
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00016234 File Offset: 0x00014434
		public unsafe X509CertificateCollection coll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_coll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_coll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001625C File Offset: 0x0001445C
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00016290 File Offset: 0x00014490
		public unsafe ASN1 signedHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_signedHash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_signedHash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000162B8 File Offset: 0x000144B8
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x000162E0 File Offset: 0x000144E0
		public unsafe DateTime timestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_timestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_timestamp)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00016304 File Offset: 0x00014504
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x00016338 File Offset: 0x00014538
		public unsafe X509Certificate signingCertificate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_signingCertificate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_signingCertificate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00016360 File Offset: 0x00014560
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x00016388 File Offset: 0x00014588
		public unsafe int reason
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_reason);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_reason)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x000163AC File Offset: 0x000145AC
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x000163D4 File Offset: 0x000145D4
		public unsafe bool trustedRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_trustedRoot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_trustedRoot)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x000163F8 File Offset: 0x000145F8
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00016420 File Offset: 0x00014620
		public unsafe bool trustedTimestampRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_trustedTimestampRoot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_trustedTimestampRoot)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00016444 File Offset: 0x00014644
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00016478 File Offset: 0x00014678
		public unsafe Il2CppStructArray<byte> entry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_entry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_entry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x000164A0 File Offset: 0x000146A0
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x000164D4 File Offset: 0x000146D4
		public unsafe X509Chain signerChain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_signerChain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Chain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_signerChain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x000164FC File Offset: 0x000146FC
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00016530 File Offset: 0x00014730
		public unsafe X509Chain timestampChain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_timestampChain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Chain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeDeformatter.NativeFieldInfoPtr_timestampChain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeFieldInfoPtr_filename;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeFieldInfoPtr_rawdata;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeFieldInfoPtr_hash;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeFieldInfoPtr_coll;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr_signedHash;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr_timestamp;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr_signingCertificate;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeFieldInfoPtr_reason;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeFieldInfoPtr_trustedRoot;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeFieldInfoPtr_trustedTimestampRoot;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeFieldInfoPtr_entry;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeFieldInfoPtr_signerChain;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeFieldInfoPtr_timestampChain;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_set_RawData_Public_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_get_SigningCertificate_Public_get_X509Certificate_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_CheckSignature_Private_Boolean_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_CompareIssuerSerial_Private_Boolean_String_Il2CppStructArray_1_Byte_X509Certificate_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_VerifySignature_Private_Boolean_SignedData_Il2CppStructArray_1_Byte_HashAlgorithm_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_VerifyCounterSignature_Private_Boolean_SignerInfo_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;
	}
}
