using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq
{
	// Token: 0x0200008B RID: 139
	public class Set<TElement> : Object
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x0001BE84 File Offset: 0x0001A084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850577, XrefRangeEnd = 850586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Set(IEqualityComparer<TElement> comparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Set<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001BEE8 File Offset: 0x0001A0E8
		[CallerCount(0)]
		public unsafe bool Add(TElement value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TElement).IsValueType)
				{
					TElement telement = value;
					intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Set<TElement>.NativeMethodInfoPtr_Add_Public_Boolean_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001BF90 File Offset: 0x0001A190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850586, XrefRangeEnd = 850589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Find(TElement value, bool add)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TElement).IsValueType)
				{
					TElement telement = value;
					intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref add;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Set<TElement>.NativeMethodInfoPtr_Find_Private_Boolean_TElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001C048 File Offset: 0x0001A248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850589, XrefRangeEnd = 850603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Resize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Set<TElement>.NativeMethodInfoPtr_Resize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001C08C File Offset: 0x0001A28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850603, XrefRangeEnd = 850605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalGetHashCode(TElement value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TElement).IsValueType)
				{
					TElement telement = value;
					intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Set<TElement>.NativeMethodInfoPtr_InternalGetHashCode_Internal_Int32_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001C134 File Offset: 0x0001A334
		// Note: this type is marked as 'beforefieldinit'.
		static Set()
		{
			Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq", "Set`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr);
			Set<TElement>.NativeFieldInfoPtr_buckets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, "buckets");
			Set<TElement>.NativeFieldInfoPtr_slots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, "slots");
			Set<TElement>.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, "count");
			Set<TElement>.NativeFieldInfoPtr_freeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, "freeList");
			Set<TElement>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, "comparer");
			Set<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, 100663702);
			Set<TElement>.NativeMethodInfoPtr_Add_Public_Boolean_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, 100663703);
			Set<TElement>.NativeMethodInfoPtr_Find_Private_Boolean_TElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, 100663704);
			Set<TElement>.NativeMethodInfoPtr_Resize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, 100663705);
			Set<TElement>.NativeMethodInfoPtr_InternalGetHashCode_Internal_Int32_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, 100663706);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00002075 File Offset: 0x00000275
		public Set(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0001C268 File Offset: 0x0001A468
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0001C29C File Offset: 0x0001A49C
		public unsafe Il2CppStructArray<int> buckets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_buckets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_buckets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0001C2C4 File Offset: 0x0001A4C4
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x0001C2F8 File Offset: 0x0001A4F8
		public unsafe Il2CppReferenceArray<Set<TElement>.Slot> slots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_slots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Set<TElement>.Slot>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_slots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0001C320 File Offset: 0x0001A520
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0001C348 File Offset: 0x0001A548
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0001C36C File Offset: 0x0001A56C
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0001C394 File Offset: 0x0001A594
		public unsafe int freeList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_freeList);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_freeList)) = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0001C3B8 File Offset: 0x0001A5B8
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0001C3EC File Offset: 0x0001A5EC
		public unsafe IEqualityComparer<TElement> comparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_comparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeFieldInfoPtr_buckets;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeFieldInfoPtr_slots;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeFieldInfoPtr_freeList;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeFieldInfoPtr_comparer;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEqualityComparer_1_TElement_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Boolean_TElement_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_Find_Private_Boolean_TElement_Boolean_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_Resize_Private_Void_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetHashCode_Internal_Int32_TElement_0;

		// Token: 0x0200008C RID: 140
		public sealed class Slot : ValueType
		{
			// Token: 0x0600040D RID: 1037 RVA: 0x0001C414 File Offset: 0x0001A614
			// Note: this type is marked as 'beforefieldinit'.
			static Slot()
			{
				Il2CppClassPointerStore<Set<TElement>.Slot>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Set<TElement>>.NativeClassPtr, "Slot"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Set<TElement>.Slot>.NativeClassPtr);
				Set<TElement>.Slot.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>.Slot>.NativeClassPtr, "hashCode");
				Set<TElement>.Slot.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>.Slot>.NativeClassPtr, "value");
				Set<TElement>.Slot.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Set<TElement>.Slot>.NativeClassPtr, "next");
			}

			// Token: 0x0600040E RID: 1038 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
			public Slot(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600040F RID: 1039 RVA: 0x0001C4BF File Offset: 0x0001A6BF
			public Slot()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Set<TElement>.Slot>.NativeClassPtr))
			{
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x06000410 RID: 1040 RVA: 0x0001C4D4 File Offset: 0x0001A6D4
			// (set) Token: 0x06000411 RID: 1041 RVA: 0x0001C4FC File Offset: 0x0001A6FC
			public unsafe int hashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.Slot.NativeFieldInfoPtr_hashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.Slot.NativeFieldInfoPtr_hashCode)) = value;
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x06000412 RID: 1042 RVA: 0x0001C520 File Offset: 0x0001A720
			// (set) Token: 0x06000413 RID: 1043 RVA: 0x0001C54C File Offset: 0x0001A74C
			public unsafe TElement value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.Slot.NativeFieldInfoPtr_value);
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.Slot.NativeFieldInfoPtr_value);
					Type typeFromHandle = typeof(TElement);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x06000414 RID: 1044 RVA: 0x0001C608 File Offset: 0x0001A808
			// (set) Token: 0x06000415 RID: 1045 RVA: 0x0001C630 File Offset: 0x0001A830
			public unsafe int next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.Slot.NativeFieldInfoPtr_next);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Set<TElement>.Slot.NativeFieldInfoPtr_next)) = value;
				}
			}

			// Token: 0x040002C1 RID: 705
			private static readonly IntPtr NativeFieldInfoPtr_hashCode;

			// Token: 0x040002C2 RID: 706
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040002C3 RID: 707
			private static readonly IntPtr NativeFieldInfoPtr_next;
		}
	}
}
