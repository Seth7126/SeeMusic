using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200031B RID: 795
	public class StandardTaskContinuation : TaskContinuation
	{
		// Token: 0x060025EA RID: 9706 RVA: 0x000D8EC8 File Offset: 0x000D70C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301683, XrefRangeEnd = 1301693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StandardTaskContinuation(Task task, TaskContinuationOptions options, TaskScheduler scheduler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandardTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_Task_TaskContinuationOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x000D8F58 File Offset: 0x000D7158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301693, XrefRangeEnd = 1301699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Run(Task completedTask, bool bCanInlineContinuationTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(completedTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCanInlineContinuationTask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StandardTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Void_Task_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x000D8FD0 File Offset: 0x000D71D0
		// Note: this type is marked as 'beforefieldinit'.
		static StandardTaskContinuation()
		{
			Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "StandardTaskContinuation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr);
			StandardTaskContinuation.NativeFieldInfoPtr_m_task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr, "m_task");
			StandardTaskContinuation.NativeFieldInfoPtr_m_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr, "m_options");
			StandardTaskContinuation.NativeFieldInfoPtr_m_taskScheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr, "m_taskScheduler");
			StandardTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_Task_TaskContinuationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr, 100668788);
			StandardTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Void_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandardTaskContinuation>.NativeClassPtr, 100668789);
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x000D9064 File Offset: 0x000D7264
		public StandardTaskContinuation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x000D9070 File Offset: 0x000D7270
		// (set) Token: 0x060025EF RID: 9711 RVA: 0x000D90A4 File Offset: 0x000D72A4
		public unsafe Task m_task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardTaskContinuation.NativeFieldInfoPtr_m_task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardTaskContinuation.NativeFieldInfoPtr_m_task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x000D90CC File Offset: 0x000D72CC
		// (set) Token: 0x060025F1 RID: 9713 RVA: 0x000D90F4 File Offset: 0x000D72F4
		public unsafe TaskContinuationOptions m_options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardTaskContinuation.NativeFieldInfoPtr_m_options);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardTaskContinuation.NativeFieldInfoPtr_m_options)) = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x000D9118 File Offset: 0x000D7318
		// (set) Token: 0x060025F3 RID: 9715 RVA: 0x000D914C File Offset: 0x000D734C
		public unsafe TaskScheduler m_taskScheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardTaskContinuation.NativeFieldInfoPtr_m_taskScheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StandardTaskContinuation.NativeFieldInfoPtr_m_taskScheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022A5 RID: 8869
		private static readonly IntPtr NativeFieldInfoPtr_m_task;

		// Token: 0x040022A6 RID: 8870
		private static readonly IntPtr NativeFieldInfoPtr_m_options;

		// Token: 0x040022A7 RID: 8871
		private static readonly IntPtr NativeFieldInfoPtr_m_taskScheduler;

		// Token: 0x040022A8 RID: 8872
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Task_TaskContinuationOptions_TaskScheduler_0;

		// Token: 0x040022A9 RID: 8873
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Virtual_Void_Task_Boolean_0;
	}
}
