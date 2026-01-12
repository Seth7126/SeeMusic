using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002DB RID: 731
	public class TaskReplicator : Object
	{
		// Token: 0x06002393 RID: 9107 RVA: 0x000CC2CC File Offset: 0x000CA4CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1298126, RefRangeEnd = 1298127, XrefRangeStart = 1298113, XrefRangeEnd = 1298126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskReplicator(ParallelOptions options, bool stopOnFirstFailure)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stopOnFirstFailure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.NativeMethodInfoPtr__ctor_Private_Void_ParallelOptions_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x000CC344 File Offset: 0x000CA544
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1298142, RefRangeEnd = 1298143, XrefRangeStart = 1298127, XrefRangeEnd = 1298142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Run<TState>(TaskReplicator.ReplicatableUserAction<TState> action, ParallelOptions options, bool stopOnFirstFailure)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stopOnFirstFailure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.MethodInfoStoreGeneric_Run_Public_Static_Void_ReplicatableUserAction_1_TState_ParallelOptions_Boolean_0<TState>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x000CC3BC File Offset: 0x000CA5BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1298148, RefRangeEnd = 1298149, XrefRangeStart = 1298143, XrefRangeEnd = 1298148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateCooperativeMultitaskingTaskTimeout()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.NativeMethodInfoPtr_GenerateCooperativeMultitaskingTaskTimeout_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x000CC400 File Offset: 0x000CA600
		// Note: this type is marked as 'beforefieldinit'.
		static TaskReplicator()
		{
			Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskReplicator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr);
			TaskReplicator.NativeFieldInfoPtr__scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "_scheduler");
			TaskReplicator.NativeFieldInfoPtr__stopOnFirstFailure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "_stopOnFirstFailure");
			TaskReplicator.NativeFieldInfoPtr__pendingReplicas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "_pendingReplicas");
			TaskReplicator.NativeFieldInfoPtr__exceptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "_exceptions");
			TaskReplicator.NativeFieldInfoPtr__stopReplicating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "_stopReplicating");
			TaskReplicator.NativeMethodInfoPtr__ctor_Private_Void_ParallelOptions_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, 100668496);
			TaskReplicator.NativeMethodInfoPtr_Run_Public_Static_Void_ReplicatableUserAction_1_TState_ParallelOptions_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, 100668497);
			TaskReplicator.NativeMethodInfoPtr_GenerateCooperativeMultitaskingTaskTimeout_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, 100668498);
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskReplicator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002398 RID: 9112 RVA: 0x000CC4D0 File Offset: 0x000CA6D0
		// (set) Token: 0x06002399 RID: 9113 RVA: 0x000CC504 File Offset: 0x000CA704
		public unsafe TaskScheduler _scheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__scheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__scheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x000CC52C File Offset: 0x000CA72C
		// (set) Token: 0x0600239B RID: 9115 RVA: 0x000CC554 File Offset: 0x000CA754
		public unsafe bool _stopOnFirstFailure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__stopOnFirstFailure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__stopOnFirstFailure)) = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x000CC578 File Offset: 0x000CA778
		// (set) Token: 0x0600239D RID: 9117 RVA: 0x000CC5AC File Offset: 0x000CA7AC
		public unsafe ConcurrentQueue<TaskReplicator.Replica> _pendingReplicas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__pendingReplicas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<TaskReplicator.Replica>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__pendingReplicas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x0600239E RID: 9118 RVA: 0x000CC5D4 File Offset: 0x000CA7D4
		// (set) Token: 0x0600239F RID: 9119 RVA: 0x000CC608 File Offset: 0x000CA808
		public unsafe ConcurrentQueue<Exception> _exceptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__exceptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<Exception>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__exceptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060023A0 RID: 9120 RVA: 0x000CC630 File Offset: 0x000CA830
		// (set) Token: 0x060023A1 RID: 9121 RVA: 0x000CC658 File Offset: 0x000CA858
		public unsafe bool _stopReplicating
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__stopReplicating);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.NativeFieldInfoPtr__stopReplicating)) = value;
			}
		}

		// Token: 0x040020DB RID: 8411
		private static readonly IntPtr NativeFieldInfoPtr__scheduler;

		// Token: 0x040020DC RID: 8412
		private static readonly IntPtr NativeFieldInfoPtr__stopOnFirstFailure;

		// Token: 0x040020DD RID: 8413
		private static readonly IntPtr NativeFieldInfoPtr__pendingReplicas;

		// Token: 0x040020DE RID: 8414
		private static readonly IntPtr NativeFieldInfoPtr__exceptions;

		// Token: 0x040020DF RID: 8415
		private static readonly IntPtr NativeFieldInfoPtr__stopReplicating;

		// Token: 0x040020E0 RID: 8416
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_ParallelOptions_Boolean_0;

		// Token: 0x040020E1 RID: 8417
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Void_ReplicatableUserAction_1_TState_ParallelOptions_Boolean_0;

		// Token: 0x040020E2 RID: 8418
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCooperativeMultitaskingTaskTimeout_Private_Static_Int32_0;

		// Token: 0x020002DC RID: 732
		public sealed class ReplicatableUserAction<TState> : MulticastDelegate
		{
			// Token: 0x060023A2 RID: 9122 RVA: 0x000CC67C File Offset: 0x000CA87C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1297988, RefRangeEnd = 1297989, XrefRangeStart = 1297981, XrefRangeEnd = 1297988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReplicatableUserAction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskReplicator.ReplicatableUserAction<TState>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.ReplicatableUserAction<TState>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023A3 RID: 9123 RVA: 0x000CC6F4 File Offset: 0x000CA8F4
			[CallerCount(0)]
			public unsafe void Invoke(ref TState replicaState, int timeout, out bool yieldedBeforeCompletion)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = IL2CPP.Il2CppObjectBaseToPtr(replicaState);
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &yieldedBeforeCompletion;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.ReplicatableUserAction<TState>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_TState_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				replicaState = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<TState>(intPtr4, false, false));
			}

			// Token: 0x060023A4 RID: 9124 RVA: 0x000CC798 File Offset: 0x000CA998
			// Note: this type is marked as 'beforefieldinit'.
			static ReplicatableUserAction()
			{
				Il2CppClassPointerStore<TaskReplicator.ReplicatableUserAction<TState>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "ReplicatableUserAction`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TState>.NativeClassPtr)) })).TypeHandle.value);
				TaskReplicator.ReplicatableUserAction<TState>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.ReplicatableUserAction<TState>>.NativeClassPtr, 100668499);
				TaskReplicator.ReplicatableUserAction<TState>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_TState_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.ReplicatableUserAction<TState>>.NativeClassPtr, 100668500);
			}

			// Token: 0x060023A5 RID: 9125 RVA: 0x00005EF1 File Offset: 0x000040F1
			public ReplicatableUserAction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040020E3 RID: 8419
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040020E4 RID: 8420
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_TState_Int32_byref_Boolean_0;
		}

		// Token: 0x020002DD RID: 733
		public class Replica : Object
		{
			// Token: 0x060023A6 RID: 9126 RVA: 0x000CC81C File Offset: 0x000CAA1C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1298034, RefRangeEnd = 1298035, XrefRangeStart = 1297999, XrefRangeEnd = 1298034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Replica(TaskReplicator replicator, int maxConcurrency, int timeout)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(replicator);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxConcurrency;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica.NativeMethodInfoPtr__ctor_Protected_Void_TaskReplicator_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023A7 RID: 9127 RVA: 0x000CC8A4 File Offset: 0x000CAAA4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1298045, RefRangeEnd = 1298046, XrefRangeStart = 1298035, XrefRangeEnd = 1298045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Start()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023A8 RID: 9128 RVA: 0x000CC8E8 File Offset: 0x000CAAE8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1298059, RefRangeEnd = 1298060, XrefRangeStart = 1298046, XrefRangeEnd = 1298059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Wait()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica.NativeMethodInfoPtr_Wait_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023A9 RID: 9129 RVA: 0x000CC92C File Offset: 0x000CAB2C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1298103, RefRangeEnd = 1298105, XrefRangeStart = 1298060, XrefRangeEnd = 1298103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Execute()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica.NativeMethodInfoPtr_Execute_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023AA RID: 9130 RVA: 0x000CC970 File Offset: 0x000CAB70
			[CallerCount(0)]
			public unsafe virtual void CreateNewReplica()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskReplicator.Replica.NativeMethodInfoPtr_CreateNewReplica_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023AB RID: 9131 RVA: 0x000CC9C0 File Offset: 0x000CABC0
			[CallerCount(0)]
			public unsafe virtual void ExecuteAction(out bool yieldedBeforeCompletion)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &yieldedBeforeCompletion;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskReplicator.Replica.NativeMethodInfoPtr_ExecuteAction_Protected_Abstract_Virtual_New_Void_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060023AC RID: 9132 RVA: 0x000CCA20 File Offset: 0x000CAC20
			// Note: this type is marked as 'beforefieldinit'.
			static Replica()
			{
				Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "Replica");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr);
				TaskReplicator.Replica.NativeFieldInfoPtr__replicator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, "_replicator");
				TaskReplicator.Replica.NativeFieldInfoPtr__timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, "_timeout");
				TaskReplicator.Replica.NativeFieldInfoPtr__remainingConcurrency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, "_remainingConcurrency");
				TaskReplicator.Replica.NativeFieldInfoPtr__pendingTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, "_pendingTask");
				TaskReplicator.Replica.NativeMethodInfoPtr__ctor_Protected_Void_TaskReplicator_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, 100668501);
				TaskReplicator.Replica.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, 100668502);
				TaskReplicator.Replica.NativeMethodInfoPtr_Wait_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, 100668503);
				TaskReplicator.Replica.NativeMethodInfoPtr_Execute_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, 100668504);
				TaskReplicator.Replica.NativeMethodInfoPtr_CreateNewReplica_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, 100668505);
				TaskReplicator.Replica.NativeMethodInfoPtr_ExecuteAction_Protected_Abstract_Virtual_New_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, 100668506);
			}

			// Token: 0x060023AD RID: 9133 RVA: 0x0000215C File Offset: 0x0000035C
			public Replica(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000703 RID: 1795
			// (get) Token: 0x060023AE RID: 9134 RVA: 0x000CCB14 File Offset: 0x000CAD14
			// (set) Token: 0x060023AF RID: 9135 RVA: 0x000CCB48 File Offset: 0x000CAD48
			public unsafe TaskReplicator _replicator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__replicator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskReplicator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__replicator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000704 RID: 1796
			// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000CCB70 File Offset: 0x000CAD70
			// (set) Token: 0x060023B1 RID: 9137 RVA: 0x000CCB98 File Offset: 0x000CAD98
			public unsafe int _timeout
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__timeout);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__timeout)) = value;
				}
			}

			// Token: 0x17000705 RID: 1797
			// (get) Token: 0x060023B2 RID: 9138 RVA: 0x000CCBBC File Offset: 0x000CADBC
			// (set) Token: 0x060023B3 RID: 9139 RVA: 0x000CCBE4 File Offset: 0x000CADE4
			public unsafe int _remainingConcurrency
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__remainingConcurrency);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__remainingConcurrency)) = value;
				}
			}

			// Token: 0x17000706 RID: 1798
			// (get) Token: 0x060023B4 RID: 9140 RVA: 0x000CCC08 File Offset: 0x000CAE08
			// (set) Token: 0x060023B5 RID: 9141 RVA: 0x000CCC3C File Offset: 0x000CAE3C
			public unsafe Task _pendingTask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__pendingTask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica.NativeFieldInfoPtr__pendingTask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040020E5 RID: 8421
			private static readonly IntPtr NativeFieldInfoPtr__replicator;

			// Token: 0x040020E6 RID: 8422
			private static readonly IntPtr NativeFieldInfoPtr__timeout;

			// Token: 0x040020E7 RID: 8423
			private static readonly IntPtr NativeFieldInfoPtr__remainingConcurrency;

			// Token: 0x040020E8 RID: 8424
			private static readonly IntPtr NativeFieldInfoPtr__pendingTask;

			// Token: 0x040020E9 RID: 8425
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_TaskReplicator_Int32_Int32_0;

			// Token: 0x040020EA RID: 8426
			private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

			// Token: 0x040020EB RID: 8427
			private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Void_0;

			// Token: 0x040020EC RID: 8428
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Void_0;

			// Token: 0x040020ED RID: 8429
			private static readonly IntPtr NativeMethodInfoPtr_CreateNewReplica_Protected_Abstract_Virtual_New_Void_0;

			// Token: 0x040020EE RID: 8430
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteAction_Protected_Abstract_Virtual_New_Void_byref_Boolean_0;

			// Token: 0x020002DE RID: 734
			[ObfuscatedName("System.Threading.Tasks.TaskReplicator/Replica/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique : Object
			{
				// Token: 0x060023B6 RID: 9142 RVA: 0x000CCC64 File Offset: 0x000CAE64
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060023B7 RID: 9143 RVA: 0x000CCCB0 File Offset: 0x000CAEB0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297989, XrefRangeEnd = 1297994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__4_0(Object s)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060023B8 RID: 9144 RVA: 0x000CCD0C File Offset: 0x000CAF0C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297994, XrefRangeEnd = 1297999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _Execute_b__7_0(Object s)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__Execute_b__7_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060023B9 RID: 9145 RVA: 0x000CCD68 File Offset: 0x000CAF68
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique()
				{
					Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskReplicator.Replica>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr);
					TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, "<>9");
					TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, "<>9__4_0");
					TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, "<>9__7_0");
					TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, 100668508);
					TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, 100668509);
					TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeMethodInfoPtr__Execute_b__7_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>.NativeClassPtr, 100668510);
				}

				// Token: 0x060023BA RID: 9146 RVA: 0x0000215C File Offset: 0x0000035C
				public ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000707 RID: 1799
				// (get) Token: 0x060023BB RID: 9147 RVA: 0x000CCE0C File Offset: 0x000CB00C
				// (set) Token: 0x060023BC RID: 9148 RVA: 0x000CCE37 File Offset: 0x000CB037
				public unsafe static TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000708 RID: 1800
				// (get) Token: 0x060023BD RID: 9149 RVA: 0x000CCE4C File Offset: 0x000CB04C
				// (set) Token: 0x060023BE RID: 9150 RVA: 0x000CCE77 File Offset: 0x000CB077
				public unsafe static Action<Object> __9__4_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000709 RID: 1801
				// (get) Token: 0x060023BF RID: 9151 RVA: 0x000CCE8C File Offset: 0x000CB08C
				// (set) Token: 0x060023C0 RID: 9152 RVA: 0x000CCEB7 File Offset: 0x000CB0B7
				public unsafe static Action<Object> __9__7_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(TaskReplicator.Replica.ObjectCompilerGeneratedNPrivateSealedObAc1ObAc1ObUnique.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040020EF RID: 8431
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040020F0 RID: 8432
				private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

				// Token: 0x040020F1 RID: 8433
				private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

				// Token: 0x040020F2 RID: 8434
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040020F3 RID: 8435
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__4_0_Internal_Void_Object_0;

				// Token: 0x040020F4 RID: 8436
				private static readonly IntPtr NativeMethodInfoPtr__Execute_b__7_0_Internal_Void_Object_0;
			}
		}

		// Token: 0x020002DF RID: 735
		public sealed class Replica<TState> : TaskReplicator.Replica
		{
			// Token: 0x060023C1 RID: 9153 RVA: 0x000CCECC File Offset: 0x000CB0CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298105, XrefRangeEnd = 1298107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Replica(TaskReplicator replicator, int maxConcurrency, int timeout, TaskReplicator.ReplicatableUserAction<TState> action)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(replicator);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxConcurrency;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica<TState>.NativeMethodInfoPtr__ctor_Public_Void_TaskReplicator_Int32_Int32_ReplicatableUserAction_1_TState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023C2 RID: 9154 RVA: 0x000CCF6C File Offset: 0x000CB16C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298107, XrefRangeEnd = 1298113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CreateNewReplica()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica<TState>.NativeMethodInfoPtr_CreateNewReplica_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060023C3 RID: 9155 RVA: 0x000CCFB0 File Offset: 0x000CB1B0
			[CallerCount(0)]
			public unsafe override void ExecuteAction(out bool yieldedBeforeCompletion)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &yieldedBeforeCompletion;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskReplicator.Replica<TState>.NativeMethodInfoPtr_ExecuteAction_Protected_Virtual_Void_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060023C4 RID: 9156 RVA: 0x000CD008 File Offset: 0x000CB208
			// Note: this type is marked as 'beforefieldinit'.
			static Replica()
			{
				Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr, "Replica`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TState>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr);
				TaskReplicator.Replica<TState>.NativeFieldInfoPtr__action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr, "_action");
				TaskReplicator.Replica<TState>.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr, "_state");
				TaskReplicator.Replica<TState>.NativeMethodInfoPtr__ctor_Public_Void_TaskReplicator_Int32_Int32_ReplicatableUserAction_1_TState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr, 100668511);
				TaskReplicator.Replica<TState>.NativeMethodInfoPtr_CreateNewReplica_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr, 100668512);
				TaskReplicator.Replica<TState>.NativeMethodInfoPtr_ExecuteAction_Protected_Virtual_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskReplicator.Replica<TState>>.NativeClassPtr, 100668513);
			}

			// Token: 0x060023C5 RID: 9157 RVA: 0x000CD0D2 File Offset: 0x000CB2D2
			public Replica(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700070A RID: 1802
			// (get) Token: 0x060023C6 RID: 9158 RVA: 0x000CD0DC File Offset: 0x000CB2DC
			// (set) Token: 0x060023C7 RID: 9159 RVA: 0x000CD110 File Offset: 0x000CB310
			public unsafe TaskReplicator.ReplicatableUserAction<TState> _action
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica<TState>.NativeFieldInfoPtr__action);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskReplicator.ReplicatableUserAction<TState>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica<TState>.NativeFieldInfoPtr__action), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700070B RID: 1803
			// (get) Token: 0x060023C8 RID: 9160 RVA: 0x000CD138 File Offset: 0x000CB338
			// (set) Token: 0x060023C9 RID: 9161 RVA: 0x000CD164 File Offset: 0x000CB364
			public unsafe TState _state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica<TState>.NativeFieldInfoPtr__state);
					return IL2CPP.PointerToValueGeneric<TState>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskReplicator.Replica<TState>.NativeFieldInfoPtr__state);
					Type typeFromHandle = typeof(TState);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x040020F5 RID: 8437
			private static readonly IntPtr NativeFieldInfoPtr__action;

			// Token: 0x040020F6 RID: 8438
			private static readonly IntPtr NativeFieldInfoPtr__state;

			// Token: 0x040020F7 RID: 8439
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TaskReplicator_Int32_Int32_ReplicatableUserAction_1_TState_0;

			// Token: 0x040020F8 RID: 8440
			private static readonly IntPtr NativeMethodInfoPtr_CreateNewReplica_Protected_Virtual_Void_0;

			// Token: 0x040020F9 RID: 8441
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteAction_Protected_Virtual_Void_byref_Boolean_0;
		}

		// Token: 0x020002E0 RID: 736
		private sealed class MethodInfoStoreGeneric_Run_Public_Static_Void_ReplicatableUserAction_1_TState_ParallelOptions_Boolean_0<TState>
		{
			// Token: 0x040020FA RID: 8442
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskReplicator.NativeMethodInfoPtr_Run_Public_Static_Void_ReplicatableUserAction_1_TState_ParallelOptions_Boolean_0, Il2CppClassPointerStore<TaskReplicator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TState>.NativeClassPtr)) }))));
		}
	}
}
