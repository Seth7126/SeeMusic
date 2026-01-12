using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200031C RID: 796
	public sealed class SynchronizationContextAwaitTaskContinuation : AwaitTaskContinuation
	{
		// Token: 0x060025F4 RID: 9716 RVA: 0x000D9174 File Offset: 0x000D7374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301703, XrefRangeEnd = 1301705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SynchronizationContextAwaitTaskContinuation(SynchronizationContext context, Action action, bool flowExecutionContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flowExecutionContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_SynchronizationContext_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000D9204 File Offset: 0x000D7404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301705, XrefRangeEnd = 1301714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Run(Task ignored, bool canInlineContinuationTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ignored);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canInlineContinuationTask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Final_Void_Task_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000D9270 File Offset: 0x000D7470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301714, XrefRangeEnd = 1301720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PostAction(Object state)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr_PostAction_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000D92BC File Offset: 0x000D74BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301720, XrefRangeEnd = 1301735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextCallback GetPostActionCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr_GetPostActionCallback_Private_Static_ContextCallback_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr3) : null;
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x000D9304 File Offset: 0x000D7504
		// Note: this type is marked as 'beforefieldinit'.
		static SynchronizationContextAwaitTaskContinuation()
		{
			Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "SynchronizationContextAwaitTaskContinuation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr);
			SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_s_postCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, "s_postCallback");
			SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_s_postActionCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, "s_postActionCallback");
			SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_m_syncContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, "m_syncContext");
			SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr__ctor_Internal_Void_SynchronizationContext_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, 100668790);
			SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr_Run_Internal_Virtual_Final_Void_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, 100668791);
			SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr_PostAction_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, 100668792);
			SynchronizationContextAwaitTaskContinuation.NativeMethodInfoPtr_GetPostActionCallback_Private_Static_ContextCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, 100668793);
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x000D93C0 File Offset: 0x000D75C0
		public SynchronizationContextAwaitTaskContinuation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x000D93CC File Offset: 0x000D75CC
		// (set) Token: 0x060025FB RID: 9723 RVA: 0x000D93F7 File Offset: 0x000D75F7
		public unsafe static SendOrPostCallback s_postCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_s_postCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SendOrPostCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_s_postCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x060025FC RID: 9724 RVA: 0x000D940C File Offset: 0x000D760C
		// (set) Token: 0x060025FD RID: 9725 RVA: 0x000D9437 File Offset: 0x000D7637
		public unsafe static ContextCallback s_postActionCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_s_postActionCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_s_postActionCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x000D944C File Offset: 0x000D764C
		// (set) Token: 0x060025FF RID: 9727 RVA: 0x000D9480 File Offset: 0x000D7680
		public unsafe SynchronizationContext m_syncContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_m_syncContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizationContextAwaitTaskContinuation.NativeFieldInfoPtr_m_syncContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022AA RID: 8874
		private static readonly IntPtr NativeFieldInfoPtr_s_postCallback;

		// Token: 0x040022AB RID: 8875
		private static readonly IntPtr NativeFieldInfoPtr_s_postActionCallback;

		// Token: 0x040022AC RID: 8876
		private static readonly IntPtr NativeFieldInfoPtr_m_syncContext;

		// Token: 0x040022AD RID: 8877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SynchronizationContext_Action_Boolean_0;

		// Token: 0x040022AE RID: 8878
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Virtual_Final_Void_Task_Boolean_0;

		// Token: 0x040022AF RID: 8879
		private static readonly IntPtr NativeMethodInfoPtr_PostAction_Private_Static_Void_Object_0;

		// Token: 0x040022B0 RID: 8880
		private static readonly IntPtr NativeMethodInfoPtr_GetPostActionCallback_Private_Static_ContextCallback_0;

		// Token: 0x0200031D RID: 797
		[ObfuscatedName("System.Threading.Tasks.SynchronizationContextAwaitTaskContinuation/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06002600 RID: 9728 RVA: 0x000D94A8 File Offset: 0x000D76A8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002601 RID: 9729 RVA: 0x000D94F4 File Offset: 0x000D76F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301699, XrefRangeEnd = 1301703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__7_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__7_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002602 RID: 9730 RVA: 0x000D9550 File Offset: 0x000D7750
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668796);
				SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__7_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668797);
			}

			// Token: 0x06002603 RID: 9731 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000799 RID: 1945
			// (get) Token: 0x06002604 RID: 9732 RVA: 0x000D95B8 File Offset: 0x000D77B8
			// (set) Token: 0x06002605 RID: 9733 RVA: 0x000D95E3 File Offset: 0x000D77E3
			public unsafe static SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SynchronizationContextAwaitTaskContinuation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040022B1 RID: 8881
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040022B2 RID: 8882
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040022B3 RID: 8883
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__7_0_Internal_Void_Object_0;
		}
	}
}
