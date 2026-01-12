using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x02000348 RID: 840
	public sealed class CacheDict<TKey, TValue> : Object
	{
		// Token: 0x06001BF6 RID: 7158 RVA: 0x0009C6CC File Offset: 0x0009A8CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 874612, RefRangeEnd = 874615, XrefRangeStart = 874608, XrefRangeEnd = 874612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CacheDict(int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheDict<TKey, TValue>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x0009C72C File Offset: 0x0009A92C
		[CallerCount(0)]
		public unsafe static int AlignSize(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheDict<TKey, TValue>.NativeMethodInfoPtr_AlignSize_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x0009C780 File Offset: 0x0009A980
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 874617, RefRangeEnd = 874622, XrefRangeStart = 874615, XrefRangeEnd = 874617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(CacheDict<TKey, TValue>.NativeMethodInfoPtr_TryGetValue_Internal_Boolean_TKey_byref_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			if (!typeof(TValue).IsValueType)
			{
				IntPtr intPtr6 = intPtr2;
				value = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TValue>(intPtr6, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0009C88C File Offset: 0x0009AA8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 874627, RefRangeEnd = 874628, XrefRangeStart = 874622, XrefRangeEnd = 874627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CacheDict<TKey, TValue>.NativeMethodInfoPtr_Add_Internal_Void_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x1700071E RID: 1822
		public unsafe TKey this[TKey key]
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 874628, RefRangeEnd = 874632, XrefRangeStart = 874628, XrefRangeEnd = 874628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CacheDict<TKey, TValue>.NativeMethodInfoPtr_set_Item_Internal_set_Void_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			}
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0009CA6C File Offset: 0x0009AC6C
		// Note: this type is marked as 'beforefieldinit'.
		static CacheDict()
		{
			Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "CacheDict`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr);
			CacheDict<TKey, TValue>.NativeFieldInfoPtr__mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, "_mask");
			CacheDict<TKey, TValue>.NativeFieldInfoPtr__entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, "_entries");
			CacheDict<TKey, TValue>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, 100666741);
			CacheDict<TKey, TValue>.NativeMethodInfoPtr_AlignSize_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, 100666742);
			CacheDict<TKey, TValue>.NativeMethodInfoPtr_TryGetValue_Internal_Boolean_TKey_byref_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, 100666743);
			CacheDict<TKey, TValue>.NativeMethodInfoPtr_Add_Internal_Void_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, 100666744);
			CacheDict<TKey, TValue>.NativeMethodInfoPtr_set_Item_Internal_set_Void_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, 100666745);
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x00002075 File Offset: 0x00000275
		public CacheDict(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001BFD RID: 7165 RVA: 0x0009CB78 File Offset: 0x0009AD78
		// (set) Token: 0x06001BFE RID: 7166 RVA: 0x0009CBA0 File Offset: 0x0009ADA0
		public unsafe int _mask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.NativeFieldInfoPtr__mask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.NativeFieldInfoPtr__mask)) = value;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x0009CBC4 File Offset: 0x0009ADC4
		// (set) Token: 0x06001C00 RID: 7168 RVA: 0x0009CBF8 File Offset: 0x0009ADF8
		public unsafe Il2CppReferenceArray<CacheDict<TKey, TValue>.Entry> _entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.NativeFieldInfoPtr__entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CacheDict<TKey, TValue>.Entry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.NativeFieldInfoPtr__entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040012D4 RID: 4820
		private static readonly IntPtr NativeFieldInfoPtr__mask;

		// Token: 0x040012D5 RID: 4821
		private static readonly IntPtr NativeFieldInfoPtr__entries;

		// Token: 0x040012D6 RID: 4822
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x040012D7 RID: 4823
		private static readonly IntPtr NativeMethodInfoPtr_AlignSize_Private_Static_Int32_Int32_0;

		// Token: 0x040012D8 RID: 4824
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Internal_Boolean_TKey_byref_TValue_0;

		// Token: 0x040012D9 RID: 4825
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_TKey_TValue_0;

		// Token: 0x040012DA RID: 4826
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Internal_set_Void_TKey_TValue_0;

		// Token: 0x02000349 RID: 841
		public sealed class Entry : Object
		{
			// Token: 0x06001C01 RID: 7169 RVA: 0x0009CC20 File Offset: 0x0009AE20
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 559057, RefRangeEnd = 559062, XrefRangeStart = 559057, XrefRangeEnd = 559062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Entry(int hash, TKey key, TValue value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CacheDict<TKey, TValue>.Entry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hash;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CacheDict<TKey, TValue>.Entry.NativeMethodInfoPtr__ctor_Internal_Void_Int32_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			}

			// Token: 0x06001C02 RID: 7170 RVA: 0x0009CD2C File Offset: 0x0009AF2C
			// Note: this type is marked as 'beforefieldinit'.
			static Entry()
			{
				Il2CppClassPointerStore<CacheDict<TKey, TValue>.Entry>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CacheDict<TKey, TValue>>.NativeClassPtr, "Entry"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CacheDict<TKey, TValue>.Entry>.NativeClassPtr);
				CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheDict<TKey, TValue>.Entry>.NativeClassPtr, "_hash");
				CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheDict<TKey, TValue>.Entry>.NativeClassPtr, "_key");
				CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheDict<TKey, TValue>.Entry>.NativeClassPtr, "_value");
				CacheDict<TKey, TValue>.Entry.NativeMethodInfoPtr__ctor_Internal_Void_Int32_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheDict<TKey, TValue>.Entry>.NativeClassPtr, 100666746);
			}

			// Token: 0x06001C03 RID: 7171 RVA: 0x00002075 File Offset: 0x00000275
			public Entry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700071F RID: 1823
			// (get) Token: 0x06001C04 RID: 7172 RVA: 0x0009CDF4 File Offset: 0x0009AFF4
			// (set) Token: 0x06001C05 RID: 7173 RVA: 0x0009CE1C File Offset: 0x0009B01C
			public unsafe int _hash
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__hash);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__hash)) = value;
				}
			}

			// Token: 0x17000720 RID: 1824
			// (get) Token: 0x06001C06 RID: 7174 RVA: 0x0009CE40 File Offset: 0x0009B040
			// (set) Token: 0x06001C07 RID: 7175 RVA: 0x0009CE6C File Offset: 0x0009B06C
			public unsafe TKey _key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__key);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__key);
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

			// Token: 0x17000721 RID: 1825
			// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0009CF28 File Offset: 0x0009B128
			// (set) Token: 0x06001C09 RID: 7177 RVA: 0x0009CF54 File Offset: 0x0009B154
			public unsafe TValue _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__value);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheDict<TKey, TValue>.Entry.NativeFieldInfoPtr__value);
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

			// Token: 0x040012DB RID: 4827
			private static readonly IntPtr NativeFieldInfoPtr__hash;

			// Token: 0x040012DC RID: 4828
			private static readonly IntPtr NativeFieldInfoPtr__key;

			// Token: 0x040012DD RID: 4829
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x040012DE RID: 4830
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_TKey_TValue_0;
		}
	}
}
