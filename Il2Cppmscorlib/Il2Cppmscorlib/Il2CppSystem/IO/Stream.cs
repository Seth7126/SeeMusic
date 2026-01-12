using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.IO
{
	// Token: 0x02000790 RID: 1936
	[Serializable]
	public class Stream : MarshalByRefObject
	{
		// Token: 0x06005FFB RID: 24571 RVA: 0x0020A7C4 File Offset: 0x002089C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372416, RefRangeEnd = 1372418, XrefRangeStart = 1372397, XrefRangeEnd = 1372416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_EnsureAsyncActiveSemaphoreInitialized_Internal_SemaphoreSlim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr3) : null;
		}

		// Token: 0x17001862 RID: 6242
		// (get) Token: 0x06005FFC RID: 24572 RVA: 0x0020A81C File Offset: 0x00208A1C
		public unsafe virtual bool CanRead
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_CanRead_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x06005FFD RID: 24573 RVA: 0x0020A878 File Offset: 0x00208A78
		public unsafe virtual bool CanSeek
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_CanSeek_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x06005FFE RID: 24574 RVA: 0x0020A8D4 File Offset: 0x00208AD4
		public unsafe virtual bool CanTimeout
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_CanTimeout_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x06005FFF RID: 24575 RVA: 0x0020A930 File Offset: 0x00208B30
		public unsafe virtual bool CanWrite
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_CanWrite_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x06006000 RID: 24576 RVA: 0x0020A98C File Offset: 0x00208B8C
		public unsafe virtual long Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001867 RID: 6247
		// (get) Token: 0x06006001 RID: 24577 RVA: 0x0020A9E8 File Offset: 0x00208BE8
		// (set) Token: 0x06006002 RID: 24578 RVA: 0x0020AA44 File Offset: 0x00208C44
		public unsafe virtual long Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_Position_Public_Abstract_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_set_Position_Public_Abstract_Virtual_New_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001868 RID: 6248
		// (get) Token: 0x06006003 RID: 24579 RVA: 0x0020AAA4 File Offset: 0x00208CA4
		// (set) Token: 0x06006004 RID: 24580 RVA: 0x0020AB00 File Offset: 0x00208D00
		public unsafe virtual int ReadTimeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372418, XrefRangeEnd = 1372425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_ReadTimeout_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372425, XrefRangeEnd = 1372432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_set_ReadTimeout_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001869 RID: 6249
		// (get) Token: 0x06006005 RID: 24581 RVA: 0x0020AB60 File Offset: 0x00208D60
		// (set) Token: 0x06006006 RID: 24582 RVA: 0x0020ABBC File Offset: 0x00208DBC
		public unsafe virtual int WriteTimeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372432, XrefRangeEnd = 1372439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_get_WriteTimeout_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372439, XrefRangeEnd = 1372446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_set_WriteTimeout_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06006007 RID: 24583 RVA: 0x0020AC1C File Offset: 0x00208E1C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1372451, RefRangeEnd = 1372456, XrefRangeStart = 1372446, XrefRangeEnd = 1372451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task CopyToAsync(Stream destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06006008 RID: 24584 RVA: 0x0020AC8C File Offset: 0x00208E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372456, XrefRangeEnd = 1372460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task CopyToAsync(Stream destination, int bufferSize)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06006009 RID: 24585 RVA: 0x0020AD0C File Offset: 0x00208F0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372473, RefRangeEnd = 1372474, XrefRangeStart = 1372460, XrefRangeEnd = 1372473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_CopyToAsync_Public_Virtual_New_Task_Stream_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600600A RID: 24586 RVA: 0x0020ADB4 File Offset: 0x00208FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372474, XrefRangeEnd = 1372486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task CopyToAsyncInternal(Stream destination, int bufferSize, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_CopyToAsyncInternal_Private_Task_Stream_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600600B RID: 24587 RVA: 0x0020AE54 File Offset: 0x00209054
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1372487, RefRangeEnd = 1372491, XrefRangeStart = 1372486, XrefRangeEnd = 1372487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Stream destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_CopyTo_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600600C RID: 24588 RVA: 0x0020AEB0 File Offset: 0x002090B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372508, RefRangeEnd = 1372509, XrefRangeStart = 1372491, XrefRangeEnd = 1372508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Stream destination, int bufferSize)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Stream_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600600D RID: 24589 RVA: 0x0020AF28 File Offset: 0x00209128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372513, RefRangeEnd = 1372515, XrefRangeStart = 1372509, XrefRangeEnd = 1372513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCopyBufferSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_GetCopyBufferSize_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600600E RID: 24590 RVA: 0x0020AF78 File Offset: 0x00209178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372519, RefRangeEnd = 1372520, XrefRangeStart = 1372515, XrefRangeEnd = 1372519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600600F RID: 24591 RVA: 0x0020AFC8 File Offset: 0x002091C8
		[CallerCount(70)]
		[CachedScanResults(RefRangeStart = 1311794, RefRangeEnd = 1311864, XrefRangeStart = 1311794, XrefRangeEnd = 1311864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006010 RID: 24592 RVA: 0x0020B00C File Offset: 0x0020920C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x0020B06C File Offset: 0x0020926C
		[CallerCount(0)]
		public unsafe virtual void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Flush_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006012 RID: 24594 RVA: 0x0020B0BC File Offset: 0x002092BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372520, XrefRangeEnd = 1372550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task FlushAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_New_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06006013 RID: 24595 RVA: 0x0020B13C File Offset: 0x0020933C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372551, RefRangeEnd = 1372552, XrefRangeStart = 1372550, XrefRangeEnd = 1372551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IAsyncResult BeginRead(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_BeginRead_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x0020B20C File Offset: 0x0020940C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372578, RefRangeEnd = 1372579, XrefRangeStart = 1372552, XrefRangeEnd = 1372578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginReadInternal(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state, bool serializeAsynchronously, bool apm)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serializeAsynchronously;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref apm;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BeginReadInternal_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06006015 RID: 24597 RVA: 0x0020B2F8 File Offset: 0x002094F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372590, RefRangeEnd = 1372591, XrefRangeStart = 1372579, XrefRangeEnd = 1372590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int EndRead(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_EndRead_Public_Virtual_New_Int32_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006016 RID: 24598 RVA: 0x0020B36C File Offset: 0x0020956C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1372595, RefRangeEnd = 1372598, XrefRangeStart = 1372591, XrefRangeEnd = 1372595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> ReadAsync(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_ReadAsync_Public_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06006017 RID: 24599 RVA: 0x0020B400 File Offset: 0x00209600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372598, XrefRangeEnd = 1372610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<int> ReadAsync(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_New_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06006018 RID: 24600 RVA: 0x0020B4BC File Offset: 0x002096BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372651, RefRangeEnd = 1372653, XrefRangeStart = 1372610, XrefRangeEnd = 1372651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_New_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask<int>(intPtr);
		}

		// Token: 0x06006019 RID: 24601 RVA: 0x0020B54C File Offset: 0x0020974C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372687, RefRangeEnd = 1372689, XrefRangeStart = 1372653, XrefRangeEnd = 1372687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> BeginEndReadAsync(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BeginEndReadAsync_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x0600601A RID: 24602 RVA: 0x0020B5E0 File Offset: 0x002097E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372690, RefRangeEnd = 1372691, XrefRangeStart = 1372689, XrefRangeEnd = 1372690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IAsyncResult BeginWrite(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x0020B6B0 File Offset: 0x002098B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372717, RefRangeEnd = 1372718, XrefRangeStart = 1372691, XrefRangeEnd = 1372717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginWriteInternal(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state, bool serializeAsynchronously, bool apm)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serializeAsynchronously;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref apm;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BeginWriteInternal_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x0020B79C File Offset: 0x0020999C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372742, RefRangeEnd = 1372744, XrefRangeStart = 1372718, XrefRangeEnd = 1372742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunReadWriteTaskWhenReady(Task asyncWaiter, Stream.ReadWriteTask readWriteTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncWaiter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(readWriteTask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_RunReadWriteTaskWhenReady_Private_Void_Task_ReadWriteTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600601D RID: 24605 RVA: 0x0020B810 File Offset: 0x00209A10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372755, RefRangeEnd = 1372757, XrefRangeStart = 1372744, XrefRangeEnd = 1372755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunReadWriteTask(Stream.ReadWriteTask readWriteTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(readWriteTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_RunReadWriteTask_Private_Void_ReadWriteTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600601E RID: 24606 RVA: 0x0020B86C File Offset: 0x00209A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372757, XrefRangeEnd = 1372760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishTrackingAsyncOperation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_FinishTrackingAsyncOperation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600601F RID: 24607 RVA: 0x0020B8B0 File Offset: 0x00209AB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372771, RefRangeEnd = 1372773, XrefRangeStart = 1372760, XrefRangeEnd = 1372771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void EndWrite(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_EndWrite_Public_Virtual_New_Void_IAsyncResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006020 RID: 24608 RVA: 0x0020B914 File Offset: 0x00209B14
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1372777, RefRangeEnd = 1372783, XrefRangeStart = 1372773, XrefRangeEnd = 1372777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WriteAsync(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_WriteAsync_Public_Task_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06006021 RID: 24609 RVA: 0x0020B9A8 File Offset: 0x00209BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372783, XrefRangeEnd = 1372793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task WriteAsync(Il2CppStructArray<byte> buffer, int offset, int count, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06006022 RID: 24610 RVA: 0x0020BA64 File Offset: 0x00209C64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1372833, RefRangeEnd = 1372836, XrefRangeStart = 1372793, XrefRangeEnd = 1372833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask(intPtr);
		}

		// Token: 0x06006023 RID: 24611 RVA: 0x0020BAF4 File Offset: 0x00209CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372836, XrefRangeEnd = 1372847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task FinishWriteAsync(Task writeTask, Il2CppStructArray<byte> localBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writeTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_FinishWriteAsync_Private_Task_Task_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x0020BB7C File Offset: 0x00209D7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1372881, RefRangeEnd = 1372883, XrefRangeStart = 1372847, XrefRangeEnd = 1372881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task BeginEndWriteAsync(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BeginEndWriteAsync_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06006025 RID: 24613 RVA: 0x0020BC10 File Offset: 0x00209E10
		[CallerCount(0)]
		public unsafe virtual long Seek(long offset, SeekOrigin origin)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Int64_Int64_SeekOrigin_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x0020BC90 File Offset: 0x00209E90
		[CallerCount(0)]
		public unsafe virtual void SetLength(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_SetLength_Public_Abstract_Virtual_New_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006027 RID: 24615 RVA: 0x0020BCF0 File Offset: 0x00209EF0
		[CallerCount(0)]
		public unsafe virtual int Read(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x0020BD88 File Offset: 0x00209F88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1372907, RefRangeEnd = 1372911, XrefRangeStart = 1372883, XrefRangeEnd = 1372907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(Span<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Span_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x0020BE00 File Offset: 0x0020A000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372914, RefRangeEnd = 1372915, XrefRangeStart = 1372911, XrefRangeEnd = 1372914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int ReadByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_ReadByte_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600602A RID: 24618 RVA: 0x0020BE5C File Offset: 0x0020A05C
		[CallerCount(0)]
		public unsafe virtual void Write(Il2CppStructArray<byte> buffer, int offset, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Write_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600602B RID: 24619 RVA: 0x0020BEE8 File Offset: 0x0020A0E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1372937, RefRangeEnd = 1372941, XrefRangeStart = 1372915, XrefRangeEnd = 1372937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Write(ReadOnlySpan<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_ReadOnlySpan_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600602C RID: 24620 RVA: 0x0020BF54 File Offset: 0x0020A154
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372944, RefRangeEnd = 1372945, XrefRangeStart = 1372941, XrefRangeEnd = 1372944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void WriteByte(byte value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Stream.NativeMethodInfoPtr_WriteByte_Public_Virtual_New_Void_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600602D RID: 24621 RVA: 0x0020BFB4 File Offset: 0x0020A1B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372954, RefRangeEnd = 1372955, XrefRangeStart = 1372945, XrefRangeEnd = 1372954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BlockingBeginRead(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BlockingBeginRead_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600602E RID: 24622 RVA: 0x0020C078 File Offset: 0x0020A278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int BlockingEndRead(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BlockingEndRead_Internal_Static_Int32_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600602F RID: 24623 RVA: 0x0020C0D0 File Offset: 0x0020A2D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1372964, RefRangeEnd = 1372965, XrefRangeStart = 1372955, XrefRangeEnd = 1372964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BlockingBeginWrite(Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback, Object state)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BlockingBeginWrite_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x0020C194 File Offset: 0x0020A394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlockingEndWrite(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_BlockingEndWrite_Internal_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006031 RID: 24625 RVA: 0x0020C1E0 File Offset: 0x0020A3E0
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasOverriddenBeginEndRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_HasOverriddenBeginEndRead_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006032 RID: 24626 RVA: 0x0020C230 File Offset: 0x0020A430
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasOverriddenBeginEndWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr_HasOverriddenBeginEndWrite_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006033 RID: 24627 RVA: 0x0020C280 File Offset: 0x0020A480
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stream()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006034 RID: 24628 RVA: 0x0020C2CC File Offset: 0x0020A4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372965, XrefRangeEnd = 1372981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueTask<int> _ReadAsync_g__FinishReadAsync_44_0(Task<int> readTask, Il2CppStructArray<byte> localBuffer, Memory<byte> localDestination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(readTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(localDestination));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NativeMethodInfoPtr__ReadAsync_g__FinishReadAsync_44_0_Internal_Static_ValueTask_1_Int32_Task_1_Int32_Il2CppStructArray_1_Byte_Memory_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask<int>(intPtr);
		}

		// Token: 0x06006035 RID: 24629 RVA: 0x0020C354 File Offset: 0x0020A554
		// Note: this type is marked as 'beforefieldinit'.
		static Stream()
		{
			Il2CppClassPointerStore<Stream>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "Stream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream>.NativeClassPtr);
			Stream.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream>.NativeClassPtr, "Null");
			Stream.NativeFieldInfoPtr_DefaultCopyBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream>.NativeClassPtr, "DefaultCopyBufferSize");
			Stream.NativeFieldInfoPtr__activeReadWriteTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream>.NativeClassPtr, "_activeReadWriteTask");
			Stream.NativeFieldInfoPtr__asyncActiveSemaphore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream>.NativeClassPtr, "_asyncActiveSemaphore");
			Stream.NativeMethodInfoPtr_EnsureAsyncActiveSemaphoreInitialized_Internal_SemaphoreSlim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676177);
			Stream.NativeMethodInfoPtr_get_CanRead_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676178);
			Stream.NativeMethodInfoPtr_get_CanSeek_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676179);
			Stream.NativeMethodInfoPtr_get_CanTimeout_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676180);
			Stream.NativeMethodInfoPtr_get_CanWrite_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676181);
			Stream.NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676182);
			Stream.NativeMethodInfoPtr_get_Position_Public_Abstract_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676183);
			Stream.NativeMethodInfoPtr_set_Position_Public_Abstract_Virtual_New_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676184);
			Stream.NativeMethodInfoPtr_get_ReadTimeout_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676185);
			Stream.NativeMethodInfoPtr_set_ReadTimeout_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676186);
			Stream.NativeMethodInfoPtr_get_WriteTimeout_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676187);
			Stream.NativeMethodInfoPtr_set_WriteTimeout_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676188);
			Stream.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676189);
			Stream.NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676190);
			Stream.NativeMethodInfoPtr_CopyToAsync_Public_Virtual_New_Task_Stream_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676191);
			Stream.NativeMethodInfoPtr_CopyToAsyncInternal_Private_Task_Stream_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676192);
			Stream.NativeMethodInfoPtr_CopyTo_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676193);
			Stream.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676194);
			Stream.NativeMethodInfoPtr_GetCopyBufferSize_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676195);
			Stream.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676196);
			Stream.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676197);
			Stream.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676198);
			Stream.NativeMethodInfoPtr_Flush_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676199);
			Stream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_New_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676200);
			Stream.NativeMethodInfoPtr_BeginRead_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676201);
			Stream.NativeMethodInfoPtr_BeginReadInternal_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676202);
			Stream.NativeMethodInfoPtr_EndRead_Public_Virtual_New_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676203);
			Stream.NativeMethodInfoPtr_ReadAsync_Public_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676204);
			Stream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_New_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676205);
			Stream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_New_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676206);
			Stream.NativeMethodInfoPtr_BeginEndReadAsync_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676207);
			Stream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676208);
			Stream.NativeMethodInfoPtr_BeginWriteInternal_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676209);
			Stream.NativeMethodInfoPtr_RunReadWriteTaskWhenReady_Private_Void_Task_ReadWriteTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676210);
			Stream.NativeMethodInfoPtr_RunReadWriteTask_Private_Void_ReadWriteTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676211);
			Stream.NativeMethodInfoPtr_FinishTrackingAsyncOperation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676212);
			Stream.NativeMethodInfoPtr_EndWrite_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676213);
			Stream.NativeMethodInfoPtr_WriteAsync_Public_Task_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676214);
			Stream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676215);
			Stream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676216);
			Stream.NativeMethodInfoPtr_FinishWriteAsync_Private_Task_Task_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676217);
			Stream.NativeMethodInfoPtr_BeginEndWriteAsync_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676218);
			Stream.NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Int64_Int64_SeekOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676219);
			Stream.NativeMethodInfoPtr_SetLength_Public_Abstract_Virtual_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676220);
			Stream.NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676221);
			Stream.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676222);
			Stream.NativeMethodInfoPtr_ReadByte_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676223);
			Stream.NativeMethodInfoPtr_Write_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676224);
			Stream.NativeMethodInfoPtr_Write_Public_Virtual_New_Void_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676225);
			Stream.NativeMethodInfoPtr_WriteByte_Public_Virtual_New_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676226);
			Stream.NativeMethodInfoPtr_BlockingBeginRead_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676227);
			Stream.NativeMethodInfoPtr_BlockingEndRead_Internal_Static_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676228);
			Stream.NativeMethodInfoPtr_BlockingBeginWrite_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676229);
			Stream.NativeMethodInfoPtr_BlockingEndWrite_Internal_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676230);
			Stream.NativeMethodInfoPtr_HasOverriddenBeginEndRead_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676231);
			Stream.NativeMethodInfoPtr_HasOverriddenBeginEndWrite_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676232);
			Stream.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676233);
			Stream.NativeMethodInfoPtr__ReadAsync_g__FinishReadAsync_44_0_Internal_Static_ValueTask_1_Int32_Task_1_Int32_Il2CppStructArray_1_Byte_Memory_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream>.NativeClassPtr, 100676235);
		}

		// Token: 0x06006036 RID: 24630 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public Stream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x06006037 RID: 24631 RVA: 0x0020C85C File Offset: 0x0020AA5C
		// (set) Token: 0x06006038 RID: 24632 RVA: 0x0020C887 File Offset: 0x0020AA87
		public unsafe static Stream Null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Stream.NativeFieldInfoPtr_Null, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Stream.NativeFieldInfoPtr_Null, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x06006039 RID: 24633 RVA: 0x0020C89C File Offset: 0x0020AA9C
		// (set) Token: 0x0600603A RID: 24634 RVA: 0x0020C8BA File Offset: 0x0020AABA
		public unsafe static int DefaultCopyBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Stream.NativeFieldInfoPtr_DefaultCopyBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Stream.NativeFieldInfoPtr_DefaultCopyBufferSize, (void*)(&value));
			}
		}

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x0600603B RID: 24635 RVA: 0x0020C8CC File Offset: 0x0020AACC
		// (set) Token: 0x0600603C RID: 24636 RVA: 0x0020C900 File Offset: 0x0020AB00
		public unsafe Stream.ReadWriteTask _activeReadWriteTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.NativeFieldInfoPtr__activeReadWriteTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream.ReadWriteTask>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.NativeFieldInfoPtr__activeReadWriteTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x0600603D RID: 24637 RVA: 0x0020C928 File Offset: 0x0020AB28
		// (set) Token: 0x0600603E RID: 24638 RVA: 0x0020C95C File Offset: 0x0020AB5C
		public unsafe SemaphoreSlim _asyncActiveSemaphore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.NativeFieldInfoPtr__asyncActiveSemaphore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.NativeFieldInfoPtr__asyncActiveSemaphore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004FE7 RID: 20455
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04004FE8 RID: 20456
		private static readonly IntPtr NativeFieldInfoPtr_DefaultCopyBufferSize;

		// Token: 0x04004FE9 RID: 20457
		private static readonly IntPtr NativeFieldInfoPtr__activeReadWriteTask;

		// Token: 0x04004FEA RID: 20458
		private static readonly IntPtr NativeFieldInfoPtr__asyncActiveSemaphore;

		// Token: 0x04004FEB RID: 20459
		private static readonly IntPtr NativeMethodInfoPtr_EnsureAsyncActiveSemaphoreInitialized_Internal_SemaphoreSlim_0;

		// Token: 0x04004FEC RID: 20460
		private static readonly IntPtr NativeMethodInfoPtr_get_CanRead_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04004FED RID: 20461
		private static readonly IntPtr NativeMethodInfoPtr_get_CanSeek_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04004FEE RID: 20462
		private static readonly IntPtr NativeMethodInfoPtr_get_CanTimeout_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04004FEF RID: 20463
		private static readonly IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04004FF0 RID: 20464
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int64_0;

		// Token: 0x04004FF1 RID: 20465
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_Abstract_Virtual_New_get_Int64_0;

		// Token: 0x04004FF2 RID: 20466
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_Abstract_Virtual_New_set_Void_Int64_0;

		// Token: 0x04004FF3 RID: 20467
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadTimeout_Public_Virtual_New_get_Int32_0;

		// Token: 0x04004FF4 RID: 20468
		private static readonly IntPtr NativeMethodInfoPtr_set_ReadTimeout_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x04004FF5 RID: 20469
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteTimeout_Public_Virtual_New_get_Int32_0;

		// Token: 0x04004FF6 RID: 20470
		private static readonly IntPtr NativeMethodInfoPtr_set_WriteTimeout_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x04004FF7 RID: 20471
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_0;

		// Token: 0x04004FF8 RID: 20472
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsync_Public_Task_Stream_Int32_0;

		// Token: 0x04004FF9 RID: 20473
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsync_Public_Virtual_New_Task_Stream_Int32_CancellationToken_0;

		// Token: 0x04004FFA RID: 20474
		private static readonly IntPtr NativeMethodInfoPtr_CopyToAsyncInternal_Private_Task_Stream_Int32_CancellationToken_0;

		// Token: 0x04004FFB RID: 20475
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Stream_0;

		// Token: 0x04004FFC RID: 20476
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Stream_Int32_0;

		// Token: 0x04004FFD RID: 20477
		private static readonly IntPtr NativeMethodInfoPtr_GetCopyBufferSize_Private_Int32_0;

		// Token: 0x04004FFE RID: 20478
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0;

		// Token: 0x04004FFF RID: 20479
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04005000 RID: 20480
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04005001 RID: 20481
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04005002 RID: 20482
		private static readonly IntPtr NativeMethodInfoPtr_FlushAsync_Public_Virtual_New_Task_CancellationToken_0;

		// Token: 0x04005003 RID: 20483
		private static readonly IntPtr NativeMethodInfoPtr_BeginRead_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x04005004 RID: 20484
		private static readonly IntPtr NativeMethodInfoPtr_BeginReadInternal_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_Boolean_Boolean_0;

		// Token: 0x04005005 RID: 20485
		private static readonly IntPtr NativeMethodInfoPtr_EndRead_Public_Virtual_New_Int32_IAsyncResult_0;

		// Token: 0x04005006 RID: 20486
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04005007 RID: 20487
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_New_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04005008 RID: 20488
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_New_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0;

		// Token: 0x04005009 RID: 20489
		private static readonly IntPtr NativeMethodInfoPtr_BeginEndReadAsync_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400500A RID: 20490
		private static readonly IntPtr NativeMethodInfoPtr_BeginWrite_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x0400500B RID: 20491
		private static readonly IntPtr NativeMethodInfoPtr_BeginWriteInternal_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_Boolean_Boolean_0;

		// Token: 0x0400500C RID: 20492
		private static readonly IntPtr NativeMethodInfoPtr_RunReadWriteTaskWhenReady_Private_Void_Task_ReadWriteTask_0;

		// Token: 0x0400500D RID: 20493
		private static readonly IntPtr NativeMethodInfoPtr_RunReadWriteTask_Private_Void_ReadWriteTask_0;

		// Token: 0x0400500E RID: 20494
		private static readonly IntPtr NativeMethodInfoPtr_FinishTrackingAsyncOperation_Private_Void_0;

		// Token: 0x0400500F RID: 20495
		private static readonly IntPtr NativeMethodInfoPtr_EndWrite_Public_Virtual_New_Void_IAsyncResult_0;

		// Token: 0x04005010 RID: 20496
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Task_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04005011 RID: 20497
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04005012 RID: 20498
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_New_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0;

		// Token: 0x04005013 RID: 20499
		private static readonly IntPtr NativeMethodInfoPtr_FinishWriteAsync_Private_Task_Task_Il2CppStructArray_1_Byte_0;

		// Token: 0x04005014 RID: 20500
		private static readonly IntPtr NativeMethodInfoPtr_BeginEndWriteAsync_Private_Task_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04005015 RID: 20501
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Int64_Int64_SeekOrigin_0;

		// Token: 0x04005016 RID: 20502
		private static readonly IntPtr NativeMethodInfoPtr_SetLength_Public_Abstract_Virtual_New_Void_Int64_0;

		// Token: 0x04005017 RID: 20503
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04005018 RID: 20504
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_Span_1_Byte_0;

		// Token: 0x04005019 RID: 20505
		private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Public_Virtual_New_Int32_0;

		// Token: 0x0400501A RID: 20506
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400501B RID: 20507
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_New_Void_ReadOnlySpan_1_Byte_0;

		// Token: 0x0400501C RID: 20508
		private static readonly IntPtr NativeMethodInfoPtr_WriteByte_Public_Virtual_New_Void_Byte_0;

		// Token: 0x0400501D RID: 20509
		private static readonly IntPtr NativeMethodInfoPtr_BlockingBeginRead_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x0400501E RID: 20510
		private static readonly IntPtr NativeMethodInfoPtr_BlockingEndRead_Internal_Static_Int32_IAsyncResult_0;

		// Token: 0x0400501F RID: 20511
		private static readonly IntPtr NativeMethodInfoPtr_BlockingBeginWrite_Internal_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x04005020 RID: 20512
		private static readonly IntPtr NativeMethodInfoPtr_BlockingEndWrite_Internal_Static_Void_IAsyncResult_0;

		// Token: 0x04005021 RID: 20513
		private static readonly IntPtr NativeMethodInfoPtr_HasOverriddenBeginEndRead_Private_Boolean_0;

		// Token: 0x04005022 RID: 20514
		private static readonly IntPtr NativeMethodInfoPtr_HasOverriddenBeginEndWrite_Private_Boolean_0;

		// Token: 0x04005023 RID: 20515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04005024 RID: 20516
		private static readonly IntPtr NativeMethodInfoPtr__ReadAsync_g__FinishReadAsync_44_0_Internal_Static_ValueTask_1_Int32_Task_1_Int32_Il2CppStructArray_1_Byte_Memory_1_Byte_0;

		// Token: 0x02000791 RID: 1937
		public sealed class ReadWriteParameters : ValueType
		{
			// Token: 0x0600603F RID: 24639 RVA: 0x0020C984 File Offset: 0x0020AB84
			// Note: this type is marked as 'beforefieldinit'.
			static ReadWriteParameters()
			{
				Il2CppClassPointerStore<Stream.ReadWriteParameters>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "ReadWriteParameters");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream.ReadWriteParameters>.NativeClassPtr);
				Stream.ReadWriteParameters.NativeFieldInfoPtr_Buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteParameters>.NativeClassPtr, "Buffer");
				Stream.ReadWriteParameters.NativeFieldInfoPtr_Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteParameters>.NativeClassPtr, "Offset");
				Stream.ReadWriteParameters.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteParameters>.NativeClassPtr, "Count");
			}

			// Token: 0x06006040 RID: 24640 RVA: 0x00007B0B File Offset: 0x00005D0B
			public ReadWriteParameters(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06006041 RID: 24641 RVA: 0x0020C9EB File Offset: 0x0020ABEB
			public ReadWriteParameters()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.ReadWriteParameters>.NativeClassPtr))
			{
			}

			// Token: 0x1700186A RID: 6250
			// (get) Token: 0x06006042 RID: 24642 RVA: 0x0020CA00 File Offset: 0x0020AC00
			// (set) Token: 0x06006043 RID: 24643 RVA: 0x0020CA34 File Offset: 0x0020AC34
			public unsafe Il2CppStructArray<byte> Buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteParameters.NativeFieldInfoPtr_Buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteParameters.NativeFieldInfoPtr_Buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700186B RID: 6251
			// (get) Token: 0x06006044 RID: 24644 RVA: 0x0020CA5C File Offset: 0x0020AC5C
			// (set) Token: 0x06006045 RID: 24645 RVA: 0x0020CA84 File Offset: 0x0020AC84
			public unsafe int Offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteParameters.NativeFieldInfoPtr_Offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteParameters.NativeFieldInfoPtr_Offset)) = value;
				}
			}

			// Token: 0x1700186C RID: 6252
			// (get) Token: 0x06006046 RID: 24646 RVA: 0x0020CAA8 File Offset: 0x0020ACA8
			// (set) Token: 0x06006047 RID: 24647 RVA: 0x0020CAD0 File Offset: 0x0020ACD0
			public unsafe int Count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteParameters.NativeFieldInfoPtr_Count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteParameters.NativeFieldInfoPtr_Count)) = value;
				}
			}

			// Token: 0x04005025 RID: 20517
			private static readonly IntPtr NativeFieldInfoPtr_Buffer;

			// Token: 0x04005026 RID: 20518
			private static readonly IntPtr NativeFieldInfoPtr_Offset;

			// Token: 0x04005027 RID: 20519
			private static readonly IntPtr NativeFieldInfoPtr_Count;
		}

		// Token: 0x02000792 RID: 1938
		public sealed class ReadWriteTask : Task<int>
		{
			// Token: 0x06006048 RID: 24648 RVA: 0x0020CAF4 File Offset: 0x0020ACF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372081, XrefRangeEnd = 1372083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ClearBeginState()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ReadWriteTask.NativeMethodInfoPtr_ClearBeginState_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006049 RID: 24649 RVA: 0x0020CB38 File Offset: 0x0020AD38
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1372099, RefRangeEnd = 1372101, XrefRangeStart = 1372083, XrefRangeEnd = 1372099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReadWriteTask(bool isRead, bool apm, Func<Object, int> function, Object state, Stream stream, Il2CppStructArray<byte> buffer, int offset, int count, AsyncCallback callback)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref isRead;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref apm;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(function);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ReadWriteTask.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Func_2_Object_Int32_Object_Stream_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600604A RID: 24650 RVA: 0x0020CC48 File Offset: 0x0020AE48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372101, XrefRangeEnd = 1372106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void InvokeAsyncCallback(Object completedTask)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(completedTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ReadWriteTask.NativeMethodInfoPtr_InvokeAsyncCallback_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600604B RID: 24651 RVA: 0x0020CC94 File Offset: 0x0020AE94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372106, XrefRangeEnd = 1372122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Threading_Tasks_ITaskCompletionAction_Invoke(Task completingTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ReadWriteTask.NativeMethodInfoPtr_System_Threading_Tasks_ITaskCompletionAction_Invoke_Private_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17001876 RID: 6262
			// (get) Token: 0x0600604C RID: 24652 RVA: 0x0020CCF0 File Offset: 0x0020AEF0
			public unsafe bool System.Threading.Tasks.ITaskCompletionAction.InvokeMayRunArbitraryCode
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ReadWriteTask.NativeMethodInfoPtr_System_Threading_Tasks_ITaskCompletionAction_get_InvokeMayRunArbitraryCode_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600604D RID: 24653 RVA: 0x0020CD40 File Offset: 0x0020AF40
			// Note: this type is marked as 'beforefieldinit'.
			static ReadWriteTask()
			{
				Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "ReadWriteTask");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr);
				Stream.ReadWriteTask.NativeFieldInfoPtr__isRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_isRead");
				Stream.ReadWriteTask.NativeFieldInfoPtr__apm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_apm");
				Stream.ReadWriteTask.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_stream");
				Stream.ReadWriteTask.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_buffer");
				Stream.ReadWriteTask.NativeFieldInfoPtr__offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_offset");
				Stream.ReadWriteTask.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_count");
				Stream.ReadWriteTask.NativeFieldInfoPtr__callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_callback");
				Stream.ReadWriteTask.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "_context");
				Stream.ReadWriteTask.NativeFieldInfoPtr_s_invokeAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, "s_invokeAsyncCallback");
				Stream.ReadWriteTask.NativeMethodInfoPtr_ClearBeginState_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, 100676236);
				Stream.ReadWriteTask.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Func_2_Object_Int32_Object_Stream_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, 100676237);
				Stream.ReadWriteTask.NativeMethodInfoPtr_InvokeAsyncCallback_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, 100676238);
				Stream.ReadWriteTask.NativeMethodInfoPtr_System_Threading_Tasks_ITaskCompletionAction_Invoke_Private_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, 100676239);
				Stream.ReadWriteTask.NativeMethodInfoPtr_System_Threading_Tasks_ITaskCompletionAction_get_InvokeMayRunArbitraryCode_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ReadWriteTask>.NativeClassPtr, 100676240);
			}

			// Token: 0x0600604E RID: 24654 RVA: 0x0020CE83 File Offset: 0x0020B083
			public ReadWriteTask(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700186D RID: 6253
			// (get) Token: 0x0600604F RID: 24655 RVA: 0x0020CE8C File Offset: 0x0020B08C
			// (set) Token: 0x06006050 RID: 24656 RVA: 0x0020CEB4 File Offset: 0x0020B0B4
			public unsafe bool _isRead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__isRead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__isRead)) = value;
				}
			}

			// Token: 0x1700186E RID: 6254
			// (get) Token: 0x06006051 RID: 24657 RVA: 0x0020CED8 File Offset: 0x0020B0D8
			// (set) Token: 0x06006052 RID: 24658 RVA: 0x0020CF00 File Offset: 0x0020B100
			public unsafe bool _apm
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__apm);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__apm)) = value;
				}
			}

			// Token: 0x1700186F RID: 6255
			// (get) Token: 0x06006053 RID: 24659 RVA: 0x0020CF24 File Offset: 0x0020B124
			// (set) Token: 0x06006054 RID: 24660 RVA: 0x0020CF58 File Offset: 0x0020B158
			public unsafe Stream _stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001870 RID: 6256
			// (get) Token: 0x06006055 RID: 24661 RVA: 0x0020CF80 File Offset: 0x0020B180
			// (set) Token: 0x06006056 RID: 24662 RVA: 0x0020CFB4 File Offset: 0x0020B1B4
			public unsafe Il2CppStructArray<byte> _buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001871 RID: 6257
			// (get) Token: 0x06006057 RID: 24663 RVA: 0x0020CFDC File Offset: 0x0020B1DC
			// (set) Token: 0x06006058 RID: 24664 RVA: 0x0020D004 File Offset: 0x0020B204
			public unsafe int _offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__offset)) = value;
				}
			}

			// Token: 0x17001872 RID: 6258
			// (get) Token: 0x06006059 RID: 24665 RVA: 0x0020D028 File Offset: 0x0020B228
			// (set) Token: 0x0600605A RID: 24666 RVA: 0x0020D050 File Offset: 0x0020B250
			public unsafe int _count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__count)) = value;
				}
			}

			// Token: 0x17001873 RID: 6259
			// (get) Token: 0x0600605B RID: 24667 RVA: 0x0020D074 File Offset: 0x0020B274
			// (set) Token: 0x0600605C RID: 24668 RVA: 0x0020D0A8 File Offset: 0x0020B2A8
			public unsafe AsyncCallback _callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001874 RID: 6260
			// (get) Token: 0x0600605D RID: 24669 RVA: 0x0020D0D0 File Offset: 0x0020B2D0
			// (set) Token: 0x0600605E RID: 24670 RVA: 0x0020D104 File Offset: 0x0020B304
			public unsafe ExecutionContext _context
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__context);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.ReadWriteTask.NativeFieldInfoPtr__context), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001875 RID: 6261
			// (get) Token: 0x0600605F RID: 24671 RVA: 0x0020D12C File Offset: 0x0020B32C
			// (set) Token: 0x06006060 RID: 24672 RVA: 0x0020D157 File Offset: 0x0020B357
			public unsafe static ContextCallback s_invokeAsyncCallback
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ReadWriteTask.NativeFieldInfoPtr_s_invokeAsyncCallback, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ReadWriteTask.NativeFieldInfoPtr_s_invokeAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04005028 RID: 20520
			private static readonly IntPtr NativeFieldInfoPtr__isRead;

			// Token: 0x04005029 RID: 20521
			private static readonly IntPtr NativeFieldInfoPtr__apm;

			// Token: 0x0400502A RID: 20522
			private static readonly IntPtr NativeFieldInfoPtr__stream;

			// Token: 0x0400502B RID: 20523
			private static readonly IntPtr NativeFieldInfoPtr__buffer;

			// Token: 0x0400502C RID: 20524
			private static readonly IntPtr NativeFieldInfoPtr__offset;

			// Token: 0x0400502D RID: 20525
			private static readonly IntPtr NativeFieldInfoPtr__count;

			// Token: 0x0400502E RID: 20526
			private static readonly IntPtr NativeFieldInfoPtr__callback;

			// Token: 0x0400502F RID: 20527
			private static readonly IntPtr NativeFieldInfoPtr__context;

			// Token: 0x04005030 RID: 20528
			private static readonly IntPtr NativeFieldInfoPtr_s_invokeAsyncCallback;

			// Token: 0x04005031 RID: 20529
			private static readonly IntPtr NativeMethodInfoPtr_ClearBeginState_Internal_Void_0;

			// Token: 0x04005032 RID: 20530
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Func_2_Object_Int32_Object_Stream_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_0;

			// Token: 0x04005033 RID: 20531
			private static readonly IntPtr NativeMethodInfoPtr_InvokeAsyncCallback_Private_Static_Void_Object_0;

			// Token: 0x04005034 RID: 20532
			private static readonly IntPtr NativeMethodInfoPtr_System_Threading_Tasks_ITaskCompletionAction_Invoke_Private_Virtual_Final_New_Void_Task_0;

			// Token: 0x04005035 RID: 20533
			private static readonly IntPtr NativeMethodInfoPtr_System_Threading_Tasks_ITaskCompletionAction_get_InvokeMayRunArbitraryCode_Private_Virtual_Final_New_get_Boolean_0;
		}

		// Token: 0x02000793 RID: 1939
		public sealed class NullStream : Stream
		{
			// Token: 0x06006061 RID: 24673 RVA: 0x0020D16C File Offset: 0x0020B36C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372122, XrefRangeEnd = 1372126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NullStream()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001878 RID: 6264
			// (get) Token: 0x06006062 RID: 24674 RVA: 0x0020D1B8 File Offset: 0x0020B3B8
			public unsafe override bool CanRead
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17001879 RID: 6265
			// (get) Token: 0x06006063 RID: 24675 RVA: 0x0020D208 File Offset: 0x0020B408
			public unsafe override bool CanWrite
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700187A RID: 6266
			// (get) Token: 0x06006064 RID: 24676 RVA: 0x0020D258 File Offset: 0x0020B458
			public unsafe override bool CanSeek
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700187B RID: 6267
			// (get) Token: 0x06006065 RID: 24677 RVA: 0x0020D2A8 File Offset: 0x0020B4A8
			public unsafe override long Length
			{
				[CallerCount(113)]
				[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700187C RID: 6268
			// (get) Token: 0x06006066 RID: 24678 RVA: 0x0020D2F8 File Offset: 0x0020B4F8
			// (set) Token: 0x06006067 RID: 24679 RVA: 0x0020D348 File Offset: 0x0020B548
			public unsafe override long Position
			{
				[CallerCount(113)]
				[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06006068 RID: 24680 RVA: 0x0020D39C File Offset: 0x0020B59C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372126, XrefRangeEnd = 1372127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Stream_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006069 RID: 24681 RVA: 0x0020D408 File Offset: 0x0020B608
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372127, XrefRangeEnd = 1372136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_CopyToAsync_Public_Virtual_Task_Stream_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x0600606A RID: 24682 RVA: 0x0020D4A8 File Offset: 0x0020B6A8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600606B RID: 24683 RVA: 0x0020D4FC File Offset: 0x0020B6FC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Flush()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600606C RID: 24684 RVA: 0x0020D540 File Offset: 0x0020B740
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372136, XrefRangeEnd = 1372144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Task FlushAsync(CancellationToken cancellationToken)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600606D RID: 24685 RVA: 0x0020D5B4 File Offset: 0x0020B7B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372144, XrefRangeEnd = 1372148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600606E RID: 24686 RVA: 0x0020D678 File Offset: 0x0020B878
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372148, XrefRangeEnd = 1372154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int EndRead(IAsyncResult asyncResult)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600606F RID: 24687 RVA: 0x0020D6E0 File Offset: 0x0020B8E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372154, XrefRangeEnd = 1372158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06006070 RID: 24688 RVA: 0x0020D7A4 File Offset: 0x0020B9A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372158, XrefRangeEnd = 1372164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void EndWrite(IAsyncResult asyncResult)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06006071 RID: 24689 RVA: 0x0020D800 File Offset: 0x0020BA00
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06006072 RID: 24690 RVA: 0x0020D890 File Offset: 0x0020BA90
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Read(Span<byte> buffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06006073 RID: 24691 RVA: 0x0020D8FC File Offset: 0x0020BAFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372164, XrefRangeEnd = 1372168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
			}

			// Token: 0x06006074 RID: 24692 RVA: 0x0020D9AC File Offset: 0x0020BBAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372168, XrefRangeEnd = 1372170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTask<int>(intPtr);
			}

			// Token: 0x06006075 RID: 24693 RVA: 0x0020DA30 File Offset: 0x0020BC30
			[CallerCount(0)]
			public unsafe override int ReadByte()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06006076 RID: 24694 RVA: 0x0020DA80 File Offset: 0x0020BC80
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006077 RID: 24695 RVA: 0x0020DB00 File Offset: 0x0020BD00
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Write(ReadOnlySpan<byte> buffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06006078 RID: 24696 RVA: 0x0020DB60 File Offset: 0x0020BD60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372170, XrefRangeEnd = 1372178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x06006079 RID: 24697 RVA: 0x0020DC10 File Offset: 0x0020BE10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372178, XrefRangeEnd = 1372188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTask(intPtr);
			}

			// Token: 0x0600607A RID: 24698 RVA: 0x0020DC94 File Offset: 0x0020BE94
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void WriteByte(byte value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600607B RID: 24699 RVA: 0x0020DCE8 File Offset: 0x0020BEE8
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600607C RID: 24700 RVA: 0x0020DD60 File Offset: 0x0020BF60
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SetLength(long length)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref length;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.NullStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600607D RID: 24701 RVA: 0x0020DDB4 File Offset: 0x0020BFB4
			// Note: this type is marked as 'beforefieldinit'.
			static NullStream()
			{
				Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "NullStream");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr);
				Stream.NullStream.NativeFieldInfoPtr_s_zeroTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, "s_zeroTask");
				Stream.NullStream.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676241);
				Stream.NullStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676242);
				Stream.NullStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676243);
				Stream.NullStream.NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676244);
				Stream.NullStream.NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676245);
				Stream.NullStream.NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676246);
				Stream.NullStream.NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676247);
				Stream.NullStream.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676248);
				Stream.NullStream.NativeMethodInfoPtr_CopyToAsync_Public_Virtual_Task_Stream_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676249);
				Stream.NullStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676250);
				Stream.NullStream.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676251);
				Stream.NullStream.NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676252);
				Stream.NullStream.NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676253);
				Stream.NullStream.NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676254);
				Stream.NullStream.NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676255);
				Stream.NullStream.NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676256);
				Stream.NullStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676257);
				Stream.NullStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676258);
				Stream.NullStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676259);
				Stream.NullStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676260);
				Stream.NullStream.NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676261);
				Stream.NullStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676262);
				Stream.NullStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676263);
				Stream.NullStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676264);
				Stream.NullStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676265);
				Stream.NullStream.NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676266);
				Stream.NullStream.NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676267);
				Stream.NullStream.NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.NullStream>.NativeClassPtr, 100676268);
			}

			// Token: 0x0600607E RID: 24702 RVA: 0x000FCE64 File Offset: 0x000FB064
			public NullStream(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001877 RID: 6263
			// (get) Token: 0x0600607F RID: 24703 RVA: 0x0020E024 File Offset: 0x0020C224
			// (set) Token: 0x06006080 RID: 24704 RVA: 0x0020E04F File Offset: 0x0020C24F
			public unsafe static Task<int> s_zeroTask
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.NullStream.NativeFieldInfoPtr_s_zeroTask, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.NullStream.NativeFieldInfoPtr_s_zeroTask, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04005036 RID: 20534
			private static readonly IntPtr NativeFieldInfoPtr_s_zeroTask;

			// Token: 0x04005037 RID: 20535
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04005038 RID: 20536
			private static readonly IntPtr NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0;

			// Token: 0x04005039 RID: 20537
			private static readonly IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0;

			// Token: 0x0400503A RID: 20538
			private static readonly IntPtr NativeMethodInfoPtr_get_CanSeek_Public_Virtual_get_Boolean_0;

			// Token: 0x0400503B RID: 20539
			private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Virtual_get_Int64_0;

			// Token: 0x0400503C RID: 20540
			private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_Virtual_get_Int64_0;

			// Token: 0x0400503D RID: 20541
			private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_Virtual_set_Void_Int64_0;

			// Token: 0x0400503E RID: 20542
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Stream_Int32_0;

			// Token: 0x0400503F RID: 20543
			private static readonly IntPtr NativeMethodInfoPtr_CopyToAsync_Public_Virtual_Task_Stream_Int32_CancellationToken_0;

			// Token: 0x04005040 RID: 20544
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

			// Token: 0x04005041 RID: 20545
			private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

			// Token: 0x04005042 RID: 20546
			private static readonly IntPtr NativeMethodInfoPtr_FlushAsync_Public_Virtual_Task_CancellationToken_0;

			// Token: 0x04005043 RID: 20547
			private static readonly IntPtr NativeMethodInfoPtr_BeginRead_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x04005044 RID: 20548
			private static readonly IntPtr NativeMethodInfoPtr_EndRead_Public_Virtual_Int32_IAsyncResult_0;

			// Token: 0x04005045 RID: 20549
			private static readonly IntPtr NativeMethodInfoPtr_BeginWrite_Public_Virtual_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x04005046 RID: 20550
			private static readonly IntPtr NativeMethodInfoPtr_EndWrite_Public_Virtual_Void_IAsyncResult_0;

			// Token: 0x04005047 RID: 20551
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

			// Token: 0x04005048 RID: 20552
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0;

			// Token: 0x04005049 RID: 20553
			private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

			// Token: 0x0400504A RID: 20554
			private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_ValueTask_1_Int32_Memory_1_Byte_CancellationToken_0;

			// Token: 0x0400504B RID: 20555
			private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Public_Virtual_Int32_0;

			// Token: 0x0400504C RID: 20556
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

			// Token: 0x0400504D RID: 20557
			private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0;

			// Token: 0x0400504E RID: 20558
			private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

			// Token: 0x0400504F RID: 20559
			private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_ValueTask_ReadOnlyMemory_1_Byte_CancellationToken_0;

			// Token: 0x04005050 RID: 20560
			private static readonly IntPtr NativeMethodInfoPtr_WriteByte_Public_Virtual_Void_Byte_0;

			// Token: 0x04005051 RID: 20561
			private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Int64_Int64_SeekOrigin_0;

			// Token: 0x04005052 RID: 20562
			private static readonly IntPtr NativeMethodInfoPtr_SetLength_Public_Virtual_Void_Int64_0;
		}

		// Token: 0x02000794 RID: 1940
		public sealed class SynchronousAsyncResult : Object
		{
			// Token: 0x06006081 RID: 24705 RVA: 0x0020E064 File Offset: 0x0020C264
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372192, XrefRangeEnd = 1372194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynchronousAsyncResult(int bytesRead, Object asyncStateObject)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bytesRead;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncStateObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006082 RID: 24706 RVA: 0x0020E0DC File Offset: 0x0020C2DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372194, XrefRangeEnd = 1372196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynchronousAsyncResult(Object asyncStateObject)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncStateObject);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06006083 RID: 24707 RVA: 0x0020E140 File Offset: 0x0020C340
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1372200, RefRangeEnd = 1372202, XrefRangeStart = 1372196, XrefRangeEnd = 1372200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SynchronousAsyncResult(Exception ex, Object asyncStateObject, bool isWrite)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ex);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncStateObject);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isWrite;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Exception_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001883 RID: 6275
			// (get) Token: 0x06006084 RID: 24708 RVA: 0x0020E1D0 File Offset: 0x0020C3D0
			public unsafe bool IsCompleted
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17001884 RID: 6276
			// (get) Token: 0x06006085 RID: 24709 RVA: 0x0020E220 File Offset: 0x0020C420
			public unsafe WaitHandle AsyncWaitHandle
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372202, XrefRangeEnd = 1372221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr3) : null;
				}
			}

			// Token: 0x17001885 RID: 6277
			// (get) Token: 0x06006086 RID: 24710 RVA: 0x0020E278 File Offset: 0x0020C478
			public unsafe Object AsyncState
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x17001886 RID: 6278
			// (get) Token: 0x06006087 RID: 24711 RVA: 0x0020E2D0 File Offset: 0x0020C4D0
			public unsafe bool CompletedSynchronously
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06006088 RID: 24712 RVA: 0x0020E320 File Offset: 0x0020C520
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372221, XrefRangeEnd = 1372222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ThrowIfError()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr_ThrowIfError_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006089 RID: 24713 RVA: 0x0020E364 File Offset: 0x0020C564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372222, XrefRangeEnd = 1372225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int EndRead(IAsyncResult asyncResult)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr_EndRead_Internal_Static_Int32_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600608A RID: 24714 RVA: 0x0020E3BC File Offset: 0x0020C5BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372225, XrefRangeEnd = 1372228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void EndWrite(IAsyncResult asyncResult)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.NativeMethodInfoPtr_EndWrite_Internal_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600608B RID: 24715 RVA: 0x0020E408 File Offset: 0x0020C608
			// Note: this type is marked as 'beforefieldinit'.
			static SynchronousAsyncResult()
			{
				Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "SynchronousAsyncResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr);
				Stream.SynchronousAsyncResult.NativeFieldInfoPtr__stateObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, "_stateObject");
				Stream.SynchronousAsyncResult.NativeFieldInfoPtr__isWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, "_isWrite");
				Stream.SynchronousAsyncResult.NativeFieldInfoPtr__waitHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, "_waitHandle");
				Stream.SynchronousAsyncResult.NativeFieldInfoPtr__exceptionInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, "_exceptionInfo");
				Stream.SynchronousAsyncResult.NativeFieldInfoPtr__endXxxCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, "_endXxxCalled");
				Stream.SynchronousAsyncResult.NativeFieldInfoPtr__bytesRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, "_bytesRead");
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676270);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676271);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Exception_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676272);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676273);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676274);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676275);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676276);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr_ThrowIfError_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676277);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr_EndRead_Internal_Static_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676278);
				Stream.SynchronousAsyncResult.NativeMethodInfoPtr_EndWrite_Internal_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, 100676279);
			}

			// Token: 0x0600608C RID: 24716 RVA: 0x0000215C File Offset: 0x0000035C
			public SynchronousAsyncResult(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700187D RID: 6269
			// (get) Token: 0x0600608D RID: 24717 RVA: 0x0020E574 File Offset: 0x0020C774
			// (set) Token: 0x0600608E RID: 24718 RVA: 0x0020E5A8 File Offset: 0x0020C7A8
			public unsafe Object _stateObject
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__stateObject);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__stateObject), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700187E RID: 6270
			// (get) Token: 0x0600608F RID: 24719 RVA: 0x0020E5D0 File Offset: 0x0020C7D0
			// (set) Token: 0x06006090 RID: 24720 RVA: 0x0020E5F8 File Offset: 0x0020C7F8
			public unsafe bool _isWrite
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__isWrite);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__isWrite)) = value;
				}
			}

			// Token: 0x1700187F RID: 6271
			// (get) Token: 0x06006091 RID: 24721 RVA: 0x0020E61C File Offset: 0x0020C81C
			// (set) Token: 0x06006092 RID: 24722 RVA: 0x0020E650 File Offset: 0x0020C850
			public unsafe ManualResetEvent _waitHandle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__waitHandle);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__waitHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001880 RID: 6272
			// (get) Token: 0x06006093 RID: 24723 RVA: 0x0020E678 File Offset: 0x0020C878
			// (set) Token: 0x06006094 RID: 24724 RVA: 0x0020E6AC File Offset: 0x0020C8AC
			public unsafe ExceptionDispatchInfo _exceptionInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__exceptionInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__exceptionInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001881 RID: 6273
			// (get) Token: 0x06006095 RID: 24725 RVA: 0x0020E6D4 File Offset: 0x0020C8D4
			// (set) Token: 0x06006096 RID: 24726 RVA: 0x0020E6FC File Offset: 0x0020C8FC
			public unsafe bool _endXxxCalled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__endXxxCalled);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__endXxxCalled)) = value;
				}
			}

			// Token: 0x17001882 RID: 6274
			// (get) Token: 0x06006097 RID: 24727 RVA: 0x0020E720 File Offset: 0x0020C920
			// (set) Token: 0x06006098 RID: 24728 RVA: 0x0020E748 File Offset: 0x0020C948
			public unsafe int _bytesRead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__bytesRead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.SynchronousAsyncResult.NativeFieldInfoPtr__bytesRead)) = value;
				}
			}

			// Token: 0x04005053 RID: 20563
			private static readonly IntPtr NativeFieldInfoPtr__stateObject;

			// Token: 0x04005054 RID: 20564
			private static readonly IntPtr NativeFieldInfoPtr__isWrite;

			// Token: 0x04005055 RID: 20565
			private static readonly IntPtr NativeFieldInfoPtr__waitHandle;

			// Token: 0x04005056 RID: 20566
			private static readonly IntPtr NativeFieldInfoPtr__exceptionInfo;

			// Token: 0x04005057 RID: 20567
			private static readonly IntPtr NativeFieldInfoPtr__endXxxCalled;

			// Token: 0x04005058 RID: 20568
			private static readonly IntPtr NativeFieldInfoPtr__bytesRead;

			// Token: 0x04005059 RID: 20569
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0;

			// Token: 0x0400505A RID: 20570
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_0;

			// Token: 0x0400505B RID: 20571
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Exception_Object_Boolean_0;

			// Token: 0x0400505C RID: 20572
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x0400505D RID: 20573
			private static readonly IntPtr NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0;

			// Token: 0x0400505E RID: 20574
			private static readonly IntPtr NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x0400505F RID: 20575
			private static readonly IntPtr NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04005060 RID: 20576
			private static readonly IntPtr NativeMethodInfoPtr_ThrowIfError_Internal_Void_0;

			// Token: 0x04005061 RID: 20577
			private static readonly IntPtr NativeMethodInfoPtr_EndRead_Internal_Static_Int32_IAsyncResult_0;

			// Token: 0x04005062 RID: 20578
			private static readonly IntPtr NativeMethodInfoPtr_EndWrite_Internal_Static_Void_IAsyncResult_0;

			// Token: 0x02000795 RID: 1941
			[ObfuscatedName("System.IO.Stream/SynchronousAsyncResult/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique : Object
			{
				// Token: 0x06006099 RID: 24729 RVA: 0x0020E76C File Offset: 0x0020C96C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600609A RID: 24730 RVA: 0x0020E7B8 File Offset: 0x0020C9B8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372188, XrefRangeEnd = 1372192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ManualResetEvent _get_AsyncWaitHandle_b__12_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__get_AsyncWaitHandle_b__12_0_Internal_ManualResetEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr3) : null;
				}

				// Token: 0x0600609B RID: 24731 RVA: 0x0020E810 File Offset: 0x0020CA10
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique()
				{
					Il2CppClassPointerStore<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream.SynchronousAsyncResult>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr);
					Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, "<>9");
					Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, "<>9__12_0");
					Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, 100676281);
					Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__get_AsyncWaitHandle_b__12_0_Internal_ManualResetEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, 100676282);
				}

				// Token: 0x0600609C RID: 24732 RVA: 0x0000215C File Offset: 0x0000035C
				public ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17001887 RID: 6279
				// (get) Token: 0x0600609D RID: 24733 RVA: 0x0020E88C File Offset: 0x0020CA8C
				// (set) Token: 0x0600609E RID: 24734 RVA: 0x0020E8B7 File Offset: 0x0020CAB7
				public unsafe static Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17001888 RID: 6280
				// (get) Token: 0x0600609F RID: 24735 RVA: 0x0020E8CC File Offset: 0x0020CACC
				// (set) Token: 0x060060A0 RID: 24736 RVA: 0x0020E8F7 File Offset: 0x0020CAF7
				public unsafe static Func<ManualResetEvent> __9__12_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ManualResetEvent>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(Stream.SynchronousAsyncResult.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04005063 RID: 20579
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04005064 RID: 20580
				private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

				// Token: 0x04005065 RID: 20581
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04005066 RID: 20582
				private static readonly IntPtr NativeMethodInfoPtr__get_AsyncWaitHandle_b__12_0_Internal_ManualResetEvent_0;
			}
		}

		// Token: 0x02000796 RID: 1942
		[ObfuscatedName("System.IO.Stream/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique : Object
		{
			// Token: 0x060060A1 RID: 24737 RVA: 0x0020E90C File Offset: 0x0020CB0C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060060A2 RID: 24738 RVA: 0x0020E958 File Offset: 0x0020CB58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372228, XrefRangeEnd = 1372232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SemaphoreSlim _EnsureAsyncActiveSemaphoreInitialized_b__4_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__EnsureAsyncActiveSemaphoreInitialized_b__4_0_Internal_SemaphoreSlim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr3) : null;
			}

			// Token: 0x060060A3 RID: 24739 RVA: 0x0020E9B0 File Offset: 0x0020CBB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372232, XrefRangeEnd = 1372236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FlushAsync_b__37_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__FlushAsync_b__37_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060060A4 RID: 24740 RVA: 0x0020EA0C File Offset: 0x0020CC0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372236, XrefRangeEnd = 1372249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _BeginReadInternal_b__40_0(Object <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<p0>);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginReadInternal_b__40_0_Internal_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060060A5 RID: 24741 RVA: 0x0020EA74 File Offset: 0x0020CC74
			[CallerCount(0)]
			public unsafe IAsyncResult _BeginEndReadAsync_b__45_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndReadAsync_b__45_0_Internal_IAsyncResult_Stream_ReadWriteParameters_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060060A6 RID: 24742 RVA: 0x0020EB30 File Offset: 0x0020CD30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372249, XrefRangeEnd = 1372250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _BeginEndReadAsync_b__45_1(Stream stream, IAsyncResult asyncResult)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndReadAsync_b__45_1_Internal_Int32_Stream_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060060A7 RID: 24743 RVA: 0x0020EBB0 File Offset: 0x0020CDB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372250, XrefRangeEnd = 1372263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _BeginWriteInternal_b__48_0(Object <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<p0>);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginWriteInternal_b__48_0_Internal_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060060A8 RID: 24744 RVA: 0x0020EC18 File Offset: 0x0020CE18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372263, XrefRangeEnd = 1372277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RunReadWriteTaskWhenReady_b__49_0(Task t, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__RunReadWriteTaskWhenReady_b__49_0_Internal_Void_Task_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060060A9 RID: 24745 RVA: 0x0020EC8C File Offset: 0x0020CE8C
			[CallerCount(0)]
			public unsafe IAsyncResult _BeginEndWriteAsync_b__58_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndWriteAsync_b__58_0_Internal_IAsyncResult_Stream_ReadWriteParameters_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060060AA RID: 24746 RVA: 0x0020ED48 File Offset: 0x0020CF48
			[CallerCount(0)]
			public unsafe VoidTaskResult _BeginEndWriteAsync_b__58_1(Stream stream, IAsyncResult asyncResult)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndWriteAsync_b__58_1_Internal_VoidTaskResult_Stream_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060060AB RID: 24747 RVA: 0x0020EDC8 File Offset: 0x0020CFC8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique()
			{
				Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__4_0");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__37_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__37_0");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__40_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__40_0");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__45_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__45_0");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__45_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__45_1");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__48_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__48_0");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__49_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__49_0");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__58_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__58_0");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__58_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, "<>9__58_1");
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676284);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__EnsureAsyncActiveSemaphoreInitialized_b__4_0_Internal_SemaphoreSlim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676285);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__FlushAsync_b__37_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676286);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginReadInternal_b__40_0_Internal_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676287);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndReadAsync_b__45_0_Internal_IAsyncResult_Stream_ReadWriteParameters_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676288);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndReadAsync_b__45_1_Internal_Int32_Stream_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676289);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginWriteInternal_b__48_0_Internal_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676290);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__RunReadWriteTaskWhenReady_b__49_0_Internal_Void_Task_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676291);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndWriteAsync_b__58_0_Internal_IAsyncResult_Stream_ReadWriteParameters_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676292);
				Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeMethodInfoPtr__BeginEndWriteAsync_b__58_1_Internal_VoidTaskResult_Stream_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>.NativeClassPtr, 100676293);
			}

			// Token: 0x060060AC RID: 24748 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001889 RID: 6281
			// (get) Token: 0x060060AD RID: 24749 RVA: 0x0020EF84 File Offset: 0x0020D184
			// (set) Token: 0x060060AE RID: 24750 RVA: 0x0020EFAF File Offset: 0x0020D1AF
			public unsafe static Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700188A RID: 6282
			// (get) Token: 0x060060AF RID: 24751 RVA: 0x0020EFC4 File Offset: 0x0020D1C4
			// (set) Token: 0x060060B0 RID: 24752 RVA: 0x0020EFEF File Offset: 0x0020D1EF
			public unsafe static Func<SemaphoreSlim> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SemaphoreSlim>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700188B RID: 6283
			// (get) Token: 0x060060B1 RID: 24753 RVA: 0x0020F004 File Offset: 0x0020D204
			// (set) Token: 0x060060B2 RID: 24754 RVA: 0x0020F02F File Offset: 0x0020D22F
			public unsafe static Action<Object> __9__37_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__37_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__37_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700188C RID: 6284
			// (get) Token: 0x060060B3 RID: 24755 RVA: 0x0020F044 File Offset: 0x0020D244
			// (set) Token: 0x060060B4 RID: 24756 RVA: 0x0020F06F File Offset: 0x0020D26F
			public unsafe static Func<Object, int> __9__40_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__40_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__40_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700188D RID: 6285
			// (get) Token: 0x060060B5 RID: 24757 RVA: 0x0020F084 File Offset: 0x0020D284
			// (set) Token: 0x060060B6 RID: 24758 RVA: 0x0020F0AF File Offset: 0x0020D2AF
			public unsafe static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, Object, IAsyncResult> __9__45_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__45_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Stream, Stream.ReadWriteParameters, AsyncCallback, Object, IAsyncResult>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__45_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700188E RID: 6286
			// (get) Token: 0x060060B7 RID: 24759 RVA: 0x0020F0C4 File Offset: 0x0020D2C4
			// (set) Token: 0x060060B8 RID: 24760 RVA: 0x0020F0EF File Offset: 0x0020D2EF
			public unsafe static Func<Stream, IAsyncResult, int> __9__45_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__45_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Stream, IAsyncResult, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__45_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700188F RID: 6287
			// (get) Token: 0x060060B9 RID: 24761 RVA: 0x0020F104 File Offset: 0x0020D304
			// (set) Token: 0x060060BA RID: 24762 RVA: 0x0020F12F File Offset: 0x0020D32F
			public unsafe static Func<Object, int> __9__48_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__48_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__48_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001890 RID: 6288
			// (get) Token: 0x060060BB RID: 24763 RVA: 0x0020F144 File Offset: 0x0020D344
			// (set) Token: 0x060060BC RID: 24764 RVA: 0x0020F16F File Offset: 0x0020D36F
			public unsafe static Action<Task, Object> __9__49_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__49_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Task, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__49_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001891 RID: 6289
			// (get) Token: 0x060060BD RID: 24765 RVA: 0x0020F184 File Offset: 0x0020D384
			// (set) Token: 0x060060BE RID: 24766 RVA: 0x0020F1AF File Offset: 0x0020D3AF
			public unsafe static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, Object, IAsyncResult> __9__58_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__58_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Stream, Stream.ReadWriteParameters, AsyncCallback, Object, IAsyncResult>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__58_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001892 RID: 6290
			// (get) Token: 0x060060BF RID: 24767 RVA: 0x0020F1C4 File Offset: 0x0020D3C4
			// (set) Token: 0x060060C0 RID: 24768 RVA: 0x0020F1EF File Offset: 0x0020D3EF
			public unsafe static Func<Stream, IAsyncResult, VoidTaskResult> __9__58_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__58_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Stream, IAsyncResult, VoidTaskResult>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Stream.ObjectCompilerGeneratedNPrivateSealedObFu1SeAc21ObFuInUnique.NativeFieldInfoPtr___9__58_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04005067 RID: 20583
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04005068 RID: 20584
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04005069 RID: 20585
			private static readonly IntPtr NativeFieldInfoPtr___9__37_0;

			// Token: 0x0400506A RID: 20586
			private static readonly IntPtr NativeFieldInfoPtr___9__40_0;

			// Token: 0x0400506B RID: 20587
			private static readonly IntPtr NativeFieldInfoPtr___9__45_0;

			// Token: 0x0400506C RID: 20588
			private static readonly IntPtr NativeFieldInfoPtr___9__45_1;

			// Token: 0x0400506D RID: 20589
			private static readonly IntPtr NativeFieldInfoPtr___9__48_0;

			// Token: 0x0400506E RID: 20590
			private static readonly IntPtr NativeFieldInfoPtr___9__49_0;

			// Token: 0x0400506F RID: 20591
			private static readonly IntPtr NativeFieldInfoPtr___9__58_0;

			// Token: 0x04005070 RID: 20592
			private static readonly IntPtr NativeFieldInfoPtr___9__58_1;

			// Token: 0x04005071 RID: 20593
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04005072 RID: 20594
			private static readonly IntPtr NativeMethodInfoPtr__EnsureAsyncActiveSemaphoreInitialized_b__4_0_Internal_SemaphoreSlim_0;

			// Token: 0x04005073 RID: 20595
			private static readonly IntPtr NativeMethodInfoPtr__FlushAsync_b__37_0_Internal_Void_Object_0;

			// Token: 0x04005074 RID: 20596
			private static readonly IntPtr NativeMethodInfoPtr__BeginReadInternal_b__40_0_Internal_Int32_Object_0;

			// Token: 0x04005075 RID: 20597
			private static readonly IntPtr NativeMethodInfoPtr__BeginEndReadAsync_b__45_0_Internal_IAsyncResult_Stream_ReadWriteParameters_AsyncCallback_Object_0;

			// Token: 0x04005076 RID: 20598
			private static readonly IntPtr NativeMethodInfoPtr__BeginEndReadAsync_b__45_1_Internal_Int32_Stream_IAsyncResult_0;

			// Token: 0x04005077 RID: 20599
			private static readonly IntPtr NativeMethodInfoPtr__BeginWriteInternal_b__48_0_Internal_Int32_Object_0;

			// Token: 0x04005078 RID: 20600
			private static readonly IntPtr NativeMethodInfoPtr__RunReadWriteTaskWhenReady_b__49_0_Internal_Void_Task_Object_0;

			// Token: 0x04005079 RID: 20601
			private static readonly IntPtr NativeMethodInfoPtr__BeginEndWriteAsync_b__58_0_Internal_IAsyncResult_Stream_ReadWriteParameters_AsyncCallback_Object_0;

			// Token: 0x0400507A RID: 20602
			private static readonly IntPtr NativeMethodInfoPtr__BeginEndWriteAsync_b__58_1_Internal_VoidTaskResult_Stream_IAsyncResult_0;
		}

		// Token: 0x02000797 RID: 1943
		[ObfuscatedName("System.IO.Stream/<CopyToAsyncInternal>d__28")]
		public sealed class _CopyToAsyncInternal_d__28 : ValueType
		{
			// Token: 0x060060C1 RID: 24769 RVA: 0x0020F204 File Offset: 0x0020D404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372277, XrefRangeEnd = 1372345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream._CopyToAsyncInternal_d__28.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060060C2 RID: 24770 RVA: 0x0020F24C File Offset: 0x0020D44C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372345, XrefRangeEnd = 1372349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream._CopyToAsyncInternal_d__28.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060060C3 RID: 24771 RVA: 0x0020F2AC File Offset: 0x0020D4AC
			// Note: this type is marked as 'beforefieldinit'.
			static _CopyToAsyncInternal_d__28()
			{
				Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "<CopyToAsyncInternal>d__28");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr);
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "<>1__state");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "<>t__builder");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "bufferSize");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_field_Public_Stream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "<>4__this");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "cancellationToken");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_destination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "destination");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr__buffer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "<buffer>5__2");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "<>u__1");
				Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, "<>u__2");
				Stream._CopyToAsyncInternal_d__28.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, 100676294);
				Stream._CopyToAsyncInternal_d__28.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr, 100676295);
			}

			// Token: 0x060060C4 RID: 24772 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _CopyToAsyncInternal_d__28(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060060C5 RID: 24773 RVA: 0x0020F3B3 File Offset: 0x0020D5B3
			public _CopyToAsyncInternal_d__28()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream._CopyToAsyncInternal_d__28>.NativeClassPtr))
			{
			}

			// Token: 0x17001893 RID: 6291
			// (get) Token: 0x060060C6 RID: 24774 RVA: 0x0020F3C8 File Offset: 0x0020D5C8
			// (set) Token: 0x060060C7 RID: 24775 RVA: 0x0020F3F0 File Offset: 0x0020D5F0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17001894 RID: 6292
			// (get) Token: 0x060060C8 RID: 24776 RVA: 0x0020F414 File Offset: 0x0020D614
			// (set) Token: 0x060060C9 RID: 24777 RVA: 0x0020F446 File Offset: 0x0020D646
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001895 RID: 6293
			// (get) Token: 0x060060CA RID: 24778 RVA: 0x0020F47C File Offset: 0x0020D67C
			// (set) Token: 0x060060CB RID: 24779 RVA: 0x0020F4A4 File Offset: 0x0020D6A4
			public unsafe int bufferSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_bufferSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_bufferSize)) = value;
				}
			}

			// Token: 0x17001896 RID: 6294
			// (get) Token: 0x060060CC RID: 24780 RVA: 0x0020F4C8 File Offset: 0x0020D6C8
			// (set) Token: 0x060060CD RID: 24781 RVA: 0x0020F4FC File Offset: 0x0020D6FC
			public unsafe Stream field_Public_Stream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_field_Public_Stream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_field_Public_Stream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001897 RID: 6295
			// (get) Token: 0x060060CE RID: 24782 RVA: 0x0020F524 File Offset: 0x0020D724
			// (set) Token: 0x060060CF RID: 24783 RVA: 0x0020F556 File Offset: 0x0020D756
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001898 RID: 6296
			// (get) Token: 0x060060D0 RID: 24784 RVA: 0x0020F58C File Offset: 0x0020D78C
			// (set) Token: 0x060060D1 RID: 24785 RVA: 0x0020F5C0 File Offset: 0x0020D7C0
			public unsafe Stream destination
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_destination);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr_destination), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001899 RID: 6297
			// (get) Token: 0x060060D2 RID: 24786 RVA: 0x0020F5E8 File Offset: 0x0020D7E8
			// (set) Token: 0x060060D3 RID: 24787 RVA: 0x0020F61C File Offset: 0x0020D81C
			public unsafe Il2CppStructArray<byte> _buffer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr__buffer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr__buffer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700189A RID: 6298
			// (get) Token: 0x060060D4 RID: 24788 RVA: 0x0020F644 File Offset: 0x0020D844
			// (set) Token: 0x060060D5 RID: 24789 RVA: 0x0020F676 File Offset: 0x0020D876
			public ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___u__1);
					return new ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700189B RID: 6299
			// (get) Token: 0x060060D6 RID: 24790 RVA: 0x0020F6AC File Offset: 0x0020D8AC
			// (set) Token: 0x060060D7 RID: 24791 RVA: 0x0020F6DE File Offset: 0x0020D8DE
			public ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___u__2);
					return new ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._CopyToAsyncInternal_d__28.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400507B RID: 20603
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400507C RID: 20604
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400507D RID: 20605
			private static readonly IntPtr NativeFieldInfoPtr_bufferSize;

			// Token: 0x0400507E RID: 20606
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Stream_0;

			// Token: 0x0400507F RID: 20607
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04005080 RID: 20608
			private static readonly IntPtr NativeFieldInfoPtr_destination;

			// Token: 0x04005081 RID: 20609
			private static readonly IntPtr NativeFieldInfoPtr__buffer_5__2;

			// Token: 0x04005082 RID: 20610
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04005083 RID: 20611
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04005084 RID: 20612
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04005085 RID: 20613
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000798 RID: 1944
		[ObfuscatedName("System.IO.Stream/<FinishWriteAsync>d__57")]
		public sealed class _FinishWriteAsync_d__57 : ValueType
		{
			// Token: 0x060060D8 RID: 24792 RVA: 0x0020F714 File Offset: 0x0020D914
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372349, XrefRangeEnd = 1372361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream._FinishWriteAsync_d__57.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060060D9 RID: 24793 RVA: 0x0020F75C File Offset: 0x0020D95C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372361, XrefRangeEnd = 1372365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream._FinishWriteAsync_d__57.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060060DA RID: 24794 RVA: 0x0020F7BC File Offset: 0x0020D9BC
			// Note: this type is marked as 'beforefieldinit'.
			static _FinishWriteAsync_d__57()
			{
				Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "<FinishWriteAsync>d__57");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr);
				Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr, "<>1__state");
				Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr, "<>t__builder");
				Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_writeTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr, "writeTask");
				Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_localBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr, "localBuffer");
				Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr, "<>u__1");
				Stream._FinishWriteAsync_d__57.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr, 100676296);
				Stream._FinishWriteAsync_d__57.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr, 100676297);
			}

			// Token: 0x060060DB RID: 24795 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _FinishWriteAsync_d__57(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060060DC RID: 24796 RVA: 0x0020F873 File Offset: 0x0020DA73
			public _FinishWriteAsync_d__57()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream._FinishWriteAsync_d__57>.NativeClassPtr))
			{
			}

			// Token: 0x1700189C RID: 6300
			// (get) Token: 0x060060DD RID: 24797 RVA: 0x0020F888 File Offset: 0x0020DA88
			// (set) Token: 0x060060DE RID: 24798 RVA: 0x0020F8B0 File Offset: 0x0020DAB0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700189D RID: 6301
			// (get) Token: 0x060060DF RID: 24799 RVA: 0x0020F8D4 File Offset: 0x0020DAD4
			// (set) Token: 0x060060E0 RID: 24800 RVA: 0x0020F906 File Offset: 0x0020DB06
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700189E RID: 6302
			// (get) Token: 0x060060E1 RID: 24801 RVA: 0x0020F93C File Offset: 0x0020DB3C
			// (set) Token: 0x060060E2 RID: 24802 RVA: 0x0020F970 File Offset: 0x0020DB70
			public unsafe Task writeTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_writeTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_writeTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700189F RID: 6303
			// (get) Token: 0x060060E3 RID: 24803 RVA: 0x0020F998 File Offset: 0x0020DB98
			// (set) Token: 0x060060E4 RID: 24804 RVA: 0x0020F9CC File Offset: 0x0020DBCC
			public unsafe Il2CppStructArray<byte> localBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_localBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr_localBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170018A0 RID: 6304
			// (get) Token: 0x060060E5 RID: 24805 RVA: 0x0020F9F4 File Offset: 0x0020DBF4
			// (set) Token: 0x060060E6 RID: 24806 RVA: 0x0020FA26 File Offset: 0x0020DC26
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream._FinishWriteAsync_d__57.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04005086 RID: 20614
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04005087 RID: 20615
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04005088 RID: 20616
			private static readonly IntPtr NativeFieldInfoPtr_writeTask;

			// Token: 0x04005089 RID: 20617
			private static readonly IntPtr NativeFieldInfoPtr_localBuffer;

			// Token: 0x0400508A RID: 20618
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400508B RID: 20619
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400508C RID: 20620
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000799 RID: 1945
		[ObfuscatedName("System.IO.Stream/<<ReadAsync>g__FinishReadAsync|44_0>d")]
		public sealed class __ReadAsync_g__FinishReadAsync_44_0_d : ValueType
		{
			// Token: 0x060060E7 RID: 24807 RVA: 0x0020FA5C File Offset: 0x0020DC5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372365, XrefRangeEnd = 1372394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060060E8 RID: 24808 RVA: 0x0020FAA4 File Offset: 0x0020DCA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1372394, XrefRangeEnd = 1372397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060060E9 RID: 24809 RVA: 0x0020FB04 File Offset: 0x0020DD04
			// Note: this type is marked as 'beforefieldinit'.
			static __ReadAsync_g__FinishReadAsync_44_0_d()
			{
				Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Stream>.NativeClassPtr, "<<ReadAsync>g__FinishReadAsync|44_0>d");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr);
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, "<>1__state");
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, "<>t__builder");
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_readTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, "readTask");
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_localBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, "localBuffer");
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_localDestination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, "localDestination");
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, "<>u__1");
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, 100676298);
				Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr, 100676299);
			}

			// Token: 0x060060EA RID: 24810 RVA: 0x00007B0B File Offset: 0x00005D0B
			public __ReadAsync_g__FinishReadAsync_44_0_d(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060060EB RID: 24811 RVA: 0x0020FBCF File Offset: 0x0020DDCF
			public __ReadAsync_g__FinishReadAsync_44_0_d()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stream.__ReadAsync_g__FinishReadAsync_44_0_d>.NativeClassPtr))
			{
			}

			// Token: 0x170018A1 RID: 6305
			// (get) Token: 0x060060EC RID: 24812 RVA: 0x0020FBE4 File Offset: 0x0020DDE4
			// (set) Token: 0x060060ED RID: 24813 RVA: 0x0020FC0C File Offset: 0x0020DE0C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170018A2 RID: 6306
			// (get) Token: 0x060060EE RID: 24814 RVA: 0x0020FC30 File Offset: 0x0020DE30
			// (set) Token: 0x060060EF RID: 24815 RVA: 0x0020FC62 File Offset: 0x0020DE62
			public AsyncValueTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr___t__builder);
					return new AsyncValueTaskMethodBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170018A3 RID: 6307
			// (get) Token: 0x060060F0 RID: 24816 RVA: 0x0020FC98 File Offset: 0x0020DE98
			// (set) Token: 0x060060F1 RID: 24817 RVA: 0x0020FCCC File Offset: 0x0020DECC
			public unsafe Task<int> readTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_readTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_readTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170018A4 RID: 6308
			// (get) Token: 0x060060F2 RID: 24818 RVA: 0x0020FCF4 File Offset: 0x0020DEF4
			// (set) Token: 0x060060F3 RID: 24819 RVA: 0x0020FD28 File Offset: 0x0020DF28
			public unsafe Il2CppStructArray<byte> localBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_localBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_localBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170018A5 RID: 6309
			// (get) Token: 0x060060F4 RID: 24820 RVA: 0x0020FD50 File Offset: 0x0020DF50
			// (set) Token: 0x060060F5 RID: 24821 RVA: 0x0020FD82 File Offset: 0x0020DF82
			public Memory<byte> localDestination
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_localDestination);
					return new Memory<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Memory<byte>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr_localDestination), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Memory<byte>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170018A6 RID: 6310
			// (get) Token: 0x060060F6 RID: 24822 RVA: 0x0020FDB8 File Offset: 0x0020DFB8
			// (set) Token: 0x060060F7 RID: 24823 RVA: 0x0020FDEA File Offset: 0x0020DFEA
			public ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stream.__ReadAsync_g__FinishReadAsync_44_0_d.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400508D RID: 20621
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400508E RID: 20622
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400508F RID: 20623
			private static readonly IntPtr NativeFieldInfoPtr_readTask;

			// Token: 0x04005090 RID: 20624
			private static readonly IntPtr NativeFieldInfoPtr_localBuffer;

			// Token: 0x04005091 RID: 20625
			private static readonly IntPtr NativeFieldInfoPtr_localDestination;

			// Token: 0x04005092 RID: 20626
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04005093 RID: 20627
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04005094 RID: 20628
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
