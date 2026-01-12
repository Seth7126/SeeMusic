using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x02000188 RID: 392
	public class Dict<TValue> : Object where TValue : class
	{
		// Token: 0x06001800 RID: 6144 RVA: 0x000684F0 File Offset: 0x000666F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740242, RefRangeEnd = 740244, XrefRangeStart = 740234, XrefRangeEnd = 740242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dict(Dict<TValue>.LessOrEqual leq)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(leq);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.NativeMethodInfoPtr__ctor_Public_Void_LessOrEqual_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x00068554 File Offset: 0x00066754
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740244, RefRangeEnd = 740245, XrefRangeStart = 740244, XrefRangeEnd = 740244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dict<TValue>.Node Insert(TValue key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue = key;
					intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.NativeMethodInfoPtr_Insert_Public_Node_TValue_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr4) : null;
			}
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x00068600 File Offset: 0x00066800
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740252, RefRangeEnd = 740254, XrefRangeStart = 740245, XrefRangeEnd = 740252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dict<TValue>.Node InsertBefore(Dict<TValue>.Node node, TValue key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TValue).IsValueType)
			{
				TValue tvalue = key;
				intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref key;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.NativeMethodInfoPtr_InsertBefore_Public_Node_TValue_Node_TValue_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr4) : null;
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x000686C4 File Offset: 0x000668C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740254, RefRangeEnd = 740256, XrefRangeStart = 740254, XrefRangeEnd = 740254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dict<TValue>.Node Find(TValue key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue = key;
					intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.NativeMethodInfoPtr_Find_Public_Node_TValue_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr4) : null;
			}
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x00068770 File Offset: 0x00066970
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 503573, RefRangeEnd = 503575, XrefRangeStart = 503573, XrefRangeEnd = 503575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dict<TValue>.Node Min()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.NativeMethodInfoPtr_Min_Public_Node_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr3) : null;
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x000687C8 File Offset: 0x000669C8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 740259, RefRangeEnd = 740266, XrefRangeStart = 740256, XrefRangeEnd = 740259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(Dict<TValue>.Node node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.NativeMethodInfoPtr_Remove_Public_Void_Node_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x00068824 File Offset: 0x00066A24
		// Note: this type is marked as 'beforefieldinit'.
		static Dict()
		{
			Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "Dict`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr);
			Dict<TValue>.NativeFieldInfoPtr__leq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, "_leq");
			Dict<TValue>.NativeFieldInfoPtr__head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, "_head");
			Dict<TValue>.NativeMethodInfoPtr__ctor_Public_Void_LessOrEqual_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, 100665394);
			Dict<TValue>.NativeMethodInfoPtr_Insert_Public_Node_TValue_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, 100665395);
			Dict<TValue>.NativeMethodInfoPtr_InsertBefore_Public_Node_TValue_Node_TValue_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, 100665396);
			Dict<TValue>.NativeMethodInfoPtr_Find_Public_Node_TValue_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, 100665397);
			Dict<TValue>.NativeMethodInfoPtr_Min_Public_Node_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, 100665398);
			Dict<TValue>.NativeMethodInfoPtr_Remove_Public_Void_Node_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, 100665399);
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Dict(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x00068930 File Offset: 0x00066B30
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x00068964 File Offset: 0x00066B64
		public unsafe Dict<TValue>.LessOrEqual _leq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.NativeFieldInfoPtr__leq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.LessOrEqual>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.NativeFieldInfoPtr__leq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0006898C File Offset: 0x00066B8C
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x000689C0 File Offset: 0x00066BC0
		public unsafe Dict<TValue>.Node _head
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.NativeFieldInfoPtr__head);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.NativeFieldInfoPtr__head), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400111A RID: 4378
		private static readonly IntPtr NativeFieldInfoPtr__leq;

		// Token: 0x0400111B RID: 4379
		private static readonly IntPtr NativeFieldInfoPtr__head;

		// Token: 0x0400111C RID: 4380
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LessOrEqual_TValue_0;

		// Token: 0x0400111D RID: 4381
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Node_TValue_TValue_0;

		// Token: 0x0400111E RID: 4382
		private static readonly IntPtr NativeMethodInfoPtr_InsertBefore_Public_Node_TValue_Node_TValue_TValue_0;

		// Token: 0x0400111F RID: 4383
		private static readonly IntPtr NativeMethodInfoPtr_Find_Public_Node_TValue_TValue_0;

		// Token: 0x04001120 RID: 4384
		private static readonly IntPtr NativeMethodInfoPtr_Min_Public_Node_TValue_0;

		// Token: 0x04001121 RID: 4385
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_Node_TValue_0;

		// Token: 0x02000189 RID: 393
		public class Node : Object
		{
			// Token: 0x170008A8 RID: 2216
			// (get) Token: 0x0600180C RID: 6156 RVA: 0x000689E8 File Offset: 0x00066BE8
			public unsafe TValue Key
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.Node.NativeMethodInfoPtr_get_Key_Public_get_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
				}
			}

			// Token: 0x170008A9 RID: 2217
			// (get) Token: 0x0600180D RID: 6157 RVA: 0x00068A38 File Offset: 0x00066C38
			public unsafe Dict<TValue>.Node Prev
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.Node.NativeMethodInfoPtr_get_Prev_Public_get_Node_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr3) : null;
				}
			}

			// Token: 0x170008AA RID: 2218
			// (get) Token: 0x0600180E RID: 6158 RVA: 0x00068A90 File Offset: 0x00066C90
			public unsafe Dict<TValue>.Node Next
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.Node.NativeMethodInfoPtr_get_Next_Public_get_Node_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr3) : null;
				}
			}

			// Token: 0x0600180F RID: 6159 RVA: 0x00068AE8 File Offset: 0x00066CE8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Node()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.Node.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001810 RID: 6160 RVA: 0x00068B34 File Offset: 0x00066D34
			// Note: this type is marked as 'beforefieldinit'.
			static Node()
			{
				Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, "Node"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr);
				Dict<TValue>.Node.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr, "_key");
				Dict<TValue>.Node.NativeFieldInfoPtr__prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr, "_prev");
				Dict<TValue>.Node.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr, "_next");
				Dict<TValue>.Node.NativeMethodInfoPtr_get_Key_Public_get_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr, 100665400);
				Dict<TValue>.Node.NativeMethodInfoPtr_get_Prev_Public_get_Node_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr, 100665401);
				Dict<TValue>.Node.NativeMethodInfoPtr_get_Next_Public_get_Node_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr, 100665402);
				Dict<TValue>.Node.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.Node>.NativeClassPtr, 100665403);
			}

			// Token: 0x06001811 RID: 6161 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Node(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008A5 RID: 2213
			// (get) Token: 0x06001812 RID: 6162 RVA: 0x00068C28 File Offset: 0x00066E28
			// (set) Token: 0x06001813 RID: 6163 RVA: 0x00068C54 File Offset: 0x00066E54
			public unsafe TValue _key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.Node.NativeFieldInfoPtr__key);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.Node.NativeFieldInfoPtr__key);
					Type typeFromHandle = typeof(TValue);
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

			// Token: 0x170008A6 RID: 2214
			// (get) Token: 0x06001814 RID: 6164 RVA: 0x00068D10 File Offset: 0x00066F10
			// (set) Token: 0x06001815 RID: 6165 RVA: 0x00068D44 File Offset: 0x00066F44
			public unsafe Dict<TValue>.Node _prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.Node.NativeFieldInfoPtr__prev);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.Node.NativeFieldInfoPtr__prev), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008A7 RID: 2215
			// (get) Token: 0x06001816 RID: 6166 RVA: 0x00068D6C File Offset: 0x00066F6C
			// (set) Token: 0x06001817 RID: 6167 RVA: 0x00068DA0 File Offset: 0x00066FA0
			public unsafe Dict<TValue>.Node _next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.Node.NativeFieldInfoPtr__next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dict<TValue>.Node>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Dict<TValue>.Node.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001122 RID: 4386
			private static readonly IntPtr NativeFieldInfoPtr__key;

			// Token: 0x04001123 RID: 4387
			private static readonly IntPtr NativeFieldInfoPtr__prev;

			// Token: 0x04001124 RID: 4388
			private static readonly IntPtr NativeFieldInfoPtr__next;

			// Token: 0x04001125 RID: 4389
			private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_get_TValue_0;

			// Token: 0x04001126 RID: 4390
			private static readonly IntPtr NativeMethodInfoPtr_get_Prev_Public_get_Node_TValue_0;

			// Token: 0x04001127 RID: 4391
			private static readonly IntPtr NativeMethodInfoPtr_get_Next_Public_get_Node_TValue_0;

			// Token: 0x04001128 RID: 4392
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018A RID: 394
		public sealed class LessOrEqual : MulticastDelegate
		{
			// Token: 0x06001818 RID: 6168 RVA: 0x00068DC8 File Offset: 0x00066FC8
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 740218, RefRangeEnd = 740234, XrefRangeStart = 740206, XrefRangeEnd = 740218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessOrEqual(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Dict<TValue>.LessOrEqual>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.LessOrEqual.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001819 RID: 6169 RVA: 0x00068E40 File Offset: 0x00067040
			[CallerCount(0)]
			public unsafe bool Invoke(TValue lhs, TValue rhs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValue).IsValueType)
					{
						TValue tvalue = lhs;
						intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref lhs;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue2 = rhs;
					intPtr2 = ((tvalue2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref rhs;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.LessOrEqual.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_TValue_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x0600181A RID: 6170 RVA: 0x00068F3C File Offset: 0x0006713C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(TValue lhs, TValue rhs, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValue).IsValueType)
					{
						TValue tvalue = lhs;
						intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref lhs;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue2 = rhs;
					intPtr2 = ((tvalue2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref rhs;
				}
				ptr3 = intPtr2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.LessOrEqual.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TValue_TValue_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				IntPtr intPtr5 = intPtr3;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr5) : null;
			}

			// Token: 0x0600181B RID: 6171 RVA: 0x00069070 File Offset: 0x00067270
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dict<TValue>.LessOrEqual.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600181C RID: 6172 RVA: 0x000690D8 File Offset: 0x000672D8
			// Note: this type is marked as 'beforefieldinit'.
			static LessOrEqual()
			{
				Il2CppClassPointerStore<Dict<TValue>.LessOrEqual>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Dict<TValue>>.NativeClassPtr, "LessOrEqual"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
				Dict<TValue>.LessOrEqual.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.LessOrEqual>.NativeClassPtr, 100665404);
				Dict<TValue>.LessOrEqual.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_TValue_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.LessOrEqual>.NativeClassPtr, 100665405);
				Dict<TValue>.LessOrEqual.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TValue_TValue_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.LessOrEqual>.NativeClassPtr, 100665406);
				Dict<TValue>.LessOrEqual.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dict<TValue>.LessOrEqual>.NativeClassPtr, 100665407);
			}

			// Token: 0x0600181D RID: 6173 RVA: 0x0002EF9D File Offset: 0x0002D19D
			public LessOrEqual(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600181E RID: 6174 RVA: 0x00069184 File Offset: 0x00067384
			public static implicit operator Dict<TValue>.LessOrEqual(Func<TValue, TValue, bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<Dict<TValue>.LessOrEqual>(A_0);
			}

			// Token: 0x0600181F RID: 6175 RVA: 0x0006918C File Offset: 0x0006738C
			public static Dict<TValue>.LessOrEqual operator +(Dict<TValue>.LessOrEqual A_0, Dict<TValue>.LessOrEqual A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Dict<TValue>.LessOrEqual>();
			}

			// Token: 0x06001820 RID: 6176 RVA: 0x0006919A File Offset: 0x0006739A
			public static Dict<TValue>.LessOrEqual operator -(Dict<TValue>.LessOrEqual A_0, Dict<TValue>.LessOrEqual A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Dict<TValue>.LessOrEqual>();
				}
				return delegate2;
			}

			// Token: 0x04001129 RID: 4393
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400112A RID: 4394
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_TValue_TValue_0;

			// Token: 0x0400112B RID: 4395
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TValue_TValue_AsyncCallback_Object_0;

			// Token: 0x0400112C RID: 4396
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_IAsyncResult_0;
		}
	}
}
