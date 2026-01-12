using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x0200038F RID: 911
	public class CryptoStream : Stream
	{
		// Token: 0x06002C0A RID: 11274 RVA: 0x000FB9DC File Offset: 0x000F9BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311582, XrefRangeEnd = 1311583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_ICryptoTransform_CryptoStreamMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x000FBA6C File Offset: 0x000F9C6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1311606, RefRangeEnd = 1311609, XrefRangeStart = 1311583, XrefRangeEnd = 1311606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode, bool leaveOpen)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leaveOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_ICryptoTransform_CryptoStreamMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06002C0C RID: 11276 RVA: 0x000FBB0C File Offset: 0x000F9D0C
		public unsafe override bool CanRead
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06002C0D RID: 11277 RVA: 0x000FBB68 File Offset: 0x000F9D68
		public unsafe override bool CanSeek
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06002C0E RID: 11278 RVA: 0x000FBBC4 File Offset: 0x000F9DC4
		public unsafe override bool CanWrite
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06002C0F RID: 11279 RVA: 0x000FBC20 File Offset: 0x000F9E20
		public unsafe override long Length
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311609, XrefRangeEnd = 1311616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06002C10 RID: 11280 RVA: 0x000FBC7C File Offset: 0x000F9E7C
		// (set) Token: 0x06002C11 RID: 11281 RVA: 0x000FBCD8 File Offset: 0x000F9ED8
		public unsafe override long Position
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311616, XrefRangeEnd = 1311623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311623, XrefRangeEnd = 1311630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06002C12 RID: 11282 RVA: 0x000FBD38 File Offset: 0x000F9F38
		public unsafe bool HasFlushedFinalBlock
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_get_HasFlushedFinalBlock_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x000FBD88 File Offset: 0x000F9F88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1311639, RefRangeEnd = 1311642, XrefRangeStart = 1311630, XrefRangeEnd = 1311639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushFinalBlock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_FlushFinalBlock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x000FBDCC File Offset: 0x000F9FCC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x000FBE1C File Offset: 0x000FA01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311642, XrefRangeEnd = 1311658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task FlushAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x000FBE9C File Offset: 0x000FA09C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311658, XrefRangeEnd = 1311665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x000FBF1C File Offset: 0x000FA11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311665, XrefRangeEnd = 1311672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetLength(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x000FBF7C File Offset: 0x000FA17C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311672, XrefRangeEnd = 1311689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x000FC038 File Offset: 0x000FA238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311689, XrefRangeEnd = 1311694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000FC108 File Offset: 0x000FA308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311694, XrefRangeEnd = 1311697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int EndRead(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x000FC17C File Offset: 0x000FA37C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311697, XrefRangeEnd = 1311713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> ReadAsyncInternal(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_ReadAsyncInternal_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x000FC22C File Offset: 0x000FA42C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311713, XrefRangeEnd = 1311715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ReadByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x000FC288 File Offset: 0x000FA488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311715, XrefRangeEnd = 1311716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteByte(byte value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x000FC2E8 File Offset: 0x000FA4E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311716, XrefRangeEnd = 1311724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000FC380 File Offset: 0x000FA580
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1311724, RefRangeEnd = 1311726, XrefRangeStart = 1311724, XrefRangeEnd = 1311724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckReadArguments(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_CheckReadArguments_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x000FC400 File Offset: 0x000FA600
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1311742, RefRangeEnd = 1311744, XrefRangeStart = 1311726, XrefRangeEnd = 1311742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> ReadAsyncCore(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_ReadAsyncCore_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x000FC4C4 File Offset: 0x000FA6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311744, XrefRangeEnd = 1311757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x000FC580 File Offset: 0x000FA780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311757, XrefRangeEnd = 1311762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000FC650 File Offset: 0x000FA850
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000FC6B4 File Offset: 0x000FA8B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311762, XrefRangeEnd = 1311774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteAsyncInternal(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_WriteAsyncInternal_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000FC764 File Offset: 0x000FA964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311774, XrefRangeEnd = 1311778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000FC7F0 File Offset: 0x000FA9F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1311778, RefRangeEnd = 1311780, XrefRangeStart = 1311778, XrefRangeEnd = 1311778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckWriteArguments(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_CheckWriteArguments_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x000FC870 File Offset: 0x000FAA70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1311792, RefRangeEnd = 1311794, XrefRangeStart = 1311780, XrefRangeEnd = 1311792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteAsyncCore(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_WriteAsyncCore_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x000FC934 File Offset: 0x000FAB34
		[CallerCount(70)]
		[CachedScanResults(RefRangeStart = 1311794, RefRangeEnd = 1311864, XrefRangeStart = 1311794, XrefRangeEnd = 1311794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x000FC978 File Offset: 0x000FAB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311864, XrefRangeEnd = 1311869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CryptoStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000FC9D8 File Offset: 0x000FABD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311869, XrefRangeEnd = 1311881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_InitializeBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x000FCA1C File Offset: 0x000FAC1C
		public unsafe SemaphoreSlim AsyncActiveSemaphore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1311900, RefRangeEnd = 1311902, XrefRangeStart = 1311881, XrefRangeEnd = 1311900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.NativeMethodInfoPtr_get_AsyncActiveSemaphore_Private_get_SemaphoreSlim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr3) : null;
			}
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000FCA74 File Offset: 0x000FAC74
		// Note: this type is marked as 'beforefieldinit'.
		static CryptoStream()
		{
			Il2CppClassPointerStore<CryptoStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "CryptoStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr);
			CryptoStream.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_stream");
			CryptoStream.NativeFieldInfoPtr__transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_transform");
			CryptoStream.NativeFieldInfoPtr__transformMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_transformMode");
			CryptoStream.NativeFieldInfoPtr__inputBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_inputBuffer");
			CryptoStream.NativeFieldInfoPtr__inputBufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_inputBufferIndex");
			CryptoStream.NativeFieldInfoPtr__inputBlockSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_inputBlockSize");
			CryptoStream.NativeFieldInfoPtr__outputBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_outputBuffer");
			CryptoStream.NativeFieldInfoPtr__outputBufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_outputBufferIndex");
			CryptoStream.NativeFieldInfoPtr__outputBlockSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_outputBlockSize");
			CryptoStream.NativeFieldInfoPtr__canRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_canRead");
			CryptoStream.NativeFieldInfoPtr__canWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_canWrite");
			CryptoStream.NativeFieldInfoPtr__finalBlockTransformed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_finalBlockTransformed");
			CryptoStream.NativeFieldInfoPtr__lazyAsyncActiveSemaphore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_lazyAsyncActiveSemaphore");
			CryptoStream.NativeFieldInfoPtr__leaveOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "_leaveOpen");
			CryptoStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_ICryptoTransform_CryptoStreamMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669627);
			CryptoStream.NativeMethodInfoPtr__ctor_Public_Void_Stream_ICryptoTransform_CryptoStreamMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669628);
			CryptoStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669629);
			CryptoStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669630);
			CryptoStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669631);
			CryptoStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669632);
			CryptoStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669633);
			CryptoStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669634);
			CryptoStream.NativeMethodInfoPtr_get_HasFlushedFinalBlock_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669635);
			CryptoStream.NativeMethodInfoPtr_FlushFinalBlock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669636);
			CryptoStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669637);
			CryptoStream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669638);
			CryptoStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669639);
			CryptoStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669640);
			CryptoStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669641);
			CryptoStream.NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669642);
			CryptoStream.NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669643);
			CryptoStream.NativeMethodInfoPtr_ReadAsyncInternal_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669644);
			CryptoStream.NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669645);
			CryptoStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669646);
			CryptoStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669647);
			CryptoStream.NativeMethodInfoPtr_CheckReadArguments_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669648);
			CryptoStream.NativeMethodInfoPtr_ReadAsyncCore_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669649);
			CryptoStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669650);
			CryptoStream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669651);
			CryptoStream.NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669652);
			CryptoStream.NativeMethodInfoPtr_WriteAsyncInternal_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669653);
			CryptoStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669654);
			CryptoStream.NativeMethodInfoPtr_CheckWriteArguments_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669655);
			CryptoStream.NativeMethodInfoPtr_WriteAsyncCore_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669656);
			CryptoStream.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669657);
			CryptoStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669658);
			CryptoStream.NativeMethodInfoPtr_InitializeBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669659);
			CryptoStream.NativeMethodInfoPtr_get_AsyncActiveSemaphore_Private_get_SemaphoreSlim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, 100669660);
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x000FCE64 File Offset: 0x000FB064
		public CryptoStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06002C2E RID: 11310 RVA: 0x000FCE70 File Offset: 0x000FB070
		// (set) Token: 0x06002C2F RID: 11311 RVA: 0x000FCEA4 File Offset: 0x000FB0A4
		public unsafe Stream _stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x000FCECC File Offset: 0x000FB0CC
		// (set) Token: 0x06002C31 RID: 11313 RVA: 0x000FCF00 File Offset: 0x000FB100
		public unsafe ICryptoTransform _transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICryptoTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06002C32 RID: 11314 RVA: 0x000FCF28 File Offset: 0x000FB128
		// (set) Token: 0x06002C33 RID: 11315 RVA: 0x000FCF50 File Offset: 0x000FB150
		public unsafe CryptoStreamMode _transformMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__transformMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__transformMode)) = value;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x000FCF74 File Offset: 0x000FB174
		// (set) Token: 0x06002C35 RID: 11317 RVA: 0x000FCFA8 File Offset: 0x000FB1A8
		public unsafe Il2CppStructArray<byte> _inputBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__inputBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__inputBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06002C36 RID: 11318 RVA: 0x000FCFD0 File Offset: 0x000FB1D0
		// (set) Token: 0x06002C37 RID: 11319 RVA: 0x000FCFF8 File Offset: 0x000FB1F8
		public unsafe int _inputBufferIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__inputBufferIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__inputBufferIndex)) = value;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x000FD01C File Offset: 0x000FB21C
		// (set) Token: 0x06002C39 RID: 11321 RVA: 0x000FD044 File Offset: 0x000FB244
		public unsafe int _inputBlockSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__inputBlockSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__inputBlockSize)) = value;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06002C3A RID: 11322 RVA: 0x000FD068 File Offset: 0x000FB268
		// (set) Token: 0x06002C3B RID: 11323 RVA: 0x000FD09C File Offset: 0x000FB29C
		public unsafe Il2CppStructArray<byte> _outputBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__outputBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__outputBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06002C3C RID: 11324 RVA: 0x000FD0C4 File Offset: 0x000FB2C4
		// (set) Token: 0x06002C3D RID: 11325 RVA: 0x000FD0EC File Offset: 0x000FB2EC
		public unsafe int _outputBufferIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__outputBufferIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__outputBufferIndex)) = value;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06002C3E RID: 11326 RVA: 0x000FD110 File Offset: 0x000FB310
		// (set) Token: 0x06002C3F RID: 11327 RVA: 0x000FD138 File Offset: 0x000FB338
		public unsafe int _outputBlockSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__outputBlockSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__outputBlockSize)) = value;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06002C40 RID: 11328 RVA: 0x000FD15C File Offset: 0x000FB35C
		// (set) Token: 0x06002C41 RID: 11329 RVA: 0x000FD184 File Offset: 0x000FB384
		public unsafe bool _canRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__canRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__canRead)) = value;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x000FD1A8 File Offset: 0x000FB3A8
		// (set) Token: 0x06002C43 RID: 11331 RVA: 0x000FD1D0 File Offset: 0x000FB3D0
		public unsafe bool _canWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__canWrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__canWrite)) = value;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06002C44 RID: 11332 RVA: 0x000FD1F4 File Offset: 0x000FB3F4
		// (set) Token: 0x06002C45 RID: 11333 RVA: 0x000FD21C File Offset: 0x000FB41C
		public unsafe bool _finalBlockTransformed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__finalBlockTransformed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__finalBlockTransformed)) = value;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x000FD240 File Offset: 0x000FB440
		// (set) Token: 0x06002C47 RID: 11335 RVA: 0x000FD274 File Offset: 0x000FB474
		public unsafe SemaphoreSlim _lazyAsyncActiveSemaphore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__lazyAsyncActiveSemaphore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__lazyAsyncActiveSemaphore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x000FD29C File Offset: 0x000FB49C
		// (set) Token: 0x06002C49 RID: 11337 RVA: 0x000FD2C4 File Offset: 0x000FB4C4
		public unsafe bool _leaveOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__leaveOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream.NativeFieldInfoPtr__leaveOpen)) = value;
			}
		}

		// Token: 0x04002732 RID: 10034
		private static readonly IntPtr NativeFieldInfoPtr__stream;

		// Token: 0x04002733 RID: 10035
		private static readonly IntPtr NativeFieldInfoPtr__transform;

		// Token: 0x04002734 RID: 10036
		private static readonly IntPtr NativeFieldInfoPtr__transformMode;

		// Token: 0x04002735 RID: 10037
		private static readonly IntPtr NativeFieldInfoPtr__inputBuffer;

		// Token: 0x04002736 RID: 10038
		private static readonly IntPtr NativeFieldInfoPtr__inputBufferIndex;

		// Token: 0x04002737 RID: 10039
		private static readonly IntPtr NativeFieldInfoPtr__inputBlockSize;

		// Token: 0x04002738 RID: 10040
		private static readonly IntPtr NativeFieldInfoPtr__outputBuffer;

		// Token: 0x04002739 RID: 10041
		private static readonly IntPtr NativeFieldInfoPtr__outputBufferIndex;

		// Token: 0x0400273A RID: 10042
		private static readonly IntPtr NativeFieldInfoPtr__outputBlockSize;

		// Token: 0x0400273B RID: 10043
		private static readonly IntPtr NativeFieldInfoPtr__canRead;

		// Token: 0x0400273C RID: 10044
		private static readonly IntPtr NativeFieldInfoPtr__canWrite;

		// Token: 0x0400273D RID: 10045
		private static readonly IntPtr NativeFieldInfoPtr__finalBlockTransformed;

		// Token: 0x0400273E RID: 10046
		private static readonly IntPtr NativeFieldInfoPtr__lazyAsyncActiveSemaphore;

		// Token: 0x0400273F RID: 10047
		private static readonly IntPtr NativeFieldInfoPtr__leaveOpen;

		// Token: 0x04002740 RID: 10048
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_ICryptoTransform_CryptoStreamMode_0;

		// Token: 0x04002741 RID: 10049
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_ICryptoTransform_CryptoStreamMode_Boolean_0;

		// Token: 0x04002742 RID: 10050
		private static readonly IntPtr NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0;

		// Token: 0x04002743 RID: 10051
		private static readonly IntPtr NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0;

		// Token: 0x04002744 RID: 10052
		private static readonly IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0;

		// Token: 0x04002745 RID: 10053
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0;

		// Token: 0x04002746 RID: 10054
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0;

		// Token: 0x04002747 RID: 10055
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0;

		// Token: 0x04002748 RID: 10056
		private static readonly IntPtr NativeMethodInfoPtr_get_HasFlushedFinalBlock_Public_get_Boolean_0;

		// Token: 0x04002749 RID: 10057
		private static readonly IntPtr NativeMethodInfoPtr_FlushFinalBlock_Public_Void_0;

		// Token: 0x0400274A RID: 10058
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

		// Token: 0x0400274B RID: 10059
		private static readonly IntPtr NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0;

		// Token: 0x0400274C RID: 10060
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0;

		// Token: 0x0400274D RID: 10061
		private static readonly IntPtr NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0;

		// Token: 0x0400274E RID: 10062
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x0400274F RID: 10063
		private static readonly IntPtr NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x04002750 RID: 10064
		private static readonly IntPtr NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0;

		// Token: 0x04002751 RID: 10065
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsyncInternal_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04002752 RID: 10066
		private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0;

		// Token: 0x04002753 RID: 10067
		private static readonly IntPtr NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0;

		// Token: 0x04002754 RID: 10068
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04002755 RID: 10069
		private static readonly IntPtr NativeMethodInfoPtr_CheckReadArguments_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04002756 RID: 10070
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsyncCore_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_Boolean_0;

		// Token: 0x04002757 RID: 10071
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04002758 RID: 10072
		private static readonly IntPtr NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x04002759 RID: 10073
		private static readonly IntPtr NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0;

		// Token: 0x0400275A RID: 10074
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsyncInternal_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x0400275B RID: 10075
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400275C RID: 10076
		private static readonly IntPtr NativeMethodInfoPtr_CheckWriteArguments_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400275D RID: 10077
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsyncCore_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_Boolean_0;

		// Token: 0x0400275E RID: 10078
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400275F RID: 10079
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04002760 RID: 10080
		private static readonly IntPtr NativeMethodInfoPtr_InitializeBuffer_Private_Void_0;

		// Token: 0x04002761 RID: 10081
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncActiveSemaphore_Private_get_SemaphoreSlim_0;

		// Token: 0x02000390 RID: 912
		[ObfuscatedName("System.Security.Cryptography.CryptoStream/<ReadAsyncInternal>d__37")]
		public sealed class _ReadAsyncInternal_d__37 : ValueType
		{
			// Token: 0x06002C4A RID: 11338 RVA: 0x000FD2E8 File Offset: 0x000FB4E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311226, XrefRangeEnd = 1311261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._ReadAsyncInternal_d__37.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C4B RID: 11339 RVA: 0x000FD330 File Offset: 0x000FB530
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311261, XrefRangeEnd = 1311267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._ReadAsyncInternal_d__37.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002C4C RID: 11340 RVA: 0x000FD390 File Offset: 0x000FB590
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAsyncInternal_d__37()
			{
				Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "<ReadAsyncInternal>d__37");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr);
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "<>1__state");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "<>t__builder");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_field_Public_CryptoStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "<>4__this");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "buffer");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "offset");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "count");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "cancellationToken");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr__semaphore_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "<semaphore>5__2");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "<>u__1");
				CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, "<>u__2");
				CryptoStream._ReadAsyncInternal_d__37.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, 100669661);
				CryptoStream._ReadAsyncInternal_d__37.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr, 100669662);
			}

			// Token: 0x06002C4D RID: 11341 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadAsyncInternal_d__37(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002C4E RID: 11342 RVA: 0x000FD4AB File Offset: 0x000FB6AB
			public _ReadAsyncInternal_d__37()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptoStream._ReadAsyncInternal_d__37>.NativeClassPtr))
			{
			}

			// Token: 0x17000928 RID: 2344
			// (get) Token: 0x06002C4F RID: 11343 RVA: 0x000FD4C0 File Offset: 0x000FB6C0
			// (set) Token: 0x06002C50 RID: 11344 RVA: 0x000FD4E8 File Offset: 0x000FB6E8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000929 RID: 2345
			// (get) Token: 0x06002C51 RID: 11345 RVA: 0x000FD50C File Offset: 0x000FB70C
			// (set) Token: 0x06002C52 RID: 11346 RVA: 0x000FD53E File Offset: 0x000FB73E
			public AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700092A RID: 2346
			// (get) Token: 0x06002C53 RID: 11347 RVA: 0x000FD574 File Offset: 0x000FB774
			// (set) Token: 0x06002C54 RID: 11348 RVA: 0x000FD5A8 File Offset: 0x000FB7A8
			public unsafe CryptoStream field_Public_CryptoStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_field_Public_CryptoStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CryptoStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_field_Public_CryptoStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700092B RID: 2347
			// (get) Token: 0x06002C55 RID: 11349 RVA: 0x000FD5D0 File Offset: 0x000FB7D0
			// (set) Token: 0x06002C56 RID: 11350 RVA: 0x000FD604 File Offset: 0x000FB804
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700092C RID: 2348
			// (get) Token: 0x06002C57 RID: 11351 RVA: 0x000FD62C File Offset: 0x000FB82C
			// (set) Token: 0x06002C58 RID: 11352 RVA: 0x000FD654 File Offset: 0x000FB854
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x1700092D RID: 2349
			// (get) Token: 0x06002C59 RID: 11353 RVA: 0x000FD678 File Offset: 0x000FB878
			// (set) Token: 0x06002C5A RID: 11354 RVA: 0x000FD6A0 File Offset: 0x000FB8A0
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x1700092E RID: 2350
			// (get) Token: 0x06002C5B RID: 11355 RVA: 0x000FD6C4 File Offset: 0x000FB8C4
			// (set) Token: 0x06002C5C RID: 11356 RVA: 0x000FD6F6 File Offset: 0x000FB8F6
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700092F RID: 2351
			// (get) Token: 0x06002C5D RID: 11357 RVA: 0x000FD72C File Offset: 0x000FB92C
			// (set) Token: 0x06002C5E RID: 11358 RVA: 0x000FD760 File Offset: 0x000FB960
			public unsafe SemaphoreSlim _semaphore_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr__semaphore_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr__semaphore_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000930 RID: 2352
			// (get) Token: 0x06002C5F RID: 11359 RVA: 0x000FD788 File Offset: 0x000FB988
			// (set) Token: 0x06002C60 RID: 11360 RVA: 0x000FD7BA File Offset: 0x000FB9BA
			public ForceAsyncAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___u__1);
					return new ForceAsyncAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000931 RID: 2353
			// (get) Token: 0x06002C61 RID: 11361 RVA: 0x000FD7F0 File Offset: 0x000FB9F0
			// (set) Token: 0x06002C62 RID: 11362 RVA: 0x000FD822 File Offset: 0x000FBA22
			public TaskAwaiter<int> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncInternal_d__37.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04002762 RID: 10082
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04002763 RID: 10083
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04002764 RID: 10084
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CryptoStream_0;

			// Token: 0x04002765 RID: 10085
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04002766 RID: 10086
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04002767 RID: 10087
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x04002768 RID: 10088
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04002769 RID: 10089
			private static readonly IntPtr NativeFieldInfoPtr__semaphore_5__2;

			// Token: 0x0400276A RID: 10090
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400276B RID: 10091
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400276C RID: 10092
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400276D RID: 10093
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000391 RID: 913
		[ObfuscatedName("System.Security.Cryptography.CryptoStream/<ReadAsyncCore>d__42")]
		public sealed class _ReadAsyncCore_d__42 : ValueType
		{
			// Token: 0x06002C63 RID: 11363 RVA: 0x000FD858 File Offset: 0x000FBA58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311267, XrefRangeEnd = 1311406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._ReadAsyncCore_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C64 RID: 11364 RVA: 0x000FD8A0 File Offset: 0x000FBAA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311406, XrefRangeEnd = 1311412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._ReadAsyncCore_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002C65 RID: 11365 RVA: 0x000FD900 File Offset: 0x000FBB00
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAsyncCore_d__42()
			{
				Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "<ReadAsyncCore>d__42");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr);
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<>1__state");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<>t__builder");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "count");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "offset");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_field_Public_CryptoStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<>4__this");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "buffer");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_useAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "useAsync");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "cancellationToken");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__bytesToDeliver_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<bytesToDeliver>5__2");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__currentOutputIndex_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<currentOutputIndex>5__3");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__numWholeBlocksInBytes_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<numWholeBlocksInBytes>5__4");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__tempInputBuffer_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<tempInputBuffer>5__5");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__tempOutputBuffer_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<tempOutputBuffer>5__6");
				CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, "<>u__1");
				CryptoStream._ReadAsyncCore_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, 100669663);
				CryptoStream._ReadAsyncCore_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr, 100669664);
			}

			// Token: 0x06002C66 RID: 11366 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadAsyncCore_d__42(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002C67 RID: 11367 RVA: 0x000FDA6B File Offset: 0x000FBC6B
			public _ReadAsyncCore_d__42()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptoStream._ReadAsyncCore_d__42>.NativeClassPtr))
			{
			}

			// Token: 0x17000932 RID: 2354
			// (get) Token: 0x06002C68 RID: 11368 RVA: 0x000FDA80 File Offset: 0x000FBC80
			// (set) Token: 0x06002C69 RID: 11369 RVA: 0x000FDAA8 File Offset: 0x000FBCA8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000933 RID: 2355
			// (get) Token: 0x06002C6A RID: 11370 RVA: 0x000FDACC File Offset: 0x000FBCCC
			// (set) Token: 0x06002C6B RID: 11371 RVA: 0x000FDAFE File Offset: 0x000FBCFE
			public AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000934 RID: 2356
			// (get) Token: 0x06002C6C RID: 11372 RVA: 0x000FDB34 File Offset: 0x000FBD34
			// (set) Token: 0x06002C6D RID: 11373 RVA: 0x000FDB5C File Offset: 0x000FBD5C
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000935 RID: 2357
			// (get) Token: 0x06002C6E RID: 11374 RVA: 0x000FDB80 File Offset: 0x000FBD80
			// (set) Token: 0x06002C6F RID: 11375 RVA: 0x000FDBA8 File Offset: 0x000FBDA8
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000936 RID: 2358
			// (get) Token: 0x06002C70 RID: 11376 RVA: 0x000FDBCC File Offset: 0x000FBDCC
			// (set) Token: 0x06002C71 RID: 11377 RVA: 0x000FDC00 File Offset: 0x000FBE00
			public unsafe CryptoStream field_Public_CryptoStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_field_Public_CryptoStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CryptoStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_field_Public_CryptoStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000937 RID: 2359
			// (get) Token: 0x06002C72 RID: 11378 RVA: 0x000FDC28 File Offset: 0x000FBE28
			// (set) Token: 0x06002C73 RID: 11379 RVA: 0x000FDC5C File Offset: 0x000FBE5C
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000938 RID: 2360
			// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000FDC84 File Offset: 0x000FBE84
			// (set) Token: 0x06002C75 RID: 11381 RVA: 0x000FDCAC File Offset: 0x000FBEAC
			public unsafe bool useAsync
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_useAsync);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_useAsync)) = value;
				}
			}

			// Token: 0x17000939 RID: 2361
			// (get) Token: 0x06002C76 RID: 11382 RVA: 0x000FDCD0 File Offset: 0x000FBED0
			// (set) Token: 0x06002C77 RID: 11383 RVA: 0x000FDD02 File Offset: 0x000FBF02
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700093A RID: 2362
			// (get) Token: 0x06002C78 RID: 11384 RVA: 0x000FDD38 File Offset: 0x000FBF38
			// (set) Token: 0x06002C79 RID: 11385 RVA: 0x000FDD60 File Offset: 0x000FBF60
			public unsafe int _bytesToDeliver_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__bytesToDeliver_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__bytesToDeliver_5__2)) = value;
				}
			}

			// Token: 0x1700093B RID: 2363
			// (get) Token: 0x06002C7A RID: 11386 RVA: 0x000FDD84 File Offset: 0x000FBF84
			// (set) Token: 0x06002C7B RID: 11387 RVA: 0x000FDDAC File Offset: 0x000FBFAC
			public unsafe int _currentOutputIndex_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__currentOutputIndex_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__currentOutputIndex_5__3)) = value;
				}
			}

			// Token: 0x1700093C RID: 2364
			// (get) Token: 0x06002C7C RID: 11388 RVA: 0x000FDDD0 File Offset: 0x000FBFD0
			// (set) Token: 0x06002C7D RID: 11389 RVA: 0x000FDDF8 File Offset: 0x000FBFF8
			public unsafe int _numWholeBlocksInBytes_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__numWholeBlocksInBytes_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__numWholeBlocksInBytes_5__4)) = value;
				}
			}

			// Token: 0x1700093D RID: 2365
			// (get) Token: 0x06002C7E RID: 11390 RVA: 0x000FDE1C File Offset: 0x000FC01C
			// (set) Token: 0x06002C7F RID: 11391 RVA: 0x000FDE50 File Offset: 0x000FC050
			public unsafe Il2CppStructArray<byte> _tempInputBuffer_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__tempInputBuffer_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__tempInputBuffer_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700093E RID: 2366
			// (get) Token: 0x06002C80 RID: 11392 RVA: 0x000FDE78 File Offset: 0x000FC078
			// (set) Token: 0x06002C81 RID: 11393 RVA: 0x000FDEAC File Offset: 0x000FC0AC
			public unsafe Il2CppStructArray<byte> _tempOutputBuffer_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__tempOutputBuffer_5__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr__tempOutputBuffer_5__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700093F RID: 2367
			// (get) Token: 0x06002C82 RID: 11394 RVA: 0x000FDED4 File Offset: 0x000FC0D4
			// (set) Token: 0x06002C83 RID: 11395 RVA: 0x000FDF06 File Offset: 0x000FC106
			public ValueTaskAwaiter<int> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr___u__1);
					return new ValueTaskAwaiter<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTaskAwaiter<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._ReadAsyncCore_d__42.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTaskAwaiter<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400276E RID: 10094
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400276F RID: 10095
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04002770 RID: 10096
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x04002771 RID: 10097
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04002772 RID: 10098
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CryptoStream_0;

			// Token: 0x04002773 RID: 10099
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04002774 RID: 10100
			private static readonly IntPtr NativeFieldInfoPtr_useAsync;

			// Token: 0x04002775 RID: 10101
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04002776 RID: 10102
			private static readonly IntPtr NativeFieldInfoPtr__bytesToDeliver_5__2;

			// Token: 0x04002777 RID: 10103
			private static readonly IntPtr NativeFieldInfoPtr__currentOutputIndex_5__3;

			// Token: 0x04002778 RID: 10104
			private static readonly IntPtr NativeFieldInfoPtr__numWholeBlocksInBytes_5__4;

			// Token: 0x04002779 RID: 10105
			private static readonly IntPtr NativeFieldInfoPtr__tempInputBuffer_5__5;

			// Token: 0x0400277A RID: 10106
			private static readonly IntPtr NativeFieldInfoPtr__tempOutputBuffer_5__6;

			// Token: 0x0400277B RID: 10107
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400277C RID: 10108
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400277D RID: 10109
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000392 RID: 914
		[ObfuscatedName("System.Security.Cryptography.CryptoStream/<WriteAsyncInternal>d__46")]
		public sealed class _WriteAsyncInternal_d__46 : ValueType
		{
			// Token: 0x06002C84 RID: 11396 RVA: 0x000FDF3C File Offset: 0x000FC13C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311412, XrefRangeEnd = 1311448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._WriteAsyncInternal_d__46.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C85 RID: 11397 RVA: 0x000FDF84 File Offset: 0x000FC184
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311448, XrefRangeEnd = 1311452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._WriteAsyncInternal_d__46.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002C86 RID: 11398 RVA: 0x000FDFE4 File Offset: 0x000FC1E4
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteAsyncInternal_d__46()
			{
				Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "<WriteAsyncInternal>d__46");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr);
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "<>1__state");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "<>t__builder");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_field_Public_CryptoStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "<>4__this");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "buffer");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "offset");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "count");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "cancellationToken");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr__semaphore_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "<semaphore>5__2");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "<>u__1");
				CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, "<>u__2");
				CryptoStream._WriteAsyncInternal_d__46.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, 100669665);
				CryptoStream._WriteAsyncInternal_d__46.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr, 100669666);
			}

			// Token: 0x06002C87 RID: 11399 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _WriteAsyncInternal_d__46(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002C88 RID: 11400 RVA: 0x000FE0FF File Offset: 0x000FC2FF
			public _WriteAsyncInternal_d__46()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptoStream._WriteAsyncInternal_d__46>.NativeClassPtr))
			{
			}

			// Token: 0x17000940 RID: 2368
			// (get) Token: 0x06002C89 RID: 11401 RVA: 0x000FE114 File Offset: 0x000FC314
			// (set) Token: 0x06002C8A RID: 11402 RVA: 0x000FE13C File Offset: 0x000FC33C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000941 RID: 2369
			// (get) Token: 0x06002C8B RID: 11403 RVA: 0x000FE160 File Offset: 0x000FC360
			// (set) Token: 0x06002C8C RID: 11404 RVA: 0x000FE192 File Offset: 0x000FC392
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000942 RID: 2370
			// (get) Token: 0x06002C8D RID: 11405 RVA: 0x000FE1C8 File Offset: 0x000FC3C8
			// (set) Token: 0x06002C8E RID: 11406 RVA: 0x000FE1FC File Offset: 0x000FC3FC
			public unsafe CryptoStream field_Public_CryptoStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_field_Public_CryptoStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CryptoStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_field_Public_CryptoStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000943 RID: 2371
			// (get) Token: 0x06002C8F RID: 11407 RVA: 0x000FE224 File Offset: 0x000FC424
			// (set) Token: 0x06002C90 RID: 11408 RVA: 0x000FE258 File Offset: 0x000FC458
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000944 RID: 2372
			// (get) Token: 0x06002C91 RID: 11409 RVA: 0x000FE280 File Offset: 0x000FC480
			// (set) Token: 0x06002C92 RID: 11410 RVA: 0x000FE2A8 File Offset: 0x000FC4A8
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000945 RID: 2373
			// (get) Token: 0x06002C93 RID: 11411 RVA: 0x000FE2CC File Offset: 0x000FC4CC
			// (set) Token: 0x06002C94 RID: 11412 RVA: 0x000FE2F4 File Offset: 0x000FC4F4
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000946 RID: 2374
			// (get) Token: 0x06002C95 RID: 11413 RVA: 0x000FE318 File Offset: 0x000FC518
			// (set) Token: 0x06002C96 RID: 11414 RVA: 0x000FE34A File Offset: 0x000FC54A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000947 RID: 2375
			// (get) Token: 0x06002C97 RID: 11415 RVA: 0x000FE380 File Offset: 0x000FC580
			// (set) Token: 0x06002C98 RID: 11416 RVA: 0x000FE3B4 File Offset: 0x000FC5B4
			public unsafe SemaphoreSlim _semaphore_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr__semaphore_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr__semaphore_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000948 RID: 2376
			// (get) Token: 0x06002C99 RID: 11417 RVA: 0x000FE3DC File Offset: 0x000FC5DC
			// (set) Token: 0x06002C9A RID: 11418 RVA: 0x000FE40E File Offset: 0x000FC60E
			public ForceAsyncAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___u__1);
					return new ForceAsyncAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ForceAsyncAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000949 RID: 2377
			// (get) Token: 0x06002C9B RID: 11419 RVA: 0x000FE444 File Offset: 0x000FC644
			// (set) Token: 0x06002C9C RID: 11420 RVA: 0x000FE476 File Offset: 0x000FC676
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncInternal_d__46.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400277E RID: 10110
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400277F RID: 10111
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04002780 RID: 10112
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CryptoStream_0;

			// Token: 0x04002781 RID: 10113
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04002782 RID: 10114
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04002783 RID: 10115
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x04002784 RID: 10116
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04002785 RID: 10117
			private static readonly IntPtr NativeFieldInfoPtr__semaphore_5__2;

			// Token: 0x04002786 RID: 10118
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04002787 RID: 10119
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04002788 RID: 10120
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002789 RID: 10121
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000393 RID: 915
		[ObfuscatedName("System.Security.Cryptography.CryptoStream/<WriteAsyncCore>d__49")]
		public sealed class _WriteAsyncCore_d__49 : ValueType
		{
			// Token: 0x06002C9D RID: 11421 RVA: 0x000FE4AC File Offset: 0x000FC6AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311452, XrefRangeEnd = 1311574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._WriteAsyncCore_d__49.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C9E RID: 11422 RVA: 0x000FE4F4 File Offset: 0x000FC6F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311574, XrefRangeEnd = 1311578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream._WriteAsyncCore_d__49.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002C9F RID: 11423 RVA: 0x000FE554 File Offset: 0x000FC754
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteAsyncCore_d__49()
			{
				Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "<WriteAsyncCore>d__49");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr);
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<>1__state");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<>t__builder");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "count");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "offset");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_field_Public_CryptoStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<>4__this");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "buffer");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_useAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "useAsync");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "cancellationToken");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__bytesToWrite_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<bytesToWrite>5__2");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__currentInputIndex_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<currentInputIndex>5__3");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__numOutputBytes_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<numOutputBytes>5__4");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<>u__1");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__numWholeBlocksInBytes_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<numWholeBlocksInBytes>5__5");
				CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__tempOutputBuffer_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, "<tempOutputBuffer>5__6");
				CryptoStream._WriteAsyncCore_d__49.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, 100669667);
				CryptoStream._WriteAsyncCore_d__49.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr, 100669668);
			}

			// Token: 0x06002CA0 RID: 11424 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _WriteAsyncCore_d__49(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002CA1 RID: 11425 RVA: 0x000FE6BF File Offset: 0x000FC8BF
			public _WriteAsyncCore_d__49()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptoStream._WriteAsyncCore_d__49>.NativeClassPtr))
			{
			}

			// Token: 0x1700094A RID: 2378
			// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x000FE6D4 File Offset: 0x000FC8D4
			// (set) Token: 0x06002CA3 RID: 11427 RVA: 0x000FE6FC File Offset: 0x000FC8FC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700094B RID: 2379
			// (get) Token: 0x06002CA4 RID: 11428 RVA: 0x000FE720 File Offset: 0x000FC920
			// (set) Token: 0x06002CA5 RID: 11429 RVA: 0x000FE752 File Offset: 0x000FC952
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700094C RID: 2380
			// (get) Token: 0x06002CA6 RID: 11430 RVA: 0x000FE788 File Offset: 0x000FC988
			// (set) Token: 0x06002CA7 RID: 11431 RVA: 0x000FE7B0 File Offset: 0x000FC9B0
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x1700094D RID: 2381
			// (get) Token: 0x06002CA8 RID: 11432 RVA: 0x000FE7D4 File Offset: 0x000FC9D4
			// (set) Token: 0x06002CA9 RID: 11433 RVA: 0x000FE7FC File Offset: 0x000FC9FC
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x1700094E RID: 2382
			// (get) Token: 0x06002CAA RID: 11434 RVA: 0x000FE820 File Offset: 0x000FCA20
			// (set) Token: 0x06002CAB RID: 11435 RVA: 0x000FE854 File Offset: 0x000FCA54
			public unsafe CryptoStream field_Public_CryptoStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_field_Public_CryptoStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CryptoStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_field_Public_CryptoStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700094F RID: 2383
			// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000FE87C File Offset: 0x000FCA7C
			// (set) Token: 0x06002CAD RID: 11437 RVA: 0x000FE8B0 File Offset: 0x000FCAB0
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000950 RID: 2384
			// (get) Token: 0x06002CAE RID: 11438 RVA: 0x000FE8D8 File Offset: 0x000FCAD8
			// (set) Token: 0x06002CAF RID: 11439 RVA: 0x000FE900 File Offset: 0x000FCB00
			public unsafe bool useAsync
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_useAsync);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_useAsync)) = value;
				}
			}

			// Token: 0x17000951 RID: 2385
			// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x000FE924 File Offset: 0x000FCB24
			// (set) Token: 0x06002CB1 RID: 11441 RVA: 0x000FE956 File Offset: 0x000FCB56
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000952 RID: 2386
			// (get) Token: 0x06002CB2 RID: 11442 RVA: 0x000FE98C File Offset: 0x000FCB8C
			// (set) Token: 0x06002CB3 RID: 11443 RVA: 0x000FE9B4 File Offset: 0x000FCBB4
			public unsafe int _bytesToWrite_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__bytesToWrite_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__bytesToWrite_5__2)) = value;
				}
			}

			// Token: 0x17000953 RID: 2387
			// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x000FE9D8 File Offset: 0x000FCBD8
			// (set) Token: 0x06002CB5 RID: 11445 RVA: 0x000FEA00 File Offset: 0x000FCC00
			public unsafe int _currentInputIndex_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__currentInputIndex_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__currentInputIndex_5__3)) = value;
				}
			}

			// Token: 0x17000954 RID: 2388
			// (get) Token: 0x06002CB6 RID: 11446 RVA: 0x000FEA24 File Offset: 0x000FCC24
			// (set) Token: 0x06002CB7 RID: 11447 RVA: 0x000FEA4C File Offset: 0x000FCC4C
			public unsafe int _numOutputBytes_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__numOutputBytes_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__numOutputBytes_5__4)) = value;
				}
			}

			// Token: 0x17000955 RID: 2389
			// (get) Token: 0x06002CB8 RID: 11448 RVA: 0x000FEA70 File Offset: 0x000FCC70
			// (set) Token: 0x06002CB9 RID: 11449 RVA: 0x000FEAA2 File Offset: 0x000FCCA2
			public ValueTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr___u__1);
					return new ValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000956 RID: 2390
			// (get) Token: 0x06002CBA RID: 11450 RVA: 0x000FEAD8 File Offset: 0x000FCCD8
			// (set) Token: 0x06002CBB RID: 11451 RVA: 0x000FEB00 File Offset: 0x000FCD00
			public unsafe int _numWholeBlocksInBytes_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__numWholeBlocksInBytes_5__5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__numWholeBlocksInBytes_5__5)) = value;
				}
			}

			// Token: 0x17000957 RID: 2391
			// (get) Token: 0x06002CBC RID: 11452 RVA: 0x000FEB24 File Offset: 0x000FCD24
			// (set) Token: 0x06002CBD RID: 11453 RVA: 0x000FEB58 File Offset: 0x000FCD58
			public unsafe Il2CppStructArray<byte> _tempOutputBuffer_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__tempOutputBuffer_5__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CryptoStream._WriteAsyncCore_d__49.NativeFieldInfoPtr__tempOutputBuffer_5__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400278A RID: 10122
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400278B RID: 10123
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400278C RID: 10124
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400278D RID: 10125
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x0400278E RID: 10126
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CryptoStream_0;

			// Token: 0x0400278F RID: 10127
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04002790 RID: 10128
			private static readonly IntPtr NativeFieldInfoPtr_useAsync;

			// Token: 0x04002791 RID: 10129
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04002792 RID: 10130
			private static readonly IntPtr NativeFieldInfoPtr__bytesToWrite_5__2;

			// Token: 0x04002793 RID: 10131
			private static readonly IntPtr NativeFieldInfoPtr__currentInputIndex_5__3;

			// Token: 0x04002794 RID: 10132
			private static readonly IntPtr NativeFieldInfoPtr__numOutputBytes_5__4;

			// Token: 0x04002795 RID: 10133
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04002796 RID: 10134
			private static readonly IntPtr NativeFieldInfoPtr__numWholeBlocksInBytes_5__5;

			// Token: 0x04002797 RID: 10135
			private static readonly IntPtr NativeFieldInfoPtr__tempOutputBuffer_5__6;

			// Token: 0x04002798 RID: 10136
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002799 RID: 10137
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000394 RID: 916
		[ObfuscatedName("System.Security.Cryptography.CryptoStream/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique : Object
		{
			// Token: 0x06002CBE RID: 11454 RVA: 0x000FEB80 File Offset: 0x000FCD80
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002CBF RID: 11455 RVA: 0x000FEBCC File Offset: 0x000FCDCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311578, XrefRangeEnd = 1311582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SemaphoreSlim _get_AsyncActiveSemaphore_b__54_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__get_AsyncActiveSemaphore_b__54_0_Internal_SemaphoreSlim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr3) : null;
			}

			// Token: 0x06002CC0 RID: 11456 RVA: 0x000FEC24 File Offset: 0x000FCE24
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique()
			{
				Il2CppClassPointerStore<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CryptoStream>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr);
				CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, "<>9");
				CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9__54_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, "<>9__54_0");
				CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, 100669670);
				CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeMethodInfoPtr__get_AsyncActiveSemaphore_b__54_0_Internal_SemaphoreSlim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>.NativeClassPtr, 100669671);
			}

			// Token: 0x06002CC1 RID: 11457 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000958 RID: 2392
			// (get) Token: 0x06002CC2 RID: 11458 RVA: 0x000FECA0 File Offset: 0x000FCEA0
			// (set) Token: 0x06002CC3 RID: 11459 RVA: 0x000FECCB File Offset: 0x000FCECB
			public unsafe static CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000959 RID: 2393
			// (get) Token: 0x06002CC4 RID: 11460 RVA: 0x000FECE0 File Offset: 0x000FCEE0
			// (set) Token: 0x06002CC5 RID: 11461 RVA: 0x000FED0B File Offset: 0x000FCF0B
			public unsafe static Func<SemaphoreSlim> __9__54_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9__54_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SemaphoreSlim>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CryptoStream.ObjectCompilerGeneratedNPrivateSealedObFu1SeUnique.NativeFieldInfoPtr___9__54_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400279A RID: 10138
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400279B RID: 10139
			private static readonly IntPtr NativeFieldInfoPtr___9__54_0;

			// Token: 0x0400279C RID: 10140
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400279D RID: 10141
			private static readonly IntPtr NativeMethodInfoPtr__get_AsyncActiveSemaphore_b__54_0_Internal_SemaphoreSlim_0;
		}
	}
}
