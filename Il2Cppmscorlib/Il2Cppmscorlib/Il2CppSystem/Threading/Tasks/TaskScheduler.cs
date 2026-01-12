using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200032E RID: 814
	public class TaskScheduler : Object
	{
		// Token: 0x06002676 RID: 9846 RVA: 0x000DBEB8 File Offset: 0x000DA0B8
		[CallerCount(0)]
		public unsafe virtual void QueueTask(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskScheduler.NativeMethodInfoPtr_QueueTask_FamOrAssem_Abstract_Virtual_New_Void_Task_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x000DBF1C File Offset: 0x000DA11C
		[CallerCount(0)]
		public unsafe virtual bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taskWasPreviouslyQueued;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskScheduler.NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Abstract_Virtual_New_Boolean_Task_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x000DBFA4 File Offset: 0x000DA1A4
		public unsafe virtual int MaximumConcurrencyLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskScheduler.NativeMethodInfoPtr_get_MaximumConcurrencyLevel_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x000DC000 File Offset: 0x000DA200
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1302224, RefRangeEnd = 1302228, XrefRangeStart = 1302222, XrefRangeEnd = 1302224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryRunInline(Task task, bool taskWasPreviouslyQueued)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taskWasPreviouslyQueued;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_TryRunInline_Internal_Boolean_Task_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000DC07C File Offset: 0x000DA27C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryDequeue(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskScheduler.NativeMethodInfoPtr_TryDequeue_FamOrAssem_Virtual_New_Boolean_Task_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x000DC0F0 File Offset: 0x000DA2F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void NotifyWorkItemProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskScheduler.NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600267C RID: 9852 RVA: 0x000DC140 File Offset: 0x000DA340
		public unsafe virtual bool RequiresAtomicStartTransition
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskScheduler.NativeMethodInfoPtr_get_RequiresAtomicStartTransition_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000DC19C File Offset: 0x000DA39C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskScheduler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x000DC1E8 File Offset: 0x000DA3E8
		public unsafe static TaskScheduler Default
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302228, XrefRangeEnd = 1302232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_get_Default_Public_Static_get_TaskScheduler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x0600267F RID: 9855 RVA: 0x000DC230 File Offset: 0x000DA430
		public unsafe static TaskScheduler Current
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 1302250, RefRangeEnd = 1302269, XrefRangeStart = 1302232, XrefRangeEnd = 1302250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_get_Current_Public_Static_get_TaskScheduler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002680 RID: 9856 RVA: 0x000DC278 File Offset: 0x000DA478
		public unsafe static TaskScheduler InternalCurrent
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1302278, RefRangeEnd = 1302280, XrefRangeStart = 1302269, XrefRangeEnd = 1302278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_get_InternalCurrent_Internal_Static_get_TaskScheduler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x000DC2C0 File Offset: 0x000DA4C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1302289, RefRangeEnd = 1302292, XrefRangeStart = 1302280, XrefRangeEnd = 1302289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TaskScheduler FromCurrentSynchronizationContext()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_FromCurrentSynchronizationContext_Public_Static_TaskScheduler_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x000DC308 File Offset: 0x000DA508
		public unsafe int Id
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1302301, RefRangeEnd = 1302313, XrefRangeStart = 1302292, XrefRangeEnd = 1302301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_get_Id_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000DC358 File Offset: 0x000DA558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302313, XrefRangeEnd = 1302322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryExecuteTask(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_TryExecuteTask_Protected_Boolean_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x000DC3C0 File Offset: 0x000DA5C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302334, RefRangeEnd = 1302335, XrefRangeStart = 1302322, XrefRangeEnd = 1302334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PublishUnobservedTaskException(Object sender, UnobservedTaskExceptionEventArgs ueea)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ueea);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskScheduler.NativeMethodInfoPtr_PublishUnobservedTaskException_Internal_Static_Void_Object_UnobservedTaskExceptionEventArgs_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x000DC424 File Offset: 0x000DA624
		// Note: this type is marked as 'beforefieldinit'.
		static TaskScheduler()
		{
			Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskScheduler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr);
			TaskScheduler.NativeFieldInfoPtr_s_activeTaskSchedulers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, "s_activeTaskSchedulers");
			TaskScheduler.NativeFieldInfoPtr_s_defaultTaskScheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, "s_defaultTaskScheduler");
			TaskScheduler.NativeFieldInfoPtr_s_taskSchedulerIdCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, "s_taskSchedulerIdCounter");
			TaskScheduler.NativeFieldInfoPtr_m_taskSchedulerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, "m_taskSchedulerId");
			TaskScheduler.NativeFieldInfoPtr__unobservedTaskException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, "_unobservedTaskException");
			TaskScheduler.NativeFieldInfoPtr__unobservedTaskExceptionLockObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, "_unobservedTaskExceptionLockObject");
			TaskScheduler.NativeMethodInfoPtr_QueueTask_FamOrAssem_Abstract_Virtual_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668853);
			TaskScheduler.NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Abstract_Virtual_New_Boolean_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668854);
			TaskScheduler.NativeMethodInfoPtr_get_MaximumConcurrencyLevel_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668855);
			TaskScheduler.NativeMethodInfoPtr_TryRunInline_Internal_Boolean_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668856);
			TaskScheduler.NativeMethodInfoPtr_TryDequeue_FamOrAssem_Virtual_New_Boolean_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668857);
			TaskScheduler.NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668858);
			TaskScheduler.NativeMethodInfoPtr_get_RequiresAtomicStartTransition_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668859);
			TaskScheduler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668860);
			TaskScheduler.NativeMethodInfoPtr_get_Default_Public_Static_get_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668861);
			TaskScheduler.NativeMethodInfoPtr_get_Current_Public_Static_get_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668862);
			TaskScheduler.NativeMethodInfoPtr_get_InternalCurrent_Internal_Static_get_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668863);
			TaskScheduler.NativeMethodInfoPtr_FromCurrentSynchronizationContext_Public_Static_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668864);
			TaskScheduler.NativeMethodInfoPtr_get_Id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668865);
			TaskScheduler.NativeMethodInfoPtr_TryExecuteTask_Protected_Boolean_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668866);
			TaskScheduler.NativeMethodInfoPtr_PublishUnobservedTaskException_Internal_Static_Void_Object_UnobservedTaskExceptionEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, 100668867);
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002687 RID: 9863 RVA: 0x000DC5F8 File Offset: 0x000DA7F8
		// (set) Token: 0x06002688 RID: 9864 RVA: 0x000DC623 File Offset: 0x000DA823
		public unsafe static ConditionalWeakTable<TaskScheduler, Object> s_activeTaskSchedulers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TaskScheduler.NativeFieldInfoPtr_s_activeTaskSchedulers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<TaskScheduler, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskScheduler.NativeFieldInfoPtr_s_activeTaskSchedulers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002689 RID: 9865 RVA: 0x000DC638 File Offset: 0x000DA838
		// (set) Token: 0x0600268A RID: 9866 RVA: 0x000DC663 File Offset: 0x000DA863
		public unsafe static TaskScheduler s_defaultTaskScheduler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TaskScheduler.NativeFieldInfoPtr_s_defaultTaskScheduler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskScheduler.NativeFieldInfoPtr_s_defaultTaskScheduler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x000DC678 File Offset: 0x000DA878
		// (set) Token: 0x0600268C RID: 9868 RVA: 0x000DC696 File Offset: 0x000DA896
		public unsafe static int s_taskSchedulerIdCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TaskScheduler.NativeFieldInfoPtr_s_taskSchedulerIdCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskScheduler.NativeFieldInfoPtr_s_taskSchedulerIdCounter, (void*)(&value));
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600268D RID: 9869 RVA: 0x000DC6A8 File Offset: 0x000DA8A8
		// (set) Token: 0x0600268E RID: 9870 RVA: 0x000DC6D0 File Offset: 0x000DA8D0
		public unsafe int m_taskSchedulerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskScheduler.NativeFieldInfoPtr_m_taskSchedulerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskScheduler.NativeFieldInfoPtr_m_taskSchedulerId)) = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x0600268F RID: 9871 RVA: 0x000DC6F4 File Offset: 0x000DA8F4
		// (set) Token: 0x06002690 RID: 9872 RVA: 0x000DC71F File Offset: 0x000DA91F
		public unsafe static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TaskScheduler.NativeFieldInfoPtr__unobservedTaskException, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<UnobservedTaskExceptionEventArgs>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskScheduler.NativeFieldInfoPtr__unobservedTaskException, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002691 RID: 9873 RVA: 0x000DC734 File Offset: 0x000DA934
		// (set) Token: 0x06002692 RID: 9874 RVA: 0x000DC75F File Offset: 0x000DA95F
		public unsafe static Lock _unobservedTaskExceptionLockObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TaskScheduler.NativeFieldInfoPtr__unobservedTaskExceptionLockObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lock>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskScheduler.NativeFieldInfoPtr__unobservedTaskExceptionLockObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002304 RID: 8964
		private static readonly IntPtr NativeFieldInfoPtr_s_activeTaskSchedulers;

		// Token: 0x04002305 RID: 8965
		private static readonly IntPtr NativeFieldInfoPtr_s_defaultTaskScheduler;

		// Token: 0x04002306 RID: 8966
		private static readonly IntPtr NativeFieldInfoPtr_s_taskSchedulerIdCounter;

		// Token: 0x04002307 RID: 8967
		private static readonly IntPtr NativeFieldInfoPtr_m_taskSchedulerId;

		// Token: 0x04002308 RID: 8968
		private static readonly IntPtr NativeFieldInfoPtr__unobservedTaskException;

		// Token: 0x04002309 RID: 8969
		private static readonly IntPtr NativeFieldInfoPtr__unobservedTaskExceptionLockObject;

		// Token: 0x0400230A RID: 8970
		private static readonly IntPtr NativeMethodInfoPtr_QueueTask_FamOrAssem_Abstract_Virtual_New_Void_Task_0;

		// Token: 0x0400230B RID: 8971
		private static readonly IntPtr NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Abstract_Virtual_New_Boolean_Task_Boolean_0;

		// Token: 0x0400230C RID: 8972
		private static readonly IntPtr NativeMethodInfoPtr_get_MaximumConcurrencyLevel_Public_Virtual_New_get_Int32_0;

		// Token: 0x0400230D RID: 8973
		private static readonly IntPtr NativeMethodInfoPtr_TryRunInline_Internal_Boolean_Task_Boolean_0;

		// Token: 0x0400230E RID: 8974
		private static readonly IntPtr NativeMethodInfoPtr_TryDequeue_FamOrAssem_Virtual_New_Boolean_Task_0;

		// Token: 0x0400230F RID: 8975
		private static readonly IntPtr NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Virtual_New_Void_0;

		// Token: 0x04002310 RID: 8976
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiresAtomicStartTransition_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x04002311 RID: 8977
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002312 RID: 8978
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Public_Static_get_TaskScheduler_0;

		// Token: 0x04002313 RID: 8979
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Static_get_TaskScheduler_0;

		// Token: 0x04002314 RID: 8980
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalCurrent_Internal_Static_get_TaskScheduler_0;

		// Token: 0x04002315 RID: 8981
		private static readonly IntPtr NativeMethodInfoPtr_FromCurrentSynchronizationContext_Public_Static_TaskScheduler_0;

		// Token: 0x04002316 RID: 8982
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_Int32_0;

		// Token: 0x04002317 RID: 8983
		private static readonly IntPtr NativeMethodInfoPtr_TryExecuteTask_Protected_Boolean_Task_0;

		// Token: 0x04002318 RID: 8984
		private static readonly IntPtr NativeMethodInfoPtr_PublishUnobservedTaskException_Internal_Static_Void_Object_UnobservedTaskExceptionEventArgs_0;

		// Token: 0x0200032F RID: 815
		public sealed class SystemThreadingTasks_TaskSchedulerDebugView : Object
		{
			// Token: 0x06002693 RID: 9875 RVA: 0x000DC774 File Offset: 0x000DA974
			// Note: this type is marked as 'beforefieldinit'.
			static SystemThreadingTasks_TaskSchedulerDebugView()
			{
				Il2CppClassPointerStore<TaskScheduler.SystemThreadingTasks_TaskSchedulerDebugView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskScheduler>.NativeClassPtr, "SystemThreadingTasks_TaskSchedulerDebugView");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskScheduler.SystemThreadingTasks_TaskSchedulerDebugView>.NativeClassPtr);
			}

			// Token: 0x06002694 RID: 9876 RVA: 0x0000215C File Offset: 0x0000035C
			public SystemThreadingTasks_TaskSchedulerDebugView(IntPtr pointer)
				: base(pointer)
			{
			}
		}
	}
}
