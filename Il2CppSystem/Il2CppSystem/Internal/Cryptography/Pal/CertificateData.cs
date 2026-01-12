using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Security.Cryptography;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Internal.Cryptography.Pal
{
	// Token: 0x020000AD RID: 173
	public sealed class CertificateData : ValueType
	{
		// Token: 0x060006C7 RID: 1735 RVA: 0x00024238 File Offset: 0x00022438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567011, RefRangeEnd = 567012, XrefRangeStart = 566834, XrefRangeEnd = 567011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CertificateData(Il2CppStructArray<byte> rawData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CertificateData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000242A0 File Offset: 0x000224A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567081, RefRangeEnd = 567082, XrefRangeStart = 567012, XrefRangeEnd = 567081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetNameInfo(X509NameType nameType, bool forIssuer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forIssuer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData.NativeMethodInfoPtr_GetNameInfo_Public_String_X509NameType_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00024318 File Offset: 0x00022518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567103, RefRangeEnd = 567104, XrefRangeStart = 567082, XrefRangeEnd = 567103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetSimpleNameInfo(X500DistinguishedName name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData.NativeMethodInfoPtr_GetSimpleNameInfo_Private_Static_String_X500DistinguishedName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0002436C File Offset: 0x0002256C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567116, RefRangeEnd = 567117, XrefRangeStart = 567104, XrefRangeEnd = 567116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FindAltNameMatch(Il2CppStructArray<byte> extensionBytes, GeneralNameType matchType, string otherOid)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extensionBytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(otherOid);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData.NativeMethodInfoPtr_FindAltNameMatch_Private_Static_String_Il2CppStructArray_1_Byte_GeneralNameType_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x000243EC File Offset: 0x000225EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567123, RefRangeEnd = 567125, XrefRangeStart = 567117, XrefRangeEnd = 567123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<KeyValuePair<string, string>> ReadReverseRdns(X500DistinguishedName name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData.NativeMethodInfoPtr_ReadReverseRdns_Private_Static_IEnumerable_1_KeyValuePair_2_String_String_X500DistinguishedName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<KeyValuePair<string, string>>>(intPtr3) : null;
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002444C File Offset: 0x0002264C
		// Note: this type is marked as 'beforefieldinit'.
		static CertificateData()
		{
			Il2CppClassPointerStore<CertificateData>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Internal.Cryptography.Pal", "CertificateData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CertificateData>.NativeClassPtr);
			CertificateData.NativeFieldInfoPtr_RawData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "RawData");
			CertificateData.NativeFieldInfoPtr_SubjectPublicKeyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "SubjectPublicKeyInfo");
			CertificateData.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "Version");
			CertificateData.NativeFieldInfoPtr_SerialNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "SerialNumber");
			CertificateData.NativeFieldInfoPtr_TbsSignature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "TbsSignature");
			CertificateData.NativeFieldInfoPtr_Issuer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "Issuer");
			CertificateData.NativeFieldInfoPtr_NotBefore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "NotBefore");
			CertificateData.NativeFieldInfoPtr_NotAfter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "NotAfter");
			CertificateData.NativeFieldInfoPtr_Subject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "Subject");
			CertificateData.NativeFieldInfoPtr_PublicKeyAlgorithm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "PublicKeyAlgorithm");
			CertificateData.NativeFieldInfoPtr_PublicKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "PublicKey");
			CertificateData.NativeFieldInfoPtr_IssuerUniqueId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "IssuerUniqueId");
			CertificateData.NativeFieldInfoPtr_SubjectUniqueId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "SubjectUniqueId");
			CertificateData.NativeFieldInfoPtr_Extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "Extensions");
			CertificateData.NativeFieldInfoPtr_SignatureAlgorithm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "SignatureAlgorithm");
			CertificateData.NativeFieldInfoPtr_SignatureValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "SignatureValue");
			CertificateData.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, 100664142);
			CertificateData.NativeMethodInfoPtr_GetNameInfo_Public_String_X509NameType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, 100664143);
			CertificateData.NativeMethodInfoPtr_GetSimpleNameInfo_Private_Static_String_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, 100664144);
			CertificateData.NativeMethodInfoPtr_FindAltNameMatch_Private_Static_String_Il2CppStructArray_1_Byte_GeneralNameType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, 100664145);
			CertificateData.NativeMethodInfoPtr_ReadReverseRdns_Private_Static_IEnumerable_1_KeyValuePair_2_String_String_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, 100664146);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000042F3 File Offset: 0x000024F3
		public CertificateData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00024620 File Offset: 0x00022820
		public CertificateData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CertificateData>.NativeClassPtr))
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00024634 File Offset: 0x00022834
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00024668 File Offset: 0x00022868
		public unsafe Il2CppStructArray<byte> RawData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_RawData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_RawData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00024690 File Offset: 0x00022890
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x000246C4 File Offset: 0x000228C4
		public unsafe Il2CppStructArray<byte> SubjectPublicKeyInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SubjectPublicKeyInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SubjectPublicKeyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x000246EC File Offset: 0x000228EC
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00024714 File Offset: 0x00022914
		public unsafe int Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Version)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00024738 File Offset: 0x00022938
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x0002476C File Offset: 0x0002296C
		public unsafe Il2CppStructArray<byte> SerialNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SerialNumber);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SerialNumber), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00024794 File Offset: 0x00022994
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x000247C6 File Offset: 0x000229C6
		public CertificateData.AlgorithmIdentifier TbsSignature
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_TbsSignature);
				return new CertificateData.AlgorithmIdentifier(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_TbsSignature), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x000247FC File Offset: 0x000229FC
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x00024830 File Offset: 0x00022A30
		public unsafe X500DistinguishedName Issuer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Issuer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Issuer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00024858 File Offset: 0x00022A58
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x00024880 File Offset: 0x00022A80
		public unsafe DateTime NotBefore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_NotBefore);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_NotBefore)) = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x000248A4 File Offset: 0x00022AA4
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x000248CC File Offset: 0x00022ACC
		public unsafe DateTime NotAfter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_NotAfter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_NotAfter)) = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x000248F0 File Offset: 0x00022AF0
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00024924 File Offset: 0x00022B24
		public unsafe X500DistinguishedName Subject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Subject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Subject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x0002494C File Offset: 0x00022B4C
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x0002497E File Offset: 0x00022B7E
		public CertificateData.AlgorithmIdentifier PublicKeyAlgorithm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_PublicKeyAlgorithm);
				return new CertificateData.AlgorithmIdentifier(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_PublicKeyAlgorithm), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000249B4 File Offset: 0x00022BB4
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x000249E8 File Offset: 0x00022BE8
		public unsafe Il2CppStructArray<byte> PublicKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_PublicKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_PublicKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00024A10 File Offset: 0x00022C10
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00024A44 File Offset: 0x00022C44
		public unsafe Il2CppStructArray<byte> IssuerUniqueId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_IssuerUniqueId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_IssuerUniqueId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00024A6C File Offset: 0x00022C6C
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x00024AA0 File Offset: 0x00022CA0
		public unsafe Il2CppStructArray<byte> SubjectUniqueId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SubjectUniqueId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SubjectUniqueId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00024AC8 File Offset: 0x00022CC8
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00024AFC File Offset: 0x00022CFC
		public unsafe List<X509Extension> Extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<X509Extension>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_Extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00024B24 File Offset: 0x00022D24
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x00024B56 File Offset: 0x00022D56
		public CertificateData.AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SignatureAlgorithm);
				return new CertificateData.AlgorithmIdentifier(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SignatureAlgorithm), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00024B8C File Offset: 0x00022D8C
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x00024BC0 File Offset: 0x00022DC0
		public unsafe Il2CppStructArray<byte> SignatureValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SignatureValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.NativeFieldInfoPtr_SignatureValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeFieldInfoPtr_RawData;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeFieldInfoPtr_SubjectPublicKeyInfo;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeFieldInfoPtr_Version;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeFieldInfoPtr_SerialNumber;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeFieldInfoPtr_TbsSignature;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeFieldInfoPtr_Issuer;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeFieldInfoPtr_NotBefore;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeFieldInfoPtr_NotAfter;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeFieldInfoPtr_Subject;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeFieldInfoPtr_PublicKeyAlgorithm;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeFieldInfoPtr_PublicKey;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeFieldInfoPtr_IssuerUniqueId;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeFieldInfoPtr_SubjectUniqueId;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeFieldInfoPtr_Extensions;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeFieldInfoPtr_SignatureAlgorithm;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeFieldInfoPtr_SignatureValue;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_GetNameInfo_Public_String_X509NameType_Boolean_0;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeMethodInfoPtr_GetSimpleNameInfo_Private_Static_String_X500DistinguishedName_0;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeMethodInfoPtr_FindAltNameMatch_Private_Static_String_Il2CppStructArray_1_Byte_GeneralNameType_String_0;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeMethodInfoPtr_ReadReverseRdns_Private_Static_IEnumerable_1_KeyValuePair_2_String_String_X500DistinguishedName_0;

		// Token: 0x020000AE RID: 174
		public sealed class AlgorithmIdentifier : ValueType
		{
			// Token: 0x060006EF RID: 1775 RVA: 0x00024BE8 File Offset: 0x00022DE8
			// Note: this type is marked as 'beforefieldinit'.
			static AlgorithmIdentifier()
			{
				Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "AlgorithmIdentifier");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr);
				CertificateData.AlgorithmIdentifier.NativeFieldInfoPtr_AlgorithmId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, "AlgorithmId");
				CertificateData.AlgorithmIdentifier.NativeFieldInfoPtr_Parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr, "Parameters");
			}

			// Token: 0x060006F0 RID: 1776 RVA: 0x000042F3 File Offset: 0x000024F3
			public AlgorithmIdentifier(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006F1 RID: 1777 RVA: 0x00024C3B File Offset: 0x00022E3B
			public AlgorithmIdentifier()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CertificateData.AlgorithmIdentifier>.NativeClassPtr))
			{
			}

			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00024C50 File Offset: 0x00022E50
			// (set) Token: 0x060006F3 RID: 1779 RVA: 0x00024C79 File Offset: 0x00022E79
			public unsafe string AlgorithmId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.AlgorithmIdentifier.NativeFieldInfoPtr_AlgorithmId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.AlgorithmIdentifier.NativeFieldInfoPtr_AlgorithmId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00024CA0 File Offset: 0x00022EA0
			// (set) Token: 0x060006F5 RID: 1781 RVA: 0x00024CD4 File Offset: 0x00022ED4
			public unsafe Il2CppStructArray<byte> Parameters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.AlgorithmIdentifier.NativeFieldInfoPtr_Parameters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData.AlgorithmIdentifier.NativeFieldInfoPtr_Parameters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000542 RID: 1346
			private static readonly IntPtr NativeFieldInfoPtr_AlgorithmId;

			// Token: 0x04000543 RID: 1347
			private static readonly IntPtr NativeFieldInfoPtr_Parameters;
		}

		// Token: 0x020000AF RID: 175
		[ObfuscatedName("Internal.Cryptography.Pal.CertificateData/<ReadReverseRdns>d__21")]
		public sealed class _ReadReverseRdns_d__21 : Object
		{
			// Token: 0x060006F6 RID: 1782 RVA: 0x00024CFC File Offset: 0x00022EFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566773, XrefRangeEnd = 566775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ReadReverseRdns_d__21(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006F7 RID: 1783 RVA: 0x00024D5C File Offset: 0x00022F5C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006F8 RID: 1784 RVA: 0x00024DA0 File Offset: 0x00022FA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566775, XrefRangeEnd = 566817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170001B9 RID: 441
			// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00024DF0 File Offset: 0x00022FF0
			public unsafe KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_String___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<string, string>(intPtr);
				}
			}

			// Token: 0x060006FA RID: 1786 RVA: 0x00024E3C File Offset: 0x0002303C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566817, XrefRangeEnd = 566823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170001BA RID: 442
			// (get) Token: 0x060006FB RID: 1787 RVA: 0x00024E80 File Offset: 0x00023080
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566823, XrefRangeEnd = 566826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060006FC RID: 1788 RVA: 0x00024ED8 File Offset: 0x000230D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566826, XrefRangeEnd = 566834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<KeyValuePair<string, string>> System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_String___GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_String___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, string>>>(intPtr3) : null;
			}

			// Token: 0x060006FD RID: 1789 RVA: 0x00024F30 File Offset: 0x00023130
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060006FE RID: 1790 RVA: 0x00024F88 File Offset: 0x00023188
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadReverseRdns_d__21()
			{
				Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, "<ReadReverseRdns>d__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr);
				CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, "<>1__state");
				CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, "<>2__current");
				CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, "<>l__initialThreadId");
				CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, "name");
				CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr___3__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, "<>3__name");
				CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr__rdnReaders_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, "<rdnReaders>5__2");
				CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr__rdnReader_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, "<rdnReader>5__3");
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664147);
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664148);
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664149);
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_String___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664150);
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664151);
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664152);
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_String___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664153);
				CertificateData._ReadReverseRdns_d__21.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateData._ReadReverseRdns_d__21>.NativeClassPtr, 100664154);
			}

			// Token: 0x060006FF RID: 1791 RVA: 0x0000257C File Offset: 0x0000077C
			public _ReadReverseRdns_d__21(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x06000700 RID: 1792 RVA: 0x000250E0 File Offset: 0x000232E0
			// (set) Token: 0x06000701 RID: 1793 RVA: 0x00025108 File Offset: 0x00023308
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x06000702 RID: 1794 RVA: 0x0002512C File Offset: 0x0002332C
			// (set) Token: 0x06000703 RID: 1795 RVA: 0x0002515E File Offset: 0x0002335E
			public KeyValuePair<string, string> field_Private_KeyValuePair_2_String_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0);
					return new KeyValuePair<string, string>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<string, string>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<string, string>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x06000704 RID: 1796 RVA: 0x00025194 File Offset: 0x00023394
			// (set) Token: 0x06000705 RID: 1797 RVA: 0x000251BC File Offset: 0x000233BC
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x06000706 RID: 1798 RVA: 0x000251E0 File Offset: 0x000233E0
			// (set) Token: 0x06000707 RID: 1799 RVA: 0x00025214 File Offset: 0x00023414
			public unsafe X500DistinguishedName name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x06000708 RID: 1800 RVA: 0x0002523C File Offset: 0x0002343C
			// (set) Token: 0x06000709 RID: 1801 RVA: 0x00025270 File Offset: 0x00023470
			public unsafe X500DistinguishedName __3__name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr___3__name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr___3__name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x0600070A RID: 1802 RVA: 0x00025298 File Offset: 0x00023498
			// (set) Token: 0x0600070B RID: 1803 RVA: 0x000252CC File Offset: 0x000234CC
			public unsafe Stack<DerSequenceReader> _rdnReaders_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr__rdnReaders_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<DerSequenceReader>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr__rdnReaders_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B8 RID: 440
			// (get) Token: 0x0600070C RID: 1804 RVA: 0x000252F4 File Offset: 0x000234F4
			// (set) Token: 0x0600070D RID: 1805 RVA: 0x00025328 File Offset: 0x00023528
			public unsafe DerSequenceReader _rdnReader_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr__rdnReader_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DerSequenceReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateData._ReadReverseRdns_d__21.NativeFieldInfoPtr__rdnReader_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000544 RID: 1348
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000545 RID: 1349
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0;

			// Token: 0x04000546 RID: 1350
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000547 RID: 1351
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000548 RID: 1352
			private static readonly IntPtr NativeFieldInfoPtr___3__name;

			// Token: 0x04000549 RID: 1353
			private static readonly IntPtr NativeFieldInfoPtr__rdnReaders_5__2;

			// Token: 0x0400054A RID: 1354
			private static readonly IntPtr NativeFieldInfoPtr__rdnReader_5__3;

			// Token: 0x0400054B RID: 1355
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400054C RID: 1356
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400054D RID: 1357
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400054E RID: 1358
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_String___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_String_0;

			// Token: 0x0400054F RID: 1359
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000550 RID: 1360
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000551 RID: 1361
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_String___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_String_0;

			// Token: 0x04000552 RID: 1362
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
