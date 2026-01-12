using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Cryptography.X509Certificates;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Net
{
	// Token: 0x020001E0 RID: 480
	public class ServerCertValidationCallback : Object
	{
		// Token: 0x06001B83 RID: 7043 RVA: 0x0008CB30 File Offset: 0x0008AD30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595868, RefRangeEnd = 595870, XrefRangeStart = 595861, XrefRangeEnd = 595868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServerCertValidationCallback(RemoteCertificateValidationCallback validationCallback)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(validationCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerCertValidationCallback.NativeMethodInfoPtr__ctor_Internal_Void_RemoteCertificateValidationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x0008CB94 File Offset: 0x0008AD94
		public unsafe RemoteCertificateValidationCallback ValidationCallback
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerCertValidationCallback.NativeMethodInfoPtr_get_ValidationCallback_Internal_get_RemoteCertificateValidationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RemoteCertificateValidationCallback>(intPtr3) : null;
			}
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x0008CBEC File Offset: 0x0008ADEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595870, XrefRangeEnd = 595872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Callback(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerCertValidationCallback.NativeMethodInfoPtr_Callback_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x0008CC48 File Offset: 0x0008AE48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 595890, RefRangeEnd = 595891, XrefRangeStart = 595872, XrefRangeEnd = 595890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Invoke(Object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certificate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sslPolicyErrors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerCertValidationCallback.NativeMethodInfoPtr_Invoke_Internal_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x0008CCF4 File Offset: 0x0008AEF4
		// Note: this type is marked as 'beforefieldinit'.
		static ServerCertValidationCallback()
		{
			Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ServerCertValidationCallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr);
			ServerCertValidationCallback.NativeFieldInfoPtr_m_ValidationCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr, "m_ValidationCallback");
			ServerCertValidationCallback.NativeFieldInfoPtr_m_Context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr, "m_Context");
			ServerCertValidationCallback.NativeMethodInfoPtr__ctor_Internal_Void_RemoteCertificateValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr, 100666810);
			ServerCertValidationCallback.NativeMethodInfoPtr_get_ValidationCallback_Internal_get_RemoteCertificateValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr, 100666811);
			ServerCertValidationCallback.NativeMethodInfoPtr_Callback_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr, 100666812);
			ServerCertValidationCallback.NativeMethodInfoPtr_Invoke_Internal_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr, 100666813);
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x0000257C File Offset: 0x0000077C
		public ServerCertValidationCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x0008CD9C File Offset: 0x0008AF9C
		// (set) Token: 0x06001B8A RID: 7050 RVA: 0x0008CDD0 File Offset: 0x0008AFD0
		public unsafe RemoteCertificateValidationCallback m_ValidationCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.NativeFieldInfoPtr_m_ValidationCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RemoteCertificateValidationCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.NativeFieldInfoPtr_m_ValidationCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x0008CDF8 File Offset: 0x0008AFF8
		// (set) Token: 0x06001B8C RID: 7052 RVA: 0x0008CE2C File Offset: 0x0008B02C
		public unsafe ExecutionContext m_Context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.NativeFieldInfoPtr_m_Context);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.NativeFieldInfoPtr_m_Context), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001690 RID: 5776
		private static readonly IntPtr NativeFieldInfoPtr_m_ValidationCallback;

		// Token: 0x04001691 RID: 5777
		private static readonly IntPtr NativeFieldInfoPtr_m_Context;

		// Token: 0x04001692 RID: 5778
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RemoteCertificateValidationCallback_0;

		// Token: 0x04001693 RID: 5779
		private static readonly IntPtr NativeMethodInfoPtr_get_ValidationCallback_Internal_get_RemoteCertificateValidationCallback_0;

		// Token: 0x04001694 RID: 5780
		private static readonly IntPtr NativeMethodInfoPtr_Callback_Internal_Void_Object_0;

		// Token: 0x04001695 RID: 5781
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0;

		// Token: 0x020001E1 RID: 481
		public class CallbackContext : Object
		{
			// Token: 0x06001B8D RID: 7053 RVA: 0x0008CE54 File Offset: 0x0008B054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595857, XrefRangeEnd = 595861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CallbackContext(Object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sslPolicyErrors;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerCertValidationCallback.CallbackContext.NativeMethodInfoPtr__ctor_Internal_Void_Object_X509Certificate_X509Chain_SslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B8E RID: 7054 RVA: 0x0008CEFC File Offset: 0x0008B0FC
			// Note: this type is marked as 'beforefieldinit'.
			static CallbackContext()
			{
				Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ServerCertValidationCallback>.NativeClassPtr, "CallbackContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr);
				ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_request = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr, "request");
				ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_certificate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr, "certificate");
				ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_chain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr, "chain");
				ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_sslPolicyErrors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr, "sslPolicyErrors");
				ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr, "result");
				ServerCertValidationCallback.CallbackContext.NativeMethodInfoPtr__ctor_Internal_Void_Object_X509Certificate_X509Chain_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerCertValidationCallback.CallbackContext>.NativeClassPtr, 100666814);
			}

			// Token: 0x06001B8F RID: 7055 RVA: 0x0000257C File Offset: 0x0000077C
			public CallbackContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000856 RID: 2134
			// (get) Token: 0x06001B90 RID: 7056 RVA: 0x0008CFA0 File Offset: 0x0008B1A0
			// (set) Token: 0x06001B91 RID: 7057 RVA: 0x0008CFD4 File Offset: 0x0008B1D4
			public unsafe Object request
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_request);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_request), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000857 RID: 2135
			// (get) Token: 0x06001B92 RID: 7058 RVA: 0x0008CFFC File Offset: 0x0008B1FC
			// (set) Token: 0x06001B93 RID: 7059 RVA: 0x0008D030 File Offset: 0x0008B230
			public unsafe X509Certificate certificate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_certificate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_certificate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000858 RID: 2136
			// (get) Token: 0x06001B94 RID: 7060 RVA: 0x0008D058 File Offset: 0x0008B258
			// (set) Token: 0x06001B95 RID: 7061 RVA: 0x0008D08C File Offset: 0x0008B28C
			public unsafe X509Chain chain
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_chain);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Chain>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_chain), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000859 RID: 2137
			// (get) Token: 0x06001B96 RID: 7062 RVA: 0x0008D0B4 File Offset: 0x0008B2B4
			// (set) Token: 0x06001B97 RID: 7063 RVA: 0x0008D0DC File Offset: 0x0008B2DC
			public unsafe SslPolicyErrors sslPolicyErrors
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_sslPolicyErrors);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_sslPolicyErrors)) = value;
				}
			}

			// Token: 0x1700085A RID: 2138
			// (get) Token: 0x06001B98 RID: 7064 RVA: 0x0008D100 File Offset: 0x0008B300
			// (set) Token: 0x06001B99 RID: 7065 RVA: 0x0008D128 File Offset: 0x0008B328
			public unsafe bool result
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_result);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerCertValidationCallback.CallbackContext.NativeFieldInfoPtr_result)) = value;
				}
			}

			// Token: 0x04001696 RID: 5782
			private static readonly IntPtr NativeFieldInfoPtr_request;

			// Token: 0x04001697 RID: 5783
			private static readonly IntPtr NativeFieldInfoPtr_certificate;

			// Token: 0x04001698 RID: 5784
			private static readonly IntPtr NativeFieldInfoPtr_chain;

			// Token: 0x04001699 RID: 5785
			private static readonly IntPtr NativeFieldInfoPtr_sslPolicyErrors;

			// Token: 0x0400169A RID: 5786
			private static readonly IntPtr NativeFieldInfoPtr_result;

			// Token: 0x0400169B RID: 5787
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_X509Certificate_X509Chain_SslPolicyErrors_0;
		}
	}
}
