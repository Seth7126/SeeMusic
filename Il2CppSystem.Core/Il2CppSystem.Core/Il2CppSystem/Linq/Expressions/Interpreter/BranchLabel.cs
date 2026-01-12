using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000157 RID: 343
	public sealed class BranchLabel : Object
	{
		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0004E32C File Offset: 0x0004C52C
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x0004E37C File Offset: 0x0004C57C
		public unsafe int LabelIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_get_LabelIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_set_LabelIndex_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0004E3D0 File Offset: 0x0004C5D0
		public unsafe bool HasRuntimeLabel
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 861124, RefRangeEnd = 861139, XrefRangeStart = 861124, XrefRangeEnd = 861124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_get_HasRuntimeLabel_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0004E420 File Offset: 0x0004C620
		public unsafe int TargetIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_get_TargetIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0004E470 File Offset: 0x0004C670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861139, RefRangeEnd = 861140, XrefRangeStart = 861139, XrefRangeEnd = 861139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeLabel ToRuntimeLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_ToRuntimeLabel_Internal_RuntimeLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0004E4C0 File Offset: 0x0004C6C0
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 861157, RefRangeEnd = 861179, XrefRangeStart = 861140, XrefRangeEnd = 861157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Mark(InstructionList instructions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instructions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_Mark_Internal_Void_InstructionList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0004E51C File Offset: 0x0004C71C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 861189, RefRangeEnd = 861195, XrefRangeStart = 861179, XrefRangeEnd = 861189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddBranch(InstructionList instructions, int branchIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instructions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref branchIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_AddBranch_Internal_Void_InstructionList_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0004E588 File Offset: 0x0004C788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861195, XrefRangeEnd = 861197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixupBranch(InstructionList instructions, int branchIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instructions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref branchIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr_FixupBranch_Internal_Void_InstructionList_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0004E5F4 File Offset: 0x0004C7F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861198, RefRangeEnd = 861199, XrefRangeStart = 861197, XrefRangeEnd = 861198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BranchLabel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchLabel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0004E640 File Offset: 0x0004C840
		// Note: this type is marked as 'beforefieldinit'.
		static BranchLabel()
		{
			Il2CppClassPointerStore<BranchLabel>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "BranchLabel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr);
			BranchLabel.NativeFieldInfoPtr__targetIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, "_targetIndex");
			BranchLabel.NativeFieldInfoPtr__stackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, "_stackDepth");
			BranchLabel.NativeFieldInfoPtr__continuationStackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, "_continuationStackDepth");
			BranchLabel.NativeFieldInfoPtr__forwardBranchFixups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, "_forwardBranchFixups");
			BranchLabel.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, "<LabelIndex>k__BackingField");
			BranchLabel.NativeMethodInfoPtr_get_LabelIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664983);
			BranchLabel.NativeMethodInfoPtr_set_LabelIndex_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664984);
			BranchLabel.NativeMethodInfoPtr_get_HasRuntimeLabel_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664985);
			BranchLabel.NativeMethodInfoPtr_get_TargetIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664986);
			BranchLabel.NativeMethodInfoPtr_ToRuntimeLabel_Internal_RuntimeLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664987);
			BranchLabel.NativeMethodInfoPtr_Mark_Internal_Void_InstructionList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664988);
			BranchLabel.NativeMethodInfoPtr_AddBranch_Internal_Void_InstructionList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664989);
			BranchLabel.NativeMethodInfoPtr_FixupBranch_Internal_Void_InstructionList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664990);
			BranchLabel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchLabel>.NativeClassPtr, 100664991);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00002075 File Offset: 0x00000275
		public BranchLabel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x0004E788 File Offset: 0x0004C988
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x0004E7B0 File Offset: 0x0004C9B0
		public unsafe int _targetIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__targetIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__targetIndex)) = value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0004E7D4 File Offset: 0x0004C9D4
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x0004E7FC File Offset: 0x0004C9FC
		public unsafe int _stackDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__stackDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__stackDepth)) = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x0004E820 File Offset: 0x0004CA20
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x0004E848 File Offset: 0x0004CA48
		public unsafe int _continuationStackDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__continuationStackDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__continuationStackDepth)) = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0004E86C File Offset: 0x0004CA6C
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x0004E8A0 File Offset: 0x0004CAA0
		public unsafe List<int> _forwardBranchFixups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__forwardBranchFixups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr__forwardBranchFixups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x0004E8C8 File Offset: 0x0004CAC8
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x0004E8F0 File Offset: 0x0004CAF0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchLabel.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeFieldInfoPtr__targetIndex;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeFieldInfoPtr__stackDepth;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeFieldInfoPtr__continuationStackDepth;

		// Token: 0x0400094E RID: 2382
		private static readonly IntPtr NativeFieldInfoPtr__forwardBranchFixups;

		// Token: 0x0400094F RID: 2383
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeMethodInfoPtr_get_LabelIndex_Internal_get_Int32_0;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeMethodInfoPtr_set_LabelIndex_Internal_set_Void_Int32_0;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeMethodInfoPtr_get_HasRuntimeLabel_Internal_get_Boolean_0;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetIndex_Internal_get_Int32_0;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeMethodInfoPtr_ToRuntimeLabel_Internal_RuntimeLabel_0;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeMethodInfoPtr_Mark_Internal_Void_InstructionList_0;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeMethodInfoPtr_AddBranch_Internal_Void_InstructionList_Int32_0;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeMethodInfoPtr_FixupBranch_Internal_Void_InstructionList_Int32_0;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
