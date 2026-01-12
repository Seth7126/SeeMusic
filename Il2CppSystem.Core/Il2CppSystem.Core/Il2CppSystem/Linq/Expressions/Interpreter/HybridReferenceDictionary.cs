using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002FB RID: 763
	public class HybridReferenceDictionary<TKey, TValue> : Object where TKey : class
	{
		// Token: 0x060018E9 RID: 6377 RVA: 0x0008B3D0 File Offset: 0x000895D0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 871235, RefRangeEnd = 871241, XrefRangeStart = 871233, XrefRangeEnd = 871235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValue(TKey key, out TValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			IntPtr intPtr3;
			if (!typeof(TValue).IsValueType)
			{
				intPtr2 = 0;
				intPtr3 = &intPtr2;
			}
			else
			{
				intPtr3 = ref value;
			}
			ptr3 = intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			if (!typeof(TValue).IsValueType)
			{
				IntPtr intPtr6 = intPtr2;
				value = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TValue>(intPtr6, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x0008B4DC File Offset: 0x000896DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 871242, RefRangeEnd = 871244, XrefRangeStart = 871241, XrefRangeEnd = 871242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(TKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_Remove_Public_Void_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x0008B574 File Offset: 0x00089774
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 871245, RefRangeEnd = 871247, XrefRangeStart = 871244, XrefRangeEnd = 871245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ContainsKey(TKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_ContainsKey_Public_Boolean_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x0008B61C File Offset: 0x0008981C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 871249, RefRangeEnd = 871250, XrefRangeStart = 871247, XrefRangeEnd = 871249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_1_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<TKey, TValue>>>(intPtr3) : null;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x0008B674 File Offset: 0x00089874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871250, XrefRangeEnd = 871253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<KeyValuePair<TKey, TValue>> GetEnumeratorWorker()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_GetEnumeratorWorker_Private_IEnumerator_1_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<TKey, TValue>>>(intPtr3) : null;
		}

		// Token: 0x17000650 RID: 1616
		public unsafe TValue this[TKey key]
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 871253, RefRangeEnd = 871257, XrefRangeStart = 871253, XrefRangeEnd = 871253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TKey).IsValueType)
					{
						TKey tkey = key;
						intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref key;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_get_Item_Public_get_TValue_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr2, false, true);
				}
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 871265, RefRangeEnd = 871270, XrefRangeStart = 871257, XrefRangeEnd = 871265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TKey).IsValueType)
					{
						TKey tkey = key;
						intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref key;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue = value;
					intPtr2 = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref value;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_set_Item_Public_set_Void_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			}
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x0008B860 File Offset: 0x00089A60
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HybridReferenceDictionary()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x0008B8AC File Offset: 0x00089AAC
		// Note: this type is marked as 'beforefieldinit'.
		static HybridReferenceDictionary()
		{
			Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "HybridReferenceDictionary`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr);
			HybridReferenceDictionary<TKey, TValue>.NativeFieldInfoPtr__keysAndValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, "_keysAndValues");
			HybridReferenceDictionary<TKey, TValue>.NativeFieldInfoPtr__dict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, "_dict");
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666343);
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_Remove_Public_Void_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666344);
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_ContainsKey_Public_Boolean_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666345);
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_1_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666346);
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_GetEnumeratorWorker_Private_IEnumerator_1_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666347);
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_get_Item_Public_get_TValue_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666348);
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr_set_Item_Public_set_Void_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666349);
			HybridReferenceDictionary<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, 100666350);
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x00002075 File Offset: 0x00000275
		public HybridReferenceDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x0008B9F4 File Offset: 0x00089BF4
		// (set) Token: 0x060018F4 RID: 6388 RVA: 0x0008BA28 File Offset: 0x00089C28
		public unsafe Il2CppReferenceArray<KeyValuePair<TKey, TValue>> _keysAndValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>.NativeFieldInfoPtr__keysAndValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeyValuePair<TKey, TValue>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>.NativeFieldInfoPtr__keysAndValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x0008BA50 File Offset: 0x00089C50
		// (set) Token: 0x060018F6 RID: 6390 RVA: 0x0008BA84 File Offset: 0x00089C84
		public unsafe Dictionary<TKey, TValue> _dict
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>.NativeFieldInfoPtr__dict);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>.NativeFieldInfoPtr__dict), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010C7 RID: 4295
		private static readonly IntPtr NativeFieldInfoPtr__keysAndValues;

		// Token: 0x040010C8 RID: 4296
		private static readonly IntPtr NativeFieldInfoPtr__dict;

		// Token: 0x040010C9 RID: 4297
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TValue_0;

		// Token: 0x040010CA RID: 4298
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_TKey_0;

		// Token: 0x040010CB RID: 4299
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Boolean_TKey_0;

		// Token: 0x040010CC RID: 4300
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_1_KeyValuePair_2_TKey_TValue_0;

		// Token: 0x040010CD RID: 4301
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumeratorWorker_Private_IEnumerator_1_KeyValuePair_2_TKey_TValue_0;

		// Token: 0x040010CE RID: 4302
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_TValue_TKey_0;

		// Token: 0x040010CF RID: 4303
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_TKey_TValue_0;

		// Token: 0x040010D0 RID: 4304
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002FC RID: 764
		[ObfuscatedName("System.Linq.Expressions.Interpreter.HybridReferenceDictionary`2/<GetEnumeratorWorker>d__7")]
		public sealed class _GetEnumeratorWorker_d__7 : Object
		{
			// Token: 0x060018F7 RID: 6391 RVA: 0x0008BAAC File Offset: 0x00089CAC
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumeratorWorker_d__7(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060018F8 RID: 6392 RVA: 0x0008BB0C File Offset: 0x00089D0C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018F9 RID: 6393 RVA: 0x0008BB50 File Offset: 0x00089D50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871223, XrefRangeEnd = 871225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000655 RID: 1621
			// (get) Token: 0x060018FA RID: 6394 RVA: 0x0008BBA0 File Offset: 0x00089DA0
			public unsafe KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_TKey_TValue___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<TKey, TValue>(intPtr);
				}
			}

			// Token: 0x060018FB RID: 6395 RVA: 0x0008BBEC File Offset: 0x00089DEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871225, XrefRangeEnd = 871231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000656 RID: 1622
			// (get) Token: 0x060018FC RID: 6396 RVA: 0x0008BC30 File Offset: 0x00089E30
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871231, XrefRangeEnd = 871233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060018FD RID: 6397 RVA: 0x0008BC88 File Offset: 0x00089E88
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumeratorWorker_d__7()
			{
				Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>>.NativeClassPtr, "<GetEnumeratorWorker>d__7"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr);
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, "<>1__state");
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Private_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, "<>2__current");
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Public_HybridReferenceDictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, "<>4__this");
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, "<i>5__2");
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, 100666351);
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, 100666352);
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, 100666353);
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_TKey_TValue___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, 100666354);
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, 100666355);
				HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7>.NativeClassPtr, 100666356);
			}

			// Token: 0x060018FE RID: 6398 RVA: 0x00002075 File Offset: 0x00000275
			public _GetEnumeratorWorker_d__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000651 RID: 1617
			// (get) Token: 0x060018FF RID: 6399 RVA: 0x0008BDC8 File Offset: 0x00089FC8
			// (set) Token: 0x06001900 RID: 6400 RVA: 0x0008BDF0 File Offset: 0x00089FF0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000652 RID: 1618
			// (get) Token: 0x06001901 RID: 6401 RVA: 0x0008BE14 File Offset: 0x0008A014
			// (set) Token: 0x06001902 RID: 6402 RVA: 0x0008BE46 File Offset: 0x0008A046
			public KeyValuePair<TKey, TValue> field_Private_KeyValuePair_2_TKey_TValue_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Private_KeyValuePair_2_TKey_TValue_0);
					return new KeyValuePair<TKey, TValue>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<TKey, TValue>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Private_KeyValuePair_2_TKey_TValue_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<TKey, TValue>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000653 RID: 1619
			// (get) Token: 0x06001903 RID: 6403 RVA: 0x0008BE7C File Offset: 0x0008A07C
			// (set) Token: 0x06001904 RID: 6404 RVA: 0x0008BEB0 File Offset: 0x0008A0B0
			public unsafe HybridReferenceDictionary<TKey, TValue> field_Public_HybridReferenceDictionary_2_TKey_TValue_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Public_HybridReferenceDictionary_2_TKey_TValue_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HybridReferenceDictionary<TKey, TValue>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr_field_Public_HybridReferenceDictionary_2_TKey_TValue_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000654 RID: 1620
			// (get) Token: 0x06001905 RID: 6405 RVA: 0x0008BED8 File Offset: 0x0008A0D8
			// (set) Token: 0x06001906 RID: 6406 RVA: 0x0008BF00 File Offset: 0x0008A100
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HybridReferenceDictionary<TKey, TValue>._GetEnumeratorWorker_d__7.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x040010D1 RID: 4305
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040010D2 RID: 4306
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x040010D3 RID: 4307
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_HybridReferenceDictionary_2_TKey_TValue_0;

			// Token: 0x040010D4 RID: 4308
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x040010D5 RID: 4309
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040010D6 RID: 4310
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040010D7 RID: 4311
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040010D8 RID: 4312
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_TKey_TValue___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x040010D9 RID: 4313
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040010DA RID: 4314
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
