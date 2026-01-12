using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000168 RID: 360
	public sealed class SequenceNode : InteriorNode
	{
		// Token: 0x06001C24 RID: 7204 RVA: 0x0009B7A0 File Offset: 0x000999A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523929, XrefRangeEnd = 523985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ConstructPos(BitSet firstpos, BitSet lastpos, Il2CppReferenceArray<BitSet> followpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstpos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lastpos);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(followpos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequenceNode.NativeMethodInfoPtr_ConstructPos_Public_Virtual_Void_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x0009B82C File Offset: 0x00099A2C
		public unsafe override bool IsNullable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523985, XrefRangeEnd = 523994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequenceNode.NativeMethodInfoPtr_get_IsNullable_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x0009B87C File Offset: 0x00099A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523994, XrefRangeEnd = 523995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symbols);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(positions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequenceNode.NativeMethodInfoPtr_ExpandTree_Public_Virtual_Void_InteriorNode_SymbolsDictionary_Positions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x0009B908 File Offset: 0x00099B08
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SequenceNode()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SequenceNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequenceNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x0009B954 File Offset: 0x00099B54
		// Note: this type is marked as 'beforefieldinit'.
		static SequenceNode()
		{
			Il2CppClassPointerStore<SequenceNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SequenceNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SequenceNode>.NativeClassPtr);
			SequenceNode.NativeMethodInfoPtr_ConstructPos_Public_Virtual_Void_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequenceNode>.NativeClassPtr, 100667203);
			SequenceNode.NativeMethodInfoPtr_get_IsNullable_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequenceNode>.NativeClassPtr, 100667204);
			SequenceNode.NativeMethodInfoPtr_ExpandTree_Public_Virtual_Void_InteriorNode_SymbolsDictionary_Positions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequenceNode>.NativeClassPtr, 100667205);
			SequenceNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequenceNode>.NativeClassPtr, 100667206);
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x0009B9D4 File Offset: 0x00099BD4
		public SequenceNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400169E RID: 5790
		private static readonly IntPtr NativeMethodInfoPtr_ConstructPos_Public_Virtual_Void_BitSet_BitSet_Il2CppReferenceArray_1_BitSet_0;

		// Token: 0x0400169F RID: 5791
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullable_Public_Virtual_get_Boolean_0;

		// Token: 0x040016A0 RID: 5792
		private static readonly IntPtr NativeMethodInfoPtr_ExpandTree_Public_Virtual_Void_InteriorNode_SymbolsDictionary_Positions_0;

		// Token: 0x040016A1 RID: 5793
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000169 RID: 361
		public sealed class SequenceConstructPosContext : ValueType
		{
			// Token: 0x06001C2A RID: 7210 RVA: 0x0009B9E0 File Offset: 0x00099BE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523924, XrefRangeEnd = 523929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SequenceConstructPosContext(SequenceNode node, BitSet firstpos, BitSet lastpos)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(firstpos);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lastpos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SequenceNode.SequenceConstructPosContext.NativeMethodInfoPtr__ctor_Public_Void_SequenceNode_BitSet_BitSet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C2B RID: 7211 RVA: 0x0009BA78 File Offset: 0x00099C78
			// Note: this type is marked as 'beforefieldinit'.
			static SequenceConstructPosContext()
			{
				Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SequenceNode>.NativeClassPtr, "SequenceConstructPosContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr);
				SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_this_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr, "this_");
				SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_firstpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr, "firstpos");
				SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_lastpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr, "lastpos");
				SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_lastposLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr, "lastposLeft");
				SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_firstposRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr, "firstposRight");
				SequenceNode.SequenceConstructPosContext.NativeMethodInfoPtr__ctor_Public_Void_SequenceNode_BitSet_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr, 100667207);
			}

			// Token: 0x06001C2C RID: 7212 RVA: 0x0000A113 File Offset: 0x00008313
			public SequenceConstructPosContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001C2D RID: 7213 RVA: 0x0009BB1B File Offset: 0x00099D1B
			public SequenceConstructPosContext()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SequenceNode.SequenceConstructPosContext>.NativeClassPtr))
			{
			}

			// Token: 0x1700091C RID: 2332
			// (get) Token: 0x06001C2E RID: 7214 RVA: 0x0009BB30 File Offset: 0x00099D30
			// (set) Token: 0x06001C2F RID: 7215 RVA: 0x0009BB64 File Offset: 0x00099D64
			public unsafe SequenceNode this_
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_this_);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SequenceNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_this_), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091D RID: 2333
			// (get) Token: 0x06001C30 RID: 7216 RVA: 0x0009BB8C File Offset: 0x00099D8C
			// (set) Token: 0x06001C31 RID: 7217 RVA: 0x0009BBC0 File Offset: 0x00099DC0
			public unsafe BitSet firstpos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_firstpos);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_firstpos), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091E RID: 2334
			// (get) Token: 0x06001C32 RID: 7218 RVA: 0x0009BBE8 File Offset: 0x00099DE8
			// (set) Token: 0x06001C33 RID: 7219 RVA: 0x0009BC1C File Offset: 0x00099E1C
			public unsafe BitSet lastpos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_lastpos);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_lastpos), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091F RID: 2335
			// (get) Token: 0x06001C34 RID: 7220 RVA: 0x0009BC44 File Offset: 0x00099E44
			// (set) Token: 0x06001C35 RID: 7221 RVA: 0x0009BC78 File Offset: 0x00099E78
			public unsafe BitSet lastposLeft
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_lastposLeft);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_lastposLeft), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000920 RID: 2336
			// (get) Token: 0x06001C36 RID: 7222 RVA: 0x0009BCA0 File Offset: 0x00099EA0
			// (set) Token: 0x06001C37 RID: 7223 RVA: 0x0009BCD4 File Offset: 0x00099ED4
			public unsafe BitSet firstposRight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_firstposRight);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SequenceNode.SequenceConstructPosContext.NativeFieldInfoPtr_firstposRight), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040016A2 RID: 5794
			private static readonly IntPtr NativeFieldInfoPtr_this_;

			// Token: 0x040016A3 RID: 5795
			private static readonly IntPtr NativeFieldInfoPtr_firstpos;

			// Token: 0x040016A4 RID: 5796
			private static readonly IntPtr NativeFieldInfoPtr_lastpos;

			// Token: 0x040016A5 RID: 5797
			private static readonly IntPtr NativeFieldInfoPtr_lastposLeft;

			// Token: 0x040016A6 RID: 5798
			private static readonly IntPtr NativeFieldInfoPtr_firstposRight;

			// Token: 0x040016A7 RID: 5799
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SequenceNode_BitSet_BitSet_0;
		}
	}
}
