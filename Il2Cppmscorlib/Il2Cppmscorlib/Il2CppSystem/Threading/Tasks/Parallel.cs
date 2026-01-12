using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002CB RID: 715
	public static class Parallel : Object
	{
		// Token: 0x060022F1 RID: 8945 RVA: 0x000C98D4 File Offset: 0x000C7AD4
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1297443, RefRangeEnd = 1297468, XrefRangeStart = 1297438, XrefRangeEnd = 1297443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Invoke(Il2CppReferenceArray<Action> actions = null)
		{
			if (actions == null)
			{
				actions = new Il2CppReferenceArray<Action>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(actions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.NativeMethodInfoPtr_Invoke_Public_Static_Void_Il2CppReferenceArray_1_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000C9934 File Offset: 0x000C7B34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297619, RefRangeEnd = 1297620, XrefRangeStart = 1297468, XrefRangeEnd = 1297619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Invoke(ParallelOptions parallelOptions, Il2CppReferenceArray<Action> actions = null)
		{
			if (actions == null)
			{
				actions = new Il2CppReferenceArray<Action>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parallelOptions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.NativeMethodInfoPtr_Invoke_Public_Static_Void_ParallelOptions_Il2CppReferenceArray_1_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000C99AC File Offset: 0x000C7BAC
		[CallerCount(90)]
		[CachedScanResults(RefRangeStart = 1297626, RefRangeEnd = 1297716, XrefRangeStart = 1297620, XrefRangeEnd = 1297626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParallelLoopResult For(int fromInclusive, int toExclusive, ParallelOptions parallelOptions, Action<int> body)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fromInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parallelOptions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.NativeMethodInfoPtr_For_Public_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ParallelLoopResult(intPtr);
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x000C9A40 File Offset: 0x000C7C40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297717, RefRangeEnd = 1297718, XrefRangeStart = 1297716, XrefRangeEnd = 1297717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckTimeoutReached(int timeoutOccursAt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeoutOccursAt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.NativeMethodInfoPtr_CheckTimeoutReached_Private_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000C9A94 File Offset: 0x000C7C94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297719, RefRangeEnd = 1297720, XrefRangeStart = 1297718, XrefRangeEnd = 1297719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ComputeTimeoutPoint(int timeoutLength)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeoutLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.NativeMethodInfoPtr_ComputeTimeoutPoint_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000C9AE8 File Offset: 0x000C7CE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297804, RefRangeEnd = 1297805, XrefRangeStart = 1297720, XrefRangeEnd = 1297804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParallelLoopResult ForWorker<TLocal>(int fromInclusive, int toExclusive, ParallelOptions parallelOptions, Action<int> body, Action<int, ParallelLoopState> bodyWithState, Func<int, ParallelLoopState, TLocal, TLocal> bodyWithLocal, Func<TLocal> localInit, Action<TLocal> localFinally)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fromInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parallelOptions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bodyWithState);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bodyWithLocal);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localInit);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localFinally);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.MethodInfoStoreGeneric_ForWorker_Private_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_Action_2_Int32_ParallelLoopState_Func_4_Int32_ParallelLoopState_TLocal_TLocal_Func_1_TLocal_Action_1_TLocal_0<TLocal>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ParallelLoopResult(intPtr);
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000C9BDC File Offset: 0x000C7DDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297844, RefRangeEnd = 1297845, XrefRangeStart = 1297805, XrefRangeEnd = 1297844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static OperationCanceledException ReduceToSingleCancellationException(ICollection exceptions, CancellationToken cancelToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancelToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.NativeMethodInfoPtr_ReduceToSingleCancellationException_Private_Static_OperationCanceledException_ICollection_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OperationCanceledException>(intPtr3) : null;
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000C9C58 File Offset: 0x000C7E58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1297872, RefRangeEnd = 1297875, XrefRangeStart = 1297845, XrefRangeEnd = 1297872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowSingleCancellationExceptionOrOtherException(ICollection exceptions, CancellationToken cancelToken, Exception otherException)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancelToken));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(otherException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.NativeMethodInfoPtr_ThrowSingleCancellationExceptionOrOtherException_Private_Static_Void_ICollection_CancellationToken_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x000C9CD8 File Offset: 0x000C7ED8
		// Note: this type is marked as 'beforefieldinit'.
		static Parallel()
		{
			Il2CppClassPointerStore<Parallel>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "Parallel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parallel>.NativeClassPtr);
			Parallel.NativeFieldInfoPtr_s_forkJoinContextID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel>.NativeClassPtr, "s_forkJoinContextID");
			Parallel.NativeFieldInfoPtr_s_defaultParallelOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel>.NativeClassPtr, "s_defaultParallelOptions");
			Parallel.NativeMethodInfoPtr_Invoke_Public_Static_Void_Il2CppReferenceArray_1_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668451);
			Parallel.NativeMethodInfoPtr_Invoke_Public_Static_Void_ParallelOptions_Il2CppReferenceArray_1_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668452);
			Parallel.NativeMethodInfoPtr_For_Public_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668453);
			Parallel.NativeMethodInfoPtr_CheckTimeoutReached_Private_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668454);
			Parallel.NativeMethodInfoPtr_ComputeTimeoutPoint_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668455);
			Parallel.NativeMethodInfoPtr_ForWorker_Private_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_Action_2_Int32_ParallelLoopState_Func_4_Int32_ParallelLoopState_TLocal_TLocal_Func_1_TLocal_Action_1_TLocal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668456);
			Parallel.NativeMethodInfoPtr_ReduceToSingleCancellationException_Private_Static_OperationCanceledException_ICollection_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668457);
			Parallel.NativeMethodInfoPtr_ThrowSingleCancellationExceptionOrOtherException_Private_Static_Void_ICollection_CancellationToken_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel>.NativeClassPtr, 100668458);
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x0000215C File Offset: 0x0000035C
		public Parallel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060022FB RID: 8955 RVA: 0x000C9DD0 File Offset: 0x000C7FD0
		// (set) Token: 0x060022FC RID: 8956 RVA: 0x000C9DEE File Offset: 0x000C7FEE
		public unsafe static int s_forkJoinContextID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Parallel.NativeFieldInfoPtr_s_forkJoinContextID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Parallel.NativeFieldInfoPtr_s_forkJoinContextID, (void*)(&value));
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x000C9E00 File Offset: 0x000C8000
		// (set) Token: 0x060022FE RID: 8958 RVA: 0x000C9E2B File Offset: 0x000C802B
		public unsafe static ParallelOptions s_defaultParallelOptions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Parallel.NativeFieldInfoPtr_s_defaultParallelOptions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParallelOptions>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Parallel.NativeFieldInfoPtr_s_defaultParallelOptions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002080 RID: 8320
		private static readonly IntPtr NativeFieldInfoPtr_s_forkJoinContextID;

		// Token: 0x04002081 RID: 8321
		private static readonly IntPtr NativeFieldInfoPtr_s_defaultParallelOptions;

		// Token: 0x04002082 RID: 8322
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Static_Void_Il2CppReferenceArray_1_Action_0;

		// Token: 0x04002083 RID: 8323
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Static_Void_ParallelOptions_Il2CppReferenceArray_1_Action_0;

		// Token: 0x04002084 RID: 8324
		private static readonly IntPtr NativeMethodInfoPtr_For_Public_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_0;

		// Token: 0x04002085 RID: 8325
		private static readonly IntPtr NativeMethodInfoPtr_CheckTimeoutReached_Private_Static_Boolean_Int32_0;

		// Token: 0x04002086 RID: 8326
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTimeoutPoint_Private_Static_Int32_Int32_0;

		// Token: 0x04002087 RID: 8327
		private static readonly IntPtr NativeMethodInfoPtr_ForWorker_Private_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_Action_2_Int32_ParallelLoopState_Func_4_Int32_ParallelLoopState_TLocal_TLocal_Func_1_TLocal_Action_1_TLocal_0;

		// Token: 0x04002088 RID: 8328
		private static readonly IntPtr NativeMethodInfoPtr_ReduceToSingleCancellationException_Private_Static_OperationCanceledException_ICollection_CancellationToken_0;

		// Token: 0x04002089 RID: 8329
		private static readonly IntPtr NativeMethodInfoPtr_ThrowSingleCancellationExceptionOrOtherException_Private_Static_Void_ICollection_CancellationToken_Exception_0;

		// Token: 0x020002CC RID: 716
		[ObfuscatedName("System.Threading.Tasks.Parallel/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique : Object
		{
			// Token: 0x060022FF RID: 8959 RVA: 0x000C9E40 File Offset: 0x000C8040
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002300 RID: 8960 RVA: 0x000C9E8C File Offset: 0x000C808C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297336, XrefRangeEnd = 1297360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Invoke_b__0(ref Object state, int timeout, out bool replicationDelegateYieldedBeforeCompletion)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = IL2CPP.Il2CppObjectBaseToPtr(state);
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &replicationDelegateYieldedBeforeCompletion;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeMethodInfoPtr__Invoke_b__0_Internal_Void_byref_Object_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				state = ((intPtr4 == 0) ? null : new Object(intPtr4));
			}

			// Token: 0x06002301 RID: 8961 RVA: 0x000C9F2C File Offset: 0x000C812C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique()
			{
				Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parallel>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr);
				Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_actionsCopy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr, "actionsCopy");
				Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_parallelOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr, "parallelOptions");
				Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_actionIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr, "actionIndex");
				Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_exceptionQ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr, "exceptionQ");
				Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr, 100668460);
				Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeMethodInfoPtr__Invoke_b__0_Internal_Void_byref_Object_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique>.NativeClassPtr, 100668461);
			}

			// Token: 0x06002302 RID: 8962 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006D0 RID: 1744
			// (get) Token: 0x06002303 RID: 8963 RVA: 0x000C9FD0 File Offset: 0x000C81D0
			// (set) Token: 0x06002304 RID: 8964 RVA: 0x000CA004 File Offset: 0x000C8204
			public unsafe Il2CppReferenceArray<Action> actionsCopy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_actionsCopy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Action>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_actionsCopy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D1 RID: 1745
			// (get) Token: 0x06002305 RID: 8965 RVA: 0x000CA02C File Offset: 0x000C822C
			// (set) Token: 0x06002306 RID: 8966 RVA: 0x000CA060 File Offset: 0x000C8260
			public unsafe ParallelOptions parallelOptions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_parallelOptions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParallelOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_parallelOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D2 RID: 1746
			// (get) Token: 0x06002307 RID: 8967 RVA: 0x000CA088 File Offset: 0x000C8288
			// (set) Token: 0x06002308 RID: 8968 RVA: 0x000CA0B0 File Offset: 0x000C82B0
			public unsafe int actionIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_actionIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_actionIndex)) = value;
				}
			}

			// Token: 0x170006D3 RID: 1747
			// (get) Token: 0x06002309 RID: 8969 RVA: 0x000CA0D4 File Offset: 0x000C82D4
			// (set) Token: 0x0600230A RID: 8970 RVA: 0x000CA108 File Offset: 0x000C8308
			public unsafe ConcurrentQueue<Exception> exceptionQ
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_exceptionQ);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<Exception>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.ObjectCompilerGeneratedNPrivateSealedAcacPapaInCoac1ExexUnique.NativeFieldInfoPtr_exceptionQ), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400208A RID: 8330
			private static readonly IntPtr NativeFieldInfoPtr_actionsCopy;

			// Token: 0x0400208B RID: 8331
			private static readonly IntPtr NativeFieldInfoPtr_parallelOptions;

			// Token: 0x0400208C RID: 8332
			private static readonly IntPtr NativeFieldInfoPtr_actionIndex;

			// Token: 0x0400208D RID: 8333
			private static readonly IntPtr NativeFieldInfoPtr_exceptionQ;

			// Token: 0x0400208E RID: 8334
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400208F RID: 8335
			private static readonly IntPtr NativeMethodInfoPtr__Invoke_b__0_Internal_Void_byref_Object_Int32_byref_Boolean_0;
		}

		// Token: 0x020002CD RID: 717
		[ObfuscatedName("System.Threading.Tasks.Parallel/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique : Object
		{
			// Token: 0x0600230B RID: 8971 RVA: 0x000CA130 File Offset: 0x000C8330
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600230C RID: 8972 RVA: 0x000CA17C File Offset: 0x000C837C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297360, XrefRangeEnd = 1297366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConcurrentQueue<Exception> _Invoke_b__4_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeMethodInfoPtr__Invoke_b__4_1_Internal_ConcurrentQueue_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<Exception>>(intPtr3) : null;
			}

			// Token: 0x0600230D RID: 8973 RVA: 0x000CA1D4 File Offset: 0x000C83D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297366, XrefRangeEnd = 1297372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConcurrentQueue<Exception> _Invoke_b__4_2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeMethodInfoPtr__Invoke_b__4_2_Internal_ConcurrentQueue_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<Exception>>(intPtr3) : null;
			}

			// Token: 0x0600230E RID: 8974 RVA: 0x000CA22C File Offset: 0x000C842C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique()
			{
				Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parallel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr);
				Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr, "<>9");
				Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9__4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr, "<>9__4_1");
				Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9__4_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr, "<>9__4_2");
				Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr, 100668463);
				Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeMethodInfoPtr__Invoke_b__4_1_Internal_ConcurrentQueue_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr, 100668464);
				Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeMethodInfoPtr__Invoke_b__4_2_Internal_ConcurrentQueue_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>.NativeClassPtr, 100668465);
			}

			// Token: 0x0600230F RID: 8975 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006D4 RID: 1748
			// (get) Token: 0x06002310 RID: 8976 RVA: 0x000CA2D0 File Offset: 0x000C84D0
			// (set) Token: 0x06002311 RID: 8977 RVA: 0x000CA2FB File Offset: 0x000C84FB
			public unsafe static Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D5 RID: 1749
			// (get) Token: 0x06002312 RID: 8978 RVA: 0x000CA310 File Offset: 0x000C8510
			// (set) Token: 0x06002313 RID: 8979 RVA: 0x000CA33B File Offset: 0x000C853B
			public unsafe static Func<ConcurrentQueue<Exception>> __9__4_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9__4_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ConcurrentQueue<Exception>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9__4_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D6 RID: 1750
			// (get) Token: 0x06002314 RID: 8980 RVA: 0x000CA350 File Offset: 0x000C8550
			// (set) Token: 0x06002315 RID: 8981 RVA: 0x000CA37B File Offset: 0x000C857B
			public unsafe static Func<ConcurrentQueue<Exception>> __9__4_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9__4_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ConcurrentQueue<Exception>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Parallel.ObjectCompilerGeneratedNPrivateSealedObFu1CoEx1FuCoEx1Unique.NativeFieldInfoPtr___9__4_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002090 RID: 8336
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04002091 RID: 8337
			private static readonly IntPtr NativeFieldInfoPtr___9__4_1;

			// Token: 0x04002092 RID: 8338
			private static readonly IntPtr NativeFieldInfoPtr___9__4_2;

			// Token: 0x04002093 RID: 8339
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002094 RID: 8340
			private static readonly IntPtr NativeMethodInfoPtr__Invoke_b__4_1_Internal_ConcurrentQueue_1_Exception_0;

			// Token: 0x04002095 RID: 8341
			private static readonly IntPtr NativeMethodInfoPtr__Invoke_b__4_2_Internal_ConcurrentQueue_1_Exception_0;
		}

		// Token: 0x020002CE RID: 718
		[ObfuscatedName("System.Threading.Tasks.Parallel/<>c__DisplayClass19_0`1")]
		public sealed class __c__DisplayClass19_0<TLocal> : Object
		{
			// Token: 0x06002316 RID: 8982 RVA: 0x000CA390 File Offset: 0x000C8590
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass19_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.__c__DisplayClass19_0<TLocal>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002317 RID: 8983 RVA: 0x000CA3DC File Offset: 0x000C85DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297372, XrefRangeEnd = 1297379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ForWorker_b__0(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.__c__DisplayClass19_0<TLocal>.NativeMethodInfoPtr__ForWorker_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002318 RID: 8984 RVA: 0x000CA438 File Offset: 0x000C8638
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297379, XrefRangeEnd = 1297438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ForWorker_b__1(ref RangeWorker currentWorker, int timeout, out bool replicationDelegateYieldedBeforeCompletion)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(currentWorker);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &replicationDelegateYieldedBeforeCompletion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parallel.__c__DisplayClass19_0<TLocal>.NativeMethodInfoPtr__ForWorker_b__1_Internal_Void_byref_RangeWorker_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002319 RID: 8985 RVA: 0x000CA4BC File Offset: 0x000C86BC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass19_0()
			{
				Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parallel>.NativeClassPtr, "<>c__DisplayClass19_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TLocal>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr);
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_oce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "oce");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_parallelOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "parallelOptions");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_sharedPStateFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "sharedPStateFlags");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_rangeManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "rangeManager");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_forkJoinContextID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "forkJoinContextID");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_bodyWithState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "bodyWithState");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_bodyWithLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "bodyWithLocal");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_localInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "localInit");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "body");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_localFinally = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, "localFinally");
				Parallel.__c__DisplayClass19_0<TLocal>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, 100668466);
				Parallel.__c__DisplayClass19_0<TLocal>.NativeMethodInfoPtr__ForWorker_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, 100668467);
				Parallel.__c__DisplayClass19_0<TLocal>.NativeMethodInfoPtr__ForWorker_b__1_Internal_Void_byref_RangeWorker_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parallel.__c__DisplayClass19_0<TLocal>>.NativeClassPtr, 100668468);
			}

			// Token: 0x0600231A RID: 8986 RVA: 0x0000215C File Offset: 0x0000035C
			public __c__DisplayClass19_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006D7 RID: 1751
			// (get) Token: 0x0600231B RID: 8987 RVA: 0x000CA628 File Offset: 0x000C8828
			// (set) Token: 0x0600231C RID: 8988 RVA: 0x000CA65C File Offset: 0x000C885C
			public unsafe OperationCanceledException oce
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_oce);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OperationCanceledException>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_oce), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D8 RID: 1752
			// (get) Token: 0x0600231D RID: 8989 RVA: 0x000CA684 File Offset: 0x000C8884
			// (set) Token: 0x0600231E RID: 8990 RVA: 0x000CA6B8 File Offset: 0x000C88B8
			public unsafe ParallelOptions parallelOptions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_parallelOptions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParallelOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_parallelOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006D9 RID: 1753
			// (get) Token: 0x0600231F RID: 8991 RVA: 0x000CA6E0 File Offset: 0x000C88E0
			// (set) Token: 0x06002320 RID: 8992 RVA: 0x000CA714 File Offset: 0x000C8914
			public unsafe ParallelLoopStateFlags32 sharedPStateFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_sharedPStateFlags);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParallelLoopStateFlags32>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_sharedPStateFlags), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006DA RID: 1754
			// (get) Token: 0x06002321 RID: 8993 RVA: 0x000CA73C File Offset: 0x000C893C
			// (set) Token: 0x06002322 RID: 8994 RVA: 0x000CA770 File Offset: 0x000C8970
			public unsafe RangeManager rangeManager
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_rangeManager);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RangeManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_rangeManager), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006DB RID: 1755
			// (get) Token: 0x06002323 RID: 8995 RVA: 0x000CA798 File Offset: 0x000C8998
			// (set) Token: 0x06002324 RID: 8996 RVA: 0x000CA7C0 File Offset: 0x000C89C0
			public unsafe int forkJoinContextID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_forkJoinContextID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_forkJoinContextID)) = value;
				}
			}

			// Token: 0x170006DC RID: 1756
			// (get) Token: 0x06002325 RID: 8997 RVA: 0x000CA7E4 File Offset: 0x000C89E4
			// (set) Token: 0x06002326 RID: 8998 RVA: 0x000CA818 File Offset: 0x000C8A18
			public unsafe Action<int, ParallelLoopState> bodyWithState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_bodyWithState);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, ParallelLoopState>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_bodyWithState), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006DD RID: 1757
			// (get) Token: 0x06002327 RID: 8999 RVA: 0x000CA840 File Offset: 0x000C8A40
			// (set) Token: 0x06002328 RID: 9000 RVA: 0x000CA874 File Offset: 0x000C8A74
			public unsafe Func<int, ParallelLoopState, TLocal, TLocal> bodyWithLocal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_bodyWithLocal);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, ParallelLoopState, TLocal, TLocal>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_bodyWithLocal), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006DE RID: 1758
			// (get) Token: 0x06002329 RID: 9001 RVA: 0x000CA89C File Offset: 0x000C8A9C
			// (set) Token: 0x0600232A RID: 9002 RVA: 0x000CA8D0 File Offset: 0x000C8AD0
			public unsafe Func<TLocal> localInit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_localInit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TLocal>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_localInit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006DF RID: 1759
			// (get) Token: 0x0600232B RID: 9003 RVA: 0x000CA8F8 File Offset: 0x000C8AF8
			// (set) Token: 0x0600232C RID: 9004 RVA: 0x000CA92C File Offset: 0x000C8B2C
			public unsafe Action<int> body
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_body);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_body), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006E0 RID: 1760
			// (get) Token: 0x0600232D RID: 9005 RVA: 0x000CA954 File Offset: 0x000C8B54
			// (set) Token: 0x0600232E RID: 9006 RVA: 0x000CA988 File Offset: 0x000C8B88
			public unsafe Action<TLocal> localFinally
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_localFinally);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TLocal>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parallel.__c__DisplayClass19_0<TLocal>.NativeFieldInfoPtr_localFinally), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002096 RID: 8342
			private static readonly IntPtr NativeFieldInfoPtr_oce;

			// Token: 0x04002097 RID: 8343
			private static readonly IntPtr NativeFieldInfoPtr_parallelOptions;

			// Token: 0x04002098 RID: 8344
			private static readonly IntPtr NativeFieldInfoPtr_sharedPStateFlags;

			// Token: 0x04002099 RID: 8345
			private static readonly IntPtr NativeFieldInfoPtr_rangeManager;

			// Token: 0x0400209A RID: 8346
			private static readonly IntPtr NativeFieldInfoPtr_forkJoinContextID;

			// Token: 0x0400209B RID: 8347
			private static readonly IntPtr NativeFieldInfoPtr_bodyWithState;

			// Token: 0x0400209C RID: 8348
			private static readonly IntPtr NativeFieldInfoPtr_bodyWithLocal;

			// Token: 0x0400209D RID: 8349
			private static readonly IntPtr NativeFieldInfoPtr_localInit;

			// Token: 0x0400209E RID: 8350
			private static readonly IntPtr NativeFieldInfoPtr_body;

			// Token: 0x0400209F RID: 8351
			private static readonly IntPtr NativeFieldInfoPtr_localFinally;

			// Token: 0x040020A0 RID: 8352
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040020A1 RID: 8353
			private static readonly IntPtr NativeMethodInfoPtr__ForWorker_b__0_Internal_Void_Object_0;

			// Token: 0x040020A2 RID: 8354
			private static readonly IntPtr NativeMethodInfoPtr__ForWorker_b__1_Internal_Void_byref_RangeWorker_Int32_byref_Boolean_0;
		}

		// Token: 0x020002CF RID: 719
		private sealed class MethodInfoStoreGeneric_ForWorker_Private_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_Action_2_Int32_ParallelLoopState_Func_4_Int32_ParallelLoopState_TLocal_TLocal_Func_1_TLocal_Action_1_TLocal_0<TLocal>
		{
			// Token: 0x040020A3 RID: 8355
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Parallel.NativeMethodInfoPtr_ForWorker_Private_Static_ParallelLoopResult_Int32_Int32_ParallelOptions_Action_1_Int32_Action_2_Int32_ParallelLoopState_Func_4_Int32_ParallelLoopState_TLocal_TLocal_Func_1_TLocal_Action_1_TLocal_0, Il2CppClassPointerStore<Parallel>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TLocal>.NativeClassPtr)) }))));
		}
	}
}
