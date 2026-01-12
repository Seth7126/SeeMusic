using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace NatML
{
	// Token: 0x02000007 RID: 7
	public sealed class MLAsyncPredictor<TOutput> : Object
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000250C File Offset: 0x0000070C
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000255C File Offset: 0x0000075C
		public unsafe bool readyForPrediction
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_get_readyForPrediction_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_set_readyForPrediction_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000025B0 File Offset: 0x000007B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119421, XrefRangeEnd = 1119430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TOutput> Predict(Il2CppReferenceArray<MLFeature> inputs = null)
		{
			if (inputs == null)
			{
				inputs = new Il2CppReferenceArray<MLFeature>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_Predict_Public_Virtual_Final_New_Task_1_TOutput_Il2CppReferenceArray_1_MLFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TOutput>>(intPtr3) : null;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002634 File Offset: 0x00000834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119430, XrefRangeEnd = 1119439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002678 File Offset: 0x00000878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119439, XrefRangeEnd = 1119470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAsyncPredictor(IMLPredictor<TOutput> predictor)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(predictor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAsyncPredictor<TOutput>.NativeMethodInfoPtr__ctor_Internal_Void_IMLPredictor_1_TOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000026DA File Offset: 0x000008DA
		public Task<TOutput> Predict(params MLFeature[] inputs)
		{
			return this.Predict(new Il2CppReferenceArray<MLFeature>(inputs));
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000026EC File Offset: 0x000008EC
		// Note: this type is marked as 'beforefieldinit'.
		static MLAsyncPredictor()
		{
			Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLAsyncPredictor`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOutput>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr);
			MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_predictor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, "predictor");
			MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, "<readyForPrediction>k__BackingField");
			MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, "queue");
			MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_fence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, "fence");
			MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_cts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, "cts");
			MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, "task");
			MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_get_readyForPrediction_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, 100663303);
			MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_set_readyForPrediction_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, 100663304);
			MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_Predict_Public_Virtual_Final_New_Task_1_TOutput_Il2CppReferenceArray_1_MLFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, 100663305);
			MLAsyncPredictor<TOutput>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, 100663306);
			MLAsyncPredictor<TOutput>.NativeMethodInfoPtr__ctor_Internal_Void_IMLPredictor_1_TOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, 100663307);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002833 File Offset: 0x00000A33
		public MLAsyncPredictor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000283C File Offset: 0x00000A3C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002870 File Offset: 0x00000A70
		public unsafe IMLPredictor<TOutput> predictor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_predictor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMLPredictor<TOutput>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_predictor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002898 File Offset: 0x00000A98
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000028C0 File Offset: 0x00000AC0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000028E4 File Offset: 0x00000AE4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002918 File Offset: 0x00000B18
		public unsafe ConcurrentQueue<ValueTuple<Il2CppReferenceArray<MLFeature>, TaskCompletionSource<TOutput>>> queue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_queue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<ValueTuple<Il2CppReferenceArray<MLFeature>, TaskCompletionSource<TOutput>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_queue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002974 File Offset: 0x00000B74
		public unsafe AutoResetEvent fence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_fence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AutoResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_fence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000299C File Offset: 0x00000B9C
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000029D0 File Offset: 0x00000BD0
		public unsafe CancellationTokenSource cts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_cts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_cts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000029F8 File Offset: 0x00000BF8
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002A2C File Offset: 0x00000C2C
		public unsafe Task task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.NativeFieldInfoPtr_task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_predictor;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_queue;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_fence;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_cts;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_task;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_get_readyForPrediction_Public_get_Boolean_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_set_readyForPrediction_Private_set_Void_Boolean_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_Predict_Public_Virtual_Final_New_Task_1_TOutput_Il2CppReferenceArray_1_MLFeature_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IMLPredictor_1_TOutput_0;

		// Token: 0x02000008 RID: 8
		[ObfuscatedName("NatML.MLAsyncPredictor`1/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique : Object
		{
			// Token: 0x0600002A RID: 42 RVA: 0x00002A54 File Offset: 0x00000C54
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600002B RID: 43 RVA: 0x00002AA0 File Offset: 0x00000CA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119410, XrefRangeEnd = 1119421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600002C RID: 44 RVA: 0x00002AE4 File Offset: 0x00000CE4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique()
			{
				Il2CppClassPointerStore<MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>>.NativeClassPtr, "<>c__DisplayClass11_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOutput>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique>.NativeClassPtr);
				MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeFieldInfoPtr_field_Public_MLAsyncPredictor_1_TOutput_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique>.NativeClassPtr, "<>4__this");
				MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeFieldInfoPtr_predictor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique>.NativeClassPtr, "predictor");
				MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique>.NativeClassPtr, 100663308);
				MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique>.NativeClassPtr, 100663309);
			}

			// Token: 0x0600002D RID: 45 RVA: 0x00002833 File Offset: 0x00000A33
			public ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600002E RID: 46 RVA: 0x00002B9C File Offset: 0x00000D9C
			// (set) Token: 0x0600002F RID: 47 RVA: 0x00002BD0 File Offset: 0x00000DD0
			public unsafe MLAsyncPredictor<TOutput> field_Public_MLAsyncPredictor_1_TOutput_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeFieldInfoPtr_field_Public_MLAsyncPredictor_1_TOutput_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLAsyncPredictor<TOutput>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeFieldInfoPtr_field_Public_MLAsyncPredictor_1_TOutput_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000030 RID: 48 RVA: 0x00002BF8 File Offset: 0x00000DF8
			// (set) Token: 0x06000031 RID: 49 RVA: 0x00002C2C File Offset: 0x00000E2C
			public unsafe IMLPredictor<TOutput> predictor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeFieldInfoPtr_predictor);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMLPredictor<TOutput>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAsyncPredictor<TOutput>.ObjectCompilerGeneratedNPrivateSealedML1TOIMpr1TOUnique.NativeFieldInfoPtr_predictor), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000014 RID: 20
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MLAsyncPredictor_1_TOutput_0;

			// Token: 0x04000015 RID: 21
			private static readonly IntPtr NativeFieldInfoPtr_predictor;

			// Token: 0x04000016 RID: 22
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000017 RID: 23
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Void_0;
		}
	}
}
