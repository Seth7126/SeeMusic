using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200059A RID: 1434
	public sealed class AsyncMethodBuilderCore : ValueType
	{
		// Token: 0x06004425 RID: 17445 RVA: 0x0016F8D8 File Offset: 0x0016DAD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1338156, RefRangeEnd = 1338158, XrefRangeStart = 1338140, XrefRangeEnd = 1338156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.NativeMethodInfoPtr_SetStateMachine_Public_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x0016F938 File Offset: 0x0016DB38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1338195, RefRangeEnd = 1338198, XrefRangeStart = 1338158, XrefRangeEnd = 1338195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Action GetCompletionAction(Task taskForTracing, ref AsyncMethodBuilderCore.MoveNextRunner runnerToInitialize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taskForTracing);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(runnerToInitialize);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.NativeMethodInfoPtr_GetCompletionAction_Internal_Action_Task_byref_MoveNextRunner_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			runnerToInitialize = ((intPtr4 == 0) ? null : new AsyncMethodBuilderCore.MoveNextRunner(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Action>(intPtr5) : null;
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x0016F9E4 File Offset: 0x0016DBE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1338226, RefRangeEnd = 1338228, XrefRangeStart = 1338198, XrefRangeEnd = 1338226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Action OutputAsyncCausalityEvents(Task innerTask, Action continuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.NativeMethodInfoPtr_OutputAsyncCausalityEvents_Private_Action_Task_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x0016FA70 File Offset: 0x0016DC70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1338248, RefRangeEnd = 1338251, XrefRangeStart = 1338228, XrefRangeEnd = 1338248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PostBoxInitialization(IAsyncStateMachine stateMachine, AsyncMethodBuilderCore.MoveNextRunner runner, Task builtTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(runner);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builtTask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.NativeMethodInfoPtr_PostBoxInitialization_Internal_Void_IAsyncStateMachine_MoveNextRunner_Task_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x0016FB00 File Offset: 0x0016DD00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1338293, RefRangeEnd = 1338299, XrefRangeStart = 1338251, XrefRangeEnd = 1338293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowAsync(Exception exception, SynchronizationContext targetContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.NativeMethodInfoPtr_ThrowAsync_Internal_Static_Void_Exception_SynchronizationContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x0016FB64 File Offset: 0x0016DD64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338299, XrefRangeEnd = 1338315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Action CreateContinuationWrapper(Action continuation, Action invokeAction, Task innerTask = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(invokeAction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerTask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.NativeMethodInfoPtr_CreateContinuationWrapper_Internal_Static_Action_Action_Action_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x0016FBF4 File Offset: 0x0016DDF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338315, XrefRangeEnd = 1338317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task TryGetContinuationTask(Action action)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.NativeMethodInfoPtr_TryGetContinuationTask_Internal_Static_Task_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x0016FC54 File Offset: 0x0016DE54
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncMethodBuilderCore()
		{
			Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "AsyncMethodBuilderCore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr);
			AsyncMethodBuilderCore.NativeFieldInfoPtr_m_stateMachine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, "m_stateMachine");
			AsyncMethodBuilderCore.NativeFieldInfoPtr_m_defaultContextAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, "m_defaultContextAction");
			AsyncMethodBuilderCore.NativeMethodInfoPtr_SetStateMachine_Public_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, 100672325);
			AsyncMethodBuilderCore.NativeMethodInfoPtr_GetCompletionAction_Internal_Action_Task_byref_MoveNextRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, 100672326);
			AsyncMethodBuilderCore.NativeMethodInfoPtr_OutputAsyncCausalityEvents_Private_Action_Task_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, 100672327);
			AsyncMethodBuilderCore.NativeMethodInfoPtr_PostBoxInitialization_Internal_Void_IAsyncStateMachine_MoveNextRunner_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, 100672328);
			AsyncMethodBuilderCore.NativeMethodInfoPtr_ThrowAsync_Internal_Static_Void_Exception_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, 100672329);
			AsyncMethodBuilderCore.NativeMethodInfoPtr_CreateContinuationWrapper_Internal_Static_Action_Action_Action_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, 100672330);
			AsyncMethodBuilderCore.NativeMethodInfoPtr_TryGetContinuationTask_Internal_Static_Task_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, 100672331);
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x00007B0B File Offset: 0x00005D0B
		public AsyncMethodBuilderCore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x0016FD38 File Offset: 0x0016DF38
		public AsyncMethodBuilderCore()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr))
		{
		}

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x0600442F RID: 17455 RVA: 0x0016FD4C File Offset: 0x0016DF4C
		// (set) Token: 0x06004430 RID: 17456 RVA: 0x0016FD80 File Offset: 0x0016DF80
		public unsafe IAsyncStateMachine m_stateMachine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.NativeFieldInfoPtr_m_stateMachine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAsyncStateMachine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.NativeFieldInfoPtr_m_stateMachine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06004431 RID: 17457 RVA: 0x0016FDA8 File Offset: 0x0016DFA8
		// (set) Token: 0x06004432 RID: 17458 RVA: 0x0016FDDC File Offset: 0x0016DFDC
		public unsafe Action m_defaultContextAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.NativeFieldInfoPtr_m_defaultContextAction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.NativeFieldInfoPtr_m_defaultContextAction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040038C9 RID: 14537
		private static readonly IntPtr NativeFieldInfoPtr_m_stateMachine;

		// Token: 0x040038CA RID: 14538
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultContextAction;

		// Token: 0x040038CB RID: 14539
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Public_Void_IAsyncStateMachine_0;

		// Token: 0x040038CC RID: 14540
		private static readonly IntPtr NativeMethodInfoPtr_GetCompletionAction_Internal_Action_Task_byref_MoveNextRunner_0;

		// Token: 0x040038CD RID: 14541
		private static readonly IntPtr NativeMethodInfoPtr_OutputAsyncCausalityEvents_Private_Action_Task_Action_0;

		// Token: 0x040038CE RID: 14542
		private static readonly IntPtr NativeMethodInfoPtr_PostBoxInitialization_Internal_Void_IAsyncStateMachine_MoveNextRunner_Task_0;

		// Token: 0x040038CF RID: 14543
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAsync_Internal_Static_Void_Exception_SynchronizationContext_0;

		// Token: 0x040038D0 RID: 14544
		private static readonly IntPtr NativeMethodInfoPtr_CreateContinuationWrapper_Internal_Static_Action_Action_Action_Task_0;

		// Token: 0x040038D1 RID: 14545
		private static readonly IntPtr NativeMethodInfoPtr_TryGetContinuationTask_Internal_Static_Task_Action_0;

		// Token: 0x0200059B RID: 1435
		public sealed class MoveNextRunner : Object
		{
			// Token: 0x06004433 RID: 17459 RVA: 0x0016FE04 File Offset: 0x0016E004
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MoveNextRunner(ExecutionContext context, IAsyncStateMachine stateMachine)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.MoveNextRunner.NativeMethodInfoPtr__ctor_Internal_Void_ExecutionContext_IAsyncStateMachine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004434 RID: 17460 RVA: 0x0016FE80 File Offset: 0x0016E080
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338059, XrefRangeEnd = 1338080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Run()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.MoveNextRunner.NativeMethodInfoPtr_Run_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004435 RID: 17461 RVA: 0x0016FEC4 File Offset: 0x0016E0C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338080, XrefRangeEnd = 1338090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void InvokeMoveNext(Object stateMachine)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.MoveNextRunner.NativeMethodInfoPtr_InvokeMoveNext_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004436 RID: 17462 RVA: 0x0016FF10 File Offset: 0x0016E110
			// Note: this type is marked as 'beforefieldinit'.
			static MoveNextRunner()
			{
				Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, "MoveNextRunner");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr);
				AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_m_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr, "m_context");
				AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_m_stateMachine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr, "m_stateMachine");
				AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_s_invokeMoveNext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr, "s_invokeMoveNext");
				AsyncMethodBuilderCore.MoveNextRunner.NativeMethodInfoPtr__ctor_Internal_Void_ExecutionContext_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr, 100672332);
				AsyncMethodBuilderCore.MoveNextRunner.NativeMethodInfoPtr_Run_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr, 100672333);
				AsyncMethodBuilderCore.MoveNextRunner.NativeMethodInfoPtr_InvokeMoveNext_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.MoveNextRunner>.NativeClassPtr, 100672334);
			}

			// Token: 0x06004437 RID: 17463 RVA: 0x0000215C File Offset: 0x0000035C
			public MoveNextRunner(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001028 RID: 4136
			// (get) Token: 0x06004438 RID: 17464 RVA: 0x0016FFB4 File Offset: 0x0016E1B4
			// (set) Token: 0x06004439 RID: 17465 RVA: 0x0016FFE8 File Offset: 0x0016E1E8
			public unsafe ExecutionContext m_context
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_m_context);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_m_context), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001029 RID: 4137
			// (get) Token: 0x0600443A RID: 17466 RVA: 0x00170010 File Offset: 0x0016E210
			// (set) Token: 0x0600443B RID: 17467 RVA: 0x00170044 File Offset: 0x0016E244
			public unsafe IAsyncStateMachine m_stateMachine
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_m_stateMachine);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAsyncStateMachine>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_m_stateMachine), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700102A RID: 4138
			// (get) Token: 0x0600443C RID: 17468 RVA: 0x0017006C File Offset: 0x0016E26C
			// (set) Token: 0x0600443D RID: 17469 RVA: 0x00170097 File Offset: 0x0016E297
			public unsafe static ContextCallback s_invokeMoveNext
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_s_invokeMoveNext, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AsyncMethodBuilderCore.MoveNextRunner.NativeFieldInfoPtr_s_invokeMoveNext, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040038D2 RID: 14546
			private static readonly IntPtr NativeFieldInfoPtr_m_context;

			// Token: 0x040038D3 RID: 14547
			private static readonly IntPtr NativeFieldInfoPtr_m_stateMachine;

			// Token: 0x040038D4 RID: 14548
			private static readonly IntPtr NativeFieldInfoPtr_s_invokeMoveNext;

			// Token: 0x040038D5 RID: 14549
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ExecutionContext_IAsyncStateMachine_0;

			// Token: 0x040038D6 RID: 14550
			private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Void_0;

			// Token: 0x040038D7 RID: 14551
			private static readonly IntPtr NativeMethodInfoPtr_InvokeMoveNext_Private_Static_Void_Object_0;
		}

		// Token: 0x0200059C RID: 1436
		public class ContinuationWrapper : Object
		{
			// Token: 0x0600443E RID: 17470 RVA: 0x001700AC File Offset: 0x0016E2AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338090, XrefRangeEnd = 1338097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContinuationWrapper(Action continuation, Action invokeAction, Task innerTask)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(invokeAction);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.ContinuationWrapper.NativeMethodInfoPtr__ctor_Internal_Void_Action_Action_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600443F RID: 17471 RVA: 0x00170140 File Offset: 0x0016E340
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338097, XrefRangeEnd = 1338098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.ContinuationWrapper.NativeMethodInfoPtr_Invoke_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004440 RID: 17472 RVA: 0x00170184 File Offset: 0x0016E384
			// Note: this type is marked as 'beforefieldinit'.
			static ContinuationWrapper()
			{
				Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, "ContinuationWrapper");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr);
				AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr, "m_continuation");
				AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_invokeAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr, "m_invokeAction");
				AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_innerTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr, "m_innerTask");
				AsyncMethodBuilderCore.ContinuationWrapper.NativeMethodInfoPtr__ctor_Internal_Void_Action_Action_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr, 100672335);
				AsyncMethodBuilderCore.ContinuationWrapper.NativeMethodInfoPtr_Invoke_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.ContinuationWrapper>.NativeClassPtr, 100672336);
			}

			// Token: 0x06004441 RID: 17473 RVA: 0x0000215C File Offset: 0x0000035C
			public ContinuationWrapper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700102B RID: 4139
			// (get) Token: 0x06004442 RID: 17474 RVA: 0x00170214 File Offset: 0x0016E414
			// (set) Token: 0x06004443 RID: 17475 RVA: 0x00170248 File Offset: 0x0016E448
			public unsafe Action m_continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700102C RID: 4140
			// (get) Token: 0x06004444 RID: 17476 RVA: 0x00170270 File Offset: 0x0016E470
			// (set) Token: 0x06004445 RID: 17477 RVA: 0x001702A4 File Offset: 0x0016E4A4
			public unsafe Action m_invokeAction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_invokeAction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_invokeAction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700102D RID: 4141
			// (get) Token: 0x06004446 RID: 17478 RVA: 0x001702CC File Offset: 0x0016E4CC
			// (set) Token: 0x06004447 RID: 17479 RVA: 0x00170300 File Offset: 0x0016E500
			public unsafe Task m_innerTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_innerTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ContinuationWrapper.NativeFieldInfoPtr_m_innerTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040038D8 RID: 14552
			private static readonly IntPtr NativeFieldInfoPtr_m_continuation;

			// Token: 0x040038D9 RID: 14553
			private static readonly IntPtr NativeFieldInfoPtr_m_invokeAction;

			// Token: 0x040038DA RID: 14554
			private static readonly IntPtr NativeFieldInfoPtr_m_innerTask;

			// Token: 0x040038DB RID: 14555
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_Action_Task_0;

			// Token: 0x040038DC RID: 14556
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Void_0;
		}

		// Token: 0x0200059D RID: 1437
		[ObfuscatedName("System.Runtime.CompilerServices.AsyncMethodBuilderCore/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTainAccoUnique : Object
		{
			// Token: 0x06004448 RID: 17480 RVA: 0x00170328 File Offset: 0x0016E528
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTainAccoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004449 RID: 17481 RVA: 0x00170374 File Offset: 0x0016E574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338098, XrefRangeEnd = 1338126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OutputAsyncCausalityEvents_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeMethodInfoPtr__OutputAsyncCausalityEvents_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600444A RID: 17482 RVA: 0x001703B8 File Offset: 0x0016E5B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTainAccoUnique()
			{
				Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique>.NativeClassPtr);
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeFieldInfoPtr_innerTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique>.NativeClassPtr, "innerTask");
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeFieldInfoPtr_continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique>.NativeClassPtr, "continuation");
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique>.NativeClassPtr, 100672337);
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeMethodInfoPtr__OutputAsyncCausalityEvents_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique>.NativeClassPtr, 100672338);
			}

			// Token: 0x0600444B RID: 17483 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedTainAccoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700102E RID: 4142
			// (get) Token: 0x0600444C RID: 17484 RVA: 0x00170434 File Offset: 0x0016E634
			// (set) Token: 0x0600444D RID: 17485 RVA: 0x00170468 File Offset: 0x0016E668
			public unsafe Task innerTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeFieldInfoPtr_innerTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeFieldInfoPtr_innerTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700102F RID: 4143
			// (get) Token: 0x0600444E RID: 17486 RVA: 0x00170490 File Offset: 0x0016E690
			// (set) Token: 0x0600444F RID: 17487 RVA: 0x001704C4 File Offset: 0x0016E6C4
			public unsafe Action continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeFieldInfoPtr_continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedTainAccoUnique.NativeFieldInfoPtr_continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040038DD RID: 14557
			private static readonly IntPtr NativeFieldInfoPtr_innerTask;

			// Token: 0x040038DE RID: 14558
			private static readonly IntPtr NativeFieldInfoPtr_continuation;

			// Token: 0x040038DF RID: 14559
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040038E0 RID: 14560
			private static readonly IntPtr NativeMethodInfoPtr__OutputAsyncCausalityEvents_b__0_Internal_Void_0;
		}

		// Token: 0x0200059E RID: 1438
		[ObfuscatedName("System.Runtime.CompilerServices.AsyncMethodBuilderCore/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObSeWaUnique : Object
		{
			// Token: 0x06004450 RID: 17488 RVA: 0x001704EC File Offset: 0x0016E6EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObSeWaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004451 RID: 17489 RVA: 0x00170538 File Offset: 0x0016E738
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338126, XrefRangeEnd = 1338133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ThrowAsync_b__7_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeMethodInfoPtr__ThrowAsync_b__7_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004452 RID: 17490 RVA: 0x00170594 File Offset: 0x0016E794
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338133, XrefRangeEnd = 1338140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ThrowAsync_b__7_1(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeMethodInfoPtr__ThrowAsync_b__7_1_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004453 RID: 17491 RVA: 0x001705F0 File Offset: 0x0016E7F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObSeWaUnique()
			{
				Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncMethodBuilderCore>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr);
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr, "<>9");
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr, "<>9__7_0");
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr, "<>9__7_1");
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr, 100672340);
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeMethodInfoPtr__ThrowAsync_b__7_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr, 100672341);
				AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeMethodInfoPtr__ThrowAsync_b__7_1_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>.NativeClassPtr, 100672342);
			}

			// Token: 0x06004454 RID: 17492 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObSeWaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001030 RID: 4144
			// (get) Token: 0x06004455 RID: 17493 RVA: 0x00170694 File Offset: 0x0016E894
			// (set) Token: 0x06004456 RID: 17494 RVA: 0x001706BF File Offset: 0x0016E8BF
			public unsafe static AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001031 RID: 4145
			// (get) Token: 0x06004457 RID: 17495 RVA: 0x001706D4 File Offset: 0x0016E8D4
			// (set) Token: 0x06004458 RID: 17496 RVA: 0x001706FF File Offset: 0x0016E8FF
			public unsafe static SendOrPostCallback __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SendOrPostCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001032 RID: 4146
			// (get) Token: 0x06004459 RID: 17497 RVA: 0x00170714 File Offset: 0x0016E914
			// (set) Token: 0x0600445A RID: 17498 RVA: 0x0017073F File Offset: 0x0016E93F
			public unsafe static WaitCallback __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AsyncMethodBuilderCore.ObjectCompilerGeneratedNPrivateSealedObSeWaUnique.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040038E1 RID: 14561
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040038E2 RID: 14562
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x040038E3 RID: 14563
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x040038E4 RID: 14564
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040038E5 RID: 14565
			private static readonly IntPtr NativeMethodInfoPtr__ThrowAsync_b__7_0_Internal_Void_Object_0;

			// Token: 0x040038E6 RID: 14566
			private static readonly IntPtr NativeMethodInfoPtr__ThrowAsync_b__7_1_Internal_Void_Object_0;
		}
	}
}
