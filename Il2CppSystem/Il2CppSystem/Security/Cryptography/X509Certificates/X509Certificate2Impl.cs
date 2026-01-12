using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000152 RID: 338
	public class X509Certificate2Impl : X509CertificateImpl
	{
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x000639E0 File Offset: 0x00061BE0
		public unsafe virtual IEnumerable<X509Extension> Extensions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_get_Extensions_Public_Abstract_Virtual_New_get_IEnumerable_1_X509Extension_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<X509Extension>>(intPtr3) : null;
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x00063A44 File Offset: 0x00061C44
		public unsafe virtual X500DistinguishedName IssuerName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_get_IssuerName_Public_Abstract_Virtual_New_get_X500DistinguishedName_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr3) : null;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x00063AA8 File Offset: 0x00061CA8
		// (set) Token: 0x06001345 RID: 4933 RVA: 0x00063B0C File Offset: 0x00061D0C
		public unsafe virtual AsymmetricAlgorithm PrivateKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_get_PrivateKey_Public_Abstract_Virtual_New_get_AsymmetricAlgorithm_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithm>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_set_PrivateKey_Public_Abstract_Virtual_New_set_Void_AsymmetricAlgorithm_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x00063B70 File Offset: 0x00061D70
		public unsafe virtual string SignatureAlgorithm
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_get_SignatureAlgorithm_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x00063BC8 File Offset: 0x00061DC8
		public unsafe virtual X500DistinguishedName SubjectName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_get_SubjectName_Public_Abstract_Virtual_New_get_X500DistinguishedName_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr3) : null;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x00063C2C File Offset: 0x00061E2C
		public unsafe virtual int Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_get_Version_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x00063C88 File Offset: 0x00061E88
		public unsafe virtual X509CertificateImplCollection IntermediateCertificates
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_get_IntermediateCertificates_Internal_Abstract_Virtual_New_get_X509CertificateImplCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImplCollection>(intPtr3) : null;
			}
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00063CEC File Offset: 0x00061EEC
		[CallerCount(0)]
		public unsafe virtual string GetNameInfo(X509NameType nameType, bool forIssuer)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_GetNameInfo_Public_Abstract_Virtual_New_String_X509NameType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00063D68 File Offset: 0x00061F68
		[CallerCount(0)]
		public unsafe virtual bool Verify(X509Certificate2 thisCertificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisCertificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_Verify_Public_Abstract_Virtual_New_Boolean_X509Certificate2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00063DDC File Offset: 0x00061FDC
		[CallerCount(0)]
		public unsafe virtual void AppendPrivateKeyInfo(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509Certificate2Impl.NativeMethodInfoPtr_AppendPrivateKeyInfo_Public_Abstract_Virtual_New_Void_StringBuilder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00063E40 File Offset: 0x00062040
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2Impl()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Impl.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00063E8C File Offset: 0x0006208C
		// Note: this type is marked as 'beforefieldinit'.
		static X509Certificate2Impl()
		{
			Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509Certificate2Impl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr);
			X509Certificate2Impl.NativeMethodInfoPtr_get_Extensions_Public_Abstract_Virtual_New_get_IEnumerable_1_X509Extension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665778);
			X509Certificate2Impl.NativeMethodInfoPtr_get_IssuerName_Public_Abstract_Virtual_New_get_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665779);
			X509Certificate2Impl.NativeMethodInfoPtr_get_PrivateKey_Public_Abstract_Virtual_New_get_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665780);
			X509Certificate2Impl.NativeMethodInfoPtr_set_PrivateKey_Public_Abstract_Virtual_New_set_Void_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665781);
			X509Certificate2Impl.NativeMethodInfoPtr_get_SignatureAlgorithm_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665782);
			X509Certificate2Impl.NativeMethodInfoPtr_get_SubjectName_Public_Abstract_Virtual_New_get_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665783);
			X509Certificate2Impl.NativeMethodInfoPtr_get_Version_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665784);
			X509Certificate2Impl.NativeMethodInfoPtr_get_IntermediateCertificates_Internal_Abstract_Virtual_New_get_X509CertificateImplCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665785);
			X509Certificate2Impl.NativeMethodInfoPtr_GetNameInfo_Public_Abstract_Virtual_New_String_X509NameType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665786);
			X509Certificate2Impl.NativeMethodInfoPtr_Verify_Public_Abstract_Virtual_New_Boolean_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665787);
			X509Certificate2Impl.NativeMethodInfoPtr_AppendPrivateKeyInfo_Public_Abstract_Virtual_New_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665788);
			X509Certificate2Impl.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Impl>.NativeClassPtr, 100665789);
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x00063FAC File Offset: 0x000621AC
		public X509Certificate2Impl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000FC8 RID: 4040
		private static readonly IntPtr NativeMethodInfoPtr_get_Extensions_Public_Abstract_Virtual_New_get_IEnumerable_1_X509Extension_0;

		// Token: 0x04000FC9 RID: 4041
		private static readonly IntPtr NativeMethodInfoPtr_get_IssuerName_Public_Abstract_Virtual_New_get_X500DistinguishedName_0;

		// Token: 0x04000FCA RID: 4042
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateKey_Public_Abstract_Virtual_New_get_AsymmetricAlgorithm_0;

		// Token: 0x04000FCB RID: 4043
		private static readonly IntPtr NativeMethodInfoPtr_set_PrivateKey_Public_Abstract_Virtual_New_set_Void_AsymmetricAlgorithm_0;

		// Token: 0x04000FCC RID: 4044
		private static readonly IntPtr NativeMethodInfoPtr_get_SignatureAlgorithm_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000FCD RID: 4045
		private static readonly IntPtr NativeMethodInfoPtr_get_SubjectName_Public_Abstract_Virtual_New_get_X500DistinguishedName_0;

		// Token: 0x04000FCE RID: 4046
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000FCF RID: 4047
		private static readonly IntPtr NativeMethodInfoPtr_get_IntermediateCertificates_Internal_Abstract_Virtual_New_get_X509CertificateImplCollection_0;

		// Token: 0x04000FD0 RID: 4048
		private static readonly IntPtr NativeMethodInfoPtr_GetNameInfo_Public_Abstract_Virtual_New_String_X509NameType_Boolean_0;

		// Token: 0x04000FD1 RID: 4049
		private static readonly IntPtr NativeMethodInfoPtr_Verify_Public_Abstract_Virtual_New_Boolean_X509Certificate2_0;

		// Token: 0x04000FD2 RID: 4050
		private static readonly IntPtr NativeMethodInfoPtr_AppendPrivateKeyInfo_Public_Abstract_Virtual_New_Void_StringBuilder_0;

		// Token: 0x04000FD3 RID: 4051
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
