using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.IO
{
	// Token: 0x02000788 RID: 1928
	public sealed class BufferedStream : Stream
	{
		// Token: 0x06005F49 RID: 24393 RVA: 0x00207278 File Offset: 0x00205478
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1371588, RefRangeEnd = 1371606, XrefRangeStart = 1371569, XrefRangeEnd = 1371588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SemaphoreSlim LazyEnsureAsyncActiveSemaphoreInitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_LazyEnsureAsyncActiveSemaphoreInitialized_Internal_SemaphoreSlim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr3) : null;
		}

		// Token: 0x06005F4A RID: 24394 RVA: 0x002072D0 File Offset: 0x002054D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371607, RefRangeEnd = 1371608, XrefRangeStart = 1371606, XrefRangeEnd = 1371607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferedStream(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F4B RID: 24395 RVA: 0x00207334 File Offset: 0x00205534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371617, RefRangeEnd = 1371618, XrefRangeStart = 1371608, XrefRangeEnd = 1371617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferedStream(Stream stream, int bufferSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F4C RID: 24396 RVA: 0x002073AC File Offset: 0x002055AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1371618, RefRangeEnd = 1371626, XrefRangeStart = 1371618, XrefRangeEnd = 1371618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureNotClosed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EnsureNotClosed_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F4D RID: 24397 RVA: 0x002073F0 File Offset: 0x002055F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1371626, RefRangeEnd = 1371630, XrefRangeStart = 1371626, XrefRangeEnd = 1371626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureCanSeek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EnsureCanSeek_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F4E RID: 24398 RVA: 0x00207434 File Offset: 0x00205634
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1371630, RefRangeEnd = 1371635, XrefRangeStart = 1371630, XrefRangeEnd = 1371630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureCanRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EnsureCanRead_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F4F RID: 24399 RVA: 0x00207478 File Offset: 0x00205678
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1371635, RefRangeEnd = 1371640, XrefRangeStart = 1371635, XrefRangeEnd = 1371635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureCanWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EnsureCanWrite_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F50 RID: 24400 RVA: 0x002074BC File Offset: 0x002056BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1371649, RefRangeEnd = 1371652, XrefRangeStart = 1371640, XrefRangeEnd = 1371649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureShadowBufferAllocated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EnsureShadowBufferAllocated_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F51 RID: 24401 RVA: 0x00207500 File Offset: 0x00205700
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1371656, RefRangeEnd = 1371658, XrefRangeStart = 1371652, XrefRangeEnd = 1371656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureBufferAllocated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EnsureBufferAllocated_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x06005F52 RID: 24402 RVA: 0x00207544 File Offset: 0x00205744
		public unsafe override bool CanRead
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x06005F53 RID: 24403 RVA: 0x00207594 File Offset: 0x00205794
		public unsafe override bool CanWrite
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x06005F54 RID: 24404 RVA: 0x002075E4 File Offset: 0x002057E4
		public unsafe override bool CanSeek
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x06005F55 RID: 24405 RVA: 0x00207634 File Offset: 0x00205834
		public unsafe override long Length
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371658, XrefRangeEnd = 1371666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x06005F56 RID: 24406 RVA: 0x00207684 File Offset: 0x00205884
		// (set) Token: 0x06005F57 RID: 24407 RVA: 0x002076D4 File Offset: 0x002058D4
		public unsafe override long Position
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371666, XrefRangeEnd = 1371667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371667, XrefRangeEnd = 1371679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005F58 RID: 24408 RVA: 0x00207728 File Offset: 0x00205928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371679, XrefRangeEnd = 1371686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F59 RID: 24409 RVA: 0x0020777C File Offset: 0x0020597C
		[CallerCount(0)]
		public unsafe override void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F5A RID: 24410 RVA: 0x002077C0 File Offset: 0x002059C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371686, XrefRangeEnd = 1371704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task FlushAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06005F5B RID: 24411 RVA: 0x00207834 File Offset: 0x00205A34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371704, XrefRangeEnd = 1371715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task FlushAsyncInternal(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_FlushAsyncInternal_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06005F5C RID: 24412 RVA: 0x002078A8 File Offset: 0x00205AA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371715, RefRangeEnd = 1371716, XrefRangeStart = 1371715, XrefRangeEnd = 1371715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_FlushRead_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F5D RID: 24413 RVA: 0x002078EC File Offset: 0x00205AEC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1371716, RefRangeEnd = 1371721, XrefRangeStart = 1371716, XrefRangeEnd = 1371716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearReadBufferBeforeWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ClearReadBufferBeforeWrite_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F5E RID: 24414 RVA: 0x00207930 File Offset: 0x00205B30
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1371722, RefRangeEnd = 1371726, XrefRangeStart = 1371721, XrefRangeEnd = 1371722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_FlushWrite_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F5F RID: 24415 RVA: 0x00207974 File Offset: 0x00205B74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1371737, RefRangeEnd = 1371740, XrefRangeStart = 1371726, XrefRangeEnd = 1371737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task FlushWriteAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_FlushWriteAsync_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06005F60 RID: 24416 RVA: 0x002079E8 File Offset: 0x00205BE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371741, RefRangeEnd = 1371742, XrefRangeStart = 1371740, XrefRangeEnd = 1371741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadFromBuffer(Il2CppStructArray<byte> array, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005F61 RID: 24417 RVA: 0x00207A78 File Offset: 0x00205C78
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1371754, RefRangeEnd = 1371759, XrefRangeStart = 1371742, XrefRangeEnd = 1371754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadFromBuffer(Span<byte> destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Span_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F62 RID: 24418 RVA: 0x00207AE4 File Offset: 0x00205CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371764, RefRangeEnd = 1371765, XrefRangeStart = 1371759, XrefRangeEnd = 1371764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadFromBuffer(Il2CppStructArray<byte> array, int offset, int count, out Exception error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			error = ((intPtr4 == 0) ? null : new Exception(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06005F63 RID: 24419 RVA: 0x00207BA0 File Offset: 0x00205DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371765, XrefRangeEnd = 1371773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read(Il2CppStructArray<byte> array, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005F64 RID: 24420 RVA: 0x00207C30 File Offset: 0x00205E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371773, XrefRangeEnd = 1371786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read(Span<byte> destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F65 RID: 24421 RVA: 0x00207C9C File Offset: 0x00205E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371786, XrefRangeEnd = 1371796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> LastSyncCompletedReadTask(int val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_LastSyncCompletedReadTask_Private_Task_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06005F66 RID: 24422 RVA: 0x00207D04 File Offset: 0x00205F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371796, XrefRangeEnd = 1371829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<int> ReadAsync(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06005F67 RID: 24423 RVA: 0x00207DB4 File Offset: 0x00205FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371829, XrefRangeEnd = 1371867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask<int>(intPtr);
		}

		// Token: 0x06005F68 RID: 24424 RVA: 0x00207E38 File Offset: 0x00206038
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371884, RefRangeEnd = 1371885, XrefRangeStart = 1371867, XrefRangeEnd = 1371884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask<int> ReadFromUnderlyingStreamAsync(Memory<byte> buffer, CancellationToken cancellationToken, int bytesAlreadySatisfied, Task semaphoreLockTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bytesAlreadySatisfied;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(semaphoreLockTask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadFromUnderlyingStreamAsync_Private_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_Int32_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask<int>(intPtr);
		}

		// Token: 0x06005F69 RID: 24425 RVA: 0x00207EE8 File Offset: 0x002060E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371885, XrefRangeEnd = 1371890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IAsyncResult BeginRead(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06005F6A RID: 24426 RVA: 0x00207FAC File Offset: 0x002061AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371890, XrefRangeEnd = 1371893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int EndRead(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F6B RID: 24427 RVA: 0x00208014 File Offset: 0x00206214
		[CallerCount(0)]
		public unsafe override int ReadByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005F6C RID: 24428 RVA: 0x00208064 File Offset: 0x00206264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371893, XrefRangeEnd = 1371898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadByteSlow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_ReadByteSlow_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005F6D RID: 24429 RVA: 0x002080B4 File Offset: 0x002062B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371898, XrefRangeEnd = 1371907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteToBuffer(Il2CppStructArray<byte> array, ref int offset, ref int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_WriteToBuffer_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F6E RID: 24430 RVA: 0x00208138 File Offset: 0x00206338
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1371928, RefRangeEnd = 1371931, XrefRangeStart = 1371907, XrefRangeEnd = 1371928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int WriteToBuffer(ReadOnlySpan<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_WriteToBuffer_Private_Int32_ReadOnlySpan_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F6F RID: 24431 RVA: 0x002081A4 File Offset: 0x002063A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371931, XrefRangeEnd = 1371938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(Il2CppStructArray<byte> array, int offset, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F70 RID: 24432 RVA: 0x00208224 File Offset: 0x00206424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371938, XrefRangeEnd = 1371953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(ReadOnlySpan<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x00208284 File Offset: 0x00206484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371953, XrefRangeEnd = 1371960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x00208334 File Offset: 0x00206534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371960, XrefRangeEnd = 1372003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask(intPtr);
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x002083B8 File Offset: 0x002065B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372003, XrefRangeEnd = 1372016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteToUnderlyingStreamAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken, Task semaphoreLockTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(semaphoreLockTask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_WriteToUnderlyingStreamAsync_Private_Task_ReadOnlyMemory_1_Byte_CancellationToken_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06005F74 RID: 24436 RVA: 0x00208460 File Offset: 0x00206660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372016, XrefRangeEnd = 1372021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IAsyncResult BeginWrite(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06005F75 RID: 24437 RVA: 0x00208524 File Offset: 0x00206724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void EndWrite(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F76 RID: 24438 RVA: 0x00208580 File Offset: 0x00206780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372021, XrefRangeEnd = 1372027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteByte(byte value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F77 RID: 24439 RVA: 0x002085D4 File Offset: 0x002067D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372027, XrefRangeEnd = 1372029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long Seek(long offset, SeekOrigin origin)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005F78 RID: 24440 RVA: 0x0020864C File Offset: 0x0020684C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372029, XrefRangeEnd = 1372041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetLength(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F79 RID: 24441 RVA: 0x002086A0 File Offset: 0x002068A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372041, XrefRangeEnd = 1372045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CopyTo(Stream destination, int bufferSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Stream_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F7A RID: 24442 RVA: 0x0020870C File Offset: 0x0020690C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372045, XrefRangeEnd = 1372069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_CopyToAsync_Public_Virtual_Task_Stream_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06005F7B RID: 24443 RVA: 0x002087AC File Offset: 0x002069AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372069, XrefRangeEnd = 1372081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task CopyToAsyncCore(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.NativeMethodInfoPtr_CopyToAsyncCore_Private_Task_Stream_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06005F7C RID: 24444 RVA: 0x0020884C File Offset: 0x00206A4C
		// Note: this type is marked as 'beforefieldinit'.
		static BufferedStream()
		{
			Il2CppClassPointerStore<BufferedStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "BufferedStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr);
			BufferedStream.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_stream");
			BufferedStream.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_buffer");
			BufferedStream.NativeFieldInfoPtr__bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_bufferSize");
			BufferedStream.NativeFieldInfoPtr__readPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_readPos");
			BufferedStream.NativeFieldInfoPtr__readLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_readLen");
			BufferedStream.NativeFieldInfoPtr__writePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_writePos");
			BufferedStream.NativeFieldInfoPtr__lastSyncCompletedReadTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_lastSyncCompletedReadTask");
			BufferedStream.NativeFieldInfoPtr__asyncActiveSemaphore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "_asyncActiveSemaphore");
			BufferedStream.NativeMethodInfoPtr_LazyEnsureAsyncActiveSemaphoreInitialized_Internal_SemaphoreSlim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676113);
			BufferedStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676114);
			BufferedStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676115);
			BufferedStream.NativeMethodInfoPtr_EnsureNotClosed_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676116);
			BufferedStream.NativeMethodInfoPtr_EnsureCanSeek_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676117);
			BufferedStream.NativeMethodInfoPtr_EnsureCanRead_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676118);
			BufferedStream.NativeMethodInfoPtr_EnsureCanWrite_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676119);
			BufferedStream.NativeMethodInfoPtr_EnsureShadowBufferAllocated_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676120);
			BufferedStream.NativeMethodInfoPtr_EnsureBufferAllocated_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676121);
			BufferedStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676122);
			BufferedStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676123);
			BufferedStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676124);
			BufferedStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676125);
			BufferedStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676126);
			BufferedStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676127);
			BufferedStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676128);
			BufferedStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676129);
			BufferedStream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676130);
			BufferedStream.NativeMethodInfoPtr_FlushAsyncInternal_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676131);
			BufferedStream.NativeMethodInfoPtr_FlushRead_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676132);
			BufferedStream.NativeMethodInfoPtr_ClearReadBufferBeforeWrite_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676133);
			BufferedStream.NativeMethodInfoPtr_FlushWrite_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676134);
			BufferedStream.NativeMethodInfoPtr_FlushWriteAsync_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676135);
			BufferedStream.NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676136);
			BufferedStream.NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676137);
			BufferedStream.NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676138);
			BufferedStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676139);
			BufferedStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676140);
			BufferedStream.NativeMethodInfoPtr_LastSyncCompletedReadTask_Private_Task_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676141);
			BufferedStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676142);
			BufferedStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676143);
			BufferedStream.NativeMethodInfoPtr_ReadFromUnderlyingStreamAsync_Private_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_Int32_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676144);
			BufferedStream.NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676145);
			BufferedStream.NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676146);
			BufferedStream.NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676147);
			BufferedStream.NativeMethodInfoPtr_ReadByteSlow_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676148);
			BufferedStream.NativeMethodInfoPtr_WriteToBuffer_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676149);
			BufferedStream.NativeMethodInfoPtr_WriteToBuffer_Private_Int32_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676150);
			BufferedStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676151);
			BufferedStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676152);
			BufferedStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676153);
			BufferedStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676154);
			BufferedStream.NativeMethodInfoPtr_WriteToUnderlyingStreamAsync_Private_Task_ReadOnlyMemory_1_Byte_CancellationToken_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676155);
			BufferedStream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676156);
			BufferedStream.NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676157);
			BufferedStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676158);
			BufferedStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676159);
			BufferedStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676160);
			BufferedStream.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676161);
			BufferedStream.NativeMethodInfoPtr_CopyToAsync_Public_Virtual_Task_Stream_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676162);
			BufferedStream.NativeMethodInfoPtr_CopyToAsyncCore_Private_Task_Stream_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, 100676163);
		}

		// Token: 0x06005F7D RID: 24445 RVA: 0x000FCE64 File Offset: 0x000FB064
		public BufferedStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x06005F7E RID: 24446 RVA: 0x00208D18 File Offset: 0x00206F18
		// (set) Token: 0x06005F7F RID: 24447 RVA: 0x00208D4C File Offset: 0x00206F4C
		public unsafe Stream _stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x06005F80 RID: 24448 RVA: 0x00208D74 File Offset: 0x00206F74
		// (set) Token: 0x06005F81 RID: 24449 RVA: 0x00208DA8 File Offset: 0x00206FA8
		public unsafe Il2CppStructArray<byte> _buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x06005F82 RID: 24450 RVA: 0x00208DD0 File Offset: 0x00206FD0
		// (set) Token: 0x06005F83 RID: 24451 RVA: 0x00208DF8 File Offset: 0x00206FF8
		public unsafe int _bufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__bufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__bufferSize)) = value;
			}
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x06005F84 RID: 24452 RVA: 0x00208E1C File Offset: 0x0020701C
		// (set) Token: 0x06005F85 RID: 24453 RVA: 0x00208E44 File Offset: 0x00207044
		public unsafe int _readPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__readPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__readPos)) = value;
			}
		}

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x06005F86 RID: 24454 RVA: 0x00208E68 File Offset: 0x00207068
		// (set) Token: 0x06005F87 RID: 24455 RVA: 0x00208E90 File Offset: 0x00207090
		public unsafe int _readLen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__readLen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__readLen)) = value;
			}
		}

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x06005F88 RID: 24456 RVA: 0x00208EB4 File Offset: 0x002070B4
		// (set) Token: 0x06005F89 RID: 24457 RVA: 0x00208EDC File Offset: 0x002070DC
		public unsafe int _writePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__writePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__writePos)) = value;
			}
		}

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x06005F8A RID: 24458 RVA: 0x00208F00 File Offset: 0x00207100
		// (set) Token: 0x06005F8B RID: 24459 RVA: 0x00208F34 File Offset: 0x00207134
		public unsafe Task<int> _lastSyncCompletedReadTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__lastSyncCompletedReadTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__lastSyncCompletedReadTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x06005F8C RID: 24460 RVA: 0x00208F5C File Offset: 0x0020715C
		// (set) Token: 0x06005F8D RID: 24461 RVA: 0x00208F90 File Offset: 0x00207190
		public new unsafe SemaphoreSlim _asyncActiveSemaphore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__asyncActiveSemaphore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream.NativeFieldInfoPtr__asyncActiveSemaphore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004F67 RID: 20327
		private static readonly IntPtr NativeFieldInfoPtr__stream;

		// Token: 0x04004F68 RID: 20328
		private static readonly IntPtr NativeFieldInfoPtr__buffer;

		// Token: 0x04004F69 RID: 20329
		private static readonly IntPtr NativeFieldInfoPtr__bufferSize;

		// Token: 0x04004F6A RID: 20330
		private static readonly IntPtr NativeFieldInfoPtr__readPos;

		// Token: 0x04004F6B RID: 20331
		private static readonly IntPtr NativeFieldInfoPtr__readLen;

		// Token: 0x04004F6C RID: 20332
		private static readonly IntPtr NativeFieldInfoPtr__writePos;

		// Token: 0x04004F6D RID: 20333
		private static readonly IntPtr NativeFieldInfoPtr__lastSyncCompletedReadTask;

		// Token: 0x04004F6E RID: 20334
		private static readonly IntPtr NativeFieldInfoPtr__asyncActiveSemaphore;

		// Token: 0x04004F6F RID: 20335
		private static readonly IntPtr NativeMethodInfoPtr_LazyEnsureAsyncActiveSemaphoreInitialized_Internal_SemaphoreSlim_0;

		// Token: 0x04004F70 RID: 20336
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x04004F71 RID: 20337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Int32_0;

		// Token: 0x04004F72 RID: 20338
		private static readonly IntPtr NativeMethodInfoPtr_EnsureNotClosed_Private_Void_0;

		// Token: 0x04004F73 RID: 20339
		private static readonly IntPtr NativeMethodInfoPtr_EnsureCanSeek_Private_Void_0;

		// Token: 0x04004F74 RID: 20340
		private static readonly IntPtr NativeMethodInfoPtr_EnsureCanRead_Private_Void_0;

		// Token: 0x04004F75 RID: 20341
		private static readonly IntPtr NativeMethodInfoPtr_EnsureCanWrite_Private_Void_0;

		// Token: 0x04004F76 RID: 20342
		private static readonly IntPtr NativeMethodInfoPtr_EnsureShadowBufferAllocated_Private_Void_0;

		// Token: 0x04004F77 RID: 20343
		private static readonly IntPtr NativeMethodInfoPtr_EnsureBufferAllocated_Private_Void_0;

		// Token: 0x04004F78 RID: 20344
		private static readonly IntPtr NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0;

		// Token: 0x04004F79 RID: 20345
		private static readonly IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0;

		// Token: 0x04004F7A RID: 20346
		private static readonly IntPtr NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0;

		// Token: 0x04004F7B RID: 20347
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0;

		// Token: 0x04004F7C RID: 20348
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0;

		// Token: 0x04004F7D RID: 20349
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0;

		// Token: 0x04004F7E RID: 20350
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04004F7F RID: 20351
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

		// Token: 0x04004F80 RID: 20352
		private static readonly IntPtr NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0;

		// Token: 0x04004F81 RID: 20353
		private static readonly IntPtr NativeMethodInfoPtr_FlushAsyncInternal_Private_Task_CancellationToken_0;

		// Token: 0x04004F82 RID: 20354
		private static readonly IntPtr NativeMethodInfoPtr_FlushRead_Private_Void_0;

		// Token: 0x04004F83 RID: 20355
		private static readonly IntPtr NativeMethodInfoPtr_ClearReadBufferBeforeWrite_Private_Void_0;

		// Token: 0x04004F84 RID: 20356
		private static readonly IntPtr NativeMethodInfoPtr_FlushWrite_Private_Void_0;

		// Token: 0x04004F85 RID: 20357
		private static readonly IntPtr NativeMethodInfoPtr_FlushWriteAsync_Private_Task_CancellationToken_0;

		// Token: 0x04004F86 RID: 20358
		private static readonly IntPtr NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04004F87 RID: 20359
		private static readonly IntPtr NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Span_1_Byte_0;

		// Token: 0x04004F88 RID: 20360
		private static readonly IntPtr NativeMethodInfoPtr_ReadFromBuffer_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_byref_Exception_0;

		// Token: 0x04004F89 RID: 20361
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04004F8A RID: 20362
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0;

		// Token: 0x04004F8B RID: 20363
		private static readonly IntPtr NativeMethodInfoPtr_LastSyncCompletedReadTask_Private_Task_1_Int32_Int32_0;

		// Token: 0x04004F8C RID: 20364
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04004F8D RID: 20365
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0;

		// Token: 0x04004F8E RID: 20366
		private static readonly IntPtr NativeMethodInfoPtr_ReadFromUnderlyingStreamAsync_Private_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_Int32_Task_0;

		// Token: 0x04004F8F RID: 20367
		private static readonly IntPtr NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x04004F90 RID: 20368
		private static readonly IntPtr NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0;

		// Token: 0x04004F91 RID: 20369
		private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0;

		// Token: 0x04004F92 RID: 20370
		private static readonly IntPtr NativeMethodInfoPtr_ReadByteSlow_Private_Int32_0;

		// Token: 0x04004F93 RID: 20371
		private static readonly IntPtr NativeMethodInfoPtr_WriteToBuffer_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_byref_Int32_0;

		// Token: 0x04004F94 RID: 20372
		private static readonly IntPtr NativeMethodInfoPtr_WriteToBuffer_Private_Int32_ReadOnlySpan_1_Byte_0;

		// Token: 0x04004F95 RID: 20373
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04004F96 RID: 20374
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0;

		// Token: 0x04004F97 RID: 20375
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04004F98 RID: 20376
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0;

		// Token: 0x04004F99 RID: 20377
		private static readonly IntPtr NativeMethodInfoPtr_WriteToUnderlyingStreamAsync_Private_Task_ReadOnlyMemory_1_Byte_CancellationToken_Task_0;

		// Token: 0x04004F9A RID: 20378
		private static readonly IntPtr NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x04004F9B RID: 20379
		private static readonly IntPtr NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0;

		// Token: 0x04004F9C RID: 20380
		private static readonly IntPtr NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0;

		// Token: 0x04004F9D RID: 20381
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0;

		// Token: 0x04004F9E RID: 20382
		private static readonly IntPtr NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0;

		// Token: 0x04004F9F RID: 20383
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Stream_Int32_0;

		// Token: 0x04004FA0 RID: 20384
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsync_Public_Virtual_Task_Stream_Int32_CancellationToken_0;

		// Token: 0x04004FA1 RID: 20385
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsyncCore_Private_Task_Stream_Int32_CancellationToken_0;

		// Token: 0x02000789 RID: 1929
		[ObfuscatedName("System.IO.BufferedStream/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique : Object
		{
			// Token: 0x06005F8E RID: 24462 RVA: 0x00208FB8 File Offset: 0x002071B8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005F8F RID: 24463 RVA: 0x00209004 File Offset: 0x00207204
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371170, XrefRangeEnd = 1371174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SemaphoreSlim _LazyEnsureAsyncActiveSemaphoreInitialized_b__10_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__LazyEnsureAsyncActiveSemaphoreInitialized_b__10_0_Internal_SemaphoreSlim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr3) : null;
			}

			// Token: 0x06005F90 RID: 24464 RVA: 0x0020905C File Offset: 0x0020725C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique()
			{
				Il2CppClassPointerStore<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr);
				BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, "<>9");
				BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, "<>9__10_0");
				BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, 100676165);
				BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__LazyEnsureAsyncActiveSemaphoreInitialized_b__10_0_Internal_SemaphoreSlim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, 100676166);
			}

			// Token: 0x06005F91 RID: 24465 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001836 RID: 6198
			// (get) Token: 0x06005F92 RID: 24466 RVA: 0x002090D8 File Offset: 0x002072D8
			// (set) Token: 0x06005F93 RID: 24467 RVA: 0x00209103 File Offset: 0x00207303
			public unsafe static BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001837 RID: 6199
			// (get) Token: 0x06005F94 RID: 24468 RVA: 0x00209118 File Offset: 0x00207318
			// (set) Token: 0x06005F95 RID: 24469 RVA: 0x00209143 File Offset: 0x00207343
			public unsafe static Func<SemaphoreSlim> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SemaphoreSlim>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BufferedStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004FA2 RID: 20386
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04004FA3 RID: 20387
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04004FA4 RID: 20388
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04004FA5 RID: 20389
			private static readonly IntPtr NativeMethodInfoPtr__LazyEnsureAsyncActiveSemaphoreInitialized_b__10_0_Internal_SemaphoreSlim_0;
		}

		// Token: 0x0200078A RID: 1930
		[ObfuscatedName("System.IO.BufferedStream/<FlushAsyncInternal>d__38")]
		public sealed class _FlushAsyncInternal_d__38 : ValueType
		{
			// Token: 0x06005F96 RID: 24470 RVA: 0x00209158 File Offset: 0x00207358
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371174, XrefRangeEnd = 1371232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._FlushAsyncInternal_d__38.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005F97 RID: 24471 RVA: 0x002091A0 File Offset: 0x002073A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371232, XrefRangeEnd = 1371236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._FlushAsyncInternal_d__38.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005F98 RID: 24472 RVA: 0x00209200 File Offset: 0x00207400
			// Note: this type is marked as 'beforefieldinit'.
			static _FlushAsyncInternal_d__38()
			{
				Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "<FlushAsyncInternal>d__38");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr);
				BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, "<>1__state");
				BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, "<>t__builder");
				BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_field_Public_BufferedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, "<>4__this");
				BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, "cancellationToken");
				BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr__sem_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, "<sem>5__2");
				BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, "<>u__1");
				BufferedStream._FlushAsyncInternal_d__38.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, 100676167);
				BufferedStream._FlushAsyncInternal_d__38.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr, 100676168);
			}

			// Token: 0x06005F99 RID: 24473 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _FlushAsyncInternal_d__38(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005F9A RID: 24474 RVA: 0x002092CB File Offset: 0x002074CB
			public _FlushAsyncInternal_d__38()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream._FlushAsyncInternal_d__38>.NativeClassPtr))
			{
			}

			// Token: 0x17001838 RID: 6200
			// (get) Token: 0x06005F9B RID: 24475 RVA: 0x002092E0 File Offset: 0x002074E0
			// (set) Token: 0x06005F9C RID: 24476 RVA: 0x00209308 File Offset: 0x00207508
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17001839 RID: 6201
			// (get) Token: 0x06005F9D RID: 24477 RVA: 0x0020932C File Offset: 0x0020752C
			// (set) Token: 0x06005F9E RID: 24478 RVA: 0x0020935E File Offset: 0x0020755E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700183A RID: 6202
			// (get) Token: 0x06005F9F RID: 24479 RVA: 0x00209394 File Offset: 0x00207594
			// (set) Token: 0x06005FA0 RID: 24480 RVA: 0x002093C8 File Offset: 0x002075C8
			public unsafe BufferedStream field_Public_BufferedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_field_Public_BufferedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_field_Public_BufferedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700183B RID: 6203
			// (get) Token: 0x06005FA1 RID: 24481 RVA: 0x002093F0 File Offset: 0x002075F0
			// (set) Token: 0x06005FA2 RID: 24482 RVA: 0x00209422 File Offset: 0x00207622
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700183C RID: 6204
			// (get) Token: 0x06005FA3 RID: 24483 RVA: 0x00209458 File Offset: 0x00207658
			// (set) Token: 0x06005FA4 RID: 24484 RVA: 0x0020948C File Offset: 0x0020768C
			public unsafe SemaphoreSlim _sem_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr__sem_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr__sem_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700183D RID: 6205
			// (get) Token: 0x06005FA5 RID: 24485 RVA: 0x002094B4 File Offset: 0x002076B4
			// (set) Token: 0x06005FA6 RID: 24486 RVA: 0x002094E6 File Offset: 0x002076E6
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushAsyncInternal_d__38.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004FA6 RID: 20390
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004FA7 RID: 20391
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004FA8 RID: 20392
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BufferedStream_0;

			// Token: 0x04004FA9 RID: 20393
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04004FAA RID: 20394
			private static readonly IntPtr NativeFieldInfoPtr__sem_5__2;

			// Token: 0x04004FAB RID: 20395
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004FAC RID: 20396
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004FAD RID: 20397
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200078B RID: 1931
		[ObfuscatedName("System.IO.BufferedStream/<FlushWriteAsync>d__42")]
		public sealed class _FlushWriteAsync_d__42 : ValueType
		{
			// Token: 0x06005FA7 RID: 24487 RVA: 0x0020951C File Offset: 0x0020771C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371236, XrefRangeEnd = 1371260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._FlushWriteAsync_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005FA8 RID: 24488 RVA: 0x00209564 File Offset: 0x00207764
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371260, XrefRangeEnd = 1371264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._FlushWriteAsync_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005FA9 RID: 24489 RVA: 0x002095C4 File Offset: 0x002077C4
			// Note: this type is marked as 'beforefieldinit'.
			static _FlushWriteAsync_d__42()
			{
				Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "<FlushWriteAsync>d__42");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr);
				BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, "<>1__state");
				BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, "<>t__builder");
				BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_field_Public_BufferedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, "<>4__this");
				BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, "cancellationToken");
				BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, "<>u__1");
				BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, "<>u__2");
				BufferedStream._FlushWriteAsync_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, 100676169);
				BufferedStream._FlushWriteAsync_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr, 100676170);
			}

			// Token: 0x06005FAA RID: 24490 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _FlushWriteAsync_d__42(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005FAB RID: 24491 RVA: 0x0020968F File Offset: 0x0020788F
			public _FlushWriteAsync_d__42()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream._FlushWriteAsync_d__42>.NativeClassPtr))
			{
			}

			// Token: 0x1700183E RID: 6206
			// (get) Token: 0x06005FAC RID: 24492 RVA: 0x002096A4 File Offset: 0x002078A4
			// (set) Token: 0x06005FAD RID: 24493 RVA: 0x002096CC File Offset: 0x002078CC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700183F RID: 6207
			// (get) Token: 0x06005FAE RID: 24494 RVA: 0x002096F0 File Offset: 0x002078F0
			// (set) Token: 0x06005FAF RID: 24495 RVA: 0x00209722 File Offset: 0x00207922
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001840 RID: 6208
			// (get) Token: 0x06005FB0 RID: 24496 RVA: 0x00209758 File Offset: 0x00207958
			// (set) Token: 0x06005FB1 RID: 24497 RVA: 0x0020978C File Offset: 0x0020798C
			public unsafe BufferedStream field_Public_BufferedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_field_Public_BufferedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_field_Public_BufferedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001841 RID: 6209
			// (get) Token: 0x06005FB2 RID: 24498 RVA: 0x002097B4 File Offset: 0x002079B4
			// (set) Token: 0x06005FB3 RID: 24499 RVA: 0x002097E6 File Offset: 0x002079E6
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001842 RID: 6210
			// (get) Token: 0x06005FB4 RID: 24500 RVA: 0x0020981C File Offset: 0x00207A1C
			// (set) Token: 0x06005FB5 RID: 24501 RVA: 0x0020984E File Offset: 0x00207A4E
			public ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___u__1);
					return new ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001843 RID: 6211
			// (get) Token: 0x06005FB6 RID: 24502 RVA: 0x00209884 File Offset: 0x00207A84
			// (set) Token: 0x06005FB7 RID: 24503 RVA: 0x002098B6 File Offset: 0x00207AB6
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._FlushWriteAsync_d__42.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004FAE RID: 20398
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004FAF RID: 20399
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004FB0 RID: 20400
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BufferedStream_0;

			// Token: 0x04004FB1 RID: 20401
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04004FB2 RID: 20402
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004FB3 RID: 20403
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04004FB4 RID: 20404
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004FB5 RID: 20405
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200078C RID: 1932
		[ObfuscatedName("System.IO.BufferedStream/<ReadFromUnderlyingStreamAsync>d__51")]
		public sealed class _ReadFromUnderlyingStreamAsync_d__51 : ValueType
		{
			// Token: 0x06005FB8 RID: 24504 RVA: 0x002098EC File Offset: 0x00207AEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371264, XrefRangeEnd = 1371358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005FB9 RID: 24505 RVA: 0x00209934 File Offset: 0x00207B34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371358, XrefRangeEnd = 1371361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005FBA RID: 24506 RVA: 0x00209994 File Offset: 0x00207B94
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadFromUnderlyingStreamAsync_d__51()
			{
				Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "<ReadFromUnderlyingStreamAsync>d__51");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr);
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "<>1__state");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "<>t__builder");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_semaphoreLockTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "semaphoreLockTask");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_field_Public_BufferedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "<>4__this");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "buffer");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_bytesAlreadySatisfied = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "bytesAlreadySatisfied");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "cancellationToken");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "<>u__1");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "<>7__wrap1");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, "<>u__2");
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, 100676171);
				BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr, 100676172);
			}

			// Token: 0x06005FBB RID: 24507 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadFromUnderlyingStreamAsync_d__51(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005FBC RID: 24508 RVA: 0x00209AAF File Offset: 0x00207CAF
			public _ReadFromUnderlyingStreamAsync_d__51()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream._ReadFromUnderlyingStreamAsync_d__51>.NativeClassPtr))
			{
			}

			// Token: 0x17001844 RID: 6212
			// (get) Token: 0x06005FBD RID: 24509 RVA: 0x00209AC4 File Offset: 0x00207CC4
			// (set) Token: 0x06005FBE RID: 24510 RVA: 0x00209AEC File Offset: 0x00207CEC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17001845 RID: 6213
			// (get) Token: 0x06005FBF RID: 24511 RVA: 0x00209B10 File Offset: 0x00207D10
			// (set) Token: 0x06005FC0 RID: 24512 RVA: 0x00209B42 File Offset: 0x00207D42
			public AsyncValueTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___t__builder);
					return new AsyncValueTaskMethodBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001846 RID: 6214
			// (get) Token: 0x06005FC1 RID: 24513 RVA: 0x00209B78 File Offset: 0x00207D78
			// (set) Token: 0x06005FC2 RID: 24514 RVA: 0x00209BAC File Offset: 0x00207DAC
			public unsafe Task semaphoreLockTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_semaphoreLockTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_semaphoreLockTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001847 RID: 6215
			// (get) Token: 0x06005FC3 RID: 24515 RVA: 0x00209BD4 File Offset: 0x00207DD4
			// (set) Token: 0x06005FC4 RID: 24516 RVA: 0x00209C08 File Offset: 0x00207E08
			public unsafe BufferedStream field_Public_BufferedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_field_Public_BufferedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_field_Public_BufferedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001848 RID: 6216
			// (get) Token: 0x06005FC5 RID: 24517 RVA: 0x00209C30 File Offset: 0x00207E30
			// (set) Token: 0x06005FC6 RID: 24518 RVA: 0x00209C62 File Offset: 0x00207E62
			public Memory<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_buffer);
					return new Memory<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Memory<byte>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_buffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Memory<byte>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001849 RID: 6217
			// (get) Token: 0x06005FC7 RID: 24519 RVA: 0x00209C98 File Offset: 0x00207E98
			// (set) Token: 0x06005FC8 RID: 24520 RVA: 0x00209CC0 File Offset: 0x00207EC0
			public unsafe int bytesAlreadySatisfied
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_bytesAlreadySatisfied);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_bytesAlreadySatisfied)) = value;
				}
			}

			// Token: 0x1700184A RID: 6218
			// (get) Token: 0x06005FC9 RID: 24521 RVA: 0x00209CE4 File Offset: 0x00207EE4
			// (set) Token: 0x06005FCA RID: 24522 RVA: 0x00209D16 File Offset: 0x00207F16
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700184B RID: 6219
			// (get) Token: 0x06005FCB RID: 24523 RVA: 0x00209D4C File Offset: 0x00207F4C
			// (set) Token: 0x06005FCC RID: 24524 RVA: 0x00209D7E File Offset: 0x00207F7E
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700184C RID: 6220
			// (get) Token: 0x06005FCD RID: 24525 RVA: 0x00209DB4 File Offset: 0x00207FB4
			// (set) Token: 0x06005FCE RID: 24526 RVA: 0x00209DDC File Offset: 0x00207FDC
			public unsafe int __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___7__wrap1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___7__wrap1)) = value;
				}
			}

			// Token: 0x1700184D RID: 6221
			// (get) Token: 0x06005FCF RID: 24527 RVA: 0x00209E00 File Offset: 0x00208000
			// (set) Token: 0x06005FD0 RID: 24528 RVA: 0x00209E32 File Offset: 0x00208032
			public ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___u__2);
					return new ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._ReadFromUnderlyingStreamAsync_d__51.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004FB6 RID: 20406
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004FB7 RID: 20407
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004FB8 RID: 20408
			private static readonly IntPtr NativeFieldInfoPtr_semaphoreLockTask;

			// Token: 0x04004FB9 RID: 20409
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BufferedStream_0;

			// Token: 0x04004FBA RID: 20410
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04004FBB RID: 20411
			private static readonly IntPtr NativeFieldInfoPtr_bytesAlreadySatisfied;

			// Token: 0x04004FBC RID: 20412
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04004FBD RID: 20413
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004FBE RID: 20414
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x04004FBF RID: 20415
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04004FC0 RID: 20416
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004FC1 RID: 20417
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200078D RID: 1933
		[ObfuscatedName("System.IO.BufferedStream/<WriteToUnderlyingStreamAsync>d__63")]
		public sealed class _WriteToUnderlyingStreamAsync_d__63 : ValueType
		{
			// Token: 0x06005FD1 RID: 24529 RVA: 0x00209E68 File Offset: 0x00208068
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371361, XrefRangeEnd = 1371497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005FD2 RID: 24530 RVA: 0x00209EB0 File Offset: 0x002080B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371497, XrefRangeEnd = 1371501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005FD3 RID: 24531 RVA: 0x00209F10 File Offset: 0x00208110
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteToUnderlyingStreamAsync_d__63()
			{
				Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "<WriteToUnderlyingStreamAsync>d__63");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr);
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "<>1__state");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "<>t__builder");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_semaphoreLockTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "semaphoreLockTask");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_field_Public_BufferedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "<>4__this");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "buffer");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "cancellationToken");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "<>u__1");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, "<>u__2");
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, 100676173);
				BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr, 100676174);
			}

			// Token: 0x06005FD4 RID: 24532 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _WriteToUnderlyingStreamAsync_d__63(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005FD5 RID: 24533 RVA: 0x0020A003 File Offset: 0x00208203
			public _WriteToUnderlyingStreamAsync_d__63()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream._WriteToUnderlyingStreamAsync_d__63>.NativeClassPtr))
			{
			}

			// Token: 0x1700184E RID: 6222
			// (get) Token: 0x06005FD6 RID: 24534 RVA: 0x0020A018 File Offset: 0x00208218
			// (set) Token: 0x06005FD7 RID: 24535 RVA: 0x0020A040 File Offset: 0x00208240
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700184F RID: 6223
			// (get) Token: 0x06005FD8 RID: 24536 RVA: 0x0020A064 File Offset: 0x00208264
			// (set) Token: 0x06005FD9 RID: 24537 RVA: 0x0020A096 File Offset: 0x00208296
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001850 RID: 6224
			// (get) Token: 0x06005FDA RID: 24538 RVA: 0x0020A0CC File Offset: 0x002082CC
			// (set) Token: 0x06005FDB RID: 24539 RVA: 0x0020A100 File Offset: 0x00208300
			public unsafe Task semaphoreLockTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_semaphoreLockTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_semaphoreLockTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001851 RID: 6225
			// (get) Token: 0x06005FDC RID: 24540 RVA: 0x0020A128 File Offset: 0x00208328
			// (set) Token: 0x06005FDD RID: 24541 RVA: 0x0020A15C File Offset: 0x0020835C
			public unsafe BufferedStream field_Public_BufferedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_field_Public_BufferedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_field_Public_BufferedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001852 RID: 6226
			// (get) Token: 0x06005FDE RID: 24542 RVA: 0x0020A184 File Offset: 0x00208384
			// (set) Token: 0x06005FDF RID: 24543 RVA: 0x0020A1B6 File Offset: 0x002083B6
			public ReadOnlyMemory<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_buffer);
					return new ReadOnlyMemory<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlyMemory<byte>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_buffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlyMemory<byte>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001853 RID: 6227
			// (get) Token: 0x06005FE0 RID: 24544 RVA: 0x0020A1EC File Offset: 0x002083EC
			// (set) Token: 0x06005FE1 RID: 24545 RVA: 0x0020A21E File Offset: 0x0020841E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001854 RID: 6228
			// (get) Token: 0x06005FE2 RID: 24546 RVA: 0x0020A254 File Offset: 0x00208454
			// (set) Token: 0x06005FE3 RID: 24547 RVA: 0x0020A286 File Offset: 0x00208486
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001855 RID: 6229
			// (get) Token: 0x06005FE4 RID: 24548 RVA: 0x0020A2BC File Offset: 0x002084BC
			// (set) Token: 0x06005FE5 RID: 24549 RVA: 0x0020A2EE File Offset: 0x002084EE
			public ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___u__2);
					return new ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._WriteToUnderlyingStreamAsync_d__63.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004FC2 RID: 20418
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004FC3 RID: 20419
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004FC4 RID: 20420
			private static readonly IntPtr NativeFieldInfoPtr_semaphoreLockTask;

			// Token: 0x04004FC5 RID: 20421
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BufferedStream_0;

			// Token: 0x04004FC6 RID: 20422
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04004FC7 RID: 20423
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04004FC8 RID: 20424
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004FC9 RID: 20425
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04004FCA RID: 20426
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004FCB RID: 20427
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200078E RID: 1934
		[ObfuscatedName("System.IO.BufferedStream/<CopyToAsyncCore>d__71")]
		public sealed class _CopyToAsyncCore_d__71 : ValueType
		{
			// Token: 0x06005FE6 RID: 24550 RVA: 0x0020A324 File Offset: 0x00208524
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371501, XrefRangeEnd = 1371565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._CopyToAsyncCore_d__71.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005FE7 RID: 24551 RVA: 0x0020A36C File Offset: 0x0020856C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371565, XrefRangeEnd = 1371569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedStream._CopyToAsyncCore_d__71.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005FE8 RID: 24552 RVA: 0x0020A3CC File Offset: 0x002085CC
			// Note: this type is marked as 'beforefieldinit'.
			static _CopyToAsyncCore_d__71()
			{
				Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BufferedStream>.NativeClassPtr, "<CopyToAsyncCore>d__71");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr);
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "<>1__state");
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "<>t__builder");
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_field_Public_BufferedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "<>4__this");
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_destination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "destination");
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "cancellationToken");
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "bufferSize");
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "<>u__1");
				BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, "<>u__2");
				BufferedStream._CopyToAsyncCore_d__71.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, 100676175);
				BufferedStream._CopyToAsyncCore_d__71.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr, 100676176);
			}

			// Token: 0x06005FE9 RID: 24553 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _CopyToAsyncCore_d__71(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005FEA RID: 24554 RVA: 0x0020A4BF File Offset: 0x002086BF
			public _CopyToAsyncCore_d__71()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedStream._CopyToAsyncCore_d__71>.NativeClassPtr))
			{
			}

			// Token: 0x17001856 RID: 6230
			// (get) Token: 0x06005FEB RID: 24555 RVA: 0x0020A4D4 File Offset: 0x002086D4
			// (set) Token: 0x06005FEC RID: 24556 RVA: 0x0020A4FC File Offset: 0x002086FC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17001857 RID: 6231
			// (get) Token: 0x06005FED RID: 24557 RVA: 0x0020A520 File Offset: 0x00208720
			// (set) Token: 0x06005FEE RID: 24558 RVA: 0x0020A552 File Offset: 0x00208752
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001858 RID: 6232
			// (get) Token: 0x06005FEF RID: 24559 RVA: 0x0020A588 File Offset: 0x00208788
			// (set) Token: 0x06005FF0 RID: 24560 RVA: 0x0020A5BC File Offset: 0x002087BC
			public unsafe BufferedStream field_Public_BufferedStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_field_Public_BufferedStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferedStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_field_Public_BufferedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001859 RID: 6233
			// (get) Token: 0x06005FF1 RID: 24561 RVA: 0x0020A5E4 File Offset: 0x002087E4
			// (set) Token: 0x06005FF2 RID: 24562 RVA: 0x0020A618 File Offset: 0x00208818
			public unsafe Stream destination
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_destination);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_destination), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700185A RID: 6234
			// (get) Token: 0x06005FF3 RID: 24563 RVA: 0x0020A640 File Offset: 0x00208840
			// (set) Token: 0x06005FF4 RID: 24564 RVA: 0x0020A672 File Offset: 0x00208872
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700185B RID: 6235
			// (get) Token: 0x06005FF5 RID: 24565 RVA: 0x0020A6A8 File Offset: 0x002088A8
			// (set) Token: 0x06005FF6 RID: 24566 RVA: 0x0020A6D0 File Offset: 0x002088D0
			public unsafe int bufferSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_bufferSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr_bufferSize)) = value;
				}
			}

			// Token: 0x1700185C RID: 6236
			// (get) Token: 0x06005FF7 RID: 24567 RVA: 0x0020A6F4 File Offset: 0x002088F4
			// (set) Token: 0x06005FF8 RID: 24568 RVA: 0x0020A726 File Offset: 0x00208926
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700185D RID: 6237
			// (get) Token: 0x06005FF9 RID: 24569 RVA: 0x0020A75C File Offset: 0x0020895C
			// (set) Token: 0x06005FFA RID: 24570 RVA: 0x0020A78E File Offset: 0x0020898E
			public ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___u__2);
					return new ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedStream._CopyToAsyncCore_d__71.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004FCC RID: 20428
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004FCD RID: 20429
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004FCE RID: 20430
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BufferedStream_0;

			// Token: 0x04004FCF RID: 20431
			private static readonly IntPtr NativeFieldInfoPtr_destination;

			// Token: 0x04004FD0 RID: 20432
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04004FD1 RID: 20433
			private static readonly IntPtr NativeFieldInfoPtr_bufferSize;

			// Token: 0x04004FD2 RID: 20434
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004FD3 RID: 20435
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04004FD4 RID: 20436
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004FD5 RID: 20437
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
