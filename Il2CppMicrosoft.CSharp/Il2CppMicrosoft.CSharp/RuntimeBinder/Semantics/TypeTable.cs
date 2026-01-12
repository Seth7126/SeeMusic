using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000CE RID: 206
	public static class TypeTable : Object
	{
		// Token: 0x06000A77 RID: 2679 RVA: 0x0003E6D4 File Offset: 0x0003C8D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975559, RefRangeEnd = 975563, XrefRangeStart = 975558, XrefRangeEnd = 975559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeTable.KeyPair<TKey1, TKey2> MakeKey<TKey1, TKey2>(TKey1 key1, TKey2 key2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey1).IsValueType)
				{
					TKey1 tkey = key1;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key1;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TKey2).IsValueType)
			{
				TKey2 tkey2 = key2;
				intPtr2 = ((tkey2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref key2;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TypeTable.MethodInfoStoreGeneric_MakeKey_Private_Static_KeyPair_2_TKey1_TKey2_TKey1_TKey2_0<TKey1, TKey2>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return new TypeTable.KeyPair<TKey1, TKey2>(intPtr3);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0003E7BC File Offset: 0x0003C9BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975563, XrefRangeEnd = 975576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType LookupAggregate(AggregateSymbol aggregate, AggregateType outer, TypeArray args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggregate);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_LookupAggregate_Public_Static_AggregateType_AggregateSymbol_AggregateType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0003E84C File Offset: 0x0003CA4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975576, XrefRangeEnd = 975589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertAggregate(AggregateSymbol aggregate, AggregateType outer, TypeArray args, AggregateType ats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggregate);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_InsertAggregate_Public_Static_Void_AggregateSymbol_AggregateType_TypeArray_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0003E8E0 File Offset: 0x0003CAE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975589, XrefRangeEnd = 975599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArrayType LookupArray(CType elementType, int rankNum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rankNum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_LookupArray_Public_Static_ArrayType_CType_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayType>(intPtr3) : null;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0003E954 File Offset: 0x0003CB54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975599, XrefRangeEnd = 975609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertArray(CType elementType, int rankNum, ArrayType pArray)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rankNum;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pArray);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_InsertArray_Public_Static_Void_CType_Int32_ArrayType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0003E9CC File Offset: 0x0003CBCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975609, XrefRangeEnd = 975619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterModifierType LookupParameterModifier(CType elementType, bool isOut)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isOut;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_LookupParameterModifier_Public_Static_ParameterModifierType_CType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterModifierType>(intPtr3) : null;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0003EA40 File Offset: 0x0003CC40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975619, XrefRangeEnd = 975629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertParameterModifier(CType elementType, bool isOut, ParameterModifierType parameterModifier)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isOut;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameterModifier);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_InsertParameterModifier_Public_Static_Void_CType_Boolean_ParameterModifierType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0003EAB8 File Offset: 0x0003CCB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975629, XrefRangeEnd = 975636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PointerType LookupPointer(CType elementType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_LookupPointer_Public_Static_PointerType_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerType>(intPtr3) : null;
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0003EB18 File Offset: 0x0003CD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975636, XrefRangeEnd = 975644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertPointer(CType elementType, PointerType pointer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pointer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_InsertPointer_Public_Static_Void_CType_PointerType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0003EB7C File Offset: 0x0003CD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975644, XrefRangeEnd = 975651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NullableType LookupNullable(CType underlyingType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_LookupNullable_Public_Static_NullableType_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NullableType>(intPtr3) : null;
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0003EBDC File Offset: 0x0003CDDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975651, XrefRangeEnd = 975659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertNullable(CType underlyingType, NullableType nullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.NativeMethodInfoPtr_InsertNullable_Public_Static_Void_CType_NullableType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0003EC40 File Offset: 0x0003CE40
		// Note: this type is marked as 'beforefieldinit'.
		static TypeTable()
		{
			Il2CppClassPointerStore<TypeTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "TypeTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeTable>.NativeClassPtr);
			TypeTable.NativeFieldInfoPtr_s_aggregateTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, "s_aggregateTable");
			TypeTable.NativeFieldInfoPtr_s_arrayTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, "s_arrayTable");
			TypeTable.NativeFieldInfoPtr_s_parameterModifierTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, "s_parameterModifierTable");
			TypeTable.NativeFieldInfoPtr_s_pointerTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, "s_pointerTable");
			TypeTable.NativeFieldInfoPtr_s_nullableTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, "s_nullableTable");
			TypeTable.NativeMethodInfoPtr_MakeKey_Private_Static_KeyPair_2_TKey1_TKey2_TKey1_TKey2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664788);
			TypeTable.NativeMethodInfoPtr_LookupAggregate_Public_Static_AggregateType_AggregateSymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664789);
			TypeTable.NativeMethodInfoPtr_InsertAggregate_Public_Static_Void_AggregateSymbol_AggregateType_TypeArray_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664790);
			TypeTable.NativeMethodInfoPtr_LookupArray_Public_Static_ArrayType_CType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664791);
			TypeTable.NativeMethodInfoPtr_InsertArray_Public_Static_Void_CType_Int32_ArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664792);
			TypeTable.NativeMethodInfoPtr_LookupParameterModifier_Public_Static_ParameterModifierType_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664793);
			TypeTable.NativeMethodInfoPtr_InsertParameterModifier_Public_Static_Void_CType_Boolean_ParameterModifierType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664794);
			TypeTable.NativeMethodInfoPtr_LookupPointer_Public_Static_PointerType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664795);
			TypeTable.NativeMethodInfoPtr_InsertPointer_Public_Static_Void_CType_PointerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664796);
			TypeTable.NativeMethodInfoPtr_LookupNullable_Public_Static_NullableType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664797);
			TypeTable.NativeMethodInfoPtr_InsertNullable_Public_Static_Void_CType_NullableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, 100664798);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000020F4 File Offset: 0x000002F4
		public TypeTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x0003EDB0 File Offset: 0x0003CFB0
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x0003EDDB File Offset: 0x0003CFDB
		public unsafe static Dictionary<TypeTable.KeyPair<AggregateSymbol, TypeTable.KeyPair<AggregateType, TypeArray>>, AggregateType> s_aggregateTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTable.NativeFieldInfoPtr_s_aggregateTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TypeTable.KeyPair<AggregateSymbol, TypeTable.KeyPair<AggregateType, TypeArray>>, AggregateType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTable.NativeFieldInfoPtr_s_aggregateTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x0003EDF0 File Offset: 0x0003CFF0
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x0003EE1B File Offset: 0x0003D01B
		public unsafe static Dictionary<TypeTable.KeyPair<CType, int>, ArrayType> s_arrayTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTable.NativeFieldInfoPtr_s_arrayTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TypeTable.KeyPair<CType, int>, ArrayType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTable.NativeFieldInfoPtr_s_arrayTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x0003EE30 File Offset: 0x0003D030
		// (set) Token: 0x06000A89 RID: 2697 RVA: 0x0003EE5B File Offset: 0x0003D05B
		public unsafe static Dictionary<TypeTable.KeyPair<CType, bool>, ParameterModifierType> s_parameterModifierTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTable.NativeFieldInfoPtr_s_parameterModifierTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TypeTable.KeyPair<CType, bool>, ParameterModifierType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTable.NativeFieldInfoPtr_s_parameterModifierTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x0003EE70 File Offset: 0x0003D070
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x0003EE9B File Offset: 0x0003D09B
		public unsafe static Dictionary<CType, PointerType> s_pointerTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTable.NativeFieldInfoPtr_s_pointerTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<CType, PointerType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTable.NativeFieldInfoPtr_s_pointerTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0003EEB0 File Offset: 0x0003D0B0
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x0003EEDB File Offset: 0x0003D0DB
		public unsafe static Dictionary<CType, NullableType> s_nullableTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTable.NativeFieldInfoPtr_s_nullableTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<CType, NullableType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTable.NativeFieldInfoPtr_s_nullableTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeFieldInfoPtr_s_aggregateTable;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeFieldInfoPtr_s_arrayTable;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeFieldInfoPtr_s_parameterModifierTable;

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeFieldInfoPtr_s_pointerTable;

		// Token: 0x04000AC8 RID: 2760
		private static readonly IntPtr NativeFieldInfoPtr_s_nullableTable;

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeMethodInfoPtr_MakeKey_Private_Static_KeyPair_2_TKey1_TKey2_TKey1_TKey2_0;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeMethodInfoPtr_LookupAggregate_Public_Static_AggregateType_AggregateSymbol_AggregateType_TypeArray_0;

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeMethodInfoPtr_InsertAggregate_Public_Static_Void_AggregateSymbol_AggregateType_TypeArray_AggregateType_0;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeMethodInfoPtr_LookupArray_Public_Static_ArrayType_CType_Int32_0;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeMethodInfoPtr_InsertArray_Public_Static_Void_CType_Int32_ArrayType_0;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeMethodInfoPtr_LookupParameterModifier_Public_Static_ParameterModifierType_CType_Boolean_0;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeMethodInfoPtr_InsertParameterModifier_Public_Static_Void_CType_Boolean_ParameterModifierType_0;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeMethodInfoPtr_LookupPointer_Public_Static_PointerType_CType_0;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeMethodInfoPtr_InsertPointer_Public_Static_Void_CType_PointerType_0;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeMethodInfoPtr_LookupNullable_Public_Static_NullableType_CType_0;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeMethodInfoPtr_InsertNullable_Public_Static_Void_CType_NullableType_0;

		// Token: 0x020000CF RID: 207
		public sealed class KeyPair<TKey1, TKey2> : ValueType
		{
			// Token: 0x06000A8E RID: 2702 RVA: 0x0003EEF0 File Offset: 0x0003D0F0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 975535, RefRangeEnd = 975538, XrefRangeStart = 975533, XrefRangeEnd = 975535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeyPair(TKey1 pKey1, TKey2 pKey2)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TKey1).IsValueType)
					{
						TKey1 tkey = pKey1;
						intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref pKey1;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TKey2).IsValueType)
				{
					TKey2 tkey2 = pKey2;
					intPtr2 = ((tkey2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref pKey2;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr__ctor_Public_Void_TKey1_TKey2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			}

			// Token: 0x06000A8F RID: 2703 RVA: 0x0003EFEC File Offset: 0x0003D1EC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 975540, RefRangeEnd = 975543, XrefRangeStart = 975538, XrefRangeEnd = 975540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(TypeTable.KeyPair<TKey1, TKey2> other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_KeyPair_2_TKey1_TKey2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A90 RID: 2704 RVA: 0x0003F060 File Offset: 0x0003D260
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975543, XrefRangeEnd = 975550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A91 RID: 2705 RVA: 0x0003F0CC File Offset: 0x0003D2CC
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 975553, RefRangeEnd = 975558, XrefRangeStart = 975550, XrefRangeEnd = 975553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A92 RID: 2706 RVA: 0x0003F124 File Offset: 0x0003D324
			// Note: this type is marked as 'beforefieldinit'.
			static KeyPair()
			{
				Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeTable>.NativeClassPtr, "KeyPair`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey1>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey2>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr);
				TypeTable.KeyPair<TKey1, TKey2>.NativeFieldInfoPtr__pKey1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr, "_pKey1");
				TypeTable.KeyPair<TKey1, TKey2>.NativeFieldInfoPtr__pKey2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr, "_pKey2");
				TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr__ctor_Public_Void_TKey1_TKey2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr, 100664800);
				TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_KeyPair_2_TKey1_TKey2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr, 100664801);
				TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr, 100664802);
				TypeTable.KeyPair<TKey1, TKey2>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr, 100664803);
			}

			// Token: 0x06000A93 RID: 2707 RVA: 0x00002218 File Offset: 0x00000418
			public KeyPair(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000A94 RID: 2708 RVA: 0x0003F214 File Offset: 0x0003D414
			public KeyPair()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeTable.KeyPair<TKey1, TKey2>>.NativeClassPtr))
			{
			}

			// Token: 0x170002EB RID: 747
			// (get) Token: 0x06000A95 RID: 2709 RVA: 0x0003F228 File Offset: 0x0003D428
			// (set) Token: 0x06000A96 RID: 2710 RVA: 0x0003F254 File Offset: 0x0003D454
			public unsafe TKey1 _pKey1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeTable.KeyPair<TKey1, TKey2>.NativeFieldInfoPtr__pKey1);
					return IL2CPP.PointerToValueGeneric<TKey1>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeTable.KeyPair<TKey1, TKey2>.NativeFieldInfoPtr__pKey1);
					Type typeFromHandle = typeof(TKey1);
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

			// Token: 0x170002EC RID: 748
			// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0003F310 File Offset: 0x0003D510
			// (set) Token: 0x06000A98 RID: 2712 RVA: 0x0003F33C File Offset: 0x0003D53C
			public unsafe TKey2 _pKey2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeTable.KeyPair<TKey1, TKey2>.NativeFieldInfoPtr__pKey2);
					return IL2CPP.PointerToValueGeneric<TKey2>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeTable.KeyPair<TKey1, TKey2>.NativeFieldInfoPtr__pKey2);
					Type typeFromHandle = typeof(TKey2);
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

			// Token: 0x04000AD4 RID: 2772
			private static readonly IntPtr NativeFieldInfoPtr__pKey1;

			// Token: 0x04000AD5 RID: 2773
			private static readonly IntPtr NativeFieldInfoPtr__pKey2;

			// Token: 0x04000AD6 RID: 2774
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TKey1_TKey2_0;

			// Token: 0x04000AD7 RID: 2775
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_KeyPair_2_TKey1_TKey2_0;

			// Token: 0x04000AD8 RID: 2776
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04000AD9 RID: 2777
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
		}

		// Token: 0x020000D0 RID: 208
		private sealed class MethodInfoStoreGeneric_MakeKey_Private_Static_KeyPair_2_TKey1_TKey2_TKey1_TKey2_0<TKey1, TKey2>
		{
			// Token: 0x04000ADA RID: 2778
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TypeTable.NativeMethodInfoPtr_MakeKey_Private_Static_KeyPair_2_TKey1_TKey2_TKey1_TKey2_0, Il2CppClassPointerStore<TypeTable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey1>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey2>.NativeClassPtr))
			}))));
		}
	}
}
