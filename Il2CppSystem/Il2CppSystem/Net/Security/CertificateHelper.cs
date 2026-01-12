using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net.Security
{
	// Token: 0x02000273 RID: 627
	public static class CertificateHelper : Object
	{
		// Token: 0x060025E0 RID: 9696 RVA: 0x000BC9E0 File Offset: 0x000BABE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605718, RefRangeEnd = 605719, XrefRangeStart = 605705, XrefRangeEnd = 605718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509Certificate2 GetEligibleClientCertificate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateHelper.NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr3) : null;
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x000BCA28 File Offset: 0x000BAC28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605726, RefRangeEnd = 605727, XrefRangeStart = 605719, XrefRangeEnd = 605726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509Certificate2 GetEligibleClientCertificate(X509CertificateCollection candidateCerts)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(candidateCerts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateHelper.NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_X509CertificateCollection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr3) : null;
			}
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x000BCA88 File Offset: 0x000BAC88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 605748, RefRangeEnd = 605750, XrefRangeStart = 605727, XrefRangeEnd = 605748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509Certificate2 GetEligibleClientCertificate(X509Certificate2Collection candidateCerts)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(candidateCerts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateHelper.NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_X509Certificate2Collection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr3) : null;
			}
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x000BCAE8 File Offset: 0x000BACE8
		// Note: this type is marked as 'beforefieldinit'.
		static CertificateHelper()
		{
			Il2CppClassPointerStore<CertificateHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Security", "CertificateHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CertificateHelper>.NativeClassPtr);
			CertificateHelper.NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateHelper>.NativeClassPtr, 100667778);
			CertificateHelper.NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateHelper>.NativeClassPtr, 100667779);
			CertificateHelper.NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateHelper>.NativeClassPtr, 100667780);
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x0000257C File Offset: 0x0000077C
		public CertificateHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E3C RID: 7740
		private static readonly IntPtr NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_0;

		// Token: 0x04001E3D RID: 7741
		private static readonly IntPtr NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_X509CertificateCollection_0;

		// Token: 0x04001E3E RID: 7742
		private static readonly IntPtr NativeMethodInfoPtr_GetEligibleClientCertificate_Internal_Static_X509Certificate2_X509Certificate2Collection_0;
	}
}
