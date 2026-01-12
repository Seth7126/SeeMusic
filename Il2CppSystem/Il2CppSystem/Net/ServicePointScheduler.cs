using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x0200020B RID: 523
	public class ServicePointScheduler : Object
	{
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x0009B848 File Offset: 0x00099A48
		// (set) Token: 0x06001EC4 RID: 7876 RVA: 0x0009B8A0 File Offset: 0x00099AA0
		public unsafe ServicePoint ServicePoint
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_get_ServicePoint_Private_get_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_set_ServicePoint_Private_set_Void_ServicePoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x0009B8FC File Offset: 0x00099AFC
		public unsafe int MaxIdleTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_get_MaxIdleTime_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (set) Token: 0x06001EC6 RID: 7878 RVA: 0x0009B94C File Offset: 0x00099B4C
		public unsafe int ConnectionLimit
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599212, XrefRangeEnd = 599213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x0009B9A0 File Offset: 0x00099BA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 599255, RefRangeEnd = 599257, XrefRangeStart = 599213, XrefRangeEnd = 599255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicePointScheduler(ServicePoint servicePoint, int connectionLimit, int maxIdleTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(servicePoint);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref connectionLimit;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxIdleTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr__ctor_Public_Void_ServicePoint_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x0009BA28 File Offset: 0x00099C28
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 599270, RefRangeEnd = 599274, XrefRangeStart = 599257, XrefRangeEnd = 599270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Run()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_Run_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x0009BA6C File Offset: 0x00099C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599274, XrefRangeEnd = 599284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task RunScheduler()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_RunScheduler_Private_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x0009BAC4 File Offset: 0x00099CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599310, RefRangeEnd = 599311, XrefRangeStart = 599284, XrefRangeEnd = 599310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_Cleanup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x0009BB08 File Offset: 0x00099D08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599311, XrefRangeEnd = 599339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunSchedulerIteration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_RunSchedulerIteration_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x0009BB4C File Offset: 0x00099D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599339, XrefRangeEnd = 599365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OperationCompleted(ServicePointScheduler.ConnectionGroup group, WebOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_OperationCompleted_Private_Boolean_ConnectionGroup_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x0009BBCC File Offset: 0x00099DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599365, XrefRangeEnd = 599368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseIdleConnection(ServicePointScheduler.ConnectionGroup group, WebConnection connection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(connection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_CloseIdleConnection_Private_Void_ConnectionGroup_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x0009BC40 File Offset: 0x00099E40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 599382, RefRangeEnd = 599384, XrefRangeStart = 599368, XrefRangeEnd = 599382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SchedulerIteration(ServicePointScheduler.ConnectionGroup group)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_SchedulerIteration_Private_Boolean_ConnectionGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x0009BCA8 File Offset: 0x00099EA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 599392, RefRangeEnd = 599395, XrefRangeStart = 599384, XrefRangeEnd = 599392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveOperation(WebOperation operation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_RemoveOperation_Private_Void_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x0009BD04 File Offset: 0x00099F04
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 599403, RefRangeEnd = 599408, XrefRangeStart = 599395, XrefRangeEnd = 599403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveIdleConnection(WebConnection connection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(connection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_RemoveIdleConnection_Private_Void_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x0009BD60 File Offset: 0x00099F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599408, XrefRangeEnd = 599426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinalCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_FinalCleanup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x0009BDA4 File Offset: 0x00099FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599435, RefRangeEnd = 599436, XrefRangeStart = 599426, XrefRangeEnd = 599435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendRequest(WebOperation operation, string groupName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(groupName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_SendRequest_Public_Void_WebOperation_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x0009BE18 File Offset: 0x0009A018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599436, XrefRangeEnd = 599443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CloseConnectionGroup(string groupName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(groupName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_CloseConnectionGroup_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x0009BE80 File Offset: 0x0009A080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599469, RefRangeEnd = 599470, XrefRangeStart = 599443, XrefRangeEnd = 599469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicePointScheduler.ConnectionGroup GetConnectionGroup(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_GetConnectionGroup_Private_ConnectionGroup_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler.ConnectionGroup>(intPtr3) : null;
			}
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x0009BEF0 File Offset: 0x0009A0F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599470, XrefRangeEnd = 599471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnConnectionCreated(WebConnection connection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(connection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_OnConnectionCreated_Private_Void_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x0009BF4C File Offset: 0x0009A14C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599471, XrefRangeEnd = 599473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnConnectionClosed(WebConnection connection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(connection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_OnConnectionClosed_Private_Void_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x0009BFA8 File Offset: 0x0009A1A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599487, RefRangeEnd = 599488, XrefRangeStart = 599473, XrefRangeEnd = 599487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<bool> WaitAsync(Task workerTask, int millisecondTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(workerTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr_WaitAsync_Public_Static_Task_1_Boolean_Task_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x0009C01C File Offset: 0x0009A21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task _Run_b__31_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.NativeMethodInfoPtr__Run_b__31_0_Private_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x0009C074 File Offset: 0x0009A274
		// Note: this type is marked as 'beforefieldinit'.
		static ServicePointScheduler()
		{
			Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ServicePointScheduler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr);
			ServicePointScheduler.NativeFieldInfoPtr_field_Private_ServicePoint_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "<ServicePoint>k__BackingField");
			ServicePointScheduler.NativeFieldInfoPtr_running = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "running");
			ServicePointScheduler.NativeFieldInfoPtr_maxIdleTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "maxIdleTime");
			ServicePointScheduler.NativeFieldInfoPtr_schedulerEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "schedulerEvent");
			ServicePointScheduler.NativeFieldInfoPtr_defaultGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "defaultGroup");
			ServicePointScheduler.NativeFieldInfoPtr_groups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "groups");
			ServicePointScheduler.NativeFieldInfoPtr_operations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "operations");
			ServicePointScheduler.NativeFieldInfoPtr_idleConnections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "idleConnections");
			ServicePointScheduler.NativeFieldInfoPtr_currentConnections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "currentConnections");
			ServicePointScheduler.NativeFieldInfoPtr_connectionLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "connectionLimit");
			ServicePointScheduler.NativeFieldInfoPtr_idleSince = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "idleSince");
			ServicePointScheduler.NativeFieldInfoPtr_nextId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "nextId");
			ServicePointScheduler.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "ID");
			ServicePointScheduler.NativeMethodInfoPtr_get_ServicePoint_Private_get_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667104);
			ServicePointScheduler.NativeMethodInfoPtr_set_ServicePoint_Private_set_Void_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667105);
			ServicePointScheduler.NativeMethodInfoPtr_get_MaxIdleTime_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667106);
			ServicePointScheduler.NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667107);
			ServicePointScheduler.NativeMethodInfoPtr__ctor_Public_Void_ServicePoint_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667108);
			ServicePointScheduler.NativeMethodInfoPtr_Run_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667109);
			ServicePointScheduler.NativeMethodInfoPtr_RunScheduler_Private_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667110);
			ServicePointScheduler.NativeMethodInfoPtr_Cleanup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667111);
			ServicePointScheduler.NativeMethodInfoPtr_RunSchedulerIteration_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667112);
			ServicePointScheduler.NativeMethodInfoPtr_OperationCompleted_Private_Boolean_ConnectionGroup_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667113);
			ServicePointScheduler.NativeMethodInfoPtr_CloseIdleConnection_Private_Void_ConnectionGroup_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667114);
			ServicePointScheduler.NativeMethodInfoPtr_SchedulerIteration_Private_Boolean_ConnectionGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667115);
			ServicePointScheduler.NativeMethodInfoPtr_RemoveOperation_Private_Void_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667116);
			ServicePointScheduler.NativeMethodInfoPtr_RemoveIdleConnection_Private_Void_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667117);
			ServicePointScheduler.NativeMethodInfoPtr_FinalCleanup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667118);
			ServicePointScheduler.NativeMethodInfoPtr_SendRequest_Public_Void_WebOperation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667119);
			ServicePointScheduler.NativeMethodInfoPtr_CloseConnectionGroup_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667120);
			ServicePointScheduler.NativeMethodInfoPtr_GetConnectionGroup_Private_ConnectionGroup_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667121);
			ServicePointScheduler.NativeMethodInfoPtr_OnConnectionCreated_Private_Void_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667122);
			ServicePointScheduler.NativeMethodInfoPtr_OnConnectionClosed_Private_Void_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667123);
			ServicePointScheduler.NativeMethodInfoPtr_WaitAsync_Public_Static_Task_1_Boolean_Task_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667124);
			ServicePointScheduler.NativeMethodInfoPtr__Run_b__31_0_Private_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, 100667125);
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x0000257C File Offset: 0x0000077C
		public ServicePointScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x0009C360 File Offset: 0x0009A560
		// (set) Token: 0x06001EDC RID: 7900 RVA: 0x0009C394 File Offset: 0x0009A594
		public unsafe ServicePoint field_Private_ServicePoint_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_field_Private_ServicePoint_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_field_Private_ServicePoint_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001EDD RID: 7901 RVA: 0x0009C3BC File Offset: 0x0009A5BC
		// (set) Token: 0x06001EDE RID: 7902 RVA: 0x0009C3E4 File Offset: 0x0009A5E4
		public unsafe int running
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_running);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_running)) = value;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x0009C408 File Offset: 0x0009A608
		// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x0009C430 File Offset: 0x0009A630
		public unsafe int maxIdleTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_maxIdleTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_maxIdleTime)) = value;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x0009C454 File Offset: 0x0009A654
		// (set) Token: 0x06001EE2 RID: 7906 RVA: 0x0009C488 File Offset: 0x0009A688
		public unsafe ServicePointScheduler.AsyncManualResetEvent schedulerEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_schedulerEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler.AsyncManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_schedulerEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x0009C4B0 File Offset: 0x0009A6B0
		// (set) Token: 0x06001EE4 RID: 7908 RVA: 0x0009C4E4 File Offset: 0x0009A6E4
		public unsafe ServicePointScheduler.ConnectionGroup defaultGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_defaultGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler.ConnectionGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_defaultGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x0009C50C File Offset: 0x0009A70C
		// (set) Token: 0x06001EE6 RID: 7910 RVA: 0x0009C540 File Offset: 0x0009A740
		public unsafe Dictionary<string, ServicePointScheduler.ConnectionGroup> groups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_groups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ServicePointScheduler.ConnectionGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_groups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06001EE7 RID: 7911 RVA: 0x0009C568 File Offset: 0x0009A768
		// (set) Token: 0x06001EE8 RID: 7912 RVA: 0x0009C59C File Offset: 0x0009A79C
		public unsafe LinkedList<ValueTuple<ServicePointScheduler.ConnectionGroup, WebOperation>> operations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_operations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<ValueTuple<ServicePointScheduler.ConnectionGroup, WebOperation>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_operations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x0009C5C4 File Offset: 0x0009A7C4
		// (set) Token: 0x06001EEA RID: 7914 RVA: 0x0009C5F8 File Offset: 0x0009A7F8
		public unsafe LinkedList<ValueTuple<ServicePointScheduler.ConnectionGroup, WebConnection, Task>> idleConnections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_idleConnections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<ValueTuple<ServicePointScheduler.ConnectionGroup, WebConnection, Task>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_idleConnections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x0009C620 File Offset: 0x0009A820
		// (set) Token: 0x06001EEC RID: 7916 RVA: 0x0009C648 File Offset: 0x0009A848
		public unsafe int currentConnections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_currentConnections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_currentConnections)) = value;
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x0009C66C File Offset: 0x0009A86C
		// (set) Token: 0x06001EEE RID: 7918 RVA: 0x0009C694 File Offset: 0x0009A894
		public unsafe int connectionLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_connectionLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_connectionLimit)) = value;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x0009C6B8 File Offset: 0x0009A8B8
		// (set) Token: 0x06001EF0 RID: 7920 RVA: 0x0009C6E0 File Offset: 0x0009A8E0
		public unsafe DateTime idleSince
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_idleSince);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_idleSince)) = value;
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x0009C704 File Offset: 0x0009A904
		// (set) Token: 0x06001EF2 RID: 7922 RVA: 0x0009C722 File Offset: 0x0009A922
		public unsafe static int nextId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ServicePointScheduler.NativeFieldInfoPtr_nextId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointScheduler.NativeFieldInfoPtr_nextId, (void*)(&value));
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x0009C734 File Offset: 0x0009A934
		// (set) Token: 0x06001EF4 RID: 7924 RVA: 0x0009C75C File Offset: 0x0009A95C
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x040018A8 RID: 6312
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ServicePoint_0;

		// Token: 0x040018A9 RID: 6313
		private static readonly IntPtr NativeFieldInfoPtr_running;

		// Token: 0x040018AA RID: 6314
		private static readonly IntPtr NativeFieldInfoPtr_maxIdleTime;

		// Token: 0x040018AB RID: 6315
		private static readonly IntPtr NativeFieldInfoPtr_schedulerEvent;

		// Token: 0x040018AC RID: 6316
		private static readonly IntPtr NativeFieldInfoPtr_defaultGroup;

		// Token: 0x040018AD RID: 6317
		private static readonly IntPtr NativeFieldInfoPtr_groups;

		// Token: 0x040018AE RID: 6318
		private static readonly IntPtr NativeFieldInfoPtr_operations;

		// Token: 0x040018AF RID: 6319
		private static readonly IntPtr NativeFieldInfoPtr_idleConnections;

		// Token: 0x040018B0 RID: 6320
		private static readonly IntPtr NativeFieldInfoPtr_currentConnections;

		// Token: 0x040018B1 RID: 6321
		private static readonly IntPtr NativeFieldInfoPtr_connectionLimit;

		// Token: 0x040018B2 RID: 6322
		private static readonly IntPtr NativeFieldInfoPtr_idleSince;

		// Token: 0x040018B3 RID: 6323
		private static readonly IntPtr NativeFieldInfoPtr_nextId;

		// Token: 0x040018B4 RID: 6324
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x040018B5 RID: 6325
		private static readonly IntPtr NativeMethodInfoPtr_get_ServicePoint_Private_get_ServicePoint_0;

		// Token: 0x040018B6 RID: 6326
		private static readonly IntPtr NativeMethodInfoPtr_set_ServicePoint_Private_set_Void_ServicePoint_0;

		// Token: 0x040018B7 RID: 6327
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxIdleTime_Public_get_Int32_0;

		// Token: 0x040018B8 RID: 6328
		private static readonly IntPtr NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0;

		// Token: 0x040018B9 RID: 6329
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ServicePoint_Int32_Int32_0;

		// Token: 0x040018BA RID: 6330
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Void_0;

		// Token: 0x040018BB RID: 6331
		private static readonly IntPtr NativeMethodInfoPtr_RunScheduler_Private_Task_0;

		// Token: 0x040018BC RID: 6332
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Private_Void_0;

		// Token: 0x040018BD RID: 6333
		private static readonly IntPtr NativeMethodInfoPtr_RunSchedulerIteration_Private_Void_0;

		// Token: 0x040018BE RID: 6334
		private static readonly IntPtr NativeMethodInfoPtr_OperationCompleted_Private_Boolean_ConnectionGroup_WebOperation_0;

		// Token: 0x040018BF RID: 6335
		private static readonly IntPtr NativeMethodInfoPtr_CloseIdleConnection_Private_Void_ConnectionGroup_WebConnection_0;

		// Token: 0x040018C0 RID: 6336
		private static readonly IntPtr NativeMethodInfoPtr_SchedulerIteration_Private_Boolean_ConnectionGroup_0;

		// Token: 0x040018C1 RID: 6337
		private static readonly IntPtr NativeMethodInfoPtr_RemoveOperation_Private_Void_WebOperation_0;

		// Token: 0x040018C2 RID: 6338
		private static readonly IntPtr NativeMethodInfoPtr_RemoveIdleConnection_Private_Void_WebConnection_0;

		// Token: 0x040018C3 RID: 6339
		private static readonly IntPtr NativeMethodInfoPtr_FinalCleanup_Private_Void_0;

		// Token: 0x040018C4 RID: 6340
		private static readonly IntPtr NativeMethodInfoPtr_SendRequest_Public_Void_WebOperation_String_0;

		// Token: 0x040018C5 RID: 6341
		private static readonly IntPtr NativeMethodInfoPtr_CloseConnectionGroup_Public_Boolean_String_0;

		// Token: 0x040018C6 RID: 6342
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectionGroup_Private_ConnectionGroup_String_0;

		// Token: 0x040018C7 RID: 6343
		private static readonly IntPtr NativeMethodInfoPtr_OnConnectionCreated_Private_Void_WebConnection_0;

		// Token: 0x040018C8 RID: 6344
		private static readonly IntPtr NativeMethodInfoPtr_OnConnectionClosed_Private_Void_WebConnection_0;

		// Token: 0x040018C9 RID: 6345
		private static readonly IntPtr NativeMethodInfoPtr_WaitAsync_Public_Static_Task_1_Boolean_Task_Int32_0;

		// Token: 0x040018CA RID: 6346
		private static readonly IntPtr NativeMethodInfoPtr__Run_b__31_0_Private_Task_0;

		// Token: 0x0200020C RID: 524
		public class ConnectionGroup : Object
		{
			// Token: 0x170009AB RID: 2475
			// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x0009C780 File Offset: 0x0009A980
			public unsafe ServicePointScheduler Scheduler
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_get_Scheduler_Public_get_ServicePointScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler>(intPtr3) : null;
				}
			}

			// Token: 0x06001EF6 RID: 7926 RVA: 0x0009C7D8 File Offset: 0x0009A9D8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 598838, RefRangeEnd = 598840, XrefRangeStart = 598818, XrefRangeEnd = 598838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConnectionGroup(ServicePointScheduler scheduler, string name)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr__ctor_Public_Void_ServicePointScheduler_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001EF7 RID: 7927 RVA: 0x0009C854 File Offset: 0x0009AA54
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598842, RefRangeEnd = 598843, XrefRangeStart = 598840, XrefRangeEnd = 598842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsEmpty()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001EF8 RID: 7928 RVA: 0x0009C8A4 File Offset: 0x0009AAA4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 598851, RefRangeEnd = 598853, XrefRangeStart = 598843, XrefRangeEnd = 598851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveConnection(WebConnection connection)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(connection);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_RemoveConnection_Public_Void_WebConnection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001EF9 RID: 7929 RVA: 0x0009C900 File Offset: 0x0009AB00
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 598863, RefRangeEnd = 598865, XrefRangeStart = 598853, XrefRangeEnd = 598863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Cleanup()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_Cleanup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001EFA RID: 7930 RVA: 0x0009C944 File Offset: 0x0009AB44
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598908, RefRangeEnd = 598909, XrefRangeStart = 598865, XrefRangeEnd = 598908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Close()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001EFB RID: 7931 RVA: 0x0009C988 File Offset: 0x0009AB88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598909, XrefRangeEnd = 598913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EnqueueOperation(WebOperation operation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_EnqueueOperation_Public_Void_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001EFC RID: 7932 RVA: 0x0009C9E4 File Offset: 0x0009ABE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598913, XrefRangeEnd = 598924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WebOperation GetNextOperation()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_GetNextOperation_Public_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebOperation>(intPtr3) : null;
			}

			// Token: 0x06001EFD RID: 7933 RVA: 0x0009CA3C File Offset: 0x0009AC3C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598947, RefRangeEnd = 598948, XrefRangeStart = 598924, XrefRangeEnd = 598947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WebConnection FindIdleConnection(WebOperation operation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_FindIdleConnection_Public_WebConnection_WebOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebConnection>(intPtr3) : null;
				}
			}

			// Token: 0x06001EFE RID: 7934 RVA: 0x0009CAAC File Offset: 0x0009ACAC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598956, RefRangeEnd = 598957, XrefRangeStart = 598948, XrefRangeEnd = 598956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<WebConnection, bool> CreateOrReuseConnection(WebOperation operation, bool force)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref force;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_CreateOrReuseConnection_Public_ValueTuple_2_WebConnection_Boolean_WebOperation_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<WebConnection, bool>(intPtr);
			}

			// Token: 0x06001EFF RID: 7935 RVA: 0x0009CB24 File Offset: 0x0009AD24
			// Note: this type is marked as 'beforefieldinit'.
			static ConnectionGroup()
			{
				Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "ConnectionGroup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr);
				ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_field_Private_ServicePointScheduler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, "<Scheduler>k__BackingField");
				ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, "<Name>k__BackingField");
				ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_nextId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, "nextId");
				ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, "ID");
				ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_connections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, "connections");
				ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, "queue");
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_get_Scheduler_Public_get_ServicePointScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667126);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr__ctor_Public_Void_ServicePointScheduler_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667127);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667128);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_RemoveConnection_Public_Void_WebConnection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667129);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_Cleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667130);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667131);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_EnqueueOperation_Public_Void_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667132);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_GetNextOperation_Public_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667133);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_FindIdleConnection_Public_WebConnection_WebOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667134);
				ServicePointScheduler.ConnectionGroup.NativeMethodInfoPtr_CreateOrReuseConnection_Public_ValueTuple_2_WebConnection_Boolean_WebOperation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.ConnectionGroup>.NativeClassPtr, 100667135);
			}

			// Token: 0x06001F00 RID: 7936 RVA: 0x0000257C File Offset: 0x0000077C
			public ConnectionGroup(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170009A5 RID: 2469
			// (get) Token: 0x06001F01 RID: 7937 RVA: 0x0009CC90 File Offset: 0x0009AE90
			// (set) Token: 0x06001F02 RID: 7938 RVA: 0x0009CCC4 File Offset: 0x0009AEC4
			public unsafe ServicePointScheduler field_Private_ServicePointScheduler_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_field_Private_ServicePointScheduler_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_field_Private_ServicePointScheduler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009A6 RID: 2470
			// (get) Token: 0x06001F03 RID: 7939 RVA: 0x0009CCEC File Offset: 0x0009AEEC
			// (set) Token: 0x06001F04 RID: 7940 RVA: 0x0009CD15 File Offset: 0x0009AF15
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170009A7 RID: 2471
			// (get) Token: 0x06001F05 RID: 7941 RVA: 0x0009CD3C File Offset: 0x0009AF3C
			// (set) Token: 0x06001F06 RID: 7942 RVA: 0x0009CD5A File Offset: 0x0009AF5A
			public unsafe static int nextId
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_nextId, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_nextId, (void*)(&value));
				}
			}

			// Token: 0x170009A8 RID: 2472
			// (get) Token: 0x06001F07 RID: 7943 RVA: 0x0009CD6C File Offset: 0x0009AF6C
			// (set) Token: 0x06001F08 RID: 7944 RVA: 0x0009CD94 File Offset: 0x0009AF94
			public unsafe int ID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_ID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_ID)) = value;
				}
			}

			// Token: 0x170009A9 RID: 2473
			// (get) Token: 0x06001F09 RID: 7945 RVA: 0x0009CDB8 File Offset: 0x0009AFB8
			// (set) Token: 0x06001F0A RID: 7946 RVA: 0x0009CDEC File Offset: 0x0009AFEC
			public unsafe LinkedList<WebConnection> connections
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_connections);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<WebConnection>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_connections), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009AA RID: 2474
			// (get) Token: 0x06001F0B RID: 7947 RVA: 0x0009CE14 File Offset: 0x0009B014
			// (set) Token: 0x06001F0C RID: 7948 RVA: 0x0009CE48 File Offset: 0x0009B048
			public unsafe LinkedList<WebOperation> queue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_queue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<WebOperation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.ConnectionGroup.NativeFieldInfoPtr_queue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040018CB RID: 6347
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ServicePointScheduler_0;

			// Token: 0x040018CC RID: 6348
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x040018CD RID: 6349
			private static readonly IntPtr NativeFieldInfoPtr_nextId;

			// Token: 0x040018CE RID: 6350
			private static readonly IntPtr NativeFieldInfoPtr_ID;

			// Token: 0x040018CF RID: 6351
			private static readonly IntPtr NativeFieldInfoPtr_connections;

			// Token: 0x040018D0 RID: 6352
			private static readonly IntPtr NativeFieldInfoPtr_queue;

			// Token: 0x040018D1 RID: 6353
			private static readonly IntPtr NativeMethodInfoPtr_get_Scheduler_Public_get_ServicePointScheduler_0;

			// Token: 0x040018D2 RID: 6354
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ServicePointScheduler_String_0;

			// Token: 0x040018D3 RID: 6355
			private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Boolean_0;

			// Token: 0x040018D4 RID: 6356
			private static readonly IntPtr NativeMethodInfoPtr_RemoveConnection_Public_Void_WebConnection_0;

			// Token: 0x040018D5 RID: 6357
			private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Void_0;

			// Token: 0x040018D6 RID: 6358
			private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

			// Token: 0x040018D7 RID: 6359
			private static readonly IntPtr NativeMethodInfoPtr_EnqueueOperation_Public_Void_WebOperation_0;

			// Token: 0x040018D8 RID: 6360
			private static readonly IntPtr NativeMethodInfoPtr_GetNextOperation_Public_WebOperation_0;

			// Token: 0x040018D9 RID: 6361
			private static readonly IntPtr NativeMethodInfoPtr_FindIdleConnection_Public_WebConnection_WebOperation_0;

			// Token: 0x040018DA RID: 6362
			private static readonly IntPtr NativeMethodInfoPtr_CreateOrReuseConnection_Public_ValueTuple_2_WebConnection_Boolean_WebOperation_Boolean_0;
		}

		// Token: 0x0200020D RID: 525
		public class AsyncManualResetEvent : Object
		{
			// Token: 0x06001F0D RID: 7949 RVA: 0x0009CE70 File Offset: 0x0009B070
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598964, XrefRangeEnd = 598980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<bool> WaitAsync(int millisecondTimeout)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref millisecondTimeout;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr_WaitAsync_Public_Task_1_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
				}
			}

			// Token: 0x06001F0E RID: 7950 RVA: 0x0009CED8 File Offset: 0x0009B0D8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 599020, RefRangeEnd = 599022, XrefRangeStart = 598980, XrefRangeEnd = 599020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr_Set_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F0F RID: 7951 RVA: 0x0009CF1C File Offset: 0x0009B11C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599022, XrefRangeEnd = 599033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F10 RID: 7952 RVA: 0x0009CF60 File Offset: 0x0009B160
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599033, XrefRangeEnd = 599043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AsyncManualResetEvent(bool state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001F11 RID: 7953 RVA: 0x0009CFC0 File Offset: 0x0009B1C0
			// Note: this type is marked as 'beforefieldinit'.
			static AsyncManualResetEvent()
			{
				Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "AsyncManualResetEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr);
				ServicePointScheduler.AsyncManualResetEvent.NativeFieldInfoPtr_m_tcs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr, "m_tcs");
				ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr_WaitAsync_Public_Task_1_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr, 100667136);
				ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr_Set_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr, 100667137);
				ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr, 100667138);
				ServicePointScheduler.AsyncManualResetEvent.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr, 100667139);
			}

			// Token: 0x06001F12 RID: 7954 RVA: 0x0000257C File Offset: 0x0000077C
			public AsyncManualResetEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170009AC RID: 2476
			// (get) Token: 0x06001F13 RID: 7955 RVA: 0x0009D050 File Offset: 0x0009B250
			// (set) Token: 0x06001F14 RID: 7956 RVA: 0x0009D084 File Offset: 0x0009B284
			public unsafe TaskCompletionSource<bool> m_tcs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.AsyncManualResetEvent.NativeFieldInfoPtr_m_tcs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler.AsyncManualResetEvent.NativeFieldInfoPtr_m_tcs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040018DB RID: 6363
			private static readonly IntPtr NativeFieldInfoPtr_m_tcs;

			// Token: 0x040018DC RID: 6364
			private static readonly IntPtr NativeMethodInfoPtr_WaitAsync_Public_Task_1_Boolean_Int32_0;

			// Token: 0x040018DD RID: 6365
			private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_0;

			// Token: 0x040018DE RID: 6366
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

			// Token: 0x040018DF RID: 6367
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

			// Token: 0x0200020E RID: 526
			[ObfuscatedName("System.Net.ServicePointScheduler/AsyncManualResetEvent/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique : Object
			{
				// Token: 0x06001F15 RID: 7957 RVA: 0x0009D0AC File Offset: 0x0009B2AC
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001F16 RID: 7958 RVA: 0x0009D0F8 File Offset: 0x0009B2F8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598957, XrefRangeEnd = 598964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool _Set_b__4_0(Object s)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__Set_b__4_0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06001F17 RID: 7959 RVA: 0x0009D160 File Offset: 0x0009B360
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique()
				{
					Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr);
					ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, "<>9");
					ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, "<>9__4_0");
					ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, 100667141);
					ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__Set_b__4_0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, 100667142);
				}

				// Token: 0x06001F18 RID: 7960 RVA: 0x0000257C File Offset: 0x0000077C
				public ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170009AD RID: 2477
				// (get) Token: 0x06001F19 RID: 7961 RVA: 0x0009D1DC File Offset: 0x0009B3DC
				// (set) Token: 0x06001F1A RID: 7962 RVA: 0x0009D207 File Offset: 0x0009B407
				public unsafe static ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170009AE RID: 2478
				// (get) Token: 0x06001F1B RID: 7963 RVA: 0x0009D21C File Offset: 0x0009B41C
				// (set) Token: 0x06001F1C RID: 7964 RVA: 0x0009D247 File Offset: 0x0009B447
				public unsafe static Func<Object, bool> __9__4_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, bool>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ServicePointScheduler.AsyncManualResetEvent.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040018E0 RID: 6368
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040018E1 RID: 6369
				private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

				// Token: 0x040018E2 RID: 6370
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040018E3 RID: 6371
				private static readonly IntPtr NativeMethodInfoPtr__Set_b__4_0_Internal_Boolean_Object_0;
			}
		}

		// Token: 0x0200020F RID: 527
		[ObfuscatedName("System.Net.ServicePointScheduler/<RunScheduler>d__32")]
		public sealed class _RunScheduler_d__32 : ValueType
		{
			// Token: 0x06001F1D RID: 7965 RVA: 0x0009D25C File Offset: 0x0009B45C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599043, XrefRangeEnd = 599162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler._RunScheduler_d__32.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F1E RID: 7966 RVA: 0x0009D2A4 File Offset: 0x0009B4A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599162, XrefRangeEnd = 599166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler._RunScheduler_d__32.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001F1F RID: 7967 RVA: 0x0009D304 File Offset: 0x0009B504
			// Note: this type is marked as 'beforefieldinit'.
			static _RunScheduler_d__32()
			{
				Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "<RunScheduler>d__32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr);
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<>1__state");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<>t__builder");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr_field_Public_ServicePointScheduler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<>4__this");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__operationArray_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<operationArray>5__2");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__idleArray_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<idleArray>5__3");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__taskList_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<taskList>5__4");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__schedulerTask_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<schedulerTask>5__5");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__finalCleanup_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<finalCleanup>5__6");
				ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, "<>u__1");
				ServicePointScheduler._RunScheduler_d__32.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, 100667143);
				ServicePointScheduler._RunScheduler_d__32.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr, 100667144);
			}

			// Token: 0x06001F20 RID: 7968 RVA: 0x000042F3 File Offset: 0x000024F3
			public _RunScheduler_d__32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001F21 RID: 7969 RVA: 0x0009D40B File Offset: 0x0009B60B
			public _RunScheduler_d__32()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointScheduler._RunScheduler_d__32>.NativeClassPtr))
			{
			}

			// Token: 0x170009AF RID: 2479
			// (get) Token: 0x06001F22 RID: 7970 RVA: 0x0009D420 File Offset: 0x0009B620
			// (set) Token: 0x06001F23 RID: 7971 RVA: 0x0009D448 File Offset: 0x0009B648
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170009B0 RID: 2480
			// (get) Token: 0x06001F24 RID: 7972 RVA: 0x0009D46C File Offset: 0x0009B66C
			// (set) Token: 0x06001F25 RID: 7973 RVA: 0x0009D49E File Offset: 0x0009B69E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009B1 RID: 2481
			// (get) Token: 0x06001F26 RID: 7974 RVA: 0x0009D4D4 File Offset: 0x0009B6D4
			// (set) Token: 0x06001F27 RID: 7975 RVA: 0x0009D508 File Offset: 0x0009B708
			public unsafe ServicePointScheduler field_Public_ServicePointScheduler_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr_field_Public_ServicePointScheduler_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr_field_Public_ServicePointScheduler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009B2 RID: 2482
			// (get) Token: 0x06001F28 RID: 7976 RVA: 0x0009D530 File Offset: 0x0009B730
			// (set) Token: 0x06001F29 RID: 7977 RVA: 0x0009D564 File Offset: 0x0009B764
			public unsafe Il2CppReferenceArray<ValueTuple<ServicePointScheduler.ConnectionGroup, WebOperation>> _operationArray_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__operationArray_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ValueTuple<ServicePointScheduler.ConnectionGroup, WebOperation>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__operationArray_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009B3 RID: 2483
			// (get) Token: 0x06001F2A RID: 7978 RVA: 0x0009D58C File Offset: 0x0009B78C
			// (set) Token: 0x06001F2B RID: 7979 RVA: 0x0009D5C0 File Offset: 0x0009B7C0
			public unsafe Il2CppReferenceArray<ValueTuple<ServicePointScheduler.ConnectionGroup, WebConnection, Task>> _idleArray_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__idleArray_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ValueTuple<ServicePointScheduler.ConnectionGroup, WebConnection, Task>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__idleArray_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009B4 RID: 2484
			// (get) Token: 0x06001F2C RID: 7980 RVA: 0x0009D5E8 File Offset: 0x0009B7E8
			// (set) Token: 0x06001F2D RID: 7981 RVA: 0x0009D61C File Offset: 0x0009B81C
			public unsafe List<Task> _taskList_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__taskList_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__taskList_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009B5 RID: 2485
			// (get) Token: 0x06001F2E RID: 7982 RVA: 0x0009D644 File Offset: 0x0009B844
			// (set) Token: 0x06001F2F RID: 7983 RVA: 0x0009D678 File Offset: 0x0009B878
			public unsafe Task<bool> _schedulerTask_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__schedulerTask_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__schedulerTask_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009B6 RID: 2486
			// (get) Token: 0x06001F30 RID: 7984 RVA: 0x0009D6A0 File Offset: 0x0009B8A0
			// (set) Token: 0x06001F31 RID: 7985 RVA: 0x0009D6C8 File Offset: 0x0009B8C8
			public unsafe bool _finalCleanup_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__finalCleanup_5__6);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr__finalCleanup_5__6)) = value;
				}
			}

			// Token: 0x170009B7 RID: 2487
			// (get) Token: 0x06001F32 RID: 7986 RVA: 0x0009D6EC File Offset: 0x0009B8EC
			// (set) Token: 0x06001F33 RID: 7987 RVA: 0x0009D720 File Offset: 0x0009B920
			public unsafe ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._RunScheduler_d__32.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040018E4 RID: 6372
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040018E5 RID: 6373
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040018E6 RID: 6374
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ServicePointScheduler_0;

			// Token: 0x040018E7 RID: 6375
			private static readonly IntPtr NativeFieldInfoPtr__operationArray_5__2;

			// Token: 0x040018E8 RID: 6376
			private static readonly IntPtr NativeFieldInfoPtr__idleArray_5__3;

			// Token: 0x040018E9 RID: 6377
			private static readonly IntPtr NativeFieldInfoPtr__taskList_5__4;

			// Token: 0x040018EA RID: 6378
			private static readonly IntPtr NativeFieldInfoPtr__schedulerTask_5__5;

			// Token: 0x040018EB RID: 6379
			private static readonly IntPtr NativeFieldInfoPtr__finalCleanup_5__6;

			// Token: 0x040018EC RID: 6380
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040018ED RID: 6381
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040018EE RID: 6382
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000210 RID: 528
		[ObfuscatedName("System.Net.ServicePointScheduler/<WaitAsync>d__46")]
		public sealed class _WaitAsync_d__46 : ValueType
		{
			// Token: 0x06001F34 RID: 7988 RVA: 0x0009D748 File Offset: 0x0009B948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599166, XrefRangeEnd = 599206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler._WaitAsync_d__46.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F35 RID: 7989 RVA: 0x0009D790 File Offset: 0x0009B990
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599206, XrefRangeEnd = 599212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointScheduler._WaitAsync_d__46.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001F36 RID: 7990 RVA: 0x0009D7F0 File Offset: 0x0009B9F0
			// Note: this type is marked as 'beforefieldinit'.
			static _WaitAsync_d__46()
			{
				Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ServicePointScheduler>.NativeClassPtr, "<WaitAsync>d__46");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr);
				ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, "<>1__state");
				ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, "<>t__builder");
				ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_millisecondTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, "millisecondTimeout");
				ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_workerTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, "workerTask");
				ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr__cts_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, "<cts>5__2");
				ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr__timeoutTask_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, "<timeoutTask>5__3");
				ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, "<>u__1");
				ServicePointScheduler._WaitAsync_d__46.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, 100667145);
				ServicePointScheduler._WaitAsync_d__46.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr, 100667146);
			}

			// Token: 0x06001F37 RID: 7991 RVA: 0x000042F3 File Offset: 0x000024F3
			public _WaitAsync_d__46(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001F38 RID: 7992 RVA: 0x0009D8CF File Offset: 0x0009BACF
			public _WaitAsync_d__46()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointScheduler._WaitAsync_d__46>.NativeClassPtr))
			{
			}

			// Token: 0x170009B8 RID: 2488
			// (get) Token: 0x06001F39 RID: 7993 RVA: 0x0009D8E4 File Offset: 0x0009BAE4
			// (set) Token: 0x06001F3A RID: 7994 RVA: 0x0009D90C File Offset: 0x0009BB0C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170009B9 RID: 2489
			// (get) Token: 0x06001F3B RID: 7995 RVA: 0x0009D930 File Offset: 0x0009BB30
			// (set) Token: 0x06001F3C RID: 7996 RVA: 0x0009D964 File Offset: 0x0009BB64
			public unsafe AsyncTaskMethodBuilder<bool> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009BA RID: 2490
			// (get) Token: 0x06001F3D RID: 7997 RVA: 0x0009D98C File Offset: 0x0009BB8C
			// (set) Token: 0x06001F3E RID: 7998 RVA: 0x0009D9B4 File Offset: 0x0009BBB4
			public unsafe int millisecondTimeout
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_millisecondTimeout);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_millisecondTimeout)) = value;
				}
			}

			// Token: 0x170009BB RID: 2491
			// (get) Token: 0x06001F3F RID: 7999 RVA: 0x0009D9D8 File Offset: 0x0009BBD8
			// (set) Token: 0x06001F40 RID: 8000 RVA: 0x0009DA0C File Offset: 0x0009BC0C
			public unsafe Task workerTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_workerTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr_workerTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009BC RID: 2492
			// (get) Token: 0x06001F41 RID: 8001 RVA: 0x0009DA34 File Offset: 0x0009BC34
			// (set) Token: 0x06001F42 RID: 8002 RVA: 0x0009DA68 File Offset: 0x0009BC68
			public unsafe CancellationTokenSource _cts_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr__cts_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr__cts_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009BD RID: 2493
			// (get) Token: 0x06001F43 RID: 8003 RVA: 0x0009DA90 File Offset: 0x0009BC90
			// (set) Token: 0x06001F44 RID: 8004 RVA: 0x0009DAC4 File Offset: 0x0009BCC4
			public unsafe Task _timeoutTask_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr__timeoutTask_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr__timeoutTask_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009BE RID: 2494
			// (get) Token: 0x06001F45 RID: 8005 RVA: 0x0009DAEC File Offset: 0x0009BCEC
			// (set) Token: 0x06001F46 RID: 8006 RVA: 0x0009DB20 File Offset: 0x0009BD20
			public unsafe ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointScheduler._WaitAsync_d__46.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040018EF RID: 6383
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040018F0 RID: 6384
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040018F1 RID: 6385
			private static readonly IntPtr NativeFieldInfoPtr_millisecondTimeout;

			// Token: 0x040018F2 RID: 6386
			private static readonly IntPtr NativeFieldInfoPtr_workerTask;

			// Token: 0x040018F3 RID: 6387
			private static readonly IntPtr NativeFieldInfoPtr__cts_5__2;

			// Token: 0x040018F4 RID: 6388
			private static readonly IntPtr NativeFieldInfoPtr__timeoutTask_5__3;

			// Token: 0x040018F5 RID: 6389
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040018F6 RID: 6390
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040018F7 RID: 6391
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
