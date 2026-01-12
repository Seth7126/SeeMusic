using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000004 RID: 4
	public class MinimumBinaryHeap<T> : MinimumBinaryHeap
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002768 File Offset: 0x00000968
		public unsafe int Count
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000027BC File Offset: 0x000009BC
		public unsafe T Min
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1184612, RefRangeEnd = 1184613, XrefRangeStart = 1184612, XrefRangeEnd = 1184612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_get_Min_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000280C File Offset: 0x00000A0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184613, RefRangeEnd = 1184614, XrefRangeStart = 1184613, XrefRangeEnd = 1184613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MinimumBinaryHeap(IComparer<T> comparer, int minimumCapacity = 10)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimumCapacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr__ctor_Public_Void_IComparer_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002884 File Offset: 0x00000A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184614, XrefRangeEnd = 1184651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MinimumBinaryHeap(ICollection<T> collection, IComparer<T> comparer, int minimumCapacity = 10)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimumCapacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr__ctor_Internal_Void_ICollection_1_T_IComparer_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002914 File Offset: 0x00000B14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184661, RefRangeEnd = 1184662, XrefRangeStart = 1184651, XrefRangeEnd = 1184661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(T item)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_Insert_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000029AC File Offset: 0x00000BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184662, XrefRangeEnd = 1184670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncreaseHeapCapacityWhenFull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_IncreaseHeapCapacityWhenFull_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000029F0 File Offset: 0x00000BF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184677, RefRangeEnd = 1184679, XrefRangeStart = 1184670, XrefRangeEnd = 1184677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(T item)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_Remove_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002A88 File Offset: 0x00000C88
		[CallerCount(0)]
		public unsafe int IndexOf(T item)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_IndexOf_Private_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B30 File Offset: 0x00000D30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184688, RefRangeEnd = 1184689, XrefRangeStart = 1184679, XrefRangeEnd = 1184688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T ExtractMin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_ExtractMin_Public_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002B80 File Offset: 0x00000D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184689, XrefRangeEnd = 1184697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DecreaseHeapCapacityWhenSpare()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_DecreaseHeapCapacityWhenSpare_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002BC4 File Offset: 0x00000DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184697, XrefRangeEnd = 1184698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MinHeapify()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_MinHeapify_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002C08 File Offset: 0x00000E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Swap(ref T lhs, ref T rhs)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_Swap_Private_Static_Void_byref_T_byref_T_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			lhs = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			rhs = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002CB0 File Offset: 0x00000EB0
		[CallerCount(0)]
		public unsafe static int GetParentIndex(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_GetParentIndex_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002D04 File Offset: 0x00000F04
		[CallerCount(0)]
		public unsafe static int GetLeftChildIndex(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_GetLeftChildIndex_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002D58 File Offset: 0x00000F58
		[CallerCount(0)]
		public unsafe static int GetRightChildIndex(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr_GetRightChildIndex_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002DAC File Offset: 0x00000FAC
		[CallerCount(0)]
		public unsafe void _MinHeapify_g__UpdateSmallestIndex_21_0(ref MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique A_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr__MinHeapify_g__UpdateSmallestIndex_21_0_Private_Void_byref_ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002E08 File Offset: 0x00001008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184698, XrefRangeEnd = 1184700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _MinHeapify_g__UpdateSmallestIfCandidateIsSmaller_21_1(int candidate, ref MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique A_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref candidate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap<T>.NativeMethodInfoPtr__MinHeapify_g__UpdateSmallestIfCandidateIsSmaller_21_1_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002E78 File Offset: 0x00001078
		// Note: this type is marked as 'beforefieldinit'.
		static MinimumBinaryHeap()
		{
			Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.Services.Core.Scheduler.dll", "Unity.Services.Core.Scheduler.Internal", "MinimumBinaryHeap`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr);
			MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_Lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, "m_Lock");
			MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_Comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, "m_Comparer");
			MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_MinimumCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, "m_MinimumCapacity");
			MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_HeapArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, "m_HeapArray");
			MinimumBinaryHeap<T>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, "<Count>k__BackingField");
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663305);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663306);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_get_Min_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663307);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr__ctor_Public_Void_IComparer_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663308);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr__ctor_Internal_Void_ICollection_1_T_IComparer_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663309);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_Insert_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663310);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_IncreaseHeapCapacityWhenFull_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663311);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_Remove_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663312);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_IndexOf_Private_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663313);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_ExtractMin_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663314);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_DecreaseHeapCapacityWhenSpare_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663315);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_MinHeapify_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663316);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_Swap_Private_Static_Void_byref_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663317);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_GetParentIndex_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663318);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_GetLeftChildIndex_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663319);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr_GetRightChildIndex_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663320);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr__MinHeapify_g__UpdateSmallestIndex_21_0_Private_Void_byref_ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663321);
			MinimumBinaryHeap<T>.NativeMethodInfoPtr__MinHeapify_g__UpdateSmallestIfCandidateIsSmaller_21_1_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, 100663322);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000030AF File Offset: 0x000012AF
		public MinimumBinaryHeap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000030B8 File Offset: 0x000012B8
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000030EC File Offset: 0x000012EC
		public unsafe Object m_Lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_Lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_Lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003114 File Offset: 0x00001314
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00003148 File Offset: 0x00001348
		public unsafe IComparer<T> m_Comparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_Comparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IComparer<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_Comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00003170 File Offset: 0x00001370
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00003198 File Offset: 0x00001398
		public unsafe int m_MinimumCapacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_MinimumCapacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_MinimumCapacity)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000031BC File Offset: 0x000013BC
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000031E5 File Offset: 0x000013E5
		public unsafe Il2CppArrayBase<T> m_HeapArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_HeapArray);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_m_HeapArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000320C File Offset: 0x0000140C
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00003234 File Offset: 0x00001434
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_m_Lock;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr_m_Comparer;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_m_MinimumCapacity;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_m_HeapArray;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_get_Min_Public_get_T_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IComparer_1_T_Int32_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ICollection_1_T_IComparer_1_T_Int32_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_T_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_IncreaseHeapCapacityWhenFull_Private_Void_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_T_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Private_Int32_T_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_ExtractMin_Public_T_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_DecreaseHeapCapacityWhenSpare_Private_Void_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_MinHeapify_Private_Void_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_Swap_Private_Static_Void_byref_T_byref_T_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_GetParentIndex_Private_Static_Int32_Int32_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_GetLeftChildIndex_Private_Static_Int32_Int32_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_GetRightChildIndex_Private_Static_Int32_Int32_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr__MinHeapify_g__UpdateSmallestIndex_21_0_Private_Void_byref_ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique_1_T_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr__MinHeapify_g__UpdateSmallestIfCandidateIsSmaller_21_1_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique_1_T_0;

		// Token: 0x02000005 RID: 5
		[ObfuscatedName("Unity.Services.Core.Scheduler.Internal.MinimumBinaryHeap`1/<>c__DisplayClass21_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique : ValueType
		{
			// Token: 0x06000039 RID: 57 RVA: 0x00003258 File Offset: 0x00001458
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique()
			{
				Il2CppClassPointerStore<MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MinimumBinaryHeap<T>>.NativeClassPtr, "<>c__DisplayClass21_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique>.NativeClassPtr);
				MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_smallest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique>.NativeClassPtr, "smallest");
				MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_currentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique>.NativeClassPtr, "currentIndex");
				MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_field_Public_MinimumBinaryHeap_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique>.NativeClassPtr, "<>4__this");
			}

			// Token: 0x0600003A RID: 58 RVA: 0x000032FA File Offset: 0x000014FA
			public ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600003B RID: 59 RVA: 0x00003303 File Offset: 0x00001503
			public ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique>.NativeClassPtr))
			{
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600003C RID: 60 RVA: 0x00003318 File Offset: 0x00001518
			// (set) Token: 0x0600003D RID: 61 RVA: 0x00003340 File Offset: 0x00001540
			public unsafe int smallest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_smallest);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_smallest)) = value;
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600003E RID: 62 RVA: 0x00003364 File Offset: 0x00001564
			// (set) Token: 0x0600003F RID: 63 RVA: 0x0000338C File Offset: 0x0000158C
			public unsafe int currentIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_currentIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_currentIndex)) = value;
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000040 RID: 64 RVA: 0x000033B0 File Offset: 0x000015B0
			// (set) Token: 0x06000041 RID: 65 RVA: 0x000033E4 File Offset: 0x000015E4
			public unsafe MinimumBinaryHeap<T> field_Public_MinimumBinaryHeap_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_field_Public_MinimumBinaryHeap_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MinimumBinaryHeap<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinimumBinaryHeap<T>.ValueTypeCompilerGeneratedNPrivateSealedInsmcuInMi1TUnique.NativeFieldInfoPtr_field_Public_MinimumBinaryHeap_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeFieldInfoPtr_smallest;

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeFieldInfoPtr_currentIndex;

			// Token: 0x04000029 RID: 41
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MinimumBinaryHeap_1_T_0;
		}
	}
}
