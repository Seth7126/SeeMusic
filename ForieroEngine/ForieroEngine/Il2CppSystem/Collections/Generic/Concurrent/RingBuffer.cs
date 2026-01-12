using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic.Concurrent
{
	// Token: 0x02000043 RID: 67
	public class RingBuffer<T> : Object
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x0000DFFC File Offset: 0x0000C1FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115877, XrefRangeEnd = 1115881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RingBuffer(int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000E05C File Offset: 0x0000C25C
		public unsafe int Capacity
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000EC RID: 236
		public unsafe T this[long index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115881, XrefRangeEnd = 1115882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115882, XrefRangeEnd = 1115886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_Int64_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000E1B8 File Offset: 0x0000C3B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115886, XrefRangeEnd = 1115891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Dequeue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_Dequeue_Public_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000E208 File Offset: 0x0000C408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115891, XrefRangeEnd = 1115895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryDequeue(out T obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref obj;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(T).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					obj = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115895, XrefRangeEnd = 1115899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enqueue(T item)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_Enqueue_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000E354 File Offset: 0x0000C554
		public unsafe int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115899, XrefRangeEnd = 1115901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		[CallerCount(0)]
		public unsafe static int NextPowerOfTwo(int x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RingBuffer<T>.NativeMethodInfoPtr_NextPowerOfTwo_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000E3F8 File Offset: 0x0000C5F8
		// Note: this type is marked as 'beforefieldinit'.
		static RingBuffer()
		{
			Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "System.Collections.Generic.Concurrent", "RingBuffer`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr);
			RingBuffer<T>.NativeFieldInfoPtr__entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, "_entries");
			RingBuffer<T>.NativeFieldInfoPtr__modMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, "_modMask");
			RingBuffer<T>.NativeFieldInfoPtr__consumerCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, "_consumerCursor");
			RingBuffer<T>.NativeFieldInfoPtr__producerCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, "_producerCursor");
			RingBuffer<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663573);
			RingBuffer<T>.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663574);
			RingBuffer<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663575);
			RingBuffer<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_Int64_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663576);
			RingBuffer<T>.NativeMethodInfoPtr_Dequeue_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663577);
			RingBuffer<T>.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663578);
			RingBuffer<T>.NativeMethodInfoPtr_Enqueue_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663579);
			RingBuffer<T>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663580);
			RingBuffer<T>.NativeMethodInfoPtr_NextPowerOfTwo_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RingBuffer<T>>.NativeClassPtr, 100663581);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00004557 File Offset: 0x00002757
		public RingBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000E568 File Offset: 0x0000C768
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0000E591 File Offset: 0x0000C791
		public unsafe Il2CppArrayBase<T> _entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__entries);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000E5B8 File Offset: 0x0000C7B8
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		public unsafe int _modMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__modMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__modMask)) = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000E604 File Offset: 0x0000C804
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000E62C File Offset: 0x0000C82C
		public unsafe Volatile.PaddedLong _consumerCursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__consumerCursor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__consumerCursor)) = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000E650 File Offset: 0x0000C850
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000E678 File Offset: 0x0000C878
		public unsafe Volatile.PaddedLong _producerCursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__producerCursor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RingBuffer<T>.NativeFieldInfoPtr__producerCursor)) = value;
			}
		}

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeFieldInfoPtr__entries;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeFieldInfoPtr__modMask;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeFieldInfoPtr__consumerCursor;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeFieldInfoPtr__producerCursor;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_Int64_0;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int64_T_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_Dequeue_Public_T_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr_Enqueue_Public_Void_T_0;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_NextPowerOfTwo_Private_Static_Int32_Int32_0;
	}
}
