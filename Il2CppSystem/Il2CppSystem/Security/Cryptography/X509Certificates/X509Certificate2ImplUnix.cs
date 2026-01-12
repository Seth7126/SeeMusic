using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;
using Internal.Cryptography.Pal;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000154 RID: 340
	public class X509Certificate2ImplUnix : X509Certificate2Impl
	{
		// Token: 0x0600136B RID: 4971 RVA: 0x000649BC File Offset: 0x00062BBC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 586279, RefRangeEnd = 586293, XrefRangeStart = 586276, XrefRangeEnd = 586279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureCertData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_EnsureCertData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00064A00 File Offset: 0x00062C00
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<byte> GetRawCertData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2ImplUnix.NativeMethodInfoPtr_GetRawCertData_Protected_Abstract_Virtual_New_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x00064A64 File Offset: 0x00062C64
		public unsafe override string KeyAlgorithm
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586293, XrefRangeEnd = 586294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_KeyAlgorithm_Public_Virtual_Final_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x00064AB0 File Offset: 0x00062CB0
		public unsafe override Il2CppStructArray<byte> KeyAlgorithmParameters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586294, XrefRangeEnd = 586295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_KeyAlgorithmParameters_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x0600136F RID: 4975 RVA: 0x00064B08 File Offset: 0x00062D08
		public unsafe override Il2CppStructArray<byte> PublicKeyValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586295, XrefRangeEnd = 586296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_PublicKeyValue_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001370 RID: 4976 RVA: 0x00064B60 File Offset: 0x00062D60
		public unsafe override Il2CppStructArray<byte> SerialNumber
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586296, XrefRangeEnd = 586297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_SerialNumber_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001371 RID: 4977 RVA: 0x00064BB8 File Offset: 0x00062DB8
		public unsafe override string SignatureAlgorithm
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586297, XrefRangeEnd = 586298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_SignatureAlgorithm_Public_Virtual_Final_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x00064C04 File Offset: 0x00062E04
		public unsafe override int Version
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586298, XrefRangeEnd = 586299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Version_Public_Virtual_Final_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001373 RID: 4979 RVA: 0x00064C54 File Offset: 0x00062E54
		public unsafe override X500DistinguishedName SubjectName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586299, XrefRangeEnd = 586300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_SubjectName_Public_Virtual_Final_get_X500DistinguishedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr3) : null;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x00064CAC File Offset: 0x00062EAC
		public unsafe override X500DistinguishedName IssuerName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586300, XrefRangeEnd = 586301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_IssuerName_Public_Virtual_Final_get_X500DistinguishedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr3) : null;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x00064D04 File Offset: 0x00062F04
		public unsafe override string Subject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Subject_Public_Virtual_Final_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001376 RID: 4982 RVA: 0x00064D50 File Offset: 0x00062F50
		public unsafe override string Issuer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Issuer_Public_Virtual_Final_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x00064D9C File Offset: 0x00062F9C
		public unsafe override Il2CppStructArray<byte> RawData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586301, XrefRangeEnd = 586302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_RawData_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x00064DF4 File Offset: 0x00062FF4
		public unsafe override Il2CppStructArray<byte> Thumbprint
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586302, XrefRangeEnd = 586311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Thumbprint_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x00064E4C File Offset: 0x0006304C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586311, XrefRangeEnd = 586313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetNameInfo(X509NameType nameType, bool forIssuer)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_GetNameInfo_Public_Virtual_Final_String_X509NameType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x00064EBC File Offset: 0x000630BC
		public unsafe override IEnumerable<X509Extension> Extensions
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586313, XrefRangeEnd = 586314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Extensions_Public_Virtual_Final_get_IEnumerable_1_X509Extension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<X509Extension>>(intPtr3) : null;
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x00064F14 File Offset: 0x00063114
		public unsafe override DateTime NotAfter
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586314, XrefRangeEnd = 586319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_NotAfter_Public_Virtual_Final_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x00064F64 File Offset: 0x00063164
		public unsafe override DateTime NotBefore
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586319, XrefRangeEnd = 586324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_get_NotBefore_Public_Virtual_Final_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00064FB4 File Offset: 0x000631B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586324, XrefRangeEnd = 586329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AppendPrivateKeyInfo(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_AppendPrivateKeyInfo_Public_Virtual_Final_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00065010 File Offset: 0x00063210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586329, XrefRangeEnd = 586348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> Export(X509ContentType contentType, SafePasswordHandle password)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref contentType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_Export_Public_Virtual_Final_Il2CppStructArray_1_Byte_X509ContentType_SafePasswordHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00065090 File Offset: 0x00063290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586348, XrefRangeEnd = 586351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ExportPkcs12(SafePasswordHandle password)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(password);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_ExportPkcs12_Private_Il2CppStructArray_1_Byte_SafePasswordHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00065100 File Offset: 0x00063300
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 586388, RefRangeEnd = 586392, XrefRangeStart = 586351, XrefRangeEnd = 586388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ExportPkcs12(string password)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr_ExportPkcs12_Private_Il2CppStructArray_1_Byte_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00065170 File Offset: 0x00063370
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2ImplUnix()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2ImplUnix.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x000651BC File Offset: 0x000633BC
		// Note: this type is marked as 'beforefieldinit'.
		static X509Certificate2ImplUnix()
		{
			Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509Certificate2ImplUnix");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr);
			X509Certificate2ImplUnix.NativeFieldInfoPtr_readCertData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, "readCertData");
			X509Certificate2ImplUnix.NativeFieldInfoPtr_certData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, "certData");
			X509Certificate2ImplUnix.NativeMethodInfoPtr_EnsureCertData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665808);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_GetRawCertData_Protected_Abstract_Virtual_New_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665809);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_KeyAlgorithm_Public_Virtual_Final_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665810);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_KeyAlgorithmParameters_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665811);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_PublicKeyValue_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665812);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_SerialNumber_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665813);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_SignatureAlgorithm_Public_Virtual_Final_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665814);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Version_Public_Virtual_Final_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665815);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_SubjectName_Public_Virtual_Final_get_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665816);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_IssuerName_Public_Virtual_Final_get_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665817);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Subject_Public_Virtual_Final_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665818);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Issuer_Public_Virtual_Final_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665819);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_RawData_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665820);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Thumbprint_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665821);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_GetNameInfo_Public_Virtual_Final_String_X509NameType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665822);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_Extensions_Public_Virtual_Final_get_IEnumerable_1_X509Extension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665823);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_NotAfter_Public_Virtual_Final_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665824);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_get_NotBefore_Public_Virtual_Final_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665825);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_AppendPrivateKeyInfo_Public_Virtual_Final_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665826);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_Export_Public_Virtual_Final_Il2CppStructArray_1_Byte_X509ContentType_SafePasswordHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665827);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_ExportPkcs12_Private_Il2CppStructArray_1_Byte_SafePasswordHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665828);
			X509Certificate2ImplUnix.NativeMethodInfoPtr_ExportPkcs12_Private_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665829);
			X509Certificate2ImplUnix.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2ImplUnix>.NativeClassPtr, 100665830);
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x000653E0 File Offset: 0x000635E0
		public X509Certificate2ImplUnix(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x000653EC File Offset: 0x000635EC
		// (set) Token: 0x06001385 RID: 4997 RVA: 0x00065414 File Offset: 0x00063614
		public unsafe bool readCertData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2ImplUnix.NativeFieldInfoPtr_readCertData);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2ImplUnix.NativeFieldInfoPtr_readCertData)) = value;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x00065438 File Offset: 0x00063638
		// (set) Token: 0x06001387 RID: 4999 RVA: 0x0006546A File Offset: 0x0006366A
		public CertificateData certData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2ImplUnix.NativeFieldInfoPtr_certData);
				return new CertificateData(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2ImplUnix.NativeFieldInfoPtr_certData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CertificateData>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000FE9 RID: 4073
		private static readonly IntPtr NativeFieldInfoPtr_readCertData;

		// Token: 0x04000FEA RID: 4074
		private static readonly IntPtr NativeFieldInfoPtr_certData;

		// Token: 0x04000FEB RID: 4075
		private static readonly IntPtr NativeMethodInfoPtr_EnsureCertData_Private_Void_0;

		// Token: 0x04000FEC RID: 4076
		private static readonly IntPtr NativeMethodInfoPtr_GetRawCertData_Protected_Abstract_Virtual_New_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FED RID: 4077
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyAlgorithm_Public_Virtual_Final_get_String_0;

		// Token: 0x04000FEE RID: 4078
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyAlgorithmParameters_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FEF RID: 4079
		private static readonly IntPtr NativeMethodInfoPtr_get_PublicKeyValue_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FF0 RID: 4080
		private static readonly IntPtr NativeMethodInfoPtr_get_SerialNumber_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FF1 RID: 4081
		private static readonly IntPtr NativeMethodInfoPtr_get_SignatureAlgorithm_Public_Virtual_Final_get_String_0;

		// Token: 0x04000FF2 RID: 4082
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_Final_get_Int32_0;

		// Token: 0x04000FF3 RID: 4083
		private static readonly IntPtr NativeMethodInfoPtr_get_SubjectName_Public_Virtual_Final_get_X500DistinguishedName_0;

		// Token: 0x04000FF4 RID: 4084
		private static readonly IntPtr NativeMethodInfoPtr_get_IssuerName_Public_Virtual_Final_get_X500DistinguishedName_0;

		// Token: 0x04000FF5 RID: 4085
		private static readonly IntPtr NativeMethodInfoPtr_get_Subject_Public_Virtual_Final_get_String_0;

		// Token: 0x04000FF6 RID: 4086
		private static readonly IntPtr NativeMethodInfoPtr_get_Issuer_Public_Virtual_Final_get_String_0;

		// Token: 0x04000FF7 RID: 4087
		private static readonly IntPtr NativeMethodInfoPtr_get_RawData_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FF8 RID: 4088
		private static readonly IntPtr NativeMethodInfoPtr_get_Thumbprint_Public_Virtual_Final_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FF9 RID: 4089
		private static readonly IntPtr NativeMethodInfoPtr_GetNameInfo_Public_Virtual_Final_String_X509NameType_Boolean_0;

		// Token: 0x04000FFA RID: 4090
		private static readonly IntPtr NativeMethodInfoPtr_get_Extensions_Public_Virtual_Final_get_IEnumerable_1_X509Extension_0;

		// Token: 0x04000FFB RID: 4091
		private static readonly IntPtr NativeMethodInfoPtr_get_NotAfter_Public_Virtual_Final_get_DateTime_0;

		// Token: 0x04000FFC RID: 4092
		private static readonly IntPtr NativeMethodInfoPtr_get_NotBefore_Public_Virtual_Final_get_DateTime_0;

		// Token: 0x04000FFD RID: 4093
		private static readonly IntPtr NativeMethodInfoPtr_AppendPrivateKeyInfo_Public_Virtual_Final_Void_StringBuilder_0;

		// Token: 0x04000FFE RID: 4094
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Final_Il2CppStructArray_1_Byte_X509ContentType_SafePasswordHandle_0;

		// Token: 0x04000FFF RID: 4095
		private static readonly IntPtr NativeMethodInfoPtr_ExportPkcs12_Private_Il2CppStructArray_1_Byte_SafePasswordHandle_0;

		// Token: 0x04001000 RID: 4096
		private static readonly IntPtr NativeMethodInfoPtr_ExportPkcs12_Private_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04001001 RID: 4097
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
