using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x0200071F RID: 1823
	[DefaultMember("Item")]
	public sealed class ValueListBuilder<T> : ValueType
	{
		// Token: 0x060059E7 RID: 23015 RVA: 0x001E8B0C File Offset: 0x001E6D0C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 617216, RefRangeEnd = 617225, XrefRangeStart = 617216, XrefRangeEnd = 617225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueListBuilder(Span<T> initialSpan)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(initialSpan));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Span_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x060059E8 RID: 23016 RVA: 0x001E8B78 File Offset: 0x001E6D78
		public unsafe int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060059E9 RID: 23017 RVA: 0x001E8BD0 File Offset: 0x001E6DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Append(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_Append_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060059EA RID: 23018 RVA: 0x001E8C6C File Offset: 0x001E6E6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 617236, RefRangeEnd = 617240, XrefRangeStart = 617236, XrefRangeEnd = 617240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadOnlySpan<T> AsSpan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_AsSpan_Public_ReadOnlySpan_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ReadOnlySpan<T>(intPtr);
		}

		// Token: 0x060059EB RID: 23019 RVA: 0x001E8CBC File Offset: 0x001E6EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060059EC RID: 23020 RVA: 0x001E8D04 File Offset: 0x001E6F04
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 617262, RefRangeEnd = 617267, XrefRangeStart = 617262, XrefRangeEnd = 617267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Grow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_Grow_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060059ED RID: 23021 RVA: 0x001E8D4C File Offset: 0x001E6F4C
		// Note: this type is marked as 'beforefieldinit'.
		static ValueListBuilder()
		{
			Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "ValueListBuilder`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr);
			ValueListBuilder<T>.NativeFieldInfoPtr__span = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, "_span");
			ValueListBuilder<T>.NativeFieldInfoPtr__arrayFromPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, "_arrayFromPool");
			ValueListBuilder<T>.NativeFieldInfoPtr__pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, "_pos");
			ValueListBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Span_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100675357);
			ValueListBuilder<T>.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100675358);
			ValueListBuilder<T>.NativeMethodInfoPtr_Append_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100675359);
			ValueListBuilder<T>.NativeMethodInfoPtr_AsSpan_Public_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100675360);
			ValueListBuilder<T>.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100675361);
			ValueListBuilder<T>.NativeMethodInfoPtr_Grow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100675362);
		}

		// Token: 0x060059EE RID: 23022 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ValueListBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060059EF RID: 23023 RVA: 0x001E8E6B File Offset: 0x001E706B
		public ValueListBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr))
		{
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x060059F0 RID: 23024 RVA: 0x001E8E80 File Offset: 0x001E7080
		// (set) Token: 0x060059F1 RID: 23025 RVA: 0x001E8EB2 File Offset: 0x001E70B2
		public Span<T> _span
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__span);
				return new Span<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Span<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__span), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Span<T>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x060059F2 RID: 23026 RVA: 0x001E8EE8 File Offset: 0x001E70E8
		// (set) Token: 0x060059F3 RID: 23027 RVA: 0x001E8F11 File Offset: 0x001E7111
		public unsafe Il2CppArrayBase<T> _arrayFromPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__arrayFromPool);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__arrayFromPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x060059F4 RID: 23028 RVA: 0x001E8F38 File Offset: 0x001E7138
		// (set) Token: 0x060059F5 RID: 23029 RVA: 0x001E8F60 File Offset: 0x001E7160
		public unsafe int _pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__pos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__pos)) = value;
			}
		}

		// Token: 0x04004B6D RID: 19309
		private static readonly IntPtr NativeFieldInfoPtr__span;

		// Token: 0x04004B6E RID: 19310
		private static readonly IntPtr NativeFieldInfoPtr__arrayFromPool;

		// Token: 0x04004B6F RID: 19311
		private static readonly IntPtr NativeFieldInfoPtr__pos;

		// Token: 0x04004B70 RID: 19312
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Span_1_T_0;

		// Token: 0x04004B71 RID: 19313
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x04004B72 RID: 19314
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_Void_T_0;

		// Token: 0x04004B73 RID: 19315
		private static readonly IntPtr NativeMethodInfoPtr_AsSpan_Public_ReadOnlySpan_1_T_0;

		// Token: 0x04004B74 RID: 19316
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x04004B75 RID: 19317
		private static readonly IntPtr NativeMethodInfoPtr_Grow_Private_Void_0;
	}
}
