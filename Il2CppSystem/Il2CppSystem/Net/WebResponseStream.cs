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
	// Token: 0x0200022F RID: 559
	public class WebResponseStream : WebConnectionStream
	{
		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x000A96F0 File Offset: 0x000A78F0
		public unsafe WebRequestStream RequestStream
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_RequestStream_Public_get_WebRequestStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr3) : null;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x060021E1 RID: 8673 RVA: 0x000A9748 File Offset: 0x000A7948
		// (set) Token: 0x060021E2 RID: 8674 RVA: 0x000A97A0 File Offset: 0x000A79A0
		public unsafe WebHeaderCollection Headers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_Headers_Public_get_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_set_Headers_Private_set_Void_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x000A97FC File Offset: 0x000A79FC
		// (set) Token: 0x060021E4 RID: 8676 RVA: 0x000A984C File Offset: 0x000A7A4C
		public unsafe HttpStatusCode StatusCode
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_StatusCode_Public_get_HttpStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_set_StatusCode_Private_set_Void_HttpStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x000A98A0 File Offset: 0x000A7AA0
		// (set) Token: 0x060021E6 RID: 8678 RVA: 0x000A98EC File Offset: 0x000A7AEC
		public unsafe string StatusDescription
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_StatusDescription_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_set_StatusDescription_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x060021E7 RID: 8679 RVA: 0x000A9948 File Offset: 0x000A7B48
		// (set) Token: 0x060021E8 RID: 8680 RVA: 0x000A99A0 File Offset: 0x000A7BA0
		public unsafe Version Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_Version_Public_get_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_set_Version_Private_set_Void_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x060021E9 RID: 8681 RVA: 0x000A99FC File Offset: 0x000A7BFC
		// (set) Token: 0x060021EA RID: 8682 RVA: 0x000A9A4C File Offset: 0x000A7C4C
		public unsafe bool KeepAlive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_set_KeepAlive_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x000A9AA0 File Offset: 0x000A7CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601843, XrefRangeEnd = 601851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebResponseStream(WebRequestStream request)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr__ctor_Public_Void_WebRequestStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x000A9B04 File Offset: 0x000A7D04
		public unsafe override bool CanRead
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebResponseStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x060021ED RID: 8685 RVA: 0x000A9B60 File Offset: 0x000A7D60
		public unsafe override bool CanWrite
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebResponseStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x000A9BBC File Offset: 0x000A7DBC
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x000A9C0C File Offset: 0x000A7E0C
		public unsafe bool ChunkedRead
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_ChunkedRead_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_set_ChunkedRead_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x000A9C60 File Offset: 0x000A7E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601851, XrefRangeEnd = 601867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebResponseStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x000A9D1C File Offset: 0x000A7F1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 601904, RefRangeEnd = 601906, XrefRangeStart = 601867, XrefRangeEnd = 601904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> ProcessRead(Il2CppStructArray<byte> buffer, int offset, int size, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_ProcessRead_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x000A9DCC File Offset: 0x000A7FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601906, XrefRangeEnd = 601910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebResponseStream.NativeMethodInfoPtr_TryReadFromBufferedContent_Protected_Virtual_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000A9E78 File Offset: 0x000A8078
		public unsafe bool ExpectContent
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 601913, RefRangeEnd = 601916, XrefRangeStart = 601910, XrefRangeEnd = 601913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_get_ExpectContent_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000A9EC8 File Offset: 0x000A80C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602002, RefRangeEnd = 602003, XrefRangeStart = 601916, XrefRangeEnd = 602002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(BufferOffsetSize buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_Initialize_Private_Void_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x000A9F24 File Offset: 0x000A8124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602003, XrefRangeEnd = 602018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Il2CppStructArray<byte>> ReadAllAsyncInner(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_ReadAllAsyncInner_Private_Task_1_Il2CppStructArray_1_Byte_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppStructArray<byte>>>(intPtr3) : null;
			}
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x000A9F98 File Offset: 0x000A8198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602018, XrefRangeEnd = 602029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ReadAllAsync(bool resending, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resending;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_ReadAllAsync_Internal_Task_Boolean_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000AA020 File Offset: 0x000A8220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602029, XrefRangeEnd = 602040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebResponseStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x000AA0DC File Offset: 0x000A82DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602040, XrefRangeEnd = 602041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close_internal(ref bool disposed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &disposed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebResponseStream.NativeMethodInfoPtr_Close_internal_Protected_Virtual_Void_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x000AA13C File Offset: 0x000A833C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602066, RefRangeEnd = 602067, XrefRangeStart = 602041, XrefRangeEnd = 602066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebException GetReadException(WebExceptionStatus status, Exception error, string where)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref status;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(error);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(where);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_GetReadException_Private_WebException_WebExceptionStatus_Exception_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr3) : null;
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x000AA1D4 File Offset: 0x000A83D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602067, XrefRangeEnd = 602078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task InitReadAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_InitReadAsync_Internal_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x000AA248 File Offset: 0x000A8448
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602156, RefRangeEnd = 602157, XrefRangeStart = 602078, XrefRangeEnd = 602156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetResponse(BufferOffsetSize buffer, ref int pos, ref ReadState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.NativeMethodInfoPtr_GetResponse_Private_Boolean_BufferOffsetSize_byref_Int32_byref_ReadState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000AA2D8 File Offset: 0x000A84D8
		// Note: this type is marked as 'beforefieldinit'.
		static WebResponseStream()
		{
			Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebResponseStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr);
			WebResponseStream.NativeFieldInfoPtr_innerStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "innerStream");
			WebResponseStream.NativeFieldInfoPtr_nextReadCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "nextReadCalled");
			WebResponseStream.NativeFieldInfoPtr_bufferedEntireContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "bufferedEntireContent");
			WebResponseStream.NativeFieldInfoPtr_pendingRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "pendingRead");
			WebResponseStream.NativeFieldInfoPtr_locker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "locker");
			WebResponseStream.NativeFieldInfoPtr_nestedRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "nestedRead");
			WebResponseStream.NativeFieldInfoPtr_read_eof = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "read_eof");
			WebResponseStream.NativeFieldInfoPtr_field_Private_WebRequestStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<RequestStream>k__BackingField");
			WebResponseStream.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<Headers>k__BackingField");
			WebResponseStream.NativeFieldInfoPtr_field_Private_HttpStatusCode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<StatusCode>k__BackingField");
			WebResponseStream.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<StatusDescription>k__BackingField");
			WebResponseStream.NativeFieldInfoPtr_field_Private_Version_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<Version>k__BackingField");
			WebResponseStream.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<KeepAlive>k__BackingField");
			WebResponseStream.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<ChunkedRead>k__BackingField");
			WebResponseStream.NativeMethodInfoPtr_get_RequestStream_Public_get_WebRequestStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667355);
			WebResponseStream.NativeMethodInfoPtr_get_Headers_Public_get_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667356);
			WebResponseStream.NativeMethodInfoPtr_set_Headers_Private_set_Void_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667357);
			WebResponseStream.NativeMethodInfoPtr_get_StatusCode_Public_get_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667358);
			WebResponseStream.NativeMethodInfoPtr_set_StatusCode_Private_set_Void_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667359);
			WebResponseStream.NativeMethodInfoPtr_get_StatusDescription_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667360);
			WebResponseStream.NativeMethodInfoPtr_set_StatusDescription_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667361);
			WebResponseStream.NativeMethodInfoPtr_get_Version_Public_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667362);
			WebResponseStream.NativeMethodInfoPtr_set_Version_Private_set_Void_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667363);
			WebResponseStream.NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667364);
			WebResponseStream.NativeMethodInfoPtr_set_KeepAlive_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667365);
			WebResponseStream.NativeMethodInfoPtr__ctor_Public_Void_WebRequestStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667366);
			WebResponseStream.NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667367);
			WebResponseStream.NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667368);
			WebResponseStream.NativeMethodInfoPtr_get_ChunkedRead_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667369);
			WebResponseStream.NativeMethodInfoPtr_set_ChunkedRead_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667370);
			WebResponseStream.NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667371);
			WebResponseStream.NativeMethodInfoPtr_ProcessRead_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667372);
			WebResponseStream.NativeMethodInfoPtr_TryReadFromBufferedContent_Protected_Virtual_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667373);
			WebResponseStream.NativeMethodInfoPtr_get_ExpectContent_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667374);
			WebResponseStream.NativeMethodInfoPtr_Initialize_Private_Void_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667375);
			WebResponseStream.NativeMethodInfoPtr_ReadAllAsyncInner_Private_Task_1_Il2CppStructArray_1_Byte_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667376);
			WebResponseStream.NativeMethodInfoPtr_ReadAllAsync_Internal_Task_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667377);
			WebResponseStream.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667378);
			WebResponseStream.NativeMethodInfoPtr_Close_internal_Protected_Virtual_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667379);
			WebResponseStream.NativeMethodInfoPtr_GetReadException_Private_WebException_WebExceptionStatus_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667380);
			WebResponseStream.NativeMethodInfoPtr_InitReadAsync_Internal_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667381);
			WebResponseStream.NativeMethodInfoPtr_GetResponse_Private_Boolean_BufferOffsetSize_byref_Int32_byref_ReadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, 100667382);
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000A724C File Offset: 0x000A544C
		public WebResponseStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000AA650 File Offset: 0x000A8850
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x000AA684 File Offset: 0x000A8884
		public unsafe WebReadStream innerStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_innerStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebReadStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_innerStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000AA6AC File Offset: 0x000A88AC
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x000AA6D4 File Offset: 0x000A88D4
		public unsafe bool nextReadCalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_nextReadCalled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_nextReadCalled)) = value;
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x000AA6F8 File Offset: 0x000A88F8
		// (set) Token: 0x06002203 RID: 8707 RVA: 0x000AA720 File Offset: 0x000A8920
		public unsafe bool bufferedEntireContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_bufferedEntireContent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_bufferedEntireContent)) = value;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x000AA744 File Offset: 0x000A8944
		// (set) Token: 0x06002205 RID: 8709 RVA: 0x000AA778 File Offset: 0x000A8978
		public unsafe WebCompletionSource pendingRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_pendingRead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_pendingRead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x000AA7A0 File Offset: 0x000A89A0
		// (set) Token: 0x06002207 RID: 8711 RVA: 0x000AA7D4 File Offset: 0x000A89D4
		public new unsafe Object locker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_locker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_locker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002208 RID: 8712 RVA: 0x000AA7FC File Offset: 0x000A89FC
		// (set) Token: 0x06002209 RID: 8713 RVA: 0x000AA824 File Offset: 0x000A8A24
		public unsafe int nestedRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_nestedRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_nestedRead)) = value;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x0600220A RID: 8714 RVA: 0x000AA848 File Offset: 0x000A8A48
		// (set) Token: 0x0600220B RID: 8715 RVA: 0x000AA870 File Offset: 0x000A8A70
		public unsafe bool read_eof
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_read_eof);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_read_eof)) = value;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x0600220C RID: 8716 RVA: 0x000AA894 File Offset: 0x000A8A94
		// (set) Token: 0x0600220D RID: 8717 RVA: 0x000AA8C8 File Offset: 0x000A8AC8
		public unsafe WebRequestStream field_Private_WebRequestStream_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_WebRequestStream_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequestStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_WebRequestStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x0600220E RID: 8718 RVA: 0x000AA8F0 File Offset: 0x000A8AF0
		// (set) Token: 0x0600220F RID: 8719 RVA: 0x000AA924 File Offset: 0x000A8B24
		public unsafe WebHeaderCollection field_Private_WebHeaderCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002210 RID: 8720 RVA: 0x000AA94C File Offset: 0x000A8B4C
		// (set) Token: 0x06002211 RID: 8721 RVA: 0x000AA974 File Offset: 0x000A8B74
		public unsafe HttpStatusCode field_Private_HttpStatusCode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_HttpStatusCode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_HttpStatusCode_0)) = value;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002212 RID: 8722 RVA: 0x000AA998 File Offset: 0x000A8B98
		// (set) Token: 0x06002213 RID: 8723 RVA: 0x000AA9C1 File Offset: 0x000A8BC1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x000AA9E8 File Offset: 0x000A8BE8
		// (set) Token: 0x06002215 RID: 8725 RVA: 0x000AAA1C File Offset: 0x000A8C1C
		public unsafe Version field_Private_Version_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_Version_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_Version_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x000AAA44 File Offset: 0x000A8C44
		// (set) Token: 0x06002217 RID: 8727 RVA: 0x000AAA6C File Offset: 0x000A8C6C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x000AAA90 File Offset: 0x000A8C90
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x000AAAB8 File Offset: 0x000A8CB8
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x04001A97 RID: 6807
		private static readonly IntPtr NativeFieldInfoPtr_innerStream;

		// Token: 0x04001A98 RID: 6808
		private static readonly IntPtr NativeFieldInfoPtr_nextReadCalled;

		// Token: 0x04001A99 RID: 6809
		private static readonly IntPtr NativeFieldInfoPtr_bufferedEntireContent;

		// Token: 0x04001A9A RID: 6810
		private static readonly IntPtr NativeFieldInfoPtr_pendingRead;

		// Token: 0x04001A9B RID: 6811
		private static readonly IntPtr NativeFieldInfoPtr_locker;

		// Token: 0x04001A9C RID: 6812
		private static readonly IntPtr NativeFieldInfoPtr_nestedRead;

		// Token: 0x04001A9D RID: 6813
		private static readonly IntPtr NativeFieldInfoPtr_read_eof;

		// Token: 0x04001A9E RID: 6814
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_WebRequestStream_0;

		// Token: 0x04001A9F RID: 6815
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_WebHeaderCollection_0;

		// Token: 0x04001AA0 RID: 6816
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HttpStatusCode_0;

		// Token: 0x04001AA1 RID: 6817
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001AA2 RID: 6818
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Version_0;

		// Token: 0x04001AA3 RID: 6819
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001AA4 RID: 6820
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04001AA5 RID: 6821
		private static readonly IntPtr NativeMethodInfoPtr_get_RequestStream_Public_get_WebRequestStream_0;

		// Token: 0x04001AA6 RID: 6822
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_get_WebHeaderCollection_0;

		// Token: 0x04001AA7 RID: 6823
		private static readonly IntPtr NativeMethodInfoPtr_set_Headers_Private_set_Void_WebHeaderCollection_0;

		// Token: 0x04001AA8 RID: 6824
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusCode_Public_get_HttpStatusCode_0;

		// Token: 0x04001AA9 RID: 6825
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusCode_Private_set_Void_HttpStatusCode_0;

		// Token: 0x04001AAA RID: 6826
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusDescription_Public_get_String_0;

		// Token: 0x04001AAB RID: 6827
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusDescription_Private_set_Void_String_0;

		// Token: 0x04001AAC RID: 6828
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_get_Version_0;

		// Token: 0x04001AAD RID: 6829
		private static readonly IntPtr NativeMethodInfoPtr_set_Version_Private_set_Void_Version_0;

		// Token: 0x04001AAE RID: 6830
		private static readonly IntPtr NativeMethodInfoPtr_get_KeepAlive_Public_get_Boolean_0;

		// Token: 0x04001AAF RID: 6831
		private static readonly IntPtr NativeMethodInfoPtr_set_KeepAlive_Private_set_Void_Boolean_0;

		// Token: 0x04001AB0 RID: 6832
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WebRequestStream_0;

		// Token: 0x04001AB1 RID: 6833
		private static readonly IntPtr NativeMethodInfoPtr_get_CanRead_Public_Virtual_get_Boolean_0;

		// Token: 0x04001AB2 RID: 6834
		private static readonly IntPtr NativeMethodInfoPtr_get_CanWrite_Public_Virtual_get_Boolean_0;

		// Token: 0x04001AB3 RID: 6835
		private static readonly IntPtr NativeMethodInfoPtr_get_ChunkedRead_Private_get_Boolean_0;

		// Token: 0x04001AB4 RID: 6836
		private static readonly IntPtr NativeMethodInfoPtr_set_ChunkedRead_Private_set_Void_Boolean_0;

		// Token: 0x04001AB5 RID: 6837
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsync_Public_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04001AB6 RID: 6838
		private static readonly IntPtr NativeMethodInfoPtr_ProcessRead_Private_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04001AB7 RID: 6839
		private static readonly IntPtr NativeMethodInfoPtr_TryReadFromBufferedContent_Protected_Virtual_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_byref_Int32_0;

		// Token: 0x04001AB8 RID: 6840
		private static readonly IntPtr NativeMethodInfoPtr_get_ExpectContent_Private_get_Boolean_0;

		// Token: 0x04001AB9 RID: 6841
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_BufferOffsetSize_0;

		// Token: 0x04001ABA RID: 6842
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllAsyncInner_Private_Task_1_Il2CppStructArray_1_Byte_CancellationToken_0;

		// Token: 0x04001ABB RID: 6843
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllAsync_Internal_Task_Boolean_CancellationToken_0;

		// Token: 0x04001ABC RID: 6844
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x04001ABD RID: 6845
		private static readonly IntPtr NativeMethodInfoPtr_Close_internal_Protected_Virtual_Void_byref_Boolean_0;

		// Token: 0x04001ABE RID: 6846
		private static readonly IntPtr NativeMethodInfoPtr_GetReadException_Private_WebException_WebExceptionStatus_Exception_String_0;

		// Token: 0x04001ABF RID: 6847
		private static readonly IntPtr NativeMethodInfoPtr_InitReadAsync_Internal_Task_CancellationToken_0;

		// Token: 0x04001AC0 RID: 6848
		private static readonly IntPtr NativeMethodInfoPtr_GetResponse_Private_Boolean_BufferOffsetSize_byref_Int32_byref_ReadState_0;

		// Token: 0x02000230 RID: 560
		[ObfuscatedName("System.Net.WebResponseStream/<ReadAsync>d__40")]
		public sealed class _ReadAsync_d__40 : ValueType
		{
			// Token: 0x0600221A RID: 8730 RVA: 0x000AAADC File Offset: 0x000A8CDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601543, XrefRangeEnd = 601620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._ReadAsync_d__40.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600221B RID: 8731 RVA: 0x000AAB24 File Offset: 0x000A8D24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601620, XrefRangeEnd = 601626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._ReadAsync_d__40.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600221C RID: 8732 RVA: 0x000AAB84 File Offset: 0x000A8D84
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAsync_d__40()
			{
				Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<ReadAsync>d__40");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr);
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<>1__state");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<>t__builder");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "cancellationToken");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "buffer");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "offset");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "count");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_field_Public_WebResponseStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<>4__this");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__completion_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<completion>5__2");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__nbytes_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<nbytes>5__3");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__throwMe_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<throwMe>5__4");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<>u__1");
				WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, "<>u__2");
				WebResponseStream._ReadAsync_d__40.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, 100667383);
				WebResponseStream._ReadAsync_d__40.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr, 100667384);
			}

			// Token: 0x0600221D RID: 8733 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ReadAsync_d__40(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600221E RID: 8734 RVA: 0x000AACC7 File Offset: 0x000A8EC7
			public _ReadAsync_d__40()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebResponseStream._ReadAsync_d__40>.NativeClassPtr))
			{
			}

			// Token: 0x17000ACF RID: 2767
			// (get) Token: 0x0600221F RID: 8735 RVA: 0x000AACDC File Offset: 0x000A8EDC
			// (set) Token: 0x06002220 RID: 8736 RVA: 0x000AAD04 File Offset: 0x000A8F04
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000AD0 RID: 2768
			// (get) Token: 0x06002221 RID: 8737 RVA: 0x000AAD28 File Offset: 0x000A8F28
			// (set) Token: 0x06002222 RID: 8738 RVA: 0x000AAD5C File Offset: 0x000A8F5C
			public unsafe AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD1 RID: 2769
			// (get) Token: 0x06002223 RID: 8739 RVA: 0x000AAD84 File Offset: 0x000A8F84
			// (set) Token: 0x06002224 RID: 8740 RVA: 0x000AADB6 File Offset: 0x000A8FB6
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AD2 RID: 2770
			// (get) Token: 0x06002225 RID: 8741 RVA: 0x000AADEC File Offset: 0x000A8FEC
			// (set) Token: 0x06002226 RID: 8742 RVA: 0x000AAE20 File Offset: 0x000A9020
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD3 RID: 2771
			// (get) Token: 0x06002227 RID: 8743 RVA: 0x000AAE48 File Offset: 0x000A9048
			// (set) Token: 0x06002228 RID: 8744 RVA: 0x000AAE70 File Offset: 0x000A9070
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000AD4 RID: 2772
			// (get) Token: 0x06002229 RID: 8745 RVA: 0x000AAE94 File Offset: 0x000A9094
			// (set) Token: 0x0600222A RID: 8746 RVA: 0x000AAEBC File Offset: 0x000A90BC
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000AD5 RID: 2773
			// (get) Token: 0x0600222B RID: 8747 RVA: 0x000AAEE0 File Offset: 0x000A90E0
			// (set) Token: 0x0600222C RID: 8748 RVA: 0x000AAF14 File Offset: 0x000A9114
			public unsafe WebResponseStream field_Public_WebResponseStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_field_Public_WebResponseStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr_field_Public_WebResponseStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD6 RID: 2774
			// (get) Token: 0x0600222D RID: 8749 RVA: 0x000AAF3C File Offset: 0x000A913C
			// (set) Token: 0x0600222E RID: 8750 RVA: 0x000AAF70 File Offset: 0x000A9170
			public unsafe WebCompletionSource _completion_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__completion_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__completion_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD7 RID: 2775
			// (get) Token: 0x0600222F RID: 8751 RVA: 0x000AAF98 File Offset: 0x000A9198
			// (set) Token: 0x06002230 RID: 8752 RVA: 0x000AAFC0 File Offset: 0x000A91C0
			public unsafe int _nbytes_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__nbytes_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__nbytes_5__3)) = value;
				}
			}

			// Token: 0x17000AD8 RID: 2776
			// (get) Token: 0x06002231 RID: 8753 RVA: 0x000AAFE4 File Offset: 0x000A91E4
			// (set) Token: 0x06002232 RID: 8754 RVA: 0x000AB018 File Offset: 0x000A9218
			public unsafe Exception _throwMe_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__throwMe_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr__throwMe_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AD9 RID: 2777
			// (get) Token: 0x06002233 RID: 8755 RVA: 0x000AB040 File Offset: 0x000A9240
			// (set) Token: 0x06002234 RID: 8756 RVA: 0x000AB074 File Offset: 0x000A9274
			public unsafe ConfiguredTaskAwaitable<Object>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Object>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000ADA RID: 2778
			// (get) Token: 0x06002235 RID: 8757 RVA: 0x000AB09C File Offset: 0x000A929C
			// (set) Token: 0x06002236 RID: 8758 RVA: 0x000AB0D0 File Offset: 0x000A92D0
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAsync_d__40.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AC1 RID: 6849
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001AC2 RID: 6850
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001AC3 RID: 6851
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001AC4 RID: 6852
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04001AC5 RID: 6853
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04001AC6 RID: 6854
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x04001AC7 RID: 6855
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebResponseStream_0;

			// Token: 0x04001AC8 RID: 6856
			private static readonly IntPtr NativeFieldInfoPtr__completion_5__2;

			// Token: 0x04001AC9 RID: 6857
			private static readonly IntPtr NativeFieldInfoPtr__nbytes_5__3;

			// Token: 0x04001ACA RID: 6858
			private static readonly IntPtr NativeFieldInfoPtr__throwMe_5__4;

			// Token: 0x04001ACB RID: 6859
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001ACC RID: 6860
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001ACD RID: 6861
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001ACE RID: 6862
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000231 RID: 561
		[ObfuscatedName("System.Net.WebResponseStream/<>c__DisplayClass41_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique : Object
		{
			// Token: 0x06002237 RID: 8759 RVA: 0x000AB0F8 File Offset: 0x000A92F8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002238 RID: 8760 RVA: 0x000AB144 File Offset: 0x000A9344
			[CallerCount(0)]
			public unsafe Task<int> _ProcessRead_b__0(CancellationToken ct)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ct));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ProcessRead_b__0_Internal_Task_1_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
				}
			}

			// Token: 0x06002239 RID: 8761 RVA: 0x000AB1B8 File Offset: 0x000A93B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601626, XrefRangeEnd = 601632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ProcessRead_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ProcessRead_b__1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600223A RID: 8762 RVA: 0x000AB1FC File Offset: 0x000A93FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601632, XrefRangeEnd = 601634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ProcessRead_b__2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ProcessRead_b__2_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600223B RID: 8763 RVA: 0x000AB24C File Offset: 0x000A944C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique()
			{
				Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<>c__DisplayClass41_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr);
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_field_Public_WebResponseStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, "<>4__this");
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, "buffer");
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, "offset");
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, "size");
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, 100667385);
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ProcessRead_b__0_Internal_Task_1_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, 100667386);
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ProcessRead_b__1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, 100667387);
				WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeMethodInfoPtr__ProcessRead_b__2_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique>.NativeClassPtr, 100667388);
			}

			// Token: 0x0600223C RID: 8764 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000ADB RID: 2779
			// (get) Token: 0x0600223D RID: 8765 RVA: 0x000AB318 File Offset: 0x000A9518
			// (set) Token: 0x0600223E RID: 8766 RVA: 0x000AB34C File Offset: 0x000A954C
			public unsafe WebResponseStream field_Public_WebResponseStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_field_Public_WebResponseStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_field_Public_WebResponseStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000ADC RID: 2780
			// (get) Token: 0x0600223F RID: 8767 RVA: 0x000AB374 File Offset: 0x000A9574
			// (set) Token: 0x06002240 RID: 8768 RVA: 0x000AB3A8 File Offset: 0x000A95A8
			public unsafe Il2CppStructArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_buffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000ADD RID: 2781
			// (get) Token: 0x06002241 RID: 8769 RVA: 0x000AB3D0 File Offset: 0x000A95D0
			// (set) Token: 0x06002242 RID: 8770 RVA: 0x000AB3F8 File Offset: 0x000A95F8
			public unsafe int offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000ADE RID: 2782
			// (get) Token: 0x06002243 RID: 8771 RVA: 0x000AB41C File Offset: 0x000A961C
			// (set) Token: 0x06002244 RID: 8772 RVA: 0x000AB444 File Offset: 0x000A9644
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream.ObjectCompilerGeneratedNPrivateSealedWeBybuInofsiInUnique.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x04001ACF RID: 6863
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebResponseStream_0;

			// Token: 0x04001AD0 RID: 6864
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04001AD1 RID: 6865
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04001AD2 RID: 6866
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x04001AD3 RID: 6867
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001AD4 RID: 6868
			private static readonly IntPtr NativeMethodInfoPtr__ProcessRead_b__0_Internal_Task_1_Int32_CancellationToken_0;

			// Token: 0x04001AD5 RID: 6869
			private static readonly IntPtr NativeMethodInfoPtr__ProcessRead_b__1_Internal_Void_0;

			// Token: 0x04001AD6 RID: 6870
			private static readonly IntPtr NativeMethodInfoPtr__ProcessRead_b__2_Internal_Boolean_0;
		}

		// Token: 0x02000232 RID: 562
		[ObfuscatedName("System.Net.WebResponseStream/<ReadAllAsyncInner>d__47")]
		public sealed class _ReadAllAsyncInner_d__47 : ValueType
		{
			// Token: 0x06002245 RID: 8773 RVA: 0x000AB468 File Offset: 0x000A9668
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601634, XrefRangeEnd = 601678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._ReadAllAsyncInner_d__47.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002246 RID: 8774 RVA: 0x000AB4B0 File Offset: 0x000A96B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601678, XrefRangeEnd = 601684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._ReadAllAsyncInner_d__47.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002247 RID: 8775 RVA: 0x000AB510 File Offset: 0x000A9710
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAllAsyncInner_d__47()
			{
				Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<ReadAllAsyncInner>d__47");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr);
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "<>1__state");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "<>t__builder");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "cancellationToken");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_field_Public_WebResponseStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "<>4__this");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__maximumSize_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "<maximumSize>5__2");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__ms_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "<ms>5__3");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__buffer_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "<buffer>5__4");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, "<>u__1");
				WebResponseStream._ReadAllAsyncInner_d__47.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, 100667389);
				WebResponseStream._ReadAllAsyncInner_d__47.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr, 100667390);
			}

			// Token: 0x06002248 RID: 8776 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ReadAllAsyncInner_d__47(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002249 RID: 8777 RVA: 0x000AB603 File Offset: 0x000A9803
			public _ReadAllAsyncInner_d__47()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebResponseStream._ReadAllAsyncInner_d__47>.NativeClassPtr))
			{
			}

			// Token: 0x17000ADF RID: 2783
			// (get) Token: 0x0600224A RID: 8778 RVA: 0x000AB618 File Offset: 0x000A9818
			// (set) Token: 0x0600224B RID: 8779 RVA: 0x000AB640 File Offset: 0x000A9840
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000AE0 RID: 2784
			// (get) Token: 0x0600224C RID: 8780 RVA: 0x000AB664 File Offset: 0x000A9864
			// (set) Token: 0x0600224D RID: 8781 RVA: 0x000AB698 File Offset: 0x000A9898
			public unsafe AsyncTaskMethodBuilder<Il2CppStructArray<byte>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Il2CppStructArray<byte>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AE1 RID: 2785
			// (get) Token: 0x0600224E RID: 8782 RVA: 0x000AB6C0 File Offset: 0x000A98C0
			// (set) Token: 0x0600224F RID: 8783 RVA: 0x000AB6F2 File Offset: 0x000A98F2
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AE2 RID: 2786
			// (get) Token: 0x06002250 RID: 8784 RVA: 0x000AB728 File Offset: 0x000A9928
			// (set) Token: 0x06002251 RID: 8785 RVA: 0x000AB75C File Offset: 0x000A995C
			public unsafe WebResponseStream field_Public_WebResponseStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_field_Public_WebResponseStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr_field_Public_WebResponseStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AE3 RID: 2787
			// (get) Token: 0x06002252 RID: 8786 RVA: 0x000AB784 File Offset: 0x000A9984
			// (set) Token: 0x06002253 RID: 8787 RVA: 0x000AB7AC File Offset: 0x000A99AC
			public unsafe long _maximumSize_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__maximumSize_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__maximumSize_5__2)) = value;
				}
			}

			// Token: 0x17000AE4 RID: 2788
			// (get) Token: 0x06002254 RID: 8788 RVA: 0x000AB7D0 File Offset: 0x000A99D0
			// (set) Token: 0x06002255 RID: 8789 RVA: 0x000AB804 File Offset: 0x000A9A04
			public unsafe MemoryStream _ms_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__ms_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__ms_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AE5 RID: 2789
			// (get) Token: 0x06002256 RID: 8790 RVA: 0x000AB82C File Offset: 0x000A9A2C
			// (set) Token: 0x06002257 RID: 8791 RVA: 0x000AB860 File Offset: 0x000A9A60
			public unsafe Il2CppStructArray<byte> _buffer_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__buffer_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr__buffer_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AE6 RID: 2790
			// (get) Token: 0x06002258 RID: 8792 RVA: 0x000AB888 File Offset: 0x000A9A88
			// (set) Token: 0x06002259 RID: 8793 RVA: 0x000AB8BC File Offset: 0x000A9ABC
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsyncInner_d__47.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AD7 RID: 6871
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001AD8 RID: 6872
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001AD9 RID: 6873
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001ADA RID: 6874
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebResponseStream_0;

			// Token: 0x04001ADB RID: 6875
			private static readonly IntPtr NativeFieldInfoPtr__maximumSize_5__2;

			// Token: 0x04001ADC RID: 6876
			private static readonly IntPtr NativeFieldInfoPtr__ms_5__3;

			// Token: 0x04001ADD RID: 6877
			private static readonly IntPtr NativeFieldInfoPtr__buffer_5__4;

			// Token: 0x04001ADE RID: 6878
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001ADF RID: 6879
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001AE0 RID: 6880
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000233 RID: 563
		[ObfuscatedName("System.Net.WebResponseStream/<ReadAllAsync>d__48")]
		public sealed class _ReadAllAsync_d__48 : ValueType
		{
			// Token: 0x0600225A RID: 8794 RVA: 0x000AB8E4 File Offset: 0x000A9AE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601684, XrefRangeEnd = 601799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._ReadAllAsync_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600225B RID: 8795 RVA: 0x000AB92C File Offset: 0x000A9B2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601799, XrefRangeEnd = 601803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._ReadAllAsync_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600225C RID: 8796 RVA: 0x000AB98C File Offset: 0x000A9B8C
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAllAsync_d__48()
			{
				Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<ReadAllAsync>d__48");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr);
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<>1__state");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<>t__builder");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_field_Public_WebResponseStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<>4__this");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "cancellationToken");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_resending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "resending");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__completion_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<completion>5__2");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__timeoutCts_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<timeoutCts>5__3");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__timeoutTask_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<timeoutTask>5__4");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<>u__1");
				WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, "<>u__2");
				WebResponseStream._ReadAllAsync_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, 100667391);
				WebResponseStream._ReadAllAsync_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr, 100667392);
			}

			// Token: 0x0600225D RID: 8797 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ReadAllAsync_d__48(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600225E RID: 8798 RVA: 0x000ABAA7 File Offset: 0x000A9CA7
			public _ReadAllAsync_d__48()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebResponseStream._ReadAllAsync_d__48>.NativeClassPtr))
			{
			}

			// Token: 0x17000AE7 RID: 2791
			// (get) Token: 0x0600225F RID: 8799 RVA: 0x000ABABC File Offset: 0x000A9CBC
			// (set) Token: 0x06002260 RID: 8800 RVA: 0x000ABAE4 File Offset: 0x000A9CE4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000AE8 RID: 2792
			// (get) Token: 0x06002261 RID: 8801 RVA: 0x000ABB08 File Offset: 0x000A9D08
			// (set) Token: 0x06002262 RID: 8802 RVA: 0x000ABB3A File Offset: 0x000A9D3A
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AE9 RID: 2793
			// (get) Token: 0x06002263 RID: 8803 RVA: 0x000ABB70 File Offset: 0x000A9D70
			// (set) Token: 0x06002264 RID: 8804 RVA: 0x000ABBA4 File Offset: 0x000A9DA4
			public unsafe WebResponseStream field_Public_WebResponseStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_field_Public_WebResponseStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_field_Public_WebResponseStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AEA RID: 2794
			// (get) Token: 0x06002265 RID: 8805 RVA: 0x000ABBCC File Offset: 0x000A9DCC
			// (set) Token: 0x06002266 RID: 8806 RVA: 0x000ABBFE File Offset: 0x000A9DFE
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AEB RID: 2795
			// (get) Token: 0x06002267 RID: 8807 RVA: 0x000ABC34 File Offset: 0x000A9E34
			// (set) Token: 0x06002268 RID: 8808 RVA: 0x000ABC5C File Offset: 0x000A9E5C
			public unsafe bool resending
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_resending);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr_resending)) = value;
				}
			}

			// Token: 0x17000AEC RID: 2796
			// (get) Token: 0x06002269 RID: 8809 RVA: 0x000ABC80 File Offset: 0x000A9E80
			// (set) Token: 0x0600226A RID: 8810 RVA: 0x000ABCB4 File Offset: 0x000A9EB4
			public unsafe WebCompletionSource _completion_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__completion_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__completion_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AED RID: 2797
			// (get) Token: 0x0600226B RID: 8811 RVA: 0x000ABCDC File Offset: 0x000A9EDC
			// (set) Token: 0x0600226C RID: 8812 RVA: 0x000ABD10 File Offset: 0x000A9F10
			public unsafe CancellationTokenSource _timeoutCts_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__timeoutCts_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__timeoutCts_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AEE RID: 2798
			// (get) Token: 0x0600226D RID: 8813 RVA: 0x000ABD38 File Offset: 0x000A9F38
			// (set) Token: 0x0600226E RID: 8814 RVA: 0x000ABD6C File Offset: 0x000A9F6C
			public unsafe Task _timeoutTask_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__timeoutTask_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr__timeoutTask_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AEF RID: 2799
			// (get) Token: 0x0600226F RID: 8815 RVA: 0x000ABD94 File Offset: 0x000A9F94
			// (set) Token: 0x06002270 RID: 8816 RVA: 0x000ABDC8 File Offset: 0x000A9FC8
			public unsafe ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AF0 RID: 2800
			// (get) Token: 0x06002271 RID: 8817 RVA: 0x000ABDF0 File Offset: 0x000A9FF0
			// (set) Token: 0x06002272 RID: 8818 RVA: 0x000ABE24 File Offset: 0x000AA024
			public unsafe ConfiguredTaskAwaitable<Il2CppStructArray<byte>>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Il2CppStructArray<byte>>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._ReadAllAsync_d__48.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AE1 RID: 6881
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001AE2 RID: 6882
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001AE3 RID: 6883
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebResponseStream_0;

			// Token: 0x04001AE4 RID: 6884
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001AE5 RID: 6885
			private static readonly IntPtr NativeFieldInfoPtr_resending;

			// Token: 0x04001AE6 RID: 6886
			private static readonly IntPtr NativeFieldInfoPtr__completion_5__2;

			// Token: 0x04001AE7 RID: 6887
			private static readonly IntPtr NativeFieldInfoPtr__timeoutCts_5__3;

			// Token: 0x04001AE8 RID: 6888
			private static readonly IntPtr NativeFieldInfoPtr__timeoutTask_5__4;

			// Token: 0x04001AE9 RID: 6889
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001AEA RID: 6890
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001AEB RID: 6891
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001AEC RID: 6892
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000234 RID: 564
		[ObfuscatedName("System.Net.WebResponseStream/<InitReadAsync>d__52")]
		public sealed class _InitReadAsync_d__52 : ValueType
		{
			// Token: 0x06002273 RID: 8819 RVA: 0x000ABE4C File Offset: 0x000AA04C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601803, XrefRangeEnd = 601839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._InitReadAsync_d__52.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002274 RID: 8820 RVA: 0x000ABE94 File Offset: 0x000AA094
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 601839, XrefRangeEnd = 601843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebResponseStream._InitReadAsync_d__52.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002275 RID: 8821 RVA: 0x000ABEF4 File Offset: 0x000AA0F4
			// Note: this type is marked as 'beforefieldinit'.
			static _InitReadAsync_d__52()
			{
				Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebResponseStream>.NativeClassPtr, "<InitReadAsync>d__52");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr);
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "<>1__state");
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "<>t__builder");
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_field_Public_WebResponseStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "<>4__this");
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "cancellationToken");
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__buffer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "<buffer>5__2");
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__state_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "<state>5__3");
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__position_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "<position>5__4");
				WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, "<>u__1");
				WebResponseStream._InitReadAsync_d__52.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, 100667393);
				WebResponseStream._InitReadAsync_d__52.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr, 100667394);
			}

			// Token: 0x06002276 RID: 8822 RVA: 0x000042F3 File Offset: 0x000024F3
			public _InitReadAsync_d__52(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002277 RID: 8823 RVA: 0x000ABFE7 File Offset: 0x000AA1E7
			public _InitReadAsync_d__52()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebResponseStream._InitReadAsync_d__52>.NativeClassPtr))
			{
			}

			// Token: 0x17000AF1 RID: 2801
			// (get) Token: 0x06002278 RID: 8824 RVA: 0x000ABFFC File Offset: 0x000AA1FC
			// (set) Token: 0x06002279 RID: 8825 RVA: 0x000AC024 File Offset: 0x000AA224
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000AF2 RID: 2802
			// (get) Token: 0x0600227A RID: 8826 RVA: 0x000AC048 File Offset: 0x000AA248
			// (set) Token: 0x0600227B RID: 8827 RVA: 0x000AC07A File Offset: 0x000AA27A
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AF3 RID: 2803
			// (get) Token: 0x0600227C RID: 8828 RVA: 0x000AC0B0 File Offset: 0x000AA2B0
			// (set) Token: 0x0600227D RID: 8829 RVA: 0x000AC0E4 File Offset: 0x000AA2E4
			public unsafe WebResponseStream field_Public_WebResponseStream_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_field_Public_WebResponseStream_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebResponseStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_field_Public_WebResponseStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AF4 RID: 2804
			// (get) Token: 0x0600227E RID: 8830 RVA: 0x000AC10C File Offset: 0x000AA30C
			// (set) Token: 0x0600227F RID: 8831 RVA: 0x000AC13E File Offset: 0x000AA33E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000AF5 RID: 2805
			// (get) Token: 0x06002280 RID: 8832 RVA: 0x000AC174 File Offset: 0x000AA374
			// (set) Token: 0x06002281 RID: 8833 RVA: 0x000AC1A8 File Offset: 0x000AA3A8
			public unsafe BufferOffsetSize _buffer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__buffer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__buffer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AF6 RID: 2806
			// (get) Token: 0x06002282 RID: 8834 RVA: 0x000AC1D0 File Offset: 0x000AA3D0
			// (set) Token: 0x06002283 RID: 8835 RVA: 0x000AC1F8 File Offset: 0x000AA3F8
			public unsafe ReadState _state_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__state_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__state_5__3)) = value;
				}
			}

			// Token: 0x17000AF7 RID: 2807
			// (get) Token: 0x06002284 RID: 8836 RVA: 0x000AC21C File Offset: 0x000AA41C
			// (set) Token: 0x06002285 RID: 8837 RVA: 0x000AC244 File Offset: 0x000AA444
			public unsafe int _position_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__position_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr__position_5__4)) = value;
				}
			}

			// Token: 0x17000AF8 RID: 2808
			// (get) Token: 0x06002286 RID: 8838 RVA: 0x000AC268 File Offset: 0x000AA468
			// (set) Token: 0x06002287 RID: 8839 RVA: 0x000AC29C File Offset: 0x000AA49C
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebResponseStream._InitReadAsync_d__52.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AED RID: 6893
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001AEE RID: 6894
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001AEF RID: 6895
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebResponseStream_0;

			// Token: 0x04001AF0 RID: 6896
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001AF1 RID: 6897
			private static readonly IntPtr NativeFieldInfoPtr__buffer_5__2;

			// Token: 0x04001AF2 RID: 6898
			private static readonly IntPtr NativeFieldInfoPtr__state_5__3;

			// Token: 0x04001AF3 RID: 6899
			private static readonly IntPtr NativeFieldInfoPtr__position_5__4;

			// Token: 0x04001AF4 RID: 6900
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001AF5 RID: 6901
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001AF6 RID: 6902
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
