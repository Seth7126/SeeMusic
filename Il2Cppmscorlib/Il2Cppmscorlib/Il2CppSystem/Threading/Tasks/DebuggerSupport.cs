using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Internal.Runtime.Augments;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002E1 RID: 737
	public static class DebuggerSupport : Object
	{
		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060023CB RID: 9163 RVA: 0x000CD274 File Offset: 0x000CB474
		public unsafe static bool LoggingOn
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_get_LoggingOn_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000CD2B8 File Offset: 0x000CB4B8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceOperationCreation(CausalityTraceLevel traceLevel, Task task, string operationName, ulong relatedContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(task);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(operationName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relatedContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_TraceOperationCreation_Public_Static_Void_CausalityTraceLevel_Task_String_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000CD340 File Offset: 0x000CB540
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceOperationCompletion(CausalityTraceLevel traceLevel, Task task, AsyncStatus status)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(task);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref status;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_TraceOperationCompletion_Public_Static_Void_CausalityTraceLevel_Task_AsyncStatus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000CD3B0 File Offset: 0x000CB5B0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceOperationRelation(CausalityTraceLevel traceLevel, Task task, CausalityRelation relation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(task);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_TraceOperationRelation_Public_Static_Void_CausalityTraceLevel_Task_CausalityRelation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000CD420 File Offset: 0x000CB620
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, Task task, CausalitySynchronousWork work)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(task);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref work;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_TraceSynchronousWorkStart_Public_Static_Void_CausalityTraceLevel_Task_CausalitySynchronousWork_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000CD490 File Offset: 0x000CB690
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref work;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_TraceSynchronousWorkCompletion_Public_Static_Void_CausalityTraceLevel_CausalitySynchronousWork_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000CD4E8 File Offset: 0x000CB6E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298149, XrefRangeEnd = 1298157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddToActiveTasks(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_AddToActiveTasks_Public_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000CD534 File Offset: 0x000CB734
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1298172, RefRangeEnd = 1298175, XrefRangeStart = 1298157, XrefRangeEnd = 1298172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddToActiveTasksNonInlined(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_AddToActiveTasksNonInlined_Private_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000CD580 File Offset: 0x000CB780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298175, XrefRangeEnd = 1298183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveFromActiveTasks(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_RemoveFromActiveTasks_Public_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000CD5CC File Offset: 0x000CB7CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1298198, RefRangeEnd = 1298201, XrefRangeStart = 1298183, XrefRangeEnd = 1298198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveFromActiveTasksNonInlined(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerSupport.NativeMethodInfoPtr_RemoveFromActiveTasksNonInlined_Private_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x000CD618 File Offset: 0x000CB818
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggerSupport()
		{
			Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "DebuggerSupport");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr);
			DebuggerSupport.NativeFieldInfoPtr_s_activeTasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, "s_activeTasks");
			DebuggerSupport.NativeFieldInfoPtr_s_activeTasksLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, "s_activeTasksLock");
			DebuggerSupport.NativeMethodInfoPtr_get_LoggingOn_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668514);
			DebuggerSupport.NativeMethodInfoPtr_TraceOperationCreation_Public_Static_Void_CausalityTraceLevel_Task_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668515);
			DebuggerSupport.NativeMethodInfoPtr_TraceOperationCompletion_Public_Static_Void_CausalityTraceLevel_Task_AsyncStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668516);
			DebuggerSupport.NativeMethodInfoPtr_TraceOperationRelation_Public_Static_Void_CausalityTraceLevel_Task_CausalityRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668517);
			DebuggerSupport.NativeMethodInfoPtr_TraceSynchronousWorkStart_Public_Static_Void_CausalityTraceLevel_Task_CausalitySynchronousWork_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668518);
			DebuggerSupport.NativeMethodInfoPtr_TraceSynchronousWorkCompletion_Public_Static_Void_CausalityTraceLevel_CausalitySynchronousWork_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668519);
			DebuggerSupport.NativeMethodInfoPtr_AddToActiveTasks_Public_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668520);
			DebuggerSupport.NativeMethodInfoPtr_AddToActiveTasksNonInlined_Private_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668521);
			DebuggerSupport.NativeMethodInfoPtr_RemoveFromActiveTasks_Public_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668522);
			DebuggerSupport.NativeMethodInfoPtr_RemoveFromActiveTasksNonInlined_Private_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerSupport>.NativeClassPtr, 100668523);
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x0000215C File Offset: 0x0000035C
		public DebuggerSupport(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x000CD738 File Offset: 0x000CB938
		// (set) Token: 0x060023D8 RID: 9176 RVA: 0x000CD763 File Offset: 0x000CB963
		public unsafe static LowLevelDictionary<int, Task> s_activeTasks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebuggerSupport.NativeFieldInfoPtr_s_activeTasks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LowLevelDictionary<int, Task>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebuggerSupport.NativeFieldInfoPtr_s_activeTasks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060023D9 RID: 9177 RVA: 0x000CD778 File Offset: 0x000CB978
		// (set) Token: 0x060023DA RID: 9178 RVA: 0x000CD7A3 File Offset: 0x000CB9A3
		public unsafe static Object s_activeTasksLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebuggerSupport.NativeFieldInfoPtr_s_activeTasksLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebuggerSupport.NativeFieldInfoPtr_s_activeTasksLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040020FB RID: 8443
		private static readonly IntPtr NativeFieldInfoPtr_s_activeTasks;

		// Token: 0x040020FC RID: 8444
		private static readonly IntPtr NativeFieldInfoPtr_s_activeTasksLock;

		// Token: 0x040020FD RID: 8445
		private static readonly IntPtr NativeMethodInfoPtr_get_LoggingOn_Public_Static_get_Boolean_0;

		// Token: 0x040020FE RID: 8446
		private static readonly IntPtr NativeMethodInfoPtr_TraceOperationCreation_Public_Static_Void_CausalityTraceLevel_Task_String_UInt64_0;

		// Token: 0x040020FF RID: 8447
		private static readonly IntPtr NativeMethodInfoPtr_TraceOperationCompletion_Public_Static_Void_CausalityTraceLevel_Task_AsyncStatus_0;

		// Token: 0x04002100 RID: 8448
		private static readonly IntPtr NativeMethodInfoPtr_TraceOperationRelation_Public_Static_Void_CausalityTraceLevel_Task_CausalityRelation_0;

		// Token: 0x04002101 RID: 8449
		private static readonly IntPtr NativeMethodInfoPtr_TraceSynchronousWorkStart_Public_Static_Void_CausalityTraceLevel_Task_CausalitySynchronousWork_0;

		// Token: 0x04002102 RID: 8450
		private static readonly IntPtr NativeMethodInfoPtr_TraceSynchronousWorkCompletion_Public_Static_Void_CausalityTraceLevel_CausalitySynchronousWork_0;

		// Token: 0x04002103 RID: 8451
		private static readonly IntPtr NativeMethodInfoPtr_AddToActiveTasks_Public_Static_Void_Task_0;

		// Token: 0x04002104 RID: 8452
		private static readonly IntPtr NativeMethodInfoPtr_AddToActiveTasksNonInlined_Private_Static_Void_Task_0;

		// Token: 0x04002105 RID: 8453
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromActiveTasks_Public_Static_Void_Task_0;

		// Token: 0x04002106 RID: 8454
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromActiveTasksNonInlined_Private_Static_Void_Task_0;
	}
}
