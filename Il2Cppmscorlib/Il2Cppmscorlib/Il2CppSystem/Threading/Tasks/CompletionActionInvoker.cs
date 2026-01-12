using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200030C RID: 780
	public sealed class CompletionActionInvoker : Object
	{
		// Token: 0x0600259D RID: 9629 RVA: 0x000D78D8 File Offset: 0x000D5AD8
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompletionActionInvoker(ITaskCompletionAction action, Task completingTask)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompletionActionInvoker.NativeMethodInfoPtr__ctor_Internal_Void_ITaskCompletionAction_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x000D7954 File Offset: 0x000D5B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301406, XrefRangeEnd = 1301410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Threading_IThreadPoolWorkItem_ExecuteWorkItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompletionActionInvoker.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x000D7998 File Offset: 0x000D5B98
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkAborted(ThreadAbortException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompletionActionInvoker.NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x000D79F4 File Offset: 0x000D5BF4
		// Note: this type is marked as 'beforefieldinit'.
		static CompletionActionInvoker()
		{
			Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "CompletionActionInvoker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr);
			CompletionActionInvoker.NativeFieldInfoPtr_m_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr, "m_action");
			CompletionActionInvoker.NativeFieldInfoPtr_m_completingTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr, "m_completingTask");
			CompletionActionInvoker.NativeMethodInfoPtr__ctor_Internal_Void_ITaskCompletionAction_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr, 100668758);
			CompletionActionInvoker.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr, 100668759);
			CompletionActionInvoker.NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompletionActionInvoker>.NativeClassPtr, 100668760);
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x0000215C File Offset: 0x0000035C
		public CompletionActionInvoker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x000D7A88 File Offset: 0x000D5C88
		// (set) Token: 0x060025A3 RID: 9635 RVA: 0x000D7ABC File Offset: 0x000D5CBC
		public unsafe ITaskCompletionAction m_action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompletionActionInvoker.NativeFieldInfoPtr_m_action);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITaskCompletionAction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompletionActionInvoker.NativeFieldInfoPtr_m_action), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x000D7AE4 File Offset: 0x000D5CE4
		// (set) Token: 0x060025A5 RID: 9637 RVA: 0x000D7B18 File Offset: 0x000D5D18
		public unsafe Task m_completingTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompletionActionInvoker.NativeFieldInfoPtr_m_completingTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompletionActionInvoker.NativeFieldInfoPtr_m_completingTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400225C RID: 8796
		private static readonly IntPtr NativeFieldInfoPtr_m_action;

		// Token: 0x0400225D RID: 8797
		private static readonly IntPtr NativeFieldInfoPtr_m_completingTask;

		// Token: 0x0400225E RID: 8798
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ITaskCompletionAction_Task_0;

		// Token: 0x0400225F RID: 8799
		private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002260 RID: 8800
		private static readonly IntPtr NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0;
	}
}
