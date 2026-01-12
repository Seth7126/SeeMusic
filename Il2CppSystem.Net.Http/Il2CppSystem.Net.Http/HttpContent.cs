using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Net.Http.Headers;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Text;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x0200000F RID: 15
	public class HttpContent : Object
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00005F30 File Offset: 0x00004130
		public unsafe HttpContentHeaders Headers
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1128251, RefRangeEnd = 1128262, XrefRangeStart = 1128242, XrefRangeEnd = 1128251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_get_Headers_Public_get_HttpContentHeaders_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpContentHeaders>(intPtr3) : null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00005F88 File Offset: 0x00004188
		public unsafe Nullable<long> LoadedBufferLength
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128262, XrefRangeEnd = 1128263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_get_LoadedBufferLength_Internal_get_Nullable_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005FD4 File Offset: 0x000041D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128263, XrefRangeEnd = 1128271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task CopyToAsync(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006044 File Offset: 0x00004244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128271, XrefRangeEnd = 1128279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task CopyToAsync(Stream stream, TransportContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_TransportContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000060CC File Offset: 0x000042CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128279, XrefRangeEnd = 1128293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<Stream> CreateContentReadStreamAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpContent.NativeMethodInfoPtr_CreateContentReadStreamAsync_Protected_Virtual_New_Task_1_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006130 File Offset: 0x00004330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128293, XrefRangeEnd = 1128297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HttpContent.FixedMemoryStream CreateFixedMemoryStream(long maxBufferSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxBufferSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_CreateFixedMemoryStream_Private_Static_FixedMemoryStream_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpContent.FixedMemoryStream>(intPtr3) : null;
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000618C File Offset: 0x0000438C
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 581746, RefRangeEnd = 581786, XrefRangeStart = 581746, XrefRangeEnd = 581786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000061D0 File Offset: 0x000043D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128297, XrefRangeEnd = 1128298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpContent.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006230 File Offset: 0x00004430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128298, XrefRangeEnd = 1128299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task LoadIntoBufferAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_LoadIntoBufferAsync_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006288 File Offset: 0x00004488
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1128309, RefRangeEnd = 1128314, XrefRangeStart = 1128299, XrefRangeEnd = 1128309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task LoadIntoBufferAsync(long maxBufferSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxBufferSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_LoadIntoBufferAsync_Public_Task_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000062F0 File Offset: 0x000044F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1128328, RefRangeEnd = 1128329, XrefRangeStart = 1128314, XrefRangeEnd = 1128328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> ReadAsStreamAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_ReadAsStreamAsync_Public_Task_1_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006348 File Offset: 0x00004548
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1128343, RefRangeEnd = 1128347, XrefRangeStart = 1128329, XrefRangeEnd = 1128343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> ReadAsStringAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_ReadAsStringAsync_Public_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000063A0 File Offset: 0x000045A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1128360, RefRangeEnd = 1128361, XrefRangeStart = 1128347, XrefRangeEnd = 1128360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetEncodingFromBuffer(Il2CppStructArray<byte> buffer, int length, ref int preambleLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &preambleLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_GetEncodingFromBuffer_Private_Static_Encoding_Il2CppStructArray_1_Byte_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006428 File Offset: 0x00004628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128361, XrefRangeEnd = 1128362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int StartsWith(Il2CppStructArray<byte> array, int length, Il2CppStructArray<byte> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr_StartsWith_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000064AC File Offset: 0x000046AC
		[CallerCount(0)]
		public unsafe virtual Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpContent.NativeMethodInfoPtr_SerializeToStreamAsync_Protected_Abstract_Virtual_New_Task_Stream_TransportContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000653C File Offset: 0x0000473C
		[CallerCount(0)]
		public unsafe virtual bool TryComputeLength(out long length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpContent.NativeMethodInfoPtr_TryComputeLength_FamOrAssem_Abstract_Virtual_New_Boolean_byref_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000065AC File Offset: 0x000047AC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpContent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000065F8 File Offset: 0x000047F8
		// Note: this type is marked as 'beforefieldinit'.
		static HttpContent()
		{
			Il2CppClassPointerStore<HttpContent>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "HttpContent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpContent>.NativeClassPtr);
			HttpContent.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "buffer");
			HttpContent.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "stream");
			HttpContent.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "disposed");
			HttpContent.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "headers");
			HttpContent.NativeMethodInfoPtr_get_Headers_Public_get_HttpContentHeaders_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663363);
			HttpContent.NativeMethodInfoPtr_get_LoadedBufferLength_Internal_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663364);
			HttpContent.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663365);
			HttpContent.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_TransportContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663366);
			HttpContent.NativeMethodInfoPtr_CreateContentReadStreamAsync_Protected_Virtual_New_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663367);
			HttpContent.NativeMethodInfoPtr_CreateFixedMemoryStream_Private_Static_FixedMemoryStream_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663368);
			HttpContent.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663369);
			HttpContent.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663370);
			HttpContent.NativeMethodInfoPtr_LoadIntoBufferAsync_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663371);
			HttpContent.NativeMethodInfoPtr_LoadIntoBufferAsync_Public_Task_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663372);
			HttpContent.NativeMethodInfoPtr_ReadAsStreamAsync_Public_Task_1_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663373);
			HttpContent.NativeMethodInfoPtr_ReadAsStringAsync_Public_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663374);
			HttpContent.NativeMethodInfoPtr_GetEncodingFromBuffer_Private_Static_Encoding_Il2CppStructArray_1_Byte_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663375);
			HttpContent.NativeMethodInfoPtr_StartsWith_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663376);
			HttpContent.NativeMethodInfoPtr_SerializeToStreamAsync_Protected_Abstract_Virtual_New_Task_Stream_TransportContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663377);
			HttpContent.NativeMethodInfoPtr_TryComputeLength_FamOrAssem_Abstract_Virtual_New_Boolean_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663378);
			HttpContent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, 100663379);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002823 File Offset: 0x00000A23
		public HttpContent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000067CC File Offset: 0x000049CC
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00006800 File Offset: 0x00004A00
		public unsafe HttpContent.FixedMemoryStream buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent.FixedMemoryStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00006828 File Offset: 0x00004A28
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000685C File Offset: 0x00004A5C
		public unsafe Stream stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00006884 File Offset: 0x00004A84
		// (set) Token: 0x06000103 RID: 259 RVA: 0x000068AC File Offset: 0x00004AAC
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000104 RID: 260 RVA: 0x000068D0 File Offset: 0x00004AD0
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00006904 File Offset: 0x00004B04
		public unsafe HttpContentHeaders headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContentHeaders>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_stream;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_get_HttpContentHeaders_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_get_LoadedBufferLength_Internal_get_Nullable_1_Int64_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_TransportContext_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_CreateContentReadStreamAsync_Protected_Virtual_New_Task_1_Stream_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_CreateFixedMemoryStream_Private_Static_FixedMemoryStream_Int64_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_LoadIntoBufferAsync_Public_Task_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_LoadIntoBufferAsync_Public_Task_Int64_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsStreamAsync_Public_Task_1_Stream_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsStringAsync_Public_Task_1_String_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_GetEncodingFromBuffer_Private_Static_Encoding_Il2CppStructArray_1_Byte_Int32_byref_Int32_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_SerializeToStreamAsync_Protected_Abstract_Virtual_New_Task_Stream_TransportContext_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_TryComputeLength_FamOrAssem_Abstract_Virtual_New_Boolean_byref_Int64_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000010 RID: 16
		public sealed class FixedMemoryStream : MemoryStream
		{
			// Token: 0x06000106 RID: 262 RVA: 0x0000692C File Offset: 0x00004B2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128127, XrefRangeEnd = 1128128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FixedMemoryStream(long maxSize)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref maxSize;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.FixedMemoryStream.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000107 RID: 263 RVA: 0x0000698C File Offset: 0x00004B8C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1128128, RefRangeEnd = 1128130, XrefRangeStart = 1128128, XrefRangeEnd = 1128128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CheckOverflow(int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref count;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.FixedMemoryStream.NativeMethodInfoPtr_CheckOverflow_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000108 RID: 264 RVA: 0x000069E0 File Offset: 0x00004BE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128130, XrefRangeEnd = 1128132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteByte(byte value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.FixedMemoryStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000109 RID: 265 RVA: 0x00006A34 File Offset: 0x00004C34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128132, XrefRangeEnd = 1128134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(Il2CppStructArray<byte> buffer, int offset, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent.FixedMemoryStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010A RID: 266 RVA: 0x00006AB4 File Offset: 0x00004CB4
			// Note: this type is marked as 'beforefieldinit'.
			static FixedMemoryStream()
			{
				Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "FixedMemoryStream");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr);
				HttpContent.FixedMemoryStream.NativeFieldInfoPtr_maxSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr, "maxSize");
				HttpContent.FixedMemoryStream.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr, 100663380);
				HttpContent.FixedMemoryStream.NativeMethodInfoPtr_CheckOverflow_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr, 100663381);
				HttpContent.FixedMemoryStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr, 100663382);
				HttpContent.FixedMemoryStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent.FixedMemoryStream>.NativeClassPtr, 100663383);
			}

			// Token: 0x0600010B RID: 267 RVA: 0x00006B43 File Offset: 0x00004D43
			public FixedMemoryStream(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x0600010C RID: 268 RVA: 0x00006B4C File Offset: 0x00004D4C
			// (set) Token: 0x0600010D RID: 269 RVA: 0x00006B74 File Offset: 0x00004D74
			public unsafe long maxSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.FixedMemoryStream.NativeFieldInfoPtr_maxSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent.FixedMemoryStream.NativeFieldInfoPtr_maxSize)) = value;
				}
			}

			// Token: 0x040000A4 RID: 164
			private static readonly IntPtr NativeFieldInfoPtr_maxSize;

			// Token: 0x040000A5 RID: 165
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeMethodInfoPtr_CheckOverflow_Private_Void_Int32_0;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;
		}

		// Token: 0x02000011 RID: 17
		[ObfuscatedName("System.Net.Http.HttpContent/<CreateContentReadStreamAsync>d__12")]
		public sealed class _CreateContentReadStreamAsync_d__12 : ValueType
		{
			// Token: 0x0600010E RID: 270 RVA: 0x00006B98 File Offset: 0x00004D98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128134, XrefRangeEnd = 1128146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._CreateContentReadStreamAsync_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010F RID: 271 RVA: 0x00006BE0 File Offset: 0x00004DE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128146, XrefRangeEnd = 1128152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._CreateContentReadStreamAsync_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000110 RID: 272 RVA: 0x00006C40 File Offset: 0x00004E40
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateContentReadStreamAsync_d__12()
			{
				Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "<CreateContentReadStreamAsync>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr);
				HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr, "<>1__state");
				HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr, "<>t__builder");
				HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr_field_Public_HttpContent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr, "<>4__this");
				HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr, "<>u__1");
				HttpContent._CreateContentReadStreamAsync_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr, 100663384);
				HttpContent._CreateContentReadStreamAsync_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr, 100663385);
			}

			// Token: 0x06000111 RID: 273 RVA: 0x0000408F File Offset: 0x0000228F
			public _CreateContentReadStreamAsync_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000112 RID: 274 RVA: 0x00006CE3 File Offset: 0x00004EE3
			public _CreateContentReadStreamAsync_d__12()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContent._CreateContentReadStreamAsync_d__12>.NativeClassPtr))
			{
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000113 RID: 275 RVA: 0x00006CF8 File Offset: 0x00004EF8
			// (set) Token: 0x06000114 RID: 276 RVA: 0x00006D20 File Offset: 0x00004F20
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000115 RID: 277 RVA: 0x00006D44 File Offset: 0x00004F44
			// (set) Token: 0x06000116 RID: 278 RVA: 0x00006D78 File Offset: 0x00004F78
			public unsafe AsyncTaskMethodBuilder<Stream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000117 RID: 279 RVA: 0x00006DA0 File Offset: 0x00004FA0
			// (set) Token: 0x06000118 RID: 280 RVA: 0x00006DD4 File Offset: 0x00004FD4
			public unsafe HttpContent field_Public_HttpContent_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr_field_Public_HttpContent_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr_field_Public_HttpContent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000119 RID: 281 RVA: 0x00006DFC File Offset: 0x00004FFC
			// (set) Token: 0x0600011A RID: 282 RVA: 0x00006E2E File Offset: 0x0000502E
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._CreateContentReadStreamAsync_d__12.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040000A9 RID: 169
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000AB RID: 171
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpContent_0;

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000AD RID: 173
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000AE RID: 174
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000012 RID: 18
		[ObfuscatedName("System.Net.Http.HttpContent/<LoadIntoBufferAsync>d__17")]
		public sealed class _LoadIntoBufferAsync_d__17 : ValueType
		{
			// Token: 0x0600011B RID: 283 RVA: 0x00006E64 File Offset: 0x00005064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128152, XrefRangeEnd = 1128173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._LoadIntoBufferAsync_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600011C RID: 284 RVA: 0x00006EAC File Offset: 0x000050AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128173, XrefRangeEnd = 1128177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._LoadIntoBufferAsync_d__17.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600011D RID: 285 RVA: 0x00006F0C File Offset: 0x0000510C
			// Note: this type is marked as 'beforefieldinit'.
			static _LoadIntoBufferAsync_d__17()
			{
				Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "<LoadIntoBufferAsync>d__17");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr);
				HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr, "<>1__state");
				HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr, "<>t__builder");
				HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_field_Public_HttpContent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr, "<>4__this");
				HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_maxBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr, "maxBufferSize");
				HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr, "<>u__1");
				HttpContent._LoadIntoBufferAsync_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr, 100663386);
				HttpContent._LoadIntoBufferAsync_d__17.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr, 100663387);
			}

			// Token: 0x0600011E RID: 286 RVA: 0x0000408F File Offset: 0x0000228F
			public _LoadIntoBufferAsync_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600011F RID: 287 RVA: 0x00006FC3 File Offset: 0x000051C3
			public _LoadIntoBufferAsync_d__17()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContent._LoadIntoBufferAsync_d__17>.NativeClassPtr))
			{
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000120 RID: 288 RVA: 0x00006FD8 File Offset: 0x000051D8
			// (set) Token: 0x06000121 RID: 289 RVA: 0x00007000 File Offset: 0x00005200
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000122 RID: 290 RVA: 0x00007024 File Offset: 0x00005224
			// (set) Token: 0x06000123 RID: 291 RVA: 0x00007056 File Offset: 0x00005256
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x06000124 RID: 292 RVA: 0x0000708C File Offset: 0x0000528C
			// (set) Token: 0x06000125 RID: 293 RVA: 0x000070C0 File Offset: 0x000052C0
			public unsafe HttpContent field_Public_HttpContent_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_field_Public_HttpContent_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_field_Public_HttpContent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000126 RID: 294 RVA: 0x000070E8 File Offset: 0x000052E8
			// (set) Token: 0x06000127 RID: 295 RVA: 0x00007110 File Offset: 0x00005310
			public unsafe long maxBufferSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_maxBufferSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr_maxBufferSize)) = value;
				}
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000128 RID: 296 RVA: 0x00007134 File Offset: 0x00005334
			// (set) Token: 0x06000129 RID: 297 RVA: 0x00007166 File Offset: 0x00005366
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._LoadIntoBufferAsync_d__17.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040000AF RID: 175
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000B0 RID: 176
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000B1 RID: 177
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpContent_0;

			// Token: 0x040000B2 RID: 178
			private static readonly IntPtr NativeFieldInfoPtr_maxBufferSize;

			// Token: 0x040000B3 RID: 179
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000B4 RID: 180
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000B5 RID: 181
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000013 RID: 19
		[ObfuscatedName("System.Net.Http.HttpContent/<ReadAsStreamAsync>d__18")]
		public sealed class _ReadAsStreamAsync_d__18 : ValueType
		{
			// Token: 0x0600012A RID: 298 RVA: 0x0000719C File Offset: 0x0000539C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128177, XrefRangeEnd = 1128201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._ReadAsStreamAsync_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600012B RID: 299 RVA: 0x000071E4 File Offset: 0x000053E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128201, XrefRangeEnd = 1128207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._ReadAsStreamAsync_d__18.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600012C RID: 300 RVA: 0x00007244 File Offset: 0x00005444
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAsStreamAsync_d__18()
			{
				Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "<ReadAsStreamAsync>d__18");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr);
				HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr, "<>1__state");
				HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr, "<>t__builder");
				HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr_field_Public_HttpContent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr, "<>4__this");
				HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr, "<>u__1");
				HttpContent._ReadAsStreamAsync_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr, 100663388);
				HttpContent._ReadAsStreamAsync_d__18.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr, 100663389);
			}

			// Token: 0x0600012D RID: 301 RVA: 0x0000408F File Offset: 0x0000228F
			public _ReadAsStreamAsync_d__18(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600012E RID: 302 RVA: 0x000072E7 File Offset: 0x000054E7
			public _ReadAsStreamAsync_d__18()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContent._ReadAsStreamAsync_d__18>.NativeClassPtr))
			{
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x0600012F RID: 303 RVA: 0x000072FC File Offset: 0x000054FC
			// (set) Token: 0x06000130 RID: 304 RVA: 0x00007324 File Offset: 0x00005524
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x06000131 RID: 305 RVA: 0x00007348 File Offset: 0x00005548
			// (set) Token: 0x06000132 RID: 306 RVA: 0x0000737C File Offset: 0x0000557C
			public unsafe AsyncTaskMethodBuilder<Stream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000133 RID: 307 RVA: 0x000073A4 File Offset: 0x000055A4
			// (set) Token: 0x06000134 RID: 308 RVA: 0x000073D8 File Offset: 0x000055D8
			public unsafe HttpContent field_Public_HttpContent_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr_field_Public_HttpContent_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr_field_Public_HttpContent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000135 RID: 309 RVA: 0x00007400 File Offset: 0x00005600
			// (set) Token: 0x06000136 RID: 310 RVA: 0x00007434 File Offset: 0x00005634
			public unsafe ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStreamAsync_d__18.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000B6 RID: 182
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000B7 RID: 183
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000B8 RID: 184
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpContent_0;

			// Token: 0x040000B9 RID: 185
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000BA RID: 186
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000BB RID: 187
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000014 RID: 20
		[ObfuscatedName("System.Net.Http.HttpContent/<ReadAsStringAsync>d__20")]
		public sealed class _ReadAsStringAsync_d__20 : ValueType
		{
			// Token: 0x06000137 RID: 311 RVA: 0x0000745C File Offset: 0x0000565C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128207, XrefRangeEnd = 1128236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._ReadAsStringAsync_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000138 RID: 312 RVA: 0x000074A4 File Offset: 0x000056A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128236, XrefRangeEnd = 1128242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpContent._ReadAsStringAsync_d__20.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000139 RID: 313 RVA: 0x00007504 File Offset: 0x00005704
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAsStringAsync_d__20()
			{
				Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HttpContent>.NativeClassPtr, "<ReadAsStringAsync>d__20");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr);
				HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr, "<>1__state");
				HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr, "<>t__builder");
				HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr_field_Public_HttpContent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr, "<>4__this");
				HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr, "<>u__1");
				HttpContent._ReadAsStringAsync_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr, 100663390);
				HttpContent._ReadAsStringAsync_d__20.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr, 100663391);
			}

			// Token: 0x0600013A RID: 314 RVA: 0x0000408F File Offset: 0x0000228F
			public _ReadAsStringAsync_d__20(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600013B RID: 315 RVA: 0x000075A7 File Offset: 0x000057A7
			public _ReadAsStringAsync_d__20()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpContent._ReadAsStringAsync_d__20>.NativeClassPtr))
			{
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x0600013C RID: 316 RVA: 0x000075BC File Offset: 0x000057BC
			// (set) Token: 0x0600013D RID: 317 RVA: 0x000075E4 File Offset: 0x000057E4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x0600013E RID: 318 RVA: 0x00007608 File Offset: 0x00005808
			// (set) Token: 0x0600013F RID: 319 RVA: 0x0000763C File Offset: 0x0000583C
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000140 RID: 320 RVA: 0x00007664 File Offset: 0x00005864
			// (set) Token: 0x06000141 RID: 321 RVA: 0x00007698 File Offset: 0x00005898
			public unsafe HttpContent field_Public_HttpContent_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr_field_Public_HttpContent_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpContent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr_field_Public_HttpContent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x06000142 RID: 322 RVA: 0x000076C0 File Offset: 0x000058C0
			// (set) Token: 0x06000143 RID: 323 RVA: 0x000076F2 File Offset: 0x000058F2
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpContent._ReadAsStringAsync_d__20.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040000BC RID: 188
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000BD RID: 189
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000BE RID: 190
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HttpContent_0;

			// Token: 0x040000BF RID: 191
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
