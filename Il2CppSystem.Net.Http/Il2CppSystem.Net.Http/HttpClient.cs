using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Http.Headers;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x0200000B RID: 11
	public class HttpClient : HttpMessageInvoker
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00004AF8 File Offset: 0x00002CF8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1127925, RefRangeEnd = 1127934, XrefRangeStart = 1127906, XrefRangeEnd = 1127925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpClient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004B44 File Offset: 0x00002D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127934, XrefRangeEnd = 1127953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpClient(HttpMessageHandler handler, bool disposeHandler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref disposeHandler;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr__ctor_Public_Void_HttpMessageHandler_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004BBC File Offset: 0x00002DBC
		public unsafe HttpRequestHeaders DefaultRequestHeaders
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1127961, RefRangeEnd = 1127966, XrefRangeStart = 1127953, XrefRangeEnd = 1127961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_get_DefaultRequestHeaders_Public_get_HttpRequestHeaders_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpRequestHeaders>(intPtr3) : null;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004C14 File Offset: 0x00002E14
		public unsafe long MaxResponseContentBufferSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_get_MaxResponseContentBufferSize_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004C64 File Offset: 0x00002E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127966, XrefRangeEnd = 1127969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpClient.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004CC4 File Offset: 0x00002EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127969, XrefRangeEnd = 1127985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> GetAsync(string requestUri, HttpCompletionOption completionOption)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(requestUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref completionOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_GetAsync_Public_Task_1_HttpResponseMessage_String_HttpCompletionOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004D44 File Offset: 0x00002F44
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1128002, RefRangeEnd = 1128006, XrefRangeStart = 1127985, XrefRangeEnd = 1128002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(requestUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_PostAsync_Public_Task_1_HttpResponseMessage_String_HttpContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004DCC File Offset: 0x00002FCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1128023, RefRangeEnd = 1128025, XrefRangeStart = 1128006, XrefRangeEnd = 1128023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(requestUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_PutAsync_Public_Task_1_HttpResponseMessage_String_HttpContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004E54 File Offset: 0x00003054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128025, XrefRangeEnd = 1128030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004EC4 File Offset: 0x000030C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128030, XrefRangeEnd = 1128035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref completionOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004F44 File Offset: 0x00003144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128035, XrefRangeEnd = 1128036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpClient.NativeMethodInfoPtr_SendAsync_Public_Virtual_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00004FDC File Offset: 0x000031DC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1128079, RefRangeEnd = 1128087, XrefRangeStart = 1128036, XrefRangeEnd = 1128079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref completionOption;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000507C File Offset: 0x0000327C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128087, XrefRangeEnd = 1128103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> SendAsyncWorker(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref completionOption;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_SendAsyncWorker_Private_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000511C File Offset: 0x0000331C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1128118, RefRangeEnd = 1128120, XrefRangeStart = 1128103, XrefRangeEnd = 1128118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> GetStreamAsync(string requestUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(requestUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_GetStreamAsync_Public_Task_1_Stream_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000518C File Offset: 0x0000338C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128120, XrefRangeEnd = 1128127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<HttpResponseMessage> __n__0(HttpRequestMessage request, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr___n__0_Private_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005218 File Offset: 0x00003418
		// Note: this type is marked as 'beforefieldinit'.
		static HttpClient()
		{
			Il2CppClassPointerStore<HttpClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "HttpClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClient>.NativeClassPtr);
			HttpClient.NativeFieldInfoPtr_TimeoutDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "TimeoutDefault");
			HttpClient.NativeFieldInfoPtr_base_address = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "base_address");
			HttpClient.NativeFieldInfoPtr_cts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "cts");
			HttpClient.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "disposed");
			HttpClient.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "headers");
			HttpClient.NativeFieldInfoPtr_buffer_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "buffer_size");
			HttpClient.NativeFieldInfoPtr_timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "timeout");
			HttpClient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663343);
			HttpClient.NativeMethodInfoPtr__ctor_Public_Void_HttpMessageHandler_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663344);
			HttpClient.NativeMethodInfoPtr_get_DefaultRequestHeaders_Public_get_HttpRequestHeaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663345);
			HttpClient.NativeMethodInfoPtr_get_MaxResponseContentBufferSize_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663346);
			HttpClient.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663347);
			HttpClient.NativeMethodInfoPtr_GetAsync_Public_Task_1_HttpResponseMessage_String_HttpCompletionOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663348);
			HttpClient.NativeMethodInfoPtr_PostAsync_Public_Task_1_HttpResponseMessage_String_HttpContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663349);
			HttpClient.NativeMethodInfoPtr_PutAsync_Public_Task_1_HttpResponseMessage_String_HttpContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663350);
			HttpClient.NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663351);
			HttpClient.NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663352);
			HttpClient.NativeMethodInfoPtr_SendAsync_Public_Virtual_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663353);
			HttpClient.NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663354);
			HttpClient.NativeMethodInfoPtr_SendAsyncWorker_Private_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663355);
			HttpClient.NativeMethodInfoPtr_GetStreamAsync_Public_Task_1_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663356);
			HttpClient.NativeMethodInfoPtr___n__0_Private_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100663358);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005400 File Offset: 0x00003600
		public HttpClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000540C File Offset: 0x0000360C
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000542A File Offset: 0x0000362A
		public unsafe static TimeSpan TimeoutDefault
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(HttpClient.NativeFieldInfoPtr_TimeoutDefault, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpClient.NativeFieldInfoPtr_TimeoutDefault, (void*)(&value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000543C File Offset: 0x0000363C
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005470 File Offset: 0x00003670
		public unsafe Uri base_address
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_base_address);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_base_address), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005498 File Offset: 0x00003698
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000054CC File Offset: 0x000036CC
		public unsafe CancellationTokenSource cts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_cts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_cts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000054F4 File Offset: 0x000036F4
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000551C File Offset: 0x0000371C
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005540 File Offset: 0x00003740
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005574 File Offset: 0x00003774
		public unsafe HttpRequestHeaders headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpRequestHeaders>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000559C File Offset: 0x0000379C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000055C4 File Offset: 0x000037C4
		public unsafe long buffer_size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_buffer_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_buffer_size)) = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000055E8 File Offset: 0x000037E8
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005610 File Offset: 0x00003810
		public unsafe TimeSpan timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_timeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_timeout)) = value;
			}
		}

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_TimeoutDefault;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_base_address;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_cts;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_buffer_size;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_timeout;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HttpMessageHandler_Boolean_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultRequestHeaders_Public_get_HttpRequestHeaders_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxResponseContentBufferSize_Public_get_Int64_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Task_1_HttpResponseMessage_String_HttpCompletionOption_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_PostAsync_Public_Task_1_HttpResponseMessage_String_HttpContent_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_PutAsync_Public_Task_1_HttpResponseMessage_String_HttpContent_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Virtual_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_CancellationToken_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_SendAsyncWorker_Private_Task_1_HttpResponseMessage_HttpRequestMessage_HttpCompletionOption_CancellationToken_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_GetStreamAsync_Public_Task_1_Stream_String_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0;

		// Token: 0x0200000C RID: 12
		[ObfuscatedName("System.Net.Http.HttpClient/<SendAsyncWorker>d__47")]
		public sealed class _SendAsyncWorker_d__47 : ValueType
		{
			// Token: 0x060000C1 RID: 193 RVA: 0x00005634 File Offset: 0x00003834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127793, XrefRangeEnd = 1127834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient._SendAsyncWorker_d__47.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x0000567C File Offset: 0x0000387C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127834, XrefRangeEnd = 1127840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient._SendAsyncWorker_d__47.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000C3 RID: 195 RVA: 0x000056DC File Offset: 0x000038DC
			// Note: this type is marked as 'beforefieldinit'.
			static _SendAsyncWorker_d__47()
			{
				Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "<SendAsyncWorker>d__47");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr);
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "<>1__state");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "<>t__builder");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_field_Public_HttpClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "<>4__this");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "cancellationToken");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_request = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "request");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_completionOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "completionOption");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr__lcts_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "<lcts>5__2");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr__response_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "<response>5__3");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "<>u__1");
				HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, "<>u__2");
				HttpClient._SendAsyncWorker_d__47.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, 100663359);
				HttpClient._SendAsyncWorker_d__47.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr, 100663360);
			}

			// Token: 0x060000C4 RID: 196 RVA: 0x0000408F File Offset: 0x0000228F
			public _SendAsyncWorker_d__47(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x000057F7 File Offset: 0x000039F7
			public _SendAsyncWorker_d__47()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient._SendAsyncWorker_d__47>.NativeClassPtr))
			{
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000580C File Offset: 0x00003A0C
			// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005834 File Offset: 0x00003A34
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005858 File Offset: 0x00003A58
			// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000588C File Offset: 0x00003A8C
			public unsafe AsyncTaskMethodBuilder<HttpResponseMessage> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<HttpResponseMessage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060000CA RID: 202 RVA: 0x000058B4 File Offset: 0x00003AB4
			// (set) Token: 0x060000CB RID: 203 RVA: 0x000058E8 File Offset: 0x00003AE8
			public unsafe HttpClient field_Public_HttpClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_field_Public_HttpClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_field_Public_HttpClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x060000CC RID: 204 RVA: 0x00005910 File Offset: 0x00003B10
			// (set) Token: 0x060000CD RID: 205 RVA: 0x00005942 File Offset: 0x00003B42
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x060000CE RID: 206 RVA: 0x00005978 File Offset: 0x00003B78
			// (set) Token: 0x060000CF RID: 207 RVA: 0x000059AC File Offset: 0x00003BAC
			public unsafe HttpRequestMessage request
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_request);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpRequestMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_request), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x000059D4 File Offset: 0x00003BD4
			// (set) Token: 0x060000D1 RID: 209 RVA: 0x000059FC File Offset: 0x00003BFC
			public unsafe HttpCompletionOption completionOption
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_completionOption);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr_completionOption)) = value;
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005A20 File Offset: 0x00003C20
			// (set) Token: 0x060000D3 RID: 211 RVA: 0x00005A54 File Offset: 0x00003C54
			public unsafe CancellationTokenSource _lcts_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr__lcts_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr__lcts_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005A7C File Offset: 0x00003C7C
			// (set) Token: 0x060000D5 RID: 213 RVA: 0x00005AB0 File Offset: 0x00003CB0
			public unsafe HttpResponseMessage _response_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr__response_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr__response_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005AD8 File Offset: 0x00003CD8
			// (set) Token: 0x060000D7 RID: 215 RVA: 0x00005B0C File Offset: 0x00003D0C
			public unsafe ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005B34 File Offset: 0x00003D34
			// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005B66 File Offset: 0x00003D66
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._SendAsyncWorker_d__47.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000078 RID: 120
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000079 RID: 121
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400007A RID: 122
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpClient_0;

			// Token: 0x0400007B RID: 123
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400007C RID: 124
			private static readonly IntPtr NativeFieldInfoPtr_request;

			// Token: 0x0400007D RID: 125
			private static readonly IntPtr NativeFieldInfoPtr_completionOption;

			// Token: 0x0400007E RID: 126
			private static readonly IntPtr NativeFieldInfoPtr__lcts_5__2;

			// Token: 0x0400007F RID: 127
			private static readonly IntPtr NativeFieldInfoPtr__response_5__3;

			// Token: 0x04000080 RID: 128
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000081 RID: 129
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000082 RID: 130
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000083 RID: 131
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200000D RID: 13
		[ObfuscatedName("System.Net.Http.HttpClient/<GetStreamAsync>d__50")]
		public sealed class _GetStreamAsync_d__50 : ValueType
		{
			// Token: 0x060000DA RID: 218 RVA: 0x00005B9C File Offset: 0x00003D9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127840, XrefRangeEnd = 1127900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient._GetStreamAsync_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000DB RID: 219 RVA: 0x00005BE4 File Offset: 0x00003DE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1127900, XrefRangeEnd = 1127906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient._GetStreamAsync_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000DC RID: 220 RVA: 0x00005C44 File Offset: 0x00003E44
			// Note: this type is marked as 'beforefieldinit'.
			static _GetStreamAsync_d__50()
			{
				Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "<GetStreamAsync>d__50");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr);
				HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, "<>1__state");
				HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, "<>t__builder");
				HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_field_Public_HttpClient_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, "<>4__this");
				HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_requestUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, "requestUri");
				HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, "<>u__1");
				HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, "<>u__2");
				HttpClient._GetStreamAsync_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, 100663361);
				HttpClient._GetStreamAsync_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr, 100663362);
			}

			// Token: 0x060000DD RID: 221 RVA: 0x0000408F File Offset: 0x0000228F
			public _GetStreamAsync_d__50(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000DE RID: 222 RVA: 0x00005D0F File Offset: 0x00003F0F
			public _GetStreamAsync_d__50()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient._GetStreamAsync_d__50>.NativeClassPtr))
			{
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x060000DF RID: 223 RVA: 0x00005D24 File Offset: 0x00003F24
			// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005D4C File Offset: 0x00003F4C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005D70 File Offset: 0x00003F70
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x00005DA4 File Offset: 0x00003FA4
			public unsafe AsyncTaskMethodBuilder<Stream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004E RID: 78
			// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005DCC File Offset: 0x00003FCC
			// (set) Token: 0x060000E4 RID: 228 RVA: 0x00005E00 File Offset: 0x00004000
			public unsafe HttpClient field_Public_HttpClient_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_field_Public_HttpClient_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_field_Public_HttpClient_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060000E5 RID: 229 RVA: 0x00005E28 File Offset: 0x00004028
			// (set) Token: 0x060000E6 RID: 230 RVA: 0x00005E51 File Offset: 0x00004051
			public unsafe string requestUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_requestUri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr_requestUri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060000E7 RID: 231 RVA: 0x00005E78 File Offset: 0x00004078
			// (set) Token: 0x060000E8 RID: 232 RVA: 0x00005EAC File Offset: 0x000040AC
			public unsafe ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060000E9 RID: 233 RVA: 0x00005ED4 File Offset: 0x000040D4
			// (set) Token: 0x060000EA RID: 234 RVA: 0x00005F08 File Offset: 0x00004108
			public unsafe ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient._GetStreamAsync_d__50.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000084 RID: 132
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000085 RID: 133
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000086 RID: 134
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpClient_0;

			// Token: 0x04000087 RID: 135
			private static readonly IntPtr NativeFieldInfoPtr_requestUri;

			// Token: 0x04000088 RID: 136
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
