using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMono.Security.Interface;
using Il2CppSystem;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Authentication;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Unity
{
	// Token: 0x0200003F RID: 63
	public static class UnityTlsConversions : Object
	{
		// Token: 0x06000179 RID: 377 RVA: 0x00008E5C File Offset: 0x0000705C
		[CallerCount(0)]
		public unsafe static UnityTls.unitytls_protocol GetMinProtocol(SslProtocols protocols)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref protocols;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTlsConversions.NativeMethodInfoPtr_GetMinProtocol_Public_Static_unitytls_protocol_SslProtocols_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00008EB0 File Offset: 0x000070B0
		[CallerCount(0)]
		public unsafe static UnityTls.unitytls_protocol GetMaxProtocol(SslProtocols protocols)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref protocols;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTlsConversions.NativeMethodInfoPtr_GetMaxProtocol_Public_Static_unitytls_protocol_SslProtocols_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00008F04 File Offset: 0x00007104
		[CallerCount(0)]
		public unsafe static TlsProtocols ConvertProtocolVersion(UnityTls.unitytls_protocol protocol)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref protocol;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTlsConversions.NativeMethodInfoPtr_ConvertProtocolVersion_Public_Static_TlsProtocols_unitytls_protocol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00008F58 File Offset: 0x00007158
		[CallerCount(0)]
		public unsafe static AlertDescription VerifyResultToAlertDescription(UnityTls.unitytls_x509verify_result verifyResult, AlertDescription defaultAlert = AlertDescription.InternalError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref verifyResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultAlert;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTlsConversions.NativeMethodInfoPtr_VerifyResultToAlertDescription_Public_Static_AlertDescription_unitytls_x509verify_result_AlertDescription_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008FC0 File Offset: 0x000071C0
		[CallerCount(0)]
		public unsafe static SslPolicyErrors VerifyResultToPolicyErrror(UnityTls.unitytls_x509verify_result verifyResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref verifyResult;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTlsConversions.NativeMethodInfoPtr_VerifyResultToPolicyErrror_Public_Static_SslPolicyErrors_unitytls_x509verify_result_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00009014 File Offset: 0x00007214
		[CallerCount(0)]
		public unsafe static X509ChainStatusFlags VerifyResultToChainStatus(UnityTls.unitytls_x509verify_result verifyResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref verifyResult;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTlsConversions.NativeMethodInfoPtr_VerifyResultToChainStatus_Public_Static_X509ChainStatusFlags_unitytls_x509verify_result_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00009068 File Offset: 0x00007268
		// Note: this type is marked as 'beforefieldinit'.
		static UnityTlsConversions()
		{
			Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Unity", "UnityTlsConversions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr);
			UnityTlsConversions.NativeMethodInfoPtr_GetMinProtocol_Public_Static_unitytls_protocol_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr, 100663434);
			UnityTlsConversions.NativeMethodInfoPtr_GetMaxProtocol_Public_Static_unitytls_protocol_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr, 100663435);
			UnityTlsConversions.NativeMethodInfoPtr_ConvertProtocolVersion_Public_Static_TlsProtocols_unitytls_protocol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr, 100663436);
			UnityTlsConversions.NativeMethodInfoPtr_VerifyResultToAlertDescription_Public_Static_AlertDescription_unitytls_x509verify_result_AlertDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr, 100663437);
			UnityTlsConversions.NativeMethodInfoPtr_VerifyResultToPolicyErrror_Public_Static_SslPolicyErrors_unitytls_x509verify_result_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr, 100663438);
			UnityTlsConversions.NativeMethodInfoPtr_VerifyResultToChainStatus_Public_Static_X509ChainStatusFlags_unitytls_x509verify_result_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTlsConversions>.NativeClassPtr, 100663439);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000257C File Offset: 0x0000077C
		public UnityTlsConversions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_GetMinProtocol_Public_Static_unitytls_protocol_SslProtocols_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxProtocol_Public_Static_unitytls_protocol_SslProtocols_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_ConvertProtocolVersion_Public_Static_TlsProtocols_unitytls_protocol_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_VerifyResultToAlertDescription_Public_Static_AlertDescription_unitytls_x509verify_result_AlertDescription_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_VerifyResultToPolicyErrror_Public_Static_SslPolicyErrors_unitytls_x509verify_result_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_VerifyResultToChainStatus_Public_Static_X509ChainStatusFlags_unitytls_x509verify_result_0;
	}
}
