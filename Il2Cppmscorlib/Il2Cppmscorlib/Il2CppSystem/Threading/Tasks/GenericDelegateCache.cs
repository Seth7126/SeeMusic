using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002F2 RID: 754
	public static class GenericDelegateCache<TAntecedentResult, TResult> : Object
	{
		// Token: 0x06002444 RID: 9284 RVA: 0x000D05D0 File Offset: 0x000CE7D0
		// Note: this type is marked as 'beforefieldinit'.
		static GenericDelegateCache()
		{
			Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "GenericDelegateCache`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAntecedentResult>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>>.NativeClassPtr);
			GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAnyFuncDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>>.NativeClassPtr, "CWAnyFuncDelegate");
			GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAnyActionDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>>.NativeClassPtr, "CWAnyActionDelegate");
			GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAllFuncDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>>.NativeClassPtr, "CWAllFuncDelegate");
			GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAllActionDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>>.NativeClassPtr, "CWAllActionDelegate");
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x0000215C File Offset: 0x0000035C
		public GenericDelegateCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002446 RID: 9286 RVA: 0x000D06A0 File Offset: 0x000CE8A0
		// (set) Token: 0x06002447 RID: 9287 RVA: 0x000D06CB File Offset: 0x000CE8CB
		public unsafe static Func<Task<Task>, Object, TResult> CWAnyFuncDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAnyFuncDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Task>, Object, TResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAnyFuncDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06002448 RID: 9288 RVA: 0x000D06E0 File Offset: 0x000CE8E0
		// (set) Token: 0x06002449 RID: 9289 RVA: 0x000D070B File Offset: 0x000CE90B
		public unsafe static Func<Task<Task>, Object, TResult> CWAnyActionDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAnyActionDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Task>, Object, TResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAnyActionDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x000D0720 File Offset: 0x000CE920
		// (set) Token: 0x0600244B RID: 9291 RVA: 0x000D074B File Offset: 0x000CE94B
		public unsafe static Func<Task<Il2CppReferenceArray<Task<TAntecedentResult>>>, Object, TResult> CWAllFuncDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAllFuncDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Il2CppReferenceArray<Task<TAntecedentResult>>>, Object, TResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAllFuncDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x000D0760 File Offset: 0x000CE960
		// (set) Token: 0x0600244D RID: 9293 RVA: 0x000D078B File Offset: 0x000CE98B
		public unsafe static Func<Task<Il2CppReferenceArray<Task<TAntecedentResult>>>, Object, TResult> CWAllActionDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAllActionDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Il2CppReferenceArray<Task<TAntecedentResult>>>, Object, TResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDelegateCache<TAntecedentResult, TResult>.NativeFieldInfoPtr_CWAllActionDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002150 RID: 8528
		private static readonly IntPtr NativeFieldInfoPtr_CWAnyFuncDelegate;

		// Token: 0x04002151 RID: 8529
		private static readonly IntPtr NativeFieldInfoPtr_CWAnyActionDelegate;

		// Token: 0x04002152 RID: 8530
		private static readonly IntPtr NativeFieldInfoPtr_CWAllFuncDelegate;

		// Token: 0x04002153 RID: 8531
		private static readonly IntPtr NativeFieldInfoPtr_CWAllActionDelegate;

		// Token: 0x020002F3 RID: 755
		[ObfuscatedName("System.Threading.Tasks.GenericDelegateCache`2/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed2TATRUnique : Object
		{
			// Token: 0x0600244E RID: 9294 RVA: 0x000D07A0 File Offset: 0x000CE9A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed2TATRUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600244F RID: 9295 RVA: 0x000D07EC File Offset: 0x000CE9EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298702, XrefRangeEnd = 1298715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TResult __cctor_b__4_0(Task<Task> wrappedWinner, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(wrappedWinner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_TResult_Task_1_Task_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}

			// Token: 0x06002450 RID: 9296 RVA: 0x000D0868 File Offset: 0x000CEA68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298715, XrefRangeEnd = 1298724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TResult __cctor_b__4_1(Task<Task> wrappedWinner, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(wrappedWinner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_1_Internal_TResult_Task_1_Task_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}

			// Token: 0x06002451 RID: 9297 RVA: 0x000D08E4 File Offset: 0x000CEAE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298724, XrefRangeEnd = 1298732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TResult __cctor_b__4_2(Task<Il2CppReferenceArray<Task<TAntecedentResult>>> wrappedAntecedents, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(wrappedAntecedents);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_2_Internal_TResult_Task_1_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}

			// Token: 0x06002452 RID: 9298 RVA: 0x000D0960 File Offset: 0x000CEB60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298732, XrefRangeEnd = 1298737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TResult __cctor_b__4_3(Task<Il2CppReferenceArray<Task<TAntecedentResult>>> wrappedAntecedents, Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(wrappedAntecedents);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_3_Internal_TResult_Task_1_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}

			// Token: 0x06002453 RID: 9299 RVA: 0x000D09DC File Offset: 0x000CEBDC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed2TATRUnique()
			{
				Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAntecedentResult>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr);
				GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr, "<>9");
				GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr, 100668574);
				GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_TResult_Task_1_Task_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr, 100668575);
				GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_1_Internal_TResult_Task_1_Task_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr, 100668576);
				GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_2_Internal_TResult_Task_1_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr, 100668577);
				GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeMethodInfoPtr___cctor_b__4_3_Internal_TResult_Task_1_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>.NativeClassPtr, 100668578);
			}

			// Token: 0x06002454 RID: 9300 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealed2TATRUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000728 RID: 1832
			// (get) Token: 0x06002455 RID: 9301 RVA: 0x000D0ACC File Offset: 0x000CECCC
			// (set) Token: 0x06002456 RID: 9302 RVA: 0x000D0AF7 File Offset: 0x000CECF7
			public unsafe static GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GenericDelegateCache<TAntecedentResult, TResult>.ObjectCompilerGeneratedNPrivateSealed2TATRUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002154 RID: 8532
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04002155 RID: 8533
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002156 RID: 8534
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_TResult_Task_1_Task_Object_0;

			// Token: 0x04002157 RID: 8535
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_1_Internal_TResult_Task_1_Task_Object_0;

			// Token: 0x04002158 RID: 8536
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_2_Internal_TResult_Task_1_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Object_0;

			// Token: 0x04002159 RID: 8537
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_3_Internal_TResult_Task_1_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Object_0;
		}
	}
}
