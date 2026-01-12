using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using NatML.API.Types;
using NatML.Types;
using Unity.Collections;
using UnityEngine;

namespace NatML.Features
{
	// Token: 0x0200002B RID: 43
	public sealed class MLArrayFeature<T> : MLFeature where T : new()
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000A54C File Offset: 0x0000874C
		public unsafe Il2CppStructArray<int> shape
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121038, XrefRangeEnd = 1121040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_shape_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000A5A4 File Offset: 0x000087A4
		public unsafe int elementCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121040, XrefRangeEnd = 1121046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_elementCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000082 RID: 130
		public unsafe T this[[In] ref int idx]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx;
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x17000083 RID: 131
		public unsafe T this[[In] ref int idx0, [In] ref int idx1]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x17000084 RID: 132
		public unsafe T this[[In] ref int idx0, [In] ref int idx1, [In] ref int idx2]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx2;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x17000085 RID: 133
		public unsafe T this[[In] ref int idx0, [In] ref int idx1, [In] ref int idx2, [In] ref int idx3]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx2;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx3;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx2;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx3;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_byref_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x17000086 RID: 134
		public unsafe T this[[In] ref int idx0, [In] ref int idx1, [In] ref int idx2, [In] ref int idx3, [In] ref int idx4]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx2;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx3;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &idx0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx1;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx2;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx3;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx4;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x17000087 RID: 135
		public unsafe T this[Il2CppStructArray<int> idx = null]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121046, XrefRangeEnd = 1121047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				if (idx == null)
				{
					idx = new Il2CppStructArray<int>(0L);
				}
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(idx);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121047, XrefRangeEnd = 1121048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				if (idx == null)
				{
					idx = new Il2CppStructArray<int>(0L);
				}
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(idx);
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_Il2CppStructArray_1_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000AE00 File Offset: 0x00009000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1121083, RefRangeEnd = 1121084, XrefRangeStart = 1121048, XrefRangeEnd = 1121083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(Il2CppArrayBase<T> data, Il2CppStructArray<int> shape = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shape);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000AE7C File Offset: 0x0000907C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121084, XrefRangeEnd = 1121092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(NativeArray<T> data, Il2CppStructArray<int> shape = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shape);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_T_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000AEF8 File Offset: 0x000090F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121092, XrefRangeEnd = 1121101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(T* data, Il2CppStructArray<int> shape = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shape);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_ptr_T_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000AF74 File Offset: 0x00009174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121101, XrefRangeEnd = 1121124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(Il2CppArrayBase<T> data, MLArrayType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_MLArrayType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000AFF0 File Offset: 0x000091F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121124, XrefRangeEnd = 1121133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(NativeArray<T> data, MLArrayType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_T_MLArrayType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000B06C File Offset: 0x0000926C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121133, XrefRangeEnd = 1121137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(T* data, MLArrayType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_ptr_T_MLArrayType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000B0E8 File Offset: 0x000092E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1121139, RefRangeEnd = 1121140, XrefRangeStart = 1121137, XrefRangeEnd = 1121139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(MLEdgeFeature feature)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref feature;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_MLEdgeFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000B148 File Offset: 0x00009348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121140, XrefRangeEnd = 1121150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature(MLCloudFeature feature)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(feature));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000B1B0 File Offset: 0x000093B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121150, XrefRangeEnd = 1121297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature<T> Flatten(int startDim = 0, int endDim = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startDim;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endDim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_Flatten_Public_MLArrayFeature_1_T_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLArrayFeature<T>>(intPtr3) : null;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000B22C File Offset: 0x0000942C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121297, XrefRangeEnd = 1121315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature<T> Permute(Il2CppStructArray<int> dims = null)
		{
			if (dims == null)
			{
				dims = new Il2CppStructArray<int>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dims);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_Permute_Public_MLArrayFeature_1_T_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLArrayFeature<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000B2B0 File Offset: 0x000094B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121315, XrefRangeEnd = 1121447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature<T> Squeeze(int dim = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dim;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_Squeeze_Public_MLArrayFeature_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLArrayFeature<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000B318 File Offset: 0x00009518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121447, XrefRangeEnd = 1121494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayFeature<T> View(Il2CppStructArray<int> shape = null)
		{
			if (shape == null)
			{
				shape = new Il2CppStructArray<int>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shape);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_View_Public_MLArrayFeature_1_T_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLArrayFeature<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000B39C File Offset: 0x0000959C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121494, XrefRangeEnd = 1121496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo<U>(MLArrayFeature<U> destination) where U : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<U>.MethodInfoStoreGeneric_CopyTo_Public_Void_MLArrayFeature_1_U_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000B3F8 File Offset: 0x000095F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121496, XrefRangeEnd = 1121514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Texture2D destination, bool upload = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upload;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_CopyTo_Public_Void_Texture2D_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000B464 File Offset: 0x00009664
		[CallerCount(0)]
		public unsafe Il2CppArrayBase<T> ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000B4B0 File Offset: 0x000096B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121514, XrefRangeEnd = 1121521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<U> ToArray<U>() where U : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<U>.MethodInfoStoreGeneric_ToArray_Public_Il2CppArrayBase_1_U_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<U>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000B4FC File Offset: 0x000096FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1121521, RefRangeEnd = 1121522, XrefRangeStart = 1121521, XrefRangeEnd = 1121521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ref T GetPinnableReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_GetPinnableReference_Public_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000B554 File Offset: 0x00009754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121522, XrefRangeEnd = 1121535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLEdgeFeature NatML_Features_IMLEdgeFeature_Create(MLFeatureType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000B5BC File Offset: 0x000097BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121535, XrefRangeEnd = 1121545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLCloudFeature NatML_Features_IMLCloudFeature_Create(MLFeatureType _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MLCloudFeature(intPtr);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000B620 File Offset: 0x00009820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121545, XrefRangeEnd = 1121548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> ComputeStrides(Il2CppStructArray<int> shape)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shape);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_ComputeStrides_Private_Static_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000B680 File Offset: 0x00009880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121548, XrefRangeEnd = 1121560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> GetFeatureData(MLCloudFeature feature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(feature));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr_GetFeatureData_Private_Static_Il2CppArrayBase_1_T_MLCloudFeature_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000B6D8 File Offset: 0x000098D8
		[CallerCount(0)]
		public unsafe int _Permute_b__31_0(int d)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__Permute_b__31_0_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000B73C File Offset: 0x0000993C
		[CallerCount(0)]
		public unsafe int _Permute_b__31_1(int d)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.NativeMethodInfoPtr__Permute_b__31_1_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000B79E File Offset: 0x0000999E
		public T get_Item(params int[] idx)
		{
			return this[new Il2CppStructArray<int>(idx)];
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000B7AF File Offset: 0x000099AF
		public void set_Item(params int[] idx, T value)
		{
			this[new Il2CppStructArray<int>(idx)] = value;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000B7C4 File Offset: 0x000099C4
		public MLArrayFeature<T> Permute(params int[] dims)
		{
			return this.Permute(new Il2CppStructArray<int>(dims));
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000B7D5 File Offset: 0x000099D5
		public MLArrayFeature<T> View(params int[] shape)
		{
			return this.View(new Il2CppStructArray<int>(shape));
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000B7E8 File Offset: 0x000099E8
		// Note: this type is marked as 'beforefieldinit'.
		static MLArrayFeature()
		{
			Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLArrayFeature`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr);
			MLArrayFeature<T>.NativeFieldInfoPtr_array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, "array");
			MLArrayFeature<T>.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, "buffer");
			MLArrayFeature<T>.NativeFieldInfoPtr_strides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, "strides");
			MLArrayFeature<T>.NativeFieldInfoPtr_Dtypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, "Dtypes");
			MLArrayFeature<T>.NativeFieldInfoPtr_TextureFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, "TextureFormats");
			MLArrayFeature<T>.NativeMethodInfoPtr_get_shape_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663475);
			MLArrayFeature<T>.NativeMethodInfoPtr_get_elementCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663476);
			MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663477);
			MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663478);
			MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663479);
			MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663480);
			MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663481);
			MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663482);
			MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663483);
			MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_byref_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663484);
			MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663485);
			MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663486);
			MLArrayFeature<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663487);
			MLArrayFeature<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_Il2CppStructArray_1_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663488);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663489);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_T_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663490);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_ptr_T_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663491);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_MLArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663492);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_T_MLArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663493);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_ptr_T_MLArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663494);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_MLEdgeFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663495);
			MLArrayFeature<T>.NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663496);
			MLArrayFeature<T>.NativeMethodInfoPtr_Flatten_Public_MLArrayFeature_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663497);
			MLArrayFeature<T>.NativeMethodInfoPtr_Permute_Public_MLArrayFeature_1_T_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663498);
			MLArrayFeature<T>.NativeMethodInfoPtr_Squeeze_Public_MLArrayFeature_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663499);
			MLArrayFeature<T>.NativeMethodInfoPtr_View_Public_MLArrayFeature_1_T_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663500);
			MLArrayFeature<T>.NativeMethodInfoPtr_CopyTo_Public_Void_MLArrayFeature_1_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663501);
			MLArrayFeature<T>.NativeMethodInfoPtr_CopyTo_Public_Void_Texture2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663502);
			MLArrayFeature<T>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663503);
			MLArrayFeature<T>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663504);
			MLArrayFeature<T>.NativeMethodInfoPtr_GetPinnableReference_Public_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663505);
			MLArrayFeature<T>.NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663506);
			MLArrayFeature<T>.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663507);
			MLArrayFeature<T>.NativeMethodInfoPtr_ComputeStrides_Private_Static_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663508);
			MLArrayFeature<T>.NativeMethodInfoPtr_GetFeatureData_Private_Static_Il2CppArrayBase_1_T_MLCloudFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663509);
			MLArrayFeature<T>.NativeMethodInfoPtr__Permute_b__31_0_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663511);
			MLArrayFeature<T>.NativeMethodInfoPtr__Permute_b__31_1_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, 100663512);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000BB9B File Offset: 0x00009D9B
		public MLArrayFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000BBA4 File Offset: 0x00009DA4
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000BBCD File Offset: 0x00009DCD
		public unsafe Il2CppArrayBase<T> array
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.NativeFieldInfoPtr_array);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.NativeFieldInfoPtr_array), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000BBF4 File Offset: 0x00009DF4
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000BC28 File Offset: 0x00009E28
		public unsafe T* buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<T*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000BC50 File Offset: 0x00009E50
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000BC84 File Offset: 0x00009E84
		public unsafe Il2CppStructArray<int> strides
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.NativeFieldInfoPtr_strides);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.NativeFieldInfoPtr_strides), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000BCAC File Offset: 0x00009EAC
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000BCD7 File Offset: 0x00009ED7
		public unsafe static Il2CppStructArray<Dtype> Dtypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MLArrayFeature<T>.NativeFieldInfoPtr_Dtypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Dtype>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MLArrayFeature<T>.NativeFieldInfoPtr_Dtypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000BCEC File Offset: 0x00009EEC
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000BD17 File Offset: 0x00009F17
		public unsafe static Dictionary<Type, List<TextureFormat>> TextureFormats
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MLArrayFeature<T>.NativeFieldInfoPtr_TextureFormats, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, List<TextureFormat>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MLArrayFeature<T>.NativeFieldInfoPtr_TextureFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeFieldInfoPtr_array;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeFieldInfoPtr_strides;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeFieldInfoPtr_Dtypes;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeFieldInfoPtr_TextureFormats;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_get_shape_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_get_elementCount_Public_get_Int32_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_T_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_T_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_T_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_byref_Int32_T_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_T_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Il2CppStructArray_1_Int32_T_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_T_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_T_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_MLArrayType_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_T_MLArrayType_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_T_MLArrayType_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MLEdgeFeature_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_Flatten_Public_MLArrayFeature_1_T_Int32_Int32_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_Permute_Public_MLArrayFeature_1_T_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_Squeeze_Public_MLArrayFeature_1_T_Int32_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_View_Public_MLArrayFeature_1_T_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_MLArrayFeature_1_U_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Texture2D_Boolean_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_U_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_GetPinnableReference_Public_byref_T_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_ComputeStrides_Private_Static_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_GetFeatureData_Private_Static_Il2CppArrayBase_1_T_MLCloudFeature_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr__Permute_b__31_0_Private_Int32_Int32_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr__Permute_b__31_1_Private_Int32_Int32_0;

		// Token: 0x0200002C RID: 44
		[ObfuscatedName("NatML.Features.MLArrayFeature`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique : global::Il2CppSystem.Object
		{
			// Token: 0x0600020A RID: 522 RVA: 0x0000BD2C File Offset: 0x00009F2C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020B RID: 523 RVA: 0x0000BD78 File Offset: 0x00009F78
			[CallerCount(0)]
			public unsafe int _Flatten_b__30_0(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__Flatten_b__30_0_Internal_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600020C RID: 524 RVA: 0x0000BDF0 File Offset: 0x00009FF0
			[CallerCount(0)]
			public unsafe bool _Squeeze_b__32_0(int s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref s;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__Squeeze_b__32_0_Internal_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600020D RID: 525 RVA: 0x0000BE54 File Offset: 0x0000A054
			[CallerCount(0)]
			public unsafe int _View_b__33_2(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__View_b__33_2_Internal_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600020E RID: 526 RVA: 0x0000BECC File Offset: 0x0000A0CC
			[CallerCount(0)]
			public unsafe int _View_b__33_0(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__View_b__33_0_Internal_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600020F RID: 527 RVA: 0x0000BF44 File Offset: 0x0000A144
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique()
			{
				Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr);
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, "<>9");
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, "<>9__30_0");
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, "<>9__32_0");
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__33_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, "<>9__33_2");
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, "<>9__33_0");
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, 100663514);
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__Flatten_b__30_0_Internal_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, 100663515);
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__Squeeze_b__32_0_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, 100663516);
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__View_b__33_2_Internal_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, 100663517);
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeMethodInfoPtr__View_b__33_0_Internal_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>.NativeClassPtr, 100663518);
			}

			// Token: 0x06000210 RID: 528 RVA: 0x00002833 File Offset: 0x00000A33
			public ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x06000211 RID: 529 RVA: 0x0000C074 File Offset: 0x0000A274
			// (set) Token: 0x06000212 RID: 530 RVA: 0x0000C09F File Offset: 0x0000A29F
			public unsafe static MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x06000213 RID: 531 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
			// (set) Token: 0x06000214 RID: 532 RVA: 0x0000C0DF File Offset: 0x0000A2DF
			public unsafe static Func<int, int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x06000215 RID: 533 RVA: 0x0000C0F4 File Offset: 0x0000A2F4
			// (set) Token: 0x06000216 RID: 534 RVA: 0x0000C11F File Offset: 0x0000A31F
			public unsafe static Predicate<int> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x06000217 RID: 535 RVA: 0x0000C134 File Offset: 0x0000A334
			// (set) Token: 0x06000218 RID: 536 RVA: 0x0000C15F File Offset: 0x0000A35F
			public unsafe static Func<int, int, int> __9__33_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__33_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__33_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x06000219 RID: 537 RVA: 0x0000C174 File Offset: 0x0000A374
			// (set) Token: 0x0600021A RID: 538 RVA: 0x0000C19F File Offset: 0x0000A39F
			public unsafe static Func<int, int, int> __9__33_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3InPrIn1Fu3Unique.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000144 RID: 324
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000145 RID: 325
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x04000146 RID: 326
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x04000147 RID: 327
			private static readonly IntPtr NativeFieldInfoPtr___9__33_2;

			// Token: 0x04000148 RID: 328
			private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

			// Token: 0x04000149 RID: 329
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400014A RID: 330
			private static readonly IntPtr NativeMethodInfoPtr__Flatten_b__30_0_Internal_Int32_Int32_Int32_0;

			// Token: 0x0400014B RID: 331
			private static readonly IntPtr NativeMethodInfoPtr__Squeeze_b__32_0_Internal_Boolean_Int32_0;

			// Token: 0x0400014C RID: 332
			private static readonly IntPtr NativeMethodInfoPtr__View_b__33_2_Internal_Int32_Int32_Int32_0;

			// Token: 0x0400014D RID: 333
			private static readonly IntPtr NativeMethodInfoPtr__View_b__33_0_Internal_Int32_Int32_Int32_0;
		}

		// Token: 0x0200002D RID: 45
		[ObfuscatedName("NatML.Features.MLArrayFeature`1/<>c__DisplayClass33_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIndyUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600021B RID: 539 RVA: 0x0000C1B4 File Offset: 0x0000A3B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIndyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600021C RID: 540 RVA: 0x0000C200 File Offset: 0x0000A400
			[CallerCount(0)]
			public unsafe bool _View_b__1(int s, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref s;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique.NativeMethodInfoPtr__View_b__1_Internal_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600021D RID: 541 RVA: 0x0000C278 File Offset: 0x0000A478
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIndyUnique()
			{
				Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLArrayFeature<T>>.NativeClassPtr, "<>c__DisplayClass33_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique>.NativeClassPtr);
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique.NativeFieldInfoPtr_dynamicAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique>.NativeClassPtr, "dynamicAxis");
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique>.NativeClassPtr, 100663519);
				MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique.NativeMethodInfoPtr__View_b__1_Internal_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique>.NativeClassPtr, 100663520);
			}

			// Token: 0x0600021E RID: 542 RVA: 0x00002833 File Offset: 0x00000A33
			public ObjectCompilerGeneratedNPrivateSealedIndyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x0600021F RID: 543 RVA: 0x0000C31C File Offset: 0x0000A51C
			// (set) Token: 0x06000220 RID: 544 RVA: 0x0000C344 File Offset: 0x0000A544
			public unsafe int dynamicAxis
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique.NativeFieldInfoPtr_dynamicAxis);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayFeature<T>.ObjectCompilerGeneratedNPrivateSealedIndyUnique.NativeFieldInfoPtr_dynamicAxis)) = value;
				}
			}

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeFieldInfoPtr_dynamicAxis;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeMethodInfoPtr__View_b__1_Internal_Boolean_Int32_Int32_0;
		}

		// Token: 0x0200002E RID: 46
		private sealed class MethodInfoStoreGeneric_CopyTo_Public_Void_MLArrayFeature_1_U_0
		{
			// Token: 0x04000151 RID: 337
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MLArrayFeature<U>.NativeMethodInfoPtr_CopyTo_Public_Void_MLArrayFeature_1_U_0, Il2CppClassPointerStore<MLArrayFeature<U>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200002F RID: 47
		private sealed class MethodInfoStoreGeneric_ToArray_Public_Il2CppArrayBase_1_U_0
		{
			// Token: 0x04000152 RID: 338
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MLArrayFeature<U>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_U_0, Il2CppClassPointerStore<MLArrayFeature<U>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}
	}
}
