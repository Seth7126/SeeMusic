using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000330 RID: 816
	public sealed class ValueListBuilder<T> : ValueType
	{
		// Token: 0x06002F03 RID: 12035 RVA: 0x000EC8EC File Offset: 0x000EAAEC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 617216, RefRangeEnd = 617225, XrefRangeStart = 617216, XrefRangeEnd = 617216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueListBuilder(Span<T> initialSpan)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialSpan);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Span_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x000EC954 File Offset: 0x000EAB54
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

		// Token: 0x17000E83 RID: 3715
		public unsafe ref T this[int index]
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 617225, RefRangeEnd = 617228, XrefRangeStart = 617225, XrefRangeEnd = 617225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_get_Item_Public_get_byref_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x000ECA1C File Offset: 0x000EAC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617228, XrefRangeEnd = 617231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x06002F07 RID: 12039 RVA: 0x000ECAB8 File Offset: 0x000EACB8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 617236, RefRangeEnd = 617240, XrefRangeStart = 617231, XrefRangeEnd = 617236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadOnlySpan<T> AsSpan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_AsSpan_Public_ReadOnlySpan_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ReadOnlySpan<T>(intPtr);
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000ECB08 File Offset: 0x000EAD08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617240, XrefRangeEnd = 617245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000ECB50 File Offset: 0x000EAD50
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 617262, RefRangeEnd = 617267, XrefRangeStart = 617245, XrefRangeEnd = 617262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Grow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_Grow_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x000ECB98 File Offset: 0x000EAD98
		[CallerCount(0)]
		public unsafe T Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueListBuilder<T>.NativeMethodInfoPtr_Pop_Public_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x000ECBEC File Offset: 0x000EADEC
		// Note: this type is marked as 'beforefieldinit'.
		static ValueListBuilder()
		{
			Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Generic", "ValueListBuilder`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr);
			ValueListBuilder<T>.NativeFieldInfoPtr__span = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, "_span");
			ValueListBuilder<T>.NativeFieldInfoPtr__arrayFromPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, "_arrayFromPool");
			ValueListBuilder<T>.NativeFieldInfoPtr__pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, "_pos");
			ValueListBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Span_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100668998);
			ValueListBuilder<T>.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100668999);
			ValueListBuilder<T>.NativeMethodInfoPtr_get_Item_Public_get_byref_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100669000);
			ValueListBuilder<T>.NativeMethodInfoPtr_Append_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100669001);
			ValueListBuilder<T>.NativeMethodInfoPtr_AsSpan_Public_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100669002);
			ValueListBuilder<T>.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100669003);
			ValueListBuilder<T>.NativeMethodInfoPtr_Grow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100669004);
			ValueListBuilder<T>.NativeMethodInfoPtr_Pop_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr, 100669005);
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000042F3 File Offset: 0x000024F3
		public ValueListBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x000ECD33 File Offset: 0x000EAF33
		public ValueListBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueListBuilder<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06002F0E RID: 12046 RVA: 0x000ECD48 File Offset: 0x000EAF48
		// (set) Token: 0x06002F0F RID: 12047 RVA: 0x000ECD7C File Offset: 0x000EAF7C
		public unsafe Span<T> _span
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__span);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Span<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueListBuilder<T>.NativeFieldInfoPtr__span), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06002F10 RID: 12048 RVA: 0x000ECDA4 File Offset: 0x000EAFA4
		// (set) Token: 0x06002F11 RID: 12049 RVA: 0x000ECDCD File Offset: 0x000EAFCD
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

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06002F12 RID: 12050 RVA: 0x000ECDF4 File Offset: 0x000EAFF4
		// (set) Token: 0x06002F13 RID: 12051 RVA: 0x000ECE1C File Offset: 0x000EB01C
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

		// Token: 0x0400248E RID: 9358
		private static readonly IntPtr NativeFieldInfoPtr__span;

		// Token: 0x0400248F RID: 9359
		private static readonly IntPtr NativeFieldInfoPtr__arrayFromPool;

		// Token: 0x04002490 RID: 9360
		private static readonly IntPtr NativeFieldInfoPtr__pos;

		// Token: 0x04002491 RID: 9361
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Span_1_T_0;

		// Token: 0x04002492 RID: 9362
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x04002493 RID: 9363
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_byref_T_Int32_0;

		// Token: 0x04002494 RID: 9364
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_Void_T_0;

		// Token: 0x04002495 RID: 9365
		private static readonly IntPtr NativeMethodInfoPtr_AsSpan_Public_ReadOnlySpan_1_T_0;

		// Token: 0x04002496 RID: 9366
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x04002497 RID: 9367
		private static readonly IntPtr NativeMethodInfoPtr_Grow_Private_Void_0;

		// Token: 0x04002498 RID: 9368
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Public_T_0;
	}
}
