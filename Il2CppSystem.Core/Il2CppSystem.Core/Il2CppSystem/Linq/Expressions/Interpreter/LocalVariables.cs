using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200026A RID: 618
	public sealed class LocalVariables : Object
	{
		// Token: 0x06001513 RID: 5395 RVA: 0x0007BA08 File Offset: 0x00079C08
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 869254, RefRangeEnd = 869268, XrefRangeStart = 869218, XrefRangeEnd = 869254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDefinition DefineLocal(ParameterExpression variable, int start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr_DefineLocal_Public_LocalDefinition_ParameterExpression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new LocalDefinition(intPtr);
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0007BA80 File Offset: 0x00079C80
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 869275, RefRangeEnd = 869289, XrefRangeStart = 869268, XrefRangeEnd = 869275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UndefineLocal(LocalDefinition definition, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(definition));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr_UndefineLocal_Public_Void_LocalDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0007BAF4 File Offset: 0x00079CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869289, XrefRangeEnd = 869303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Box(ParameterExpression variable, InstructionList instructions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instructions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr_Box_Internal_Void_ParameterExpression_InstructionList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x0007BB68 File Offset: 0x00079D68
		public unsafe int LocalCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr_get_LocalCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x0007BBB8 File Offset: 0x00079DB8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 869310, RefRangeEnd = 869316, XrefRangeStart = 869303, XrefRangeEnd = 869310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetLocalOrClosure(ParameterExpression var, out LocalVariable local)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(var);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr_TryGetLocalOrClosure_Public_Boolean_ParameterExpression_byref_LocalVariable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			local = ((intPtr4 == 0) ? null : new LocalVariable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x0007BC50 File Offset: 0x00079E50
		public unsafe Dictionary<ParameterExpression, LocalVariable> ClosureVariables
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr_get_ClosureVariables_Internal_get_Dictionary_2_ParameterExpression_LocalVariable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<ParameterExpression, LocalVariable>>(intPtr3) : null;
			}
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0007BCA8 File Offset: 0x00079EA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 869333, RefRangeEnd = 869334, XrefRangeStart = 869316, XrefRangeEnd = 869333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalVariable AddClosureVariable(ParameterExpression variable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr_AddClosureVariable_Internal_LocalVariable_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalVariable>(intPtr3) : null;
			}
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0007BD18 File Offset: 0x00079F18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 869343, RefRangeEnd = 869344, XrefRangeStart = 869334, XrefRangeEnd = 869343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalVariables()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0007BD64 File Offset: 0x00079F64
		// Note: this type is marked as 'beforefieldinit'.
		static LocalVariables()
		{
			Il2CppClassPointerStore<LocalVariables>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LocalVariables");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr);
			LocalVariables.NativeFieldInfoPtr__variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, "_variables");
			LocalVariables.NativeFieldInfoPtr__closureVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, "_closureVariables");
			LocalVariables.NativeFieldInfoPtr__localCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, "_localCount");
			LocalVariables.NativeFieldInfoPtr__maxLocalCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, "_maxLocalCount");
			LocalVariables.NativeMethodInfoPtr_DefineLocal_Public_LocalDefinition_ParameterExpression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665947);
			LocalVariables.NativeMethodInfoPtr_UndefineLocal_Public_Void_LocalDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665948);
			LocalVariables.NativeMethodInfoPtr_Box_Internal_Void_ParameterExpression_InstructionList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665949);
			LocalVariables.NativeMethodInfoPtr_get_LocalCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665950);
			LocalVariables.NativeMethodInfoPtr_TryGetLocalOrClosure_Public_Boolean_ParameterExpression_byref_LocalVariable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665951);
			LocalVariables.NativeMethodInfoPtr_get_ClosureVariables_Internal_get_Dictionary_2_ParameterExpression_LocalVariable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665952);
			LocalVariables.NativeMethodInfoPtr_AddClosureVariable_Internal_LocalVariable_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665953);
			LocalVariables.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, 100665954);
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00002075 File Offset: 0x00000275
		public LocalVariables(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x0007BE84 File Offset: 0x0007A084
		// (set) Token: 0x0600151E RID: 5406 RVA: 0x0007BEB8 File Offset: 0x0007A0B8
		public unsafe HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope> _variables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__variables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__variables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x0007BEE0 File Offset: 0x0007A0E0
		// (set) Token: 0x06001520 RID: 5408 RVA: 0x0007BF14 File Offset: 0x0007A114
		public unsafe Dictionary<ParameterExpression, LocalVariable> _closureVariables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__closureVariables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ParameterExpression, LocalVariable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__closureVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0007BF3C File Offset: 0x0007A13C
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x0007BF64 File Offset: 0x0007A164
		public unsafe int _localCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__localCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__localCount)) = value;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x0007BF88 File Offset: 0x0007A188
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x0007BFB0 File Offset: 0x0007A1B0
		public unsafe int _maxLocalCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__maxLocalCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.NativeFieldInfoPtr__maxLocalCount)) = value;
			}
		}

		// Token: 0x04000EA8 RID: 3752
		private static readonly IntPtr NativeFieldInfoPtr__variables;

		// Token: 0x04000EA9 RID: 3753
		private static readonly IntPtr NativeFieldInfoPtr__closureVariables;

		// Token: 0x04000EAA RID: 3754
		private static readonly IntPtr NativeFieldInfoPtr__localCount;

		// Token: 0x04000EAB RID: 3755
		private static readonly IntPtr NativeFieldInfoPtr__maxLocalCount;

		// Token: 0x04000EAC RID: 3756
		private static readonly IntPtr NativeMethodInfoPtr_DefineLocal_Public_LocalDefinition_ParameterExpression_Int32_0;

		// Token: 0x04000EAD RID: 3757
		private static readonly IntPtr NativeMethodInfoPtr_UndefineLocal_Public_Void_LocalDefinition_Int32_0;

		// Token: 0x04000EAE RID: 3758
		private static readonly IntPtr NativeMethodInfoPtr_Box_Internal_Void_ParameterExpression_InstructionList_0;

		// Token: 0x04000EAF RID: 3759
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalCount_Public_get_Int32_0;

		// Token: 0x04000EB0 RID: 3760
		private static readonly IntPtr NativeMethodInfoPtr_TryGetLocalOrClosure_Public_Boolean_ParameterExpression_byref_LocalVariable_0;

		// Token: 0x04000EB1 RID: 3761
		private static readonly IntPtr NativeMethodInfoPtr_get_ClosureVariables_Internal_get_Dictionary_2_ParameterExpression_LocalVariable_0;

		// Token: 0x04000EB2 RID: 3762
		private static readonly IntPtr NativeMethodInfoPtr_AddClosureVariable_Internal_LocalVariable_ParameterExpression_0;

		// Token: 0x04000EB3 RID: 3763
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200026B RID: 619
		public sealed class VariableScope : Object
		{
			// Token: 0x06001525 RID: 5413 RVA: 0x0007BFD4 File Offset: 0x0007A1D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869211, XrefRangeEnd = 869218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VariableScope(LocalVariable variable, int start, LocalVariables.VariableScope parent)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariables.VariableScope.NativeMethodInfoPtr__ctor_Public_Void_LocalVariable_Int32_VariableScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001526 RID: 5414 RVA: 0x0007C064 File Offset: 0x0007A264
			// Note: this type is marked as 'beforefieldinit'.
			static VariableScope()
			{
				Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LocalVariables>.NativeClassPtr, "VariableScope");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr);
				LocalVariables.VariableScope.NativeFieldInfoPtr_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr, "Start");
				LocalVariables.VariableScope.NativeFieldInfoPtr_Stop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr, "Stop");
				LocalVariables.VariableScope.NativeFieldInfoPtr_Variable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr, "Variable");
				LocalVariables.VariableScope.NativeFieldInfoPtr_Parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr, "Parent");
				LocalVariables.VariableScope.NativeFieldInfoPtr_ChildScopes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr, "ChildScopes");
				LocalVariables.VariableScope.NativeMethodInfoPtr__ctor_Public_Void_LocalVariable_Int32_VariableScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariables.VariableScope>.NativeClassPtr, 100665955);
			}

			// Token: 0x06001527 RID: 5415 RVA: 0x00002075 File Offset: 0x00000275
			public VariableScope(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700056F RID: 1391
			// (get) Token: 0x06001528 RID: 5416 RVA: 0x0007C108 File Offset: 0x0007A308
			// (set) Token: 0x06001529 RID: 5417 RVA: 0x0007C130 File Offset: 0x0007A330
			public unsafe int Start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Start)) = value;
				}
			}

			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x0600152A RID: 5418 RVA: 0x0007C154 File Offset: 0x0007A354
			// (set) Token: 0x0600152B RID: 5419 RVA: 0x0007C17C File Offset: 0x0007A37C
			public unsafe int Stop
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Stop);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Stop)) = value;
				}
			}

			// Token: 0x17000571 RID: 1393
			// (get) Token: 0x0600152C RID: 5420 RVA: 0x0007C1A0 File Offset: 0x0007A3A0
			// (set) Token: 0x0600152D RID: 5421 RVA: 0x0007C1D4 File Offset: 0x0007A3D4
			public unsafe LocalVariable Variable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Variable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalVariable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Variable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000572 RID: 1394
			// (get) Token: 0x0600152E RID: 5422 RVA: 0x0007C1FC File Offset: 0x0007A3FC
			// (set) Token: 0x0600152F RID: 5423 RVA: 0x0007C230 File Offset: 0x0007A430
			public unsafe LocalVariables.VariableScope Parent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Parent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalVariables.VariableScope>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_Parent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000573 RID: 1395
			// (get) Token: 0x06001530 RID: 5424 RVA: 0x0007C258 File Offset: 0x0007A458
			// (set) Token: 0x06001531 RID: 5425 RVA: 0x0007C28C File Offset: 0x0007A48C
			public unsafe List<LocalVariables.VariableScope> ChildScopes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_ChildScopes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LocalVariables.VariableScope>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariables.VariableScope.NativeFieldInfoPtr_ChildScopes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000EB4 RID: 3764
			private static readonly IntPtr NativeFieldInfoPtr_Start;

			// Token: 0x04000EB5 RID: 3765
			private static readonly IntPtr NativeFieldInfoPtr_Stop;

			// Token: 0x04000EB6 RID: 3766
			private static readonly IntPtr NativeFieldInfoPtr_Variable;

			// Token: 0x04000EB7 RID: 3767
			private static readonly IntPtr NativeFieldInfoPtr_Parent;

			// Token: 0x04000EB8 RID: 3768
			private static readonly IntPtr NativeFieldInfoPtr_ChildScopes;

			// Token: 0x04000EB9 RID: 3769
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LocalVariable_Int32_VariableScope_0;
		}
	}
}
