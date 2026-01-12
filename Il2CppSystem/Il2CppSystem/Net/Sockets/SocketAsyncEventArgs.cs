using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x02000266 RID: 614
	public class SocketAsyncEventArgs : EventArgs
	{
		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x000B8EA0 File Offset: 0x000B70A0
		// (set) Token: 0x060024FA RID: 9466 RVA: 0x000B8EF8 File Offset: 0x000B70F8
		public unsafe Socket AcceptSocket
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_AcceptSocket_Public_get_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_set_AcceptSocket_Public_set_Void_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x000B8F54 File Offset: 0x000B7154
		// (set) Token: 0x060024FC RID: 9468 RVA: 0x000B8FA4 File Offset: 0x000B71A4
		public unsafe int BytesTransferred
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_BytesTransferred_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_set_BytesTransferred_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (set) Token: 0x060024FD RID: 9469 RVA: 0x000B8FF8 File Offset: 0x000B71F8
		public unsafe SocketAsyncOperation LastOperation
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_set_LastOperation_Private_set_Void_SocketAsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (set) Token: 0x060024FE RID: 9470 RVA: 0x000B904C File Offset: 0x000B724C
		public unsafe EndPoint RemoteEndPoint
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_set_RemoteEndPoint_Public_set_Void_EndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x000B90A8 File Offset: 0x000B72A8
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x000B90F8 File Offset: 0x000B72F8
		public unsafe SocketError SocketError
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_SocketError_Public_get_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_set_SocketError_Public_set_Void_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (set) Token: 0x06002501 RID: 9473 RVA: 0x000B914C File Offset: 0x000B734C
		public unsafe SocketFlags SocketFlags
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_set_SocketFlags_Public_set_Void_SocketFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x000B91A0 File Offset: 0x000B73A0
		// (set) Token: 0x06002503 RID: 9475 RVA: 0x000B91F8 File Offset: 0x000B73F8
		public unsafe Object UserToken
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_UserToken_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_set_UserToken_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000B9254 File Offset: 0x000B7454
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605156, RefRangeEnd = 605157, XrefRangeStart = 605146, XrefRangeEnd = 605156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketAsyncEventArgs(bool flowExecutionContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flowExecutionContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000B92B4 File Offset: 0x000B74B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605157, XrefRangeEnd = 605160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SocketAsyncEventArgs.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000B9304 File Offset: 0x000B7504
		[CallerCount(0)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000B9358 File Offset: 0x000B7558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605160, XrefRangeEnd = 605165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000B939C File Offset: 0x000B759C
		[CallerCount(0)]
		public unsafe void SetBytesTransferred(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_SetBytesTransferred_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x000B93F0 File Offset: 0x000B75F0
		public unsafe Socket CurrentSocket
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_CurrentSocket_Internal_get_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr3) : null;
			}
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000B9448 File Offset: 0x000B7648
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrentSocket(Socket socket)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(socket);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_SetCurrentSocket_Internal_Void_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000B94A4 File Offset: 0x000B76A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605165, XrefRangeEnd = 605167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLastOperation(SocketAsyncOperation op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_SetLastOperation_Internal_Void_SocketAsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x000B94F8 File Offset: 0x000B76F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605167, XrefRangeEnd = 605168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete_internal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_Complete_internal_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x000B953C File Offset: 0x000B773C
		[CallerCount(0)]
		public unsafe virtual void OnCompleted(SocketAsyncEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SocketAsyncEventArgs.NativeMethodInfoPtr_OnCompleted_Protected_Virtual_New_Void_SocketAsyncEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x000B95A0 File Offset: 0x000B77A0
		public unsafe Memory<byte> MemoryBuffer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_MemoryBuffer_Public_get_Memory_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Memory<byte>(intPtr);
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600250F RID: 9487 RVA: 0x000B95EC File Offset: 0x000B77EC
		public unsafe int Offset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_Offset_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x000B963C File Offset: 0x000B783C
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x000B968C File Offset: 0x000B788C
		public unsafe IList<ArraySegment<byte>> BufferList
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_get_BufferList_Public_get_IList_1_ArraySegment_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<ArraySegment<byte>>>(intPtr3) : null;
			}
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x000B96E4 File Offset: 0x000B78E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605168, XrefRangeEnd = 605174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBuffer(Memory<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncEventArgs.NativeMethodInfoPtr_SetBuffer_Public_Void_Memory_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x000B9744 File Offset: 0x000B7944
		// Note: this type is marked as 'beforefieldinit'.
		static SocketAsyncEventArgs()
		{
			Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Sockets", "SocketAsyncEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr);
			SocketAsyncEventArgs.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "disposed");
			SocketAsyncEventArgs.NativeFieldInfoPtr_in_progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "in_progress");
			SocketAsyncEventArgs.NativeFieldInfoPtr_remote_ep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "remote_ep");
			SocketAsyncEventArgs.NativeFieldInfoPtr_current_socket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "current_socket");
			SocketAsyncEventArgs.NativeFieldInfoPtr_socket_async_result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "socket_async_result");
			SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Socket_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "<AcceptSocket>k__BackingField");
			SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "<BytesTransferred>k__BackingField");
			SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketAsyncOperation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "<LastOperation>k__BackingField");
			SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketError_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "<SocketError>k__BackingField");
			SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketFlags_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "<SocketFlags>k__BackingField");
			SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "<UserToken>k__BackingField");
			SocketAsyncEventArgs.NativeFieldInfoPtr_Completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "Completed");
			SocketAsyncEventArgs.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "_buffer");
			SocketAsyncEventArgs.NativeFieldInfoPtr__offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "_offset");
			SocketAsyncEventArgs.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "_count");
			SocketAsyncEventArgs.NativeFieldInfoPtr__bufferIsExplicitArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "_bufferIsExplicitArray");
			SocketAsyncEventArgs.NativeFieldInfoPtr__bufferList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, "_bufferList");
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_AcceptSocket_Public_get_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667700);
			SocketAsyncEventArgs.NativeMethodInfoPtr_set_AcceptSocket_Public_set_Void_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667701);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_BytesTransferred_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667702);
			SocketAsyncEventArgs.NativeMethodInfoPtr_set_BytesTransferred_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667703);
			SocketAsyncEventArgs.NativeMethodInfoPtr_set_LastOperation_Private_set_Void_SocketAsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667704);
			SocketAsyncEventArgs.NativeMethodInfoPtr_set_RemoteEndPoint_Public_set_Void_EndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667705);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_SocketError_Public_get_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667706);
			SocketAsyncEventArgs.NativeMethodInfoPtr_set_SocketError_Public_set_Void_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667707);
			SocketAsyncEventArgs.NativeMethodInfoPtr_set_SocketFlags_Public_set_Void_SocketFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667708);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_UserToken_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667709);
			SocketAsyncEventArgs.NativeMethodInfoPtr_set_UserToken_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667710);
			SocketAsyncEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667711);
			SocketAsyncEventArgs.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667712);
			SocketAsyncEventArgs.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667713);
			SocketAsyncEventArgs.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667714);
			SocketAsyncEventArgs.NativeMethodInfoPtr_SetBytesTransferred_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667715);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_CurrentSocket_Internal_get_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667716);
			SocketAsyncEventArgs.NativeMethodInfoPtr_SetCurrentSocket_Internal_Void_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667717);
			SocketAsyncEventArgs.NativeMethodInfoPtr_SetLastOperation_Internal_Void_SocketAsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667718);
			SocketAsyncEventArgs.NativeMethodInfoPtr_Complete_internal_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667719);
			SocketAsyncEventArgs.NativeMethodInfoPtr_OnCompleted_Protected_Virtual_New_Void_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667720);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_MemoryBuffer_Public_get_Memory_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667721);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_Offset_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667722);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667723);
			SocketAsyncEventArgs.NativeMethodInfoPtr_get_BufferList_Public_get_IList_1_ArraySegment_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667724);
			SocketAsyncEventArgs.NativeMethodInfoPtr_SetBuffer_Public_Void_Memory_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncEventArgs>.NativeClassPtr, 100667725);
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x00031148 File Offset: 0x0002F348
		public SocketAsyncEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06002515 RID: 9493 RVA: 0x000B9AD0 File Offset: 0x000B7CD0
		// (set) Token: 0x06002516 RID: 9494 RVA: 0x000B9AF8 File Offset: 0x000B7CF8
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06002517 RID: 9495 RVA: 0x000B9B1C File Offset: 0x000B7D1C
		// (set) Token: 0x06002518 RID: 9496 RVA: 0x000B9B44 File Offset: 0x000B7D44
		public unsafe int in_progress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_in_progress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_in_progress)) = value;
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x000B9B68 File Offset: 0x000B7D68
		// (set) Token: 0x0600251A RID: 9498 RVA: 0x000B9B9C File Offset: 0x000B7D9C
		public unsafe EndPoint remote_ep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_remote_ep);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndPoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_remote_ep), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x000B9BC4 File Offset: 0x000B7DC4
		// (set) Token: 0x0600251C RID: 9500 RVA: 0x000B9BF8 File Offset: 0x000B7DF8
		public unsafe Socket current_socket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_current_socket);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_current_socket), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x000B9C20 File Offset: 0x000B7E20
		// (set) Token: 0x0600251E RID: 9502 RVA: 0x000B9C54 File Offset: 0x000B7E54
		public unsafe SocketAsyncResult socket_async_result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_socket_async_result);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SocketAsyncResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_socket_async_result), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x000B9C7C File Offset: 0x000B7E7C
		// (set) Token: 0x06002520 RID: 9504 RVA: 0x000B9CB0 File Offset: 0x000B7EB0
		public unsafe Socket field_Private_Socket_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Socket_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Socket_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06002521 RID: 9505 RVA: 0x000B9CD8 File Offset: 0x000B7ED8
		// (set) Token: 0x06002522 RID: 9506 RVA: 0x000B9D00 File Offset: 0x000B7F00
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06002523 RID: 9507 RVA: 0x000B9D24 File Offset: 0x000B7F24
		// (set) Token: 0x06002524 RID: 9508 RVA: 0x000B9D4C File Offset: 0x000B7F4C
		public unsafe SocketAsyncOperation field_Private_SocketAsyncOperation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketAsyncOperation_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketAsyncOperation_0)) = value;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06002525 RID: 9509 RVA: 0x000B9D70 File Offset: 0x000B7F70
		// (set) Token: 0x06002526 RID: 9510 RVA: 0x000B9D98 File Offset: 0x000B7F98
		public unsafe SocketError field_Private_SocketError_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketError_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketError_0)) = value;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x000B9DBC File Offset: 0x000B7FBC
		// (set) Token: 0x06002528 RID: 9512 RVA: 0x000B9DE4 File Offset: 0x000B7FE4
		public unsafe SocketFlags field_Private_SocketFlags_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketFlags_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_SocketFlags_0)) = value;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x000B9E08 File Offset: 0x000B8008
		// (set) Token: 0x0600252A RID: 9514 RVA: 0x000B9E3C File Offset: 0x000B803C
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x000B9E64 File Offset: 0x000B8064
		// (set) Token: 0x0600252C RID: 9516 RVA: 0x000B9E98 File Offset: 0x000B8098
		public unsafe EventHandler<SocketAsyncEventArgs> Completed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_Completed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<SocketAsyncEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr_Completed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x0600252D RID: 9517 RVA: 0x000B9EC0 File Offset: 0x000B80C0
		// (set) Token: 0x0600252E RID: 9518 RVA: 0x000B9EF4 File Offset: 0x000B80F4
		public unsafe Memory<byte> _buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Memory<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x0600252F RID: 9519 RVA: 0x000B9F1C File Offset: 0x000B811C
		// (set) Token: 0x06002530 RID: 9520 RVA: 0x000B9F44 File Offset: 0x000B8144
		public unsafe int _offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__offset)) = value;
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06002531 RID: 9521 RVA: 0x000B9F68 File Offset: 0x000B8168
		// (set) Token: 0x06002532 RID: 9522 RVA: 0x000B9F90 File Offset: 0x000B8190
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06002533 RID: 9523 RVA: 0x000B9FB4 File Offset: 0x000B81B4
		// (set) Token: 0x06002534 RID: 9524 RVA: 0x000B9FDC File Offset: 0x000B81DC
		public unsafe bool _bufferIsExplicitArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__bufferIsExplicitArray);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__bufferIsExplicitArray)) = value;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06002535 RID: 9525 RVA: 0x000BA000 File Offset: 0x000B8200
		// (set) Token: 0x06002536 RID: 9526 RVA: 0x000BA034 File Offset: 0x000B8234
		public unsafe IList<ArraySegment<byte>> _bufferList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__bufferList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<ArraySegment<byte>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncEventArgs.NativeFieldInfoPtr__bufferList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001DA2 RID: 7586
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x04001DA3 RID: 7587
		private static readonly IntPtr NativeFieldInfoPtr_in_progress;

		// Token: 0x04001DA4 RID: 7588
		private static readonly IntPtr NativeFieldInfoPtr_remote_ep;

		// Token: 0x04001DA5 RID: 7589
		private static readonly IntPtr NativeFieldInfoPtr_current_socket;

		// Token: 0x04001DA6 RID: 7590
		private static readonly IntPtr NativeFieldInfoPtr_socket_async_result;

		// Token: 0x04001DA7 RID: 7591
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Socket_0;

		// Token: 0x04001DA8 RID: 7592
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001DA9 RID: 7593
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SocketAsyncOperation_0;

		// Token: 0x04001DAA RID: 7594
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SocketError_0;

		// Token: 0x04001DAB RID: 7595
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SocketFlags_0;

		// Token: 0x04001DAC RID: 7596
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04001DAD RID: 7597
		private static readonly IntPtr NativeFieldInfoPtr_Completed;

		// Token: 0x04001DAE RID: 7598
		private static readonly IntPtr NativeFieldInfoPtr__buffer;

		// Token: 0x04001DAF RID: 7599
		private static readonly IntPtr NativeFieldInfoPtr__offset;

		// Token: 0x04001DB0 RID: 7600
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x04001DB1 RID: 7601
		private static readonly IntPtr NativeFieldInfoPtr__bufferIsExplicitArray;

		// Token: 0x04001DB2 RID: 7602
		private static readonly IntPtr NativeFieldInfoPtr__bufferList;

		// Token: 0x04001DB3 RID: 7603
		private static readonly IntPtr NativeMethodInfoPtr_get_AcceptSocket_Public_get_Socket_0;

		// Token: 0x04001DB4 RID: 7604
		private static readonly IntPtr NativeMethodInfoPtr_set_AcceptSocket_Public_set_Void_Socket_0;

		// Token: 0x04001DB5 RID: 7605
		private static readonly IntPtr NativeMethodInfoPtr_get_BytesTransferred_Public_get_Int32_0;

		// Token: 0x04001DB6 RID: 7606
		private static readonly IntPtr NativeMethodInfoPtr_set_BytesTransferred_Private_set_Void_Int32_0;

		// Token: 0x04001DB7 RID: 7607
		private static readonly IntPtr NativeMethodInfoPtr_set_LastOperation_Private_set_Void_SocketAsyncOperation_0;

		// Token: 0x04001DB8 RID: 7608
		private static readonly IntPtr NativeMethodInfoPtr_set_RemoteEndPoint_Public_set_Void_EndPoint_0;

		// Token: 0x04001DB9 RID: 7609
		private static readonly IntPtr NativeMethodInfoPtr_get_SocketError_Public_get_SocketError_0;

		// Token: 0x04001DBA RID: 7610
		private static readonly IntPtr NativeMethodInfoPtr_set_SocketError_Public_set_Void_SocketError_0;

		// Token: 0x04001DBB RID: 7611
		private static readonly IntPtr NativeMethodInfoPtr_set_SocketFlags_Public_set_Void_SocketFlags_0;

		// Token: 0x04001DBC RID: 7612
		private static readonly IntPtr NativeMethodInfoPtr_get_UserToken_Public_get_Object_0;

		// Token: 0x04001DBD RID: 7613
		private static readonly IntPtr NativeMethodInfoPtr_set_UserToken_Public_set_Void_Object_0;

		// Token: 0x04001DBE RID: 7614
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0;

		// Token: 0x04001DBF RID: 7615
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001DC0 RID: 7616
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x04001DC1 RID: 7617
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001DC2 RID: 7618
		private static readonly IntPtr NativeMethodInfoPtr_SetBytesTransferred_Internal_Void_Int32_0;

		// Token: 0x04001DC3 RID: 7619
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSocket_Internal_get_Socket_0;

		// Token: 0x04001DC4 RID: 7620
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentSocket_Internal_Void_Socket_0;

		// Token: 0x04001DC5 RID: 7621
		private static readonly IntPtr NativeMethodInfoPtr_SetLastOperation_Internal_Void_SocketAsyncOperation_0;

		// Token: 0x04001DC6 RID: 7622
		private static readonly IntPtr NativeMethodInfoPtr_Complete_internal_Internal_Void_0;

		// Token: 0x04001DC7 RID: 7623
		private static readonly IntPtr NativeMethodInfoPtr_OnCompleted_Protected_Virtual_New_Void_SocketAsyncEventArgs_0;

		// Token: 0x04001DC8 RID: 7624
		private static readonly IntPtr NativeMethodInfoPtr_get_MemoryBuffer_Public_get_Memory_1_Byte_0;

		// Token: 0x04001DC9 RID: 7625
		private static readonly IntPtr NativeMethodInfoPtr_get_Offset_Public_get_Int32_0;

		// Token: 0x04001DCA RID: 7626
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04001DCB RID: 7627
		private static readonly IntPtr NativeMethodInfoPtr_get_BufferList_Public_get_IList_1_ArraySegment_1_Byte_0;

		// Token: 0x04001DCC RID: 7628
		private static readonly IntPtr NativeMethodInfoPtr_SetBuffer_Public_Void_Memory_1_Byte_0;
	}
}
