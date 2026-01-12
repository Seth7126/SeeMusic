using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Cryptography.X509Certificates;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x02000002 RID: 2
	public class HttpClientHandler : HttpMessageHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1127016, RefRangeEnd = 1127018, XrefRangeStart = 1126987, XrefRangeEnd = 1127016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMonoHttpClientHandler CreateDefaultHandler()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr_CreateDefaultHandler_Private_Static_IMonoHttpClientHandler_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMonoHttpClientHandler>(intPtr3) : null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002098 File Offset: 0x00000298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127018, XrefRangeEnd = 1127022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpClientHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020E4 File Offset: 0x000002E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127022, XrefRangeEnd = 1127025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpClientHandler(IMonoHttpClientHandler handler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr__ctor_Internal_Void_IMonoHttpClientHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002148 File Offset: 0x00000348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127025, XrefRangeEnd = 1127028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpClientHandler.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021A8 File Offset: 0x000003A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1127035, RefRangeEnd = 1127037, XrefRangeStart = 1127028, XrefRangeEnd = 1127035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowForModifiedManagedSslOptionsIfStarted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr_ThrowForModifiedManagedSslOptionsIfStarted_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021EC File Offset: 0x000003EC
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000223C File Offset: 0x0000043C
		public unsafe ClientCertificateOption ClientCertificateOptions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr_get_ClientCertificateOptions_Public_get_ClientCertificateOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1127074, RefRangeEnd = 1127077, XrefRangeStart = 1127037, XrefRangeEnd = 1127074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr_set_ClientCertificateOptions_Public_set_Void_ClientCertificateOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002290 File Offset: 0x00000490
		public unsafe X509CertificateCollection ClientCertificates
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127077, XrefRangeEnd = 1127087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022E8 File Offset: 0x000004E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127087, XrefRangeEnd = 1127092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetWebRequestTimeout(TimeSpan timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr_SetWebRequestTimeout_Internal_Void_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000233C File Offset: 0x0000053C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127092, XrefRangeEnd = 1127097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpClientHandler.NativeMethodInfoPtr_SendAsync_FamOrAssem_Virtual_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023D4 File Offset: 0x000005D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127097, XrefRangeEnd = 1127119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate _set_ClientCertificateOptions_b__23_0(Object sender, string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, Il2CppStringArray acceptableIssuers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetHost);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localCertificates);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteCertificate);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceptableIssuers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.NativeMethodInfoPtr__set_ClientCertificateOptions_b__23_0_Private_X509Certificate_Object_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000024A4 File Offset: 0x000006A4
		// Note: this type is marked as 'beforefieldinit'.
		static HttpClientHandler()
		{
			Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "HttpClientHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr);
			HttpClientHandler.NativeFieldInfoPtr__delegatingHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, "_delegatingHandler");
			HttpClientHandler.NativeFieldInfoPtr__clientCertificateOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, "_clientCertificateOptions");
			HttpClientHandler.NativeMethodInfoPtr_CreateDefaultHandler_Private_Static_IMonoHttpClientHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663297);
			HttpClientHandler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663298);
			HttpClientHandler.NativeMethodInfoPtr__ctor_Internal_Void_IMonoHttpClientHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663299);
			HttpClientHandler.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663300);
			HttpClientHandler.NativeMethodInfoPtr_ThrowForModifiedManagedSslOptionsIfStarted_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663301);
			HttpClientHandler.NativeMethodInfoPtr_get_ClientCertificateOptions_Public_get_ClientCertificateOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663302);
			HttpClientHandler.NativeMethodInfoPtr_set_ClientCertificateOptions_Public_set_Void_ClientCertificateOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663303);
			HttpClientHandler.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663304);
			HttpClientHandler.NativeMethodInfoPtr_SetWebRequestTimeout_Internal_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663305);
			HttpClientHandler.NativeMethodInfoPtr_SendAsync_FamOrAssem_Virtual_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663306);
			HttpClientHandler.NativeMethodInfoPtr__set_ClientCertificateOptions_b__23_0_Private_X509Certificate_Object_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, 100663307);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000025D8 File Offset: 0x000007D8
		public HttpClientHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000025E4 File Offset: 0x000007E4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002618 File Offset: 0x00000818
		public unsafe IMonoHttpClientHandler _delegatingHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClientHandler.NativeFieldInfoPtr__delegatingHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMonoHttpClientHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClientHandler.NativeFieldInfoPtr__delegatingHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002640 File Offset: 0x00000840
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002668 File Offset: 0x00000868
		public unsafe ClientCertificateOption _clientCertificateOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClientHandler.NativeFieldInfoPtr__clientCertificateOptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClientHandler.NativeFieldInfoPtr__clientCertificateOptions)) = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr__delegatingHandler;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr__clientCertificateOptions;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultHandler_Private_Static_IMonoHttpClientHandler_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IMonoHttpClientHandler_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_ThrowForModifiedManagedSslOptionsIfStarted_Private_Void_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificateOptions_Public_get_ClientCertificateOption_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_set_ClientCertificateOptions_Public_set_Void_ClientCertificateOption_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_SetWebRequestTimeout_Internal_Void_TimeSpan_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_FamOrAssem_Virtual_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__set_ClientCertificateOptions_b__23_0_Private_X509Certificate_Object_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0;

		// Token: 0x02000003 RID: 3
		[ObfuscatedName("System.Net.Http.HttpClientHandler/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObLoUnique : Object
		{
			// Token: 0x06000012 RID: 18 RVA: 0x0000268C File Offset: 0x0000088C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObLoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000013 RID: 19 RVA: 0x000026D8 File Offset: 0x000008D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126938, XrefRangeEnd = 1126987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe X509Certificate _set_ClientCertificateOptions_b__23_1(Object sender, string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, Il2CppStringArray acceptableIssuers)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetHost);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localCertificates);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteCertificate);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceptableIssuers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeMethodInfoPtr__set_ClientCertificateOptions_b__23_1_Internal_X509Certificate_Object_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}

			// Token: 0x06000014 RID: 20 RVA: 0x000027A8 File Offset: 0x000009A8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObLoUnique()
			{
				Il2CppClassPointerStore<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpClientHandler>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>.NativeClassPtr);
				HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>.NativeClassPtr, "<>9");
				HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeFieldInfoPtr___9__23_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>.NativeClassPtr, "<>9__23_1");
				HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>.NativeClassPtr, 100663309);
				HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeMethodInfoPtr__set_ClientCertificateOptions_b__23_1_Internal_X509Certificate_Object_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>.NativeClassPtr, 100663310);
			}

			// Token: 0x06000015 RID: 21 RVA: 0x00002823 File Offset: 0x00000A23
			public ObjectCompilerGeneratedNPrivateSealedObLoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000016 RID: 22 RVA: 0x0000282C File Offset: 0x00000A2C
			// (set) Token: 0x06000017 RID: 23 RVA: 0x00002857 File Offset: 0x00000A57
			public unsafe static HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000018 RID: 24 RVA: 0x0000286C File Offset: 0x00000A6C
			// (set) Token: 0x06000019 RID: 25 RVA: 0x00002897 File Offset: 0x00000A97
			public unsafe static LocalCertificateSelectionCallback __9__23_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeFieldInfoPtr___9__23_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalCertificateSelectionCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HttpClientHandler.ObjectCompilerGeneratedNPrivateSealedObLoUnique.NativeFieldInfoPtr___9__23_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400000E RID: 14
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400000F RID: 15
			private static readonly IntPtr NativeFieldInfoPtr___9__23_1;

			// Token: 0x04000010 RID: 16
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000011 RID: 17
			private static readonly IntPtr NativeMethodInfoPtr__set_ClientCertificateOptions_b__23_1_Internal_X509Certificate_Object_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0;
		}
	}
}
