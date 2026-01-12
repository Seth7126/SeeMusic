using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000725 RID: 1829
	public class LowLevelDictionary<TKey, TValue> : Object
	{
		// Token: 0x06005A21 RID: 23073 RVA: 0x001E9D50 File Offset: 0x001E7F50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364350, XrefRangeEnd = 1364353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LowLevelDictionary()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A22 RID: 23074 RVA: 0x001E9D9C File Offset: 0x001E7F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364353, XrefRangeEnd = 1364355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LowLevelDictionary(int capacity, IEqualityComparer<TKey> comparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_Int32_IEqualityComparer_1_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001705 RID: 5893
		public unsafe TKey this[TKey key]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1364357, RefRangeEnd = 1364358, XrefRangeStart = 1364355, XrefRangeEnd = 1364357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_set_Item_Public_set_Void_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			}
		}

		// Token: 0x06005A24 RID: 23076 RVA: 0x001E9F04 File Offset: 0x001E8104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364358, XrefRangeEnd = 1364361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(int capacity = 17)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_Clear_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005A25 RID: 23077 RVA: 0x001E9F58 File Offset: 0x001E8158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1364363, RefRangeEnd = 1364364, XrefRangeStart = 1364361, XrefRangeEnd = 1364363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_Remove_Public_Boolean_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06005A26 RID: 23078 RVA: 0x001EA000 File Offset: 0x001E8200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364364, XrefRangeEnd = 1364366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LowLevelDictionary<TKey, TValue>.Entry Find(TKey key)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_Find_Private_Entry_TKey_TValue_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<LowLevelDictionary<TKey, TValue>.Entry>(intPtr4) : null;
			}
		}

		// Token: 0x06005A27 RID: 23079 RVA: 0x001EA0AC File Offset: 0x001E82AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364366, XrefRangeEnd = 1364372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LowLevelDictionary<TKey, TValue>.Entry UncheckedAdd(TKey key, TValue value)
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_UncheckedAdd_Private_Entry_TKey_TValue_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr3;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<LowLevelDictionary<TKey, TValue>.Entry>(intPtr5) : null;
		}

		// Token: 0x06005A28 RID: 23080 RVA: 0x001EA1B0 File Offset: 0x001E83B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364372, XrefRangeEnd = 1364381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandBuckets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_ExpandBuckets_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A29 RID: 23081 RVA: 0x001EA1F4 File Offset: 0x001E83F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364381, XrefRangeEnd = 1364383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetBucket(TKey key, int numBuckets = 0)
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
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBuckets;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_GetBucket_Private_Int32_TKey_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06005A2A RID: 23082 RVA: 0x001EA2AC File Offset: 0x001E84AC
		// Note: this type is marked as 'beforefieldinit'.
		static LowLevelDictionary()
		{
			Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "LowLevelDictionary`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr);
			LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__buckets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, "_buckets");
			LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__numEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, "_numEntries");
			LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, "_version");
			LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, "_comparer");
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675380);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_Int32_IEqualityComparer_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675381);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_set_Item_Public_set_Void_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675382);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_Clear_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675383);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_Remove_Public_Boolean_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675384);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_Find_Private_Entry_TKey_TValue_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675385);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_UncheckedAdd_Private_Entry_TKey_TValue_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675386);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_ExpandBuckets_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675387);
			LowLevelDictionary<TKey, TValue>.NativeMethodInfoPtr_GetBucket_Private_Int32_TKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, 100675388);
		}

		// Token: 0x06005A2B RID: 23083 RVA: 0x0000215C File Offset: 0x0000035C
		public LowLevelDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06005A2C RID: 23084 RVA: 0x001EA430 File Offset: 0x001E8630
		// (set) Token: 0x06005A2D RID: 23085 RVA: 0x001EA464 File Offset: 0x001E8664
		public unsafe Il2CppReferenceArray<LowLevelDictionary<TKey, TValue>.Entry> _buckets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__buckets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LowLevelDictionary<TKey, TValue>.Entry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__buckets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x06005A2E RID: 23086 RVA: 0x001EA48C File Offset: 0x001E868C
		// (set) Token: 0x06005A2F RID: 23087 RVA: 0x001EA4B4 File Offset: 0x001E86B4
		public unsafe int _numEntries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__numEntries);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__numEntries)) = value;
			}
		}

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x06005A30 RID: 23088 RVA: 0x001EA4D8 File Offset: 0x001E86D8
		// (set) Token: 0x06005A31 RID: 23089 RVA: 0x001EA500 File Offset: 0x001E8700
		public unsafe int _version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__version)) = value;
			}
		}

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x06005A32 RID: 23090 RVA: 0x001EA524 File Offset: 0x001E8724
		// (set) Token: 0x06005A33 RID: 23091 RVA: 0x001EA558 File Offset: 0x001E8758
		public unsafe IEqualityComparer<TKey> _comparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__comparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TKey>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.NativeFieldInfoPtr__comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004B91 RID: 19345
		private static readonly IntPtr NativeFieldInfoPtr__buckets;

		// Token: 0x04004B92 RID: 19346
		private static readonly IntPtr NativeFieldInfoPtr__numEntries;

		// Token: 0x04004B93 RID: 19347
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x04004B94 RID: 19348
		private static readonly IntPtr NativeFieldInfoPtr__comparer;

		// Token: 0x04004B95 RID: 19349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004B96 RID: 19350
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_IEqualityComparer_1_TKey_0;

		// Token: 0x04004B97 RID: 19351
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_TKey_TValue_0;

		// Token: 0x04004B98 RID: 19352
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_Int32_0;

		// Token: 0x04004B99 RID: 19353
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_TKey_0;

		// Token: 0x04004B9A RID: 19354
		private static readonly IntPtr NativeMethodInfoPtr_Find_Private_Entry_TKey_TValue_TKey_0;

		// Token: 0x04004B9B RID: 19355
		private static readonly IntPtr NativeMethodInfoPtr_UncheckedAdd_Private_Entry_TKey_TValue_TKey_TValue_0;

		// Token: 0x04004B9C RID: 19356
		private static readonly IntPtr NativeMethodInfoPtr_ExpandBuckets_Private_Void_0;

		// Token: 0x04004B9D RID: 19357
		private static readonly IntPtr NativeMethodInfoPtr_GetBucket_Private_Int32_TKey_Int32_0;

		// Token: 0x02000726 RID: 1830
		public sealed class Entry : Object
		{
			// Token: 0x06005A34 RID: 23092 RVA: 0x001EA580 File Offset: 0x001E8780
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Entry()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.Entry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.Entry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005A35 RID: 23093 RVA: 0x001EA5CC File Offset: 0x001E87CC
			// Note: this type is marked as 'beforefieldinit'.
			static Entry()
			{
				Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.Entry>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, "Entry"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.Entry>.NativeClassPtr);
				LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.Entry>.NativeClassPtr, "_key");
				LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.Entry>.NativeClassPtr, "_value");
				LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.Entry>.NativeClassPtr, "_next");
				LowLevelDictionary<TKey, TValue>.Entry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.Entry>.NativeClassPtr, 100675389);
			}

			// Token: 0x06005A36 RID: 23094 RVA: 0x0000215C File Offset: 0x0000035C
			public Entry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001706 RID: 5894
			// (get) Token: 0x06005A37 RID: 23095 RVA: 0x001EA694 File Offset: 0x001E8894
			// (set) Token: 0x06005A38 RID: 23096 RVA: 0x001EA6C0 File Offset: 0x001E88C0
			public unsafe TKey _key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__key);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__key);
					Type typeFromHandle = typeof(TKey);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x17001707 RID: 5895
			// (get) Token: 0x06005A39 RID: 23097 RVA: 0x001EA77C File Offset: 0x001E897C
			// (set) Token: 0x06005A3A RID: 23098 RVA: 0x001EA7A8 File Offset: 0x001E89A8
			public unsafe TValue _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__value);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__value);
					Type typeFromHandle = typeof(TValue);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x17001708 RID: 5896
			// (get) Token: 0x06005A3B RID: 23099 RVA: 0x001EA864 File Offset: 0x001E8A64
			// (set) Token: 0x06005A3C RID: 23100 RVA: 0x001EA898 File Offset: 0x001E8A98
			public unsafe LowLevelDictionary<TKey, TValue>.Entry _next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LowLevelDictionary<TKey, TValue>.Entry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LowLevelDictionary<TKey, TValue>.Entry.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004B9E RID: 19358
			private static readonly IntPtr NativeFieldInfoPtr__key;

			// Token: 0x04004B9F RID: 19359
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x04004BA0 RID: 19360
			private static readonly IntPtr NativeFieldInfoPtr__next;

			// Token: 0x04004BA1 RID: 19361
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000727 RID: 1831
		public sealed class DefaultComparer<T> : Object
		{
			// Token: 0x06005A3D RID: 23101 RVA: 0x001EA8C0 File Offset: 0x001E8AC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364342, XrefRangeEnd = 1364348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(T x, T y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = x;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref x;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					T t2 = y;
					intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref y;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.DefaultComparer<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_T_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x06005A3E RID: 23102 RVA: 0x001EA9BC File Offset: 0x001E8BBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364348, XrefRangeEnd = 1364350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetHashCode(T obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = obj;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref obj;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.DefaultComparer<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06005A3F RID: 23103 RVA: 0x001EAA64 File Offset: 0x001E8C64
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DefaultComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.DefaultComparer<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LowLevelDictionary<TKey, TValue>.DefaultComparer<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005A40 RID: 23104 RVA: 0x001EAAB0 File Offset: 0x001E8CB0
			// Note: this type is marked as 'beforefieldinit'.
			static DefaultComparer()
			{
				Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.DefaultComparer<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>>.NativeClassPtr, "DefaultComparer`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.DefaultComparer<T>>.NativeClassPtr);
				LowLevelDictionary<TKey, TValue>.DefaultComparer<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.DefaultComparer<T>>.NativeClassPtr, 100675390);
				LowLevelDictionary<TKey, TValue>.DefaultComparer<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.DefaultComparer<T>>.NativeClassPtr, 100675391);
				LowLevelDictionary<TKey, TValue>.DefaultComparer<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LowLevelDictionary<TKey, TValue>.DefaultComparer<T>>.NativeClassPtr, 100675392);
			}

			// Token: 0x06005A41 RID: 23105 RVA: 0x0000215C File Offset: 0x0000035C
			public DefaultComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04004BA2 RID: 19362
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_T_T_0;

			// Token: 0x04004BA3 RID: 19363
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_T_0;

			// Token: 0x04004BA4 RID: 19364
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
