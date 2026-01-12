using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Interface;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Net;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Net.Sockets;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppMono.Net.Security
{
	// Token: 0x0200005E RID: 94
	public class MonoTlsStream : Object
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00012D64 File Offset: 0x00010F64
		public unsafe HttpWebRequest Request
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr_get_Request_Internal_get_HttpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00012DBC File Offset: 0x00010FBC
		public unsafe WebExceptionStatus ExceptionStatus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr_get_ExceptionStatus_Internal_get_WebExceptionStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00012E0C File Offset: 0x0001100C
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00012E5C File Offset: 0x0001105C
		public unsafe bool CertificateValidationFailed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr_get_CertificateValidationFailed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr_set_CertificateValidationFailed_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00012EB0 File Offset: 0x000110B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562581, RefRangeEnd = 562582, XrefRangeStart = 562561, XrefRangeEnd = 562581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoTlsStream(HttpWebRequest request, NetworkStream networkStream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(networkStream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_NetworkStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00012F2C File Offset: 0x0001112C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562598, RefRangeEnd = 562599, XrefRangeStart = 562582, XrefRangeEnd = 562598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> CreateStream(WebConnectionTunnel tunnel, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tunnel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr_CreateStream_Internal_Task_1_Stream_WebConnectionTunnel_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00012FB8 File Offset: 0x000111B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562600, RefRangeEnd = 562601, XrefRangeStart = 562599, XrefRangeEnd = 562600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00012FFC File Offset: 0x000111FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562607, RefRangeEnd = 562608, XrefRangeStart = 562601, XrefRangeEnd = 562607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseSslStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream.NativeMethodInfoPtr_CloseSslStream_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00013040 File Offset: 0x00011240
		// Note: this type is marked as 'beforefieldinit'.
		static MonoTlsStream()
		{
			Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "MonoTlsStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr);
			MonoTlsStream.NativeFieldInfoPtr_provider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "provider");
			MonoTlsStream.NativeFieldInfoPtr_networkStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "networkStream");
			MonoTlsStream.NativeFieldInfoPtr_request = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "request");
			MonoTlsStream.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "settings");
			MonoTlsStream.NativeFieldInfoPtr_sslStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "sslStream");
			MonoTlsStream.NativeFieldInfoPtr_sslStreamLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "sslStreamLock");
			MonoTlsStream.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "status");
			MonoTlsStream.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "<CertificateValidationFailed>k__BackingField");
			MonoTlsStream.NativeMethodInfoPtr_get_Request_Internal_get_HttpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663650);
			MonoTlsStream.NativeMethodInfoPtr_get_ExceptionStatus_Internal_get_WebExceptionStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663651);
			MonoTlsStream.NativeMethodInfoPtr_get_CertificateValidationFailed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663652);
			MonoTlsStream.NativeMethodInfoPtr_set_CertificateValidationFailed_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663653);
			MonoTlsStream.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_NetworkStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663654);
			MonoTlsStream.NativeMethodInfoPtr_CreateStream_Internal_Task_1_Stream_WebConnectionTunnel_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663655);
			MonoTlsStream.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663656);
			MonoTlsStream.NativeMethodInfoPtr_CloseSslStream_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, 100663657);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoTlsStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000382 RID: 898 RVA: 0x000131B0 File Offset: 0x000113B0
		// (set) Token: 0x06000383 RID: 899 RVA: 0x000131E4 File Offset: 0x000113E4
		public unsafe MobileTlsProvider provider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_provider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_provider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0001320C File Offset: 0x0001140C
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00013240 File Offset: 0x00011440
		public unsafe NetworkStream networkStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_networkStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NetworkStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_networkStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00013268 File Offset: 0x00011468
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0001329C File Offset: 0x0001149C
		public unsafe HttpWebRequest request
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_request);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_request), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000388 RID: 904 RVA: 0x000132C4 File Offset: 0x000114C4
		// (set) Token: 0x06000389 RID: 905 RVA: 0x000132F8 File Offset: 0x000114F8
		public unsafe MonoTlsSettings settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00013320 File Offset: 0x00011520
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00013354 File Offset: 0x00011554
		public unsafe SslStream sslStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_sslStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SslStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_sslStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0001337C File Offset: 0x0001157C
		// (set) Token: 0x0600038D RID: 909 RVA: 0x000133B0 File Offset: 0x000115B0
		public unsafe Object sslStreamLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_sslStreamLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_sslStreamLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000133D8 File Offset: 0x000115D8
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00013400 File Offset: 0x00011600
		public unsafe WebExceptionStatus status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_status)) = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00013424 File Offset: 0x00011624
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0001344C File Offset: 0x0001164C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeFieldInfoPtr_provider;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeFieldInfoPtr_networkStream;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeFieldInfoPtr_request;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeFieldInfoPtr_settings;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeFieldInfoPtr_sslStream;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeFieldInfoPtr_sslStreamLock;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_get_Request_Internal_get_HttpWebRequest_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr_get_ExceptionStatus_Internal_get_WebExceptionStatus_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateValidationFailed_Internal_get_Boolean_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_set_CertificateValidationFailed_Internal_set_Void_Boolean_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_NetworkStream_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_CreateStream_Internal_Task_1_Stream_WebConnectionTunnel_CancellationToken_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_CloseSslStream_Private_Void_0;

		// Token: 0x0200005F RID: 95
		[ObfuscatedName("Mono.Net.Security.MonoTlsStream/<CreateStream>d__18")]
		public sealed class _CreateStream_d__18 : ValueType
		{
			// Token: 0x06000392 RID: 914 RVA: 0x00013470 File Offset: 0x00011670
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562514, XrefRangeEnd = 562555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream._CreateStream_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000393 RID: 915 RVA: 0x000134B8 File Offset: 0x000116B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562555, XrefRangeEnd = 562561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsStream._CreateStream_d__18.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000394 RID: 916 RVA: 0x00013518 File Offset: 0x00011718
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateStream_d__18()
			{
				Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoTlsStream>.NativeClassPtr, "<CreateStream>d__18");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr);
				MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, "<>1__state");
				MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, "<>t__builder");
				MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_field_Public_MonoTlsStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, "<>4__this");
				MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_tunnel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, "tunnel");
				MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, "cancellationToken");
				MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr__socket_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, "<socket>5__2");
				MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, "<>u__1");
				MonoTlsStream._CreateStream_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, 100663658);
				MonoTlsStream._CreateStream_d__18.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr, 100663659);
			}

			// Token: 0x06000395 RID: 917 RVA: 0x000042F3 File Offset: 0x000024F3
			public _CreateStream_d__18(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000396 RID: 918 RVA: 0x000135F7 File Offset: 0x000117F7
			public _CreateStream_d__18()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoTlsStream._CreateStream_d__18>.NativeClassPtr))
			{
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x06000397 RID: 919 RVA: 0x0001360C File Offset: 0x0001180C
			// (set) Token: 0x06000398 RID: 920 RVA: 0x00013634 File Offset: 0x00011834
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x06000399 RID: 921 RVA: 0x00013658 File Offset: 0x00011858
			// (set) Token: 0x0600039A RID: 922 RVA: 0x0001368C File Offset: 0x0001188C
			public unsafe AsyncTaskMethodBuilder<Stream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x0600039B RID: 923 RVA: 0x000136B4 File Offset: 0x000118B4
			// (set) Token: 0x0600039C RID: 924 RVA: 0x000136E8 File Offset: 0x000118E8
			public unsafe MonoTlsStream field_Public_MonoTlsStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_field_Public_MonoTlsStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_field_Public_MonoTlsStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x0600039D RID: 925 RVA: 0x00013710 File Offset: 0x00011910
			// (set) Token: 0x0600039E RID: 926 RVA: 0x00013744 File Offset: 0x00011944
			public unsafe WebConnectionTunnel tunnel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_tunnel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnectionTunnel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_tunnel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x0600039F RID: 927 RVA: 0x0001376C File Offset: 0x0001196C
			// (set) Token: 0x060003A0 RID: 928 RVA: 0x0001379E File Offset: 0x0001199E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x060003A1 RID: 929 RVA: 0x000137D4 File Offset: 0x000119D4
			// (set) Token: 0x060003A2 RID: 930 RVA: 0x00013808 File Offset: 0x00011A08
			public unsafe Socket _socket_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr__socket_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr__socket_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x060003A3 RID: 931 RVA: 0x00013830 File Offset: 0x00011A30
			// (set) Token: 0x060003A4 RID: 932 RVA: 0x00013862 File Offset: 0x00011A62
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsStream._CreateStream_d__18.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400026C RID: 620
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400026D RID: 621
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400026E RID: 622
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MonoTlsStream_0;

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeFieldInfoPtr_tunnel;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000271 RID: 625
			private static readonly IntPtr NativeFieldInfoPtr__socket_5__2;

			// Token: 0x04000272 RID: 626
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000273 RID: 627
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000274 RID: 628
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
