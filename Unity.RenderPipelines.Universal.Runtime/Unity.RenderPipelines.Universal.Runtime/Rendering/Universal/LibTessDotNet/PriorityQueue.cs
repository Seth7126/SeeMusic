using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x02000198 RID: 408
	public class PriorityQueue<TValue> : Object where TValue : class
	{
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x0006D1AC File Offset: 0x0006B3AC
		public unsafe bool Empty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr_get_Empty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x0006D1FC File Offset: 0x0006B3FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740807, RefRangeEnd = 740808, XrefRangeStart = 740799, XrefRangeEnd = 740807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PriorityQueue(int initialSize, PriorityHeap<TValue>.LessOrEqual leq)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(leq);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr__ctor_Public_Void_Int32_LessOrEqual_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x0006D274 File Offset: 0x0006B474
		[CallerCount(0)]
		public unsafe static void Swap(ref int a, ref int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr_Swap_Private_Static_Void_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x0006D2D0 File Offset: 0x0006B4D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740825, RefRangeEnd = 740826, XrefRangeStart = 740808, XrefRangeEnd = 740825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x0006D314 File Offset: 0x0006B514
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740827, RefRangeEnd = 740828, XrefRangeStart = 740826, XrefRangeEnd = 740827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PQHandle Insert(TValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue = value;
					intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr_Insert_Public_PQHandle_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x0006D3BC File Offset: 0x0006B5BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740828, RefRangeEnd = 740830, XrefRangeStart = 740828, XrefRangeEnd = 740828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValue ExtractMin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr_ExtractMin_Public_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x0006D40C File Offset: 0x0006B60C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740830, RefRangeEnd = 740831, XrefRangeStart = 740830, XrefRangeEnd = 740830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValue Minimum()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr_Minimum_Public_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x0006D45C File Offset: 0x0006B65C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740832, RefRangeEnd = 740833, XrefRangeStart = 740831, XrefRangeEnd = 740832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(PQHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.NativeMethodInfoPtr_Remove_Public_Void_PQHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x0006D4B0 File Offset: 0x0006B6B0
		// Note: this type is marked as 'beforefieldinit'.
		static PriorityQueue()
		{
			Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "PriorityQueue`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr);
			PriorityQueue<TValue>.NativeFieldInfoPtr__leq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "_leq");
			PriorityQueue<TValue>.NativeFieldInfoPtr__heap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "_heap");
			PriorityQueue<TValue>.NativeFieldInfoPtr__keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "_keys");
			PriorityQueue<TValue>.NativeFieldInfoPtr__order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "_order");
			PriorityQueue<TValue>.NativeFieldInfoPtr__size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "_size");
			PriorityQueue<TValue>.NativeFieldInfoPtr__max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "_max");
			PriorityQueue<TValue>.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "_initialized");
			PriorityQueue<TValue>.NativeMethodInfoPtr_get_Empty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665499);
			PriorityQueue<TValue>.NativeMethodInfoPtr__ctor_Public_Void_Int32_LessOrEqual_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665500);
			PriorityQueue<TValue>.NativeMethodInfoPtr_Swap_Private_Static_Void_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665501);
			PriorityQueue<TValue>.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665502);
			PriorityQueue<TValue>.NativeMethodInfoPtr_Insert_Public_PQHandle_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665503);
			PriorityQueue<TValue>.NativeMethodInfoPtr_ExtractMin_Public_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665504);
			PriorityQueue<TValue>.NativeMethodInfoPtr_Minimum_Public_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665505);
			PriorityQueue<TValue>.NativeMethodInfoPtr_Remove_Public_Void_PQHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, 100665506);
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public PriorityQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x0006D648 File Offset: 0x0006B848
		// (set) Token: 0x060018FB RID: 6395 RVA: 0x0006D67C File Offset: 0x0006B87C
		public unsafe PriorityHeap<TValue>.LessOrEqual _leq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__leq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PriorityHeap<TValue>.LessOrEqual>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__leq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x0006D6A4 File Offset: 0x0006B8A4
		// (set) Token: 0x060018FD RID: 6397 RVA: 0x0006D6D8 File Offset: 0x0006B8D8
		public unsafe PriorityHeap<TValue> _heap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__heap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PriorityHeap<TValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__heap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x0006D700 File Offset: 0x0006B900
		// (set) Token: 0x060018FF RID: 6399 RVA: 0x0006D729 File Offset: 0x0006B929
		public unsafe Il2CppArrayBase<TValue> _keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__keys);
				return Il2CppArrayBase<TValue>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__keys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x0006D750 File Offset: 0x0006B950
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x0006D784 File Offset: 0x0006B984
		public unsafe Il2CppStructArray<int> _order
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__order);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__order), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0006D7AC File Offset: 0x0006B9AC
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x0006D7D4 File Offset: 0x0006B9D4
		public unsafe int _size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__size)) = value;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x0006D7F8 File Offset: 0x0006B9F8
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x0006D820 File Offset: 0x0006BA20
		public unsafe int _max
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__max);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__max)) = value;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x0006D844 File Offset: 0x0006BA44
		// (set) Token: 0x06001907 RID: 6407 RVA: 0x0006D86C File Offset: 0x0006BA6C
		public unsafe bool _initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.NativeFieldInfoPtr__initialized)) = value;
			}
		}

		// Token: 0x040011BA RID: 4538
		private static readonly IntPtr NativeFieldInfoPtr__leq;

		// Token: 0x040011BB RID: 4539
		private static readonly IntPtr NativeFieldInfoPtr__heap;

		// Token: 0x040011BC RID: 4540
		private static readonly IntPtr NativeFieldInfoPtr__keys;

		// Token: 0x040011BD RID: 4541
		private static readonly IntPtr NativeFieldInfoPtr__order;

		// Token: 0x040011BE RID: 4542
		private static readonly IntPtr NativeFieldInfoPtr__size;

		// Token: 0x040011BF RID: 4543
		private static readonly IntPtr NativeFieldInfoPtr__max;

		// Token: 0x040011C0 RID: 4544
		private static readonly IntPtr NativeFieldInfoPtr__initialized;

		// Token: 0x040011C1 RID: 4545
		private static readonly IntPtr NativeMethodInfoPtr_get_Empty_Public_get_Boolean_0;

		// Token: 0x040011C2 RID: 4546
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_LessOrEqual_TValue_0;

		// Token: 0x040011C3 RID: 4547
		private static readonly IntPtr NativeMethodInfoPtr_Swap_Private_Static_Void_byref_Int32_byref_Int32_0;

		// Token: 0x040011C4 RID: 4548
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x040011C5 RID: 4549
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_PQHandle_TValue_0;

		// Token: 0x040011C6 RID: 4550
		private static readonly IntPtr NativeMethodInfoPtr_ExtractMin_Public_TValue_0;

		// Token: 0x040011C7 RID: 4551
		private static readonly IntPtr NativeMethodInfoPtr_Minimum_Public_TValue_0;

		// Token: 0x040011C8 RID: 4552
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_PQHandle_0;

		// Token: 0x02000199 RID: 409
		public class StackItem : Object
		{
			// Token: 0x06001908 RID: 6408 RVA: 0x0006D890 File Offset: 0x0006BA90
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StackItem()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PriorityQueue<TValue>.StackItem>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityQueue<TValue>.StackItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001909 RID: 6409 RVA: 0x0006D8DC File Offset: 0x0006BADC
			// Note: this type is marked as 'beforefieldinit'.
			static StackItem()
			{
				Il2CppClassPointerStore<PriorityQueue<TValue>.StackItem>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PriorityQueue<TValue>>.NativeClassPtr, "StackItem"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PriorityQueue<TValue>.StackItem>.NativeClassPtr);
				PriorityQueue<TValue>.StackItem.NativeFieldInfoPtr_p = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>.StackItem>.NativeClassPtr, "p");
				PriorityQueue<TValue>.StackItem.NativeFieldInfoPtr_r = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityQueue<TValue>.StackItem>.NativeClassPtr, "r");
				PriorityQueue<TValue>.StackItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityQueue<TValue>.StackItem>.NativeClassPtr, 100665507);
			}

			// Token: 0x0600190A RID: 6410 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public StackItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008EA RID: 2282
			// (get) Token: 0x0600190B RID: 6411 RVA: 0x0006D980 File Offset: 0x0006BB80
			// (set) Token: 0x0600190C RID: 6412 RVA: 0x0006D9A8 File Offset: 0x0006BBA8
			public unsafe int p
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.StackItem.NativeFieldInfoPtr_p);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.StackItem.NativeFieldInfoPtr_p)) = value;
				}
			}

			// Token: 0x170008EB RID: 2283
			// (get) Token: 0x0600190D RID: 6413 RVA: 0x0006D9CC File Offset: 0x0006BBCC
			// (set) Token: 0x0600190E RID: 6414 RVA: 0x0006D9F4 File Offset: 0x0006BBF4
			public unsafe int r
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.StackItem.NativeFieldInfoPtr_r);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityQueue<TValue>.StackItem.NativeFieldInfoPtr_r)) = value;
				}
			}

			// Token: 0x040011C9 RID: 4553
			private static readonly IntPtr NativeFieldInfoPtr_p;

			// Token: 0x040011CA RID: 4554
			private static readonly IntPtr NativeFieldInfoPtr_r;

			// Token: 0x040011CB RID: 4555
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
