using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000B0 RID: 176
	public sealed class ListBuffer<T> : ValueType where T : new()
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0002864C File Offset: 0x0002684C
		public unsafe T* BufferPtr
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_get_BufferPtr_Internal_get_ptr_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<T*>(intPtr3) : null;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x000286A8 File Offset: 0x000268A8
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00028700 File Offset: 0x00026900
		public unsafe int Capacity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00028758 File Offset: 0x00026958
		[CallerCount(0)]
		public unsafe ListBuffer(T* bufferPtr, int* countPtr, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bufferPtr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(countPtr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr__ctor_Public_Void_ptr_T_ptr_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700025E RID: 606
		public unsafe ref T this[[In] ref int index]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_get_Item_Public_get_byref_T_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0002885C File Offset: 0x00026A5C
		[CallerCount(0)]
		public unsafe ref T GetUnchecked([In] ref int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_GetUnchecked_Public_byref_T_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000288CC File Offset: 0x00026ACC
		[CallerCount(0)]
		public unsafe bool TryAdd([In] ref T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(value);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_TryAdd_Public_Boolean_byref_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0002895C File Offset: 0x00026B5C
		[CallerCount(0)]
		public unsafe void CopyTo(T* dstBuffer, int startDstIndex, int copyCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dstBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startDstIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_CopyTo_Public_Void_ptr_T_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x000289E0 File Offset: 0x00026BE0
		[CallerCount(0)]
		public unsafe bool TryCopyTo(ListBuffer<T> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_TryCopyTo_Public_Boolean_ListBuffer_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00028A54 File Offset: 0x00026C54
		[CallerCount(0)]
		public unsafe bool TryCopyFrom(T* srcPtr, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(srcPtr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBuffer<T>.NativeMethodInfoPtr_TryCopyFrom_Public_Boolean_ptr_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00028AD4 File Offset: 0x00026CD4
		// Note: this type is marked as 'beforefieldinit'.
		static ListBuffer()
		{
			Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ListBuffer`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr);
			ListBuffer<T>.NativeFieldInfoPtr_m_BufferPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, "m_BufferPtr");
			ListBuffer<T>.NativeFieldInfoPtr_m_Capacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, "m_Capacity");
			ListBuffer<T>.NativeFieldInfoPtr_m_CountPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, "m_CountPtr");
			ListBuffer<T>.NativeMethodInfoPtr_get_BufferPtr_Internal_get_ptr_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664118);
			ListBuffer<T>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664119);
			ListBuffer<T>.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664120);
			ListBuffer<T>.NativeMethodInfoPtr__ctor_Public_Void_ptr_T_ptr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664121);
			ListBuffer<T>.NativeMethodInfoPtr_get_Item_Public_get_byref_T_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664122);
			ListBuffer<T>.NativeMethodInfoPtr_GetUnchecked_Public_byref_T_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664123);
			ListBuffer<T>.NativeMethodInfoPtr_TryAdd_Public_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664124);
			ListBuffer<T>.NativeMethodInfoPtr_CopyTo_Public_Void_ptr_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664125);
			ListBuffer<T>.NativeMethodInfoPtr_TryCopyTo_Public_Boolean_ListBuffer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664126);
			ListBuffer<T>.NativeMethodInfoPtr_TryCopyFrom_Public_Boolean_ptr_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr, 100664127);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0000415B File Offset: 0x0000235B
		public ListBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00028C43 File Offset: 0x00026E43
		public ListBuffer()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListBuffer<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00028C58 File Offset: 0x00026E58
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x00028C8C File Offset: 0x00026E8C
		public unsafe T* m_BufferPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBuffer<T>.NativeFieldInfoPtr_m_BufferPtr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<T*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBuffer<T>.NativeFieldInfoPtr_m_BufferPtr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00028CB4 File Offset: 0x00026EB4
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x00028CDC File Offset: 0x00026EDC
		public unsafe int m_Capacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBuffer<T>.NativeFieldInfoPtr_m_Capacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBuffer<T>.NativeFieldInfoPtr_m_Capacity)) = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00028D00 File Offset: 0x00026F00
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00028D34 File Offset: 0x00026F34
		public unsafe int* m_CountPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBuffer<T>.NativeFieldInfoPtr_m_CountPtr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<int*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBuffer<T>.NativeFieldInfoPtr_m_CountPtr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000636 RID: 1590
		private static readonly IntPtr NativeFieldInfoPtr_m_BufferPtr;

		// Token: 0x04000637 RID: 1591
		private static readonly IntPtr NativeFieldInfoPtr_m_Capacity;

		// Token: 0x04000638 RID: 1592
		private static readonly IntPtr NativeFieldInfoPtr_m_CountPtr;

		// Token: 0x04000639 RID: 1593
		private static readonly IntPtr NativeMethodInfoPtr_get_BufferPtr_Internal_get_ptr_T_0;

		// Token: 0x0400063A RID: 1594
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x0400063B RID: 1595
		private static readonly IntPtr NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0;

		// Token: 0x0400063C RID: 1596
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_T_ptr_Int32_Int32_0;

		// Token: 0x0400063D RID: 1597
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_byref_T_byref_Int32_0;

		// Token: 0x0400063E RID: 1598
		private static readonly IntPtr NativeMethodInfoPtr_GetUnchecked_Public_byref_T_byref_Int32_0;

		// Token: 0x0400063F RID: 1599
		private static readonly IntPtr NativeMethodInfoPtr_TryAdd_Public_Boolean_byref_T_0;

		// Token: 0x04000640 RID: 1600
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_ptr_T_Int32_Int32_0;

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeMethodInfoPtr_TryCopyTo_Public_Boolean_ListBuffer_1_T_0;

		// Token: 0x04000642 RID: 1602
		private static readonly IntPtr NativeMethodInfoPtr_TryCopyFrom_Public_Boolean_ptr_T_Int32_0;
	}
}
