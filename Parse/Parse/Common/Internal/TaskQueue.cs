using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Common.Internal
{
	// Token: 0x02000101 RID: 257
	public class TaskQueue : Object
	{
		// Token: 0x060009A4 RID: 2468 RVA: 0x00033114 File Offset: 0x00031314
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1022343, RefRangeEnd = 1022344, XrefRangeStart = 1022317, XrefRangeEnd = 1022343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task GetTaskToAwait(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskQueue.NativeMethodInfoPtr_GetTaskToAwait_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00033188 File Offset: 0x00031388
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 1022367, RefRangeEnd = 1022390, XrefRangeStart = 1022344, XrefRangeEnd = 1022367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Enqueue<T>(Func<Task, T> taskStart, CancellationToken cancellationToken = null) where T : Task
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taskStart);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskQueue.MethodInfoStoreGeneric_Enqueue_Public_T_Func_2_Task_T_CancellationToken_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x0003320C File Offset: 0x0003140C
		public unsafe Object Mutex
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskQueue.NativeMethodInfoPtr_get_Mutex_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00033264 File Offset: 0x00031464
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1022397, RefRangeEnd = 1022409, XrefRangeStart = 1022390, XrefRangeEnd = 1022397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskQueue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskQueue.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000332B0 File Offset: 0x000314B0
		// Note: this type is marked as 'beforefieldinit'.
		static TaskQueue()
		{
			Il2CppClassPointerStore<TaskQueue>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "TaskQueue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr);
			TaskQueue.NativeFieldInfoPtr_tail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr, "tail");
			TaskQueue.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr, "mutex");
			TaskQueue.NativeMethodInfoPtr_GetTaskToAwait_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr, 100664459);
			TaskQueue.NativeMethodInfoPtr_Enqueue_Public_T_Func_2_Task_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr, 100664460);
			TaskQueue.NativeMethodInfoPtr_get_Mutex_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr, 100664461);
			TaskQueue.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr, 100664462);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00002409 File Offset: 0x00000609
		public TaskQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00033358 File Offset: 0x00031558
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0003338C File Offset: 0x0003158C
		public unsafe Task tail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskQueue.NativeFieldInfoPtr_tail);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskQueue.NativeFieldInfoPtr_tail), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x000333B4 File Offset: 0x000315B4
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x000333E8 File Offset: 0x000315E8
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskQueue.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskQueue.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeFieldInfoPtr_tail;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_GetTaskToAwait_Private_Task_CancellationToken_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_Enqueue_Public_T_Func_2_Task_T_CancellationToken_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_get_Mutex_Public_get_Object_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000102 RID: 258
		[ObfuscatedName("Parse.Common.Internal.TaskQueue/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique : Object
		{
			// Token: 0x060009AE RID: 2478 RVA: 0x00033410 File Offset: 0x00031610
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009AF RID: 2479 RVA: 0x0003345C File Offset: 0x0003165C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetTaskToAwait_b__2_0(Task task)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeMethodInfoPtr__GetTaskToAwait_b__2_0_Internal_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060009B0 RID: 2480 RVA: 0x000334B8 File Offset: 0x000316B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique()
			{
				Il2CppClassPointerStore<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskQueue>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>.NativeClassPtr);
				TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>.NativeClassPtr, "<>9");
				TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>.NativeClassPtr, "<>9__2_0");
				TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>.NativeClassPtr, 100664464);
				TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeMethodInfoPtr__GetTaskToAwait_b__2_0_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>.NativeClassPtr, 100664465);
			}

			// Token: 0x060009B1 RID: 2481 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700029A RID: 666
			// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00033534 File Offset: 0x00031734
			// (set) Token: 0x060009B3 RID: 2483 RVA: 0x0003355F File Offset: 0x0003175F
			public unsafe static TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00033574 File Offset: 0x00031774
			// (set) Token: 0x060009B5 RID: 2485 RVA: 0x0003359F File Offset: 0x0003179F
			public unsafe static Action<Task> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Task>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TaskQueue.ObjectCompilerGeneratedNPrivateSealedObAc1TaUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006A7 RID: 1703
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040006A8 RID: 1704
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040006A9 RID: 1705
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006AA RID: 1706
			private static readonly IntPtr NativeMethodInfoPtr__GetTaskToAwait_b__2_0_Internal_Void_Task_0;
		}

		// Token: 0x02000103 RID: 259
		private sealed class MethodInfoStoreGeneric_Enqueue_Public_T_Func_2_Task_T_CancellationToken_0<T>
		{
			// Token: 0x040006AB RID: 1707
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskQueue.NativeMethodInfoPtr_Enqueue_Public_T_Func_2_Task_T_CancellationToken_0, Il2CppClassPointerStore<TaskQueue>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
