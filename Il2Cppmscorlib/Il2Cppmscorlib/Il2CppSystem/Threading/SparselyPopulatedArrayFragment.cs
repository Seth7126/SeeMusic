using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200026F RID: 623
	public class SparselyPopulatedArrayFragment<T> : Object where T : class
	{
		// Token: 0x06001E36 RID: 7734 RVA: 0x000B3468 File Offset: 0x000B1668
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 1287356, RefRangeEnd = 1287385, XrefRangeStart = 1287356, XrefRangeEnd = 1287385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SparselyPopulatedArrayFragment(int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x000B34C8 File Offset: 0x000B16C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290283, XrefRangeEnd = 1290290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SparselyPopulatedArrayFragment(int size, SparselyPopulatedArrayFragment<T> prev)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(prev);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_SparselyPopulatedArrayFragment_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000597 RID: 1431
		public unsafe T this[int index]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1290291, RefRangeEnd = 1290292, XrefRangeStart = 1290290, XrefRangeEnd = 1290291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_get_Item_Internal_get_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000B35A0 File Offset: 0x000B17A0
		public unsafe int Length
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x000B35F0 File Offset: 0x000B17F0
		public unsafe SparselyPopulatedArrayFragment<T> Prev
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1290293, RefRangeEnd = 1290301, XrefRangeStart = 1290292, XrefRangeEnd = 1290293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_get_Prev_Internal_get_SparselyPopulatedArrayFragment_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000B3648 File Offset: 0x000B1848
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1290302, RefRangeEnd = 1290305, XrefRangeStart = 1290301, XrefRangeEnd = 1290302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T SafeAtomicRemove(int index, T expectedElement)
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
				T t = expectedElement;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref expectedElement;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_SafeAtomicRemove_Internal_T_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000B3700 File Offset: 0x000B1900
		// Note: this type is marked as 'beforefieldinit'.
		static SparselyPopulatedArrayFragment()
		{
			Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SparselyPopulatedArrayFragment`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr);
			SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, "_elements");
			SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__freeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, "_freeCount");
			SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, "_next");
			SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, "_prev");
			SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, 100667921);
			SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_SparselyPopulatedArrayFragment_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, 100667922);
			SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_get_Item_Internal_get_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, 100667923);
			SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, 100667924);
			SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_get_Prev_Internal_get_SparselyPopulatedArrayFragment_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, 100667925);
			SparselyPopulatedArrayFragment<T>.NativeMethodInfoPtr_SafeAtomicRemove_Internal_T_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayFragment<T>>.NativeClassPtr, 100667926);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0000215C File Offset: 0x0000035C
		public SparselyPopulatedArrayFragment(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x000B3834 File Offset: 0x000B1A34
		// (set) Token: 0x06001E3F RID: 7743 RVA: 0x000B385D File Offset: 0x000B1A5D
		public unsafe Il2CppArrayBase<T> _elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__elements);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000B3884 File Offset: 0x000B1A84
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x000B38AC File Offset: 0x000B1AAC
		public unsafe int _freeCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__freeCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__freeCount)) = value;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x000B38D0 File Offset: 0x000B1AD0
		// (set) Token: 0x06001E43 RID: 7747 RVA: 0x000B3904 File Offset: 0x000B1B04
		public unsafe SparselyPopulatedArrayFragment<T> _next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x000B392C File Offset: 0x000B1B2C
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x000B3960 File Offset: 0x000B1B60
		public unsafe SparselyPopulatedArrayFragment<T> _prev
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__prev);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayFragment<T>.NativeFieldInfoPtr__prev), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D60 RID: 7520
		private static readonly IntPtr NativeFieldInfoPtr__elements;

		// Token: 0x04001D61 RID: 7521
		private static readonly IntPtr NativeFieldInfoPtr__freeCount;

		// Token: 0x04001D62 RID: 7522
		private static readonly IntPtr NativeFieldInfoPtr__next;

		// Token: 0x04001D63 RID: 7523
		private static readonly IntPtr NativeFieldInfoPtr__prev;

		// Token: 0x04001D64 RID: 7524
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04001D65 RID: 7525
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_SparselyPopulatedArrayFragment_1_T_0;

		// Token: 0x04001D66 RID: 7526
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_T_Int32_0;

		// Token: 0x04001D67 RID: 7527
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Internal_get_Int32_0;

		// Token: 0x04001D68 RID: 7528
		private static readonly IntPtr NativeMethodInfoPtr_get_Prev_Internal_get_SparselyPopulatedArrayFragment_1_T_0;

		// Token: 0x04001D69 RID: 7529
		private static readonly IntPtr NativeMethodInfoPtr_SafeAtomicRemove_Internal_T_Int32_T_0;
	}
}
