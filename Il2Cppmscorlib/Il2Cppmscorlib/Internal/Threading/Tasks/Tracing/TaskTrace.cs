using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Internal.Runtime.Augments;

namespace Internal.Threading.Tasks.Tracing
{
	// Token: 0x0200008F RID: 143
	public static class TaskTrace : Object
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001E9E4 File Offset: 0x0001CBE4
		public unsafe static bool Enabled
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1192802, RefRangeEnd = 1192811, XrefRangeStart = 1192800, XrefRangeEnd = 1192802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskTrace.NativeMethodInfoPtr_get_Enabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001EA28 File Offset: 0x0001CC28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192813, RefRangeEnd = 1192814, XrefRangeStart = 1192811, XrefRangeEnd = 1192813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TaskWaitBegin_Asynchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref TaskID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskTrace.NativeMethodInfoPtr_TaskWaitBegin_Asynchronous_Public_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001EA94 File Offset: 0x0001CC94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192816, RefRangeEnd = 1192817, XrefRangeStart = 1192814, XrefRangeEnd = 1192816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TaskWaitBegin_Synchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref TaskID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskTrace.NativeMethodInfoPtr_TaskWaitBegin_Synchronous_Public_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001EB00 File Offset: 0x0001CD00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1192819, RefRangeEnd = 1192822, XrefRangeStart = 1192817, XrefRangeEnd = 1192819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TaskWaitEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref TaskID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskTrace.NativeMethodInfoPtr_TaskWaitEnd_Public_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001EB6C File Offset: 0x0001CD6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192824, RefRangeEnd = 1192825, XrefRangeStart = 1192822, XrefRangeEnd = 1192824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TaskScheduled(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID, int CreatingTaskID, int TaskCreationOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref TaskID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref CreatingTaskID;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref TaskCreationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskTrace.NativeMethodInfoPtr_TaskScheduled_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001EC00 File Offset: 0x0001CE00
		// Note: this type is marked as 'beforefieldinit'.
		static TaskTrace()
		{
			Il2CppClassPointerStore<TaskTrace>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Internal.Threading.Tasks.Tracing", "TaskTrace");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskTrace>.NativeClassPtr);
			TaskTrace.NativeFieldInfoPtr_s_callbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskTrace>.NativeClassPtr, "s_callbacks");
			TaskTrace.NativeMethodInfoPtr_get_Enabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskTrace>.NativeClassPtr, 100663934);
			TaskTrace.NativeMethodInfoPtr_TaskWaitBegin_Asynchronous_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskTrace>.NativeClassPtr, 100663935);
			TaskTrace.NativeMethodInfoPtr_TaskWaitBegin_Synchronous_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskTrace>.NativeClassPtr, 100663936);
			TaskTrace.NativeMethodInfoPtr_TaskWaitEnd_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskTrace>.NativeClassPtr, 100663937);
			TaskTrace.NativeMethodInfoPtr_TaskScheduled_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskTrace>.NativeClassPtr, 100663938);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskTrace(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0001ECD3 File Offset: 0x0001CED3
		public unsafe static TaskTraceCallbacks s_callbacks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TaskTrace.NativeFieldInfoPtr_s_callbacks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskTraceCallbacks>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskTrace.NativeFieldInfoPtr_s_callbacks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeFieldInfoPtr_s_callbacks;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeMethodInfoPtr_get_Enabled_Public_Static_get_Boolean_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_TaskWaitBegin_Asynchronous_Public_Static_Void_Int32_Int32_Int32_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_TaskWaitBegin_Synchronous_Public_Static_Void_Int32_Int32_Int32_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_TaskWaitEnd_Public_Static_Void_Int32_Int32_Int32_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_TaskScheduled_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_0;
	}
}
