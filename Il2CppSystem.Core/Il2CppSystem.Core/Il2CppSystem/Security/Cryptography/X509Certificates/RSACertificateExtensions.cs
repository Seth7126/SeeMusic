using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200001C RID: 28
	public static class RSACertificateExtensions : Object
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x0000ACEC File Offset: 0x00008EEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 848078, RefRangeEnd = 848079, XrefRangeStart = 848075, XrefRangeEnd = 848078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique GetRSAPublicKey(this X509Certificate2 certificate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSACertificateExtensions.NativeMethodInfoPtr_GetRSAPublicKey_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_X509Certificate2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>(intPtr3) : null;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000AD4A File Offset: 0x00008F4A
		// Note: this type is marked as 'beforefieldinit'.
		static RSACertificateExtensions()
		{
			Il2CppClassPointerStore<RSACertificateExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Security.Cryptography.X509Certificates", "RSACertificateExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSACertificateExtensions>.NativeClassPtr);
			RSACertificateExtensions.NativeMethodInfoPtr_GetRSAPublicKey_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSACertificateExtensions>.NativeClassPtr, 100663394);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002075 File Offset: 0x00000275
		public RSACertificateExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_GetRSAPublicKey_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_X509Certificate2_0;
	}
}
