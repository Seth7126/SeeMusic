using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x02000267 RID: 615
	public sealed class SocketAsyncResult : IOAsyncResult
	{
		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002537 RID: 9527 RVA: 0x000BA05C File Offset: 0x000B825C
		public unsafe IntPtr Handle
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 605179, RefRangeEnd = 605180, XrefRangeStart = 605178, XrefRangeEnd = 605179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x000BA0AC File Offset: 0x000B82AC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketAsyncResult()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x000BA0F8 File Offset: 0x000B82F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605180, XrefRangeEnd = 605192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Socket socket, AsyncCallback callback, Object state, SocketOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(socket);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Init_Public_Void_Socket_AsyncCallback_Object_SocketOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x000BA194 File Offset: 0x000B8394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605192, XrefRangeEnd = 605194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketAsyncResult(Socket socket, AsyncCallback callback, Object state, SocketOperation operation)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(socket);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr__ctor_Public_Void_Socket_AsyncCallback_Object_SocketOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x0600253B RID: 9531 RVA: 0x000BA23C File Offset: 0x000B843C
		public unsafe SocketError ErrorCode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605194, XrefRangeEnd = 605196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_get_ErrorCode_Public_get_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x000BA28C File Offset: 0x000B848C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 605196, RefRangeEnd = 605210, XrefRangeStart = 605196, XrefRangeEnd = 605196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckIfThrowDelayedException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_CheckIfThrowDelayedException_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x000BA2D0 File Offset: 0x000B84D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605210, XrefRangeEnd = 605211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CompleteDisposed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_CompleteDisposed_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x000BA314 File Offset: 0x000B8514
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 605236, RefRangeEnd = 605258, XrefRangeStart = 605211, XrefRangeEnd = 605236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x000BA358 File Offset: 0x000B8558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605258, XrefRangeEnd = 605259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete(bool synch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref synch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x000BA3AC File Offset: 0x000B85AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605259, XrefRangeEnd = 605260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete(int total)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref total;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x000BA400 File Offset: 0x000B8600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605260, XrefRangeEnd = 605262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete(Exception e, bool synch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref synch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Exception_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000BA46C File Offset: 0x000B866C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605262, XrefRangeEnd = 605264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x000BA4C8 File Offset: 0x000B86C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605264, XrefRangeEnd = 605266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete(Socket s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x000BA524 File Offset: 0x000B8724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605266, XrefRangeEnd = 605268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete(Socket s, int total)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref total;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Socket_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x000BA590 File Offset: 0x000B8790
		// Note: this type is marked as 'beforefieldinit'.
		static SocketAsyncResult()
		{
			Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Sockets", "SocketAsyncResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr);
			SocketAsyncResult.NativeFieldInfoPtr_socket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "socket");
			SocketAsyncResult.NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "operation");
			SocketAsyncResult.NativeFieldInfoPtr_DelayedException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "DelayedException");
			SocketAsyncResult.NativeFieldInfoPtr_EndPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "EndPoint");
			SocketAsyncResult.NativeFieldInfoPtr_Buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "Buffer");
			SocketAsyncResult.NativeFieldInfoPtr_Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "Offset");
			SocketAsyncResult.NativeFieldInfoPtr_Size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "Size");
			SocketAsyncResult.NativeFieldInfoPtr_SockFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "SockFlags");
			SocketAsyncResult.NativeFieldInfoPtr_AcceptSocket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "AcceptSocket");
			SocketAsyncResult.NativeFieldInfoPtr_Addresses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "Addresses");
			SocketAsyncResult.NativeFieldInfoPtr_Port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "Port");
			SocketAsyncResult.NativeFieldInfoPtr_Buffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "Buffers");
			SocketAsyncResult.NativeFieldInfoPtr_ReuseSocket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "ReuseSocket");
			SocketAsyncResult.NativeFieldInfoPtr_CurrentAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "CurrentAddress");
			SocketAsyncResult.NativeFieldInfoPtr_AcceptedSocket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "AcceptedSocket");
			SocketAsyncResult.NativeFieldInfoPtr_Total = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "Total");
			SocketAsyncResult.NativeFieldInfoPtr_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "error");
			SocketAsyncResult.NativeFieldInfoPtr_EndCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "EndCalled");
			SocketAsyncResult.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667726);
			SocketAsyncResult.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667727);
			SocketAsyncResult.NativeMethodInfoPtr_Init_Public_Void_Socket_AsyncCallback_Object_SocketOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667728);
			SocketAsyncResult.NativeMethodInfoPtr__ctor_Public_Void_Socket_AsyncCallback_Object_SocketOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667729);
			SocketAsyncResult.NativeMethodInfoPtr_get_ErrorCode_Public_get_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667730);
			SocketAsyncResult.NativeMethodInfoPtr_CheckIfThrowDelayedException_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667731);
			SocketAsyncResult.NativeMethodInfoPtr_CompleteDisposed_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667732);
			SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667733);
			SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667734);
			SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667735);
			SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Exception_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667736);
			SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667737);
			SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667738);
			SocketAsyncResult.NativeMethodInfoPtr_Complete_Public_Void_Socket_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, 100667739);
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x000BA840 File Offset: 0x000B8A40
		public SocketAsyncResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x000BA84C File Offset: 0x000B8A4C
		// (set) Token: 0x06002548 RID: 9544 RVA: 0x000BA880 File Offset: 0x000B8A80
		public unsafe Socket socket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_socket);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_socket), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x000BA8A8 File Offset: 0x000B8AA8
		// (set) Token: 0x0600254A RID: 9546 RVA: 0x000BA8D0 File Offset: 0x000B8AD0
		public unsafe SocketOperation operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_operation)) = value;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x0600254B RID: 9547 RVA: 0x000BA8F4 File Offset: 0x000B8AF4
		// (set) Token: 0x0600254C RID: 9548 RVA: 0x000BA928 File Offset: 0x000B8B28
		public unsafe Exception DelayedException
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_DelayedException);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_DelayedException), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x000BA950 File Offset: 0x000B8B50
		// (set) Token: 0x0600254E RID: 9550 RVA: 0x000BA984 File Offset: 0x000B8B84
		public unsafe EndPoint EndPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_EndPoint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndPoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_EndPoint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x000BA9AC File Offset: 0x000B8BAC
		// (set) Token: 0x06002550 RID: 9552 RVA: 0x000BA9DE File Offset: 0x000B8BDE
		public Memory<byte> Buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Buffer);
				return new Memory<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Memory<byte>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Buffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Memory<byte>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x000BAA14 File Offset: 0x000B8C14
		// (set) Token: 0x06002552 RID: 9554 RVA: 0x000BAA3C File Offset: 0x000B8C3C
		public unsafe int Offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Offset)) = value;
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06002553 RID: 9555 RVA: 0x000BAA60 File Offset: 0x000B8C60
		// (set) Token: 0x06002554 RID: 9556 RVA: 0x000BAA88 File Offset: 0x000B8C88
		public unsafe int Size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Size)) = value;
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06002555 RID: 9557 RVA: 0x000BAAAC File Offset: 0x000B8CAC
		// (set) Token: 0x06002556 RID: 9558 RVA: 0x000BAAD4 File Offset: 0x000B8CD4
		public unsafe SocketFlags SockFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_SockFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_SockFlags)) = value;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06002557 RID: 9559 RVA: 0x000BAAF8 File Offset: 0x000B8CF8
		// (set) Token: 0x06002558 RID: 9560 RVA: 0x000BAB2C File Offset: 0x000B8D2C
		public unsafe Socket AcceptSocket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_AcceptSocket);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_AcceptSocket), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06002559 RID: 9561 RVA: 0x000BAB54 File Offset: 0x000B8D54
		// (set) Token: 0x0600255A RID: 9562 RVA: 0x000BAB88 File Offset: 0x000B8D88
		public unsafe Il2CppReferenceArray<IPAddress> Addresses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Addresses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Addresses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x0600255B RID: 9563 RVA: 0x000BABB0 File Offset: 0x000B8DB0
		// (set) Token: 0x0600255C RID: 9564 RVA: 0x000BABD8 File Offset: 0x000B8DD8
		public unsafe int Port
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Port);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Port)) = value;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x0600255D RID: 9565 RVA: 0x000BABFC File Offset: 0x000B8DFC
		// (set) Token: 0x0600255E RID: 9566 RVA: 0x000BAC30 File Offset: 0x000B8E30
		public unsafe IList<ArraySegment<byte>> Buffers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Buffers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<ArraySegment<byte>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Buffers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600255F RID: 9567 RVA: 0x000BAC58 File Offset: 0x000B8E58
		// (set) Token: 0x06002560 RID: 9568 RVA: 0x000BAC80 File Offset: 0x000B8E80
		public unsafe bool ReuseSocket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_ReuseSocket);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_ReuseSocket)) = value;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06002561 RID: 9569 RVA: 0x000BACA4 File Offset: 0x000B8EA4
		// (set) Token: 0x06002562 RID: 9570 RVA: 0x000BACCC File Offset: 0x000B8ECC
		public unsafe int CurrentAddress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_CurrentAddress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_CurrentAddress)) = value;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06002563 RID: 9571 RVA: 0x000BACF0 File Offset: 0x000B8EF0
		// (set) Token: 0x06002564 RID: 9572 RVA: 0x000BAD24 File Offset: 0x000B8F24
		public unsafe Socket AcceptedSocket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_AcceptedSocket);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_AcceptedSocket), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06002565 RID: 9573 RVA: 0x000BAD4C File Offset: 0x000B8F4C
		// (set) Token: 0x06002566 RID: 9574 RVA: 0x000BAD74 File Offset: 0x000B8F74
		public unsafe int Total
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Total);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_Total)) = value;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06002567 RID: 9575 RVA: 0x000BAD98 File Offset: 0x000B8F98
		// (set) Token: 0x06002568 RID: 9576 RVA: 0x000BADC0 File Offset: 0x000B8FC0
		public unsafe int error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_error);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_error)) = value;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002569 RID: 9577 RVA: 0x000BADE4 File Offset: 0x000B8FE4
		// (set) Token: 0x0600256A RID: 9578 RVA: 0x000BAE0C File Offset: 0x000B900C
		public unsafe int EndCalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_EndCalled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAsyncResult.NativeFieldInfoPtr_EndCalled)) = value;
			}
		}

		// Token: 0x04001DCD RID: 7629
		private static readonly IntPtr NativeFieldInfoPtr_socket;

		// Token: 0x04001DCE RID: 7630
		private static readonly IntPtr NativeFieldInfoPtr_operation;

		// Token: 0x04001DCF RID: 7631
		private static readonly IntPtr NativeFieldInfoPtr_DelayedException;

		// Token: 0x04001DD0 RID: 7632
		private static readonly IntPtr NativeFieldInfoPtr_EndPoint;

		// Token: 0x04001DD1 RID: 7633
		private static readonly IntPtr NativeFieldInfoPtr_Buffer;

		// Token: 0x04001DD2 RID: 7634
		private static readonly IntPtr NativeFieldInfoPtr_Offset;

		// Token: 0x04001DD3 RID: 7635
		private static readonly IntPtr NativeFieldInfoPtr_Size;

		// Token: 0x04001DD4 RID: 7636
		private static readonly IntPtr NativeFieldInfoPtr_SockFlags;

		// Token: 0x04001DD5 RID: 7637
		private static readonly IntPtr NativeFieldInfoPtr_AcceptSocket;

		// Token: 0x04001DD6 RID: 7638
		private static readonly IntPtr NativeFieldInfoPtr_Addresses;

		// Token: 0x04001DD7 RID: 7639
		private static readonly IntPtr NativeFieldInfoPtr_Port;

		// Token: 0x04001DD8 RID: 7640
		private static readonly IntPtr NativeFieldInfoPtr_Buffers;

		// Token: 0x04001DD9 RID: 7641
		private static readonly IntPtr NativeFieldInfoPtr_ReuseSocket;

		// Token: 0x04001DDA RID: 7642
		private static readonly IntPtr NativeFieldInfoPtr_CurrentAddress;

		// Token: 0x04001DDB RID: 7643
		private static readonly IntPtr NativeFieldInfoPtr_AcceptedSocket;

		// Token: 0x04001DDC RID: 7644
		private static readonly IntPtr NativeFieldInfoPtr_Total;

		// Token: 0x04001DDD RID: 7645
		private static readonly IntPtr NativeFieldInfoPtr_error;

		// Token: 0x04001DDE RID: 7646
		private static readonly IntPtr NativeFieldInfoPtr_EndCalled;

		// Token: 0x04001DDF RID: 7647
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0;

		// Token: 0x04001DE0 RID: 7648
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001DE1 RID: 7649
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_Socket_AsyncCallback_Object_SocketOperation_0;

		// Token: 0x04001DE2 RID: 7650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Socket_AsyncCallback_Object_SocketOperation_0;

		// Token: 0x04001DE3 RID: 7651
		private static readonly IntPtr NativeMethodInfoPtr_get_ErrorCode_Public_get_SocketError_0;

		// Token: 0x04001DE4 RID: 7652
		private static readonly IntPtr NativeMethodInfoPtr_CheckIfThrowDelayedException_Public_Void_0;

		// Token: 0x04001DE5 RID: 7653
		private static readonly IntPtr NativeMethodInfoPtr_CompleteDisposed_Internal_Virtual_Void_0;

		// Token: 0x04001DE6 RID: 7654
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_0;

		// Token: 0x04001DE7 RID: 7655
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_Boolean_0;

		// Token: 0x04001DE8 RID: 7656
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_Int32_0;

		// Token: 0x04001DE9 RID: 7657
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_Exception_Boolean_0;

		// Token: 0x04001DEA RID: 7658
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_Exception_0;

		// Token: 0x04001DEB RID: 7659
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_Socket_0;

		// Token: 0x04001DEC RID: 7660
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_Socket_Int32_0;

		// Token: 0x02000268 RID: 616
		[ObfuscatedName("System.Net.Sockets.SocketAsyncResult/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObWaUnique : Object
		{
			// Token: 0x0600256B RID: 9579 RVA: 0x000BAE30 File Offset: 0x000B9030
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObWaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600256C RID: 9580 RVA: 0x000BAE7C File Offset: 0x000B907C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605174, XrefRangeEnd = 605178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Complete_b__27_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeMethodInfoPtr__Complete_b__27_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600256D RID: 9581 RVA: 0x000BAED8 File Offset: 0x000B90D8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObWaUnique()
			{
				Il2CppClassPointerStore<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SocketAsyncResult>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>.NativeClassPtr);
				SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>.NativeClassPtr, "<>9");
				SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>.NativeClassPtr, "<>9__27_0");
				SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>.NativeClassPtr, 100667741);
				SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeMethodInfoPtr__Complete_b__27_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>.NativeClassPtr, 100667742);
			}

			// Token: 0x0600256E RID: 9582 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedObWaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BD6 RID: 3030
			// (get) Token: 0x0600256F RID: 9583 RVA: 0x000BAF54 File Offset: 0x000B9154
			// (set) Token: 0x06002570 RID: 9584 RVA: 0x000BAF7F File Offset: 0x000B917F
			public unsafe static SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BD7 RID: 3031
			// (get) Token: 0x06002571 RID: 9585 RVA: 0x000BAF94 File Offset: 0x000B9194
			// (set) Token: 0x06002572 RID: 9586 RVA: 0x000BAFBF File Offset: 0x000B91BF
			public unsafe static WaitCallback __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SocketAsyncResult.ObjectCompilerGeneratedNPrivateSealedObWaUnique.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001DED RID: 7661
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001DEE RID: 7662
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x04001DEF RID: 7663
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001DF0 RID: 7664
			private static readonly IntPtr NativeMethodInfoPtr__Complete_b__27_0_Internal_Void_Object_0;
		}
	}
}
