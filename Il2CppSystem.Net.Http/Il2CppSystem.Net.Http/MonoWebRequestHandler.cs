using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Cache;
using Il2CppSystem.Net.Http.Headers;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Security.Principal;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x02000005 RID: 5
	public class MonoWebRequestHandler : Object
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002AEC File Offset: 0x00000CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127443, XrefRangeEnd = 1127469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoWebRequestHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002B38 File Offset: 0x00000D38
		[CallerCount(0)]
		public unsafe void EnsureModifiability()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_EnsureModifiability_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002B7C File Offset: 0x00000D7C
		public unsafe virtual CookieContainer CookieContainer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127469, XrefRangeEnd = 1127474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_get_CookieContainer_Public_Virtual_Final_New_get_CookieContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CookieContainer>(intPtr3) : null;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002BD4 File Offset: 0x00000DD4
		public unsafe virtual long MaxRequestContentBufferSize
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_get_MaxRequestContentBufferSize_Public_Virtual_Final_New_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002C24 File Offset: 0x00000E24
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002C7C File Offset: 0x00000E7C
		public unsafe virtual SslClientAuthenticationOptions SslOptions
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127474, XrefRangeEnd = 1127479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_get_SslOptions_Public_Virtual_Final_New_get_SslClientAuthenticationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SslClientAuthenticationOptions>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127479, XrefRangeEnd = 1127487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_set_SslOptions_Public_Virtual_Final_New_set_Void_SslClientAuthenticationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002CD8 File Offset: 0x00000ED8
		[CallerCount(0)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002D1C File Offset: 0x00000F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127487, XrefRangeEnd = 1127492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoWebRequestHandler.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002D7C File Offset: 0x00000F7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127492, XrefRangeEnd = 1127516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetConnectionKeepAlive(HttpRequestHeaders headers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(headers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_GetConnectionKeepAlive_Private_Boolean_HttpRequestHeaders_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002DE4 File Offset: 0x00000FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127516, XrefRangeEnd = 1127692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual HttpWebRequest CreateWebRequest(HttpRequestMessage request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoWebRequestHandler.NativeMethodInfoPtr_CreateWebRequest_Internal_Virtual_New_HttpWebRequest_HttpRequestMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002E5C File Offset: 0x0000105C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127692, XrefRangeEnd = 1127722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpResponseMessage CreateResponseMessage(HttpWebResponse wr, HttpRequestMessage requestMessage, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(wr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requestMessage);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_CreateResponseMessage_Private_HttpResponseMessage_HttpWebResponse_HttpRequestMessage_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr3) : null;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002F00 File Offset: 0x00001100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127722, XrefRangeEnd = 1127737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MethodHasBody(HttpMethod method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_MethodHasBody_Private_Static_Boolean_HttpMethod_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002F58 File Offset: 0x00001158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127737, XrefRangeEnd = 1127754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_SendAsync_Public_Virtual_Final_New_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002FE4 File Offset: 0x000011E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127754, XrefRangeEnd = 1127757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Net_Http_IMonoHttpClientHandler_SetWebRequestTimeout(TimeSpan timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.NativeMethodInfoPtr_System_Net_Http_IMonoHttpClientHandler_SetWebRequestTimeout_Private_Virtual_Final_New_Void_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003038 File Offset: 0x00001238
		// Note: this type is marked as 'beforefieldinit'.
		static MonoWebRequestHandler()
		{
			Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "MonoWebRequestHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr);
			MonoWebRequestHandler.NativeFieldInfoPtr_groupCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "groupCounter");
			MonoWebRequestHandler.NativeFieldInfoPtr_allowAutoRedirect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "allowAutoRedirect");
			MonoWebRequestHandler.NativeFieldInfoPtr_automaticDecompression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "automaticDecompression");
			MonoWebRequestHandler.NativeFieldInfoPtr_cookieContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "cookieContainer");
			MonoWebRequestHandler.NativeFieldInfoPtr_credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "credentials");
			MonoWebRequestHandler.NativeFieldInfoPtr_maxAutomaticRedirections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "maxAutomaticRedirections");
			MonoWebRequestHandler.NativeFieldInfoPtr_maxRequestContentBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "maxRequestContentBufferSize");
			MonoWebRequestHandler.NativeFieldInfoPtr_preAuthenticate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "preAuthenticate");
			MonoWebRequestHandler.NativeFieldInfoPtr_proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "proxy");
			MonoWebRequestHandler.NativeFieldInfoPtr_useCookies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "useCookies");
			MonoWebRequestHandler.NativeFieldInfoPtr_useProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "useProxy");
			MonoWebRequestHandler.NativeFieldInfoPtr_sslOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "sslOptions");
			MonoWebRequestHandler.NativeFieldInfoPtr_allowPipelining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "allowPipelining");
			MonoWebRequestHandler.NativeFieldInfoPtr_cachePolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "cachePolicy");
			MonoWebRequestHandler.NativeFieldInfoPtr_authenticationLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "authenticationLevel");
			MonoWebRequestHandler.NativeFieldInfoPtr_continueTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "continueTimeout");
			MonoWebRequestHandler.NativeFieldInfoPtr_impersonationLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "impersonationLevel");
			MonoWebRequestHandler.NativeFieldInfoPtr_maxResponseHeadersLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "maxResponseHeadersLength");
			MonoWebRequestHandler.NativeFieldInfoPtr_readWriteTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "readWriteTimeout");
			MonoWebRequestHandler.NativeFieldInfoPtr_serverCertificateValidationCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "serverCertificateValidationCallback");
			MonoWebRequestHandler.NativeFieldInfoPtr_unsafeAuthenticatedConnectionSharing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "unsafeAuthenticatedConnectionSharing");
			MonoWebRequestHandler.NativeFieldInfoPtr_sentRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "sentRequest");
			MonoWebRequestHandler.NativeFieldInfoPtr_connectionGroupName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "connectionGroupName");
			MonoWebRequestHandler.NativeFieldInfoPtr_timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "timeout");
			MonoWebRequestHandler.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "disposed");
			MonoWebRequestHandler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663315);
			MonoWebRequestHandler.NativeMethodInfoPtr_EnsureModifiability_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663316);
			MonoWebRequestHandler.NativeMethodInfoPtr_get_CookieContainer_Public_Virtual_Final_New_get_CookieContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663317);
			MonoWebRequestHandler.NativeMethodInfoPtr_get_MaxRequestContentBufferSize_Public_Virtual_Final_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663318);
			MonoWebRequestHandler.NativeMethodInfoPtr_get_SslOptions_Public_Virtual_Final_New_get_SslClientAuthenticationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663319);
			MonoWebRequestHandler.NativeMethodInfoPtr_set_SslOptions_Public_Virtual_Final_New_set_Void_SslClientAuthenticationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663320);
			MonoWebRequestHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663321);
			MonoWebRequestHandler.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663322);
			MonoWebRequestHandler.NativeMethodInfoPtr_GetConnectionKeepAlive_Private_Boolean_HttpRequestHeaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663323);
			MonoWebRequestHandler.NativeMethodInfoPtr_CreateWebRequest_Internal_Virtual_New_HttpWebRequest_HttpRequestMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663324);
			MonoWebRequestHandler.NativeMethodInfoPtr_CreateResponseMessage_Private_HttpResponseMessage_HttpWebResponse_HttpRequestMessage_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663325);
			MonoWebRequestHandler.NativeMethodInfoPtr_MethodHasBody_Private_Static_Boolean_HttpMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663326);
			MonoWebRequestHandler.NativeMethodInfoPtr_SendAsync_Public_Virtual_Final_New_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663327);
			MonoWebRequestHandler.NativeMethodInfoPtr_System_Net_Http_IMonoHttpClientHandler_SetWebRequestTimeout_Private_Virtual_Final_New_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, 100663328);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002823 File Offset: 0x00000A23
		public MonoWebRequestHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003374 File Offset: 0x00001574
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00003392 File Offset: 0x00001592
		public unsafe static long groupCounter
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(MonoWebRequestHandler.NativeFieldInfoPtr_groupCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoWebRequestHandler.NativeFieldInfoPtr_groupCounter, (void*)(&value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000033A4 File Offset: 0x000015A4
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000033CC File Offset: 0x000015CC
		public unsafe bool allowAutoRedirect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_allowAutoRedirect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_allowAutoRedirect)) = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000033F0 File Offset: 0x000015F0
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003418 File Offset: 0x00001618
		public unsafe DecompressionMethods automaticDecompression
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_automaticDecompression);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_automaticDecompression)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000343C File Offset: 0x0000163C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003470 File Offset: 0x00001670
		public unsafe CookieContainer cookieContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_cookieContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CookieContainer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_cookieContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003498 File Offset: 0x00001698
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000034CC File Offset: 0x000016CC
		public unsafe ICredentials credentials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_credentials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000034F4 File Offset: 0x000016F4
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000351C File Offset: 0x0000171C
		public unsafe int maxAutomaticRedirections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_maxAutomaticRedirections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_maxAutomaticRedirections)) = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00003540 File Offset: 0x00001740
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00003568 File Offset: 0x00001768
		public unsafe long maxRequestContentBufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_maxRequestContentBufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_maxRequestContentBufferSize)) = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000358C File Offset: 0x0000178C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000035B4 File Offset: 0x000017B4
		public unsafe bool preAuthenticate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_preAuthenticate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_preAuthenticate)) = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000035D8 File Offset: 0x000017D8
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000360C File Offset: 0x0000180C
		public unsafe IWebProxy proxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_proxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003634 File Offset: 0x00001834
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000365C File Offset: 0x0000185C
		public unsafe bool useCookies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_useCookies);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_useCookies)) = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003680 File Offset: 0x00001880
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000036A8 File Offset: 0x000018A8
		public unsafe bool useProxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_useProxy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_useProxy)) = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000036CC File Offset: 0x000018CC
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003700 File Offset: 0x00001900
		public unsafe SslClientAuthenticationOptions sslOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_sslOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SslClientAuthenticationOptions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_sslOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003728 File Offset: 0x00001928
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00003750 File Offset: 0x00001950
		public unsafe bool allowPipelining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_allowPipelining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_allowPipelining)) = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003774 File Offset: 0x00001974
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000037A8 File Offset: 0x000019A8
		public unsafe RequestCachePolicy cachePolicy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_cachePolicy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_cachePolicy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000037D0 File Offset: 0x000019D0
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000037F8 File Offset: 0x000019F8
		public unsafe AuthenticationLevel authenticationLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_authenticationLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_authenticationLevel)) = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000381C File Offset: 0x00001A1C
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003844 File Offset: 0x00001A44
		public unsafe TimeSpan continueTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_continueTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_continueTimeout)) = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003868 File Offset: 0x00001A68
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003890 File Offset: 0x00001A90
		public unsafe TokenImpersonationLevel impersonationLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_impersonationLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_impersonationLevel)) = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000038B4 File Offset: 0x00001AB4
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000038DC File Offset: 0x00001ADC
		public unsafe int maxResponseHeadersLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_maxResponseHeadersLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_maxResponseHeadersLength)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003900 File Offset: 0x00001B00
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00003928 File Offset: 0x00001B28
		public unsafe int readWriteTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_readWriteTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_readWriteTimeout)) = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000394C File Offset: 0x00001B4C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003980 File Offset: 0x00001B80
		public unsafe RemoteCertificateValidationCallback serverCertificateValidationCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_serverCertificateValidationCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RemoteCertificateValidationCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_serverCertificateValidationCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000058 RID: 88 RVA: 0x000039A8 File Offset: 0x00001BA8
		// (set) Token: 0x06000059 RID: 89 RVA: 0x000039D0 File Offset: 0x00001BD0
		public unsafe bool unsafeAuthenticatedConnectionSharing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_unsafeAuthenticatedConnectionSharing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_unsafeAuthenticatedConnectionSharing)) = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000039F4 File Offset: 0x00001BF4
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00003A1C File Offset: 0x00001C1C
		public unsafe bool sentRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_sentRequest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_sentRequest)) = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003A40 File Offset: 0x00001C40
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00003A69 File Offset: 0x00001C69
		public unsafe string connectionGroupName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_connectionGroupName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_connectionGroupName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00003A90 File Offset: 0x00001C90
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003AC4 File Offset: 0x00001CC4
		public unsafe Nullable<TimeSpan> timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_timeout);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<TimeSpan>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_timeout), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003AEC File Offset: 0x00001CEC
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00003B14 File Offset: 0x00001D14
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr_groupCounter;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_allowAutoRedirect;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_automaticDecompression;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr_cookieContainer;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_credentials;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_maxAutomaticRedirections;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_maxRequestContentBufferSize;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_preAuthenticate;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_proxy;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_useCookies;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr_useProxy;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_sslOptions;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_allowPipelining;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeFieldInfoPtr_cachePolicy;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeFieldInfoPtr_authenticationLevel;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr_continueTimeout;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeFieldInfoPtr_impersonationLevel;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeFieldInfoPtr_maxResponseHeadersLength;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeFieldInfoPtr_readWriteTimeout;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr_serverCertificateValidationCallback;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_unsafeAuthenticatedConnectionSharing;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_sentRequest;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_connectionGroupName;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_timeout;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_EnsureModifiability_Internal_Void_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_get_CookieContainer_Public_Virtual_Final_New_get_CookieContainer_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxRequestContentBufferSize_Public_Virtual_Final_New_get_Int64_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_get_SslOptions_Public_Virtual_Final_New_get_SslClientAuthenticationOptions_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_set_SslOptions_Public_Virtual_Final_New_set_Void_SslClientAuthenticationOptions_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectionKeepAlive_Private_Boolean_HttpRequestHeaders_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_CreateWebRequest_Internal_Virtual_New_HttpWebRequest_HttpRequestMessage_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_CreateResponseMessage_Private_HttpResponseMessage_HttpWebResponse_HttpRequestMessage_CancellationToken_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_MethodHasBody_Private_Static_Boolean_HttpMethod_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Virtual_Final_New_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_System_Net_Http_IMonoHttpClientHandler_SetWebRequestTimeout_Private_Virtual_Final_New_Void_TimeSpan_0;

		// Token: 0x02000006 RID: 6
		[ObfuscatedName("System.Net.Http.MonoWebRequestHandler/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique : Object
		{
			// Token: 0x06000062 RID: 98 RVA: 0x00003B38 File Offset: 0x00001D38
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000063 RID: 99 RVA: 0x00003B84 File Offset: 0x00001D84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127119, XrefRangeEnd = 1127122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetConnectionKeepAlive_b__95_0(string l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__GetConnectionKeepAlive_b__95_0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000064 RID: 100 RVA: 0x00003BEC File Offset: 0x00001DEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127122, XrefRangeEnd = 1127125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CreateWebRequest_b__96_0(string l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__CreateWebRequest_b__96_0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000065 RID: 101 RVA: 0x00003C54 File Offset: 0x00001E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127125, XrefRangeEnd = 1127129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendAsync_b__99_0(Object l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__SendAsync_b__99_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000066 RID: 102 RVA: 0x00003CB0 File Offset: 0x00001EB0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique()
			{
				Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr);
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, "<>9");
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__95_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, "<>9__95_0");
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__96_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, "<>9__96_0");
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__99_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, "<>9__99_0");
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, 100663330);
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__GetConnectionKeepAlive_b__95_0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, 100663331);
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__CreateWebRequest_b__96_0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, 100663332);
				MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeMethodInfoPtr__SendAsync_b__99_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>.NativeClassPtr, 100663333);
			}

			// Token: 0x06000067 RID: 103 RVA: 0x00002823 File Offset: 0x00000A23
			public ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x06000068 RID: 104 RVA: 0x00003D7C File Offset: 0x00001F7C
			// (set) Token: 0x06000069 RID: 105 RVA: 0x00003DA7 File Offset: 0x00001FA7
			public unsafe static MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600006A RID: 106 RVA: 0x00003DBC File Offset: 0x00001FBC
			// (set) Token: 0x0600006B RID: 107 RVA: 0x00003DE7 File Offset: 0x00001FE7
			public unsafe static Func<string, bool> __9__95_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__95_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__95_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x0600006C RID: 108 RVA: 0x00003DFC File Offset: 0x00001FFC
			// (set) Token: 0x0600006D RID: 109 RVA: 0x00003E27 File Offset: 0x00002027
			public unsafe static Func<string, bool> __9__96_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__96_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__96_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600006E RID: 110 RVA: 0x00003E3C File Offset: 0x0000203C
			// (set) Token: 0x0600006F RID: 111 RVA: 0x00003E67 File Offset: 0x00002067
			public unsafe static Action<Object> __9__99_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__99_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MonoWebRequestHandler.ObjectCompilerGeneratedNPrivateSealedObFu2StBoAcFu2StBoUnique.NativeFieldInfoPtr___9__99_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr___9__95_0;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeFieldInfoPtr___9__96_0;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeFieldInfoPtr___9__99_0;

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeMethodInfoPtr__GetConnectionKeepAlive_b__95_0_Internal_Boolean_String_0;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeMethodInfoPtr__CreateWebRequest_b__96_0_Internal_Boolean_String_0;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeMethodInfoPtr__SendAsync_b__99_0_Internal_Void_Object_0;
		}

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("System.Net.Http.MonoWebRequestHandler/<SendAsync>d__99")]
		public sealed class _SendAsync_d__99 : ValueType
		{
			// Token: 0x06000070 RID: 112 RVA: 0x00003E7C File Offset: 0x0000207C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127129, XrefRangeEnd = 1127437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler._SendAsync_d__99.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000071 RID: 113 RVA: 0x00003EC4 File Offset: 0x000020C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127437, XrefRangeEnd = 1127443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoWebRequestHandler._SendAsync_d__99.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000072 RID: 114 RVA: 0x00003F24 File Offset: 0x00002124
			// Note: this type is marked as 'beforefieldinit'.
			static _SendAsync_d__99()
			{
				Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoWebRequestHandler>.NativeClassPtr, "<SendAsync>d__99");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr);
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>1__state");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>t__builder");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_field_Public_MonoWebRequestHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>4__this");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "cancellationToken");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_request = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "request");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__wrequest_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<wrequest>5__2");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__wresponse_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<wresponse>5__3");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>7__wrap3");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__content_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<content>5__5");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>u__1");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__stream_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<stream>5__6");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>u__2");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>u__3");
				MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, "<>u__4");
				MonoWebRequestHandler._SendAsync_d__99.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, 100663334);
				MonoWebRequestHandler._SendAsync_d__99.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr, 100663335);
			}

			// Token: 0x06000073 RID: 115 RVA: 0x0000408F File Offset: 0x0000228F
			public _SendAsync_d__99(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00004098 File Offset: 0x00002298
			public _SendAsync_d__99()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoWebRequestHandler._SendAsync_d__99>.NativeClassPtr))
			{
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000075 RID: 117 RVA: 0x000040AC File Offset: 0x000022AC
			// (set) Token: 0x06000076 RID: 118 RVA: 0x000040D4 File Offset: 0x000022D4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x06000077 RID: 119 RVA: 0x000040F8 File Offset: 0x000022F8
			// (set) Token: 0x06000078 RID: 120 RVA: 0x0000412C File Offset: 0x0000232C
			public unsafe AsyncTaskMethodBuilder<HttpResponseMessage> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x06000079 RID: 121 RVA: 0x00004154 File Offset: 0x00002354
			// (set) Token: 0x0600007A RID: 122 RVA: 0x00004188 File Offset: 0x00002388
			public unsafe MonoWebRequestHandler field_Public_MonoWebRequestHandler_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_field_Public_MonoWebRequestHandler_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoWebRequestHandler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_field_Public_MonoWebRequestHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x0600007B RID: 123 RVA: 0x000041B0 File Offset: 0x000023B0
			// (set) Token: 0x0600007C RID: 124 RVA: 0x000041E2 File Offset: 0x000023E2
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x0600007D RID: 125 RVA: 0x00004218 File Offset: 0x00002418
			// (set) Token: 0x0600007E RID: 126 RVA: 0x0000424C File Offset: 0x0000244C
			public unsafe HttpRequestMessage request
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_request);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpRequestMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr_request), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600007F RID: 127 RVA: 0x00004274 File Offset: 0x00002474
			// (set) Token: 0x06000080 RID: 128 RVA: 0x000042A8 File Offset: 0x000024A8
			public unsafe HttpWebRequest _wrequest_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__wrequest_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__wrequest_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x06000081 RID: 129 RVA: 0x000042D0 File Offset: 0x000024D0
			// (set) Token: 0x06000082 RID: 130 RVA: 0x00004304 File Offset: 0x00002504
			public unsafe HttpWebResponse _wresponse_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__wresponse_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebResponse>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__wresponse_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000083 RID: 131 RVA: 0x0000432C File Offset: 0x0000252C
			// (set) Token: 0x06000084 RID: 132 RVA: 0x0000435E File Offset: 0x0000255E
			public CancellationTokenRegistration __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___7__wrap3);
					return new CancellationTokenRegistration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___7__wrap3), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x06000085 RID: 133 RVA: 0x00004394 File Offset: 0x00002594
			// (set) Token: 0x06000086 RID: 134 RVA: 0x000043C8 File Offset: 0x000025C8
			public unsafe HttpContent _content_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__content_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__content_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x06000087 RID: 135 RVA: 0x000043F0 File Offset: 0x000025F0
			// (set) Token: 0x06000088 RID: 136 RVA: 0x00004422 File Offset: 0x00002622
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x06000089 RID: 137 RVA: 0x00004458 File Offset: 0x00002658
			// (set) Token: 0x0600008A RID: 138 RVA: 0x0000448C File Offset: 0x0000268C
			public unsafe Stream _stream_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__stream_5__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr__stream_5__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x0600008B RID: 139 RVA: 0x000044B4 File Offset: 0x000026B4
			// (set) Token: 0x0600008C RID: 140 RVA: 0x000044E8 File Offset: 0x000026E8
			public unsafe ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x0600008D RID: 141 RVA: 0x00004510 File Offset: 0x00002710
			// (set) Token: 0x0600008E RID: 142 RVA: 0x00004544 File Offset: 0x00002744
			public unsafe ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter __u__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x0600008F RID: 143 RVA: 0x0000456C File Offset: 0x0000276C
			// (set) Token: 0x06000090 RID: 144 RVA: 0x000045A0 File Offset: 0x000027A0
			public unsafe TaskAwaiter<HttpResponseMessage> __u__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoWebRequestHandler._SendAsync_d__99.NativeFieldInfoPtr___u__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MonoWebRequestHandler_0;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeFieldInfoPtr_request;

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr__wrequest_5__2;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeFieldInfoPtr__wresponse_5__3;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeFieldInfoPtr__content_5__5;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__6;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeFieldInfoPtr___u__3;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeFieldInfoPtr___u__4;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
