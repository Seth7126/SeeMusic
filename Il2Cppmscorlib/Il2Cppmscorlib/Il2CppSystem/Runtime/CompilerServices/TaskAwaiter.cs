using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000587 RID: 1415
	public sealed class TaskAwaiter : ValueType
	{
		// Token: 0x0600439C RID: 17308 RVA: 0x0016CFE0 File Offset: 0x0016B1E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskAwaiter(Task task)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_Task_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x0600439D RID: 17309 RVA: 0x0016D048 File Offset: 0x0016B248
		public unsafe bool IsCompleted
		{
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 1336368, RefRangeEnd = 1336648, XrefRangeStart = 1336364, XrefRangeEnd = 1336368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x0016D0A0 File Offset: 0x0016B2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336648, XrefRangeEnd = 1336651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnsafeOnCompleted(Action continuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x0016D100 File Offset: 0x0016B300
		[CallerCount(105)]
		[CachedScanResults(RefRangeStart = 1336653, RefRangeEnd = 1336758, XrefRangeStart = 1336651, XrefRangeEnd = 1336653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetResult()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x0016D148 File Offset: 0x0016B348
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1336760, RefRangeEnd = 1336764, XrefRangeStart = 1336758, XrefRangeEnd = 1336760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateEnd(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_ValidateEnd_Internal_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x0016D194 File Offset: 0x0016B394
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1336777, RefRangeEnd = 1336780, XrefRangeStart = 1336764, XrefRangeEnd = 1336777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void HandleNonSuccessAndDebuggerNotification(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_HandleNonSuccessAndDebuggerNotification_Private_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060043A2 RID: 17314 RVA: 0x0016D1E0 File Offset: 0x0016B3E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336780, XrefRangeEnd = 1336789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowForNonSuccess(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_ThrowForNonSuccess_Private_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060043A3 RID: 17315 RVA: 0x0016D22C File Offset: 0x0016B42C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1336800, RefRangeEnd = 1336803, XrefRangeStart = 1336789, XrefRangeEnd = 1336800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnCompletedInternal(Task task, Action continuation, bool continueOnCapturedContext, bool flowExecutionContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continueOnCapturedContext;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flowExecutionContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_OnCompletedInternal_Internal_Static_Void_Task_Action_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060043A4 RID: 17316 RVA: 0x0016D2B4 File Offset: 0x0016B4B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1336836, RefRangeEnd = 1336841, XrefRangeStart = 1336803, XrefRangeEnd = 1336836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Action OutputWaitEtwEvents(Task task, Action continuation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.NativeMethodInfoPtr_OutputWaitEtwEvents_Private_Static_Action_Task_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
		}

		// Token: 0x060043A5 RID: 17317 RVA: 0x0016D32C File Offset: 0x0016B52C
		// Note: this type is marked as 'beforefieldinit'.
		static TaskAwaiter()
		{
			Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "TaskAwaiter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr);
			TaskAwaiter.NativeFieldInfoPtr_m_task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, "m_task");
			TaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672267);
			TaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672268);
			TaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672269);
			TaskAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672270);
			TaskAwaiter.NativeMethodInfoPtr_ValidateEnd_Internal_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672271);
			TaskAwaiter.NativeMethodInfoPtr_HandleNonSuccessAndDebuggerNotification_Private_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672272);
			TaskAwaiter.NativeMethodInfoPtr_ThrowForNonSuccess_Private_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672273);
			TaskAwaiter.NativeMethodInfoPtr_OnCompletedInternal_Internal_Static_Void_Task_Action_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672274);
			TaskAwaiter.NativeMethodInfoPtr_OutputWaitEtwEvents_Private_Static_Action_Task_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, 100672275);
		}

		// Token: 0x060043A6 RID: 17318 RVA: 0x00007B0B File Offset: 0x00005D0B
		public TaskAwaiter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x0016D424 File Offset: 0x0016B624
		public TaskAwaiter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr))
		{
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x060043A8 RID: 17320 RVA: 0x0016D438 File Offset: 0x0016B638
		// (set) Token: 0x060043A9 RID: 17321 RVA: 0x0016D46C File Offset: 0x0016B66C
		public unsafe Task m_task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAwaiter.NativeFieldInfoPtr_m_task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAwaiter.NativeFieldInfoPtr_m_task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003876 RID: 14454
		private static readonly IntPtr NativeFieldInfoPtr_m_task;

		// Token: 0x04003877 RID: 14455
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Task_0;

		// Token: 0x04003878 RID: 14456
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

		// Token: 0x04003879 RID: 14457
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0;

		// Token: 0x0400387A RID: 14458
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Void_0;

		// Token: 0x0400387B RID: 14459
		private static readonly IntPtr NativeMethodInfoPtr_ValidateEnd_Internal_Static_Void_Task_0;

		// Token: 0x0400387C RID: 14460
		private static readonly IntPtr NativeMethodInfoPtr_HandleNonSuccessAndDebuggerNotification_Private_Static_Void_Task_0;

		// Token: 0x0400387D RID: 14461
		private static readonly IntPtr NativeMethodInfoPtr_ThrowForNonSuccess_Private_Static_Void_Task_0;

		// Token: 0x0400387E RID: 14462
		private static readonly IntPtr NativeMethodInfoPtr_OnCompletedInternal_Internal_Static_Void_Task_Action_Boolean_Boolean_0;

		// Token: 0x0400387F RID: 14463
		private static readonly IntPtr NativeMethodInfoPtr_OutputWaitEtwEvents_Private_Static_Action_Task_Action_0;

		// Token: 0x02000588 RID: 1416
		[ObfuscatedName("System.Runtime.CompilerServices.TaskAwaiter/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTataAccoUnique : Object
		{
			// Token: 0x060043AA RID: 17322 RVA: 0x0016D494 File Offset: 0x0016B694
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTataAccoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060043AB RID: 17323 RVA: 0x0016D4E0 File Offset: 0x0016B6E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336341, XrefRangeEnd = 1336364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OutputWaitEtwEvents_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeMethodInfoPtr__OutputWaitEtwEvents_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060043AC RID: 17324 RVA: 0x0016D524 File Offset: 0x0016B724
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTataAccoUnique()
			{
				Il2CppClassPointerStore<TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique>.NativeClassPtr);
				TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeFieldInfoPtr_task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique>.NativeClassPtr, "task");
				TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeFieldInfoPtr_continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique>.NativeClassPtr, "continuation");
				TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique>.NativeClassPtr, 100672276);
				TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeMethodInfoPtr__OutputWaitEtwEvents_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique>.NativeClassPtr, 100672277);
			}

			// Token: 0x060043AD RID: 17325 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedTataAccoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700100C RID: 4108
			// (get) Token: 0x060043AE RID: 17326 RVA: 0x0016D5A0 File Offset: 0x0016B7A0
			// (set) Token: 0x060043AF RID: 17327 RVA: 0x0016D5D4 File Offset: 0x0016B7D4
			public unsafe Task task
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeFieldInfoPtr_task);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeFieldInfoPtr_task), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700100D RID: 4109
			// (get) Token: 0x060043B0 RID: 17328 RVA: 0x0016D5FC File Offset: 0x0016B7FC
			// (set) Token: 0x060043B1 RID: 17329 RVA: 0x0016D630 File Offset: 0x0016B830
			public unsafe Action continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeFieldInfoPtr_continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskAwaiter.ObjectCompilerGeneratedNPrivateSealedTataAccoUnique.NativeFieldInfoPtr_continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04003880 RID: 14464
			private static readonly IntPtr NativeFieldInfoPtr_task;

			// Token: 0x04003881 RID: 14465
			private static readonly IntPtr NativeFieldInfoPtr_continuation;

			// Token: 0x04003882 RID: 14466
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04003883 RID: 14467
			private static readonly IntPtr NativeMethodInfoPtr__OutputWaitEtwEvents_b__0_Internal_Void_0;
		}
	}
}
