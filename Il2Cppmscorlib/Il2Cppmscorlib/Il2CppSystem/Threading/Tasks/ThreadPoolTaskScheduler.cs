using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000333 RID: 819
	public sealed class ThreadPoolTaskScheduler : TaskScheduler
	{
		// Token: 0x060026AC RID: 9900 RVA: 0x000DCD20 File Offset: 0x000DAF20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302388, XrefRangeEnd = 1302392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadPoolTaskScheduler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000DCD6C File Offset: 0x000DAF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302392, XrefRangeEnd = 1302432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void QueueTask(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.NativeMethodInfoPtr_QueueTask_FamOrAssem_Virtual_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000DCDC8 File Offset: 0x000DAFC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302432, XrefRangeEnd = 1302433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Virtual_Boolean_Task_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000DCE44 File Offset: 0x000DB044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302433, XrefRangeEnd = 1302434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool TryDequeue(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.NativeMethodInfoPtr_TryDequeue_FamOrAssem_Virtual_Boolean_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x000DCEAC File Offset: 0x000DB0AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302434, XrefRangeEnd = 1302435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void NotifyWorkItemProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x000DCEF0 File Offset: 0x000DB0F0
		public unsafe override bool RequiresAtomicStartTransition
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.NativeMethodInfoPtr_get_RequiresAtomicStartTransition_Internal_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x000DCF40 File Offset: 0x000DB140
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadPoolTaskScheduler()
		{
			Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ThreadPoolTaskScheduler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr);
			ThreadPoolTaskScheduler.NativeFieldInfoPtr_s_longRunningThreadWork = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, "s_longRunningThreadWork");
			ThreadPoolTaskScheduler.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, 100668878);
			ThreadPoolTaskScheduler.NativeMethodInfoPtr_QueueTask_FamOrAssem_Virtual_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, 100668879);
			ThreadPoolTaskScheduler.NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Virtual_Boolean_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, 100668880);
			ThreadPoolTaskScheduler.NativeMethodInfoPtr_TryDequeue_FamOrAssem_Virtual_Boolean_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, 100668881);
			ThreadPoolTaskScheduler.NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, 100668882);
			ThreadPoolTaskScheduler.NativeMethodInfoPtr_get_RequiresAtomicStartTransition_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, 100668883);
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x000DC9B0 File Offset: 0x000DABB0
		public ThreadPoolTaskScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x000DCFFC File Offset: 0x000DB1FC
		// (set) Token: 0x060026B5 RID: 9909 RVA: 0x000DD027 File Offset: 0x000DB227
		public unsafe static ParameterizedThreadStart s_longRunningThreadWork
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadPoolTaskScheduler.NativeFieldInfoPtr_s_longRunningThreadWork, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParameterizedThreadStart>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadPoolTaskScheduler.NativeFieldInfoPtr_s_longRunningThreadWork, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002325 RID: 8997
		private static readonly IntPtr NativeFieldInfoPtr_s_longRunningThreadWork;

		// Token: 0x04002326 RID: 8998
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04002327 RID: 8999
		private static readonly IntPtr NativeMethodInfoPtr_QueueTask_FamOrAssem_Virtual_Void_Task_0;

		// Token: 0x04002328 RID: 9000
		private static readonly IntPtr NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Virtual_Boolean_Task_Boolean_0;

		// Token: 0x04002329 RID: 9001
		private static readonly IntPtr NativeMethodInfoPtr_TryDequeue_FamOrAssem_Virtual_Boolean_Task_0;

		// Token: 0x0400232A RID: 9002
		private static readonly IntPtr NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Virtual_Void_0;

		// Token: 0x0400232B RID: 9003
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiresAtomicStartTransition_Internal_Virtual_get_Boolean_0;

		// Token: 0x02000334 RID: 820
		[ObfuscatedName("System.Threading.Tasks.ThreadPoolTaskScheduler/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x060026B6 RID: 9910 RVA: 0x000DD03C File Offset: 0x000DB23C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026B7 RID: 9911 RVA: 0x000DD088 File Offset: 0x000DB288
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302383, XrefRangeEnd = 1302388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__10_0(Object s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__10_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060026B8 RID: 9912 RVA: 0x000DD0E4 File Offset: 0x000DB2E4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadPoolTaskScheduler>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668886);
				ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__10_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668887);
			}

			// Token: 0x060026B9 RID: 9913 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007C6 RID: 1990
			// (get) Token: 0x060026BA RID: 9914 RVA: 0x000DD14C File Offset: 0x000DB34C
			// (set) Token: 0x060026BB RID: 9915 RVA: 0x000DD177 File Offset: 0x000DB377
			public unsafe static ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ThreadPoolTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400232C RID: 9004
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400232D RID: 9005
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400232E RID: 9006
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__10_0_Internal_Void_Object_0;
		}
	}
}
