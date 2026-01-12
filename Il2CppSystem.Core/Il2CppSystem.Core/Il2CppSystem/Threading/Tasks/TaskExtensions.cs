using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000380 RID: 896
	public static class TaskExtensions : Object
	{
		// Token: 0x06001E6B RID: 7787 RVA: 0x000AA0D8 File Offset: 0x000A82D8
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 878143, RefRangeEnd = 878173, XrefRangeStart = 878135, XrefRangeEnd = 878143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task Unwrap(this Task<Task> task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExtensions.NativeMethodInfoPtr_Unwrap_Public_Static_Task_Task_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000AA138 File Offset: 0x000A8338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878173, XrefRangeEnd = 878177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> Unwrap<TResult>(this Task<Task<TResult>> task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExtensions.MethodInfoStoreGeneric_Unwrap_Public_Static_Task_1_TResult_Task_1_Task_1_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x000AA198 File Offset: 0x000A8398
		// Note: this type is marked as 'beforefieldinit'.
		static TaskExtensions()
		{
			Il2CppClassPointerStore<TaskExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Threading.Tasks", "TaskExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskExtensions>.NativeClassPtr);
			TaskExtensions.NativeMethodInfoPtr_Unwrap_Public_Static_Task_Task_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExtensions>.NativeClassPtr, 100667071);
			TaskExtensions.NativeMethodInfoPtr_Unwrap_Public_Static_Task_1_TResult_Task_1_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExtensions>.NativeClassPtr, 100667072);
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x00002075 File Offset: 0x00000275
		public TaskExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040014BF RID: 5311
		private static readonly IntPtr NativeMethodInfoPtr_Unwrap_Public_Static_Task_Task_1_Task_0;

		// Token: 0x040014C0 RID: 5312
		private static readonly IntPtr NativeMethodInfoPtr_Unwrap_Public_Static_Task_1_TResult_Task_1_Task_1_TResult_0;

		// Token: 0x02000381 RID: 897
		private sealed class MethodInfoStoreGeneric_Unwrap_Public_Static_Task_1_TResult_Task_1_Task_1_TResult_0<TResult>
		{
			// Token: 0x040014C1 RID: 5313
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskExtensions.NativeMethodInfoPtr_Unwrap_Public_Static_Task_1_TResult_Task_1_Task_1_TResult_0, Il2CppClassPointerStore<TaskExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}
	}
}
