using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Net
{
	// Token: 0x020001B9 RID: 441
	public class LazyAsyncResult : Object
	{
		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001935 RID: 6453 RVA: 0x00081BE8 File Offset: 0x0007FDE8
		public unsafe static LazyAsyncResult.ThreadContext CurrentThreadContext
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593475, XrefRangeEnd = 593487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_CurrentThreadContext_Private_Static_get_ThreadContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LazyAsyncResult.ThreadContext>(intPtr3) : null;
			}
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x00081C30 File Offset: 0x0007FE30
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 593496, RefRangeEnd = 593503, XrefRangeStart = 593487, XrefRangeEnd = 593496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LazyAsyncResult(Object myObject, Object myState, AsyncCallback myCallBack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(myObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myState);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myCallBack);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_AsyncCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x00081CC4 File Offset: 0x0007FEC4
		public unsafe Object AsyncObject
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_AsyncObject_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x00081D1C File Offset: 0x0007FF1C
		public unsafe virtual Object AsyncState
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x00081D74 File Offset: 0x0007FF74
		public unsafe AsyncCallback AsyncCallback
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_AsyncCallback_Protected_get_AsyncCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr3) : null;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x00081DCC File Offset: 0x0007FFCC
		public unsafe virtual WaitHandle AsyncWaitHandle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593503, XrefRangeEnd = 593507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr3) : null;
			}
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x00081E24 File Offset: 0x00080024
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593519, RefRangeEnd = 593521, XrefRangeStart = 593507, XrefRangeEnd = 593519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LazilyCreateEvent(out ManualResetEvent waitHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_LazilyCreateEvent_Private_Boolean_byref_ManualResetEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				waitHandle = ((intPtr4 == 0) ? null : new ManualResetEvent(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x00081EA4 File Offset: 0x000800A4
		public unsafe virtual bool CompletedSynchronously
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 593522, RefRangeEnd = 593525, XrefRangeStart = 593521, XrefRangeEnd = 593522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x00081EF4 File Offset: 0x000800F4
		public unsafe virtual bool IsCompleted
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 593526, RefRangeEnd = 593528, XrefRangeStart = 593525, XrefRangeEnd = 593526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x00081F44 File Offset: 0x00080144
		public unsafe bool InternalPeekCompleted
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 593528, RefRangeEnd = 593531, XrefRangeStart = 593528, XrefRangeEnd = 593528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_InternalPeekCompleted_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x00081F94 File Offset: 0x00080194
		// (set) Token: 0x06001940 RID: 6464 RVA: 0x00081FE4 File Offset: 0x000801E4
		public unsafe bool EndCalled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_get_EndCalled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_set_EndCalled_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x00082038 File Offset: 0x00080238
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 593544, RefRangeEnd = 593548, XrefRangeStart = 593531, XrefRangeEnd = 593544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProtectedInvokeCallback(Object result, IntPtr userToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userToken;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_ProtectedInvokeCallback_Protected_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x000820A4 File Offset: 0x000802A4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 593551, RefRangeEnd = 593556, XrefRangeStart = 593548, XrefRangeEnd = 593551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeCallback(Object result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_InvokeCallback_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00082100 File Offset: 0x00080300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 593559, RefRangeEnd = 593560, XrefRangeStart = 593556, XrefRangeEnd = 593559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_InvokeCallback_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x00082144 File Offset: 0x00080344
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593581, RefRangeEnd = 593583, XrefRangeStart = 593560, XrefRangeEnd = 593581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Complete(IntPtr userToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref userToken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LazyAsyncResult.NativeMethodInfoPtr_Complete_Protected_Virtual_New_Void_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x000821A4 File Offset: 0x000803A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593583, XrefRangeEnd = 593584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WorkerThreadComplete(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_WorkerThreadComplete_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00082200 File Offset: 0x00080400
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LazyAsyncResult.NativeMethodInfoPtr_Cleanup_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00082250 File Offset: 0x00080450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593585, RefRangeEnd = 593587, XrefRangeStart = 593584, XrefRangeEnd = 593585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object InternalWaitForCompletion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_InternalWaitForCompletion_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x000822A8 File Offset: 0x000804A8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 593605, RefRangeEnd = 593611, XrefRangeStart = 593587, XrefRangeEnd = 593605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object WaitForCompletion(bool snap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref snap;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.NativeMethodInfoPtr_WaitForCompletion_Private_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x00082310 File Offset: 0x00080510
		// Note: this type is marked as 'beforefieldinit'.
		static LazyAsyncResult()
		{
			Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "LazyAsyncResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr);
			LazyAsyncResult.NativeFieldInfoPtr_t_ThreadContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "t_ThreadContext");
			LazyAsyncResult.NativeFieldInfoPtr_m_AsyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_AsyncObject");
			LazyAsyncResult.NativeFieldInfoPtr_m_AsyncState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_AsyncState");
			LazyAsyncResult.NativeFieldInfoPtr_m_AsyncCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_AsyncCallback");
			LazyAsyncResult.NativeFieldInfoPtr_m_Result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_Result");
			LazyAsyncResult.NativeFieldInfoPtr_m_IntCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_IntCompleted");
			LazyAsyncResult.NativeFieldInfoPtr_m_EndCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_EndCalled");
			LazyAsyncResult.NativeFieldInfoPtr_m_UserEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_UserEvent");
			LazyAsyncResult.NativeFieldInfoPtr_m_Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "m_Event");
			LazyAsyncResult.NativeMethodInfoPtr_get_CurrentThreadContext_Private_Static_get_ThreadContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666547);
			LazyAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_AsyncCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666548);
			LazyAsyncResult.NativeMethodInfoPtr_get_AsyncObject_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666549);
			LazyAsyncResult.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666550);
			LazyAsyncResult.NativeMethodInfoPtr_get_AsyncCallback_Protected_get_AsyncCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666551);
			LazyAsyncResult.NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666552);
			LazyAsyncResult.NativeMethodInfoPtr_LazilyCreateEvent_Private_Boolean_byref_ManualResetEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666553);
			LazyAsyncResult.NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666554);
			LazyAsyncResult.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666555);
			LazyAsyncResult.NativeMethodInfoPtr_get_InternalPeekCompleted_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666556);
			LazyAsyncResult.NativeMethodInfoPtr_get_EndCalled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666557);
			LazyAsyncResult.NativeMethodInfoPtr_set_EndCalled_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666558);
			LazyAsyncResult.NativeMethodInfoPtr_ProtectedInvokeCallback_Protected_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666559);
			LazyAsyncResult.NativeMethodInfoPtr_InvokeCallback_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666560);
			LazyAsyncResult.NativeMethodInfoPtr_InvokeCallback_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666561);
			LazyAsyncResult.NativeMethodInfoPtr_Complete_Protected_Virtual_New_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666562);
			LazyAsyncResult.NativeMethodInfoPtr_WorkerThreadComplete_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666563);
			LazyAsyncResult.NativeMethodInfoPtr_Cleanup_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666564);
			LazyAsyncResult.NativeMethodInfoPtr_InternalWaitForCompletion_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666565);
			LazyAsyncResult.NativeMethodInfoPtr_WaitForCompletion_Private_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, 100666566);
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x0000257C File Offset: 0x0000077C
		public LazyAsyncResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x00082584 File Offset: 0x00080784
		// (set) Token: 0x0600194C RID: 6476 RVA: 0x000825AF File Offset: 0x000807AF
		public unsafe static LazyAsyncResult.ThreadContext t_ThreadContext
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LazyAsyncResult.NativeFieldInfoPtr_t_ThreadContext, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyAsyncResult.ThreadContext>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LazyAsyncResult.NativeFieldInfoPtr_t_ThreadContext, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x000825C4 File Offset: 0x000807C4
		// (set) Token: 0x0600194E RID: 6478 RVA: 0x000825F8 File Offset: 0x000807F8
		public unsafe Object m_AsyncObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_AsyncObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_AsyncObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x00082620 File Offset: 0x00080820
		// (set) Token: 0x06001950 RID: 6480 RVA: 0x00082654 File Offset: 0x00080854
		public unsafe Object m_AsyncState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_AsyncState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_AsyncState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x0008267C File Offset: 0x0008087C
		// (set) Token: 0x06001952 RID: 6482 RVA: 0x000826B0 File Offset: 0x000808B0
		public unsafe AsyncCallback m_AsyncCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_AsyncCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_AsyncCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x000826D8 File Offset: 0x000808D8
		// (set) Token: 0x06001954 RID: 6484 RVA: 0x0008270C File Offset: 0x0008090C
		public unsafe Object m_Result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_Result);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_Result), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x00082734 File Offset: 0x00080934
		// (set) Token: 0x06001956 RID: 6486 RVA: 0x0008275C File Offset: 0x0008095C
		public unsafe int m_IntCompleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_IntCompleted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_IntCompleted)) = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x00082780 File Offset: 0x00080980
		// (set) Token: 0x06001958 RID: 6488 RVA: 0x000827A8 File Offset: 0x000809A8
		public unsafe bool m_EndCalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_EndCalled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_EndCalled)) = value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x000827CC File Offset: 0x000809CC
		// (set) Token: 0x0600195A RID: 6490 RVA: 0x000827F4 File Offset: 0x000809F4
		public unsafe bool m_UserEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_UserEvent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_UserEvent)) = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x00082818 File Offset: 0x00080A18
		// (set) Token: 0x0600195C RID: 6492 RVA: 0x0008284C File Offset: 0x00080A4C
		public unsafe Object m_Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.NativeFieldInfoPtr_m_Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014EA RID: 5354
		private static readonly IntPtr NativeFieldInfoPtr_t_ThreadContext;

		// Token: 0x040014EB RID: 5355
		private static readonly IntPtr NativeFieldInfoPtr_m_AsyncObject;

		// Token: 0x040014EC RID: 5356
		private static readonly IntPtr NativeFieldInfoPtr_m_AsyncState;

		// Token: 0x040014ED RID: 5357
		private static readonly IntPtr NativeFieldInfoPtr_m_AsyncCallback;

		// Token: 0x040014EE RID: 5358
		private static readonly IntPtr NativeFieldInfoPtr_m_Result;

		// Token: 0x040014EF RID: 5359
		private static readonly IntPtr NativeFieldInfoPtr_m_IntCompleted;

		// Token: 0x040014F0 RID: 5360
		private static readonly IntPtr NativeFieldInfoPtr_m_EndCalled;

		// Token: 0x040014F1 RID: 5361
		private static readonly IntPtr NativeFieldInfoPtr_m_UserEvent;

		// Token: 0x040014F2 RID: 5362
		private static readonly IntPtr NativeFieldInfoPtr_m_Event;

		// Token: 0x040014F3 RID: 5363
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentThreadContext_Private_Static_get_ThreadContext_0;

		// Token: 0x040014F4 RID: 5364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_AsyncCallback_0;

		// Token: 0x040014F5 RID: 5365
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncObject_Internal_get_Object_0;

		// Token: 0x040014F6 RID: 5366
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x040014F7 RID: 5367
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncCallback_Protected_get_AsyncCallback_0;

		// Token: 0x040014F8 RID: 5368
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncWaitHandle_Public_Virtual_Final_New_get_WaitHandle_0;

		// Token: 0x040014F9 RID: 5369
		private static readonly IntPtr NativeMethodInfoPtr_LazilyCreateEvent_Private_Boolean_byref_ManualResetEvent_0;

		// Token: 0x040014FA RID: 5370
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletedSynchronously_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040014FB RID: 5371
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040014FC RID: 5372
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalPeekCompleted_Internal_get_Boolean_0;

		// Token: 0x040014FD RID: 5373
		private static readonly IntPtr NativeMethodInfoPtr_get_EndCalled_Internal_get_Boolean_0;

		// Token: 0x040014FE RID: 5374
		private static readonly IntPtr NativeMethodInfoPtr_set_EndCalled_Internal_set_Void_Boolean_0;

		// Token: 0x040014FF RID: 5375
		private static readonly IntPtr NativeMethodInfoPtr_ProtectedInvokeCallback_Protected_Void_Object_IntPtr_0;

		// Token: 0x04001500 RID: 5376
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCallback_Internal_Void_Object_0;

		// Token: 0x04001501 RID: 5377
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCallback_Internal_Void_0;

		// Token: 0x04001502 RID: 5378
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Protected_Virtual_New_Void_IntPtr_0;

		// Token: 0x04001503 RID: 5379
		private static readonly IntPtr NativeMethodInfoPtr_WorkerThreadComplete_Private_Void_Object_0;

		// Token: 0x04001504 RID: 5380
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Protected_Virtual_New_Void_0;

		// Token: 0x04001505 RID: 5381
		private static readonly IntPtr NativeMethodInfoPtr_InternalWaitForCompletion_Internal_Object_0;

		// Token: 0x04001506 RID: 5382
		private static readonly IntPtr NativeMethodInfoPtr_WaitForCompletion_Private_Object_Boolean_0;

		// Token: 0x020001BA RID: 442
		public class ThreadContext : Object
		{
			// Token: 0x0600195D RID: 6493 RVA: 0x00082874 File Offset: 0x00080A74
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ThreadContext()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LazyAsyncResult.ThreadContext>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyAsyncResult.ThreadContext.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600195E RID: 6494 RVA: 0x000828C0 File Offset: 0x00080AC0
			// Note: this type is marked as 'beforefieldinit'.
			static ThreadContext()
			{
				Il2CppClassPointerStore<LazyAsyncResult.ThreadContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LazyAsyncResult>.NativeClassPtr, "ThreadContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LazyAsyncResult.ThreadContext>.NativeClassPtr);
				LazyAsyncResult.ThreadContext.NativeFieldInfoPtr_m_NestedIOCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyAsyncResult.ThreadContext>.NativeClassPtr, "m_NestedIOCount");
				LazyAsyncResult.ThreadContext.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyAsyncResult.ThreadContext>.NativeClassPtr, 100666567);
			}

			// Token: 0x0600195F RID: 6495 RVA: 0x0000257C File Offset: 0x0000077C
			public ThreadContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000797 RID: 1943
			// (get) Token: 0x06001960 RID: 6496 RVA: 0x00082914 File Offset: 0x00080B14
			// (set) Token: 0x06001961 RID: 6497 RVA: 0x0008293C File Offset: 0x00080B3C
			public unsafe int m_NestedIOCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.ThreadContext.NativeFieldInfoPtr_m_NestedIOCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyAsyncResult.ThreadContext.NativeFieldInfoPtr_m_NestedIOCount)) = value;
				}
			}

			// Token: 0x04001507 RID: 5383
			private static readonly IntPtr NativeFieldInfoPtr_m_NestedIOCount;

			// Token: 0x04001508 RID: 5384
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
