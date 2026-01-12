using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x02000264 RID: 612
	public class TcpClient : Object
	{
		// Token: 0x060024D1 RID: 9425 RVA: 0x000B82BC File Offset: 0x000B64BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 604844, RefRangeEnd = 604846, XrefRangeStart = 604833, XrefRangeEnd = 604844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TcpClient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TcpClient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x000B8308 File Offset: 0x000B6508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604846, XrefRangeEnd = 604871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TcpClient(AddressFamily family)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TcpClient>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref family;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x000B8368 File Offset: 0x000B6568
		// (set) Token: 0x060024D4 RID: 9428 RVA: 0x000B83C0 File Offset: 0x000B65C0
		public unsafe Socket Client
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_get_Client_Public_get_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_set_Client_Public_set_Void_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000B841C File Offset: 0x000B661C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604920, RefRangeEnd = 604921, XrefRangeStart = 604871, XrefRangeEnd = 604920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Connect(string hostname, int port)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_Connect_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x000B8488 File Offset: 0x000B6688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604941, RefRangeEnd = 604942, XrefRangeStart = 604921, XrefRangeEnd = 604941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Connect(IPEndPoint remoteEP)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(remoteEP);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_Connect_Public_Void_IPEndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x000B84E4 File Offset: 0x000B66E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604942, XrefRangeEnd = 604945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginConnect(string host, int port, AsyncCallback requestCallback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requestCallback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_String_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000B8594 File Offset: 0x000B6794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604945, XrefRangeEnd = 604949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndConnect(IAsyncResult asyncResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_EndConnect_Public_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000B85F0 File Offset: 0x000B67F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604971, RefRangeEnd = 604972, XrefRangeStart = 604949, XrefRangeEnd = 604971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ConnectAsync(string host, int port)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_ConnectAsync_Public_Task_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000B8670 File Offset: 0x000B6870
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 604979, RefRangeEnd = 604980, XrefRangeStart = 604972, XrefRangeEnd = 604979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NetworkStream GetStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_GetStream_Public_NetworkStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NetworkStream>(intPtr3) : null;
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000B86C8 File Offset: 0x000B68C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604980, XrefRangeEnd = 604994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TcpClient.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000B8728 File Offset: 0x000B6928
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 604994, RefRangeEnd = 604998, XrefRangeStart = 604994, XrefRangeEnd = 604994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000B876C File Offset: 0x000B696C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TcpClient.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000B87BC File Offset: 0x000B69BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604998, XrefRangeEnd = 605003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpClient.NativeMethodInfoPtr_initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x000B8800 File Offset: 0x000B6A00
		// Note: this type is marked as 'beforefieldinit'.
		static TcpClient()
		{
			Il2CppClassPointerStore<TcpClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Sockets", "TcpClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TcpClient>.NativeClassPtr);
			TcpClient.NativeFieldInfoPtr_m_ClientSocket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, "m_ClientSocket");
			TcpClient.NativeFieldInfoPtr_m_Active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, "m_Active");
			TcpClient.NativeFieldInfoPtr_m_DataStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, "m_DataStream");
			TcpClient.NativeFieldInfoPtr_m_Family = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, "m_Family");
			TcpClient.NativeFieldInfoPtr_m_CleanedUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, "m_CleanedUp");
			TcpClient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667681);
			TcpClient.NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667682);
			TcpClient.NativeMethodInfoPtr_get_Client_Public_get_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667683);
			TcpClient.NativeMethodInfoPtr_set_Client_Public_set_Void_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667684);
			TcpClient.NativeMethodInfoPtr_Connect_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667685);
			TcpClient.NativeMethodInfoPtr_Connect_Public_Void_IPEndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667686);
			TcpClient.NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_String_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667687);
			TcpClient.NativeMethodInfoPtr_EndConnect_Public_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667688);
			TcpClient.NativeMethodInfoPtr_ConnectAsync_Public_Task_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667689);
			TcpClient.NativeMethodInfoPtr_GetStream_Public_NetworkStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667690);
			TcpClient.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667691);
			TcpClient.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667692);
			TcpClient.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667693);
			TcpClient.NativeMethodInfoPtr_initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpClient>.NativeClassPtr, 100667694);
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x0000257C File Offset: 0x0000077C
		public TcpClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060024E1 RID: 9441 RVA: 0x000B89AC File Offset: 0x000B6BAC
		// (set) Token: 0x060024E2 RID: 9442 RVA: 0x000B89E0 File Offset: 0x000B6BE0
		public unsafe Socket m_ClientSocket
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_ClientSocket);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Socket>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_ClientSocket), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x000B8A08 File Offset: 0x000B6C08
		// (set) Token: 0x060024E4 RID: 9444 RVA: 0x000B8A30 File Offset: 0x000B6C30
		public unsafe bool m_Active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_Active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_Active)) = value;
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x000B8A54 File Offset: 0x000B6C54
		// (set) Token: 0x060024E6 RID: 9446 RVA: 0x000B8A88 File Offset: 0x000B6C88
		public unsafe NetworkStream m_DataStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_DataStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NetworkStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_DataStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x000B8AB0 File Offset: 0x000B6CB0
		// (set) Token: 0x060024E8 RID: 9448 RVA: 0x000B8AD8 File Offset: 0x000B6CD8
		public unsafe AddressFamily m_Family
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_Family);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_Family)) = value;
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x000B8AFC File Offset: 0x000B6CFC
		// (set) Token: 0x060024EA RID: 9450 RVA: 0x000B8B24 File Offset: 0x000B6D24
		public unsafe bool m_CleanedUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_CleanedUp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TcpClient.NativeFieldInfoPtr_m_CleanedUp)) = value;
			}
		}

		// Token: 0x04001D87 RID: 7559
		private static readonly IntPtr NativeFieldInfoPtr_m_ClientSocket;

		// Token: 0x04001D88 RID: 7560
		private static readonly IntPtr NativeFieldInfoPtr_m_Active;

		// Token: 0x04001D89 RID: 7561
		private static readonly IntPtr NativeFieldInfoPtr_m_DataStream;

		// Token: 0x04001D8A RID: 7562
		private static readonly IntPtr NativeFieldInfoPtr_m_Family;

		// Token: 0x04001D8B RID: 7563
		private static readonly IntPtr NativeFieldInfoPtr_m_CleanedUp;

		// Token: 0x04001D8C RID: 7564
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001D8D RID: 7565
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_0;

		// Token: 0x04001D8E RID: 7566
		private static readonly IntPtr NativeMethodInfoPtr_get_Client_Public_get_Socket_0;

		// Token: 0x04001D8F RID: 7567
		private static readonly IntPtr NativeMethodInfoPtr_set_Client_Public_set_Void_Socket_0;

		// Token: 0x04001D90 RID: 7568
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Void_String_Int32_0;

		// Token: 0x04001D91 RID: 7569
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Void_IPEndPoint_0;

		// Token: 0x04001D92 RID: 7570
		private static readonly IntPtr NativeMethodInfoPtr_BeginConnect_Public_IAsyncResult_String_Int32_AsyncCallback_Object_0;

		// Token: 0x04001D93 RID: 7571
		private static readonly IntPtr NativeMethodInfoPtr_EndConnect_Public_Void_IAsyncResult_0;

		// Token: 0x04001D94 RID: 7572
		private static readonly IntPtr NativeMethodInfoPtr_ConnectAsync_Public_Task_String_Int32_0;

		// Token: 0x04001D95 RID: 7573
		private static readonly IntPtr NativeMethodInfoPtr_GetStream_Public_NetworkStream_0;

		// Token: 0x04001D96 RID: 7574
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001D97 RID: 7575
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001D98 RID: 7576
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001D99 RID: 7577
		private static readonly IntPtr NativeMethodInfoPtr_initialize_Private_Void_0;
	}
}
