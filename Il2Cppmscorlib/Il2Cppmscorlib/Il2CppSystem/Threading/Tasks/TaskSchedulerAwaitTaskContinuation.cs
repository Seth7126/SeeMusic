using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200031E RID: 798
	public sealed class TaskSchedulerAwaitTaskContinuation : AwaitTaskContinuation
	{
		// Token: 0x06002606 RID: 9734 RVA: 0x000D95F8 File Offset: 0x000D77F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskSchedulerAwaitTaskContinuation(TaskScheduler scheduler, Action action, bool flowExecutionContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flowExecutionContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskSchedulerAwaitTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_TaskScheduler_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x000D9688 File Offset: 0x000D7888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301739, XrefRangeEnd = 1301791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskSchedulerAwaitTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Final_Void_Task_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x000D96F4 File Offset: 0x000D78F4
		// Note: this type is marked as 'beforefieldinit'.
		static TaskSchedulerAwaitTaskContinuation()
		{
			Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskSchedulerAwaitTaskContinuation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation>.NativeClassPtr);
			TaskSchedulerAwaitTaskContinuation.NativeFieldInfoPtr_m_scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation>.NativeClassPtr, "m_scheduler");
			TaskSchedulerAwaitTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_TaskScheduler_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation>.NativeClassPtr, 100668798);
			TaskSchedulerAwaitTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Final_Void_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation>.NativeClassPtr, 100668799);
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x000D93C0 File Offset: 0x000D75C0
		public TaskSchedulerAwaitTaskContinuation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x000D9760 File Offset: 0x000D7960
		// (set) Token: 0x0600260B RID: 9739 RVA: 0x000D9794 File Offset: 0x000D7994
		public unsafe TaskScheduler m_scheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskSchedulerAwaitTaskContinuation.NativeFieldInfoPtr_m_scheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskSchedulerAwaitTaskContinuation.NativeFieldInfoPtr_m_scheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022B4 RID: 8884
		private static readonly IntPtr NativeFieldInfoPtr_m_scheduler;

		// Token: 0x040022B5 RID: 8885
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TaskScheduler_Action_Boolean_0;

		// Token: 0x040022B6 RID: 8886
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Virtual_Final_Void_Task_Boolean_0;

		// Token: 0x0200031F RID: 799
		[ObfuscatedName("System.Threading.Tasks.TaskSchedulerAwaitTaskContinuation/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique : Object
		{
			// Token: 0x0600260C RID: 9740 RVA: 0x000D97BC File Offset: 0x000D79BC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600260D RID: 9741 RVA: 0x000D9808 File Offset: 0x000D7A08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301735, XrefRangeEnd = 1301739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Run_b__2_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__Run_b__2_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600260E RID: 9742 RVA: 0x000D9864 File Offset: 0x000D7A64
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique()
			{
				Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr);
				TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, "<>9");
				TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, "<>9__2_0");
				TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, 100668801);
				TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeMethodInfoPtr__Run_b__2_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>.NativeClassPtr, 100668802);
			}

			// Token: 0x0600260F RID: 9743 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700079B RID: 1947
			// (get) Token: 0x06002610 RID: 9744 RVA: 0x000D98E0 File Offset: 0x000D7AE0
			// (set) Token: 0x06002611 RID: 9745 RVA: 0x000D990B File Offset: 0x000D7B0B
			public unsafe static TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700079C RID: 1948
			// (get) Token: 0x06002612 RID: 9746 RVA: 0x000D9920 File Offset: 0x000D7B20
			// (set) Token: 0x06002613 RID: 9747 RVA: 0x000D994B File Offset: 0x000D7B4B
			public unsafe static Action<Object> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TaskSchedulerAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObAc1ObUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040022B7 RID: 8887
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040022B8 RID: 8888
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040022B9 RID: 8889
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040022BA RID: 8890
			private static readonly IntPtr NativeMethodInfoPtr__Run_b__2_0_Internal_Void_Object_0;
		}
	}
}
