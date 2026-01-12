using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005AD RID: 1453
	public sealed class ConditionalWeakTable<TKey, TValue> : Object where TKey : class where TValue : class
	{
		// Token: 0x06004495 RID: 17557 RVA: 0x00171554 File Offset: 0x0016F754
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1338418, RefRangeEnd = 1338420, XrefRangeStart = 1338403, XrefRangeEnd = 1338418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConditionalWeakTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x001715A0 File Offset: 0x0016F7A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338420, XrefRangeEnd = 1338423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x001715E4 File Offset: 0x0016F7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338423, XrefRangeEnd = 1338434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RehashWithoutResize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_RehashWithoutResize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x00171628 File Offset: 0x0016F828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338434, XrefRangeEnd = 1338435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecomputeSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_RecomputeSize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x0017166C File Offset: 0x0016F86C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338435, XrefRangeEnd = 1338441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rehash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Rehash_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x001716B0 File Offset: 0x0016F8B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1338454, RefRangeEnd = 1338456, XrefRangeStart = 1338441, XrefRangeEnd = 1338454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(TKey key, TValue value)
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Add_Public_Void_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x001717A0 File Offset: 0x0016F9A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1338469, RefRangeEnd = 1338471, XrefRangeStart = 1338456, XrefRangeEnd = 1338469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Remove(TKey key)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Remove_Public_Boolean_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x00171848 File Offset: 0x0016FA48
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1338484, RefRangeEnd = 1338488, XrefRangeStart = 1338471, XrefRangeEnd = 1338484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			if (!typeof(TValue).IsValueType)
			{
				IntPtr intPtr6 = intPtr2;
				value = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TValue>(intPtr6, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x00171954 File Offset: 0x0016FB54
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1338492, RefRangeEnd = 1338496, XrefRangeStart = 1338488, XrefRangeEnd = 1338492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValue GetValue(TKey key, ConditionalWeakTable<TKey, TValue>.CreateValueCallback createValueCallback)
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
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(createValueCallback);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_GetValue_Public_TValue_TKey_CreateValueCallback_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr2, false, true);
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x00171A10 File Offset: 0x0016FC10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338496, XrefRangeEnd = 1338505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<KeyValuePair<TKey, TValue>> System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_TKey_TValue___GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_TKey_TValue___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<TKey, TValue>>>(intPtr3) : null;
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x00171A68 File Offset: 0x0016FC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338505, XrefRangeEnd = 1338508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x00171AC0 File Offset: 0x0016FCC0
		// Note: this type is marked as 'beforefieldinit'.
		static ConditionalWeakTable()
		{
			Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ConditionalWeakTable`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr);
			ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_INITIAL_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "INITIAL_SIZE");
			ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_LOAD_FACTOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "LOAD_FACTOR");
			ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_COMPACT_FACTOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "COMPACT_FACTOR");
			ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_EXPAND_FACTOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "EXPAND_FACTOR");
			ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "data");
			ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr__lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "_lock");
			ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "size");
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672362);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672363);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_RehashWithoutResize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672364);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_RecomputeSize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672365);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Rehash_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672366);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Add_Public_Void_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672367);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_Remove_Public_Boolean_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672368);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672369);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_GetValue_Public_TValue_TKey_CreateValueCallback_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672370);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_TKey_TValue___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672371);
			ConditionalWeakTable<TKey, TValue>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, 100672372);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x0000215C File Offset: 0x0000035C
		public ConditionalWeakTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x060044A2 RID: 17570 RVA: 0x00171CA8 File Offset: 0x0016FEA8
		// (set) Token: 0x060044A3 RID: 17571 RVA: 0x00171CC6 File Offset: 0x0016FEC6
		public unsafe static int INITIAL_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_INITIAL_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_INITIAL_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x060044A4 RID: 17572 RVA: 0x00171CD8 File Offset: 0x0016FED8
		// (set) Token: 0x060044A5 RID: 17573 RVA: 0x00171CF6 File Offset: 0x0016FEF6
		public unsafe static float LOAD_FACTOR
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_LOAD_FACTOR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_LOAD_FACTOR, (void*)(&value));
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x060044A6 RID: 17574 RVA: 0x00171D08 File Offset: 0x0016FF08
		// (set) Token: 0x060044A7 RID: 17575 RVA: 0x00171D26 File Offset: 0x0016FF26
		public unsafe static float COMPACT_FACTOR
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_COMPACT_FACTOR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_COMPACT_FACTOR, (void*)(&value));
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x060044A8 RID: 17576 RVA: 0x00171D38 File Offset: 0x0016FF38
		// (set) Token: 0x060044A9 RID: 17577 RVA: 0x00171D56 File Offset: 0x0016FF56
		public unsafe static float EXPAND_FACTOR
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_EXPAND_FACTOR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_EXPAND_FACTOR, (void*)(&value));
			}
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x060044AA RID: 17578 RVA: 0x00171D68 File Offset: 0x0016FF68
		// (set) Token: 0x060044AB RID: 17579 RVA: 0x00171D9C File Offset: 0x0016FF9C
		public unsafe Il2CppReferenceArray<Ephemeron> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Ephemeron>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x060044AC RID: 17580 RVA: 0x00171DC4 File Offset: 0x0016FFC4
		// (set) Token: 0x060044AD RID: 17581 RVA: 0x00171DF8 File Offset: 0x0016FFF8
		public unsafe Object _lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr__lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr__lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x060044AE RID: 17582 RVA: 0x00171E20 File Offset: 0x00170020
		// (set) Token: 0x060044AF RID: 17583 RVA: 0x00171E48 File Offset: 0x00170048
		public unsafe int size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x0400390B RID: 14603
		private static readonly IntPtr NativeFieldInfoPtr_INITIAL_SIZE;

		// Token: 0x0400390C RID: 14604
		private static readonly IntPtr NativeFieldInfoPtr_LOAD_FACTOR;

		// Token: 0x0400390D RID: 14605
		private static readonly IntPtr NativeFieldInfoPtr_COMPACT_FACTOR;

		// Token: 0x0400390E RID: 14606
		private static readonly IntPtr NativeFieldInfoPtr_EXPAND_FACTOR;

		// Token: 0x0400390F RID: 14607
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04003910 RID: 14608
		private static readonly IntPtr NativeFieldInfoPtr__lock;

		// Token: 0x04003911 RID: 14609
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x04003912 RID: 14610
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003913 RID: 14611
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04003914 RID: 14612
		private static readonly IntPtr NativeMethodInfoPtr_RehashWithoutResize_Private_Void_0;

		// Token: 0x04003915 RID: 14613
		private static readonly IntPtr NativeMethodInfoPtr_RecomputeSize_Private_Void_0;

		// Token: 0x04003916 RID: 14614
		private static readonly IntPtr NativeMethodInfoPtr_Rehash_Private_Void_0;

		// Token: 0x04003917 RID: 14615
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_TKey_TValue_0;

		// Token: 0x04003918 RID: 14616
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_TKey_0;

		// Token: 0x04003919 RID: 14617
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TValue_0;

		// Token: 0x0400391A RID: 14618
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_TValue_TKey_CreateValueCallback_TKey_TValue_0;

		// Token: 0x0400391B RID: 14619
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_TKey_TValue___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_TKey_TValue_0;

		// Token: 0x0400391C RID: 14620
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x020005AE RID: 1454
		public sealed class CreateValueCallback : MulticastDelegate
		{
			// Token: 0x060044B0 RID: 17584 RVA: 0x00171E6C File Offset: 0x0017006C
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 20700, RefRangeEnd = 20732, XrefRangeStart = 20700, XrefRangeEnd = 20732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreateValueCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.CreateValueCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.CreateValueCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060044B1 RID: 17585 RVA: 0x00171EE4 File Offset: 0x001700E4
			[CallerCount(0)]
			public unsafe TValue Invoke(TKey key)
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
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.CreateValueCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TValue_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr2, false, true);
				}
			}

			// Token: 0x060044B2 RID: 17586 RVA: 0x00171F88 File Offset: 0x00170188
			// Note: this type is marked as 'beforefieldinit'.
			static CreateValueCallback()
			{
				Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.CreateValueCallback>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "CreateValueCallback"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				ConditionalWeakTable<TKey, TValue>.CreateValueCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.CreateValueCallback>.NativeClassPtr, 100672373);
				ConditionalWeakTable<TKey, TValue>.CreateValueCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TValue_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.CreateValueCallback>.NativeClassPtr, 100672374);
			}

			// Token: 0x060044B3 RID: 17587 RVA: 0x00005EF1 File Offset: 0x000040F1
			public CreateValueCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060044B4 RID: 17588 RVA: 0x0017201E File Offset: 0x0017021E
			public static implicit operator ConditionalWeakTable<TKey, TValue>.CreateValueCallback(Func<TKey, TValue> A_0)
			{
				return DelegateSupport.ConvertDelegate<ConditionalWeakTable<TKey, TValue>.CreateValueCallback>(A_0);
			}

			// Token: 0x060044B5 RID: 17589 RVA: 0x00172026 File Offset: 0x00170226
			public static ConditionalWeakTable<TKey, TValue>.CreateValueCallback operator +(ConditionalWeakTable<TKey, TValue>.CreateValueCallback A_0, ConditionalWeakTable<TKey, TValue>.CreateValueCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ConditionalWeakTable<TKey, TValue>.CreateValueCallback>();
			}

			// Token: 0x060044B6 RID: 17590 RVA: 0x00172034 File Offset: 0x00170234
			public static ConditionalWeakTable<TKey, TValue>.CreateValueCallback operator -(ConditionalWeakTable<TKey, TValue>.CreateValueCallback A_0, ConditionalWeakTable<TKey, TValue>.CreateValueCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ConditionalWeakTable<TKey, TValue>.CreateValueCallback>();
				}
				return delegate2;
			}

			// Token: 0x0400391D RID: 14621
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400391E RID: 14622
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_TValue_TKey_0;
		}

		// Token: 0x020005AF RID: 1455
		public sealed class Enumerator : Object
		{
			// Token: 0x060044B7 RID: 17591 RVA: 0x00172048 File Offset: 0x00170248
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338374, XrefRangeEnd = 1338376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Enumerator(ConditionalWeakTable<TKey, TValue> table)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr__ctor_Public_Void_ConditionalWeakTable_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060044B8 RID: 17592 RVA: 0x001720AC File Offset: 0x001702AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338376, XrefRangeEnd = 1338379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe void Finalize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060044B9 RID: 17593 RVA: 0x001720F0 File Offset: 0x001702F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338379, XrefRangeEnd = 1338384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060044BA RID: 17594 RVA: 0x00172134 File Offset: 0x00170334
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338384, XrefRangeEnd = 1338400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700104A RID: 4170
			// (get) Token: 0x060044BB RID: 17595 RVA: 0x00172184 File Offset: 0x00170384
			public unsafe KeyValuePair<TKey, TValue> Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338400, XrefRangeEnd = 1338401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<TKey, TValue>(intPtr);
				}
			}

			// Token: 0x1700104B RID: 4171
			// (get) Token: 0x060044BC RID: 17596 RVA: 0x001721D0 File Offset: 0x001703D0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338401, XrefRangeEnd = 1338403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060044BD RID: 17597 RVA: 0x00172228 File Offset: 0x00170428
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060044BE RID: 17598 RVA: 0x0017226C File Offset: 0x0017046C
			// Note: this type is marked as 'beforefieldinit'.
			static Enumerator()
			{
				Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>>.NativeClassPtr, "Enumerator"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr);
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, "_table");
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__currentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, "_currentIndex");
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, "_current");
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr__ctor_Public_Void_ConditionalWeakTable_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, 100672375);
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, 100672376);
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, 100672377);
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, 100672378);
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, 100672379);
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, 100672380);
				ConditionalWeakTable<TKey, TValue>.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConditionalWeakTable<TKey, TValue>.Enumerator>.NativeClassPtr, 100672381);
			}

			// Token: 0x060044BF RID: 17599 RVA: 0x0000215C File Offset: 0x0000035C
			public Enumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001047 RID: 4167
			// (get) Token: 0x060044C0 RID: 17600 RVA: 0x001723AC File Offset: 0x001705AC
			// (set) Token: 0x060044C1 RID: 17601 RVA: 0x001723E0 File Offset: 0x001705E0
			public unsafe ConditionalWeakTable<TKey, TValue> _table
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__table);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<TKey, TValue>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001048 RID: 4168
			// (get) Token: 0x060044C2 RID: 17602 RVA: 0x00172408 File Offset: 0x00170608
			// (set) Token: 0x060044C3 RID: 17603 RVA: 0x00172430 File Offset: 0x00170630
			public unsafe int _currentIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__currentIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__currentIndex)) = value;
				}
			}

			// Token: 0x17001049 RID: 4169
			// (get) Token: 0x060044C4 RID: 17604 RVA: 0x00172454 File Offset: 0x00170654
			// (set) Token: 0x060044C5 RID: 17605 RVA: 0x00172486 File Offset: 0x00170686
			public KeyValuePair<TKey, TValue> _current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__current);
					return new KeyValuePair<TKey, TValue>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<TKey, TValue>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConditionalWeakTable<TKey, TValue>.Enumerator.NativeFieldInfoPtr__current), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<TKey, TValue>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400391F RID: 14623
			private static readonly IntPtr NativeFieldInfoPtr__table;

			// Token: 0x04003920 RID: 14624
			private static readonly IntPtr NativeFieldInfoPtr__currentIndex;

			// Token: 0x04003921 RID: 14625
			private static readonly IntPtr NativeFieldInfoPtr__current;

			// Token: 0x04003922 RID: 14626
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ConditionalWeakTable_2_TKey_TValue_0;

			// Token: 0x04003923 RID: 14627
			private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

			// Token: 0x04003924 RID: 14628
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04003925 RID: 14629
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x04003926 RID: 14630
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x04003927 RID: 14631
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04003928 RID: 14632
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
		}
	}
}
