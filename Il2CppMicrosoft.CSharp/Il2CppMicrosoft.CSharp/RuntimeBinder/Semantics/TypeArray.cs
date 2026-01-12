using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000C6 RID: 198
	public sealed class TypeArray : Object
	{
		// Token: 0x06000A06 RID: 2566 RVA: 0x0003BBF4 File Offset: 0x00039DF4
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeArray(Il2CppReferenceArray<CType> types)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeArray>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0003BC58 File Offset: 0x00039E58
		public unsafe int Count
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0003BCA8 File Offset: 0x00039EA8
		public unsafe Il2CppReferenceArray<CType> Items
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr_get_Items_Public_get_Il2CppReferenceArray_1_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr3) : null;
			}
		}

		// Token: 0x170002CA RID: 714
		public unsafe CType this[int i]
		{
			[CallerCount(124)]
			[CachedScanResults(RefRangeStart = 523451, RefRangeEnd = 523575, XrefRangeStart = 523451, XrefRangeEnd = 523575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr_get_Item_Public_get_CType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0003BD68 File Offset: 0x00039F68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974752, RefRangeEnd = 974753, XrefRangeStart = 974751, XrefRangeEnd = 974752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyItems(int i, int c, Il2CppReferenceArray<CType> dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr_CopyItems_Public_Void_Int32_Int32_Il2CppReferenceArray_1_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0003BDE8 File Offset: 0x00039FE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 974761, RefRangeEnd = 974763, XrefRangeStart = 974753, XrefRangeEnd = 974761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray Allocate(int ctype, TypeArray array, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ctype;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr_Allocate_Public_Static_TypeArray_Int32_TypeArray_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0003BE6C File Offset: 0x0003A06C
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 974782, RefRangeEnd = 974807, XrefRangeStart = 974763, XrefRangeEnd = 974782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray Allocate(Il2CppReferenceArray<CType> types = null)
		{
			if (types == null)
			{
				types = new Il2CppReferenceArray<CType>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr_Allocate_Public_Static_TypeArray_Il2CppReferenceArray_1_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0003BEE0 File Offset: 0x0003A0E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 974816, RefRangeEnd = 974819, XrefRangeStart = 974807, XrefRangeEnd = 974816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray Concat(TypeArray pta1, TypeArray pta2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pta1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pta2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.NativeMethodInfoPtr_Concat_Public_Static_TypeArray_TypeArray_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0003BF56 File Offset: 0x0003A156
		public static TypeArray Allocate(params CType[] types)
		{
			return TypeArray.Allocate(new Il2CppReferenceArray<CType>(types));
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0003BF68 File Offset: 0x0003A168
		// Note: this type is marked as 'beforefieldinit'.
		static TypeArray()
		{
			Il2CppClassPointerStore<TypeArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "TypeArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeArray>.NativeClassPtr);
			TypeArray.NativeFieldInfoPtr_s_tableTypeArrays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, "s_tableTypeArrays");
			TypeArray.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, "Empty");
			TypeArray.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_CType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, "<Items>k__BackingField");
			TypeArray.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664712);
			TypeArray.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664713);
			TypeArray.NativeMethodInfoPtr_get_Items_Public_get_Il2CppReferenceArray_1_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664714);
			TypeArray.NativeMethodInfoPtr_get_Item_Public_get_CType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664715);
			TypeArray.NativeMethodInfoPtr_CopyItems_Public_Void_Int32_Int32_Il2CppReferenceArray_1_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664716);
			TypeArray.NativeMethodInfoPtr_Allocate_Public_Static_TypeArray_Int32_TypeArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664717);
			TypeArray.NativeMethodInfoPtr_Allocate_Public_Static_TypeArray_Il2CppReferenceArray_1_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664718);
			TypeArray.NativeMethodInfoPtr_Concat_Public_Static_TypeArray_TypeArray_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, 100664719);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000020F4 File Offset: 0x000002F4
		public TypeArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0003C074 File Offset: 0x0003A274
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0003C09F File Offset: 0x0003A29F
		public unsafe static Dictionary<TypeArray.TypeArrayKey, TypeArray> s_tableTypeArrays
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeArray.NativeFieldInfoPtr_s_tableTypeArrays, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TypeArray.TypeArrayKey, TypeArray>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeArray.NativeFieldInfoPtr_s_tableTypeArrays, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0003C0B4 File Offset: 0x0003A2B4
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0003C0DF File Offset: 0x0003A2DF
		public unsafe static TypeArray Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeArray.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeArray.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0003C0F4 File Offset: 0x0003A2F4
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0003C128 File Offset: 0x0003A328
		public unsafe Il2CppReferenceArray<CType> field_Private_Il2CppReferenceArray_1_CType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeArray.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_CType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeArray.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_CType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A64 RID: 2660
		private static readonly IntPtr NativeFieldInfoPtr_s_tableTypeArrays;

		// Token: 0x04000A65 RID: 2661
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04000A66 RID: 2662
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_CType_0;

		// Token: 0x04000A67 RID: 2663
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_CType_0;

		// Token: 0x04000A68 RID: 2664
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Public_get_Il2CppReferenceArray_1_CType_0;

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_CType_Int32_0;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeMethodInfoPtr_CopyItems_Public_Void_Int32_Int32_Il2CppReferenceArray_1_CType_0;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Static_TypeArray_Int32_TypeArray_Int32_0;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Static_TypeArray_Il2CppReferenceArray_1_CType_0;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_TypeArray_TypeArray_TypeArray_0;

		// Token: 0x020000C7 RID: 199
		public sealed class TypeArrayKey : ValueType
		{
			// Token: 0x06000A17 RID: 2583 RVA: 0x0003C150 File Offset: 0x0003A350
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974744, XrefRangeEnd = 974746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeArrayKey(Il2CppReferenceArray<CType> types)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.TypeArrayKey.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A18 RID: 2584 RVA: 0x0003C1B8 File Offset: 0x0003A3B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974746, XrefRangeEnd = 974747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(TypeArray.TypeArrayKey other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.TypeArrayKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TypeArrayKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A19 RID: 2585 RVA: 0x0003C22C File Offset: 0x0003A42C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974747, XrefRangeEnd = 974751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.TypeArrayKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A1A RID: 2586 RVA: 0x0003C298 File Offset: 0x0003A498
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeArray.TypeArrayKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A1B RID: 2587 RVA: 0x0003C2F0 File Offset: 0x0003A4F0
			// Note: this type is marked as 'beforefieldinit'.
			static TypeArrayKey()
			{
				Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeArray>.NativeClassPtr, "TypeArrayKey");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr);
				TypeArray.TypeArrayKey.NativeFieldInfoPtr__types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr, "_types");
				TypeArray.TypeArrayKey.NativeFieldInfoPtr__hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr, "_hashCode");
				TypeArray.TypeArrayKey.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr, 100664721);
				TypeArray.TypeArrayKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TypeArrayKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr, 100664722);
				TypeArray.TypeArrayKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr, 100664723);
				TypeArray.TypeArrayKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr, 100664724);
			}

			// Token: 0x06000A1C RID: 2588 RVA: 0x00002218 File Offset: 0x00000418
			public TypeArrayKey(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000A1D RID: 2589 RVA: 0x0003C393 File Offset: 0x0003A593
			public TypeArrayKey()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeArray.TypeArrayKey>.NativeClassPtr))
			{
			}

			// Token: 0x170002CB RID: 715
			// (get) Token: 0x06000A1E RID: 2590 RVA: 0x0003C3A8 File Offset: 0x0003A5A8
			// (set) Token: 0x06000A1F RID: 2591 RVA: 0x0003C3DC File Offset: 0x0003A5DC
			public unsafe Il2CppReferenceArray<CType> _types
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeArray.TypeArrayKey.NativeFieldInfoPtr__types);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeArray.TypeArrayKey.NativeFieldInfoPtr__types), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002CC RID: 716
			// (get) Token: 0x06000A20 RID: 2592 RVA: 0x0003C404 File Offset: 0x0003A604
			// (set) Token: 0x06000A21 RID: 2593 RVA: 0x0003C42C File Offset: 0x0003A62C
			public unsafe int _hashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeArray.TypeArrayKey.NativeFieldInfoPtr__hashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeArray.TypeArrayKey.NativeFieldInfoPtr__hashCode)) = value;
				}
			}

			// Token: 0x04000A6F RID: 2671
			private static readonly IntPtr NativeFieldInfoPtr__types;

			// Token: 0x04000A70 RID: 2672
			private static readonly IntPtr NativeFieldInfoPtr__hashCode;

			// Token: 0x04000A71 RID: 2673
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_CType_0;

			// Token: 0x04000A72 RID: 2674
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TypeArrayKey_0;

			// Token: 0x04000A73 RID: 2675
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04000A74 RID: 2676
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
		}
	}
}
