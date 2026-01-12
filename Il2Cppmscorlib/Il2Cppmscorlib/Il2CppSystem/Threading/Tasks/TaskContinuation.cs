using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200031A RID: 794
	public class TaskContinuation : Object
	{
		// Token: 0x060025E5 RID: 9701 RVA: 0x000D8D38 File Offset: 0x000D6F38
		[CallerCount(0)]
		public unsafe virtual void Run(Task completedTask, bool bCanInlineContinuationTask)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskContinuation.NativeMethodInfoPtr_Run_Internal_Abstract_Virtual_New_Void_Task_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x000D8DB0 File Offset: 0x000D6FB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301682, RefRangeEnd = 1301683, XrefRangeStart = 1301671, XrefRangeEnd = 1301682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InlineIfPossibleOrElseQueue(Task task, bool needsProtection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsProtection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskContinuation.NativeMethodInfoPtr_InlineIfPossibleOrElseQueue_Protected_Static_Void_Task_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000D8E10 File Offset: 0x000D7010
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskContinuation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskContinuation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskContinuation.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x000D8E5C File Offset: 0x000D705C
		// Note: this type is marked as 'beforefieldinit'.
		static TaskContinuation()
		{
			Il2CppClassPointerStore<TaskContinuation>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskContinuation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskContinuation>.NativeClassPtr);
			TaskContinuation.NativeMethodInfoPtr_Run_Internal_Abstract_Virtual_New_Void_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskContinuation>.NativeClassPtr, 100668785);
			TaskContinuation.NativeMethodInfoPtr_InlineIfPossibleOrElseQueue_Protected_Static_Void_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskContinuation>.NativeClassPtr, 100668786);
			TaskContinuation.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskContinuation>.NativeClassPtr, 100668787);
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskContinuation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040022A2 RID: 8866
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Abstract_Virtual_New_Void_Task_Boolean_0;

		// Token: 0x040022A3 RID: 8867
		private static readonly IntPtr NativeMethodInfoPtr_InlineIfPossibleOrElseQueue_Protected_Static_Void_Task_Boolean_0;

		// Token: 0x040022A4 RID: 8868
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
