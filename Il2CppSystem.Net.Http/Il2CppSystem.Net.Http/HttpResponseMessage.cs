using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Http.Headers;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x0200001A RID: 26
	public class HttpResponseMessage : Object
	{
		// Token: 0x06000194 RID: 404 RVA: 0x00008EBC File Offset: 0x000070BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128582, XrefRangeEnd = 1128583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpResponseMessage(HttpStatusCode statusCode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref statusCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr__ctor_Public_Void_HttpStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00008F1C File Offset: 0x0000711C
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00008F74 File Offset: 0x00007174
		public unsafe HttpContent Content
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_get_Content_Public_get_HttpContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_set_Content_Public_set_Void_HttpContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00008FD0 File Offset: 0x000071D0
		public unsafe HttpResponseHeaders Headers
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1128591, RefRangeEnd = 1128594, XrefRangeStart = 1128583, XrefRangeEnd = 1128591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_get_Headers_Public_get_HttpResponseHeaders_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpResponseHeaders>(intPtr3) : null;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00009028 File Offset: 0x00007228
		public unsafe bool IsSuccessStatusCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_get_IsSuccessStatusCode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00009078 File Offset: 0x00007278
		// (set) Token: 0x0600019A RID: 410 RVA: 0x000090C4 File Offset: 0x000072C4
		public unsafe string ReasonPhrase
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128594, XrefRangeEnd = 1128595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_get_ReasonPhrase_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_set_ReasonPhrase_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00009120 File Offset: 0x00007320
		public unsafe HttpRequestMessage RequestMessage
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_set_RequestMessage_Public_set_Void_HttpRequestMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000917C File Offset: 0x0000737C
		// (set) Token: 0x0600019D RID: 413 RVA: 0x000091CC File Offset: 0x000073CC
		public unsafe HttpStatusCode StatusCode
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_get_StatusCode_Public_get_HttpStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_set_StatusCode_Public_set_Void_HttpStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00009220 File Offset: 0x00007420
		public unsafe Version Version
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128595, XrefRangeEnd = 1128599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_get_Version_Public_get_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00009278 File Offset: 0x00007478
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 604994, RefRangeEnd = 604998, XrefRangeStart = 604994, XrefRangeEnd = 604998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000092BC File Offset: 0x000074BC
		[CallerCount(0)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpResponseMessage.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000931C File Offset: 0x0000751C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1128599, RefRangeEnd = 1128601, XrefRangeStart = 1128599, XrefRangeEnd = 1128599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpResponseMessage EnsureSuccessStatusCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseMessage.NativeMethodInfoPtr_EnsureSuccessStatusCode_Public_HttpResponseMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpResponseMessage>(intPtr3) : null;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009374 File Offset: 0x00007574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128601, XrefRangeEnd = 1128641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpResponseMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000093CC File Offset: 0x000075CC
		// Note: this type is marked as 'beforefieldinit'.
		static HttpResponseMessage()
		{
			Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "HttpResponseMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr);
			HttpResponseMessage.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, "headers");
			HttpResponseMessage.NativeFieldInfoPtr_reasonPhrase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, "reasonPhrase");
			HttpResponseMessage.NativeFieldInfoPtr_statusCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, "statusCode");
			HttpResponseMessage.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, "version");
			HttpResponseMessage.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, "disposed");
			HttpResponseMessage.NativeFieldInfoPtr_field_Private_HttpContent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, "<Content>k__BackingField");
			HttpResponseMessage.NativeFieldInfoPtr_field_Private_HttpRequestMessage_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, "<RequestMessage>k__BackingField");
			HttpResponseMessage.NativeMethodInfoPtr__ctor_Public_Void_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663429);
			HttpResponseMessage.NativeMethodInfoPtr_get_Content_Public_get_HttpContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663430);
			HttpResponseMessage.NativeMethodInfoPtr_set_Content_Public_set_Void_HttpContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663431);
			HttpResponseMessage.NativeMethodInfoPtr_get_Headers_Public_get_HttpResponseHeaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663432);
			HttpResponseMessage.NativeMethodInfoPtr_get_IsSuccessStatusCode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663433);
			HttpResponseMessage.NativeMethodInfoPtr_get_ReasonPhrase_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663434);
			HttpResponseMessage.NativeMethodInfoPtr_set_ReasonPhrase_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663435);
			HttpResponseMessage.NativeMethodInfoPtr_set_RequestMessage_Public_set_Void_HttpRequestMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663436);
			HttpResponseMessage.NativeMethodInfoPtr_get_StatusCode_Public_get_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663437);
			HttpResponseMessage.NativeMethodInfoPtr_set_StatusCode_Public_set_Void_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663438);
			HttpResponseMessage.NativeMethodInfoPtr_get_Version_Public_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663439);
			HttpResponseMessage.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663440);
			HttpResponseMessage.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663441);
			HttpResponseMessage.NativeMethodInfoPtr_EnsureSuccessStatusCode_Public_HttpResponseMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663442);
			HttpResponseMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseMessage>.NativeClassPtr, 100663443);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00002823 File Offset: 0x00000A23
		public HttpResponseMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x000095B4 File Offset: 0x000077B4
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x000095E8 File Offset: 0x000077E8
		public unsafe HttpResponseHeaders headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpResponseHeaders>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009610 File Offset: 0x00007810
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00009639 File Offset: 0x00007839
		public unsafe string reasonPhrase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_reasonPhrase);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_reasonPhrase), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009660 File Offset: 0x00007860
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00009688 File Offset: 0x00007888
		public unsafe HttpStatusCode statusCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_statusCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_statusCode)) = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001AB RID: 427 RVA: 0x000096AC File Offset: 0x000078AC
		// (set) Token: 0x060001AC RID: 428 RVA: 0x000096E0 File Offset: 0x000078E0
		public unsafe Version version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_version);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_version), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00009708 File Offset: 0x00007908
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00009730 File Offset: 0x00007930
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00009754 File Offset: 0x00007954
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00009788 File Offset: 0x00007988
		public unsafe HttpContent field_Private_HttpContent_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_field_Private_HttpContent_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_field_Private_HttpContent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x000097B0 File Offset: 0x000079B0
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x000097E4 File Offset: 0x000079E4
		public unsafe HttpRequestMessage field_Private_HttpRequestMessage_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_field_Private_HttpRequestMessage_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpRequestMessage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpResponseMessage.NativeFieldInfoPtr_field_Private_HttpRequestMessage_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeFieldInfoPtr_reasonPhrase;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeFieldInfoPtr_statusCode;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HttpContent_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HttpRequestMessage_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HttpStatusCode_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_get_Content_Public_get_HttpContent_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_set_Content_Public_set_Void_HttpContent_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_get_HttpResponseHeaders_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSuccessStatusCode_Public_get_Boolean_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_get_ReasonPhrase_Public_get_String_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_set_ReasonPhrase_Public_set_Void_String_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_set_RequestMessage_Public_set_Void_HttpRequestMessage_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusCode_Public_get_HttpStatusCode_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusCode_Public_set_Void_HttpStatusCode_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_get_Version_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_EnsureSuccessStatusCode_Public_HttpResponseMessage_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
