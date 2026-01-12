using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002C7 RID: 711
	public static class TaskAwaiters : Object
	{
		// Token: 0x060022D0 RID: 8912 RVA: 0x000C8F18 File Offset: 0x000C7118
		[CallerCount(89)]
		[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ForceAsyncAwaiter ForceAsync(this Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiters.NativeMethodInfoPtr_ForceAsync_Public_Static_ForceAsyncAwaiter_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ForceAsyncAwaiter(intPtr);
			}
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x000C8F6B File Offset: 0x000C716B
		// Note: this type is marked as 'beforefieldinit'.
		static TaskAwaiters()
		{
			Il2CppClassPointerStore<TaskAwaiters>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskAwaiters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskAwaiters>.NativeClassPtr);
			TaskAwaiters.NativeMethodInfoPtr_ForceAsync_Public_Static_ForceAsyncAwaiter_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiters>.NativeClassPtr, 100668437);
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskAwaiters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400206D RID: 8301
		private static readonly IntPtr NativeMethodInfoPtr_ForceAsync_Public_Static_ForceAsyncAwaiter_Task_0;
	}
}
