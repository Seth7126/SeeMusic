using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002F4 RID: 756
	public sealed class QuoteInstruction : Instruction
	{
		// Token: 0x060018BE RID: 6334 RVA: 0x0008A81C File Offset: 0x00088A1C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577527, RefRangeEnd = 577530, XrefRangeStart = 577527, XrefRangeEnd = 577530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuoteInstruction(Expression operand, Dictionary<ParameterExpression, LocalVariable> hoistedVariables)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operand);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hoistedVariables);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.NativeMethodInfoPtr__ctor_Public_Void_Expression_Dictionary_2_ParameterExpression_LocalVariable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x0008A898 File Offset: 0x00088A98
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x0008A8E8 File Offset: 0x00088AE8
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871044, XrefRangeEnd = 871046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x0008A934 File Offset: 0x00088B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871046, XrefRangeEnd = 871060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x0008A99C File Offset: 0x00088B9C
		// Note: this type is marked as 'beforefieldinit'.
		static QuoteInstruction()
		{
			Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "QuoteInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr);
			QuoteInstruction.NativeFieldInfoPtr__operand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr, "_operand");
			QuoteInstruction.NativeFieldInfoPtr__hoistedVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr, "_hoistedVariables");
			QuoteInstruction.NativeMethodInfoPtr__ctor_Public_Void_Expression_Dictionary_2_ParameterExpression_LocalVariable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr, 100666326);
			QuoteInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr, 100666327);
			QuoteInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr, 100666328);
			QuoteInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr, 100666329);
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0004AD90 File Offset: 0x00048F90
		public QuoteInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x0008AA44 File Offset: 0x00088C44
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x0008AA78 File Offset: 0x00088C78
		public unsafe Expression _operand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.NativeFieldInfoPtr__operand);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.NativeFieldInfoPtr__operand), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x0008AAA0 File Offset: 0x00088CA0
		// (set) Token: 0x060018C7 RID: 6343 RVA: 0x0008AAD4 File Offset: 0x00088CD4
		public unsafe Dictionary<ParameterExpression, LocalVariable> _hoistedVariables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.NativeFieldInfoPtr__hoistedVariables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ParameterExpression, LocalVariable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.NativeFieldInfoPtr__hoistedVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010AF RID: 4271
		private static readonly IntPtr NativeFieldInfoPtr__operand;

		// Token: 0x040010B0 RID: 4272
		private static readonly IntPtr NativeFieldInfoPtr__hoistedVariables;

		// Token: 0x040010B1 RID: 4273
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_Dictionary_2_ParameterExpression_LocalVariable_0;

		// Token: 0x040010B2 RID: 4274
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040010B3 RID: 4275
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040010B4 RID: 4276
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

		// Token: 0x020002F5 RID: 757
		public sealed class ExpressionQuoter : ExpressionVisitor
		{
			// Token: 0x060018C8 RID: 6344 RVA: 0x0008AAFC File Offset: 0x00088CFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870961, XrefRangeEnd = 870972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpressionQuoter(Dictionary<ParameterExpression, LocalVariable> hoistedVariables, InterpretedFrame frame)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(hoistedVariables);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_ParameterExpression_LocalVariable_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018C9 RID: 6345 RVA: 0x0008AB78 File Offset: 0x00088D78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870972, XrefRangeEnd = 870987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitLambda<T>(Expression<T> node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.ExpressionQuoter.MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x060018CA RID: 6346 RVA: 0x0008ABE8 File Offset: 0x00088DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870987, XrefRangeEnd = 871009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitBlock(BlockExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x060018CB RID: 6347 RVA: 0x0008AC58 File Offset: 0x00088E58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871009, XrefRangeEnd = 871025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override CatchBlock VisitCatchBlock(CatchBlock node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CatchBlock>(intPtr3) : null;
				}
			}

			// Token: 0x060018CC RID: 6348 RVA: 0x0008ACC8 File Offset: 0x00088EC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871025, XrefRangeEnd = 871040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitParameter(ParameterExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x060018CD RID: 6349 RVA: 0x0008AD38 File Offset: 0x00088F38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871040, XrefRangeEnd = 871044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IStrongBox GetBox(ParameterExpression variable)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_GetBox_Private_IStrongBox_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStrongBox>(intPtr3) : null;
				}
			}

			// Token: 0x060018CE RID: 6350 RVA: 0x0008ADA8 File Offset: 0x00088FA8
			// Note: this type is marked as 'beforefieldinit'.
			static ExpressionQuoter()
			{
				Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuoteInstruction>.NativeClassPtr, "ExpressionQuoter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr);
				QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, "_variables");
				QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__frame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, "_frame");
				QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__shadowedVars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, "_shadowedVars");
				QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_ParameterExpression_LocalVariable_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, 100666330);
				QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, 100666331);
				QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, 100666332);
				QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, 100666333);
				QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, 100666334);
				QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_GetBox_Private_IStrongBox_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr, 100666335);
			}

			// Token: 0x060018CF RID: 6351 RVA: 0x00031D91 File Offset: 0x0002FF91
			public ExpressionQuoter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000649 RID: 1609
			// (get) Token: 0x060018D0 RID: 6352 RVA: 0x0008AE88 File Offset: 0x00089088
			// (set) Token: 0x060018D1 RID: 6353 RVA: 0x0008AEBC File Offset: 0x000890BC
			public unsafe Dictionary<ParameterExpression, LocalVariable> _variables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__variables);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ParameterExpression, LocalVariable>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__variables), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064A RID: 1610
			// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0008AEE4 File Offset: 0x000890E4
			// (set) Token: 0x060018D3 RID: 6355 RVA: 0x0008AF18 File Offset: 0x00089118
			public unsafe InterpretedFrame _frame
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__frame);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InterpretedFrame>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__frame), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064B RID: 1611
			// (get) Token: 0x060018D4 RID: 6356 RVA: 0x0008AF40 File Offset: 0x00089140
			// (set) Token: 0x060018D5 RID: 6357 RVA: 0x0008AF74 File Offset: 0x00089174
			public unsafe Stack<HashSet<ParameterExpression>> _shadowedVars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__shadowedVars);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<HashSet<ParameterExpression>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuoteInstruction.ExpressionQuoter.NativeFieldInfoPtr__shadowedVars), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040010B5 RID: 4277
			private static readonly IntPtr NativeFieldInfoPtr__variables;

			// Token: 0x040010B6 RID: 4278
			private static readonly IntPtr NativeFieldInfoPtr__frame;

			// Token: 0x040010B7 RID: 4279
			private static readonly IntPtr NativeFieldInfoPtr__shadowedVars;

			// Token: 0x040010B8 RID: 4280
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_ParameterExpression_LocalVariable_InterpretedFrame_0;

			// Token: 0x040010B9 RID: 4281
			private static readonly IntPtr NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0;

			// Token: 0x040010BA RID: 4282
			private static readonly IntPtr NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0;

			// Token: 0x040010BB RID: 4283
			private static readonly IntPtr NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0;

			// Token: 0x040010BC RID: 4284
			private static readonly IntPtr NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0;

			// Token: 0x040010BD RID: 4285
			private static readonly IntPtr NativeMethodInfoPtr_GetBox_Private_IStrongBox_ParameterExpression_0;

			// Token: 0x020002F6 RID: 758
			private sealed class MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0<T>
			{
				// Token: 0x040010BE RID: 4286
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(QuoteInstruction.ExpressionQuoter.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0, Il2CppClassPointerStore<QuoteInstruction.ExpressionQuoter>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}
		}
	}
}
