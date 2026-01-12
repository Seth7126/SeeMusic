using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000724 RID: 1828
	public sealed class LargeArrayBuilder<T> : ValueType
	{
		// Token: 0x06005A09 RID: 23049 RVA: 0x001E95A4 File Offset: 0x001E77A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1364265, RefRangeEnd = 1364266, XrefRangeStart = 1364263, XrefRangeEnd = 1364265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LargeArrayBuilder(bool initialize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005A0A RID: 23050 RVA: 0x001E9608 File Offset: 0x001E7808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364266, XrefRangeEnd = 1364270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LargeArrayBuilder(int maxCapacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxCapacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005A0B RID: 23051 RVA: 0x001E966C File Offset: 0x001E786C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1364292, RefRangeEnd = 1364293, XrefRangeStart = 1364270, XrefRangeEnd = 1364292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(IEnumerable<T> items)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr_AddRange_Public_Void_IEnumerable_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005A0C RID: 23052 RVA: 0x001E96CC File Offset: 0x001E78CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1364299, RefRangeEnd = 1364300, XrefRangeStart = 1364293, XrefRangeEnd = 1364299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddWithBufferAllocation(T item, ref Il2CppArrayBase<T> destination, ref int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr_AddWithBufferAllocation_Private_Void_T_byref_Il2CppArrayBase_1_T_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr2;
			destination = ((intPtr5 == 0) ? null : new Il2CppArrayBase(intPtr5));
		}

		// Token: 0x06005A0D RID: 23053 RVA: 0x001E97B4 File Offset: 0x001E79B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364300, XrefRangeEnd = 1364311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppArrayBase<T> array, int arrayIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A0E RID: 23054 RVA: 0x001E9838 File Offset: 0x001E7A38
		[CallerCount(0)]
		public unsafe Il2CppArrayBase<T> GetBuffer(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr_GetBuffer_Public_Il2CppArrayBase_1_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06005A0F RID: 23055 RVA: 0x001E989C File Offset: 0x001E7A9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1364318, RefRangeEnd = 1364319, XrefRangeStart = 1364311, XrefRangeEnd = 1364318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<T> ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06005A10 RID: 23056 RVA: 0x001E98EC File Offset: 0x001E7AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364319, XrefRangeEnd = 1364320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryMove(out Il2CppArrayBase<T> array)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr_TryMove_Public_Boolean_byref_Il2CppArrayBase_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				array = ((intPtr4 == 0) ? null : new Il2CppArrayBase(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06005A11 RID: 23057 RVA: 0x001E9970 File Offset: 0x001E7B70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1364341, RefRangeEnd = 1364342, XrefRangeStart = 1364320, XrefRangeEnd = 1364341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AllocateBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LargeArrayBuilder<T>.NativeMethodInfoPtr_AllocateBuffer_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A12 RID: 23058 RVA: 0x001E99B8 File Offset: 0x001E7BB8
		// Note: this type is marked as 'beforefieldinit'.
		static LargeArrayBuilder()
		{
			Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "LargeArrayBuilder`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr);
			LargeArrayBuilder<T>.NativeFieldInfoPtr__maxCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, "_maxCapacity");
			LargeArrayBuilder<T>.NativeFieldInfoPtr__first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, "_first");
			LargeArrayBuilder<T>.NativeFieldInfoPtr__buffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, "_buffers");
			LargeArrayBuilder<T>.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, "_current");
			LargeArrayBuilder<T>.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, "_index");
			LargeArrayBuilder<T>.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, "_count");
			LargeArrayBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675371);
			LargeArrayBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675372);
			LargeArrayBuilder<T>.NativeMethodInfoPtr_AddRange_Public_Void_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675373);
			LargeArrayBuilder<T>.NativeMethodInfoPtr_AddWithBufferAllocation_Private_Void_T_byref_Il2CppArrayBase_1_T_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675374);
			LargeArrayBuilder<T>.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675375);
			LargeArrayBuilder<T>.NativeMethodInfoPtr_GetBuffer_Public_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675376);
			LargeArrayBuilder<T>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675377);
			LargeArrayBuilder<T>.NativeMethodInfoPtr_TryMove_Public_Boolean_byref_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675378);
			LargeArrayBuilder<T>.NativeMethodInfoPtr_AllocateBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr, 100675379);
		}

		// Token: 0x06005A13 RID: 23059 RVA: 0x00007B0B File Offset: 0x00005D0B
		public LargeArrayBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06005A14 RID: 23060 RVA: 0x001E9B4F File Offset: 0x001E7D4F
		public LargeArrayBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LargeArrayBuilder<T>>.NativeClassPtr))
		{
		}

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06005A15 RID: 23061 RVA: 0x001E9B64 File Offset: 0x001E7D64
		// (set) Token: 0x06005A16 RID: 23062 RVA: 0x001E9B8C File Offset: 0x001E7D8C
		public unsafe int _maxCapacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__maxCapacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__maxCapacity)) = value;
			}
		}

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06005A17 RID: 23063 RVA: 0x001E9BB0 File Offset: 0x001E7DB0
		// (set) Token: 0x06005A18 RID: 23064 RVA: 0x001E9BD9 File Offset: 0x001E7DD9
		public unsafe Il2CppArrayBase<T> _first
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__first);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__first), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06005A19 RID: 23065 RVA: 0x001E9C00 File Offset: 0x001E7E00
		// (set) Token: 0x06005A1A RID: 23066 RVA: 0x001E9C32 File Offset: 0x001E7E32
		public ArrayBuilder<Il2CppArrayBase<T>> _buffers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__buffers);
				return new ArrayBuilder<Il2CppArrayBase<T>>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ArrayBuilder<Il2CppArrayBase<T>>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__buffers), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ArrayBuilder<Il2CppArrayBase<T>>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06005A1B RID: 23067 RVA: 0x001E9C68 File Offset: 0x001E7E68
		// (set) Token: 0x06005A1C RID: 23068 RVA: 0x001E9C91 File Offset: 0x001E7E91
		public unsafe Il2CppArrayBase<T> _current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__current);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__current), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x06005A1D RID: 23069 RVA: 0x001E9CB8 File Offset: 0x001E7EB8
		// (set) Token: 0x06005A1E RID: 23070 RVA: 0x001E9CE0 File Offset: 0x001E7EE0
		public unsafe int _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__index)) = value;
			}
		}

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x06005A1F RID: 23071 RVA: 0x001E9D04 File Offset: 0x001E7F04
		// (set) Token: 0x06005A20 RID: 23072 RVA: 0x001E9D2C File Offset: 0x001E7F2C
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LargeArrayBuilder<T>.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x04004B82 RID: 19330
		private static readonly IntPtr NativeFieldInfoPtr__maxCapacity;

		// Token: 0x04004B83 RID: 19331
		private static readonly IntPtr NativeFieldInfoPtr__first;

		// Token: 0x04004B84 RID: 19332
		private static readonly IntPtr NativeFieldInfoPtr__buffers;

		// Token: 0x04004B85 RID: 19333
		private static readonly IntPtr NativeFieldInfoPtr__current;

		// Token: 0x04004B86 RID: 19334
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x04004B87 RID: 19335
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x04004B88 RID: 19336
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04004B89 RID: 19337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04004B8A RID: 19338
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_IEnumerable_1_T_0;

		// Token: 0x04004B8B RID: 19339
		private static readonly IntPtr NativeMethodInfoPtr_AddWithBufferAllocation_Private_Void_T_byref_Il2CppArrayBase_1_T_byref_Int32_0;

		// Token: 0x04004B8C RID: 19340
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0;

		// Token: 0x04004B8D RID: 19341
		private static readonly IntPtr NativeMethodInfoPtr_GetBuffer_Public_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x04004B8E RID: 19342
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0;

		// Token: 0x04004B8F RID: 19343
		private static readonly IntPtr NativeMethodInfoPtr_TryMove_Public_Boolean_byref_Il2CppArrayBase_1_T_0;

		// Token: 0x04004B90 RID: 19344
		private static readonly IntPtr NativeMethodInfoPtr_AllocateBuffer_Private_Void_0;
	}
}
