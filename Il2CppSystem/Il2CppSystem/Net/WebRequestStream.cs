using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x02000226 RID: 550
	public class WebRequestStream : WebConnectionStream
	{
		// Token: 0x0600211A RID: 8474 RVA: 0x000A64F0 File Offset: 0x000A46F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601376, XrefRangeEnd = 601392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebRequestStream(WebConnection connection, WebOperation operation, Stream stream, WebConnectionTunnel tunnel)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(connection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operation);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tunnel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr__ctor_Public_Void_WebConnection_WebOperation_Stream_WebConnectionTunnel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x000A659C File Offset: 0x000A479C
		public unsafe Stream InnerStream
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_get_InnerStream_Internal_get_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x0600211C RID: 8476 RVA: 0x000A65F4 File Offset: 0x000A47F4
		public unsafe bool KeepAlive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x000A6644 File Offset: 0x000A4844
		public unsafe override bool CanRead
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequestStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x0600211E RID: 8478 RVA: 0x000A66A0 File Offset: 0x000A48A0
		public unsafe override bool CanWrite
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequestStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x000A66FC File Offset: 0x000A48FC
		public unsafe bool HasWriteBuffer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_get_HasWriteBuffer_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x000A674C File Offset: 0x000A494C
		public unsafe int WriteBufferLength
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 601392, RefRangeEnd = 601393, XrefRangeStart = 601392, XrefRangeEnd = 601392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_get_WriteBufferLength_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x000A679C File Offset: 0x000A499C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601393, XrefRangeEnd = 601397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferOffsetSize GetWriteBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_GetWriteBuffer_Internal_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr3) : null;
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x000A67F4 File Offset: 0x000A49F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 601408, RefRangeEnd = 601410, XrefRangeStart = 601397, XrefRangeEnd = 601408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task FinishWriting(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_FinishWriting_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x000A6868 File Offset: 0x000A4A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601410, XrefRangeEnd = 601434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task WriteAsync(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequestStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x000A6924 File Offset: 0x000A4B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601434, XrefRangeEnd = 601447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteAsyncInner(Il2CppStructArray<byte> buffer, int offset, int size, WebCompletionSource completion, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(completion);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_WriteAsyncInner_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_WebCompletionSource_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000A69EC File Offset: 0x000A4BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601447, XrefRangeEnd = 601459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ProcessWrite(Il2CppStructArray<byte> buffer, int offset, int size, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_ProcessWrite_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x000A6A9C File Offset: 0x000A4C9C
		[CallerCount(0)]
		public unsafe void CheckWriteOverflow(long contentLength, long totalWritten, long size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref contentLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalWritten;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_CheckWriteOverflow_Private_Void_Int64_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000A6B18 File Offset: 0x000A4D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601459, XrefRangeEnd = 601470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task Initialize(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_Initialize_Internal_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x000A6B8C File Offset: 0x000A4D8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 601481, RefRangeEnd = 601483, XrefRangeStart = 601470, XrefRangeEnd = 601481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SetHeadersAsync(bool setInternalLength, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref setInternalLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_SetHeadersAsync_Private_Task_Boolean_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000A6C14 File Offset: 0x000A4E14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 601494, RefRangeEnd = 601495, XrefRangeStart = 601483, XrefRangeEnd = 601494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteRequestAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_WriteRequestAsync_Internal_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000A6C88 File Offset: 0x000A4E88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 601506, RefRangeEnd = 601508, XrefRangeStart = 601495, XrefRangeEnd = 601506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteChunkTrailer_inner(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_WriteChunkTrailer_inner_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000A6CFC File Offset: 0x000A4EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601508, XrefRangeEnd = 601518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteChunkTrailer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_WriteChunkTrailer_Private_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000A6D54 File Offset: 0x000A4F54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 601519, RefRangeEnd = 601520, XrefRangeStart = 601518, XrefRangeEnd = 601519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void KillBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream.NativeMethodInfoPtr_KillBuffer_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x000A6D98 File Offset: 0x000A4F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601520, XrefRangeEnd = 601533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<int> ReadAsync(Il2CppStructArray<byte> buffer, int offset, int size, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequestStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000A6E54 File Offset: 0x000A5054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601533, XrefRangeEnd = 601539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool TryReadFromBufferedContent(Il2CppStructArray<byte> buffer, int offset, int count, out int result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequestStream.NativeMethodInfoPtr_TryReadFromBufferedContent_Protected_Virtual_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000A6F00 File Offset: 0x000A5100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601539, XrefRangeEnd = 601543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close_internal(ref bool disposed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &disposed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebRequestStream.NativeMethodInfoPtr_Close_internal_Protected_Virtual_Void_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x000A6F60 File Offset: 0x000A5160
		// Note: this type is marked as 'beforefieldinit'.
		static WebRequestStream()
		{
			Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebRequestStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr);
			WebRequestStream.NativeFieldInfoPtr_crlf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "crlf");
			WebRequestStream.NativeFieldInfoPtr_writeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "writeBuffer");
			WebRequestStream.NativeFieldInfoPtr_requestWritten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "requestWritten");
			WebRequestStream.NativeFieldInfoPtr_allowBuffering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "allowBuffering");
			WebRequestStream.NativeFieldInfoPtr_sendChunked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "sendChunked");
			WebRequestStream.NativeFieldInfoPtr_pendingWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "pendingWrite");
			WebRequestStream.NativeFieldInfoPtr_totalWritten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "totalWritten");
			WebRequestStream.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "headers");
			WebRequestStream.NativeFieldInfoPtr_headersSent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "headersSent");
			WebRequestStream.NativeFieldInfoPtr_completeRequestWritten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "completeRequestWritten");
			WebRequestStream.NativeFieldInfoPtr_chunkTrailerWritten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "chunkTrailerWritten");
			WebRequestStream.NativeFieldInfoPtr_field_Private_Stream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<InnerStream>k__BackingField");
			WebRequestStream.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<KeepAlive>k__BackingField");
			WebRequestStream.NativeMethodInfoPtr__ctor_Public_Void_WebConnection_WebOperation_Stream_WebConnectionTunnel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667316);
			WebRequestStream.NativeMethodInfoPtr_get_InnerStream_Internal_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667317);
			WebRequestStream.NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667318);
			WebRequestStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667319);
			WebRequestStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667320);
			WebRequestStream.NativeMethodInfoPtr_get_HasWriteBuffer_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667321);
			WebRequestStream.NativeMethodInfoPtr_get_WriteBufferLength_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667322);
			WebRequestStream.NativeMethodInfoPtr_GetWriteBuffer_Internal_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667323);
			WebRequestStream.NativeMethodInfoPtr_FinishWriting_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667324);
			WebRequestStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667325);
			WebRequestStream.NativeMethodInfoPtr_WriteAsyncInner_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_WebCompletionSource_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667326);
			WebRequestStream.NativeMethodInfoPtr_ProcessWrite_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667327);
			WebRequestStream.NativeMethodInfoPtr_CheckWriteOverflow_Private_Void_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667328);
			WebRequestStream.NativeMethodInfoPtr_Initialize_Internal_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667329);
			WebRequestStream.NativeMethodInfoPtr_SetHeadersAsync_Private_Task_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667330);
			WebRequestStream.NativeMethodInfoPtr_WriteRequestAsync_Internal_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667331);
			WebRequestStream.NativeMethodInfoPtr_WriteChunkTrailer_inner_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667332);
			WebRequestStream.NativeMethodInfoPtr_WriteChunkTrailer_Private_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667333);
			WebRequestStream.NativeMethodInfoPtr_KillBuffer_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667334);
			WebRequestStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667335);
			WebRequestStream.NativeMethodInfoPtr_TryReadFromBufferedContent_Protected_Virtual_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667336);
			WebRequestStream.NativeMethodInfoPtr_Close_internal_Protected_Virtual_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, 100667337);
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x000A724C File Offset: 0x000A544C
		public WebRequestStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x000A7258 File Offset: 0x000A5458
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x000A7283 File Offset: 0x000A5483
		public unsafe static Il2CppStructArray<byte> crlf
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebRequestStream.NativeFieldInfoPtr_crlf, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebRequestStream.NativeFieldInfoPtr_crlf, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x000A7298 File Offset: 0x000A5498
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x000A72CC File Offset: 0x000A54CC
		public unsafe MemoryStream writeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_writeBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_writeBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x000A72F4 File Offset: 0x000A54F4
		// (set) Token: 0x06002137 RID: 8503 RVA: 0x000A731C File Offset: 0x000A551C
		public unsafe bool requestWritten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_requestWritten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_requestWritten)) = value;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x000A7340 File Offset: 0x000A5540
		// (set) Token: 0x06002139 RID: 8505 RVA: 0x000A7368 File Offset: 0x000A5568
		public unsafe bool allowBuffering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_allowBuffering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_allowBuffering)) = value;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x000A738C File Offset: 0x000A558C
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x000A73B4 File Offset: 0x000A55B4
		public unsafe bool sendChunked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_sendChunked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_sendChunked)) = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x000A73D8 File Offset: 0x000A55D8
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x000A740C File Offset: 0x000A560C
		public unsafe WebCompletionSource pendingWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_pendingWrite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_pendingWrite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x000A7434 File Offset: 0x000A5634
		// (set) Token: 0x0600213F RID: 8511 RVA: 0x000A745C File Offset: 0x000A565C
		public unsafe long totalWritten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_totalWritten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_totalWritten)) = value;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x000A7480 File Offset: 0x000A5680
		// (set) Token: 0x06002141 RID: 8513 RVA: 0x000A74B4 File Offset: 0x000A56B4
		public unsafe Il2CppStructArray<byte> headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x000A74DC File Offset: 0x000A56DC
		// (set) Token: 0x06002143 RID: 8515 RVA: 0x000A7504 File Offset: 0x000A5704
		public unsafe bool headersSent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_headersSent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_headersSent)) = value;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x000A7528 File Offset: 0x000A5728
		// (set) Token: 0x06002145 RID: 8517 RVA: 0x000A7550 File Offset: 0x000A5750
		public unsafe int completeRequestWritten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_completeRequestWritten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_completeRequestWritten)) = value;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x000A7574 File Offset: 0x000A5774
		// (set) Token: 0x06002147 RID: 8519 RVA: 0x000A759C File Offset: 0x000A579C
		public unsafe int chunkTrailerWritten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_chunkTrailerWritten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_chunkTrailerWritten)) = value;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x000A75C0 File Offset: 0x000A57C0
		// (set) Token: 0x06002149 RID: 8521 RVA: 0x000A75F4 File Offset: 0x000A57F4
		public unsafe Stream field_Private_Stream_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_field_Private_Stream_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_field_Private_Stream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x000A761C File Offset: 0x000A581C
		// (set) Token: 0x0600214B RID: 8523 RVA: 0x000A7644 File Offset: 0x000A5844
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04001A2E RID: 6702
		private static readonly IntPtr NativeFieldInfoPtr_crlf;

		// Token: 0x04001A2F RID: 6703
		private static readonly IntPtr NativeFieldInfoPtr_writeBuffer;

		// Token: 0x04001A30 RID: 6704
		private static readonly IntPtr NativeFieldInfoPtr_requestWritten;

		// Token: 0x04001A31 RID: 6705
		private static readonly IntPtr NativeFieldInfoPtr_allowBuffering;

		// Token: 0x04001A32 RID: 6706
		private static readonly IntPtr NativeFieldInfoPtr_sendChunked;

		// Token: 0x04001A33 RID: 6707
		private static readonly IntPtr NativeFieldInfoPtr_pendingWrite;

		// Token: 0x04001A34 RID: 6708
		private static readonly IntPtr NativeFieldInfoPtr_totalWritten;

		// Token: 0x04001A35 RID: 6709
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x04001A36 RID: 6710
		private static readonly IntPtr NativeFieldInfoPtr_headersSent;

		// Token: 0x04001A37 RID: 6711
		private static readonly IntPtr NativeFieldInfoPtr_completeRequestWritten;

		// Token: 0x04001A38 RID: 6712
		private static readonly IntPtr NativeFieldInfoPtr_chunkTrailerWritten;

		// Token: 0x04001A39 RID: 6713
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Stream_0;

		// Token: 0x04001A3A RID: 6714
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001A3B RID: 6715
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WebConnection_WebOperation_Stream_WebConnectionTunnel_0;

		// Token: 0x04001A3C RID: 6716
		private static readonly IntPtr NativeMethodInfoPtr_get_InnerStream_Internal_get_Stream_0;

		// Token: 0x04001A3D RID: 6717
		private static readonly IntPtr NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0;

		// Token: 0x04001A3E RID: 6718
		private static readonly IntPtr NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0;

		// Token: 0x04001A3F RID: 6719
		private static readonly IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0;

		// Token: 0x04001A40 RID: 6720
		private static readonly IntPtr NativeMethodInfoPtr_get_HasWriteBuffer_Internal_get_Boolean_0;

		// Token: 0x04001A41 RID: 6721
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteBufferLength_Internal_get_Int32_0;

		// Token: 0x04001A42 RID: 6722
		private static readonly IntPtr NativeMethodInfoPtr_GetWriteBuffer_Internal_BufferOffsetSize_0;

		// Token: 0x04001A43 RID: 6723
		private static readonly IntPtr NativeMethodInfoPtr_FinishWriting_Private_Task_CancellationToken_0;

		// Token: 0x04001A44 RID: 6724
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04001A45 RID: 6725
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsyncInner_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_WebCompletionSource_CancellationToken_0;

		// Token: 0x04001A46 RID: 6726
		private static readonly IntPtr NativeMethodInfoPtr_ProcessWrite_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04001A47 RID: 6727
		private static readonly IntPtr NativeMethodInfoPtr_CheckWriteOverflow_Private_Void_Int64_Int64_Int64_0;

		// Token: 0x04001A48 RID: 6728
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Internal_Task_CancellationToken_0;

		// Token: 0x04001A49 RID: 6729
		private static readonly IntPtr NativeMethodInfoPtr_SetHeadersAsync_Private_Task_Boolean_CancellationToken_0;

		// Token: 0x04001A4A RID: 6730
		private static readonly IntPtr NativeMethodInfoPtr_WriteRequestAsync_Internal_Task_CancellationToken_0;

		// Token: 0x04001A4B RID: 6731
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunkTrailer_inner_Private_Task_CancellationToken_0;

		// Token: 0x04001A4C RID: 6732
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunkTrailer_Private_Task_0;

		// Token: 0x04001A4D RID: 6733
		private static readonly IntPtr NativeMethodInfoPtr_KillBuffer_Internal_Void_0;

		// Token: 0x04001A4E RID: 6734
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04001A4F RID: 6735
		private static readonly IntPtr NativeMethodInfoPtr_TryReadFromBufferedContent_Protected_Virtual_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0;

		// Token: 0x04001A50 RID: 6736
		private static readonly IntPtr NativeMethodInfoPtr_Close_internal_Protected_Virtual_Void_byref_Boolean_0;

		// Token: 0x02000227 RID: 551
		[ObfuscatedName("System.Net.WebRequestStream/<FinishWriting>d__31")]
		public sealed class _FinishWriting_d__31 : ValueType
		{
			// Token: 0x0600214C RID: 8524 RVA: 0x000A7668 File Offset: 0x000A5868
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601028, XrefRangeEnd = 601051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._FinishWriting_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600214D RID: 8525 RVA: 0x000A76B0 File Offset: 0x000A58B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601051, XrefRangeEnd = 601055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._FinishWriting_d__31.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600214E RID: 8526 RVA: 0x000A7710 File Offset: 0x000A5910
			// Note: this type is marked as 'beforefieldinit'.
			static _FinishWriting_d__31()
			{
				Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<FinishWriting>d__31");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr);
				WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr, "<>1__state");
				WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr, "<>t__builder");
				WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr, "<>4__this");
				WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr, "cancellationToken");
				WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr, "<>u__1");
				WebRequestStream._FinishWriting_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr, 100667339);
				WebRequestStream._FinishWriting_d__31.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr, 100667340);
			}

			// Token: 0x0600214F RID: 8527 RVA: 0x000042F3 File Offset: 0x000024F3
			public _FinishWriting_d__31(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002150 RID: 8528 RVA: 0x000A77C7 File Offset: 0x000A59C7
			public _FinishWriting_d__31()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._FinishWriting_d__31>.NativeClassPtr))
			{
			}

			// Token: 0x17000A81 RID: 2689
			// (get) Token: 0x06002151 RID: 8529 RVA: 0x000A77DC File Offset: 0x000A59DC
			// (set) Token: 0x06002152 RID: 8530 RVA: 0x000A7804 File Offset: 0x000A5A04
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A82 RID: 2690
			// (get) Token: 0x06002153 RID: 8531 RVA: 0x000A7828 File Offset: 0x000A5A28
			// (set) Token: 0x06002154 RID: 8532 RVA: 0x000A785A File Offset: 0x000A5A5A
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A83 RID: 2691
			// (get) Token: 0x06002155 RID: 8533 RVA: 0x000A7890 File Offset: 0x000A5A90
			// (set) Token: 0x06002156 RID: 8534 RVA: 0x000A78C4 File Offset: 0x000A5AC4
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A84 RID: 2692
			// (get) Token: 0x06002157 RID: 8535 RVA: 0x000A78EC File Offset: 0x000A5AEC
			// (set) Token: 0x06002158 RID: 8536 RVA: 0x000A791E File Offset: 0x000A5B1E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A85 RID: 2693
			// (get) Token: 0x06002159 RID: 8537 RVA: 0x000A7954 File Offset: 0x000A5B54
			// (set) Token: 0x0600215A RID: 8538 RVA: 0x000A7986 File Offset: 0x000A5B86
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._FinishWriting_d__31.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A51 RID: 6737
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A52 RID: 6738
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A53 RID: 6739
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A54 RID: 6740
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001A55 RID: 6741
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A56 RID: 6742
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A57 RID: 6743
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000228 RID: 552
		[ObfuscatedName("System.Net.WebRequestStream/<WriteAsyncInner>d__33")]
		public sealed class _WriteAsyncInner_d__33 : ValueType
		{
			// Token: 0x0600215B RID: 8539 RVA: 0x000A79BC File Offset: 0x000A5BBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601055, XrefRangeEnd = 601093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteAsyncInner_d__33.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600215C RID: 8540 RVA: 0x000A7A04 File Offset: 0x000A5C04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601093, XrefRangeEnd = 601097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteAsyncInner_d__33.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600215D RID: 8541 RVA: 0x000A7A64 File Offset: 0x000A5C64
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteAsyncInner_d__33()
			{
				Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<WriteAsyncInner>d__33");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr);
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "<>1__state");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "<>t__builder");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "<>4__this");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "buffer");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "offset");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "size");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "cancellationToken");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_completion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "completion");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "<>u__1");
				WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, "<>u__2");
				WebRequestStream._WriteAsyncInner_d__33.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, 100667341);
				WebRequestStream._WriteAsyncInner_d__33.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr, 100667342);
			}

			// Token: 0x0600215E RID: 8542 RVA: 0x000042F3 File Offset: 0x000024F3
			public _WriteAsyncInner_d__33(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600215F RID: 8543 RVA: 0x000A7B7F File Offset: 0x000A5D7F
			public _WriteAsyncInner_d__33()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._WriteAsyncInner_d__33>.NativeClassPtr))
			{
			}

			// Token: 0x17000A86 RID: 2694
			// (get) Token: 0x06002160 RID: 8544 RVA: 0x000A7B94 File Offset: 0x000A5D94
			// (set) Token: 0x06002161 RID: 8545 RVA: 0x000A7BBC File Offset: 0x000A5DBC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A87 RID: 2695
			// (get) Token: 0x06002162 RID: 8546 RVA: 0x000A7BE0 File Offset: 0x000A5DE0
			// (set) Token: 0x06002163 RID: 8547 RVA: 0x000A7C12 File Offset: 0x000A5E12
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A88 RID: 2696
			// (get) Token: 0x06002164 RID: 8548 RVA: 0x000A7C48 File Offset: 0x000A5E48
			// (set) Token: 0x06002165 RID: 8549 RVA: 0x000A7C7C File Offset: 0x000A5E7C
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A89 RID: 2697
			// (get) Token: 0x06002166 RID: 8550 RVA: 0x000A7CA4 File Offset: 0x000A5EA4
			// (set) Token: 0x06002167 RID: 8551 RVA: 0x000A7CD8 File Offset: 0x000A5ED8
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A8A RID: 2698
			// (get) Token: 0x06002168 RID: 8552 RVA: 0x000A7D00 File Offset: 0x000A5F00
			// (set) Token: 0x06002169 RID: 8553 RVA: 0x000A7D28 File Offset: 0x000A5F28
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000A8B RID: 2699
			// (get) Token: 0x0600216A RID: 8554 RVA: 0x000A7D4C File Offset: 0x000A5F4C
			// (set) Token: 0x0600216B RID: 8555 RVA: 0x000A7D74 File Offset: 0x000A5F74
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x17000A8C RID: 2700
			// (get) Token: 0x0600216C RID: 8556 RVA: 0x000A7D98 File Offset: 0x000A5F98
			// (set) Token: 0x0600216D RID: 8557 RVA: 0x000A7DCA File Offset: 0x000A5FCA
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A8D RID: 2701
			// (get) Token: 0x0600216E RID: 8558 RVA: 0x000A7E00 File Offset: 0x000A6000
			// (set) Token: 0x0600216F RID: 8559 RVA: 0x000A7E34 File Offset: 0x000A6034
			public unsafe WebCompletionSource completion
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_completion);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr_completion), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A8E RID: 2702
			// (get) Token: 0x06002170 RID: 8560 RVA: 0x000A7E5C File Offset: 0x000A605C
			// (set) Token: 0x06002171 RID: 8561 RVA: 0x000A7E8E File Offset: 0x000A608E
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A8F RID: 2703
			// (get) Token: 0x06002172 RID: 8562 RVA: 0x000A7EC4 File Offset: 0x000A60C4
			// (set) Token: 0x06002173 RID: 8563 RVA: 0x000A7EF6 File Offset: 0x000A60F6
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteAsyncInner_d__33.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A58 RID: 6744
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A59 RID: 6745
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A5A RID: 6746
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A5B RID: 6747
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04001A5C RID: 6748
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04001A5D RID: 6749
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x04001A5E RID: 6750
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001A5F RID: 6751
			private static readonly IntPtr NativeFieldInfoPtr_completion;

			// Token: 0x04001A60 RID: 6752
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A61 RID: 6753
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001A62 RID: 6754
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A63 RID: 6755
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000229 RID: 553
		[ObfuscatedName("System.Net.WebRequestStream/<ProcessWrite>d__34")]
		public sealed class _ProcessWrite_d__34 : ValueType
		{
			// Token: 0x06002174 RID: 8564 RVA: 0x000A7F2C File Offset: 0x000A612C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601097, XrefRangeEnd = 601138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._ProcessWrite_d__34.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002175 RID: 8565 RVA: 0x000A7F74 File Offset: 0x000A6174
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601138, XrefRangeEnd = 601142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._ProcessWrite_d__34.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002176 RID: 8566 RVA: 0x000A7FD4 File Offset: 0x000A61D4
			// Note: this type is marked as 'beforefieldinit'.
			static _ProcessWrite_d__34()
			{
				Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<ProcessWrite>d__34");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr);
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "<>1__state");
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "<>t__builder");
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "<>4__this");
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "cancellationToken");
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "size");
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "buffer");
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "offset");
				WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, "<>u__1");
				WebRequestStream._ProcessWrite_d__34.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, 100667343);
				WebRequestStream._ProcessWrite_d__34.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr, 100667344);
			}

			// Token: 0x06002177 RID: 8567 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ProcessWrite_d__34(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002178 RID: 8568 RVA: 0x000A80C7 File Offset: 0x000A62C7
			public _ProcessWrite_d__34()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._ProcessWrite_d__34>.NativeClassPtr))
			{
			}

			// Token: 0x17000A90 RID: 2704
			// (get) Token: 0x06002179 RID: 8569 RVA: 0x000A80DC File Offset: 0x000A62DC
			// (set) Token: 0x0600217A RID: 8570 RVA: 0x000A8104 File Offset: 0x000A6304
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A91 RID: 2705
			// (get) Token: 0x0600217B RID: 8571 RVA: 0x000A8128 File Offset: 0x000A6328
			// (set) Token: 0x0600217C RID: 8572 RVA: 0x000A815A File Offset: 0x000A635A
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A92 RID: 2706
			// (get) Token: 0x0600217D RID: 8573 RVA: 0x000A8190 File Offset: 0x000A6390
			// (set) Token: 0x0600217E RID: 8574 RVA: 0x000A81C4 File Offset: 0x000A63C4
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A93 RID: 2707
			// (get) Token: 0x0600217F RID: 8575 RVA: 0x000A81EC File Offset: 0x000A63EC
			// (set) Token: 0x06002180 RID: 8576 RVA: 0x000A821E File Offset: 0x000A641E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A94 RID: 2708
			// (get) Token: 0x06002181 RID: 8577 RVA: 0x000A8254 File Offset: 0x000A6454
			// (set) Token: 0x06002182 RID: 8578 RVA: 0x000A827C File Offset: 0x000A647C
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x17000A95 RID: 2709
			// (get) Token: 0x06002183 RID: 8579 RVA: 0x000A82A0 File Offset: 0x000A64A0
			// (set) Token: 0x06002184 RID: 8580 RVA: 0x000A82D4 File Offset: 0x000A64D4
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A96 RID: 2710
			// (get) Token: 0x06002185 RID: 8581 RVA: 0x000A82FC File Offset: 0x000A64FC
			// (set) Token: 0x06002186 RID: 8582 RVA: 0x000A8324 File Offset: 0x000A6524
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000A97 RID: 2711
			// (get) Token: 0x06002187 RID: 8583 RVA: 0x000A8348 File Offset: 0x000A6548
			// (set) Token: 0x06002188 RID: 8584 RVA: 0x000A837A File Offset: 0x000A657A
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._ProcessWrite_d__34.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A64 RID: 6756
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A65 RID: 6757
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A66 RID: 6758
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A67 RID: 6759
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001A68 RID: 6760
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x04001A69 RID: 6761
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04001A6A RID: 6762
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04001A6B RID: 6763
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A6C RID: 6764
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A6D RID: 6765
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200022A RID: 554
		[ObfuscatedName("System.Net.WebRequestStream/<Initialize>d__36")]
		public sealed class _Initialize_d__36 : ValueType
		{
			// Token: 0x06002189 RID: 8585 RVA: 0x000A83B0 File Offset: 0x000A65B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601142, XrefRangeEnd = 601170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._Initialize_d__36.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600218A RID: 8586 RVA: 0x000A83F8 File Offset: 0x000A65F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601170, XrefRangeEnd = 601174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._Initialize_d__36.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600218B RID: 8587 RVA: 0x000A8458 File Offset: 0x000A6658
			// Note: this type is marked as 'beforefieldinit'.
			static _Initialize_d__36()
			{
				Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<Initialize>d__36");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr);
				WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, "<>1__state");
				WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, "<>t__builder");
				WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, "<>4__this");
				WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, "cancellationToken");
				WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, "<>u__1");
				WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, "<>u__2");
				WebRequestStream._Initialize_d__36.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, 100667345);
				WebRequestStream._Initialize_d__36.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr, 100667346);
			}

			// Token: 0x0600218C RID: 8588 RVA: 0x000042F3 File Offset: 0x000024F3
			public _Initialize_d__36(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600218D RID: 8589 RVA: 0x000A8523 File Offset: 0x000A6723
			public _Initialize_d__36()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._Initialize_d__36>.NativeClassPtr))
			{
			}

			// Token: 0x17000A98 RID: 2712
			// (get) Token: 0x0600218E RID: 8590 RVA: 0x000A8538 File Offset: 0x000A6738
			// (set) Token: 0x0600218F RID: 8591 RVA: 0x000A8560 File Offset: 0x000A6760
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A99 RID: 2713
			// (get) Token: 0x06002190 RID: 8592 RVA: 0x000A8584 File Offset: 0x000A6784
			// (set) Token: 0x06002191 RID: 8593 RVA: 0x000A85B6 File Offset: 0x000A67B6
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A9A RID: 2714
			// (get) Token: 0x06002192 RID: 8594 RVA: 0x000A85EC File Offset: 0x000A67EC
			// (set) Token: 0x06002193 RID: 8595 RVA: 0x000A8620 File Offset: 0x000A6820
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A9B RID: 2715
			// (get) Token: 0x06002194 RID: 8596 RVA: 0x000A8648 File Offset: 0x000A6848
			// (set) Token: 0x06002195 RID: 8597 RVA: 0x000A867A File Offset: 0x000A687A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A9C RID: 2716
			// (get) Token: 0x06002196 RID: 8598 RVA: 0x000A86B0 File Offset: 0x000A68B0
			// (set) Token: 0x06002197 RID: 8599 RVA: 0x000A86E2 File Offset: 0x000A68E2
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A9D RID: 2717
			// (get) Token: 0x06002198 RID: 8600 RVA: 0x000A8718 File Offset: 0x000A6918
			// (set) Token: 0x06002199 RID: 8601 RVA: 0x000A874A File Offset: 0x000A694A
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._Initialize_d__36.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A6E RID: 6766
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A6F RID: 6767
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A70 RID: 6768
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A71 RID: 6769
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001A72 RID: 6770
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A73 RID: 6771
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001A74 RID: 6772
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A75 RID: 6773
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200022B RID: 555
		[ObfuscatedName("System.Net.WebRequestStream/<SetHeadersAsync>d__37")]
		public sealed class _SetHeadersAsync_d__37 : ValueType
		{
			// Token: 0x0600219A RID: 8602 RVA: 0x000A8780 File Offset: 0x000A6980
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601174, XrefRangeEnd = 601225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._SetHeadersAsync_d__37.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600219B RID: 8603 RVA: 0x000A87C8 File Offset: 0x000A69C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601225, XrefRangeEnd = 601229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._SetHeadersAsync_d__37.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600219C RID: 8604 RVA: 0x000A8828 File Offset: 0x000A6A28
			// Note: this type is marked as 'beforefieldinit'.
			static _SetHeadersAsync_d__37()
			{
				Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<SetHeadersAsync>d__37");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr);
				WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, "<>1__state");
				WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, "<>t__builder");
				WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, "<>4__this");
				WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, "cancellationToken");
				WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_setInternalLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, "setInternalLength");
				WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, "<>u__1");
				WebRequestStream._SetHeadersAsync_d__37.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, 100667347);
				WebRequestStream._SetHeadersAsync_d__37.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr, 100667348);
			}

			// Token: 0x0600219D RID: 8605 RVA: 0x000042F3 File Offset: 0x000024F3
			public _SetHeadersAsync_d__37(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600219E RID: 8606 RVA: 0x000A88F3 File Offset: 0x000A6AF3
			public _SetHeadersAsync_d__37()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._SetHeadersAsync_d__37>.NativeClassPtr))
			{
			}

			// Token: 0x17000A9E RID: 2718
			// (get) Token: 0x0600219F RID: 8607 RVA: 0x000A8908 File Offset: 0x000A6B08
			// (set) Token: 0x060021A0 RID: 8608 RVA: 0x000A8930 File Offset: 0x000A6B30
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A9F RID: 2719
			// (get) Token: 0x060021A1 RID: 8609 RVA: 0x000A8954 File Offset: 0x000A6B54
			// (set) Token: 0x060021A2 RID: 8610 RVA: 0x000A8986 File Offset: 0x000A6B86
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AA0 RID: 2720
			// (get) Token: 0x060021A3 RID: 8611 RVA: 0x000A89BC File Offset: 0x000A6BBC
			// (set) Token: 0x060021A4 RID: 8612 RVA: 0x000A89F0 File Offset: 0x000A6BF0
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AA1 RID: 2721
			// (get) Token: 0x060021A5 RID: 8613 RVA: 0x000A8A18 File Offset: 0x000A6C18
			// (set) Token: 0x060021A6 RID: 8614 RVA: 0x000A8A4A File Offset: 0x000A6C4A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AA2 RID: 2722
			// (get) Token: 0x060021A7 RID: 8615 RVA: 0x000A8A80 File Offset: 0x000A6C80
			// (set) Token: 0x060021A8 RID: 8616 RVA: 0x000A8AA8 File Offset: 0x000A6CA8
			public unsafe bool setInternalLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_setInternalLength);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr_setInternalLength)) = value;
				}
			}

			// Token: 0x17000AA3 RID: 2723
			// (get) Token: 0x060021A9 RID: 8617 RVA: 0x000A8ACC File Offset: 0x000A6CCC
			// (set) Token: 0x060021AA RID: 8618 RVA: 0x000A8AFE File Offset: 0x000A6CFE
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._SetHeadersAsync_d__37.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A76 RID: 6774
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A77 RID: 6775
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A78 RID: 6776
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A79 RID: 6777
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001A7A RID: 6778
			private static readonly IntPtr NativeFieldInfoPtr_setInternalLength;

			// Token: 0x04001A7B RID: 6779
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A7C RID: 6780
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A7D RID: 6781
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200022C RID: 556
		[ObfuscatedName("System.Net.WebRequestStream/<WriteRequestAsync>d__38")]
		public sealed class _WriteRequestAsync_d__38 : ValueType
		{
			// Token: 0x060021AB RID: 8619 RVA: 0x000A8B34 File Offset: 0x000A6D34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601229, XrefRangeEnd = 601267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteRequestAsync_d__38.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060021AC RID: 8620 RVA: 0x000A8B7C File Offset: 0x000A6D7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601267, XrefRangeEnd = 601271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteRequestAsync_d__38.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060021AD RID: 8621 RVA: 0x000A8BDC File Offset: 0x000A6DDC
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteRequestAsync_d__38()
			{
				Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<WriteRequestAsync>d__38");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr);
				WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, "<>1__state");
				WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, "<>t__builder");
				WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, "<>4__this");
				WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, "cancellationToken");
				WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr__buffer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, "<buffer>5__2");
				WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, "<>u__1");
				WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, "<>u__2");
				WebRequestStream._WriteRequestAsync_d__38.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, 100667349);
				WebRequestStream._WriteRequestAsync_d__38.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr, 100667350);
			}

			// Token: 0x060021AE RID: 8622 RVA: 0x000042F3 File Offset: 0x000024F3
			public _WriteRequestAsync_d__38(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060021AF RID: 8623 RVA: 0x000A8CBB File Offset: 0x000A6EBB
			public _WriteRequestAsync_d__38()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._WriteRequestAsync_d__38>.NativeClassPtr))
			{
			}

			// Token: 0x17000AA4 RID: 2724
			// (get) Token: 0x060021B0 RID: 8624 RVA: 0x000A8CD0 File Offset: 0x000A6ED0
			// (set) Token: 0x060021B1 RID: 8625 RVA: 0x000A8CF8 File Offset: 0x000A6EF8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000AA5 RID: 2725
			// (get) Token: 0x060021B2 RID: 8626 RVA: 0x000A8D1C File Offset: 0x000A6F1C
			// (set) Token: 0x060021B3 RID: 8627 RVA: 0x000A8D4E File Offset: 0x000A6F4E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AA6 RID: 2726
			// (get) Token: 0x060021B4 RID: 8628 RVA: 0x000A8D84 File Offset: 0x000A6F84
			// (set) Token: 0x060021B5 RID: 8629 RVA: 0x000A8DB8 File Offset: 0x000A6FB8
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AA7 RID: 2727
			// (get) Token: 0x060021B6 RID: 8630 RVA: 0x000A8DE0 File Offset: 0x000A6FE0
			// (set) Token: 0x060021B7 RID: 8631 RVA: 0x000A8E12 File Offset: 0x000A7012
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AA8 RID: 2728
			// (get) Token: 0x060021B8 RID: 8632 RVA: 0x000A8E48 File Offset: 0x000A7048
			// (set) Token: 0x060021B9 RID: 8633 RVA: 0x000A8E7C File Offset: 0x000A707C
			public unsafe BufferOffsetSize _buffer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr__buffer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr__buffer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AA9 RID: 2729
			// (get) Token: 0x060021BA RID: 8634 RVA: 0x000A8EA4 File Offset: 0x000A70A4
			// (set) Token: 0x060021BB RID: 8635 RVA: 0x000A8ED6 File Offset: 0x000A70D6
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AAA RID: 2730
			// (get) Token: 0x060021BC RID: 8636 RVA: 0x000A8F0C File Offset: 0x000A710C
			// (set) Token: 0x060021BD RID: 8637 RVA: 0x000A8F3E File Offset: 0x000A713E
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteRequestAsync_d__38.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A7E RID: 6782
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A7F RID: 6783
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A80 RID: 6784
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A81 RID: 6785
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001A82 RID: 6786
			private static readonly IntPtr NativeFieldInfoPtr__buffer_5__2;

			// Token: 0x04001A83 RID: 6787
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A84 RID: 6788
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001A85 RID: 6789
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A86 RID: 6790
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200022D RID: 557
		[ObfuscatedName("System.Net.WebRequestStream/<WriteChunkTrailer_inner>d__39")]
		public sealed class _WriteChunkTrailer_inner_d__39 : ValueType
		{
			// Token: 0x060021BE RID: 8638 RVA: 0x000A8F74 File Offset: 0x000A7174
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601271, XrefRangeEnd = 601292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060021BF RID: 8639 RVA: 0x000A8FBC File Offset: 0x000A71BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601292, XrefRangeEnd = 601296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060021C0 RID: 8640 RVA: 0x000A901C File Offset: 0x000A721C
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteChunkTrailer_inner_d__39()
			{
				Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<WriteChunkTrailer_inner>d__39");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr);
				WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr, "<>1__state");
				WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr, "<>t__builder");
				WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr, "<>4__this");
				WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr, "cancellationToken");
				WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr, "<>u__1");
				WebRequestStream._WriteChunkTrailer_inner_d__39.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr, 100667351);
				WebRequestStream._WriteChunkTrailer_inner_d__39.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr, 100667352);
			}

			// Token: 0x060021C1 RID: 8641 RVA: 0x000042F3 File Offset: 0x000024F3
			public _WriteChunkTrailer_inner_d__39(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060021C2 RID: 8642 RVA: 0x000A90D3 File Offset: 0x000A72D3
			public _WriteChunkTrailer_inner_d__39()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_inner_d__39>.NativeClassPtr))
			{
			}

			// Token: 0x17000AAB RID: 2731
			// (get) Token: 0x060021C3 RID: 8643 RVA: 0x000A90E8 File Offset: 0x000A72E8
			// (set) Token: 0x060021C4 RID: 8644 RVA: 0x000A9110 File Offset: 0x000A7310
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000AAC RID: 2732
			// (get) Token: 0x060021C5 RID: 8645 RVA: 0x000A9134 File Offset: 0x000A7334
			// (set) Token: 0x060021C6 RID: 8646 RVA: 0x000A9166 File Offset: 0x000A7366
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AAD RID: 2733
			// (get) Token: 0x060021C7 RID: 8647 RVA: 0x000A919C File Offset: 0x000A739C
			// (set) Token: 0x060021C8 RID: 8648 RVA: 0x000A91D0 File Offset: 0x000A73D0
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AAE RID: 2734
			// (get) Token: 0x060021C9 RID: 8649 RVA: 0x000A91F8 File Offset: 0x000A73F8
			// (set) Token: 0x060021CA RID: 8650 RVA: 0x000A922A File Offset: 0x000A742A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AAF RID: 2735
			// (get) Token: 0x060021CB RID: 8651 RVA: 0x000A9260 File Offset: 0x000A7460
			// (set) Token: 0x060021CC RID: 8652 RVA: 0x000A9292 File Offset: 0x000A7492
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_inner_d__39.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A87 RID: 6791
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A88 RID: 6792
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A89 RID: 6793
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A8A RID: 6794
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001A8B RID: 6795
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A8C RID: 6796
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A8D RID: 6797
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200022E RID: 558
		[ObfuscatedName("System.Net.WebRequestStream/<WriteChunkTrailer>d__40")]
		public sealed class _WriteChunkTrailer_d__40 : ValueType
		{
			// Token: 0x060021CD RID: 8653 RVA: 0x000A92C8 File Offset: 0x000A74C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601296, XrefRangeEnd = 601372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteChunkTrailer_d__40.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060021CE RID: 8654 RVA: 0x000A9310 File Offset: 0x000A7510
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601372, XrefRangeEnd = 601376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestStream._WriteChunkTrailer_d__40.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060021CF RID: 8655 RVA: 0x000A9370 File Offset: 0x000A7570
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteChunkTrailer_d__40()
			{
				Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebRequestStream>.NativeClassPtr, "<WriteChunkTrailer>d__40");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr);
				WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, "<>1__state");
				WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, "<>t__builder");
				WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr_field_Public_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, "<>4__this");
				WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr__cts_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, "<cts>5__2");
				WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr__timeoutTask_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, "<timeoutTask>5__3");
				WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, "<>u__1");
				WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, "<>u__2");
				WebRequestStream._WriteChunkTrailer_d__40.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, 100667353);
				WebRequestStream._WriteChunkTrailer_d__40.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr, 100667354);
			}

			// Token: 0x060021D0 RID: 8656 RVA: 0x000042F3 File Offset: 0x000024F3
			public _WriteChunkTrailer_d__40(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060021D1 RID: 8657 RVA: 0x000A944F File Offset: 0x000A764F
			public _WriteChunkTrailer_d__40()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestStream._WriteChunkTrailer_d__40>.NativeClassPtr))
			{
			}

			// Token: 0x17000AB0 RID: 2736
			// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000A9464 File Offset: 0x000A7664
			// (set) Token: 0x060021D3 RID: 8659 RVA: 0x000A948C File Offset: 0x000A768C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000AB1 RID: 2737
			// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000A94B0 File Offset: 0x000A76B0
			// (set) Token: 0x060021D5 RID: 8661 RVA: 0x000A94E2 File Offset: 0x000A76E2
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AB2 RID: 2738
			// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000A9518 File Offset: 0x000A7718
			// (set) Token: 0x060021D7 RID: 8663 RVA: 0x000A954C File Offset: 0x000A774C
			public unsafe WebRequestStream field_Public_WebRequestStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr_field_Public_WebRequestStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr_field_Public_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AB3 RID: 2739
			// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000A9574 File Offset: 0x000A7774
			// (set) Token: 0x060021D9 RID: 8665 RVA: 0x000A95A8 File Offset: 0x000A77A8
			public unsafe CancellationTokenSource _cts_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr__cts_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr__cts_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AB4 RID: 2740
			// (get) Token: 0x060021DA RID: 8666 RVA: 0x000A95D0 File Offset: 0x000A77D0
			// (set) Token: 0x060021DB RID: 8667 RVA: 0x000A9604 File Offset: 0x000A7804
			public unsafe Task _timeoutTask_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr__timeoutTask_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr__timeoutTask_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AB5 RID: 2741
			// (get) Token: 0x060021DC RID: 8668 RVA: 0x000A962C File Offset: 0x000A782C
			// (set) Token: 0x060021DD RID: 8669 RVA: 0x000A9660 File Offset: 0x000A7860
			public unsafe ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AB6 RID: 2742
			// (get) Token: 0x060021DE RID: 8670 RVA: 0x000A9688 File Offset: 0x000A7888
			// (set) Token: 0x060021DF RID: 8671 RVA: 0x000A96BA File Offset: 0x000A78BA
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestStream._WriteChunkTrailer_d__40.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001A8E RID: 6798
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001A8F RID: 6799
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001A90 RID: 6800
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebRequestStream_0;

			// Token: 0x04001A91 RID: 6801
			private static readonly IntPtr NativeFieldInfoPtr__cts_5__2;

			// Token: 0x04001A92 RID: 6802
			private static readonly IntPtr NativeFieldInfoPtr__timeoutTask_5__3;

			// Token: 0x04001A93 RID: 6803
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001A94 RID: 6804
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001A95 RID: 6805
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001A96 RID: 6806
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
