using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net.NetworkInformation;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Il2CppSystem.Threading.Tasks.Sources;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x0200024A RID: 586
	public class Socket : Object
	{
		// Token: 0x06002341 RID: 9025 RVA: 0x000AF534 File Offset: 0x000AD734
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603282, RefRangeEnd = 603284, XrefRangeStart = 603236, XrefRangeEnd = 603282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask<int> ReceiveAsync(Memory<byte> buffer, SocketFlags socketFlags, bool fromNetworkStream, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromNetworkStream;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReceiveAsync_Internal_ValueTask_1_Int32_Memory_1_Byte_SocketFlags_Boolean_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask<int>(intPtr);
		}

		// Token: 0x06002342 RID: 9026 RVA: 0x000AF5DC File Offset: 0x000AD7DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603332, RefRangeEnd = 603333, XrefRangeStart = 603284, XrefRangeEnd = 603332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> ReceiveAsyncApm(Memory<byte> buffer, SocketFlags socketFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReceiveAsyncApm_Private_Task_1_Int32_Memory_1_Byte_SocketFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06002343 RID: 9027 RVA: 0x000AF65C File Offset: 0x000AD85C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603378, RefRangeEnd = 603380, XrefRangeStart = 603333, XrefRangeEnd = 603378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask SendAsyncForNetworkStream(ReadOnlyMemory<byte> buffer, SocketFlags socketFlags, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SendAsyncForNetworkStream_Internal_ValueTask_ReadOnlyMemory_1_Byte_SocketFlags_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask(intPtr);
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x000AF6F0 File Offset: 0x000AD8F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603434, RefRangeEnd = 603435, XrefRangeStart = 603380, XrefRangeEnd = 603434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> SendAsyncApm(ReadOnlyMemory<byte> buffer, SocketFlags socketFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SendAsyncApm_Private_Task_1_Int32_ReadOnlyMemory_1_Byte_SocketFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x000AF770 File Offset: 0x000AD970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603435, XrefRangeEnd = 603457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CompleteAccept(Socket s, Socket.TaskSocketAsyncEventArgs<Socket> saea)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saea);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_CompleteAccept_Private_Static_Void_Socket_TaskSocketAsyncEventArgs_1_Socket_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x000AF7D4 File Offset: 0x000AD9D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603475, RefRangeEnd = 603477, XrefRangeStart = 603457, XrefRangeEnd = 603475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CompleteSendReceive(Socket s, Socket.Int32TaskSocketAsyncEventArgs saea, bool isReceive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saea);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isReceive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_CompleteSendReceive_Private_Static_Void_Socket_Int32TaskSocketAsyncEventArgs_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x000AF84C File Offset: 0x000ADA4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603488, RefRangeEnd = 603489, XrefRangeStart = 603477, XrefRangeEnd = 603488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetException(SocketError error, bool wrapExceptionsInIOExceptions = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wrapExceptionsInIOExceptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_GetException_Private_Static_Exception_SocketError_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x000AF8B8 File Offset: 0x000ADAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603489, XrefRangeEnd = 603494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReturnSocketAsyncEventArgs(Socket.Int32TaskSocketAsyncEventArgs saea, bool isReceive)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(saea);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isReceive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReturnSocketAsyncEventArgs_Private_Void_Int32TaskSocketAsyncEventArgs_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x000AF924 File Offset: 0x000ADB24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603494, XrefRangeEnd = 603498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReturnSocketAsyncEventArgs(Socket.TaskSocketAsyncEventArgs<Socket> saea)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(saea);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReturnSocketAsyncEventArgs_Private_Void_TaskSocketAsyncEventArgs_1_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x000AF980 File Offset: 0x000ADB80
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 603535, RefRangeEnd = 603542, XrefRangeStart = 603498, XrefRangeEnd = 603535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Socket(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref addressFamily;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref protocolType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_SocketType_ProtocolType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x0600234B RID: 9035 RVA: 0x000AFA04 File Offset: 0x000ADC04
		public unsafe static bool OSSupportsIPv4
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 603548, RefRangeEnd = 603550, XrefRangeStart = 603542, XrefRangeEnd = 603548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_OSSupportsIPv4_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x0600234C RID: 9036 RVA: 0x000AFA48 File Offset: 0x000ADC48
		public unsafe static bool OSSupportsIPv6
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 603556, RefRangeEnd = 603558, XrefRangeStart = 603550, XrefRangeEnd = 603556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_OSSupportsIPv6_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x0600234D RID: 9037 RVA: 0x000AFA8C File Offset: 0x000ADC8C
		public unsafe IntPtr Handle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x000AFADC File Offset: 0x000ADCDC
		public unsafe AddressFamily AddressFamily
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_AddressFamily_Public_get_AddressFamily_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x0600234F RID: 9039 RVA: 0x000AFB2C File Offset: 0x000ADD2C
		public unsafe SocketType SocketType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_SocketType_Public_get_SocketType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06002350 RID: 9040 RVA: 0x000AFB7C File Offset: 0x000ADD7C
		public unsafe ProtocolType ProtocolType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_ProtocolType_Public_get_ProtocolType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (set) Token: 0x06002351 RID: 9041 RVA: 0x000AFBCC File Offset: 0x000ADDCC
		public unsafe bool DontFragment
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603558, XrefRangeEnd = 603559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_set_DontFragment_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x000AFC20 File Offset: 0x000ADE20
		// (set) Token: 0x06002353 RID: 9043 RVA: 0x000AFC70 File Offset: 0x000ADE70
		public unsafe bool DualMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603559, XrefRangeEnd = 603563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_DualMode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603563, XrefRangeEnd = 603564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_set_DualMode_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x000AFCC4 File Offset: 0x000ADEC4
		public unsafe bool IsDualMode
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 603564, RefRangeEnd = 603570, XrefRangeStart = 603564, XrefRangeEnd = 603564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_IsDualMode_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000AFD14 File Offset: 0x000ADF14
		[CallerCount(0)]
		public unsafe bool CanTryAddressFamily(AddressFamily family)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref family;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_CanTryAddressFamily_Internal_Boolean_AddressFamily_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000AFD78 File Offset: 0x000ADF78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603570, XrefRangeEnd = 603571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000AFDF4 File Offset: 0x000ADFF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603571, XrefRangeEnd = 603572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Send(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x000AFE94 File Offset: 0x000AE094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603572, XrefRangeEnd = 603573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Receive(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x000AFF34 File Offset: 0x000AE134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603573, XrefRangeEnd = 603574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x000AFFB0 File Offset: 0x000AE1B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603578, RefRangeEnd = 603579, XrefRangeStart = 603574, XrefRangeEnd = 603578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IOControl(IOControlCode ioControlCode, Il2CppStructArray<byte> optionInValue, Il2CppStructArray<byte> optionOutValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ioControlCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionInValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionOutValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_IOControl_Public_Int32_IOControlCode_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000B0044 File Offset: 0x000AE244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603579, XrefRangeEnd = 603580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIPProtectionLevel(IPProtectionLevel level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SetIPProtectionLevel_Public_Void_IPProtectionLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000B0098 File Offset: 0x000AE298
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603581, RefRangeEnd = 603583, XrefRangeStart = 603580, XrefRangeEnd = 603581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginSend(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginSend_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000B0170 File Offset: 0x000AE370
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 603594, RefRangeEnd = 603598, XrefRangeStart = 603583, XrefRangeEnd = 603594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EndSend(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndSend_Public_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000B01D8 File Offset: 0x000AE3D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603599, RefRangeEnd = 603601, XrefRangeStart = 603598, XrefRangeEnd = 603599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginReceive(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginReceive_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000B02B0 File Offset: 0x000AE4B0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 603612, RefRangeEnd = 603616, XrefRangeStart = 603601, XrefRangeEnd = 603612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EndReceive(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndReceive_Public_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002360 RID: 9056 RVA: 0x000B0318 File Offset: 0x000AE518
		public unsafe static Object InternalSyncObject
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603616, XrefRangeEnd = 603631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x000B0360 File Offset: 0x000AE560
		public unsafe bool CleanedUp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_CleanedUp_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x000B03B0 File Offset: 0x000AE5B0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 603687, RefRangeEnd = 603693, XrefRangeStart = 603631, XrefRangeEnd = 603687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeSockets()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_InitializeSockets_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x000B03E4 File Offset: 0x000AE5E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603697, RefRangeEnd = 603698, XrefRangeStart = 603693, XrefRangeEnd = 603697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x000B0428 File Offset: 0x000AE628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Socket.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x000B0478 File Offset: 0x000AE678
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603702, RefRangeEnd = 603704, XrefRangeStart = 603698, XrefRangeEnd = 603702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalShutdown(SocketShutdown how)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref how;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_InternalShutdown_Internal_Void_SocketShutdown_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x000B04CC File Offset: 0x000AE6CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603709, RefRangeEnd = 603711, XrefRangeStart = 603704, XrefRangeEnd = 603709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue, bool silent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref optionLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref optionName;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref optionValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref silent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SetSocketOption_Internal_Void_SocketOptionLevel_SocketOptionName_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x000B055C File Offset: 0x000AE75C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603727, RefRangeEnd = 603728, XrefRangeStart = 603711, XrefRangeEnd = 603727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Socket(AddressFamily family, SocketType type, ProtocolType proto, SafeSocketHandle safe_handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref family;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proto;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(safe_handle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr__ctor_Internal_Void_AddressFamily_SocketType_ProtocolType_SafeSocketHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000B05F8 File Offset: 0x000AE7F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603730, RefRangeEnd = 603731, XrefRangeStart = 603728, XrefRangeEnd = 603730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SocketDefaults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SocketDefaults_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000B063C File Offset: 0x000AE83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603731, XrefRangeEnd = 603732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Socket_icall(AddressFamily family, SocketType type, ProtocolType proto, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref family;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proto;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Socket_icall_Private_Static_IntPtr_AddressFamily_SocketType_ProtocolType_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x0600236A RID: 9066 RVA: 0x000B06CC File Offset: 0x000AE8CC
		public unsafe EndPoint LocalEndPoint
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 603737, RefRangeEnd = 603740, XrefRangeStart = 603732, XrefRangeEnd = 603737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_LocalEndPoint_Public_get_EndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EndPoint>(intPtr3) : null;
			}
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000B0724 File Offset: 0x000AE924
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603748, RefRangeEnd = 603749, XrefRangeStart = 603740, XrefRangeEnd = 603748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SocketAddress LocalEndPoint_internal(SafeSocketHandle safeHandle, int family, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref family;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_LocalEndPoint_internal_Private_Static_SocketAddress_SafeSocketHandle_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SocketAddress>(intPtr3) : null;
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x000B07AC File Offset: 0x000AE9AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603749, XrefRangeEnd = 603750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SocketAddress LocalEndPoint_icall(IntPtr socket, int family, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref family;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_LocalEndPoint_icall_Private_Static_SocketAddress_IntPtr_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SocketAddress>(intPtr3) : null;
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x000B082C File Offset: 0x000AEA2C
		// (set) Token: 0x0600236E RID: 9070 RVA: 0x000B087C File Offset: 0x000AEA7C
		public unsafe bool Blocking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_Blocking_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 603755, RefRangeEnd = 603757, XrefRangeStart = 603750, XrefRangeEnd = 603755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_set_Blocking_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000B08D0 File Offset: 0x000AEAD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603765, RefRangeEnd = 603766, XrefRangeStart = 603757, XrefRangeEnd = 603765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blocking_internal(SafeSocketHandle safeHandle, bool block, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref block;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Blocking_internal_Private_Static_Void_SafeSocketHandle_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000B0944 File Offset: 0x000AEB44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603766, XrefRangeEnd = 603767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blocking_icall(IntPtr socket, bool block, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref block;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Blocking_icall_Internal_Static_Void_IntPtr_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x000B09B0 File Offset: 0x000AEBB0
		public unsafe bool Connected
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_Connected_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (set) Token: 0x06002372 RID: 9074 RVA: 0x000B0A00 File Offset: 0x000AEC00
		public unsafe bool NoDelay
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603767, XrefRangeEnd = 603769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_set_NoDelay_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x000B0A54 File Offset: 0x000AEC54
		public unsafe EndPoint RemoteEndPoint
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 603774, RefRangeEnd = 603777, XrefRangeStart = 603769, XrefRangeEnd = 603774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_RemoteEndPoint_Public_get_EndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EndPoint>(intPtr3) : null;
			}
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x000B0AAC File Offset: 0x000AECAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603785, RefRangeEnd = 603786, XrefRangeStart = 603777, XrefRangeEnd = 603785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SocketAddress RemoteEndPoint_internal(SafeSocketHandle safeHandle, int family, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref family;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_RemoteEndPoint_internal_Private_Static_SocketAddress_SafeSocketHandle_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SocketAddress>(intPtr3) : null;
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x000B0B34 File Offset: 0x000AED34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603786, XrefRangeEnd = 603787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SocketAddress RemoteEndPoint_icall(IntPtr socket, int family, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref family;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_RemoteEndPoint_icall_Private_Static_SocketAddress_IntPtr_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SocketAddress>(intPtr3) : null;
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x000B0BB4 File Offset: 0x000AEDB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603796, RefRangeEnd = 603798, XrefRangeStart = 603787, XrefRangeEnd = 603796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Poll(int microSeconds, SelectMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microSeconds;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Poll_Public_Boolean_Int32_SelectMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x000B0C2C File Offset: 0x000AEE2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603806, RefRangeEnd = 603807, XrefRangeStart = 603798, XrefRangeEnd = 603806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Poll_internal(SafeSocketHandle safeHandle, SelectMode mode, int timeout, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Poll_internal_Private_Static_Boolean_SafeSocketHandle_SelectMode_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000B0CC0 File Offset: 0x000AEEC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603807, XrefRangeEnd = 603808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Poll_icall(IntPtr socket, SelectMode mode, int timeout, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Poll_icall_Private_Static_Boolean_IntPtr_SelectMode_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x000B0D50 File Offset: 0x000AEF50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 603818, RefRangeEnd = 603821, XrefRangeStart = 603808, XrefRangeEnd = 603818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Socket Accept()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Accept_Public_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr3) : null;
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x000B0DA8 File Offset: 0x000AEFA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603829, RefRangeEnd = 603831, XrefRangeStart = 603821, XrefRangeEnd = 603829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Accept(Socket acceptSocket)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(acceptSocket);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Accept_Internal_Void_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x000B0E04 File Offset: 0x000AF004
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603847, RefRangeEnd = 603848, XrefRangeStart = 603831, XrefRangeEnd = 603847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginAccept(AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginAccept_Public_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x000B0E8C File Offset: 0x000AF08C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603860, RefRangeEnd = 603861, XrefRangeStart = 603848, XrefRangeEnd = 603860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Socket EndAccept(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndAccept_Public_Socket_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr3) : null;
			}
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x000B0EFC File Offset: 0x000AF0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603861, XrefRangeEnd = 603873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Socket EndAccept(out Il2CppStructArray<byte> buffer, out int bytesTransferred, IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bytesTransferred;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndAccept_Public_Socket_byref_Il2CppStructArray_1_Byte_byref_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			buffer = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr5) : null;
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x000B0FAC File Offset: 0x000AF1AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603885, RefRangeEnd = 603887, XrefRangeStart = 603873, XrefRangeEnd = 603885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeSocketHandle Accept_internal(SafeSocketHandle safeHandle, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Accept_internal_Private_Static_SafeSocketHandle_SafeSocketHandle_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeSocketHandle>(intPtr3) : null;
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x000B1034 File Offset: 0x000AF234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603887, XrefRangeEnd = 603888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Accept_icall(IntPtr sock, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Accept_icall_Private_Static_IntPtr_IntPtr_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x000B10B0 File Offset: 0x000AF2B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 603902, RefRangeEnd = 603905, XrefRangeStart = 603888, XrefRangeEnd = 603902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Bind(EndPoint localEP)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(localEP);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Bind_Public_Void_EndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x000B110C File Offset: 0x000AF30C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603913, RefRangeEnd = 603914, XrefRangeStart = 603905, XrefRangeEnd = 603913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Bind_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sa);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Bind_internal_Private_Static_Void_SafeSocketHandle_SocketAddress_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x000B1184 File Offset: 0x000AF384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603914, XrefRangeEnd = 603915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Bind_icall(IntPtr sock, SocketAddress sa, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sa);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Bind_icall_Private_Static_Void_IntPtr_SocketAddress_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x000B11F8 File Offset: 0x000AF3F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603920, RefRangeEnd = 603921, XrefRangeStart = 603915, XrefRangeEnd = 603920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Listen(int backlog)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref backlog;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Listen_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x000B124C File Offset: 0x000AF44C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603929, RefRangeEnd = 603930, XrefRangeStart = 603921, XrefRangeEnd = 603929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Listen_internal(SafeSocketHandle safeHandle, int backlog, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backlog;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Listen_internal_Private_Static_Void_SafeSocketHandle_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x000B12C0 File Offset: 0x000AF4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603930, XrefRangeEnd = 603931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Listen_icall(IntPtr sock, int backlog, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backlog;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Listen_icall_Private_Static_Void_IntPtr_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x000B132C File Offset: 0x000AF52C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 603937, RefRangeEnd = 603939, XrefRangeStart = 603931, XrefRangeEnd = 603937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Connect(IPAddress address, int port)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Connect_Public_Void_IPAddress_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x000B1398 File Offset: 0x000AF598
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 603969, RefRangeEnd = 603972, XrefRangeStart = 603939, XrefRangeEnd = 603969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Connect(EndPoint remoteEP)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(remoteEP);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Connect_Public_Void_EndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x000B13F4 File Offset: 0x000AF5F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 603997, RefRangeEnd = 603998, XrefRangeStart = 603972, XrefRangeEnd = 603997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginConnect(string host, int port, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_String_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x000B14A4 File Offset: 0x000AF6A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604009, RefRangeEnd = 604011, XrefRangeStart = 603998, XrefRangeEnd = 604009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginConnect(EndPoint remoteEP, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(remoteEP);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_EndPoint_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x000B1544 File Offset: 0x000AF744
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604022, RefRangeEnd = 604024, XrefRangeStart = 604011, XrefRangeEnd = 604022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BeginMConnect(SocketAsyncResult sockares)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sockares);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginMConnect_Private_Static_Boolean_SocketAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x000B159C File Offset: 0x000AF79C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604057, RefRangeEnd = 604059, XrefRangeStart = 604024, XrefRangeEnd = 604057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BeginSConnect(SocketAsyncResult sockares)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sockares);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginSConnect_Private_Static_Boolean_SocketAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x000B15F4 File Offset: 0x000AF7F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 604068, RefRangeEnd = 604072, XrefRangeStart = 604059, XrefRangeEnd = 604068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndConnect(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndConnect_Public_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x000B1650 File Offset: 0x000AF850
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604080, RefRangeEnd = 604081, XrefRangeStart = 604072, XrefRangeEnd = 604080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Connect_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sa);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Connect_internal_Private_Static_Void_SafeSocketHandle_SocketAddress_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x000B16DC File Offset: 0x000AF8DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604081, XrefRangeEnd = 604082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Connect_icall(IntPtr sock, SocketAddress sa, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sa);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Connect_icall_Private_Static_Void_IntPtr_SocketAddress_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x000B1760 File Offset: 0x000AF960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604082, XrefRangeEnd = 604087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Disconnect(bool reuseSocket)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reuseSocket;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Disconnect_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x000B17B4 File Offset: 0x000AF9B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604087, XrefRangeEnd = 604096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndDisconnect(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndDisconnect_Public_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x000B1810 File Offset: 0x000AFA10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604104, RefRangeEnd = 604106, XrefRangeStart = 604096, XrefRangeEnd = 604104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Disconnect_internal(SafeSocketHandle safeHandle, bool reuse, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reuse;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Disconnect_internal_Private_Static_Void_SafeSocketHandle_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x000B1884 File Offset: 0x000AFA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604106, XrefRangeEnd = 604107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Disconnect_icall(IntPtr sock, bool reuse, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reuse;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Disconnect_icall_Private_Static_Void_IntPtr_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x000B18F0 File Offset: 0x000AFAF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 604114, RefRangeEnd = 604118, XrefRangeStart = 604107, XrefRangeEnd = 604114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Receive(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x000B19A4 File Offset: 0x000AFBA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604135, RefRangeEnd = 604136, XrefRangeStart = 604118, XrefRangeEnd = 604135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Receive(Memory<byte> buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_Private_Int32_Memory_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x000B1A58 File Offset: 0x000AFC58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604181, RefRangeEnd = 604183, XrefRangeStart = 604136, XrefRangeEnd = 604181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x000B1AE8 File Offset: 0x000AFCE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604183, XrefRangeEnd = 604191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Receive(Span<byte> buffer, SocketFlags socketFlags, out SocketError errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_Public_Int32_Span_1_Byte_SocketFlags_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x000B1B78 File Offset: 0x000AFD78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604191, XrefRangeEnd = 604195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Send(ReadOnlySpan<byte> buffer, SocketFlags socketFlags, out SocketError errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_Public_Int32_ReadOnlySpan_1_Byte_SocketFlags_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x000B1C0C File Offset: 0x000AFE0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604240, RefRangeEnd = 604241, XrefRangeStart = 604195, XrefRangeEnd = 604240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReceiveAsync(SocketAsyncEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReceiveAsync_Public_Boolean_SocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x000B1C74 File Offset: 0x000AFE74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604264, RefRangeEnd = 604265, XrefRangeStart = 604241, XrefRangeEnd = 604264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginReceive(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginReceive_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x000B1D60 File Offset: 0x000AFF60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604265, XrefRangeEnd = 604277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EndReceive(IAsyncResult asyncResult, out SocketError errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndReceive_Public_Int32_IAsyncResult_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x000B1DDC File Offset: 0x000AFFDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604285, RefRangeEnd = 604286, XrefRangeStart = 604277, XrefRangeEnd = 604285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Receive_internal(SafeSocketHandle safeHandle, Socket.ValueTypeNPrivateSealedInlebuInUnique* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufarray);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_internal_Private_Static_Int32_SafeSocketHandle_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x000B1E9C File Offset: 0x000B009C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604286, XrefRangeEnd = 604287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Receive_array_icall(IntPtr sock, Socket.ValueTypeNPrivateSealedInlebuInUnique* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufarray);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_array_icall_Private_Static_Int32_IntPtr_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x000B1F54 File Offset: 0x000B0154
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 604295, RefRangeEnd = 604298, XrefRangeStart = 604287, XrefRangeEnd = 604295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Receive_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x000B2014 File Offset: 0x000B0214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604298, XrefRangeEnd = 604299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Receive_icall(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Receive_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x000B20CC File Offset: 0x000B02CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604316, RefRangeEnd = 604317, XrefRangeStart = 604299, XrefRangeEnd = 604316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReceiveFrom(Memory<byte> buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, out SocketError errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(remoteEP);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReceiveFrom_Private_Int32_Memory_1_Byte_Int32_Int32_SocketFlags_byref_EndPoint_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			remoteEP = ((intPtr4 == 0) ? null : new EndPoint(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x000B21B8 File Offset: 0x000B03B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604317, XrefRangeEnd = 604322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EndReceiveFrom_internal(SocketAsyncResult sockares, SocketAsyncEventArgs ares)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sockares);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ares);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndReceiveFrom_internal_Private_Int32_SocketAsyncResult_SocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x000B2238 File Offset: 0x000B0438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604330, RefRangeEnd = 604331, XrefRangeStart = 604322, XrefRangeEnd = 604330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReceiveFrom_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(sockaddr);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReceiveFrom_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_SocketAddress_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			sockaddr = ((intPtr4 == 0) ? null : new SocketAddress(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x000B2330 File Offset: 0x000B0530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604331, XrefRangeEnd = 604332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReceiveFrom_icall(IntPtr sock, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(sockaddr);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ReceiveFrom_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_SocketAddress_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			sockaddr = ((intPtr4 == 0) ? null : new SocketAddress(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x000B2420 File Offset: 0x000B0620
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 604339, RefRangeEnd = 604343, XrefRangeStart = 604332, XrefRangeEnd = 604339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Send(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023A4 RID: 9124 RVA: 0x000B24D4 File Offset: 0x000B06D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604388, RefRangeEnd = 604390, XrefRangeStart = 604343, XrefRangeEnd = 604388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x000B2564 File Offset: 0x000B0764
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604451, RefRangeEnd = 604452, XrefRangeStart = 604390, XrefRangeEnd = 604451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SendAsync(SocketAsyncEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SendAsync_Public_Boolean_SocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x000B25CC File Offset: 0x000B07CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604486, RefRangeEnd = 604487, XrefRangeStart = 604452, XrefRangeEnd = 604486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginSend(Il2CppStructArray<byte> buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref socketFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginSend_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x000B26B8 File Offset: 0x000B08B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 604510, RefRangeEnd = 604513, XrefRangeStart = 604487, XrefRangeEnd = 604510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginSendCallback(SocketAsyncResult sockares, int sent_so_far)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sockares);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sent_so_far;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_BeginSendCallback_Private_Static_Void_SocketAsyncResult_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x000B2718 File Offset: 0x000B0918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604513, XrefRangeEnd = 604525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EndSend(IAsyncResult asyncResult, out SocketError errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndSend_Public_Int32_IAsyncResult_byref_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x000B2794 File Offset: 0x000B0994
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604533, RefRangeEnd = 604534, XrefRangeStart = 604525, XrefRangeEnd = 604533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Send_internal(SafeSocketHandle safeHandle, Socket.ValueTypeNPrivateSealedInlebuInUnique* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufarray);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_internal_Private_Static_Int32_SafeSocketHandle_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x000B2854 File Offset: 0x000B0A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604534, XrefRangeEnd = 604535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Send_array_icall(IntPtr sock, Socket.ValueTypeNPrivateSealedInlebuInUnique* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufarray);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_array_icall_Private_Static_Int32_IntPtr_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000B290C File Offset: 0x000B0B0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604543, RefRangeEnd = 604545, XrefRangeStart = 604535, XrefRangeEnd = 604543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Send_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000B29CC File Offset: 0x000B0BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604545, XrefRangeEnd = 604546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Send_icall(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blocking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Send_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000B2A84 File Offset: 0x000B0C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604546, XrefRangeEnd = 604554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EndSendTo(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_EndSendTo_Public_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x000B2AEC File Offset: 0x000B0CEC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 604566, RefRangeEnd = 604571, XrefRangeStart = 604554, XrefRangeEnd = 604566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref optionLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref optionName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_GetSocketOption_Public_Object_SocketOptionLevel_SocketOptionName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x000B2B68 File Offset: 0x000B0D68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604579, RefRangeEnd = 604580, XrefRangeStart = 604571, XrefRangeEnd = 604579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSocketOption_obj_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, out Object obj_val, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_GetSocketOption_obj_internal_Private_Static_Void_SafeSocketHandle_SocketOptionLevel_SocketOptionName_byref_Object_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			obj_val = ((intPtr4 == 0) ? null : new Object(intPtr4));
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x000B2C1C File Offset: 0x000B0E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604580, XrefRangeEnd = 604581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSocketOption_obj_icall(IntPtr socket, SocketOptionLevel level, SocketOptionName name, out Object obj_val, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_GetSocketOption_obj_icall_Private_Static_Void_IntPtr_SocketOptionLevel_SocketOptionName_byref_Object_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			obj_val = ((intPtr4 == 0) ? null : new Object(intPtr4));
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000B2CCC File Offset: 0x000B0ECC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 604587, RefRangeEnd = 604593, XrefRangeStart = 604581, XrefRangeEnd = 604587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref optionLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref optionName;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref optionValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SetSocketOption_Public_Void_SocketOptionLevel_SocketOptionName_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x000B2D48 File Offset: 0x000B0F48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604601, RefRangeEnd = 604603, XrefRangeStart = 604593, XrefRangeEnd = 604601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSocketOption_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, Object obj_val, Il2CppStructArray<byte> byte_val, int int_val, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj_val);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(byte_val);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref int_val;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SetSocketOption_internal_Private_Static_Void_SafeSocketHandle_SocketOptionLevel_SocketOptionName_Object_Il2CppStructArray_1_Byte_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023B3 RID: 9139 RVA: 0x000B2E10 File Offset: 0x000B1010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604603, XrefRangeEnd = 604604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSocketOption_icall(IntPtr socket, SocketOptionLevel level, SocketOptionName name, Object obj_val, Il2CppStructArray<byte> byte_val, int int_val, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj_val);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(byte_val);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref int_val;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SetSocketOption_icall_Private_Static_Void_IntPtr_SocketOptionLevel_SocketOptionName_Object_Il2CppStructArray_1_Byte_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x000B2ED4 File Offset: 0x000B10D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604604, XrefRangeEnd = 604608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IOControl(int ioControlCode, Il2CppStructArray<byte> optionInValue, Il2CppStructArray<byte> optionOutValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ioControlCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionInValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionOutValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_IOControl_Public_Int32_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x000B2F68 File Offset: 0x000B1168
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604616, RefRangeEnd = 604618, XrefRangeStart = 604608, XrefRangeEnd = 604616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IOControl_internal(SafeSocketHandle safeHandle, int ioctl_code, Il2CppStructArray<byte> input, Il2CppStructArray<byte> output, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ioctl_code;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(output);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_IOControl_internal_Private_Static_Int32_SafeSocketHandle_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x000B3018 File Offset: 0x000B1218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604618, XrefRangeEnd = 604619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IOControl_icall(IntPtr sock, int ioctl_code, Il2CppStructArray<byte> input, Il2CppStructArray<byte> output, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sock;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ioctl_code;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(output);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_IOControl_icall_Private_Static_Int32_IntPtr_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x000B30C4 File Offset: 0x000B12C4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 604623, RefRangeEnd = 604631, XrefRangeStart = 604619, XrefRangeEnd = 604623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x000B3108 File Offset: 0x000B1308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604631, XrefRangeEnd = 604635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close(int timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Close_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x000B315C File Offset: 0x000B135C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604635, XrefRangeEnd = 604636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Close_icall(IntPtr socket, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Close_icall_Internal_Static_Void_IntPtr_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x000B31B8 File Offset: 0x000B13B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604644, RefRangeEnd = 604645, XrefRangeStart = 604636, XrefRangeEnd = 604644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Shutdown_internal(SafeSocketHandle safeHandle, SocketShutdown how, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref how;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Shutdown_internal_Private_Static_Void_SafeSocketHandle_SocketShutdown_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000B322C File Offset: 0x000B142C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604645, XrefRangeEnd = 604646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Shutdown_icall(IntPtr socket, SocketShutdown how, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref socket;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref how;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Shutdown_icall_Internal_Static_Void_IntPtr_SocketShutdown_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000B3298 File Offset: 0x000B1498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604646, XrefRangeEnd = 604661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Socket.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000B32F8 File Offset: 0x000B14F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604661, XrefRangeEnd = 604675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Linger(IntPtr handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_Linger_Private_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x000B334C File Offset: 0x000B154C
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 604675, RefRangeEnd = 604715, XrefRangeStart = 604675, XrefRangeEnd = 604675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfDisposedAndClosed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ThrowIfDisposedAndClosed_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x000B3390 File Offset: 0x000B1590
		[CallerCount(0)]
		public unsafe void ThrowIfBufferNull(Il2CppStructArray<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ThrowIfBufferNull_Private_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000B33EC File Offset: 0x000B15EC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 604715, RefRangeEnd = 604719, XrefRangeStart = 604715, XrefRangeEnd = 604715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfBufferOutOfRange(Il2CppStructArray<byte> buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ThrowIfBufferOutOfRange_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000B346C File Offset: 0x000B166C
		[CallerCount(0)]
		public unsafe void ThrowIfUdp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ThrowIfUdp_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000B34B0 File Offset: 0x000B16B0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 604722, RefRangeEnd = 604734, XrefRangeStart = 604719, XrefRangeEnd = 604722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketAsyncResult ValidateEndIAsyncResult(IAsyncResult ares, string methodName, string argName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(argName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_ValidateEndIAsyncResult_Private_SocketAsyncResult_IAsyncResult_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SocketAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000B3550 File Offset: 0x000B1750
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 604749, RefRangeEnd = 604754, XrefRangeStart = 604734, XrefRangeEnd = 604749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueIOSelectorJob(SemaphoreSlim sem, IntPtr handle, IOSelectorJob job)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(job);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_QueueIOSelectorJob_Private_Void_SemaphoreSlim_IntPtr_IOSelectorJob_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000B35D4 File Offset: 0x000B17D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604776, RefRangeEnd = 604778, XrefRangeStart = 604754, XrefRangeEnd = 604776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSocketAsyncEventArgs(SocketAsyncEventArgs e, AsyncCallback callback, Object state, SocketOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_InitSocketAsyncEventArgs_Private_Void_SocketAsyncEventArgs_AsyncCallback_Object_SocketOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x000B3670 File Offset: 0x000B1870
		[CallerCount(0)]
		public unsafe SocketAsyncOperation SocketOperationToSocketAsyncOperation(SocketOperation op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_SocketOperationToSocketAsyncOperation_Private_SocketAsyncOperation_SocketOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x000B36D4 File Offset: 0x000B18D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604778, XrefRangeEnd = 604784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPEndPoint RemapIPEndPoint(IPEndPoint input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_RemapIPEndPoint_Private_IPEndPoint_IPEndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPEndPoint>(intPtr3) : null;
			}
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x000B3744 File Offset: 0x000B1944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604784, XrefRangeEnd = 604785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void cancel_blocking_socket_operation(Thread thread)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_cancel_blocking_socket_operation_Internal_Static_Void_Thread_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060023C8 RID: 9160 RVA: 0x000B3790 File Offset: 0x000B1990
		public unsafe static int FamilyHint
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 604803, RefRangeEnd = 604807, XrefRangeStart = 604785, XrefRangeEnd = 604803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_get_FamilyHint_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000B37D4 File Offset: 0x000B19D4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 604808, RefRangeEnd = 604815, XrefRangeStart = 604807, XrefRangeEnd = 604808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsProtocolSupported_internal(NetworkInterfaceComponent networkInterface)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref networkInterface;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_IsProtocolSupported_internal_Private_Static_Boolean_NetworkInterfaceComponent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000B3828 File Offset: 0x000B1A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604815, XrefRangeEnd = 604819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsProtocolSupported(NetworkInterfaceComponent networkInterface)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref networkInterface;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.NativeMethodInfoPtr_IsProtocolSupported_Private_Static_Boolean_NetworkInterfaceComponent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000B387C File Offset: 0x000B1A7C
		// Note: this type is marked as 'beforefieldinit'.
		static Socket()
		{
			Il2CppClassPointerStore<Socket>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Sockets", "Socket");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket>.NativeClassPtr);
			Socket.NativeFieldInfoPtr_AcceptCompletedHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "AcceptCompletedHandler");
			Socket.NativeFieldInfoPtr_ReceiveCompletedHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "ReceiveCompletedHandler");
			Socket.NativeFieldInfoPtr_SendCompletedHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "SendCompletedHandler");
			Socket.NativeFieldInfoPtr_s_rentedSocketSentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_rentedSocketSentinel");
			Socket.NativeFieldInfoPtr_s_rentedInt32Sentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_rentedInt32Sentinel");
			Socket.NativeFieldInfoPtr_s_zeroTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_zeroTask");
			Socket.NativeFieldInfoPtr__cachedTaskEventArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "_cachedTaskEventArgs");
			Socket.NativeFieldInfoPtr_s_InternalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_InternalSyncObject");
			Socket.NativeFieldInfoPtr_s_SupportsIPv4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_SupportsIPv4");
			Socket.NativeFieldInfoPtr_s_SupportsIPv6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_SupportsIPv6");
			Socket.NativeFieldInfoPtr_s_OSSupportsIPv6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_OSSupportsIPv6");
			Socket.NativeFieldInfoPtr_s_Initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_Initialized");
			Socket.NativeFieldInfoPtr_s_LoggingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "s_LoggingEnabled");
			Socket.NativeFieldInfoPtr_is_closed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "is_closed");
			Socket.NativeFieldInfoPtr_is_listening = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "is_listening");
			Socket.NativeFieldInfoPtr_linger_timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "linger_timeout");
			Socket.NativeFieldInfoPtr_addressFamily = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "addressFamily");
			Socket.NativeFieldInfoPtr_socketType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "socketType");
			Socket.NativeFieldInfoPtr_protocolType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "protocolType");
			Socket.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "m_Handle");
			Socket.NativeFieldInfoPtr_seed_endpoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "seed_endpoint");
			Socket.NativeFieldInfoPtr_ReadSem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "ReadSem");
			Socket.NativeFieldInfoPtr_WriteSem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "WriteSem");
			Socket.NativeFieldInfoPtr_is_blocking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "is_blocking");
			Socket.NativeFieldInfoPtr_is_bound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "is_bound");
			Socket.NativeFieldInfoPtr_is_connected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "is_connected");
			Socket.NativeFieldInfoPtr_m_IntCleanedUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "m_IntCleanedUp");
			Socket.NativeFieldInfoPtr_connect_in_progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "connect_in_progress");
			Socket.NativeFieldInfoPtr_AcceptAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "AcceptAsyncCallback");
			Socket.NativeFieldInfoPtr_BeginAcceptCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginAcceptCallback");
			Socket.NativeFieldInfoPtr_BeginAcceptReceiveCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginAcceptReceiveCallback");
			Socket.NativeFieldInfoPtr_ConnectAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "ConnectAsyncCallback");
			Socket.NativeFieldInfoPtr_BeginConnectCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginConnectCallback");
			Socket.NativeFieldInfoPtr_DisconnectAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "DisconnectAsyncCallback");
			Socket.NativeFieldInfoPtr_BeginDisconnectCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginDisconnectCallback");
			Socket.NativeFieldInfoPtr_ReceiveAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "ReceiveAsyncCallback");
			Socket.NativeFieldInfoPtr_BeginReceiveCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginReceiveCallback");
			Socket.NativeFieldInfoPtr_BeginReceiveGenericCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginReceiveGenericCallback");
			Socket.NativeFieldInfoPtr_ReceiveFromAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "ReceiveFromAsyncCallback");
			Socket.NativeFieldInfoPtr_BeginReceiveFromCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginReceiveFromCallback");
			Socket.NativeFieldInfoPtr_SendAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "SendAsyncCallback");
			Socket.NativeFieldInfoPtr_BeginSendGenericCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "BeginSendGenericCallback");
			Socket.NativeFieldInfoPtr_SendToAsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket>.NativeClassPtr, "SendToAsyncCallback");
			Socket.NativeMethodInfoPtr_ReceiveAsync_Internal_ValueTask_1_Int32_Memory_1_Byte_SocketFlags_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667467);
			Socket.NativeMethodInfoPtr_ReceiveAsyncApm_Private_Task_1_Int32_Memory_1_Byte_SocketFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667468);
			Socket.NativeMethodInfoPtr_SendAsyncForNetworkStream_Internal_ValueTask_ReadOnlyMemory_1_Byte_SocketFlags_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667469);
			Socket.NativeMethodInfoPtr_SendAsyncApm_Private_Task_1_Int32_ReadOnlyMemory_1_Byte_SocketFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667470);
			Socket.NativeMethodInfoPtr_CompleteAccept_Private_Static_Void_Socket_TaskSocketAsyncEventArgs_1_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667471);
			Socket.NativeMethodInfoPtr_CompleteSendReceive_Private_Static_Void_Socket_Int32TaskSocketAsyncEventArgs_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667472);
			Socket.NativeMethodInfoPtr_GetException_Private_Static_Exception_SocketError_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667473);
			Socket.NativeMethodInfoPtr_ReturnSocketAsyncEventArgs_Private_Void_Int32TaskSocketAsyncEventArgs_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667474);
			Socket.NativeMethodInfoPtr_ReturnSocketAsyncEventArgs_Private_Void_TaskSocketAsyncEventArgs_1_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667475);
			Socket.NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_SocketType_ProtocolType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667476);
			Socket.NativeMethodInfoPtr_get_OSSupportsIPv4_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667477);
			Socket.NativeMethodInfoPtr_get_OSSupportsIPv6_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667478);
			Socket.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667479);
			Socket.NativeMethodInfoPtr_get_AddressFamily_Public_get_AddressFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667480);
			Socket.NativeMethodInfoPtr_get_SocketType_Public_get_SocketType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667481);
			Socket.NativeMethodInfoPtr_get_ProtocolType_Public_get_ProtocolType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667482);
			Socket.NativeMethodInfoPtr_set_DontFragment_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667483);
			Socket.NativeMethodInfoPtr_get_DualMode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667484);
			Socket.NativeMethodInfoPtr_set_DualMode_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667485);
			Socket.NativeMethodInfoPtr_get_IsDualMode_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667486);
			Socket.NativeMethodInfoPtr_CanTryAddressFamily_Internal_Boolean_AddressFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667487);
			Socket.NativeMethodInfoPtr_Send_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667488);
			Socket.NativeMethodInfoPtr_Send_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667489);
			Socket.NativeMethodInfoPtr_Receive_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667490);
			Socket.NativeMethodInfoPtr_Receive_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667491);
			Socket.NativeMethodInfoPtr_IOControl_Public_Int32_IOControlCode_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667492);
			Socket.NativeMethodInfoPtr_SetIPProtectionLevel_Public_Void_IPProtectionLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667493);
			Socket.NativeMethodInfoPtr_BeginSend_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667494);
			Socket.NativeMethodInfoPtr_EndSend_Public_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667495);
			Socket.NativeMethodInfoPtr_BeginReceive_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667496);
			Socket.NativeMethodInfoPtr_EndReceive_Public_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667497);
			Socket.NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667498);
			Socket.NativeMethodInfoPtr_get_CleanedUp_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667499);
			Socket.NativeMethodInfoPtr_InitializeSockets_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667500);
			Socket.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667501);
			Socket.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667502);
			Socket.NativeMethodInfoPtr_InternalShutdown_Internal_Void_SocketShutdown_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667503);
			Socket.NativeMethodInfoPtr_SetSocketOption_Internal_Void_SocketOptionLevel_SocketOptionName_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667504);
			Socket.NativeMethodInfoPtr__ctor_Internal_Void_AddressFamily_SocketType_ProtocolType_SafeSocketHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667505);
			Socket.NativeMethodInfoPtr_SocketDefaults_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667506);
			Socket.NativeMethodInfoPtr_Socket_icall_Private_Static_IntPtr_AddressFamily_SocketType_ProtocolType_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667507);
			Socket.NativeMethodInfoPtr_get_LocalEndPoint_Public_get_EndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667508);
			Socket.NativeMethodInfoPtr_LocalEndPoint_internal_Private_Static_SocketAddress_SafeSocketHandle_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667509);
			Socket.NativeMethodInfoPtr_LocalEndPoint_icall_Private_Static_SocketAddress_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667510);
			Socket.NativeMethodInfoPtr_get_Blocking_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667511);
			Socket.NativeMethodInfoPtr_set_Blocking_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667512);
			Socket.NativeMethodInfoPtr_Blocking_internal_Private_Static_Void_SafeSocketHandle_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667513);
			Socket.NativeMethodInfoPtr_Blocking_icall_Internal_Static_Void_IntPtr_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667514);
			Socket.NativeMethodInfoPtr_get_Connected_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667515);
			Socket.NativeMethodInfoPtr_set_NoDelay_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667516);
			Socket.NativeMethodInfoPtr_get_RemoteEndPoint_Public_get_EndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667517);
			Socket.NativeMethodInfoPtr_RemoteEndPoint_internal_Private_Static_SocketAddress_SafeSocketHandle_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667518);
			Socket.NativeMethodInfoPtr_RemoteEndPoint_icall_Private_Static_SocketAddress_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667519);
			Socket.NativeMethodInfoPtr_Poll_Public_Boolean_Int32_SelectMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667520);
			Socket.NativeMethodInfoPtr_Poll_internal_Private_Static_Boolean_SafeSocketHandle_SelectMode_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667521);
			Socket.NativeMethodInfoPtr_Poll_icall_Private_Static_Boolean_IntPtr_SelectMode_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667522);
			Socket.NativeMethodInfoPtr_Accept_Public_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667523);
			Socket.NativeMethodInfoPtr_Accept_Internal_Void_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667524);
			Socket.NativeMethodInfoPtr_BeginAccept_Public_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667525);
			Socket.NativeMethodInfoPtr_EndAccept_Public_Socket_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667526);
			Socket.NativeMethodInfoPtr_EndAccept_Public_Socket_byref_Il2CppStructArray_1_Byte_byref_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667527);
			Socket.NativeMethodInfoPtr_Accept_internal_Private_Static_SafeSocketHandle_SafeSocketHandle_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667528);
			Socket.NativeMethodInfoPtr_Accept_icall_Private_Static_IntPtr_IntPtr_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667529);
			Socket.NativeMethodInfoPtr_Bind_Public_Void_EndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667530);
			Socket.NativeMethodInfoPtr_Bind_internal_Private_Static_Void_SafeSocketHandle_SocketAddress_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667531);
			Socket.NativeMethodInfoPtr_Bind_icall_Private_Static_Void_IntPtr_SocketAddress_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667532);
			Socket.NativeMethodInfoPtr_Listen_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667533);
			Socket.NativeMethodInfoPtr_Listen_internal_Private_Static_Void_SafeSocketHandle_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667534);
			Socket.NativeMethodInfoPtr_Listen_icall_Private_Static_Void_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667535);
			Socket.NativeMethodInfoPtr_Connect_Public_Void_IPAddress_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667536);
			Socket.NativeMethodInfoPtr_Connect_Public_Void_EndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667537);
			Socket.NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_String_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667538);
			Socket.NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_EndPoint_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667539);
			Socket.NativeMethodInfoPtr_BeginMConnect_Private_Static_Boolean_SocketAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667540);
			Socket.NativeMethodInfoPtr_BeginSConnect_Private_Static_Boolean_SocketAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667541);
			Socket.NativeMethodInfoPtr_EndConnect_Public_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667542);
			Socket.NativeMethodInfoPtr_Connect_internal_Private_Static_Void_SafeSocketHandle_SocketAddress_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667543);
			Socket.NativeMethodInfoPtr_Connect_icall_Private_Static_Void_IntPtr_SocketAddress_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667544);
			Socket.NativeMethodInfoPtr_Disconnect_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667545);
			Socket.NativeMethodInfoPtr_EndDisconnect_Public_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667546);
			Socket.NativeMethodInfoPtr_Disconnect_internal_Private_Static_Void_SafeSocketHandle_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667547);
			Socket.NativeMethodInfoPtr_Disconnect_icall_Private_Static_Void_IntPtr_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667548);
			Socket.NativeMethodInfoPtr_Receive_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667549);
			Socket.NativeMethodInfoPtr_Receive_Private_Int32_Memory_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667550);
			Socket.NativeMethodInfoPtr_Receive_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667551);
			Socket.NativeMethodInfoPtr_Receive_Public_Int32_Span_1_Byte_SocketFlags_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667552);
			Socket.NativeMethodInfoPtr_Send_Public_Int32_ReadOnlySpan_1_Byte_SocketFlags_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667553);
			Socket.NativeMethodInfoPtr_ReceiveAsync_Public_Boolean_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667554);
			Socket.NativeMethodInfoPtr_BeginReceive_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667555);
			Socket.NativeMethodInfoPtr_EndReceive_Public_Int32_IAsyncResult_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667556);
			Socket.NativeMethodInfoPtr_Receive_internal_Private_Static_Int32_SafeSocketHandle_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667557);
			Socket.NativeMethodInfoPtr_Receive_array_icall_Private_Static_Int32_IntPtr_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667558);
			Socket.NativeMethodInfoPtr_Receive_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667559);
			Socket.NativeMethodInfoPtr_Receive_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667560);
			Socket.NativeMethodInfoPtr_ReceiveFrom_Private_Int32_Memory_1_Byte_Int32_Int32_SocketFlags_byref_EndPoint_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667561);
			Socket.NativeMethodInfoPtr_EndReceiveFrom_internal_Private_Int32_SocketAsyncResult_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667562);
			Socket.NativeMethodInfoPtr_ReceiveFrom_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_SocketAddress_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667563);
			Socket.NativeMethodInfoPtr_ReceiveFrom_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_SocketAddress_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667564);
			Socket.NativeMethodInfoPtr_Send_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667565);
			Socket.NativeMethodInfoPtr_Send_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667566);
			Socket.NativeMethodInfoPtr_SendAsync_Public_Boolean_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667567);
			Socket.NativeMethodInfoPtr_BeginSend_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667568);
			Socket.NativeMethodInfoPtr_BeginSendCallback_Private_Static_Void_SocketAsyncResult_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667569);
			Socket.NativeMethodInfoPtr_EndSend_Public_Int32_IAsyncResult_byref_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667570);
			Socket.NativeMethodInfoPtr_Send_internal_Private_Static_Int32_SafeSocketHandle_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667571);
			Socket.NativeMethodInfoPtr_Send_array_icall_Private_Static_Int32_IntPtr_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667572);
			Socket.NativeMethodInfoPtr_Send_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667573);
			Socket.NativeMethodInfoPtr_Send_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667574);
			Socket.NativeMethodInfoPtr_EndSendTo_Public_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667575);
			Socket.NativeMethodInfoPtr_GetSocketOption_Public_Object_SocketOptionLevel_SocketOptionName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667576);
			Socket.NativeMethodInfoPtr_GetSocketOption_obj_internal_Private_Static_Void_SafeSocketHandle_SocketOptionLevel_SocketOptionName_byref_Object_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667577);
			Socket.NativeMethodInfoPtr_GetSocketOption_obj_icall_Private_Static_Void_IntPtr_SocketOptionLevel_SocketOptionName_byref_Object_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667578);
			Socket.NativeMethodInfoPtr_SetSocketOption_Public_Void_SocketOptionLevel_SocketOptionName_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667579);
			Socket.NativeMethodInfoPtr_SetSocketOption_internal_Private_Static_Void_SafeSocketHandle_SocketOptionLevel_SocketOptionName_Object_Il2CppStructArray_1_Byte_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667580);
			Socket.NativeMethodInfoPtr_SetSocketOption_icall_Private_Static_Void_IntPtr_SocketOptionLevel_SocketOptionName_Object_Il2CppStructArray_1_Byte_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667581);
			Socket.NativeMethodInfoPtr_IOControl_Public_Int32_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667582);
			Socket.NativeMethodInfoPtr_IOControl_internal_Private_Static_Int32_SafeSocketHandle_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667583);
			Socket.NativeMethodInfoPtr_IOControl_icall_Private_Static_Int32_IntPtr_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667584);
			Socket.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667585);
			Socket.NativeMethodInfoPtr_Close_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667586);
			Socket.NativeMethodInfoPtr_Close_icall_Internal_Static_Void_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667587);
			Socket.NativeMethodInfoPtr_Shutdown_internal_Private_Static_Void_SafeSocketHandle_SocketShutdown_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667588);
			Socket.NativeMethodInfoPtr_Shutdown_icall_Internal_Static_Void_IntPtr_SocketShutdown_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667589);
			Socket.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667590);
			Socket.NativeMethodInfoPtr_Linger_Private_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667591);
			Socket.NativeMethodInfoPtr_ThrowIfDisposedAndClosed_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667592);
			Socket.NativeMethodInfoPtr_ThrowIfBufferNull_Private_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667593);
			Socket.NativeMethodInfoPtr_ThrowIfBufferOutOfRange_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667594);
			Socket.NativeMethodInfoPtr_ThrowIfUdp_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667595);
			Socket.NativeMethodInfoPtr_ValidateEndIAsyncResult_Private_SocketAsyncResult_IAsyncResult_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667596);
			Socket.NativeMethodInfoPtr_QueueIOSelectorJob_Private_Void_SemaphoreSlim_IntPtr_IOSelectorJob_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667597);
			Socket.NativeMethodInfoPtr_InitSocketAsyncEventArgs_Private_Void_SocketAsyncEventArgs_AsyncCallback_Object_SocketOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667598);
			Socket.NativeMethodInfoPtr_SocketOperationToSocketAsyncOperation_Private_SocketAsyncOperation_SocketOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667599);
			Socket.NativeMethodInfoPtr_RemapIPEndPoint_Private_IPEndPoint_IPEndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667600);
			Socket.NativeMethodInfoPtr_cancel_blocking_socket_operation_Internal_Static_Void_Thread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667601);
			Socket.NativeMethodInfoPtr_get_FamilyHint_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667602);
			Socket.NativeMethodInfoPtr_IsProtocolSupported_internal_Private_Static_Boolean_NetworkInterfaceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667603);
			Socket.NativeMethodInfoPtr_IsProtocolSupported_Private_Static_Boolean_NetworkInterfaceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket>.NativeClassPtr, 100667604);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x0000257C File Offset: 0x0000077C
		public Socket(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x060023CD RID: 9165 RVA: 0x000B46D0 File Offset: 0x000B28D0
		// (set) Token: 0x060023CE RID: 9166 RVA: 0x000B46FB File Offset: 0x000B28FB
		public unsafe static EventHandler<SocketAsyncEventArgs> AcceptCompletedHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_AcceptCompletedHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<SocketAsyncEventArgs>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_AcceptCompletedHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x060023CF RID: 9167 RVA: 0x000B4710 File Offset: 0x000B2910
		// (set) Token: 0x060023D0 RID: 9168 RVA: 0x000B473B File Offset: 0x000B293B
		public unsafe static EventHandler<SocketAsyncEventArgs> ReceiveCompletedHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_ReceiveCompletedHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<SocketAsyncEventArgs>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_ReceiveCompletedHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x060023D1 RID: 9169 RVA: 0x000B4750 File Offset: 0x000B2950
		// (set) Token: 0x060023D2 RID: 9170 RVA: 0x000B477B File Offset: 0x000B297B
		public unsafe static EventHandler<SocketAsyncEventArgs> SendCompletedHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_SendCompletedHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<SocketAsyncEventArgs>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_SendCompletedHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x060023D3 RID: 9171 RVA: 0x000B4790 File Offset: 0x000B2990
		// (set) Token: 0x060023D4 RID: 9172 RVA: 0x000B47BB File Offset: 0x000B29BB
		public unsafe static Socket.TaskSocketAsyncEventArgs<Socket> s_rentedSocketSentinel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_rentedSocketSentinel, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.TaskSocketAsyncEventArgs<Socket>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_rentedSocketSentinel, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x060023D5 RID: 9173 RVA: 0x000B47D0 File Offset: 0x000B29D0
		// (set) Token: 0x060023D6 RID: 9174 RVA: 0x000B47FB File Offset: 0x000B29FB
		public unsafe static Socket.Int32TaskSocketAsyncEventArgs s_rentedInt32Sentinel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_rentedInt32Sentinel, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.Int32TaskSocketAsyncEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_rentedInt32Sentinel, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x000B4810 File Offset: 0x000B2A10
		// (set) Token: 0x060023D8 RID: 9176 RVA: 0x000B483B File Offset: 0x000B2A3B
		public unsafe static Task<int> s_zeroTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_zeroTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_zeroTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x060023D9 RID: 9177 RVA: 0x000B4850 File Offset: 0x000B2A50
		// (set) Token: 0x060023DA RID: 9178 RVA: 0x000B4884 File Offset: 0x000B2A84
		public unsafe Socket.CachedEventArgs _cachedTaskEventArgs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr__cachedTaskEventArgs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.CachedEventArgs>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr__cachedTaskEventArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x060023DB RID: 9179 RVA: 0x000B48AC File Offset: 0x000B2AAC
		// (set) Token: 0x060023DC RID: 9180 RVA: 0x000B48D7 File Offset: 0x000B2AD7
		public unsafe static Object s_InternalSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_InternalSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_InternalSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x000B48EC File Offset: 0x000B2AEC
		// (set) Token: 0x060023DE RID: 9182 RVA: 0x000B490A File Offset: 0x000B2B0A
		public unsafe static bool s_SupportsIPv4
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_SupportsIPv4, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_SupportsIPv4, (void*)(&value));
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x000B491C File Offset: 0x000B2B1C
		// (set) Token: 0x060023E0 RID: 9184 RVA: 0x000B493A File Offset: 0x000B2B3A
		public unsafe static bool s_SupportsIPv6
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_SupportsIPv6, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_SupportsIPv6, (void*)(&value));
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x060023E1 RID: 9185 RVA: 0x000B494C File Offset: 0x000B2B4C
		// (set) Token: 0x060023E2 RID: 9186 RVA: 0x000B496A File Offset: 0x000B2B6A
		public unsafe static bool s_OSSupportsIPv6
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_OSSupportsIPv6, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_OSSupportsIPv6, (void*)(&value));
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x000B497C File Offset: 0x000B2B7C
		// (set) Token: 0x060023E4 RID: 9188 RVA: 0x000B499A File Offset: 0x000B2B9A
		public unsafe static bool s_Initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_Initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_Initialized, (void*)(&value));
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x060023E5 RID: 9189 RVA: 0x000B49AC File Offset: 0x000B2BAC
		// (set) Token: 0x060023E6 RID: 9190 RVA: 0x000B49CA File Offset: 0x000B2BCA
		public unsafe static bool s_LoggingEnabled
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_s_LoggingEnabled, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_s_LoggingEnabled, (void*)(&value));
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x060023E7 RID: 9191 RVA: 0x000B49DC File Offset: 0x000B2BDC
		// (set) Token: 0x060023E8 RID: 9192 RVA: 0x000B4A04 File Offset: 0x000B2C04
		public unsafe bool is_closed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_closed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_closed)) = value;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x060023E9 RID: 9193 RVA: 0x000B4A28 File Offset: 0x000B2C28
		// (set) Token: 0x060023EA RID: 9194 RVA: 0x000B4A50 File Offset: 0x000B2C50
		public unsafe bool is_listening
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_listening);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_listening)) = value;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x000B4A74 File Offset: 0x000B2C74
		// (set) Token: 0x060023EC RID: 9196 RVA: 0x000B4A9C File Offset: 0x000B2C9C
		public unsafe int linger_timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_linger_timeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_linger_timeout)) = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x000B4AC0 File Offset: 0x000B2CC0
		// (set) Token: 0x060023EE RID: 9198 RVA: 0x000B4AE8 File Offset: 0x000B2CE8
		public unsafe AddressFamily addressFamily
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_addressFamily);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_addressFamily)) = value;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x060023EF RID: 9199 RVA: 0x000B4B0C File Offset: 0x000B2D0C
		// (set) Token: 0x060023F0 RID: 9200 RVA: 0x000B4B34 File Offset: 0x000B2D34
		public unsafe SocketType socketType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_socketType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_socketType)) = value;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060023F1 RID: 9201 RVA: 0x000B4B58 File Offset: 0x000B2D58
		// (set) Token: 0x060023F2 RID: 9202 RVA: 0x000B4B80 File Offset: 0x000B2D80
		public unsafe ProtocolType protocolType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_protocolType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_protocolType)) = value;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x000B4BA4 File Offset: 0x000B2DA4
		// (set) Token: 0x060023F4 RID: 9204 RVA: 0x000B4BD8 File Offset: 0x000B2DD8
		public unsafe SafeSocketHandle m_Handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_m_Handle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeSocketHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_m_Handle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x000B4C00 File Offset: 0x000B2E00
		// (set) Token: 0x060023F6 RID: 9206 RVA: 0x000B4C34 File Offset: 0x000B2E34
		public unsafe EndPoint seed_endpoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_seed_endpoint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndPoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_seed_endpoint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x000B4C5C File Offset: 0x000B2E5C
		// (set) Token: 0x060023F8 RID: 9208 RVA: 0x000B4C90 File Offset: 0x000B2E90
		public unsafe SemaphoreSlim ReadSem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_ReadSem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_ReadSem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x000B4CB8 File Offset: 0x000B2EB8
		// (set) Token: 0x060023FA RID: 9210 RVA: 0x000B4CEC File Offset: 0x000B2EEC
		public unsafe SemaphoreSlim WriteSem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_WriteSem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_WriteSem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060023FB RID: 9211 RVA: 0x000B4D14 File Offset: 0x000B2F14
		// (set) Token: 0x060023FC RID: 9212 RVA: 0x000B4D3C File Offset: 0x000B2F3C
		public unsafe bool is_blocking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_blocking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_blocking)) = value;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x000B4D60 File Offset: 0x000B2F60
		// (set) Token: 0x060023FE RID: 9214 RVA: 0x000B4D88 File Offset: 0x000B2F88
		public unsafe bool is_bound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_bound);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_bound)) = value;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x000B4DAC File Offset: 0x000B2FAC
		// (set) Token: 0x06002400 RID: 9216 RVA: 0x000B4DD4 File Offset: 0x000B2FD4
		public unsafe bool is_connected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_connected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_is_connected)) = value;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x000B4DF8 File Offset: 0x000B2FF8
		// (set) Token: 0x06002402 RID: 9218 RVA: 0x000B4E20 File Offset: 0x000B3020
		public unsafe int m_IntCleanedUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_m_IntCleanedUp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_m_IntCleanedUp)) = value;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002403 RID: 9219 RVA: 0x000B4E44 File Offset: 0x000B3044
		// (set) Token: 0x06002404 RID: 9220 RVA: 0x000B4E6C File Offset: 0x000B306C
		public unsafe bool connect_in_progress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_connect_in_progress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.NativeFieldInfoPtr_connect_in_progress)) = value;
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002405 RID: 9221 RVA: 0x000B4E90 File Offset: 0x000B3090
		// (set) Token: 0x06002406 RID: 9222 RVA: 0x000B4EBB File Offset: 0x000B30BB
		public unsafe static AsyncCallback AcceptAsyncCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_AcceptAsyncCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_AcceptAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x000B4ED0 File Offset: 0x000B30D0
		// (set) Token: 0x06002408 RID: 9224 RVA: 0x000B4EFB File Offset: 0x000B30FB
		public unsafe static IOAsyncCallback BeginAcceptCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginAcceptCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginAcceptCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x000B4F10 File Offset: 0x000B3110
		// (set) Token: 0x0600240A RID: 9226 RVA: 0x000B4F3B File Offset: 0x000B313B
		public unsafe static IOAsyncCallback BeginAcceptReceiveCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginAcceptReceiveCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginAcceptReceiveCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x0600240B RID: 9227 RVA: 0x000B4F50 File Offset: 0x000B3150
		// (set) Token: 0x0600240C RID: 9228 RVA: 0x000B4F7B File Offset: 0x000B317B
		public unsafe static AsyncCallback ConnectAsyncCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_ConnectAsyncCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_ConnectAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x000B4F90 File Offset: 0x000B3190
		// (set) Token: 0x0600240E RID: 9230 RVA: 0x000B4FBB File Offset: 0x000B31BB
		public unsafe static IOAsyncCallback BeginConnectCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginConnectCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginConnectCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x000B4FD0 File Offset: 0x000B31D0
		// (set) Token: 0x06002410 RID: 9232 RVA: 0x000B4FFB File Offset: 0x000B31FB
		public unsafe static AsyncCallback DisconnectAsyncCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_DisconnectAsyncCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_DisconnectAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002411 RID: 9233 RVA: 0x000B5010 File Offset: 0x000B3210
		// (set) Token: 0x06002412 RID: 9234 RVA: 0x000B503B File Offset: 0x000B323B
		public unsafe static IOAsyncCallback BeginDisconnectCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginDisconnectCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginDisconnectCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x000B5050 File Offset: 0x000B3250
		// (set) Token: 0x06002414 RID: 9236 RVA: 0x000B507B File Offset: 0x000B327B
		public unsafe static AsyncCallback ReceiveAsyncCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_ReceiveAsyncCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_ReceiveAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x000B5090 File Offset: 0x000B3290
		// (set) Token: 0x06002416 RID: 9238 RVA: 0x000B50BB File Offset: 0x000B32BB
		public unsafe static IOAsyncCallback BeginReceiveCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginReceiveCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginReceiveCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x000B50D0 File Offset: 0x000B32D0
		// (set) Token: 0x06002418 RID: 9240 RVA: 0x000B50FB File Offset: 0x000B32FB
		public unsafe static IOAsyncCallback BeginReceiveGenericCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginReceiveGenericCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginReceiveGenericCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x000B5110 File Offset: 0x000B3310
		// (set) Token: 0x0600241A RID: 9242 RVA: 0x000B513B File Offset: 0x000B333B
		public unsafe static AsyncCallback ReceiveFromAsyncCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_ReceiveFromAsyncCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_ReceiveFromAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x000B5150 File Offset: 0x000B3350
		// (set) Token: 0x0600241C RID: 9244 RVA: 0x000B517B File Offset: 0x000B337B
		public unsafe static IOAsyncCallback BeginReceiveFromCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginReceiveFromCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginReceiveFromCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x000B5190 File Offset: 0x000B3390
		// (set) Token: 0x0600241E RID: 9246 RVA: 0x000B51BB File Offset: 0x000B33BB
		public unsafe static AsyncCallback SendAsyncCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_SendAsyncCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_SendAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x000B51D0 File Offset: 0x000B33D0
		// (set) Token: 0x06002420 RID: 9248 RVA: 0x000B51FB File Offset: 0x000B33FB
		public unsafe static IOAsyncCallback BeginSendGenericCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_BeginSendGenericCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_BeginSendGenericCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x000B5210 File Offset: 0x000B3410
		// (set) Token: 0x06002422 RID: 9250 RVA: 0x000B523B File Offset: 0x000B343B
		public unsafe static AsyncCallback SendToAsyncCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Socket.NativeFieldInfoPtr_SendToAsyncCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Socket.NativeFieldInfoPtr_SendToAsyncCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B74 RID: 7028
		private static readonly IntPtr NativeFieldInfoPtr_AcceptCompletedHandler;

		// Token: 0x04001B75 RID: 7029
		private static readonly IntPtr NativeFieldInfoPtr_ReceiveCompletedHandler;

		// Token: 0x04001B76 RID: 7030
		private static readonly IntPtr NativeFieldInfoPtr_SendCompletedHandler;

		// Token: 0x04001B77 RID: 7031
		private static readonly IntPtr NativeFieldInfoPtr_s_rentedSocketSentinel;

		// Token: 0x04001B78 RID: 7032
		private static readonly IntPtr NativeFieldInfoPtr_s_rentedInt32Sentinel;

		// Token: 0x04001B79 RID: 7033
		private static readonly IntPtr NativeFieldInfoPtr_s_zeroTask;

		// Token: 0x04001B7A RID: 7034
		private static readonly IntPtr NativeFieldInfoPtr__cachedTaskEventArgs;

		// Token: 0x04001B7B RID: 7035
		private static readonly IntPtr NativeFieldInfoPtr_s_InternalSyncObject;

		// Token: 0x04001B7C RID: 7036
		private static readonly IntPtr NativeFieldInfoPtr_s_SupportsIPv4;

		// Token: 0x04001B7D RID: 7037
		private static readonly IntPtr NativeFieldInfoPtr_s_SupportsIPv6;

		// Token: 0x04001B7E RID: 7038
		private static readonly IntPtr NativeFieldInfoPtr_s_OSSupportsIPv6;

		// Token: 0x04001B7F RID: 7039
		private static readonly IntPtr NativeFieldInfoPtr_s_Initialized;

		// Token: 0x04001B80 RID: 7040
		private static readonly IntPtr NativeFieldInfoPtr_s_LoggingEnabled;

		// Token: 0x04001B81 RID: 7041
		private static readonly IntPtr NativeFieldInfoPtr_is_closed;

		// Token: 0x04001B82 RID: 7042
		private static readonly IntPtr NativeFieldInfoPtr_is_listening;

		// Token: 0x04001B83 RID: 7043
		private static readonly IntPtr NativeFieldInfoPtr_linger_timeout;

		// Token: 0x04001B84 RID: 7044
		private static readonly IntPtr NativeFieldInfoPtr_addressFamily;

		// Token: 0x04001B85 RID: 7045
		private static readonly IntPtr NativeFieldInfoPtr_socketType;

		// Token: 0x04001B86 RID: 7046
		private static readonly IntPtr NativeFieldInfoPtr_protocolType;

		// Token: 0x04001B87 RID: 7047
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04001B88 RID: 7048
		private static readonly IntPtr NativeFieldInfoPtr_seed_endpoint;

		// Token: 0x04001B89 RID: 7049
		private static readonly IntPtr NativeFieldInfoPtr_ReadSem;

		// Token: 0x04001B8A RID: 7050
		private static readonly IntPtr NativeFieldInfoPtr_WriteSem;

		// Token: 0x04001B8B RID: 7051
		private static readonly IntPtr NativeFieldInfoPtr_is_blocking;

		// Token: 0x04001B8C RID: 7052
		private static readonly IntPtr NativeFieldInfoPtr_is_bound;

		// Token: 0x04001B8D RID: 7053
		private static readonly IntPtr NativeFieldInfoPtr_is_connected;

		// Token: 0x04001B8E RID: 7054
		private static readonly IntPtr NativeFieldInfoPtr_m_IntCleanedUp;

		// Token: 0x04001B8F RID: 7055
		private static readonly IntPtr NativeFieldInfoPtr_connect_in_progress;

		// Token: 0x04001B90 RID: 7056
		private static readonly IntPtr NativeFieldInfoPtr_AcceptAsyncCallback;

		// Token: 0x04001B91 RID: 7057
		private static readonly IntPtr NativeFieldInfoPtr_BeginAcceptCallback;

		// Token: 0x04001B92 RID: 7058
		private static readonly IntPtr NativeFieldInfoPtr_BeginAcceptReceiveCallback;

		// Token: 0x04001B93 RID: 7059
		private static readonly IntPtr NativeFieldInfoPtr_ConnectAsyncCallback;

		// Token: 0x04001B94 RID: 7060
		private static readonly IntPtr NativeFieldInfoPtr_BeginConnectCallback;

		// Token: 0x04001B95 RID: 7061
		private static readonly IntPtr NativeFieldInfoPtr_DisconnectAsyncCallback;

		// Token: 0x04001B96 RID: 7062
		private static readonly IntPtr NativeFieldInfoPtr_BeginDisconnectCallback;

		// Token: 0x04001B97 RID: 7063
		private static readonly IntPtr NativeFieldInfoPtr_ReceiveAsyncCallback;

		// Token: 0x04001B98 RID: 7064
		private static readonly IntPtr NativeFieldInfoPtr_BeginReceiveCallback;

		// Token: 0x04001B99 RID: 7065
		private static readonly IntPtr NativeFieldInfoPtr_BeginReceiveGenericCallback;

		// Token: 0x04001B9A RID: 7066
		private static readonly IntPtr NativeFieldInfoPtr_ReceiveFromAsyncCallback;

		// Token: 0x04001B9B RID: 7067
		private static readonly IntPtr NativeFieldInfoPtr_BeginReceiveFromCallback;

		// Token: 0x04001B9C RID: 7068
		private static readonly IntPtr NativeFieldInfoPtr_SendAsyncCallback;

		// Token: 0x04001B9D RID: 7069
		private static readonly IntPtr NativeFieldInfoPtr_BeginSendGenericCallback;

		// Token: 0x04001B9E RID: 7070
		private static readonly IntPtr NativeFieldInfoPtr_SendToAsyncCallback;

		// Token: 0x04001B9F RID: 7071
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveAsync_Internal_ValueTask_1_Int32_Memory_1_Byte_SocketFlags_Boolean_CancellationToken_0;

		// Token: 0x04001BA0 RID: 7072
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveAsyncApm_Private_Task_1_Int32_Memory_1_Byte_SocketFlags_0;

		// Token: 0x04001BA1 RID: 7073
		private static readonly IntPtr NativeMethodInfoPtr_SendAsyncForNetworkStream_Internal_ValueTask_ReadOnlyMemory_1_Byte_SocketFlags_CancellationToken_0;

		// Token: 0x04001BA2 RID: 7074
		private static readonly IntPtr NativeMethodInfoPtr_SendAsyncApm_Private_Task_1_Int32_ReadOnlyMemory_1_Byte_SocketFlags_0;

		// Token: 0x04001BA3 RID: 7075
		private static readonly IntPtr NativeMethodInfoPtr_CompleteAccept_Private_Static_Void_Socket_TaskSocketAsyncEventArgs_1_Socket_0;

		// Token: 0x04001BA4 RID: 7076
		private static readonly IntPtr NativeMethodInfoPtr_CompleteSendReceive_Private_Static_Void_Socket_Int32TaskSocketAsyncEventArgs_Boolean_0;

		// Token: 0x04001BA5 RID: 7077
		private static readonly IntPtr NativeMethodInfoPtr_GetException_Private_Static_Exception_SocketError_Boolean_0;

		// Token: 0x04001BA6 RID: 7078
		private static readonly IntPtr NativeMethodInfoPtr_ReturnSocketAsyncEventArgs_Private_Void_Int32TaskSocketAsyncEventArgs_Boolean_0;

		// Token: 0x04001BA7 RID: 7079
		private static readonly IntPtr NativeMethodInfoPtr_ReturnSocketAsyncEventArgs_Private_Void_TaskSocketAsyncEventArgs_1_Socket_0;

		// Token: 0x04001BA8 RID: 7080
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_SocketType_ProtocolType_0;

		// Token: 0x04001BA9 RID: 7081
		private static readonly IntPtr NativeMethodInfoPtr_get_OSSupportsIPv4_Public_Static_get_Boolean_0;

		// Token: 0x04001BAA RID: 7082
		private static readonly IntPtr NativeMethodInfoPtr_get_OSSupportsIPv6_Public_Static_get_Boolean_0;

		// Token: 0x04001BAB RID: 7083
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0;

		// Token: 0x04001BAC RID: 7084
		private static readonly IntPtr NativeMethodInfoPtr_get_AddressFamily_Public_get_AddressFamily_0;

		// Token: 0x04001BAD RID: 7085
		private static readonly IntPtr NativeMethodInfoPtr_get_SocketType_Public_get_SocketType_0;

		// Token: 0x04001BAE RID: 7086
		private static readonly IntPtr NativeMethodInfoPtr_get_ProtocolType_Public_get_ProtocolType_0;

		// Token: 0x04001BAF RID: 7087
		private static readonly IntPtr NativeMethodInfoPtr_set_DontFragment_Public_set_Void_Boolean_0;

		// Token: 0x04001BB0 RID: 7088
		private static readonly IntPtr NativeMethodInfoPtr_get_DualMode_Public_get_Boolean_0;

		// Token: 0x04001BB1 RID: 7089
		private static readonly IntPtr NativeMethodInfoPtr_set_DualMode_Public_set_Void_Boolean_0;

		// Token: 0x04001BB2 RID: 7090
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDualMode_Private_get_Boolean_0;

		// Token: 0x04001BB3 RID: 7091
		private static readonly IntPtr NativeMethodInfoPtr_CanTryAddressFamily_Internal_Boolean_AddressFamily_0;

		// Token: 0x04001BB4 RID: 7092
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_0;

		// Token: 0x04001BB5 RID: 7093
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_0;

		// Token: 0x04001BB6 RID: 7094
		private static readonly IntPtr NativeMethodInfoPtr_Receive_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_0;

		// Token: 0x04001BB7 RID: 7095
		private static readonly IntPtr NativeMethodInfoPtr_Receive_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_0;

		// Token: 0x04001BB8 RID: 7096
		private static readonly IntPtr NativeMethodInfoPtr_IOControl_Public_Int32_IOControlCode_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04001BB9 RID: 7097
		private static readonly IntPtr NativeMethodInfoPtr_SetIPProtectionLevel_Public_Void_IPProtectionLevel_0;

		// Token: 0x04001BBA RID: 7098
		private static readonly IntPtr NativeMethodInfoPtr_BeginSend_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_AsyncCallback_Object_0;

		// Token: 0x04001BBB RID: 7099
		private static readonly IntPtr NativeMethodInfoPtr_EndSend_Public_Int32_IAsyncResult_0;

		// Token: 0x04001BBC RID: 7100
		private static readonly IntPtr NativeMethodInfoPtr_BeginReceive_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_AsyncCallback_Object_0;

		// Token: 0x04001BBD RID: 7101
		private static readonly IntPtr NativeMethodInfoPtr_EndReceive_Public_Int32_IAsyncResult_0;

		// Token: 0x04001BBE RID: 7102
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSyncObject_Private_Static_get_Object_0;

		// Token: 0x04001BBF RID: 7103
		private static readonly IntPtr NativeMethodInfoPtr_get_CleanedUp_Internal_get_Boolean_0;

		// Token: 0x04001BC0 RID: 7104
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSockets_Internal_Static_Void_0;

		// Token: 0x04001BC1 RID: 7105
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001BC2 RID: 7106
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001BC3 RID: 7107
		private static readonly IntPtr NativeMethodInfoPtr_InternalShutdown_Internal_Void_SocketShutdown_0;

		// Token: 0x04001BC4 RID: 7108
		private static readonly IntPtr NativeMethodInfoPtr_SetSocketOption_Internal_Void_SocketOptionLevel_SocketOptionName_Int32_Boolean_0;

		// Token: 0x04001BC5 RID: 7109
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AddressFamily_SocketType_ProtocolType_SafeSocketHandle_0;

		// Token: 0x04001BC6 RID: 7110
		private static readonly IntPtr NativeMethodInfoPtr_SocketDefaults_Private_Void_0;

		// Token: 0x04001BC7 RID: 7111
		private static readonly IntPtr NativeMethodInfoPtr_Socket_icall_Private_Static_IntPtr_AddressFamily_SocketType_ProtocolType_byref_Int32_0;

		// Token: 0x04001BC8 RID: 7112
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalEndPoint_Public_get_EndPoint_0;

		// Token: 0x04001BC9 RID: 7113
		private static readonly IntPtr NativeMethodInfoPtr_LocalEndPoint_internal_Private_Static_SocketAddress_SafeSocketHandle_Int32_byref_Int32_0;

		// Token: 0x04001BCA RID: 7114
		private static readonly IntPtr NativeMethodInfoPtr_LocalEndPoint_icall_Private_Static_SocketAddress_IntPtr_Int32_byref_Int32_0;

		// Token: 0x04001BCB RID: 7115
		private static readonly IntPtr NativeMethodInfoPtr_get_Blocking_Public_get_Boolean_0;

		// Token: 0x04001BCC RID: 7116
		private static readonly IntPtr NativeMethodInfoPtr_set_Blocking_Public_set_Void_Boolean_0;

		// Token: 0x04001BCD RID: 7117
		private static readonly IntPtr NativeMethodInfoPtr_Blocking_internal_Private_Static_Void_SafeSocketHandle_Boolean_byref_Int32_0;

		// Token: 0x04001BCE RID: 7118
		private static readonly IntPtr NativeMethodInfoPtr_Blocking_icall_Internal_Static_Void_IntPtr_Boolean_byref_Int32_0;

		// Token: 0x04001BCF RID: 7119
		private static readonly IntPtr NativeMethodInfoPtr_get_Connected_Public_get_Boolean_0;

		// Token: 0x04001BD0 RID: 7120
		private static readonly IntPtr NativeMethodInfoPtr_set_NoDelay_Public_set_Void_Boolean_0;

		// Token: 0x04001BD1 RID: 7121
		private static readonly IntPtr NativeMethodInfoPtr_get_RemoteEndPoint_Public_get_EndPoint_0;

		// Token: 0x04001BD2 RID: 7122
		private static readonly IntPtr NativeMethodInfoPtr_RemoteEndPoint_internal_Private_Static_SocketAddress_SafeSocketHandle_Int32_byref_Int32_0;

		// Token: 0x04001BD3 RID: 7123
		private static readonly IntPtr NativeMethodInfoPtr_RemoteEndPoint_icall_Private_Static_SocketAddress_IntPtr_Int32_byref_Int32_0;

		// Token: 0x04001BD4 RID: 7124
		private static readonly IntPtr NativeMethodInfoPtr_Poll_Public_Boolean_Int32_SelectMode_0;

		// Token: 0x04001BD5 RID: 7125
		private static readonly IntPtr NativeMethodInfoPtr_Poll_internal_Private_Static_Boolean_SafeSocketHandle_SelectMode_Int32_byref_Int32_0;

		// Token: 0x04001BD6 RID: 7126
		private static readonly IntPtr NativeMethodInfoPtr_Poll_icall_Private_Static_Boolean_IntPtr_SelectMode_Int32_byref_Int32_0;

		// Token: 0x04001BD7 RID: 7127
		private static readonly IntPtr NativeMethodInfoPtr_Accept_Public_Socket_0;

		// Token: 0x04001BD8 RID: 7128
		private static readonly IntPtr NativeMethodInfoPtr_Accept_Internal_Void_Socket_0;

		// Token: 0x04001BD9 RID: 7129
		private static readonly IntPtr NativeMethodInfoPtr_BeginAccept_Public_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x04001BDA RID: 7130
		private static readonly IntPtr NativeMethodInfoPtr_EndAccept_Public_Socket_IAsyncResult_0;

		// Token: 0x04001BDB RID: 7131
		private static readonly IntPtr NativeMethodInfoPtr_EndAccept_Public_Socket_byref_Il2CppStructArray_1_Byte_byref_Int32_IAsyncResult_0;

		// Token: 0x04001BDC RID: 7132
		private static readonly IntPtr NativeMethodInfoPtr_Accept_internal_Private_Static_SafeSocketHandle_SafeSocketHandle_byref_Int32_Boolean_0;

		// Token: 0x04001BDD RID: 7133
		private static readonly IntPtr NativeMethodInfoPtr_Accept_icall_Private_Static_IntPtr_IntPtr_byref_Int32_Boolean_0;

		// Token: 0x04001BDE RID: 7134
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Void_EndPoint_0;

		// Token: 0x04001BDF RID: 7135
		private static readonly IntPtr NativeMethodInfoPtr_Bind_internal_Private_Static_Void_SafeSocketHandle_SocketAddress_byref_Int32_0;

		// Token: 0x04001BE0 RID: 7136
		private static readonly IntPtr NativeMethodInfoPtr_Bind_icall_Private_Static_Void_IntPtr_SocketAddress_byref_Int32_0;

		// Token: 0x04001BE1 RID: 7137
		private static readonly IntPtr NativeMethodInfoPtr_Listen_Public_Void_Int32_0;

		// Token: 0x04001BE2 RID: 7138
		private static readonly IntPtr NativeMethodInfoPtr_Listen_internal_Private_Static_Void_SafeSocketHandle_Int32_byref_Int32_0;

		// Token: 0x04001BE3 RID: 7139
		private static readonly IntPtr NativeMethodInfoPtr_Listen_icall_Private_Static_Void_IntPtr_Int32_byref_Int32_0;

		// Token: 0x04001BE4 RID: 7140
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Void_IPAddress_Int32_0;

		// Token: 0x04001BE5 RID: 7141
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Void_EndPoint_0;

		// Token: 0x04001BE6 RID: 7142
		private static readonly IntPtr NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_String_Int32_AsyncCallback_Object_0;

		// Token: 0x04001BE7 RID: 7143
		private static readonly IntPtr NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_EndPoint_AsyncCallback_Object_0;

		// Token: 0x04001BE8 RID: 7144
		private static readonly IntPtr NativeMethodInfoPtr_BeginMConnect_Private_Static_Boolean_SocketAsyncResult_0;

		// Token: 0x04001BE9 RID: 7145
		private static readonly IntPtr NativeMethodInfoPtr_BeginSConnect_Private_Static_Boolean_SocketAsyncResult_0;

		// Token: 0x04001BEA RID: 7146
		private static readonly IntPtr NativeMethodInfoPtr_EndConnect_Public_Void_IAsyncResult_0;

		// Token: 0x04001BEB RID: 7147
		private static readonly IntPtr NativeMethodInfoPtr_Connect_internal_Private_Static_Void_SafeSocketHandle_SocketAddress_byref_Int32_Boolean_0;

		// Token: 0x04001BEC RID: 7148
		private static readonly IntPtr NativeMethodInfoPtr_Connect_icall_Private_Static_Void_IntPtr_SocketAddress_byref_Int32_Boolean_0;

		// Token: 0x04001BED RID: 7149
		private static readonly IntPtr NativeMethodInfoPtr_Disconnect_Public_Void_Boolean_0;

		// Token: 0x04001BEE RID: 7150
		private static readonly IntPtr NativeMethodInfoPtr_EndDisconnect_Public_Void_IAsyncResult_0;

		// Token: 0x04001BEF RID: 7151
		private static readonly IntPtr NativeMethodInfoPtr_Disconnect_internal_Private_Static_Void_SafeSocketHandle_Boolean_byref_Int32_0;

		// Token: 0x04001BF0 RID: 7152
		private static readonly IntPtr NativeMethodInfoPtr_Disconnect_icall_Private_Static_Void_IntPtr_Boolean_byref_Int32_0;

		// Token: 0x04001BF1 RID: 7153
		private static readonly IntPtr NativeMethodInfoPtr_Receive_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0;

		// Token: 0x04001BF2 RID: 7154
		private static readonly IntPtr NativeMethodInfoPtr_Receive_Private_Int32_Memory_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0;

		// Token: 0x04001BF3 RID: 7155
		private static readonly IntPtr NativeMethodInfoPtr_Receive_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_byref_SocketError_0;

		// Token: 0x04001BF4 RID: 7156
		private static readonly IntPtr NativeMethodInfoPtr_Receive_Public_Int32_Span_1_Byte_SocketFlags_byref_SocketError_0;

		// Token: 0x04001BF5 RID: 7157
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_Int32_ReadOnlySpan_1_Byte_SocketFlags_byref_SocketError_0;

		// Token: 0x04001BF6 RID: 7158
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveAsync_Public_Boolean_SocketAsyncEventArgs_0;

		// Token: 0x04001BF7 RID: 7159
		private static readonly IntPtr NativeMethodInfoPtr_BeginReceive_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_AsyncCallback_Object_0;

		// Token: 0x04001BF8 RID: 7160
		private static readonly IntPtr NativeMethodInfoPtr_EndReceive_Public_Int32_IAsyncResult_byref_SocketError_0;

		// Token: 0x04001BF9 RID: 7161
		private static readonly IntPtr NativeMethodInfoPtr_Receive_internal_Private_Static_Int32_SafeSocketHandle_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001BFA RID: 7162
		private static readonly IntPtr NativeMethodInfoPtr_Receive_array_icall_Private_Static_Int32_IntPtr_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001BFB RID: 7163
		private static readonly IntPtr NativeMethodInfoPtr_Receive_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001BFC RID: 7164
		private static readonly IntPtr NativeMethodInfoPtr_Receive_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001BFD RID: 7165
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveFrom_Private_Int32_Memory_1_Byte_Int32_Int32_SocketFlags_byref_EndPoint_byref_SocketError_0;

		// Token: 0x04001BFE RID: 7166
		private static readonly IntPtr NativeMethodInfoPtr_EndReceiveFrom_internal_Private_Int32_SocketAsyncResult_SocketAsyncEventArgs_0;

		// Token: 0x04001BFF RID: 7167
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveFrom_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_SocketAddress_byref_Int32_Boolean_0;

		// Token: 0x04001C00 RID: 7168
		private static readonly IntPtr NativeMethodInfoPtr_ReceiveFrom_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_SocketAddress_byref_Int32_Boolean_0;

		// Token: 0x04001C01 RID: 7169
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_0;

		// Token: 0x04001C02 RID: 7170
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_Int32_IList_1_ArraySegment_1_Byte_SocketFlags_byref_SocketError_0;

		// Token: 0x04001C03 RID: 7171
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Boolean_SocketAsyncEventArgs_0;

		// Token: 0x04001C04 RID: 7172
		private static readonly IntPtr NativeMethodInfoPtr_BeginSend_Public_IAsyncResult_Il2CppStructArray_1_Byte_Int32_Int32_SocketFlags_byref_SocketError_AsyncCallback_Object_0;

		// Token: 0x04001C05 RID: 7173
		private static readonly IntPtr NativeMethodInfoPtr_BeginSendCallback_Private_Static_Void_SocketAsyncResult_Int32_0;

		// Token: 0x04001C06 RID: 7174
		private static readonly IntPtr NativeMethodInfoPtr_EndSend_Public_Int32_IAsyncResult_byref_SocketError_0;

		// Token: 0x04001C07 RID: 7175
		private static readonly IntPtr NativeMethodInfoPtr_Send_internal_Private_Static_Int32_SafeSocketHandle_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001C08 RID: 7176
		private static readonly IntPtr NativeMethodInfoPtr_Send_array_icall_Private_Static_Int32_IntPtr_ptr_ValueTypeNPrivateSealedInlebuInUnique_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001C09 RID: 7177
		private static readonly IntPtr NativeMethodInfoPtr_Send_internal_Private_Static_Int32_SafeSocketHandle_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001C0A RID: 7178
		private static readonly IntPtr NativeMethodInfoPtr_Send_icall_Private_Static_Int32_IntPtr_ptr_Byte_Int32_SocketFlags_byref_Int32_Boolean_0;

		// Token: 0x04001C0B RID: 7179
		private static readonly IntPtr NativeMethodInfoPtr_EndSendTo_Public_Int32_IAsyncResult_0;

		// Token: 0x04001C0C RID: 7180
		private static readonly IntPtr NativeMethodInfoPtr_GetSocketOption_Public_Object_SocketOptionLevel_SocketOptionName_0;

		// Token: 0x04001C0D RID: 7181
		private static readonly IntPtr NativeMethodInfoPtr_GetSocketOption_obj_internal_Private_Static_Void_SafeSocketHandle_SocketOptionLevel_SocketOptionName_byref_Object_byref_Int32_0;

		// Token: 0x04001C0E RID: 7182
		private static readonly IntPtr NativeMethodInfoPtr_GetSocketOption_obj_icall_Private_Static_Void_IntPtr_SocketOptionLevel_SocketOptionName_byref_Object_byref_Int32_0;

		// Token: 0x04001C0F RID: 7183
		private static readonly IntPtr NativeMethodInfoPtr_SetSocketOption_Public_Void_SocketOptionLevel_SocketOptionName_Int32_0;

		// Token: 0x04001C10 RID: 7184
		private static readonly IntPtr NativeMethodInfoPtr_SetSocketOption_internal_Private_Static_Void_SafeSocketHandle_SocketOptionLevel_SocketOptionName_Object_Il2CppStructArray_1_Byte_Int32_byref_Int32_0;

		// Token: 0x04001C11 RID: 7185
		private static readonly IntPtr NativeMethodInfoPtr_SetSocketOption_icall_Private_Static_Void_IntPtr_SocketOptionLevel_SocketOptionName_Object_Il2CppStructArray_1_Byte_Int32_byref_Int32_0;

		// Token: 0x04001C12 RID: 7186
		private static readonly IntPtr NativeMethodInfoPtr_IOControl_Public_Int32_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04001C13 RID: 7187
		private static readonly IntPtr NativeMethodInfoPtr_IOControl_internal_Private_Static_Int32_SafeSocketHandle_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_byref_Int32_0;

		// Token: 0x04001C14 RID: 7188
		private static readonly IntPtr NativeMethodInfoPtr_IOControl_icall_Private_Static_Int32_IntPtr_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_byref_Int32_0;

		// Token: 0x04001C15 RID: 7189
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x04001C16 RID: 7190
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_Int32_0;

		// Token: 0x04001C17 RID: 7191
		private static readonly IntPtr NativeMethodInfoPtr_Close_icall_Internal_Static_Void_IntPtr_byref_Int32_0;

		// Token: 0x04001C18 RID: 7192
		private static readonly IntPtr NativeMethodInfoPtr_Shutdown_internal_Private_Static_Void_SafeSocketHandle_SocketShutdown_byref_Int32_0;

		// Token: 0x04001C19 RID: 7193
		private static readonly IntPtr NativeMethodInfoPtr_Shutdown_icall_Internal_Static_Void_IntPtr_SocketShutdown_byref_Int32_0;

		// Token: 0x04001C1A RID: 7194
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001C1B RID: 7195
		private static readonly IntPtr NativeMethodInfoPtr_Linger_Private_Void_IntPtr_0;

		// Token: 0x04001C1C RID: 7196
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfDisposedAndClosed_Private_Void_0;

		// Token: 0x04001C1D RID: 7197
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfBufferNull_Private_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04001C1E RID: 7198
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfBufferOutOfRange_Private_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04001C1F RID: 7199
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfUdp_Private_Void_0;

		// Token: 0x04001C20 RID: 7200
		private static readonly IntPtr NativeMethodInfoPtr_ValidateEndIAsyncResult_Private_SocketAsyncResult_IAsyncResult_String_String_0;

		// Token: 0x04001C21 RID: 7201
		private static readonly IntPtr NativeMethodInfoPtr_QueueIOSelectorJob_Private_Void_SemaphoreSlim_IntPtr_IOSelectorJob_0;

		// Token: 0x04001C22 RID: 7202
		private static readonly IntPtr NativeMethodInfoPtr_InitSocketAsyncEventArgs_Private_Void_SocketAsyncEventArgs_AsyncCallback_Object_SocketOperation_0;

		// Token: 0x04001C23 RID: 7203
		private static readonly IntPtr NativeMethodInfoPtr_SocketOperationToSocketAsyncOperation_Private_SocketAsyncOperation_SocketOperation_0;

		// Token: 0x04001C24 RID: 7204
		private static readonly IntPtr NativeMethodInfoPtr_RemapIPEndPoint_Private_IPEndPoint_IPEndPoint_0;

		// Token: 0x04001C25 RID: 7205
		private static readonly IntPtr NativeMethodInfoPtr_cancel_blocking_socket_operation_Internal_Static_Void_Thread_0;

		// Token: 0x04001C26 RID: 7206
		private static readonly IntPtr NativeMethodInfoPtr_get_FamilyHint_Internal_Static_get_Int32_0;

		// Token: 0x04001C27 RID: 7207
		private static readonly IntPtr NativeMethodInfoPtr_IsProtocolSupported_internal_Private_Static_Boolean_NetworkInterfaceComponent_0;

		// Token: 0x04001C28 RID: 7208
		private static readonly IntPtr NativeMethodInfoPtr_IsProtocolSupported_Private_Static_Boolean_NetworkInterfaceComponent_0;

		// Token: 0x0200024B RID: 587
		public sealed class CachedEventArgs : Object
		{
			// Token: 0x06002423 RID: 9251 RVA: 0x000B5250 File Offset: 0x000B3450
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CachedEventArgs()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.CachedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002424 RID: 9252 RVA: 0x000B529C File Offset: 0x000B349C
			// Note: this type is marked as 'beforefieldinit'.
			static CachedEventArgs()
			{
				Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "CachedEventArgs");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr);
				Socket.CachedEventArgs.NativeFieldInfoPtr_TaskAccept = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr, "TaskAccept");
				Socket.CachedEventArgs.NativeFieldInfoPtr_TaskReceive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr, "TaskReceive");
				Socket.CachedEventArgs.NativeFieldInfoPtr_TaskSend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr, "TaskSend");
				Socket.CachedEventArgs.NativeFieldInfoPtr_ValueTaskReceive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr, "ValueTaskReceive");
				Socket.CachedEventArgs.NativeFieldInfoPtr_ValueTaskSend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr, "ValueTaskSend");
				Socket.CachedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.CachedEventArgs>.NativeClassPtr, 100667606);
			}

			// Token: 0x06002425 RID: 9253 RVA: 0x0000257C File Offset: 0x0000077C
			public CachedEventArgs(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B70 RID: 2928
			// (get) Token: 0x06002426 RID: 9254 RVA: 0x000B5340 File Offset: 0x000B3540
			// (set) Token: 0x06002427 RID: 9255 RVA: 0x000B5374 File Offset: 0x000B3574
			public unsafe Socket.TaskSocketAsyncEventArgs<Socket> TaskAccept
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_TaskAccept);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.TaskSocketAsyncEventArgs<Socket>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_TaskAccept), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B71 RID: 2929
			// (get) Token: 0x06002428 RID: 9256 RVA: 0x000B539C File Offset: 0x000B359C
			// (set) Token: 0x06002429 RID: 9257 RVA: 0x000B53D0 File Offset: 0x000B35D0
			public unsafe Socket.Int32TaskSocketAsyncEventArgs TaskReceive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_TaskReceive);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.Int32TaskSocketAsyncEventArgs>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_TaskReceive), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B72 RID: 2930
			// (get) Token: 0x0600242A RID: 9258 RVA: 0x000B53F8 File Offset: 0x000B35F8
			// (set) Token: 0x0600242B RID: 9259 RVA: 0x000B542C File Offset: 0x000B362C
			public unsafe Socket.Int32TaskSocketAsyncEventArgs TaskSend
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_TaskSend);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.Int32TaskSocketAsyncEventArgs>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_TaskSend), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B73 RID: 2931
			// (get) Token: 0x0600242C RID: 9260 RVA: 0x000B5454 File Offset: 0x000B3654
			// (set) Token: 0x0600242D RID: 9261 RVA: 0x000B5488 File Offset: 0x000B3688
			public unsafe Socket.AwaitableSocketAsyncEventArgs ValueTaskReceive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_ValueTaskReceive);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.AwaitableSocketAsyncEventArgs>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_ValueTaskReceive), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B74 RID: 2932
			// (get) Token: 0x0600242E RID: 9262 RVA: 0x000B54B0 File Offset: 0x000B36B0
			// (set) Token: 0x0600242F RID: 9263 RVA: 0x000B54E4 File Offset: 0x000B36E4
			public unsafe Socket.AwaitableSocketAsyncEventArgs ValueTaskSend
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_ValueTaskSend);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.AwaitableSocketAsyncEventArgs>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.CachedEventArgs.NativeFieldInfoPtr_ValueTaskSend), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001C29 RID: 7209
			private static readonly IntPtr NativeFieldInfoPtr_TaskAccept;

			// Token: 0x04001C2A RID: 7210
			private static readonly IntPtr NativeFieldInfoPtr_TaskReceive;

			// Token: 0x04001C2B RID: 7211
			private static readonly IntPtr NativeFieldInfoPtr_TaskSend;

			// Token: 0x04001C2C RID: 7212
			private static readonly IntPtr NativeFieldInfoPtr_ValueTaskReceive;

			// Token: 0x04001C2D RID: 7213
			private static readonly IntPtr NativeFieldInfoPtr_ValueTaskSend;

			// Token: 0x04001C2E RID: 7214
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200024C RID: 588
		public class TaskSocketAsyncEventArgs<TResult> : SocketAsyncEventArgs
		{
			// Token: 0x06002430 RID: 9264 RVA: 0x000B550C File Offset: 0x000B370C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 602541, RefRangeEnd = 602542, XrefRangeStart = 602540, XrefRangeEnd = 602541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TaskSocketAsyncEventArgs()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.TaskSocketAsyncEventArgs<TResult>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.TaskSocketAsyncEventArgs<TResult>.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002431 RID: 9265 RVA: 0x000B5558 File Offset: 0x000B3758
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 602549, RefRangeEnd = 602552, XrefRangeStart = 602542, XrefRangeEnd = 602549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AsyncTaskMethodBuilder<TResult> GetCompletionResponsibility(out bool responsibleForReturningToPool)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &responsibleForReturningToPool;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.TaskSocketAsyncEventArgs<TResult>.NativeMethodInfoPtr_GetCompletionResponsibility_Internal_AsyncTaskMethodBuilder_1_TResult_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new AsyncTaskMethodBuilder<TResult>(intPtr);
				}
			}

			// Token: 0x06002432 RID: 9266 RVA: 0x000B55B8 File Offset: 0x000B37B8
			// Note: this type is marked as 'beforefieldinit'.
			static TaskSocketAsyncEventArgs()
			{
				Il2CppClassPointerStore<Socket.TaskSocketAsyncEventArgs<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "TaskSocketAsyncEventArgs`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.TaskSocketAsyncEventArgs<TResult>>.NativeClassPtr);
				Socket.TaskSocketAsyncEventArgs<TResult>.NativeFieldInfoPtr__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.TaskSocketAsyncEventArgs<TResult>>.NativeClassPtr, "_builder");
				Socket.TaskSocketAsyncEventArgs<TResult>.NativeFieldInfoPtr__accessed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.TaskSocketAsyncEventArgs<TResult>>.NativeClassPtr, "_accessed");
				Socket.TaskSocketAsyncEventArgs<TResult>.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.TaskSocketAsyncEventArgs<TResult>>.NativeClassPtr, 100667607);
				Socket.TaskSocketAsyncEventArgs<TResult>.NativeMethodInfoPtr_GetCompletionResponsibility_Internal_AsyncTaskMethodBuilder_1_TResult_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.TaskSocketAsyncEventArgs<TResult>>.NativeClassPtr, 100667608);
			}

			// Token: 0x06002433 RID: 9267 RVA: 0x000B566E File Offset: 0x000B386E
			public TaskSocketAsyncEventArgs(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B75 RID: 2933
			// (get) Token: 0x06002434 RID: 9268 RVA: 0x000B5678 File Offset: 0x000B3878
			// (set) Token: 0x06002435 RID: 9269 RVA: 0x000B56AC File Offset: 0x000B38AC
			public unsafe AsyncTaskMethodBuilder<TResult> _builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.TaskSocketAsyncEventArgs<TResult>.NativeFieldInfoPtr__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.TaskSocketAsyncEventArgs<TResult>.NativeFieldInfoPtr__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B76 RID: 2934
			// (get) Token: 0x06002436 RID: 9270 RVA: 0x000B56D4 File Offset: 0x000B38D4
			// (set) Token: 0x06002437 RID: 9271 RVA: 0x000B56FC File Offset: 0x000B38FC
			public unsafe bool _accessed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.TaskSocketAsyncEventArgs<TResult>.NativeFieldInfoPtr__accessed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.TaskSocketAsyncEventArgs<TResult>.NativeFieldInfoPtr__accessed)) = value;
				}
			}

			// Token: 0x04001C2F RID: 7215
			private static readonly IntPtr NativeFieldInfoPtr__builder;

			// Token: 0x04001C30 RID: 7216
			private static readonly IntPtr NativeFieldInfoPtr__accessed;

			// Token: 0x04001C31 RID: 7217
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04001C32 RID: 7218
			private static readonly IntPtr NativeMethodInfoPtr_GetCompletionResponsibility_Internal_AsyncTaskMethodBuilder_1_TResult_byref_Boolean_0;
		}

		// Token: 0x0200024D RID: 589
		public sealed class Int32TaskSocketAsyncEventArgs : Socket.TaskSocketAsyncEventArgs<int>
		{
			// Token: 0x06002438 RID: 9272 RVA: 0x000B5720 File Offset: 0x000B3920
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602552, XrefRangeEnd = 602555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Int32TaskSocketAsyncEventArgs()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.Int32TaskSocketAsyncEventArgs>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.Int32TaskSocketAsyncEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002439 RID: 9273 RVA: 0x000B576C File Offset: 0x000B396C
			// Note: this type is marked as 'beforefieldinit'.
			static Int32TaskSocketAsyncEventArgs()
			{
				Il2CppClassPointerStore<Socket.Int32TaskSocketAsyncEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "Int32TaskSocketAsyncEventArgs");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.Int32TaskSocketAsyncEventArgs>.NativeClassPtr);
				Socket.Int32TaskSocketAsyncEventArgs.NativeFieldInfoPtr__wrapExceptionsInIOExceptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.Int32TaskSocketAsyncEventArgs>.NativeClassPtr, "_wrapExceptionsInIOExceptions");
				Socket.Int32TaskSocketAsyncEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.Int32TaskSocketAsyncEventArgs>.NativeClassPtr, 100667609);
			}

			// Token: 0x0600243A RID: 9274 RVA: 0x000B57BF File Offset: 0x000B39BF
			public Int32TaskSocketAsyncEventArgs(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B77 RID: 2935
			// (get) Token: 0x0600243B RID: 9275 RVA: 0x000B57C8 File Offset: 0x000B39C8
			// (set) Token: 0x0600243C RID: 9276 RVA: 0x000B57F0 File Offset: 0x000B39F0
			public unsafe bool _wrapExceptionsInIOExceptions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.Int32TaskSocketAsyncEventArgs.NativeFieldInfoPtr__wrapExceptionsInIOExceptions);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.Int32TaskSocketAsyncEventArgs.NativeFieldInfoPtr__wrapExceptionsInIOExceptions)) = value;
				}
			}

			// Token: 0x04001C33 RID: 7219
			private static readonly IntPtr NativeFieldInfoPtr__wrapExceptionsInIOExceptions;

			// Token: 0x04001C34 RID: 7220
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200024E RID: 590
		public sealed class AwaitableSocketAsyncEventArgs : SocketAsyncEventArgs
		{
			// Token: 0x0600243D RID: 9277 RVA: 0x000B5814 File Offset: 0x000B3A14
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 602596, RefRangeEnd = 602599, XrefRangeStart = 602581, XrefRangeEnd = 602596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AwaitableSocketAsyncEventArgs()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000B80 RID: 2944
			// (get) Token: 0x0600243E RID: 9278 RVA: 0x000B5860 File Offset: 0x000B3A60
			// (set) Token: 0x0600243F RID: 9279 RVA: 0x000B58B0 File Offset: 0x000B3AB0
			public unsafe bool WrapExceptionsInIOExceptions
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_get_WrapExceptionsInIOExceptions_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_set_WrapExceptionsInIOExceptions_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06002440 RID: 9280 RVA: 0x000B5904 File Offset: 0x000B3B04
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 602605, RefRangeEnd = 602607, XrefRangeStart = 602599, XrefRangeEnd = 602605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Reserve()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_Reserve_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002441 RID: 9281 RVA: 0x000B5954 File Offset: 0x000B3B54
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 602613, RefRangeEnd = 602617, XrefRangeStart = 602607, XrefRangeEnd = 602613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Release()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_Release_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002442 RID: 9282 RVA: 0x000B5998 File Offset: 0x000B3B98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602617, XrefRangeEnd = 602652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnCompleted(SocketAsyncEventArgs _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_OnCompleted_Protected_Virtual_Void_SocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002443 RID: 9283 RVA: 0x000B59F4 File Offset: 0x000B3BF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602652, XrefRangeEnd = 602660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTask<int> ReceiveAsync(Socket socket)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(socket);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ReceiveAsync_Public_ValueTask_1_Int32_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ValueTask<int>(intPtr);
				}
			}

			// Token: 0x06002444 RID: 9284 RVA: 0x000B5A58 File Offset: 0x000B3C58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602660, XrefRangeEnd = 602670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTask SendAsyncForNetworkStream(Socket socket)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(socket);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_SendAsyncForNetworkStream_Public_ValueTask_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ValueTask(intPtr);
				}
			}

			// Token: 0x06002445 RID: 9285 RVA: 0x000B5ABC File Offset: 0x000B3CBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602670, XrefRangeEnd = 602674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTaskSourceStatus GetStatus(short token)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref token;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_GetStatus_Public_Virtual_Final_New_ValueTaskSourceStatus_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002446 RID: 9286 RVA: 0x000B5B20 File Offset: 0x000B3D20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602674, XrefRangeEnd = 602705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnCompleted(Action<Object> continuation, Object state, short token, ValueTaskSourceOnCompletedFlags flags)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_OnCompleted_Public_Virtual_Final_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002447 RID: 9287 RVA: 0x000B5BB8 File Offset: 0x000B3DB8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 602715, RefRangeEnd = 602718, XrefRangeStart = 602705, XrefRangeEnd = 602715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void InvokeContinuation(Action<Object> continuation, Object state, bool forceAsync)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceAsync;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_InvokeContinuation_Private_Void_Action_1_Object_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002448 RID: 9288 RVA: 0x000B5C3C File Offset: 0x000B3E3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602718, XrefRangeEnd = 602719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetResult(short token)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref token;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_GetResult_Public_Virtual_Final_New_Int32_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002449 RID: 9289 RVA: 0x000B5CA0 File Offset: 0x000B3EA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602719, XrefRangeEnd = 602720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Threading_Tasks_Sources_IValueTaskSource_GetResult(short token)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref token;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_System_Threading_Tasks_Sources_IValueTaskSource_GetResult_Private_Virtual_Final_New_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600244A RID: 9290 RVA: 0x000B5CF4 File Offset: 0x000B3EF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602720, XrefRangeEnd = 602727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ThrowIncorrectTokenException()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ThrowIncorrectTokenException_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600244B RID: 9291 RVA: 0x000B5D38 File Offset: 0x000B3F38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602727, XrefRangeEnd = 602765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ThrowMultipleContinuationsException()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ThrowMultipleContinuationsException_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600244C RID: 9292 RVA: 0x000B5D7C File Offset: 0x000B3F7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602765, XrefRangeEnd = 602768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ThrowException(SocketError error)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref error;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ThrowException_Private_Void_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600244D RID: 9293 RVA: 0x000B5DD0 File Offset: 0x000B3FD0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 602779, RefRangeEnd = 602781, XrefRangeStart = 602768, XrefRangeEnd = 602779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Exception CreateException(SocketError error)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref error;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_CreateException_Private_Exception_SocketError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
				}
			}

			// Token: 0x0600244E RID: 9294 RVA: 0x000B5E38 File Offset: 0x000B4038
			// Note: this type is marked as 'beforefieldinit'.
			static AwaitableSocketAsyncEventArgs()
			{
				Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "AwaitableSocketAsyncEventArgs");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr);
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_Reserved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "Reserved");
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_s_completedSentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "s_completedSentinel");
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_s_availableSentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "s_availableSentinel");
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "_continuation");
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__executionContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "_executionContext");
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "_scheduler");
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "_token");
				Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "<WrapExceptionsInIOExceptions>k__BackingField");
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667610);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_get_WrapExceptionsInIOExceptions_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667611);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_set_WrapExceptionsInIOExceptions_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667612);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_Reserve_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667613);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_Release_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667614);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_OnCompleted_Protected_Virtual_Void_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667615);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ReceiveAsync_Public_ValueTask_1_Int32_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667616);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_SendAsyncForNetworkStream_Public_ValueTask_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667617);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_GetStatus_Public_Virtual_Final_New_ValueTaskSourceStatus_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667618);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_OnCompleted_Public_Virtual_Final_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667619);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_InvokeContinuation_Private_Void_Action_1_Object_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667620);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_GetResult_Public_Virtual_Final_New_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667621);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_System_Threading_Tasks_Sources_IValueTaskSource_GetResult_Private_Virtual_Final_New_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667622);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ThrowIncorrectTokenException_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667623);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ThrowMultipleContinuationsException_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667624);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_ThrowException_Private_Void_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667625);
				Socket.AwaitableSocketAsyncEventArgs.NativeMethodInfoPtr_CreateException_Private_Exception_SocketError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, 100667626);
			}

			// Token: 0x0600244F RID: 9295 RVA: 0x000B566E File Offset: 0x000B386E
			public AwaitableSocketAsyncEventArgs(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B78 RID: 2936
			// (get) Token: 0x06002450 RID: 9296 RVA: 0x000B6058 File Offset: 0x000B4258
			// (set) Token: 0x06002451 RID: 9297 RVA: 0x000B6083 File Offset: 0x000B4283
			public unsafe static Socket.AwaitableSocketAsyncEventArgs Reserved
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_Reserved, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.AwaitableSocketAsyncEventArgs>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_Reserved, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B79 RID: 2937
			// (get) Token: 0x06002452 RID: 9298 RVA: 0x000B6098 File Offset: 0x000B4298
			// (set) Token: 0x06002453 RID: 9299 RVA: 0x000B60C3 File Offset: 0x000B42C3
			public unsafe static Action<Object> s_completedSentinel
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_s_completedSentinel, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_s_completedSentinel, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B7A RID: 2938
			// (get) Token: 0x06002454 RID: 9300 RVA: 0x000B60D8 File Offset: 0x000B42D8
			// (set) Token: 0x06002455 RID: 9301 RVA: 0x000B6103 File Offset: 0x000B4303
			public unsafe static Action<Object> s_availableSentinel
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_s_availableSentinel, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_s_availableSentinel, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B7B RID: 2939
			// (get) Token: 0x06002456 RID: 9302 RVA: 0x000B6118 File Offset: 0x000B4318
			// (set) Token: 0x06002457 RID: 9303 RVA: 0x000B614C File Offset: 0x000B434C
			public unsafe Action<Object> _continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B7C RID: 2940
			// (get) Token: 0x06002458 RID: 9304 RVA: 0x000B6174 File Offset: 0x000B4374
			// (set) Token: 0x06002459 RID: 9305 RVA: 0x000B61A8 File Offset: 0x000B43A8
			public unsafe ExecutionContext _executionContext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__executionContext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__executionContext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B7D RID: 2941
			// (get) Token: 0x0600245A RID: 9306 RVA: 0x000B61D0 File Offset: 0x000B43D0
			// (set) Token: 0x0600245B RID: 9307 RVA: 0x000B6204 File Offset: 0x000B4404
			public unsafe Object _scheduler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__scheduler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__scheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B7E RID: 2942
			// (get) Token: 0x0600245C RID: 9308 RVA: 0x000B622C File Offset: 0x000B442C
			// (set) Token: 0x0600245D RID: 9309 RVA: 0x000B6254 File Offset: 0x000B4454
			public unsafe short _token
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__token);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr__token)) = value;
				}
			}

			// Token: 0x17000B7F RID: 2943
			// (get) Token: 0x0600245E RID: 9310 RVA: 0x000B6278 File Offset: 0x000B4478
			// (set) Token: 0x0600245F RID: 9311 RVA: 0x000B62A0 File Offset: 0x000B44A0
			public unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.AwaitableSocketAsyncEventArgs.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x04001C35 RID: 7221
			private static readonly IntPtr NativeFieldInfoPtr_Reserved;

			// Token: 0x04001C36 RID: 7222
			private static readonly IntPtr NativeFieldInfoPtr_s_completedSentinel;

			// Token: 0x04001C37 RID: 7223
			private static readonly IntPtr NativeFieldInfoPtr_s_availableSentinel;

			// Token: 0x04001C38 RID: 7224
			private static readonly IntPtr NativeFieldInfoPtr__continuation;

			// Token: 0x04001C39 RID: 7225
			private static readonly IntPtr NativeFieldInfoPtr__executionContext;

			// Token: 0x04001C3A RID: 7226
			private static readonly IntPtr NativeFieldInfoPtr__scheduler;

			// Token: 0x04001C3B RID: 7227
			private static readonly IntPtr NativeFieldInfoPtr__token;

			// Token: 0x04001C3C RID: 7228
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x04001C3D RID: 7229
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001C3E RID: 7230
			private static readonly IntPtr NativeMethodInfoPtr_get_WrapExceptionsInIOExceptions_Public_get_Boolean_0;

			// Token: 0x04001C3F RID: 7231
			private static readonly IntPtr NativeMethodInfoPtr_set_WrapExceptionsInIOExceptions_Public_set_Void_Boolean_0;

			// Token: 0x04001C40 RID: 7232
			private static readonly IntPtr NativeMethodInfoPtr_Reserve_Public_Boolean_0;

			// Token: 0x04001C41 RID: 7233
			private static readonly IntPtr NativeMethodInfoPtr_Release_Private_Void_0;

			// Token: 0x04001C42 RID: 7234
			private static readonly IntPtr NativeMethodInfoPtr_OnCompleted_Protected_Virtual_Void_SocketAsyncEventArgs_0;

			// Token: 0x04001C43 RID: 7235
			private static readonly IntPtr NativeMethodInfoPtr_ReceiveAsync_Public_ValueTask_1_Int32_Socket_0;

			// Token: 0x04001C44 RID: 7236
			private static readonly IntPtr NativeMethodInfoPtr_SendAsyncForNetworkStream_Public_ValueTask_Socket_0;

			// Token: 0x04001C45 RID: 7237
			private static readonly IntPtr NativeMethodInfoPtr_GetStatus_Public_Virtual_Final_New_ValueTaskSourceStatus_Int16_0;

			// Token: 0x04001C46 RID: 7238
			private static readonly IntPtr NativeMethodInfoPtr_OnCompleted_Public_Virtual_Final_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0;

			// Token: 0x04001C47 RID: 7239
			private static readonly IntPtr NativeMethodInfoPtr_InvokeContinuation_Private_Void_Action_1_Object_Object_Boolean_0;

			// Token: 0x04001C48 RID: 7240
			private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Virtual_Final_New_Int32_Int16_0;

			// Token: 0x04001C49 RID: 7241
			private static readonly IntPtr NativeMethodInfoPtr_System_Threading_Tasks_Sources_IValueTaskSource_GetResult_Private_Virtual_Final_New_Void_Int16_0;

			// Token: 0x04001C4A RID: 7242
			private static readonly IntPtr NativeMethodInfoPtr_ThrowIncorrectTokenException_Private_Void_0;

			// Token: 0x04001C4B RID: 7243
			private static readonly IntPtr NativeMethodInfoPtr_ThrowMultipleContinuationsException_Private_Void_0;

			// Token: 0x04001C4C RID: 7244
			private static readonly IntPtr NativeMethodInfoPtr_ThrowException_Private_Void_SocketError_0;

			// Token: 0x04001C4D RID: 7245
			private static readonly IntPtr NativeMethodInfoPtr_CreateException_Private_Exception_SocketError_0;

			// Token: 0x0200024F RID: 591
			[ObfuscatedName("System.Net.Sockets.Socket/AwaitableSocketAsyncEventArgs/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObCoSeUnique : Object
			{
				// Token: 0x06002460 RID: 9312 RVA: 0x000B62C4 File Offset: 0x000B44C4
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObCoSeUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06002461 RID: 9313 RVA: 0x000B6310 File Offset: 0x000B4510
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602555, XrefRangeEnd = 602561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnCompleted_b__14_0(Object runState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(runState);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr__OnCompleted_b__14_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06002462 RID: 9314 RVA: 0x000B636C File Offset: 0x000B456C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602561, XrefRangeEnd = 602567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _InvokeContinuation_b__20_0(Object s)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr__InvokeContinuation_b__20_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06002463 RID: 9315 RVA: 0x000B63C8 File Offset: 0x000B45C8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602567, XrefRangeEnd = 602574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __cctor_b__27_0(Object state)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr___cctor_b__27_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06002464 RID: 9316 RVA: 0x000B6424 File Offset: 0x000B4624
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602574, XrefRangeEnd = 602581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __cctor_b__27_1(Object state)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr___cctor_b__27_1_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06002465 RID: 9317 RVA: 0x000B6480 File Offset: 0x000B4680
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObCoSeUnique()
				{
					Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr);
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, "<>9");
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, "<>9__14_0");
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, "<>9__20_0");
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, 100667629);
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr__OnCompleted_b__14_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, 100667630);
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr__InvokeContinuation_b__20_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, 100667631);
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr___cctor_b__27_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, 100667632);
					Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeMethodInfoPtr___cctor_b__27_1_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>.NativeClassPtr, 100667633);
				}

				// Token: 0x06002466 RID: 9318 RVA: 0x0000257C File Offset: 0x0000077C
				public ObjectCompilerGeneratedNPrivateSealedObCoSeUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000B81 RID: 2945
				// (get) Token: 0x06002467 RID: 9319 RVA: 0x000B654C File Offset: 0x000B474C
				// (set) Token: 0x06002468 RID: 9320 RVA: 0x000B6577 File Offset: 0x000B4777
				public unsafe static Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000B82 RID: 2946
				// (get) Token: 0x06002469 RID: 9321 RVA: 0x000B658C File Offset: 0x000B478C
				// (set) Token: 0x0600246A RID: 9322 RVA: 0x000B65B7 File Offset: 0x000B47B7
				public unsafe static ContextCallback __9__14_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000B83 RID: 2947
				// (get) Token: 0x0600246B RID: 9323 RVA: 0x000B65CC File Offset: 0x000B47CC
				// (set) Token: 0x0600246C RID: 9324 RVA: 0x000B65F7 File Offset: 0x000B47F7
				public unsafe static SendOrPostCallback __9__20_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<SendOrPostCallback>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(Socket.AwaitableSocketAsyncEventArgs.ObjectCompilerGeneratedNPrivateSealedObCoSeUnique.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04001C4E RID: 7246
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04001C4F RID: 7247
				private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

				// Token: 0x04001C50 RID: 7248
				private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

				// Token: 0x04001C51 RID: 7249
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04001C52 RID: 7250
				private static readonly IntPtr NativeMethodInfoPtr__OnCompleted_b__14_0_Internal_Void_Object_0;

				// Token: 0x04001C53 RID: 7251
				private static readonly IntPtr NativeMethodInfoPtr__InvokeContinuation_b__20_0_Internal_Void_Object_0;

				// Token: 0x04001C54 RID: 7252
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__27_0_Internal_Void_Object_0;

				// Token: 0x04001C55 RID: 7253
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__27_1_Internal_Void_Object_0;
			}
		}

		// Token: 0x02000250 RID: 592
		[ObfuscatedName("System.Net.Sockets.Socket/WSABUF")]
		[StructLayout(2)]
		public struct ValueTypeNPrivateSealedInlebuInUnique
		{
			// Token: 0x0600246D RID: 9325 RVA: 0x000B660C File Offset: 0x000B480C
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeNPrivateSealedInlebuInUnique()
			{
				Il2CppClassPointerStore<Socket.ValueTypeNPrivateSealedInlebuInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "WSABUF");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.ValueTypeNPrivateSealedInlebuInUnique>.NativeClassPtr);
				Socket.ValueTypeNPrivateSealedInlebuInUnique.NativeFieldInfoPtr_len = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ValueTypeNPrivateSealedInlebuInUnique>.NativeClassPtr, "len");
				Socket.ValueTypeNPrivateSealedInlebuInUnique.NativeFieldInfoPtr_buf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ValueTypeNPrivateSealedInlebuInUnique>.NativeClassPtr, "buf");
			}

			// Token: 0x0600246E RID: 9326 RVA: 0x000B665F File Offset: 0x000B485F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Socket.ValueTypeNPrivateSealedInlebuInUnique>.NativeClassPtr, ref this));
			}

			// Token: 0x04001C56 RID: 7254
			private static readonly IntPtr NativeFieldInfoPtr_len;

			// Token: 0x04001C57 RID: 7255
			private static readonly IntPtr NativeFieldInfoPtr_buf;

			// Token: 0x04001C58 RID: 7256
			[FieldOffset(0)]
			public int len;

			// Token: 0x04001C59 RID: 7257
			[FieldOffset(8)]
			public IntPtr buf;
		}

		// Token: 0x02000251 RID: 593
		[ObfuscatedName("System.Net.Sockets.Socket/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique : Object
		{
			// Token: 0x0600246F RID: 9327 RVA: 0x000B6674 File Offset: 0x000B4874
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002470 RID: 9328 RVA: 0x000B66C0 File Offset: 0x000B48C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602781, XrefRangeEnd = 602785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Socket.CachedEventArgs _ReceiveAsync_b__14_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsync_b__14_0_Internal_CachedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket.CachedEventArgs>(intPtr3) : null;
			}

			// Token: 0x06002471 RID: 9329 RVA: 0x000B6718 File Offset: 0x000B4918
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602785, XrefRangeEnd = 602789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Socket.AwaitableSocketAsyncEventArgs _ReceiveAsync_b__14_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsync_b__14_1_Internal_AwaitableSocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket.AwaitableSocketAsyncEventArgs>(intPtr3) : null;
			}

			// Token: 0x06002472 RID: 9330 RVA: 0x000B6770 File Offset: 0x000B4970
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602789, XrefRangeEnd = 602805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ReceiveAsyncApm_b__15_0(IAsyncResult iar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsyncApm_b__15_0_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002473 RID: 9331 RVA: 0x000B67CC File Offset: 0x000B49CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602805, XrefRangeEnd = 602845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ReceiveAsyncApm_b__15_1(IAsyncResult iar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsyncApm_b__15_1_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002474 RID: 9332 RVA: 0x000B6828 File Offset: 0x000B4A28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602845, XrefRangeEnd = 602849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Socket.CachedEventArgs _SendAsyncForNetworkStream_b__22_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncForNetworkStream_b__22_0_Internal_CachedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket.CachedEventArgs>(intPtr3) : null;
			}

			// Token: 0x06002475 RID: 9333 RVA: 0x000B6880 File Offset: 0x000B4A80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602849, XrefRangeEnd = 602853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Socket.AwaitableSocketAsyncEventArgs _SendAsyncForNetworkStream_b__22_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncForNetworkStream_b__22_1_Internal_AwaitableSocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket.AwaitableSocketAsyncEventArgs>(intPtr3) : null;
			}

			// Token: 0x06002476 RID: 9334 RVA: 0x000B68D8 File Offset: 0x000B4AD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602853, XrefRangeEnd = 602869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendAsyncApm_b__23_0(IAsyncResult iar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncApm_b__23_0_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002477 RID: 9335 RVA: 0x000B6934 File Offset: 0x000B4B34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602869, XrefRangeEnd = 602894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendAsyncApm_b__23_1(IAsyncResult iar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncApm_b__23_1_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002478 RID: 9336 RVA: 0x000B6990 File Offset: 0x000B4B90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602894, XrefRangeEnd = 602901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendAsync_b__295_0(IOAsyncResult s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsync_b__295_0_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002479 RID: 9337 RVA: 0x000B69EC File Offset: 0x000B4BEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602901, XrefRangeEnd = 602908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _BeginSend_b__297_0(IOAsyncResult s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__BeginSend_b__297_0_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600247A RID: 9338 RVA: 0x000B6A48 File Offset: 0x000B4C48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602908, XrefRangeEnd = 602936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_0(Object s, SocketAsyncEventArgs e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_0_Internal_Void_Object_SocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600247B RID: 9339 RVA: 0x000B6ABC File Offset: 0x000B4CBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602936, XrefRangeEnd = 602945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_1(Object s, SocketAsyncEventArgs e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_1_Internal_Void_Object_SocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600247C RID: 9340 RVA: 0x000B6B30 File Offset: 0x000B4D30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602945, XrefRangeEnd = 602954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_2(Object s, SocketAsyncEventArgs e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_2_Internal_Void_Object_SocketAsyncEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600247D RID: 9341 RVA: 0x000B6BA4 File Offset: 0x000B4DA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602954, XrefRangeEnd = 602981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_3(IAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_3_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600247E RID: 9342 RVA: 0x000B6C00 File Offset: 0x000B4E00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602981, XrefRangeEnd = 602989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_4(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_4_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600247F RID: 9343 RVA: 0x000B6C5C File Offset: 0x000B4E5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602989, XrefRangeEnd = 603005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_5(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_5_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002480 RID: 9344 RVA: 0x000B6CB8 File Offset: 0x000B4EB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603005, XrefRangeEnd = 603019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_6(IAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_6_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002481 RID: 9345 RVA: 0x000B6D14 File Offset: 0x000B4F14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603019, XrefRangeEnd = 603052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_7(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_7_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002482 RID: 9346 RVA: 0x000B6D70 File Offset: 0x000B4F70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603052, XrefRangeEnd = 603073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_8(IAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_8_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002483 RID: 9347 RVA: 0x000B6DCC File Offset: 0x000B4FCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603073, XrefRangeEnd = 603084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_9(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_9_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002484 RID: 9348 RVA: 0x000B6E28 File Offset: 0x000B5028
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603084, XrefRangeEnd = 603098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_10(IAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_10_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002485 RID: 9349 RVA: 0x000B6E84 File Offset: 0x000B5084
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603098, XrefRangeEnd = 603116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_11(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_11_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002486 RID: 9350 RVA: 0x000B6EE0 File Offset: 0x000B50E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603116, XrefRangeEnd = 603120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_12(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_12_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002487 RID: 9351 RVA: 0x000B6F3C File Offset: 0x000B513C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603120, XrefRangeEnd = 603139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_13(IAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_13_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002488 RID: 9352 RVA: 0x000B6F98 File Offset: 0x000B5198
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603139, XrefRangeEnd = 603144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_14(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_14_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002489 RID: 9353 RVA: 0x000B6FF4 File Offset: 0x000B51F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603144, XrefRangeEnd = 603158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_15(IAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_15_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600248A RID: 9354 RVA: 0x000B7050 File Offset: 0x000B5250
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603158, XrefRangeEnd = 603162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_16(IOAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_16_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600248B RID: 9355 RVA: 0x000B70AC File Offset: 0x000B52AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603162, XrefRangeEnd = 603183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__367_17(IAsyncResult ares)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ares);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_17_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600248C RID: 9356 RVA: 0x000B7108 File Offset: 0x000B5308
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique()
			{
				Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__14_0");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__14_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__14_1");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__15_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__15_0");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__15_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__15_1");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__22_0");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__22_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__22_1");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__23_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__23_0");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__23_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__23_1");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__295_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__295_0");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__297_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, "<>9__297_0");
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667635);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsync_b__14_0_Internal_CachedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667636);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsync_b__14_1_Internal_AwaitableSocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667637);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsyncApm_b__15_0_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667638);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__ReceiveAsyncApm_b__15_1_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667639);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncForNetworkStream_b__22_0_Internal_CachedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667640);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncForNetworkStream_b__22_1_Internal_AwaitableSocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667641);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncApm_b__23_0_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667642);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsyncApm_b__23_1_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667643);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__SendAsync_b__295_0_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667644);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr__BeginSend_b__297_0_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667645);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_0_Internal_Void_Object_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667646);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_1_Internal_Void_Object_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667647);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_2_Internal_Void_Object_SocketAsyncEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667648);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_3_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667649);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_4_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667650);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_5_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667651);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_6_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667652);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_7_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667653);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_8_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667654);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_9_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667655);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_10_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667656);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_11_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667657);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_12_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667658);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_13_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667659);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_14_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667660);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_15_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667661);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_16_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667662);
				Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeMethodInfoPtr___cctor_b__367_17_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>.NativeClassPtr, 100667663);
			}

			// Token: 0x0600248D RID: 9357 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B84 RID: 2948
			// (get) Token: 0x0600248E RID: 9358 RVA: 0x000B7454 File Offset: 0x000B5654
			// (set) Token: 0x0600248F RID: 9359 RVA: 0x000B747F File Offset: 0x000B567F
			public unsafe static Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B85 RID: 2949
			// (get) Token: 0x06002490 RID: 9360 RVA: 0x000B7494 File Offset: 0x000B5694
			// (set) Token: 0x06002491 RID: 9361 RVA: 0x000B74BF File Offset: 0x000B56BF
			public unsafe static Func<Socket.CachedEventArgs> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Socket.CachedEventArgs>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B86 RID: 2950
			// (get) Token: 0x06002492 RID: 9362 RVA: 0x000B74D4 File Offset: 0x000B56D4
			// (set) Token: 0x06002493 RID: 9363 RVA: 0x000B74FF File Offset: 0x000B56FF
			public unsafe static Func<Socket.AwaitableSocketAsyncEventArgs> __9__14_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__14_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Socket.AwaitableSocketAsyncEventArgs>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__14_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B87 RID: 2951
			// (get) Token: 0x06002494 RID: 9364 RVA: 0x000B7514 File Offset: 0x000B5714
			// (set) Token: 0x06002495 RID: 9365 RVA: 0x000B753F File Offset: 0x000B573F
			public unsafe static AsyncCallback __9__15_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__15_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__15_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B88 RID: 2952
			// (get) Token: 0x06002496 RID: 9366 RVA: 0x000B7554 File Offset: 0x000B5754
			// (set) Token: 0x06002497 RID: 9367 RVA: 0x000B757F File Offset: 0x000B577F
			public unsafe static AsyncCallback __9__15_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__15_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__15_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B89 RID: 2953
			// (get) Token: 0x06002498 RID: 9368 RVA: 0x000B7594 File Offset: 0x000B5794
			// (set) Token: 0x06002499 RID: 9369 RVA: 0x000B75BF File Offset: 0x000B57BF
			public unsafe static Func<Socket.CachedEventArgs> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Socket.CachedEventArgs>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B8A RID: 2954
			// (get) Token: 0x0600249A RID: 9370 RVA: 0x000B75D4 File Offset: 0x000B57D4
			// (set) Token: 0x0600249B RID: 9371 RVA: 0x000B75FF File Offset: 0x000B57FF
			public unsafe static Func<Socket.AwaitableSocketAsyncEventArgs> __9__22_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__22_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Socket.AwaitableSocketAsyncEventArgs>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__22_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B8B RID: 2955
			// (get) Token: 0x0600249C RID: 9372 RVA: 0x000B7614 File Offset: 0x000B5814
			// (set) Token: 0x0600249D RID: 9373 RVA: 0x000B763F File Offset: 0x000B583F
			public unsafe static AsyncCallback __9__23_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__23_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__23_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B8C RID: 2956
			// (get) Token: 0x0600249E RID: 9374 RVA: 0x000B7654 File Offset: 0x000B5854
			// (set) Token: 0x0600249F RID: 9375 RVA: 0x000B767F File Offset: 0x000B587F
			public unsafe static AsyncCallback __9__23_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__23_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__23_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B8D RID: 2957
			// (get) Token: 0x060024A0 RID: 9376 RVA: 0x000B7694 File Offset: 0x000B5894
			// (set) Token: 0x060024A1 RID: 9377 RVA: 0x000B76BF File Offset: 0x000B58BF
			public unsafe static IOAsyncCallback __9__295_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__295_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__295_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B8E RID: 2958
			// (get) Token: 0x060024A2 RID: 9378 RVA: 0x000B76D4 File Offset: 0x000B58D4
			// (set) Token: 0x060024A3 RID: 9379 RVA: 0x000B76FF File Offset: 0x000B58FF
			public unsafe static IOAsyncCallback __9__297_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__297_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Socket.ObjectCompilerGeneratedNPrivateSealedObFu1CaAwFu1AsIOAsUnique.NativeFieldInfoPtr___9__297_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001C5A RID: 7258
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001C5B RID: 7259
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x04001C5C RID: 7260
			private static readonly IntPtr NativeFieldInfoPtr___9__14_1;

			// Token: 0x04001C5D RID: 7261
			private static readonly IntPtr NativeFieldInfoPtr___9__15_0;

			// Token: 0x04001C5E RID: 7262
			private static readonly IntPtr NativeFieldInfoPtr___9__15_1;

			// Token: 0x04001C5F RID: 7263
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x04001C60 RID: 7264
			private static readonly IntPtr NativeFieldInfoPtr___9__22_1;

			// Token: 0x04001C61 RID: 7265
			private static readonly IntPtr NativeFieldInfoPtr___9__23_0;

			// Token: 0x04001C62 RID: 7266
			private static readonly IntPtr NativeFieldInfoPtr___9__23_1;

			// Token: 0x04001C63 RID: 7267
			private static readonly IntPtr NativeFieldInfoPtr___9__295_0;

			// Token: 0x04001C64 RID: 7268
			private static readonly IntPtr NativeFieldInfoPtr___9__297_0;

			// Token: 0x04001C65 RID: 7269
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001C66 RID: 7270
			private static readonly IntPtr NativeMethodInfoPtr__ReceiveAsync_b__14_0_Internal_CachedEventArgs_0;

			// Token: 0x04001C67 RID: 7271
			private static readonly IntPtr NativeMethodInfoPtr__ReceiveAsync_b__14_1_Internal_AwaitableSocketAsyncEventArgs_0;

			// Token: 0x04001C68 RID: 7272
			private static readonly IntPtr NativeMethodInfoPtr__ReceiveAsyncApm_b__15_0_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C69 RID: 7273
			private static readonly IntPtr NativeMethodInfoPtr__ReceiveAsyncApm_b__15_1_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C6A RID: 7274
			private static readonly IntPtr NativeMethodInfoPtr__SendAsyncForNetworkStream_b__22_0_Internal_CachedEventArgs_0;

			// Token: 0x04001C6B RID: 7275
			private static readonly IntPtr NativeMethodInfoPtr__SendAsyncForNetworkStream_b__22_1_Internal_AwaitableSocketAsyncEventArgs_0;

			// Token: 0x04001C6C RID: 7276
			private static readonly IntPtr NativeMethodInfoPtr__SendAsyncApm_b__23_0_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C6D RID: 7277
			private static readonly IntPtr NativeMethodInfoPtr__SendAsyncApm_b__23_1_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C6E RID: 7278
			private static readonly IntPtr NativeMethodInfoPtr__SendAsync_b__295_0_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C6F RID: 7279
			private static readonly IntPtr NativeMethodInfoPtr__BeginSend_b__297_0_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C70 RID: 7280
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_0_Internal_Void_Object_SocketAsyncEventArgs_0;

			// Token: 0x04001C71 RID: 7281
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_1_Internal_Void_Object_SocketAsyncEventArgs_0;

			// Token: 0x04001C72 RID: 7282
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_2_Internal_Void_Object_SocketAsyncEventArgs_0;

			// Token: 0x04001C73 RID: 7283
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_3_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C74 RID: 7284
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_4_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C75 RID: 7285
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_5_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C76 RID: 7286
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_6_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C77 RID: 7287
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_7_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C78 RID: 7288
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_8_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C79 RID: 7289
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_9_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C7A RID: 7290
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_10_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C7B RID: 7291
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_11_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C7C RID: 7292
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_12_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C7D RID: 7293
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_13_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C7E RID: 7294
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_14_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C7F RID: 7295
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_15_Internal_Void_IAsyncResult_0;

			// Token: 0x04001C80 RID: 7296
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_16_Internal_Void_IOAsyncResult_0;

			// Token: 0x04001C81 RID: 7297
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__367_17_Internal_Void_IAsyncResult_0;
		}

		// Token: 0x02000252 RID: 594
		[ObfuscatedName("System.Net.Sockets.Socket/<>c__DisplayClass240_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSosoUnique : Object
		{
			// Token: 0x060024A4 RID: 9380 RVA: 0x000B7714 File Offset: 0x000B5914
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSosoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060024A5 RID: 9381 RVA: 0x000B7760 File Offset: 0x000B5960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603183, XrefRangeEnd = 603202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _BeginConnect_b__0(Task<Il2CppReferenceArray<IPAddress>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique.NativeMethodInfoPtr__BeginConnect_b__0_Internal_Void_Task_1_Il2CppReferenceArray_1_IPAddress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060024A6 RID: 9382 RVA: 0x000B77BC File Offset: 0x000B59BC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSosoUnique()
			{
				Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "<>c__DisplayClass240_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique>.NativeClassPtr);
				Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique.NativeFieldInfoPtr_sockares = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique>.NativeClassPtr, "sockares");
				Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique>.NativeClassPtr, 100667664);
				Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique.NativeMethodInfoPtr__BeginConnect_b__0_Internal_Void_Task_1_Il2CppReferenceArray_1_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique>.NativeClassPtr, 100667665);
			}

			// Token: 0x060024A7 RID: 9383 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedSosoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B8F RID: 2959
			// (get) Token: 0x060024A8 RID: 9384 RVA: 0x000B7824 File Offset: 0x000B5A24
			// (set) Token: 0x060024A9 RID: 9385 RVA: 0x000B7858 File Offset: 0x000B5A58
			public unsafe SocketAsyncResult sockares
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique.NativeFieldInfoPtr_sockares);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SocketAsyncResult>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSosoUnique.NativeFieldInfoPtr_sockares), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001C82 RID: 7298
			private static readonly IntPtr NativeFieldInfoPtr_sockares;

			// Token: 0x04001C83 RID: 7299
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001C84 RID: 7300
			private static readonly IntPtr NativeMethodInfoPtr__BeginConnect_b__0_Internal_Void_Task_1_Il2CppReferenceArray_1_IPAddress_0;
		}

		// Token: 0x02000253 RID: 595
		[ObfuscatedName("System.Net.Sockets.Socket/<>c__DisplayClass298_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInseUnique : Object
		{
			// Token: 0x060024AA RID: 9386 RVA: 0x000B7880 File Offset: 0x000B5A80
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060024AB RID: 9387 RVA: 0x000B78CC File Offset: 0x000B5ACC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603202, XrefRangeEnd = 603209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _BeginSendCallback_b__0(IOAsyncResult s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique.NativeMethodInfoPtr__BeginSendCallback_b__0_Internal_Void_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060024AC RID: 9388 RVA: 0x000B7928 File Offset: 0x000B5B28
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInseUnique()
			{
				Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "<>c__DisplayClass298_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique>.NativeClassPtr);
				Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique.NativeFieldInfoPtr_sent_so_far = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique>.NativeClassPtr, "sent_so_far");
				Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique>.NativeClassPtr, 100667666);
				Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique.NativeMethodInfoPtr__BeginSendCallback_b__0_Internal_Void_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique>.NativeClassPtr, 100667667);
			}

			// Token: 0x060024AD RID: 9389 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedInseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B90 RID: 2960
			// (get) Token: 0x060024AE RID: 9390 RVA: 0x000B7990 File Offset: 0x000B5B90
			// (set) Token: 0x060024AF RID: 9391 RVA: 0x000B79B8 File Offset: 0x000B5BB8
			public unsafe int sent_so_far
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique.NativeFieldInfoPtr_sent_so_far);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedInseUnique.NativeFieldInfoPtr_sent_so_far)) = value;
				}
			}

			// Token: 0x04001C85 RID: 7301
			private static readonly IntPtr NativeFieldInfoPtr_sent_so_far;

			// Token: 0x04001C86 RID: 7302
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001C87 RID: 7303
			private static readonly IntPtr NativeMethodInfoPtr__BeginSendCallback_b__0_Internal_Void_IOAsyncResult_0;
		}

		// Token: 0x02000254 RID: 596
		[ObfuscatedName("System.Net.Sockets.Socket/<>c__DisplayClass355_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique : Object
		{
			// Token: 0x060024B0 RID: 9392 RVA: 0x000B79DC File Offset: 0x000B5BDC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060024B1 RID: 9393 RVA: 0x000B7A28 File Offset: 0x000B5C28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 603209, XrefRangeEnd = 603236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _QueueIOSelectorJob_b__0(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeMethodInfoPtr__QueueIOSelectorJob_b__0_Internal_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060024B2 RID: 9394 RVA: 0x000B7A84 File Offset: 0x000B5C84
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique()
			{
				Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Socket>.NativeClassPtr, "<>c__DisplayClass355_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr);
				Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_field_Public_Socket_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr, "<>4__this");
				Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_job = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr, "job");
				Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr, "handle");
				Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr, 100667668);
				Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeMethodInfoPtr__QueueIOSelectorJob_b__0_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique>.NativeClassPtr, 100667669);
			}

			// Token: 0x060024B3 RID: 9395 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B91 RID: 2961
			// (get) Token: 0x060024B4 RID: 9396 RVA: 0x000B7B14 File Offset: 0x000B5D14
			// (set) Token: 0x060024B5 RID: 9397 RVA: 0x000B7B48 File Offset: 0x000B5D48
			public unsafe Socket field_Public_Socket_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_field_Public_Socket_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_field_Public_Socket_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B92 RID: 2962
			// (get) Token: 0x060024B6 RID: 9398 RVA: 0x000B7B70 File Offset: 0x000B5D70
			// (set) Token: 0x060024B7 RID: 9399 RVA: 0x000B7BA4 File Offset: 0x000B5DA4
			public unsafe IOSelectorJob job
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_job);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOSelectorJob>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_job), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B93 RID: 2963
			// (get) Token: 0x060024B8 RID: 9400 RVA: 0x000B7BCC File Offset: 0x000B5DCC
			// (set) Token: 0x060024B9 RID: 9401 RVA: 0x000B7BF4 File Offset: 0x000B5DF4
			public unsafe IntPtr handle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_handle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Socket.ObjectCompilerGeneratedNPrivateSealedSoIOjoInhaUnique.NativeFieldInfoPtr_handle)) = value;
				}
			}

			// Token: 0x04001C88 RID: 7304
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Socket_0;

			// Token: 0x04001C89 RID: 7305
			private static readonly IntPtr NativeFieldInfoPtr_job;

			// Token: 0x04001C8A RID: 7306
			private static readonly IntPtr NativeFieldInfoPtr_handle;

			// Token: 0x04001C8B RID: 7307
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001C8C RID: 7308
			private static readonly IntPtr NativeMethodInfoPtr__QueueIOSelectorJob_b__0_Internal_Void_Task_0;
		}
	}
}
