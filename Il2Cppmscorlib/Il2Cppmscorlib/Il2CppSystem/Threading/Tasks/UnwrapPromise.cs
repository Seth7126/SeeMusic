using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000314 RID: 788
	public sealed class UnwrapPromise<TResult> : Task<TResult>
	{
		// Token: 0x060025B7 RID: 9655 RVA: 0x000D7E9C File Offset: 0x000D609C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301417, XrefRangeEnd = 1301432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnwrapPromise(Task outerTask, bool lookForOce)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outerTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookForOce;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Task_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x000D7F14 File Offset: 0x000D6114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301432, XrefRangeEnd = 1301440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Invoke(Task completingTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x000D7F70 File Offset: 0x000D6170
		[CallerCount(0)]
		public unsafe void InvokeCore(Task completingTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr_InvokeCore_Private_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x000D7FCC File Offset: 0x000D61CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301440, XrefRangeEnd = 1301500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeCoreAsync(Task completingTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr_InvokeCoreAsync_Private_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x000D8028 File Offset: 0x000D6228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301500, XrefRangeEnd = 1301508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessCompletedOuterTask(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr_ProcessCompletedOuterTask_Private_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x000D8084 File Offset: 0x000D6284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301508, XrefRangeEnd = 1301545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetFromTask(Task task, bool lookForOce)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookForOce;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr_TrySetFromTask_Private_Boolean_Task_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x000D8100 File Offset: 0x000D6300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301545, XrefRangeEnd = 1301547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessInnerTask(Task task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr_ProcessInnerTask_Private_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x000D815C File Offset: 0x000D635C
		public unsafe bool InvokeMayRunArbitraryCode
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x000D81AC File Offset: 0x000D63AC
		// Note: this type is marked as 'beforefieldinit'.
		static UnwrapPromise()
		{
			Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "UnwrapPromise`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr);
			UnwrapPromise<TResult>.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, "_state");
			UnwrapPromise<TResult>.NativeFieldInfoPtr__lookForOce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, "_lookForOce");
			UnwrapPromise<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668766);
			UnwrapPromise<TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668767);
			UnwrapPromise<TResult>.NativeMethodInfoPtr_InvokeCore_Private_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668768);
			UnwrapPromise<TResult>.NativeMethodInfoPtr_InvokeCoreAsync_Private_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668769);
			UnwrapPromise<TResult>.NativeMethodInfoPtr_ProcessCompletedOuterTask_Private_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668770);
			UnwrapPromise<TResult>.NativeMethodInfoPtr_TrySetFromTask_Private_Boolean_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668771);
			UnwrapPromise<TResult>.NativeMethodInfoPtr_ProcessInnerTask_Private_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668772);
			UnwrapPromise<TResult>.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, 100668773);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x000C8C9A File Offset: 0x000C6E9A
		public UnwrapPromise(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x000D82E0 File Offset: 0x000D64E0
		// (set) Token: 0x060025C2 RID: 9666 RVA: 0x000D8308 File Offset: 0x000D6508
		public unsafe byte _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnwrapPromise<TResult>.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnwrapPromise<TResult>.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x000D832C File Offset: 0x000D652C
		// (set) Token: 0x060025C4 RID: 9668 RVA: 0x000D8354 File Offset: 0x000D6554
		public unsafe bool _lookForOce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnwrapPromise<TResult>.NativeFieldInfoPtr__lookForOce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnwrapPromise<TResult>.NativeFieldInfoPtr__lookForOce)) = value;
			}
		}

		// Token: 0x04002288 RID: 8840
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x04002289 RID: 8841
		private static readonly IntPtr NativeFieldInfoPtr__lookForOce;

		// Token: 0x0400228A RID: 8842
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Task_Boolean_0;

		// Token: 0x0400228B RID: 8843
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0;

		// Token: 0x0400228C RID: 8844
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCore_Private_Void_Task_0;

		// Token: 0x0400228D RID: 8845
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCoreAsync_Private_Void_Task_0;

		// Token: 0x0400228E RID: 8846
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCompletedOuterTask_Private_Void_Task_0;

		// Token: 0x0400228F RID: 8847
		private static readonly IntPtr NativeMethodInfoPtr_TrySetFromTask_Private_Boolean_Task_Boolean_0;

		// Token: 0x04002290 RID: 8848
		private static readonly IntPtr NativeMethodInfoPtr_ProcessInnerTask_Private_Void_Task_0;

		// Token: 0x04002291 RID: 8849
		private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x02000315 RID: 789
		[ObfuscatedName("System.Threading.Tasks.UnwrapPromise`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TRWaUnique : Object
		{
			// Token: 0x060025C5 RID: 9669 RVA: 0x000D8378 File Offset: 0x000D6578
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TRWaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060025C6 RID: 9670 RVA: 0x000D83C4 File Offset: 0x000D65C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301414, XrefRangeEnd = 1301417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _InvokeCoreAsync_b__8_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeMethodInfoPtr__InvokeCoreAsync_b__8_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060025C7 RID: 9671 RVA: 0x000D8420 File Offset: 0x000D6620
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TRWaUnique()
			{
				Il2CppClassPointerStore<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnwrapPromise<TResult>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>.NativeClassPtr);
				UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>.NativeClassPtr, "<>9");
				UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>.NativeClassPtr, "<>9__8_0");
				UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>.NativeClassPtr, 100668775);
				UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeMethodInfoPtr__InvokeCoreAsync_b__8_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>.NativeClassPtr, 100668776);
			}

			// Token: 0x060025C8 RID: 9672 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealed1TRWaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700078D RID: 1933
			// (get) Token: 0x060025C9 RID: 9673 RVA: 0x000D84D8 File Offset: 0x000D66D8
			// (set) Token: 0x060025CA RID: 9674 RVA: 0x000D8503 File Offset: 0x000D6703
			public unsafe static UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700078E RID: 1934
			// (get) Token: 0x060025CB RID: 9675 RVA: 0x000D8518 File Offset: 0x000D6718
			// (set) Token: 0x060025CC RID: 9676 RVA: 0x000D8543 File Offset: 0x000D6743
			public unsafe static WaitCallback __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnwrapPromise<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRWaUnique.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002292 RID: 8850
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04002293 RID: 8851
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04002294 RID: 8852
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002295 RID: 8853
			private static readonly IntPtr NativeMethodInfoPtr__InvokeCoreAsync_b__8_0_Internal_Void_Object_0;
		}
	}
}
