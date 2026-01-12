using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class X509Certificate2 : X509Certificate
	{
		// Token: 0x060012FE RID: 4862 RVA: 0x0006229C File Offset: 0x0006049C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585366, XrefRangeEnd = 585382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x000622EC File Offset: 0x000604EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585382, XrefRangeEnd = 585383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x00062338 File Offset: 0x00060538
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 585396, RefRangeEnd = 585398, XrefRangeStart = 585383, XrefRangeEnd = 585396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2(Il2CppStructArray<byte> rawData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0006239C File Offset: 0x0006059C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585399, RefRangeEnd = 585400, XrefRangeStart = 585398, XrefRangeEnd = 585399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2(Il2CppStructArray<byte> rawData, string password)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00062418 File Offset: 0x00060618
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 585401, RefRangeEnd = 585404, XrefRangeStart = 585400, XrefRangeEnd = 585401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2(X509Certificate2Impl impl)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(impl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr__ctor_Internal_Void_X509Certificate2Impl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x0006247C File Offset: 0x0006067C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585405, RefRangeEnd = 585406, XrefRangeStart = 585404, XrefRangeEnd = 585405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2(X509Certificate certificate)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x000624E0 File Offset: 0x000606E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585406, XrefRangeEnd = 585413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x00062560 File Offset: 0x00060760
		public unsafe X509ExtensionCollection Extensions
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 585443, RefRangeEnd = 585454, XrefRangeStart = 585413, XrefRangeEnd = 585443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509ExtensionCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x000625B8 File Offset: 0x000607B8
		public unsafe bool HasPrivateKey
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585457, RefRangeEnd = 585458, XrefRangeStart = 585454, XrefRangeEnd = 585457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_HasPrivateKey_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x00062608 File Offset: 0x00060808
		public unsafe AsymmetricAlgorithm PrivateKey
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 585470, RefRangeEnd = 585472, XrefRangeStart = 585458, XrefRangeEnd = 585470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_PrivateKey_Public_get_AsymmetricAlgorithm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithm>(intPtr3) : null;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x00062660 File Offset: 0x00060860
		public unsafe X500DistinguishedName IssuerName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 585477, RefRangeEnd = 585480, XrefRangeStart = 585472, XrefRangeEnd = 585477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_IssuerName_Public_get_X500DistinguishedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr3) : null;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x000626B8 File Offset: 0x000608B8
		public unsafe DateTime NotAfter
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 585481, RefRangeEnd = 585484, XrefRangeStart = 585480, XrefRangeEnd = 585481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_NotAfter_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x00062708 File Offset: 0x00060908
		public unsafe DateTime NotBefore
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 585485, RefRangeEnd = 585488, XrefRangeStart = 585484, XrefRangeEnd = 585485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_NotBefore_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x00062758 File Offset: 0x00060958
		public unsafe PublicKey PublicKey
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 585511, RefRangeEnd = 585519, XrefRangeStart = 585488, XrefRangeEnd = 585511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_PublicKey_Public_get_PublicKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PublicKey>(intPtr3) : null;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x000627B0 File Offset: 0x000609B0
		public unsafe Il2CppStructArray<byte> RawData
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585526, RefRangeEnd = 585527, XrefRangeStart = 585519, XrefRangeEnd = 585526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_RawData_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x00062808 File Offset: 0x00060A08
		public unsafe string SerialNumber
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585527, RefRangeEnd = 585528, XrefRangeStart = 585527, XrefRangeEnd = 585527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_SerialNumber_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x00062854 File Offset: 0x00060A54
		public unsafe Oid SignatureAlgorithm
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 585543, RefRangeEnd = 585545, XrefRangeStart = 585528, XrefRangeEnd = 585543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_SignatureAlgorithm_Public_get_Oid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Oid>(intPtr3) : null;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x000628AC File Offset: 0x00060AAC
		public unsafe X500DistinguishedName SubjectName
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 585550, RefRangeEnd = 585554, XrefRangeStart = 585545, XrefRangeEnd = 585550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_SubjectName_Public_get_X500DistinguishedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr3) : null;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x00062904 File Offset: 0x00060B04
		public unsafe string Thumbprint
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585555, RefRangeEnd = 585556, XrefRangeStart = 585554, XrefRangeEnd = 585555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_Thumbprint_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x00062950 File Offset: 0x00060B50
		public unsafe int Version
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 585560, RefRangeEnd = 585563, XrefRangeStart = 585556, XrefRangeEnd = 585560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_Version_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x000629A0 File Offset: 0x00060BA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585574, RefRangeEnd = 585575, XrefRangeStart = 585563, XrefRangeEnd = 585574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509ContentType GetCertContentType(Il2CppStructArray<byte> rawData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_GetCertContentType_Public_Static_X509ContentType_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x000629F8 File Offset: 0x00060BF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585577, RefRangeEnd = 585578, XrefRangeStart = 585575, XrefRangeEnd = 585577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_GetNameInfo_Public_String_X509NameType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00062A68 File Offset: 0x00060C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585578, XrefRangeEnd = 585579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00062AC0 File Offset: 0x00060CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585579, XrefRangeEnd = 585803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(bool verbose)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref verbose;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2.NativeMethodInfoPtr_ToString_Public_Virtual_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00062B28 File Offset: 0x00060D28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585805, RefRangeEnd = 585806, XrefRangeStart = 585803, XrefRangeEnd = 585805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Verify()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_Verify_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00062B78 File Offset: 0x00060D78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585822, RefRangeEnd = 585823, XrefRangeStart = 585806, XrefRangeEnd = 585822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509Extension CreateCustomExtensionIfAny(Oid oid)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_CreateCustomExtensionIfAny_Private_Static_X509Extension_Oid_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Extension>(intPtr3) : null;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x00062BD8 File Offset: 0x00060DD8
		public new unsafe X509Certificate2Impl Impl
		{
			[CallerCount(25)]
			[CachedScanResults(RefRangeStart = 585828, RefRangeEnd = 585853, XrefRangeStart = 585823, XrefRangeEnd = 585828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2.NativeMethodInfoPtr_get_Impl_Internal_get_X509Certificate2Impl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Impl>(intPtr3) : null;
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00062C30 File Offset: 0x00060E30
		// Note: this type is marked as 'beforefieldinit'.
		static X509Certificate2()
		{
			Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509Certificate2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr);
			X509Certificate2.NativeFieldInfoPtr_lazyRawData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazyRawData");
			X509Certificate2.NativeFieldInfoPtr_lazySignatureAlgorithm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazySignatureAlgorithm");
			X509Certificate2.NativeFieldInfoPtr_lazyVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazyVersion");
			X509Certificate2.NativeFieldInfoPtr_lazySubjectName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazySubjectName");
			X509Certificate2.NativeFieldInfoPtr_lazyIssuerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazyIssuerName");
			X509Certificate2.NativeFieldInfoPtr_lazyPublicKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazyPublicKey");
			X509Certificate2.NativeFieldInfoPtr_lazyPrivateKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazyPrivateKey");
			X509Certificate2.NativeFieldInfoPtr_lazyExtensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, "lazyExtensions");
			X509Certificate2.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665735);
			X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665736);
			X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665737);
			X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665738);
			X509Certificate2.NativeMethodInfoPtr__ctor_Internal_Void_X509Certificate2Impl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665739);
			X509Certificate2.NativeMethodInfoPtr__ctor_Public_Void_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665740);
			X509Certificate2.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665741);
			X509Certificate2.NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665742);
			X509Certificate2.NativeMethodInfoPtr_get_HasPrivateKey_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665743);
			X509Certificate2.NativeMethodInfoPtr_get_PrivateKey_Public_get_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665744);
			X509Certificate2.NativeMethodInfoPtr_get_IssuerName_Public_get_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665745);
			X509Certificate2.NativeMethodInfoPtr_get_NotAfter_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665746);
			X509Certificate2.NativeMethodInfoPtr_get_NotBefore_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665747);
			X509Certificate2.NativeMethodInfoPtr_get_PublicKey_Public_get_PublicKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665748);
			X509Certificate2.NativeMethodInfoPtr_get_RawData_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665749);
			X509Certificate2.NativeMethodInfoPtr_get_SerialNumber_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665750);
			X509Certificate2.NativeMethodInfoPtr_get_SignatureAlgorithm_Public_get_Oid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665751);
			X509Certificate2.NativeMethodInfoPtr_get_SubjectName_Public_get_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665752);
			X509Certificate2.NativeMethodInfoPtr_get_Thumbprint_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665753);
			X509Certificate2.NativeMethodInfoPtr_get_Version_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665754);
			X509Certificate2.NativeMethodInfoPtr_GetCertContentType_Public_Static_X509ContentType_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665755);
			X509Certificate2.NativeMethodInfoPtr_GetNameInfo_Public_String_X509NameType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665756);
			X509Certificate2.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665757);
			X509Certificate2.NativeMethodInfoPtr_ToString_Public_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665758);
			X509Certificate2.NativeMethodInfoPtr_Verify_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665759);
			X509Certificate2.NativeMethodInfoPtr_CreateCustomExtensionIfAny_Private_Static_X509Extension_Oid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665760);
			X509Certificate2.NativeMethodInfoPtr_get_Impl_Internal_get_X509Certificate2Impl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2>.NativeClassPtr, 100665761);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00062F1C File Offset: 0x0006111C
		public X509Certificate2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x00062F28 File Offset: 0x00061128
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x00062F5C File Offset: 0x0006115C
		public unsafe Il2CppStructArray<byte> lazyRawData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyRawData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyRawData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x00062F84 File Offset: 0x00061184
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x00062FB8 File Offset: 0x000611B8
		public unsafe Oid lazySignatureAlgorithm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazySignatureAlgorithm);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Oid>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazySignatureAlgorithm), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x00062FE0 File Offset: 0x000611E0
		// (set) Token: 0x06001320 RID: 4896 RVA: 0x00063008 File Offset: 0x00061208
		public unsafe int lazyVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyVersion)) = value;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x0006302C File Offset: 0x0006122C
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x00063060 File Offset: 0x00061260
		public unsafe X500DistinguishedName lazySubjectName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazySubjectName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazySubjectName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x00063088 File Offset: 0x00061288
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x000630BC File Offset: 0x000612BC
		public unsafe X500DistinguishedName lazyIssuerName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyIssuerName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyIssuerName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x000630E4 File Offset: 0x000612E4
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x00063118 File Offset: 0x00061318
		public new unsafe PublicKey lazyPublicKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyPublicKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PublicKey>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyPublicKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x00063140 File Offset: 0x00061340
		// (set) Token: 0x06001328 RID: 4904 RVA: 0x00063174 File Offset: 0x00061374
		public unsafe AsymmetricAlgorithm lazyPrivateKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyPrivateKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithm>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyPrivateKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x0006319C File Offset: 0x0006139C
		// (set) Token: 0x0600132A RID: 4906 RVA: 0x000631D0 File Offset: 0x000613D0
		public unsafe X509ExtensionCollection lazyExtensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyExtensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509ExtensionCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Certificate2.NativeFieldInfoPtr_lazyExtensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F94 RID: 3988
		private static readonly IntPtr NativeFieldInfoPtr_lazyRawData;

		// Token: 0x04000F95 RID: 3989
		private static readonly IntPtr NativeFieldInfoPtr_lazySignatureAlgorithm;

		// Token: 0x04000F96 RID: 3990
		private static readonly IntPtr NativeFieldInfoPtr_lazyVersion;

		// Token: 0x04000F97 RID: 3991
		private static readonly IntPtr NativeFieldInfoPtr_lazySubjectName;

		// Token: 0x04000F98 RID: 3992
		private static readonly IntPtr NativeFieldInfoPtr_lazyIssuerName;

		// Token: 0x04000F99 RID: 3993
		private static readonly IntPtr NativeFieldInfoPtr_lazyPublicKey;

		// Token: 0x04000F9A RID: 3994
		private static readonly IntPtr NativeFieldInfoPtr_lazyPrivateKey;

		// Token: 0x04000F9B RID: 3995
		private static readonly IntPtr NativeFieldInfoPtr_lazyExtensions;

		// Token: 0x04000F9C RID: 3996
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

		// Token: 0x04000F9D RID: 3997
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000F9E RID: 3998
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F9F RID: 3999
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04000FA0 RID: 4000
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_X509Certificate2Impl_0;

		// Token: 0x04000FA1 RID: 4001
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_X509Certificate_0;

		// Token: 0x04000FA2 RID: 4002
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04000FA3 RID: 4003
		private static readonly IntPtr NativeMethodInfoPtr_get_Extensions_Public_get_X509ExtensionCollection_0;

		// Token: 0x04000FA4 RID: 4004
		private static readonly IntPtr NativeMethodInfoPtr_get_HasPrivateKey_Public_get_Boolean_0;

		// Token: 0x04000FA5 RID: 4005
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateKey_Public_get_AsymmetricAlgorithm_0;

		// Token: 0x04000FA6 RID: 4006
		private static readonly IntPtr NativeMethodInfoPtr_get_IssuerName_Public_get_X500DistinguishedName_0;

		// Token: 0x04000FA7 RID: 4007
		private static readonly IntPtr NativeMethodInfoPtr_get_NotAfter_Public_get_DateTime_0;

		// Token: 0x04000FA8 RID: 4008
		private static readonly IntPtr NativeMethodInfoPtr_get_NotBefore_Public_get_DateTime_0;

		// Token: 0x04000FA9 RID: 4009
		private static readonly IntPtr NativeMethodInfoPtr_get_PublicKey_Public_get_PublicKey_0;

		// Token: 0x04000FAA RID: 4010
		private static readonly IntPtr NativeMethodInfoPtr_get_RawData_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FAB RID: 4011
		private static readonly IntPtr NativeMethodInfoPtr_get_SerialNumber_Public_get_String_0;

		// Token: 0x04000FAC RID: 4012
		private static readonly IntPtr NativeMethodInfoPtr_get_SignatureAlgorithm_Public_get_Oid_0;

		// Token: 0x04000FAD RID: 4013
		private static readonly IntPtr NativeMethodInfoPtr_get_SubjectName_Public_get_X500DistinguishedName_0;

		// Token: 0x04000FAE RID: 4014
		private static readonly IntPtr NativeMethodInfoPtr_get_Thumbprint_Public_get_String_0;

		// Token: 0x04000FAF RID: 4015
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_get_Int32_0;

		// Token: 0x04000FB0 RID: 4016
		private static readonly IntPtr NativeMethodInfoPtr_GetCertContentType_Public_Static_X509ContentType_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FB1 RID: 4017
		private static readonly IntPtr NativeMethodInfoPtr_GetNameInfo_Public_String_X509NameType_Boolean_0;

		// Token: 0x04000FB2 RID: 4018
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000FB3 RID: 4019
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_Boolean_0;

		// Token: 0x04000FB4 RID: 4020
		private static readonly IntPtr NativeMethodInfoPtr_Verify_Public_Boolean_0;

		// Token: 0x04000FB5 RID: 4021
		private static readonly IntPtr NativeMethodInfoPtr_CreateCustomExtensionIfAny_Private_Static_X509Extension_Oid_0;

		// Token: 0x04000FB6 RID: 4022
		private static readonly IntPtr NativeMethodInfoPtr_get_Impl_Internal_get_X509Certificate2Impl_0;
	}
}
