using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Net;
using Il2CppSystem.Net.Http;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Common.Internal
{
	// Token: 0x020000D2 RID: 210
	public class HttpClient : Object
	{
		// Token: 0x060007B1 RID: 1969 RVA: 0x00029460 File Offset: 0x00027660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1020119, RefRangeEnd = 1020120, XrefRangeStart = 1020112, XrefRangeEnd = 1020119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpClient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x000294AC File Offset: 0x000276AC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpClient(HttpClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr__ctor_Public_Void_HttpClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00029510 File Offset: 0x00027710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020120, XrefRangeEnd = 1020234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<Tuple<HttpStatusCode, string>> ExecuteAsync(HttpRequest httpRequest, IProgress<ParseUploadProgressEventArgs> uploadProgress, IProgress<ParseDownloadProgressEventArgs> downloadProgress, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(httpRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uploadProgress);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(downloadProgress);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.NativeMethodInfoPtr_ExecuteAsync_Public_Virtual_Final_New_Task_1_Tuple_2_HttpStatusCode_String_HttpRequest_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, string>>>(intPtr3) : null;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000295CC File Offset: 0x000277CC
		// Note: this type is marked as 'beforefieldinit'.
		static HttpClient()
		{
			Il2CppClassPointerStore<HttpClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "HttpClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClient>.NativeClassPtr);
			HttpClient.NativeFieldInfoPtr_HttpContentHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "HttpContentHeaders");
			HttpClient.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "client");
			HttpClient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100664237);
			HttpClient.NativeMethodInfoPtr__ctor_Public_Void_HttpClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100664238);
			HttpClient.NativeMethodInfoPtr_ExecuteAsync_Public_Virtual_Final_New_Task_1_Tuple_2_HttpStatusCode_String_HttpRequest_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, 100664239);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00002409 File Offset: 0x00000609
		public HttpClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00029660 File Offset: 0x00027860
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x0002968B File Offset: 0x0002788B
		public unsafe static HashSet<string> HttpContentHeaders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpClient.NativeFieldInfoPtr_HttpContentHeaders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpClient.NativeFieldInfoPtr_HttpContentHeaders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x000296A0 File Offset: 0x000278A0
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x000296D4 File Offset: 0x000278D4
		public unsafe HttpClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeFieldInfoPtr_HttpContentHeaders;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HttpClient_0;

		// Token: 0x04000567 RID: 1383
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteAsync_Public_Virtual_Final_New_Task_1_Tuple_2_HttpStatusCode_String_HttpRequest_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0;

		// Token: 0x020000D3 RID: 211
		[ObfuscatedName("Parse.Common.Internal.HttpClient/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique : Object
		{
			// Token: 0x060007BA RID: 1978 RVA: 0x000296FC File Offset: 0x000278FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007BB RID: 1979 RVA: 0x00029748 File Offset: 0x00027948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019952, XrefRangeEnd = 1019979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Task<Tuple<HttpStatusCode, string>>> _ExecuteAsync_b__0(Task<HttpResponseMessage> httpMessageTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(httpMessageTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeMethodInfoPtr__ExecuteAsync_b__0_Internal_Task_1_Task_1_Tuple_2_HttpStatusCode_String_Task_1_HttpResponseMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task<Tuple<HttpStatusCode, string>>>>(intPtr3) : null;
				}
			}

			// Token: 0x060007BC RID: 1980 RVA: 0x000297B8 File Offset: 0x000279B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique()
			{
				Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_uploadProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr, "uploadProgress");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr, "cancellationToken");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_downloadProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr, "downloadProgress");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr, 100664241);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeMethodInfoPtr__ExecuteAsync_b__0_Internal_Task_1_Task_1_Tuple_2_HttpStatusCode_String_Task_1_HttpResponseMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>.NativeClassPtr, 100664242);
			}

			// Token: 0x060007BD RID: 1981 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x060007BE RID: 1982 RVA: 0x00029848 File Offset: 0x00027A48
			// (set) Token: 0x060007BF RID: 1983 RVA: 0x0002987C File Offset: 0x00027A7C
			public unsafe IProgress<ParseUploadProgressEventArgs> uploadProgress
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_uploadProgress);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProgress<ParseUploadProgressEventArgs>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_uploadProgress), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700021A RID: 538
			// (get) Token: 0x060007C0 RID: 1984 RVA: 0x000298A4 File Offset: 0x00027AA4
			// (set) Token: 0x060007C1 RID: 1985 RVA: 0x000298D6 File Offset: 0x00027AD6
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700021B RID: 539
			// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0002990C File Offset: 0x00027B0C
			// (set) Token: 0x060007C3 RID: 1987 RVA: 0x00029940 File Offset: 0x00027B40
			public unsafe IProgress<ParseDownloadProgressEventArgs> downloadProgress
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_downloadProgress);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProgress<ParseDownloadProgressEventArgs>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique.NativeFieldInfoPtr_downloadProgress), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000568 RID: 1384
			private static readonly IntPtr NativeFieldInfoPtr_uploadProgress;

			// Token: 0x04000569 RID: 1385
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400056A RID: 1386
			private static readonly IntPtr NativeFieldInfoPtr_downloadProgress;

			// Token: 0x0400056B RID: 1387
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400056C RID: 1388
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__0_Internal_Task_1_Task_1_Tuple_2_HttpStatusCode_String_Task_1_HttpResponseMessage_0;
		}

		// Token: 0x020000D4 RID: 212
		[ObfuscatedName("Parse.Common.Internal.HttpClient/<>c__DisplayClass4_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedHtreObUnique : Object
		{
			// Token: 0x060007C4 RID: 1988 RVA: 0x00029968 File Offset: 0x00027B68
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedHtreObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007C5 RID: 1989 RVA: 0x000299B4 File Offset: 0x00027BB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019979, XrefRangeEnd = 1020045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Tuple<HttpStatusCode, string>> _ExecuteAsync_b__1(Task<Stream> streamTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(streamTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeMethodInfoPtr__ExecuteAsync_b__1_Internal_Task_1_Tuple_2_HttpStatusCode_String_Task_1_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, string>>>(intPtr3) : null;
				}
			}

			// Token: 0x060007C6 RID: 1990 RVA: 0x00029A24 File Offset: 0x00027C24
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedHtreObUnique()
			{
				Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "<>c__DisplayClass4_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>.NativeClassPtr);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeFieldInfoPtr_response = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>.NativeClassPtr, "response");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>.NativeClassPtr, "CS$<>8__locals1");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>.NativeClassPtr, 100664243);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeMethodInfoPtr__ExecuteAsync_b__1_Internal_Task_1_Tuple_2_HttpStatusCode_String_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>.NativeClassPtr, 100664244);
			}

			// Token: 0x060007C7 RID: 1991 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedHtreObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700021C RID: 540
			// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00029AA0 File Offset: 0x00027CA0
			// (set) Token: 0x060007C9 RID: 1993 RVA: 0x00029AD4 File Offset: 0x00027CD4
			public unsafe HttpResponseMessage response
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeFieldInfoPtr_response);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeFieldInfoPtr_response), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700021D RID: 541
			// (get) Token: 0x060007CA RID: 1994 RVA: 0x00029AFC File Offset: 0x00027CFC
			// (set) Token: 0x060007CB RID: 1995 RVA: 0x00029B30 File Offset: 0x00027D30
			public unsafe HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique field_Public_ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient.ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400056D RID: 1389
			private static readonly IntPtr NativeFieldInfoPtr_response;

			// Token: 0x0400056E RID: 1390
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIP1PaupCacadoIP1PaUnique_0;

			// Token: 0x0400056F RID: 1391
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000570 RID: 1392
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__1_Internal_Task_1_Tuple_2_HttpStatusCode_String_Task_1_Stream_0;
		}

		// Token: 0x020000D5 RID: 213
		[ObfuscatedName("Parse.Common.Internal.HttpClient/<>c__DisplayClass4_2")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique : Object
		{
			// Token: 0x060007CC RID: 1996 RVA: 0x00029B58 File Offset: 0x00027D58
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007CD RID: 1997 RVA: 0x00029BA4 File Offset: 0x00027DA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020045, XrefRangeEnd = 1020056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<bool> _ExecuteAsync_b__2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__2_Internal_Task_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
			}

			// Token: 0x060007CE RID: 1998 RVA: 0x00029BFC File Offset: 0x00027DFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020056, XrefRangeEnd = 1020059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ExecuteAsync_b__6(Task<int> readTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(readTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__6_Internal_Boolean_Task_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007CF RID: 1999 RVA: 0x00029C64 File Offset: 0x00027E64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020059, XrefRangeEnd = 1020085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _ExecuteAsync_b__3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__3_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x060007D0 RID: 2000 RVA: 0x00029CBC File Offset: 0x00027EBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020085, XrefRangeEnd = 1020096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ExecuteAsync_b__7(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__7_Internal_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007D1 RID: 2001 RVA: 0x00029D18 File Offset: 0x00027F18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020096, XrefRangeEnd = 1020097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _ExecuteAsync_b__4(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__4_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060007D2 RID: 2002 RVA: 0x00029D88 File Offset: 0x00027F88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020097, XrefRangeEnd = 1020112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Tuple<HttpStatusCode, string> _ExecuteAsync_b__5(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__5_Internal_Tuple_2_HttpStatusCode_String_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tuple<HttpStatusCode, string>>(intPtr3) : null;
				}
			}

			// Token: 0x060007D3 RID: 2003 RVA: 0x00029DF8 File Offset: 0x00027FF8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique()
			{
				Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpClient>.NativeClassPtr, "<>c__DisplayClass4_2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_responseStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "responseStream");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "buffer");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "bufferSize");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_bytesRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "bytesRead");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_resultStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "resultStream");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_readSoFar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "readSoFar");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_totalLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "totalLength");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedHtreObUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "CS$<>8__locals2");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr___9__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "<>9__6");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr___9__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, "<>9__7");
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, 100664245);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__2_Internal_Task_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, 100664246);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__6_Internal_Boolean_Task_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, 100664247);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__3_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, 100664248);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__7_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, 100664249);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__4_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, 100664250);
				HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeMethodInfoPtr__ExecuteAsync_b__5_Internal_Tuple_2_HttpStatusCode_String_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique>.NativeClassPtr, 100664251);
			}

			// Token: 0x060007D4 RID: 2004 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700021E RID: 542
			// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00029F78 File Offset: 0x00028178
			// (set) Token: 0x060007D6 RID: 2006 RVA: 0x00029FAC File Offset: 0x000281AC
			public unsafe Stream responseStream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_responseStream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_responseStream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700021F RID: 543
			// (get) Token: 0x060007D7 RID: 2007 RVA: 0x00029FD4 File Offset: 0x000281D4
			// (set) Token: 0x060007D8 RID: 2008 RVA: 0x0002A008 File Offset: 0x00028208
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000220 RID: 544
			// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0002A030 File Offset: 0x00028230
			// (set) Token: 0x060007DA RID: 2010 RVA: 0x0002A058 File Offset: 0x00028258
			public unsafe int bufferSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_bufferSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_bufferSize)) = value;
				}
			}

			// Token: 0x17000221 RID: 545
			// (get) Token: 0x060007DB RID: 2011 RVA: 0x0002A07C File Offset: 0x0002827C
			// (set) Token: 0x060007DC RID: 2012 RVA: 0x0002A0A4 File Offset: 0x000282A4
			public unsafe int bytesRead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_bytesRead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_bytesRead)) = value;
				}
			}

			// Token: 0x17000222 RID: 546
			// (get) Token: 0x060007DD RID: 2013 RVA: 0x0002A0C8 File Offset: 0x000282C8
			// (set) Token: 0x060007DE RID: 2014 RVA: 0x0002A0FC File Offset: 0x000282FC
			public unsafe MemoryStream resultStream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_resultStream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_resultStream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000223 RID: 547
			// (get) Token: 0x060007DF RID: 2015 RVA: 0x0002A124 File Offset: 0x00028324
			// (set) Token: 0x060007E0 RID: 2016 RVA: 0x0002A14C File Offset: 0x0002834C
			public unsafe long readSoFar
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_readSoFar);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_readSoFar)) = value;
				}
			}

			// Token: 0x17000224 RID: 548
			// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0002A170 File Offset: 0x00028370
			// (set) Token: 0x060007E2 RID: 2018 RVA: 0x0002A198 File Offset: 0x00028398
			public unsafe long totalLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_totalLength);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_totalLength)) = value;
				}
			}

			// Token: 0x17000225 RID: 549
			// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0002A1BC File Offset: 0x000283BC
			// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0002A1F0 File Offset: 0x000283F0
			public unsafe HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique field_Public_ObjectCompilerGeneratedNPrivateSealedHtreObUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedHtreObUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpClient.ObjectCompilerGeneratedNPrivateSealedHtreObUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedHtreObUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000226 RID: 550
			// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0002A218 File Offset: 0x00028418
			// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0002A24C File Offset: 0x0002844C
			public unsafe Func<Task<int>, bool> __9__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr___9__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<int>, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr___9__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000227 RID: 551
			// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0002A274 File Offset: 0x00028474
			// (set) Token: 0x060007E8 RID: 2024 RVA: 0x0002A2A8 File Offset: 0x000284A8
			public unsafe Action<Task> __9__7
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr___9__7);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpClient.ObjectCompilerGeneratedNPrivateSealedStreBybuInbybuInMetoUnique.NativeFieldInfoPtr___9__7), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000571 RID: 1393
			private static readonly IntPtr NativeFieldInfoPtr_responseStream;

			// Token: 0x04000572 RID: 1394
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04000573 RID: 1395
			private static readonly IntPtr NativeFieldInfoPtr_bufferSize;

			// Token: 0x04000574 RID: 1396
			private static readonly IntPtr NativeFieldInfoPtr_bytesRead;

			// Token: 0x04000575 RID: 1397
			private static readonly IntPtr NativeFieldInfoPtr_resultStream;

			// Token: 0x04000576 RID: 1398
			private static readonly IntPtr NativeFieldInfoPtr_readSoFar;

			// Token: 0x04000577 RID: 1399
			private static readonly IntPtr NativeFieldInfoPtr_totalLength;

			// Token: 0x04000578 RID: 1400
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedHtreObUnique_0;

			// Token: 0x04000579 RID: 1401
			private static readonly IntPtr NativeFieldInfoPtr___9__6;

			// Token: 0x0400057A RID: 1402
			private static readonly IntPtr NativeFieldInfoPtr___9__7;

			// Token: 0x0400057B RID: 1403
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400057C RID: 1404
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__2_Internal_Task_1_Boolean_0;

			// Token: 0x0400057D RID: 1405
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__6_Internal_Boolean_Task_1_Int32_0;

			// Token: 0x0400057E RID: 1406
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__3_Internal_Task_0;

			// Token: 0x0400057F RID: 1407
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__7_Internal_Void_Task_0;

			// Token: 0x04000580 RID: 1408
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__4_Internal_Task_Task_0;

			// Token: 0x04000581 RID: 1409
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteAsync_b__5_Internal_Tuple_2_HttpStatusCode_String_Task_0;
		}
	}
}
