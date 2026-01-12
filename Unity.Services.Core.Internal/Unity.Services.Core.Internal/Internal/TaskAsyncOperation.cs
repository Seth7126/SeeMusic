using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000010 RID: 16
	public class TaskAsyncOperation : AsyncOperationBase
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002B60 File Offset: 0x00000D60
		public unsafe override bool IsCompleted
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159440, XrefRangeEnd = 1159442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskAsyncOperation.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002BBC File Offset: 0x00000DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159442, XrefRangeEnd = 1159450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetScheduler()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAsyncOperation.NativeMethodInfoPtr_SetScheduler_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002BF0 File Offset: 0x00000DF0
		// Note: this type is marked as 'beforefieldinit'.
		static TaskAsyncOperation()
		{
			Il2CppClassPointerStore<TaskAsyncOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "TaskAsyncOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskAsyncOperation>.NativeClassPtr);
			TaskAsyncOperation.NativeFieldInfoPtr_Scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskAsyncOperation>.NativeClassPtr, "Scheduler");
			TaskAsyncOperation.NativeFieldInfoPtr_m_Task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskAsyncOperation>.NativeClassPtr, "m_Task");
			TaskAsyncOperation.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAsyncOperation>.NativeClassPtr, 100663314);
			TaskAsyncOperation.NativeMethodInfoPtr_SetScheduler_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAsyncOperation>.NativeClassPtr, 100663315);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002C70 File Offset: 0x00000E70
		public TaskAsyncOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002C7C File Offset: 0x00000E7C
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002CA7 File Offset: 0x00000EA7
		public unsafe static TaskScheduler Scheduler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TaskAsyncOperation.NativeFieldInfoPtr_Scheduler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskAsyncOperation.NativeFieldInfoPtr_Scheduler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002CBC File Offset: 0x00000EBC
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public unsafe Task m_Task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAsyncOperation.NativeFieldInfoPtr_m_Task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAsyncOperation.NativeFieldInfoPtr_m_Task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_Scheduler;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_m_Task;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_get_Boolean_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_SetScheduler_Internal_Static_Void_0;
	}
}
