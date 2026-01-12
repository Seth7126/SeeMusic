using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000330 RID: 816
	public sealed class SynchronizationContextTaskScheduler : TaskScheduler
	{
		// Token: 0x06002695 RID: 9877 RVA: 0x000DC794 File Offset: 0x000DA994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302356, XrefRangeEnd = 1302369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SynchronizationContextTaskScheduler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextTaskScheduler.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x000DC7E0 File Offset: 0x000DA9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302369, XrefRangeEnd = 1302374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void QueueTask(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextTaskScheduler.NativeMethodInfoPtr_QueueTask_FamOrAssem_Virtual_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000DC83C File Offset: 0x000DAA3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302374, XrefRangeEnd = 1302375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextTaskScheduler.NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Virtual_Boolean_Task_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x000DC8B8 File Offset: 0x000DAAB8
		public unsafe override int MaximumConcurrencyLevel
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextTaskScheduler.NativeMethodInfoPtr_get_MaximumConcurrencyLevel_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000DC908 File Offset: 0x000DAB08
		// Note: this type is marked as 'beforefieldinit'.
		static SynchronizationContextTaskScheduler()
		{
			Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "SynchronizationContextTaskScheduler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr);
			SynchronizationContextTaskScheduler.NativeFieldInfoPtr_m_synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr, "m_synchronizationContext");
			SynchronizationContextTaskScheduler.NativeFieldInfoPtr_s_postCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr, "s_postCallback");
			SynchronizationContextTaskScheduler.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr, 100668869);
			SynchronizationContextTaskScheduler.NativeMethodInfoPtr_QueueTask_FamOrAssem_Virtual_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr, 100668870);
			SynchronizationContextTaskScheduler.NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Virtual_Boolean_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr, 100668871);
			SynchronizationContextTaskScheduler.NativeMethodInfoPtr_get_MaximumConcurrencyLevel_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr, 100668872);
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000DC9B0 File Offset: 0x000DABB0
		public SynchronizationContextTaskScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600269B RID: 9883 RVA: 0x000DC9BC File Offset: 0x000DABBC
		// (set) Token: 0x0600269C RID: 9884 RVA: 0x000DC9F0 File Offset: 0x000DABF0
		public unsafe SynchronizationContext m_synchronizationContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizationContextTaskScheduler.NativeFieldInfoPtr_m_synchronizationContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizationContextTaskScheduler.NativeFieldInfoPtr_m_synchronizationContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600269D RID: 9885 RVA: 0x000DCA18 File Offset: 0x000DAC18
		// (set) Token: 0x0600269E RID: 9886 RVA: 0x000DCA43 File Offset: 0x000DAC43
		public unsafe static SendOrPostCallback s_postCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContextTaskScheduler.NativeFieldInfoPtr_s_postCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SendOrPostCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContextTaskScheduler.NativeFieldInfoPtr_s_postCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002319 RID: 8985
		private static readonly IntPtr NativeFieldInfoPtr_m_synchronizationContext;

		// Token: 0x0400231A RID: 8986
		private static readonly IntPtr NativeFieldInfoPtr_s_postCallback;

		// Token: 0x0400231B RID: 8987
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400231C RID: 8988
		private static readonly IntPtr NativeMethodInfoPtr_QueueTask_FamOrAssem_Virtual_Void_Task_0;

		// Token: 0x0400231D RID: 8989
		private static readonly IntPtr NativeMethodInfoPtr_TryExecuteTaskInline_Protected_Virtual_Boolean_Task_Boolean_0;

		// Token: 0x0400231E RID: 8990
		private static readonly IntPtr NativeMethodInfoPtr_get_MaximumConcurrencyLevel_Public_Virtual_get_Int32_0;

		// Token: 0x02000331 RID: 817
		[ObfuscatedName("System.Threading.Tasks.SynchronizationContextTaskScheduler/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x0600269F RID: 9887 RVA: 0x000DCA58 File Offset: 0x000DAC58
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026A0 RID: 9888 RVA: 0x000DCAA4 File Offset: 0x000DACA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302335, XrefRangeEnd = 1302356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__8_0(Object s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__8_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060026A1 RID: 9889 RVA: 0x000DCB00 File Offset: 0x000DAD00
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SynchronizationContextTaskScheduler>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668875);
				SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__8_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668876);
			}

			// Token: 0x060026A2 RID: 9890 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007C1 RID: 1985
			// (get) Token: 0x060026A3 RID: 9891 RVA: 0x000DCB68 File Offset: 0x000DAD68
			// (set) Token: 0x060026A4 RID: 9892 RVA: 0x000DCB93 File Offset: 0x000DAD93
			public unsafe static SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SynchronizationContextTaskScheduler.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400231F RID: 8991
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04002320 RID: 8992
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002321 RID: 8993
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__8_0_Internal_Void_Object_0;
		}
	}
}
