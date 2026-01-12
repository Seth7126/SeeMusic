using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Timeline
{
	// Token: 0x02000028 RID: 40
	public class IntervalTree<T> : Object
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00010B80 File Offset: 0x0000ED80
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x00010BD0 File Offset: 0x0000EDD0
		public unsafe bool dirty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr_get_dirty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr_set_dirty_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00010C24 File Offset: 0x0000EE24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1135501, RefRangeEnd = 1135506, XrefRangeStart = 1135495, XrefRangeEnd = 1135501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(T item)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr_Add_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00010CBC File Offset: 0x0000EEBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135510, RefRangeEnd = 1135511, XrefRangeStart = 1135506, XrefRangeEnd = 1135510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IntersectsWith(long value, List<T> results)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr_IntersectsWith_Public_Void_Int64_List_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00010D28 File Offset: 0x0000EF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135511, XrefRangeEnd = 1135516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Query(IntervalTreeNode intervalTreeNode, long value, List<T> results)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intervalTreeNode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr_Query_Private_Void_IntervalTreeNode_Int64_List_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00010DA8 File Offset: 0x0000EFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135516, XrefRangeEnd = 1135521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rebuild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr_Rebuild_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00010DEC File Offset: 0x0000EFEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135521, XrefRangeEnd = 1135537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Rebuild(int start, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr_Rebuild_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00010E64 File Offset: 0x0000F064
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135549, RefRangeEnd = 1135550, XrefRangeStart = 1135537, XrefRangeEnd = 1135549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntervalTree()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntervalTree<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00010EB0 File Offset: 0x0000F0B0
		// Note: this type is marked as 'beforefieldinit'.
		static IntervalTree()
		{
			Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "IntervalTree`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr);
			IntervalTree<T>.NativeFieldInfoPtr_m_Entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, "m_Entries");
			IntervalTree<T>.NativeFieldInfoPtr_m_Nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, "m_Nodes");
			IntervalTree<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, "<dirty>k__BackingField");
			IntervalTree<T>.NativeMethodInfoPtr_get_dirty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663716);
			IntervalTree<T>.NativeMethodInfoPtr_set_dirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663717);
			IntervalTree<T>.NativeMethodInfoPtr_Add_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663718);
			IntervalTree<T>.NativeMethodInfoPtr_IntersectsWith_Public_Void_Int64_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663719);
			IntervalTree<T>.NativeMethodInfoPtr_Query_Private_Void_IntervalTreeNode_Int64_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663720);
			IntervalTree<T>.NativeMethodInfoPtr_Rebuild_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663721);
			IntervalTree<T>.NativeMethodInfoPtr_Rebuild_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663722);
			IntervalTree<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, 100663723);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000225C File Offset: 0x0000045C
		public IntervalTree(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00010FF8 File Offset: 0x0000F1F8
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0001102C File Offset: 0x0000F22C
		public unsafe List<IntervalTree<T>.Entry> m_Entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.NativeFieldInfoPtr_m_Entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntervalTree<T>.Entry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.NativeFieldInfoPtr_m_Entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00011054 File Offset: 0x0000F254
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00011088 File Offset: 0x0000F288
		public unsafe List<IntervalTreeNode> m_Nodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.NativeFieldInfoPtr_m_Nodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntervalTreeNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.NativeFieldInfoPtr_m_Nodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x000110B0 File Offset: 0x0000F2B0
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x000110D8 File Offset: 0x0000F2D8
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeFieldInfoPtr_m_Entries;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeFieldInfoPtr_m_Nodes;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_get_dirty_Public_get_Boolean_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_set_dirty_Internal_set_Void_Boolean_0;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_T_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_IntersectsWith_Public_Void_Int64_List_1_T_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_Query_Private_Void_IntervalTreeNode_Int64_List_1_T_0;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Private_Void_0;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Private_Int32_Int32_Int32_0;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000029 RID: 41
		public sealed class Entry : ValueType
		{
			// Token: 0x060002F5 RID: 757 RVA: 0x000110FC File Offset: 0x0000F2FC
			// Note: this type is marked as 'beforefieldinit'.
			static Entry()
			{
				Il2CppClassPointerStore<IntervalTree<T>.Entry>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IntervalTree<T>>.NativeClassPtr, "Entry"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntervalTree<T>.Entry>.NativeClassPtr);
				IntervalTree<T>.Entry.NativeFieldInfoPtr_intervalStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTree<T>.Entry>.NativeClassPtr, "intervalStart");
				IntervalTree<T>.Entry.NativeFieldInfoPtr_intervalEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTree<T>.Entry>.NativeClassPtr, "intervalEnd");
				IntervalTree<T>.Entry.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntervalTree<T>.Entry>.NativeClassPtr, "item");
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x0000F007 File Offset: 0x0000D207
			public Entry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0001119E File Offset: 0x0000F39E
			public Entry()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntervalTree<T>.Entry>.NativeClassPtr))
			{
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x060002F8 RID: 760 RVA: 0x000111B0 File Offset: 0x0000F3B0
			// (set) Token: 0x060002F9 RID: 761 RVA: 0x000111D8 File Offset: 0x0000F3D8
			public unsafe long intervalStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.Entry.NativeFieldInfoPtr_intervalStart);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.Entry.NativeFieldInfoPtr_intervalStart)) = value;
				}
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x060002FA RID: 762 RVA: 0x000111FC File Offset: 0x0000F3FC
			// (set) Token: 0x060002FB RID: 763 RVA: 0x00011224 File Offset: 0x0000F424
			public unsafe long intervalEnd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.Entry.NativeFieldInfoPtr_intervalEnd);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.Entry.NativeFieldInfoPtr_intervalEnd)) = value;
				}
			}

			// Token: 0x17000108 RID: 264
			// (get) Token: 0x060002FC RID: 764 RVA: 0x00011248 File Offset: 0x0000F448
			// (set) Token: 0x060002FD RID: 765 RVA: 0x00011274 File Offset: 0x0000F474
			public unsafe T item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.Entry.NativeFieldInfoPtr_item);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntervalTree<T>.Entry.NativeFieldInfoPtr_item);
					Type typeFromHandle = typeof(T);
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

			// Token: 0x04000272 RID: 626
			private static readonly IntPtr NativeFieldInfoPtr_intervalStart;

			// Token: 0x04000273 RID: 627
			private static readonly IntPtr NativeFieldInfoPtr_intervalEnd;

			// Token: 0x04000274 RID: 628
			private static readonly IntPtr NativeFieldInfoPtr_item;
		}
	}
}
