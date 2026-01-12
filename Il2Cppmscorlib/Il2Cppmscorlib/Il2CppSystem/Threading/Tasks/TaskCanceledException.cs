using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002BA RID: 698
	[Serializable]
	public class TaskCanceledException : OperationCanceledException
	{
		// Token: 0x06002245 RID: 8773 RVA: 0x000C62F4 File Offset: 0x000C44F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296936, XrefRangeEnd = 1296939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskCanceledException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskCanceledException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x000C6340 File Offset: 0x000C4540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296939, XrefRangeEnd = 1296946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskCanceledException(Task task)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskCanceledException.NativeMethodInfoPtr__ctor_Public_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x000C63A4 File Offset: 0x000C45A4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskCanceledException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskCanceledException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x000C6424 File Offset: 0x000C4624
		// Note: this type is marked as 'beforefieldinit'.
		static TaskCanceledException()
		{
			Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskCanceledException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr);
			TaskCanceledException.NativeFieldInfoPtr__canceledTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr, "_canceledTask");
			TaskCanceledException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr, 100668368);
			TaskCanceledException.NativeMethodInfoPtr__ctor_Public_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr, 100668369);
			TaskCanceledException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskCanceledException>.NativeClassPtr, 100668370);
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x000C64A4 File Offset: 0x000C46A4
		public TaskCanceledException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x000C64B0 File Offset: 0x000C46B0
		// (set) Token: 0x0600224B RID: 8779 RVA: 0x000C64E4 File Offset: 0x000C46E4
		public unsafe Task _canceledTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskCanceledException.NativeFieldInfoPtr__canceledTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskCanceledException.NativeFieldInfoPtr__canceledTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002014 RID: 8212
		private static readonly IntPtr NativeFieldInfoPtr__canceledTask;

		// Token: 0x04002015 RID: 8213
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002016 RID: 8214
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Task_0;

		// Token: 0x04002017 RID: 8215
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
