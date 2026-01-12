using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002BD RID: 701
	public static class TaskToApm : Object
	{
		// Token: 0x06002262 RID: 8802 RVA: 0x000C6DB0 File Offset: 0x000C4FB0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1297062, RefRangeEnd = 1297078, XrefRangeStart = 1297031, XrefRangeEnd = 1297062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IAsyncResult Begin(Task task, AsyncCallback callback, Object state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.NativeMethodInfoPtr_Begin_Public_Static_IAsyncResult_Task_AsyncCallback_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x000C6E40 File Offset: 0x000C5040
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1297085, RefRangeEnd = 1297092, XrefRangeStart = 1297078, XrefRangeEnd = 1297085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void End(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.NativeMethodInfoPtr_End_Public_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x000C6E8C File Offset: 0x000C508C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1297099, RefRangeEnd = 1297106, XrefRangeStart = 1297092, XrefRangeEnd = 1297099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TResult End<TResult>(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.MethodInfoStoreGeneric_End_Public_Static_TResult_IAsyncResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x000C6EE4 File Offset: 0x000C50E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297106, XrefRangeEnd = 1297120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(antecedent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.NativeMethodInfoPtr_InvokeCallbackWhenTaskCompletes_Private_Static_Void_Task_AsyncCallback_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x000C6F60 File Offset: 0x000C5160
		// Note: this type is marked as 'beforefieldinit'.
		static TaskToApm()
		{
			Il2CppClassPointerStore<TaskToApm>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskToApm");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskToApm>.NativeClassPtr);
			TaskToApm.NativeMethodInfoPtr_Begin_Public_Static_IAsyncResult_Task_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm>.NativeClassPtr, 100668387);
			TaskToApm.NativeMethodInfoPtr_End_Public_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm>.NativeClassPtr, 100668388);
			TaskToApm.NativeMethodInfoPtr_End_Public_Static_TResult_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm>.NativeClassPtr, 100668389);
			TaskToApm.NativeMethodInfoPtr_InvokeCallbackWhenTaskCompletes_Private_Static_Void_Task_AsyncCallback_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm>.NativeClassPtr, 100668390);
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskToApm(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002029 RID: 8233
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Public_Static_IAsyncResult_Task_AsyncCallback_Object_0;

		// Token: 0x0400202A RID: 8234
		private static readonly IntPtr NativeMethodInfoPtr_End_Public_Static_Void_IAsyncResult_0;

		// Token: 0x0400202B RID: 8235
		private static readonly IntPtr NativeMethodInfoPtr_End_Public_Static_TResult_IAsyncResult_0;

		// Token: 0x0400202C RID: 8236
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCallbackWhenTaskCompletes_Private_Static_Void_Task_AsyncCallback_IAsyncResult_0;

		// Token: 0x020002BE RID: 702
		public sealed class TaskWrapperAsyncResult : Object
		{
			// Token: 0x06002268 RID: 8808 RVA: 0x000C6FE0 File Offset: 0x000C51E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TaskWrapperAsyncResult(Task task, Object state, bool completedSynchronously)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref completedSynchronously;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Task_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170006A7 RID: 1703
			// (get) Token: 0x06002269 RID: 8809 RVA: 0x000C7070 File Offset: 0x000C5270
			public unsafe Object System.IAsyncResult.AsyncState
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_AsyncState_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x170006A8 RID: 1704
			// (get) Token: 0x0600226A RID: 8810 RVA: 0x000C70C8 File Offset: 0x000C52C8
			public unsafe bool System.IAsyncResult.CompletedSynchronously
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_CompletedSynchronously_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170006A9 RID: 1705
			// (get) Token: 0x0600226B RID: 8811 RVA: 0x000C7118 File Offset: 0x000C5318
			public unsafe bool System.IAsyncResult.IsCompleted
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297023, XrefRangeEnd = 1297027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_IsCompleted_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170006AA RID: 1706
			// (get) Token: 0x0600226C RID: 8812 RVA: 0x000C7168 File Offset: 0x000C5368
			public unsafe WaitHandle System.IAsyncResult.AsyncWaitHandle
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297027, XrefRangeEnd = 1297031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_AsyncWaitHandle_Private_Virtual_Final_New_get_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr3) : null;
				}
			}

			// Token: 0x0600226D RID: 8813 RVA: 0x000C71C0 File Offset: 0x000C53C0
			// Note: this type is marked as 'beforefieldinit'.
			static TaskWrapperAsyncResult()
			{
				Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskToApm>.NativeClassPtr, "TaskWrapperAsyncResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr);
				TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr_Task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, "Task");
				TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, "_state");
				TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr__completedSynchronously = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, "_completedSynchronously");
				TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr__ctor_Internal_Void_Task_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, 100668391);
				TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_AsyncState_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, 100668392);
				TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_CompletedSynchronously_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, 100668393);
				TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_IsCompleted_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, 100668394);
				TaskToApm.TaskWrapperAsyncResult.NativeMethodInfoPtr_System_IAsyncResult_get_AsyncWaitHandle_Private_Virtual_Final_New_get_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm.TaskWrapperAsyncResult>.NativeClassPtr, 100668395);
			}

			// Token: 0x0600226E RID: 8814 RVA: 0x0000215C File Offset: 0x0000035C
			public TaskWrapperAsyncResult(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006A4 RID: 1700
			// (get) Token: 0x0600226F RID: 8815 RVA: 0x000C728C File Offset: 0x000C548C
			// (set) Token: 0x06002270 RID: 8816 RVA: 0x000C72C0 File Offset: 0x000C54C0
			public unsafe Task Task
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr_Task);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr_Task), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006A5 RID: 1701
			// (get) Token: 0x06002271 RID: 8817 RVA: 0x000C72E8 File Offset: 0x000C54E8
			// (set) Token: 0x06002272 RID: 8818 RVA: 0x000C731C File Offset: 0x000C551C
			public unsafe Object _state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr__state);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr__state), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006A6 RID: 1702
			// (get) Token: 0x06002273 RID: 8819 RVA: 0x000C7344 File Offset: 0x000C5544
			// (set) Token: 0x06002274 RID: 8820 RVA: 0x000C736C File Offset: 0x000C556C
			public unsafe bool _completedSynchronously
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr__completedSynchronously);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.TaskWrapperAsyncResult.NativeFieldInfoPtr__completedSynchronously)) = value;
				}
			}

			// Token: 0x0400202D RID: 8237
			private static readonly IntPtr NativeFieldInfoPtr_Task;

			// Token: 0x0400202E RID: 8238
			private static readonly IntPtr NativeFieldInfoPtr__state;

			// Token: 0x0400202F RID: 8239
			private static readonly IntPtr NativeFieldInfoPtr__completedSynchronously;

			// Token: 0x04002030 RID: 8240
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Task_Object_Boolean_0;

			// Token: 0x04002031 RID: 8241
			private static readonly IntPtr NativeMethodInfoPtr_System_IAsyncResult_get_AsyncState_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04002032 RID: 8242
			private static readonly IntPtr NativeMethodInfoPtr_System_IAsyncResult_get_CompletedSynchronously_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04002033 RID: 8243
			private static readonly IntPtr NativeMethodInfoPtr_System_IAsyncResult_get_IsCompleted_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04002034 RID: 8244
			private static readonly IntPtr NativeMethodInfoPtr_System_IAsyncResult_get_AsyncWaitHandle_Private_Virtual_Final_New_get_WaitHandle_0;
		}

		// Token: 0x020002BF RID: 703
		[ObfuscatedName("System.Threading.Tasks.TaskToApm/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique : Object
		{
			// Token: 0x06002275 RID: 8821 RVA: 0x000C7390 File Offset: 0x000C5590
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002276 RID: 8822 RVA: 0x000C73DC File Offset: 0x000C55DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _InvokeCallbackWhenTaskCompletes_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeMethodInfoPtr__InvokeCallbackWhenTaskCompletes_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002277 RID: 8823 RVA: 0x000C7420 File Offset: 0x000C5620
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique()
			{
				Il2CppClassPointerStore<TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskToApm>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique>.NativeClassPtr);
				TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique>.NativeClassPtr, "callback");
				TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeFieldInfoPtr_asyncResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique>.NativeClassPtr, "asyncResult");
				TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique>.NativeClassPtr, 100668396);
				TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeMethodInfoPtr__InvokeCallbackWhenTaskCompletes_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique>.NativeClassPtr, 100668397);
			}

			// Token: 0x06002278 RID: 8824 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006AB RID: 1707
			// (get) Token: 0x06002279 RID: 8825 RVA: 0x000C749C File Offset: 0x000C569C
			// (set) Token: 0x0600227A RID: 8826 RVA: 0x000C74D0 File Offset: 0x000C56D0
			public unsafe AsyncCallback callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006AC RID: 1708
			// (get) Token: 0x0600227B RID: 8827 RVA: 0x000C74F8 File Offset: 0x000C56F8
			// (set) Token: 0x0600227C RID: 8828 RVA: 0x000C752C File Offset: 0x000C572C
			public unsafe IAsyncResult asyncResult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeFieldInfoPtr_asyncResult);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskToApm.ObjectCompilerGeneratedNPrivateSealedAscaIAasUnique.NativeFieldInfoPtr_asyncResult), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002035 RID: 8245
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x04002036 RID: 8246
			private static readonly IntPtr NativeFieldInfoPtr_asyncResult;

			// Token: 0x04002037 RID: 8247
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002038 RID: 8248
			private static readonly IntPtr NativeMethodInfoPtr__InvokeCallbackWhenTaskCompletes_b__0_Internal_Void_0;
		}

		// Token: 0x020002C0 RID: 704
		private sealed class MethodInfoStoreGeneric_End_Public_Static_TResult_IAsyncResult_0<TResult>
		{
			// Token: 0x04002039 RID: 8249
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskToApm.NativeMethodInfoPtr_End_Public_Static_TResult_IAsyncResult_0, Il2CppClassPointerStore<TaskToApm>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}
	}
}
