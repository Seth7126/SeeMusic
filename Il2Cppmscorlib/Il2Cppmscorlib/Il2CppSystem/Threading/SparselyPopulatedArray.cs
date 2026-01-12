using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200026D RID: 621
	public class SparselyPopulatedArray<T> : Object where T : class
	{
		// Token: 0x06001E23 RID: 7715 RVA: 0x000B2ECC File Offset: 0x000B10CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290252, RefRangeEnd = 1290253, XrefRangeStart = 1290245, XrefRangeEnd = 1290252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SparselyPopulatedArray(int initialSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArray<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x000B2F2C File Offset: 0x000B112C
		public unsafe SparselyPopulatedArrayFragment<T> Tail
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1290254, RefRangeEnd = 1290255, XrefRangeStart = 1290253, XrefRangeEnd = 1290254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArray<T>.NativeMethodInfoPtr_get_Tail_Internal_get_SparselyPopulatedArrayFragment_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x000B2F84 File Offset: 0x000B1184
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290282, RefRangeEnd = 1290283, XrefRangeStart = 1290255, XrefRangeEnd = 1290282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SparselyPopulatedArrayAddInfo<T> Add(T element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = element;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref element;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArray<T>.NativeMethodInfoPtr_Add_Internal_SparselyPopulatedArrayAddInfo_1_T_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return new SparselyPopulatedArrayAddInfo<T>(intPtr2);
			}
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x000B3024 File Offset: 0x000B1224
		// Note: this type is marked as 'beforefieldinit'.
		static SparselyPopulatedArray()
		{
			Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SparselyPopulatedArray`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr);
			SparselyPopulatedArray<T>.NativeFieldInfoPtr__head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr, "_head");
			SparselyPopulatedArray<T>.NativeFieldInfoPtr__tail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr, "_tail");
			SparselyPopulatedArray<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr, 100667915);
			SparselyPopulatedArray<T>.NativeMethodInfoPtr_get_Tail_Internal_get_SparselyPopulatedArrayFragment_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr, 100667916);
			SparselyPopulatedArray<T>.NativeMethodInfoPtr_Add_Internal_SparselyPopulatedArrayAddInfo_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArray<T>>.NativeClassPtr, 100667917);
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x0000215C File Offset: 0x0000035C
		public SparselyPopulatedArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x000B30F4 File Offset: 0x000B12F4
		// (set) Token: 0x06001E29 RID: 7721 RVA: 0x000B3128 File Offset: 0x000B1328
		public unsafe SparselyPopulatedArrayFragment<T> _head
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArray<T>.NativeFieldInfoPtr__head);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArray<T>.NativeFieldInfoPtr__head), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001E2A RID: 7722 RVA: 0x000B3150 File Offset: 0x000B1350
		// (set) Token: 0x06001E2B RID: 7723 RVA: 0x000B3184 File Offset: 0x000B1384
		public unsafe SparselyPopulatedArrayFragment<T> _tail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArray<T>.NativeFieldInfoPtr__tail);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArray<T>.NativeFieldInfoPtr__tail), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D56 RID: 7510
		private static readonly IntPtr NativeFieldInfoPtr__head;

		// Token: 0x04001D57 RID: 7511
		private static readonly IntPtr NativeFieldInfoPtr__tail;

		// Token: 0x04001D58 RID: 7512
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04001D59 RID: 7513
		private static readonly IntPtr NativeMethodInfoPtr_get_Tail_Internal_get_SparselyPopulatedArrayFragment_1_T_0;

		// Token: 0x04001D5A RID: 7514
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_SparselyPopulatedArrayAddInfo_1_T_T_0;
	}
}
