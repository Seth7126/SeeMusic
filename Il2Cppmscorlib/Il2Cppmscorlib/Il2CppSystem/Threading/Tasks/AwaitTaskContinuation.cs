using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000320 RID: 800
	public class AwaitTaskContinuation : TaskContinuation
	{
		// Token: 0x06002614 RID: 9748 RVA: 0x000D9960 File Offset: 0x000D7B60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1301798, RefRangeEnd = 1301801, XrefRangeStart = 1301791, XrefRangeEnd = 1301798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AwaitTaskContinuation(Action action, bool flowExecutionContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flowExecutionContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000D99D8 File Offset: 0x000D7BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301801, XrefRangeEnd = 1301806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task CreateTask(Action<Object> action, Object state, TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_CreateTask_Protected_Task_Action_1_Object_Object_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000D9A78 File Offset: 0x000D7C78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301806, XrefRangeEnd = 1301814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Run(Task ignored, bool canInlineContinuationTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ignored);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canInlineContinuationTask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AwaitTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Void_Task_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002617 RID: 9751 RVA: 0x000D9AF0 File Offset: 0x000D7CF0
		public unsafe static bool IsValidLocationForInlining
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1301824, RefRangeEnd = 1301827, XrefRangeStart = 1301814, XrefRangeEnd = 1301824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_get_IsValidLocationForInlining_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000D9B34 File Offset: 0x000D7D34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301827, XrefRangeEnd = 1301833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Threading_IThreadPoolWorkItem_ExecuteWorkItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x000D9B78 File Offset: 0x000D7D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301833, XrefRangeEnd = 1301837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeAction(Object state)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_InvokeAction_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x000D9BC4 File Offset: 0x000D7DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301837, XrefRangeEnd = 1301848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextCallback GetInvokeActionCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_GetInvokeActionCallback_Protected_Static_ContextCallback_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr3) : null;
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x000D9C0C File Offset: 0x000D7E0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1301856, RefRangeEnd = 1301859, XrefRangeStart = 1301848, XrefRangeEnd = 1301856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunCallback(ContextCallback callback, Object state, ref Task currentTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(currentTask);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_RunCallback_Protected_Void_ContextCallback_Object_byref_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			currentTask = ((intPtr4 == 0) ? null : new Task(intPtr4));
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x000D9CB8 File Offset: 0x000D7EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301859, XrefRangeEnd = 1301869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RunOrScheduleAction(Action action, bool allowInlining, ref Task currentTask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowInlining;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(currentTask);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_RunOrScheduleAction_Internal_Static_Void_Action_Boolean_byref_Task_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			currentTask = ((intPtr4 == 0) ? null : new Task(intPtr4));
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000D9D50 File Offset: 0x000D7F50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1301877, RefRangeEnd = 1301879, XrefRangeStart = 1301869, XrefRangeEnd = 1301877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnsafeScheduleAction(Action action)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_UnsafeScheduleAction_Internal_Static_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x000D9D9C File Offset: 0x000D7F9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1301883, RefRangeEnd = 1301886, XrefRangeStart = 1301879, XrefRangeEnd = 1301883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowAsyncIfNecessary(Exception exc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_ThrowAsyncIfNecessary_Protected_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x000D9DE8 File Offset: 0x000D7FE8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MarkAborted(ThreadAbortException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AwaitTaskContinuation.NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000D9E44 File Offset: 0x000D8044
		// Note: this type is marked as 'beforefieldinit'.
		static AwaitTaskContinuation()
		{
			Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "AwaitTaskContinuation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr);
			AwaitTaskContinuation.NativeFieldInfoPtr_m_capturedContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, "m_capturedContext");
			AwaitTaskContinuation.NativeFieldInfoPtr_m_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, "m_action");
			AwaitTaskContinuation.NativeFieldInfoPtr_s_invokeActionCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, "s_invokeActionCallback");
			AwaitTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668803);
			AwaitTaskContinuation.NativeMethodInfoPtr_CreateTask_Protected_Task_Action_1_Object_Object_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668804);
			AwaitTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Void_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668805);
			AwaitTaskContinuation.NativeMethodInfoPtr_get_IsValidLocationForInlining_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668806);
			AwaitTaskContinuation.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668807);
			AwaitTaskContinuation.NativeMethodInfoPtr_InvokeAction_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668808);
			AwaitTaskContinuation.NativeMethodInfoPtr_GetInvokeActionCallback_Protected_Static_ContextCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668809);
			AwaitTaskContinuation.NativeMethodInfoPtr_RunCallback_Protected_Void_ContextCallback_Object_byref_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668810);
			AwaitTaskContinuation.NativeMethodInfoPtr_RunOrScheduleAction_Internal_Static_Void_Action_Boolean_byref_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668811);
			AwaitTaskContinuation.NativeMethodInfoPtr_UnsafeScheduleAction_Internal_Static_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668812);
			AwaitTaskContinuation.NativeMethodInfoPtr_ThrowAsyncIfNecessary_Protected_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668813);
			AwaitTaskContinuation.NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AwaitTaskContinuation>.NativeClassPtr, 100668814);
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x000D9064 File Offset: 0x000D7264
		public AwaitTaskContinuation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002622 RID: 9762 RVA: 0x000D9FA0 File Offset: 0x000D81A0
		// (set) Token: 0x06002623 RID: 9763 RVA: 0x000D9FD4 File Offset: 0x000D81D4
		public unsafe ExecutionContext m_capturedContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AwaitTaskContinuation.NativeFieldInfoPtr_m_capturedContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AwaitTaskContinuation.NativeFieldInfoPtr_m_capturedContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002624 RID: 9764 RVA: 0x000D9FFC File Offset: 0x000D81FC
		// (set) Token: 0x06002625 RID: 9765 RVA: 0x000DA030 File Offset: 0x000D8230
		public unsafe Action m_action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AwaitTaskContinuation.NativeFieldInfoPtr_m_action);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AwaitTaskContinuation.NativeFieldInfoPtr_m_action), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x000DA058 File Offset: 0x000D8258
		// (set) Token: 0x06002627 RID: 9767 RVA: 0x000DA083 File Offset: 0x000D8283
		public unsafe static ContextCallback s_invokeActionCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AwaitTaskContinuation.NativeFieldInfoPtr_s_invokeActionCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AwaitTaskContinuation.NativeFieldInfoPtr_s_invokeActionCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022BB RID: 8891
		private static readonly IntPtr NativeFieldInfoPtr_m_capturedContext;

		// Token: 0x040022BC RID: 8892
		private static readonly IntPtr NativeFieldInfoPtr_m_action;

		// Token: 0x040022BD RID: 8893
		private static readonly IntPtr NativeFieldInfoPtr_s_invokeActionCallback;

		// Token: 0x040022BE RID: 8894
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_Boolean_0;

		// Token: 0x040022BF RID: 8895
		private static readonly IntPtr NativeMethodInfoPtr_CreateTask_Protected_Task_Action_1_Object_Object_TaskScheduler_0;

		// Token: 0x040022C0 RID: 8896
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Virtual_Void_Task_Boolean_0;

		// Token: 0x040022C1 RID: 8897
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValidLocationForInlining_Internal_Static_get_Boolean_0;

		// Token: 0x040022C2 RID: 8898
		private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0;

		// Token: 0x040022C3 RID: 8899
		private static readonly IntPtr NativeMethodInfoPtr_InvokeAction_Private_Static_Void_Object_0;

		// Token: 0x040022C4 RID: 8900
		private static readonly IntPtr NativeMethodInfoPtr_GetInvokeActionCallback_Protected_Static_ContextCallback_0;

		// Token: 0x040022C5 RID: 8901
		private static readonly IntPtr NativeMethodInfoPtr_RunCallback_Protected_Void_ContextCallback_Object_byref_Task_0;

		// Token: 0x040022C6 RID: 8902
		private static readonly IntPtr NativeMethodInfoPtr_RunOrScheduleAction_Internal_Static_Void_Action_Boolean_byref_Task_0;

		// Token: 0x040022C7 RID: 8903
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeScheduleAction_Internal_Static_Void_Action_0;

		// Token: 0x040022C8 RID: 8904
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAsyncIfNecessary_Protected_Static_Void_Exception_0;

		// Token: 0x040022C9 RID: 8905
		private static readonly IntPtr NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0;
	}
}
