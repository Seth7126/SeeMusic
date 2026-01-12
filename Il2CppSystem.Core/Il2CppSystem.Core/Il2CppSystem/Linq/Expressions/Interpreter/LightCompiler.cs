using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000204 RID: 516
	public sealed class LightCompiler : Object
	{
		// Token: 0x060012F3 RID: 4851 RVA: 0x00068F00 File Offset: 0x00067100
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 865345, RefRangeEnd = 865350, XrefRangeStart = 865294, XrefRangeEnd = 865345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LightCompiler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00068F4C File Offset: 0x0006714C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865350, XrefRangeEnd = 865352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LightCompiler(LightCompiler parent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr__ctor_Private_Void_LightCompiler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x00068FB0 File Offset: 0x000671B0
		public unsafe InstructionList Instructions
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_get_Instructions_Public_get_InstructionList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InstructionList>(intPtr3) : null;
			}
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00069008 File Offset: 0x00067208
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 865389, RefRangeEnd = 865393, XrefRangeStart = 865352, XrefRangeEnd = 865389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LightDelegateCreator CompileTop(LambdaExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileTop_Public_LightDelegateCreator_LambdaExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LightDelegateCreator>(intPtr3) : null;
			}
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00069078 File Offset: 0x00067278
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865437, RefRangeEnd = 865438, XrefRangeStart = 865393, XrefRangeEnd = 865437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Interpreter MakeInterpreter(string lambdaName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lambdaName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_MakeInterpreter_Private_Interpreter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Interpreter>(intPtr3) : null;
			}
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000690E8 File Offset: 0x000672E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865438, XrefRangeEnd = 865443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileConstantExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileConstantExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00069144 File Offset: 0x00067344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865443, XrefRangeEnd = 865457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileDefaultExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileDefaultExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000691A0 File Offset: 0x000673A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865457, XrefRangeEnd = 865471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileDefaultExpression(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileDefaultExpression_Private_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x000691FC File Offset: 0x000673FC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 865474, RefRangeEnd = 865483, XrefRangeStart = 865471, XrefRangeEnd = 865474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalVariable EnsureAvailableForClosure(ParameterExpression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_EnsureAvailableForClosure_Private_LocalVariable_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalVariable>(intPtr3) : null;
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0006926C File Offset: 0x0006746C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865485, RefRangeEnd = 865486, XrefRangeStart = 865483, XrefRangeEnd = 865485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalVariable ResolveLocal(ParameterExpression variable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_ResolveLocal_Private_LocalVariable_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalVariable>(intPtr3) : null;
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x000692DC File Offset: 0x000674DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865494, RefRangeEnd = 865495, XrefRangeStart = 865486, XrefRangeEnd = 865494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileGetVariable(ParameterExpression variable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileGetVariable_Private_Void_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00069338 File Offset: 0x00067538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865495, XrefRangeEnd = 865502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCopyValueType(Type valueType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(valueType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_EmitCopyValueType_Private_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00069394 File Offset: 0x00067594
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 865516, RefRangeEnd = 865519, XrefRangeStart = 865502, XrefRangeEnd = 865516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadLocalNoValueTypeCopy(ParameterExpression variable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_LoadLocalNoValueTypeCopy_Private_Void_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x000693F0 File Offset: 0x000675F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865519, XrefRangeEnd = 865521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MaybeMutableValueType(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_MaybeMutableValueType_Private_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00069458 File Offset: 0x00067658
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 865529, RefRangeEnd = 865531, XrefRangeStart = 865521, XrefRangeEnd = 865529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileGetBoxedVariable(ParameterExpression variable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileGetBoxedVariable_Private_Void_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x000694B4 File Offset: 0x000676B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 865557, RefRangeEnd = 865560, XrefRangeStart = 865531, XrefRangeEnd = 865557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileSetVariable(ParameterExpression variable, bool isVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileSetVariable_Private_Void_ParameterExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00069520 File Offset: 0x00067720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865570, RefRangeEnd = 865571, XrefRangeStart = 865560, XrefRangeEnd = 865570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileParameterExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileParameterExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x0006957C File Offset: 0x0006777C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865588, RefRangeEnd = 865589, XrefRangeStart = 865571, XrefRangeEnd = 865588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileBlockExpression(Expression expr, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileBlockExpression_Private_Void_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x000695E8 File Offset: 0x000677E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865653, RefRangeEnd = 865654, XrefRangeStart = 865589, XrefRangeEnd = 865653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<LocalDefinition> CompileBlockStart(BlockExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileBlockStart_Private_Il2CppReferenceArray_1_LocalDefinition_BlockExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LocalDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00069658 File Offset: 0x00067858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865654, XrefRangeEnd = 865657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileBlockEnd(Il2CppReferenceArray<LocalDefinition> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(locals);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileBlockEnd_Private_Void_Il2CppReferenceArray_1_LocalDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x000696B4 File Offset: 0x000678B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865657, XrefRangeEnd = 865682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileIndexExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileIndexExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00069710 File Offset: 0x00067910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865682, XrefRangeEnd = 865691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitIndexGet(IndexExpression index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(index);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_EmitIndexGet_Private_Void_IndexExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0006976C File Offset: 0x0006796C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865691, XrefRangeEnd = 865726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileIndexAssignment(BinaryExpression node, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileIndexAssignment_Private_Void_BinaryExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x000697D8 File Offset: 0x000679D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865726, XrefRangeEnd = 865731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMemberAssignment(BinaryExpression node, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMemberAssignment_Private_Void_BinaryExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00069844 File Offset: 0x00067A44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 865758, RefRangeEnd = 865760, XrefRangeStart = 865731, XrefRangeEnd = 865758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMemberAssignment(bool asVoid, MemberInfo refMember, Expression value, bool forBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref asVoid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(refMember);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forBinding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMemberAssignment_Private_Void_Boolean_MemberInfo_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x000698DC File Offset: 0x00067ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865760, XrefRangeEnd = 865766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileVariableAssignment(BinaryExpression node, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileVariableAssignment_Private_Void_BinaryExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00069948 File Offset: 0x00067B48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865803, RefRangeEnd = 865804, XrefRangeStart = 865766, XrefRangeEnd = 865803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileAssignBinaryExpression(Expression expr, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileAssignBinaryExpression_Private_Void_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x000699B4 File Offset: 0x00067BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865804, XrefRangeEnd = 865818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileBinaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileBinaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00069A10 File Offset: 0x00067C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865818, XrefRangeEnd = 865823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileEqual(Expression left, Expression right, bool liftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileEqual_Private_Void_Expression_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00069A94 File Offset: 0x00067C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865823, XrefRangeEnd = 865828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileNotEqual(Expression left, Expression right, bool liftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileNotEqual_Private_Void_Expression_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00069B18 File Offset: 0x00067D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865828, XrefRangeEnd = 865846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileComparison(BinaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileComparison_Private_Void_BinaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00069B74 File Offset: 0x00067D74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865846, XrefRangeEnd = 865868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileArithmetic(ExpressionType nodeType, Expression left, Expression right)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileArithmetic_Private_Void_ExpressionType_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00069BF8 File Offset: 0x00067DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865868, XrefRangeEnd = 865886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileConvertUnaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileConvertUnaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00069C54 File Offset: 0x00067E54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 865909, RefRangeEnd = 865912, XrefRangeStart = 865886, XrefRangeEnd = 865909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileConvertToType(Type typeFrom, Type typeTo, bool isChecked, bool isLiftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeFrom);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeTo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileConvertToType_Private_Void_Type_Type_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00069CEC File Offset: 0x00067EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865912, XrefRangeEnd = 865916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileNotExpression(UnaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileNotExpression_Private_Void_UnaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00069D48 File Offset: 0x00067F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865916, XrefRangeEnd = 865930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileUnaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileUnaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00069DA4 File Offset: 0x00067FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865930, XrefRangeEnd = 865933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitUnaryMethodCall(UnaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_EmitUnaryMethodCall_Private_Void_UnaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00069E00 File Offset: 0x00068000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865933, XrefRangeEnd = 865944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitUnaryBoolCheck(UnaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_EmitUnaryBoolCheck_Private_Void_UnaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00069E5C File Offset: 0x0006805C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865944, XrefRangeEnd = 865948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileAndAlsoBinaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileAndAlsoBinaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00069EB8 File Offset: 0x000680B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865948, XrefRangeEnd = 865952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileOrElseBinaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileOrElseBinaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00069F14 File Offset: 0x00068114
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 865958, RefRangeEnd = 865961, XrefRangeStart = 865952, XrefRangeEnd = 865958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileLogicalBinaryExpression(BinaryExpression b, bool andAlso)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref andAlso;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00069F80 File Offset: 0x00068180
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865984, RefRangeEnd = 865985, XrefRangeStart = 865961, XrefRangeEnd = 865984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMethodLogicalBinaryExpression(BinaryExpression expr, bool andAlso)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref andAlso;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMethodLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00069FEC File Offset: 0x000681EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865985, XrefRangeEnd = 866092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileLiftedLogicalBinaryExpression(BinaryExpression node, bool andAlso)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref andAlso;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileLiftedLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0006A058 File Offset: 0x00068258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866092, XrefRangeEnd = 866104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileUnliftedLogicalBinaryExpression(BinaryExpression expr, bool andAlso)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref andAlso;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileUnliftedLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x0006A0C4 File Offset: 0x000682C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866104, XrefRangeEnd = 866138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileConditionalExpression(Expression expr, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileConditionalExpression_Private_Void_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0006A130 File Offset: 0x00068330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866138, XrefRangeEnd = 866178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileLoopExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileLoopExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0006A18C File Offset: 0x0006838C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866178, XrefRangeEnd = 866219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileSwitchExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileSwitchExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0006A1E8 File Offset: 0x000683E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 866269, RefRangeEnd = 866270, XrefRangeStart = 866219, XrefRangeEnd = 866269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileIntSwitchExpression<T>(SwitchExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.MethodInfoStoreGeneric_CompileIntSwitchExpression_Private_Void_SwitchExpression_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0006A244 File Offset: 0x00068444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866270, XrefRangeEnd = 866352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileStringSwitchExpression(SwitchExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileStringSwitchExpression_Private_Void_SwitchExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0006A2A0 File Offset: 0x000684A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866352, XrefRangeEnd = 866385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileLabelExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileLabelExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0006A2FC File Offset: 0x000684FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866385, XrefRangeEnd = 866421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileGotoExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileGotoExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0006A358 File Offset: 0x00068558
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 866428, RefRangeEnd = 866437, XrefRangeStart = 866421, XrefRangeEnd = 866428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushLabelBlock(LabelScopeKind type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_PushLabelBlock_Private_Void_LabelScopeKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0006A3AC File Offset: 0x000685AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866437, XrefRangeEnd = 866439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopLabelBlock(LabelScopeKind kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_PopLabelBlock_Private_Void_LabelScopeKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0006A400 File Offset: 0x00068600
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 866449, RefRangeEnd = 866455, XrefRangeStart = 866439, XrefRangeEnd = 866449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LabelInfo EnsureLabel(LabelTarget node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_EnsureLabel_Private_LabelInfo_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x0006A470 File Offset: 0x00068670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866455, XrefRangeEnd = 866460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LabelInfo ReferenceLabel(LabelTarget node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_ReferenceLabel_Private_LabelInfo_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0006A4E0 File Offset: 0x000686E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 866463, RefRangeEnd = 866465, XrefRangeStart = 866460, XrefRangeEnd = 866463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LabelInfo DefineLabel(LabelTarget node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_DefineLabel_Private_LabelInfo_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x0006A550 File Offset: 0x00068750
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 866475, RefRangeEnd = 866478, XrefRangeStart = 866465, XrefRangeEnd = 866475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryPushLabelBlock(Expression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_TryPushLabelBlock_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x0006A5B8 File Offset: 0x000687B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 866491, RefRangeEnd = 866492, XrefRangeStart = 866478, XrefRangeEnd = 866491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DefineBlockLabels(Expression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_DefineBlockLabels_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0006A614 File Offset: 0x00068814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866492, XrefRangeEnd = 866493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckRethrow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CheckRethrow_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0006A658 File Offset: 0x00068858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 866526, RefRangeEnd = 866527, XrefRangeStart = 866493, XrefRangeEnd = 866526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileThrowUnaryExpression(Expression expr, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileThrowUnaryExpression_Private_Void_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x0006A6C4 File Offset: 0x000688C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866527, XrefRangeEnd = 866666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileTryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileTryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x0006A720 File Offset: 0x00068920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866666, XrefRangeEnd = 866717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileTryFaultExpression(TryExpression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileTryFaultExpression_Private_Void_TryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0006A77C File Offset: 0x0006897C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866717, XrefRangeEnd = 866721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMethodCallExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMethodCallExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0006A7D8 File Offset: 0x000689D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 866764, RefRangeEnd = 866767, XrefRangeStart = 866721, XrefRangeEnd = 866764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMethodCallExpression(Expression @object, MethodInfo method, IArgumentProvider arguments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMethodCallExpression_Private_Void_Expression_MethodInfo_IArgumentProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0006A864 File Offset: 0x00068A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866767, XrefRangeEnd = 866795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByRefUpdater CompileArrayIndexAddress(Expression array, Expression index, int argumentIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(index);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileArrayIndexAddress_Private_ByRefUpdater_Expression_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ByRefUpdater>(intPtr3) : null;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0006A8FC File Offset: 0x00068AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866795, XrefRangeEnd = 866796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitThisForMethodCall(Expression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_EmitThisForMethodCall_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0006A958 File Offset: 0x00068B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 866802, RefRangeEnd = 866803, XrefRangeStart = 866796, XrefRangeEnd = 866802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldWritebackNode(Expression node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_ShouldWritebackNode_Private_Static_Boolean_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0006A9B0 File Offset: 0x00068BB0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 866863, RefRangeEnd = 866876, XrefRangeStart = 866803, XrefRangeEnd = 866863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByRefUpdater CompileAddress(Expression node, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileAddress_Private_ByRefUpdater_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ByRefUpdater>(intPtr3) : null;
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0006AA30 File Offset: 0x00068C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866876, XrefRangeEnd = 866929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByRefUpdater CompileMultiDimArrayAccess(Expression array, IArgumentProvider arguments, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMultiDimArrayAccess_Private_ByRefUpdater_Expression_IArgumentProvider_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ByRefUpdater>(intPtr3) : null;
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0006AAC8 File Offset: 0x00068CC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866929, XrefRangeEnd = 866969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileNewExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileNewExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0006AB24 File Offset: 0x00068D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866969, XrefRangeEnd = 866973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMemberExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMemberExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0006AB80 File Offset: 0x00068D80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 866993, RefRangeEnd = 866996, XrefRangeStart = 866973, XrefRangeEnd = 866993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMember(Expression from, MemberInfo member, bool forBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(from);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forBinding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMember_Private_Void_Expression_MemberInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0006AC04 File Offset: 0x00068E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 866996, XrefRangeEnd = 867024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileNewArrayExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileNewArrayExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0006AC60 File Offset: 0x00068E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867024, XrefRangeEnd = 867037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileDebugInfoExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileDebugInfoExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0006ACBC File Offset: 0x00068EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867037, XrefRangeEnd = 867066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileRuntimeVariablesExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileRuntimeVariablesExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0006AD18 File Offset: 0x00068F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867066, XrefRangeEnd = 867098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileLambdaExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileLambdaExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x0006AD74 File Offset: 0x00068F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867098, XrefRangeEnd = 867168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileCoalesceBinaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileCoalesceBinaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0006ADD0 File Offset: 0x00068FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867168, XrefRangeEnd = 867184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileInvocationExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileInvocationExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x0006AE2C File Offset: 0x0006902C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867184, XrefRangeEnd = 867190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileListInitExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileListInitExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0006AE88 File Offset: 0x00069088
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 867228, RefRangeEnd = 867230, XrefRangeStart = 867190, XrefRangeEnd = 867228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileListInit(ReadOnlyCollection<ElementInit> initializers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initializers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileListInit_Private_Void_ReadOnlyCollection_1_ElementInit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0006AEE4 File Offset: 0x000690E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867230, XrefRangeEnd = 867236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMemberInitExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMemberInitExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0006AF40 File Offset: 0x00069140
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 867278, RefRangeEnd = 867280, XrefRangeStart = 867236, XrefRangeEnd = 867278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileMemberInit(ReadOnlyCollection<MemberBinding> bindings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bindings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileMemberInit_Private_Void_ReadOnlyCollection_1_MemberBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x0006AF9C File Offset: 0x0006919C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 867297, RefRangeEnd = 867298, XrefRangeStart = 867280, XrefRangeEnd = 867297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetMemberType(MemberInfo member)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_GetMemberType_Private_Static_Type_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0006AFFC File Offset: 0x000691FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867298, XrefRangeEnd = 867339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileQuoteUnaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileQuoteUnaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0006B058 File Offset: 0x00069258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867339, XrefRangeEnd = 867352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileUnboxUnaryExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileUnboxUnaryExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0006B0B4 File Offset: 0x000692B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867352, XrefRangeEnd = 867374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileTypeEqualExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileTypeEqualExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0006B110 File Offset: 0x00069310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867374, XrefRangeEnd = 867381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileTypeAsExpression(UnaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileTypeAsExpression_Private_Void_UnaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0006B16C File Offset: 0x0006936C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 867381, XrefRangeEnd = 867417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileTypeIsExpression(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileTypeIsExpression_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x0006B1C8 File Offset: 0x000693C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 867419, RefRangeEnd = 867421, XrefRangeStart = 867417, XrefRangeEnd = 867419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Compile(Expression expr, bool asVoid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asVoid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_Compile_Private_Void_Expression_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0006B234 File Offset: 0x00069434
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 867438, RefRangeEnd = 867453, XrefRangeStart = 867421, XrefRangeEnd = 867438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileAsVoid(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileAsVoid_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0006B290 File Offset: 0x00069490
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 867463, RefRangeEnd = 867467, XrefRangeStart = 867453, XrefRangeEnd = 867463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileNoLabelPush(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_CompileNoLabelPush_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0006B2EC File Offset: 0x000694EC
		[CallerCount(58)]
		[CachedScanResults(RefRangeStart = 867470, RefRangeEnd = 867528, XrefRangeStart = 867467, XrefRangeEnd = 867470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Compile(Expression expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.NativeMethodInfoPtr_Compile_Private_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x0006B348 File Offset: 0x00069548
		// Note: this type is marked as 'beforefieldinit'.
		static LightCompiler()
		{
			Il2CppClassPointerStore<LightCompiler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LightCompiler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr);
			LightCompiler.NativeFieldInfoPtr__instructions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_instructions");
			LightCompiler.NativeFieldInfoPtr__locals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_locals");
			LightCompiler.NativeFieldInfoPtr__debugInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_debugInfos");
			LightCompiler.NativeFieldInfoPtr__treeLabels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_treeLabels");
			LightCompiler.NativeFieldInfoPtr__labelBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_labelBlock");
			LightCompiler.NativeFieldInfoPtr__exceptionForRethrowStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_exceptionForRethrowStack");
			LightCompiler.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_parent");
			LightCompiler.NativeFieldInfoPtr__guard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "_guard");
			LightCompiler.NativeFieldInfoPtr_s_emptyLocals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "s_emptyLocals");
			LightCompiler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665641);
			LightCompiler.NativeMethodInfoPtr__ctor_Private_Void_LightCompiler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665642);
			LightCompiler.NativeMethodInfoPtr_get_Instructions_Public_get_InstructionList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665643);
			LightCompiler.NativeMethodInfoPtr_CompileTop_Public_LightDelegateCreator_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665644);
			LightCompiler.NativeMethodInfoPtr_MakeInterpreter_Private_Interpreter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665645);
			LightCompiler.NativeMethodInfoPtr_CompileConstantExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665646);
			LightCompiler.NativeMethodInfoPtr_CompileDefaultExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665647);
			LightCompiler.NativeMethodInfoPtr_CompileDefaultExpression_Private_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665648);
			LightCompiler.NativeMethodInfoPtr_EnsureAvailableForClosure_Private_LocalVariable_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665649);
			LightCompiler.NativeMethodInfoPtr_ResolveLocal_Private_LocalVariable_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665650);
			LightCompiler.NativeMethodInfoPtr_CompileGetVariable_Private_Void_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665651);
			LightCompiler.NativeMethodInfoPtr_EmitCopyValueType_Private_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665652);
			LightCompiler.NativeMethodInfoPtr_LoadLocalNoValueTypeCopy_Private_Void_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665653);
			LightCompiler.NativeMethodInfoPtr_MaybeMutableValueType_Private_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665654);
			LightCompiler.NativeMethodInfoPtr_CompileGetBoxedVariable_Private_Void_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665655);
			LightCompiler.NativeMethodInfoPtr_CompileSetVariable_Private_Void_ParameterExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665656);
			LightCompiler.NativeMethodInfoPtr_CompileParameterExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665657);
			LightCompiler.NativeMethodInfoPtr_CompileBlockExpression_Private_Void_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665658);
			LightCompiler.NativeMethodInfoPtr_CompileBlockStart_Private_Il2CppReferenceArray_1_LocalDefinition_BlockExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665659);
			LightCompiler.NativeMethodInfoPtr_CompileBlockEnd_Private_Void_Il2CppReferenceArray_1_LocalDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665660);
			LightCompiler.NativeMethodInfoPtr_CompileIndexExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665661);
			LightCompiler.NativeMethodInfoPtr_EmitIndexGet_Private_Void_IndexExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665662);
			LightCompiler.NativeMethodInfoPtr_CompileIndexAssignment_Private_Void_BinaryExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665663);
			LightCompiler.NativeMethodInfoPtr_CompileMemberAssignment_Private_Void_BinaryExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665664);
			LightCompiler.NativeMethodInfoPtr_CompileMemberAssignment_Private_Void_Boolean_MemberInfo_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665665);
			LightCompiler.NativeMethodInfoPtr_CompileVariableAssignment_Private_Void_BinaryExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665666);
			LightCompiler.NativeMethodInfoPtr_CompileAssignBinaryExpression_Private_Void_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665667);
			LightCompiler.NativeMethodInfoPtr_CompileBinaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665668);
			LightCompiler.NativeMethodInfoPtr_CompileEqual_Private_Void_Expression_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665669);
			LightCompiler.NativeMethodInfoPtr_CompileNotEqual_Private_Void_Expression_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665670);
			LightCompiler.NativeMethodInfoPtr_CompileComparison_Private_Void_BinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665671);
			LightCompiler.NativeMethodInfoPtr_CompileArithmetic_Private_Void_ExpressionType_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665672);
			LightCompiler.NativeMethodInfoPtr_CompileConvertUnaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665673);
			LightCompiler.NativeMethodInfoPtr_CompileConvertToType_Private_Void_Type_Type_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665674);
			LightCompiler.NativeMethodInfoPtr_CompileNotExpression_Private_Void_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665675);
			LightCompiler.NativeMethodInfoPtr_CompileUnaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665676);
			LightCompiler.NativeMethodInfoPtr_EmitUnaryMethodCall_Private_Void_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665677);
			LightCompiler.NativeMethodInfoPtr_EmitUnaryBoolCheck_Private_Void_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665678);
			LightCompiler.NativeMethodInfoPtr_CompileAndAlsoBinaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665679);
			LightCompiler.NativeMethodInfoPtr_CompileOrElseBinaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665680);
			LightCompiler.NativeMethodInfoPtr_CompileLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665681);
			LightCompiler.NativeMethodInfoPtr_CompileMethodLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665682);
			LightCompiler.NativeMethodInfoPtr_CompileLiftedLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665683);
			LightCompiler.NativeMethodInfoPtr_CompileUnliftedLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665684);
			LightCompiler.NativeMethodInfoPtr_CompileConditionalExpression_Private_Void_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665685);
			LightCompiler.NativeMethodInfoPtr_CompileLoopExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665686);
			LightCompiler.NativeMethodInfoPtr_CompileSwitchExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665687);
			LightCompiler.NativeMethodInfoPtr_CompileIntSwitchExpression_Private_Void_SwitchExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665688);
			LightCompiler.NativeMethodInfoPtr_CompileStringSwitchExpression_Private_Void_SwitchExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665689);
			LightCompiler.NativeMethodInfoPtr_CompileLabelExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665690);
			LightCompiler.NativeMethodInfoPtr_CompileGotoExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665691);
			LightCompiler.NativeMethodInfoPtr_PushLabelBlock_Private_Void_LabelScopeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665692);
			LightCompiler.NativeMethodInfoPtr_PopLabelBlock_Private_Void_LabelScopeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665693);
			LightCompiler.NativeMethodInfoPtr_EnsureLabel_Private_LabelInfo_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665694);
			LightCompiler.NativeMethodInfoPtr_ReferenceLabel_Private_LabelInfo_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665695);
			LightCompiler.NativeMethodInfoPtr_DefineLabel_Private_LabelInfo_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665696);
			LightCompiler.NativeMethodInfoPtr_TryPushLabelBlock_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665697);
			LightCompiler.NativeMethodInfoPtr_DefineBlockLabels_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665698);
			LightCompiler.NativeMethodInfoPtr_CheckRethrow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665699);
			LightCompiler.NativeMethodInfoPtr_CompileThrowUnaryExpression_Private_Void_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665700);
			LightCompiler.NativeMethodInfoPtr_CompileTryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665701);
			LightCompiler.NativeMethodInfoPtr_CompileTryFaultExpression_Private_Void_TryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665702);
			LightCompiler.NativeMethodInfoPtr_CompileMethodCallExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665703);
			LightCompiler.NativeMethodInfoPtr_CompileMethodCallExpression_Private_Void_Expression_MethodInfo_IArgumentProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665704);
			LightCompiler.NativeMethodInfoPtr_CompileArrayIndexAddress_Private_ByRefUpdater_Expression_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665705);
			LightCompiler.NativeMethodInfoPtr_EmitThisForMethodCall_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665706);
			LightCompiler.NativeMethodInfoPtr_ShouldWritebackNode_Private_Static_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665707);
			LightCompiler.NativeMethodInfoPtr_CompileAddress_Private_ByRefUpdater_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665708);
			LightCompiler.NativeMethodInfoPtr_CompileMultiDimArrayAccess_Private_ByRefUpdater_Expression_IArgumentProvider_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665709);
			LightCompiler.NativeMethodInfoPtr_CompileNewExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665710);
			LightCompiler.NativeMethodInfoPtr_CompileMemberExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665711);
			LightCompiler.NativeMethodInfoPtr_CompileMember_Private_Void_Expression_MemberInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665712);
			LightCompiler.NativeMethodInfoPtr_CompileNewArrayExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665713);
			LightCompiler.NativeMethodInfoPtr_CompileDebugInfoExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665714);
			LightCompiler.NativeMethodInfoPtr_CompileRuntimeVariablesExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665715);
			LightCompiler.NativeMethodInfoPtr_CompileLambdaExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665716);
			LightCompiler.NativeMethodInfoPtr_CompileCoalesceBinaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665717);
			LightCompiler.NativeMethodInfoPtr_CompileInvocationExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665718);
			LightCompiler.NativeMethodInfoPtr_CompileListInitExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665719);
			LightCompiler.NativeMethodInfoPtr_CompileListInit_Private_Void_ReadOnlyCollection_1_ElementInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665720);
			LightCompiler.NativeMethodInfoPtr_CompileMemberInitExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665721);
			LightCompiler.NativeMethodInfoPtr_CompileMemberInit_Private_Void_ReadOnlyCollection_1_MemberBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665722);
			LightCompiler.NativeMethodInfoPtr_GetMemberType_Private_Static_Type_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665723);
			LightCompiler.NativeMethodInfoPtr_CompileQuoteUnaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665724);
			LightCompiler.NativeMethodInfoPtr_CompileUnboxUnaryExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665725);
			LightCompiler.NativeMethodInfoPtr_CompileTypeEqualExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665726);
			LightCompiler.NativeMethodInfoPtr_CompileTypeAsExpression_Private_Void_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665727);
			LightCompiler.NativeMethodInfoPtr_CompileTypeIsExpression_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665728);
			LightCompiler.NativeMethodInfoPtr_Compile_Private_Void_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665729);
			LightCompiler.NativeMethodInfoPtr_CompileAsVoid_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665730);
			LightCompiler.NativeMethodInfoPtr_CompileNoLabelPush_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665731);
			LightCompiler.NativeMethodInfoPtr_Compile_Private_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, 100665732);
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00002075 File Offset: 0x00000275
		public LightCompiler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0006BB5C File Offset: 0x00069D5C
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x0006BB90 File Offset: 0x00069D90
		public unsafe InstructionList _instructions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__instructions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InstructionList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__instructions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x0006BBB8 File Offset: 0x00069DB8
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x0006BBEC File Offset: 0x00069DEC
		public unsafe LocalVariables _locals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__locals);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalVariables>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__locals), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0006BC14 File Offset: 0x00069E14
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x0006BC48 File Offset: 0x00069E48
		public unsafe List<DebugInfo> _debugInfos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__debugInfos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DebugInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__debugInfos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0006BC70 File Offset: 0x00069E70
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x0006BCA4 File Offset: 0x00069EA4
		public unsafe HybridReferenceDictionary<LabelTarget, LabelInfo> _treeLabels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__treeLabels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HybridReferenceDictionary<LabelTarget, LabelInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__treeLabels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0006BCCC File Offset: 0x00069ECC
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x0006BD00 File Offset: 0x00069F00
		public unsafe LabelScopeInfo _labelBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__labelBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LabelScopeInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__labelBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x0006BD28 File Offset: 0x00069F28
		// (set) Token: 0x0600135C RID: 4956 RVA: 0x0006BD5C File Offset: 0x00069F5C
		public unsafe Stack<ParameterExpression> _exceptionForRethrowStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__exceptionForRethrowStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<ParameterExpression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__exceptionForRethrowStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x0006BD84 File Offset: 0x00069F84
		// (set) Token: 0x0600135E RID: 4958 RVA: 0x0006BDB8 File Offset: 0x00069FB8
		public unsafe LightCompiler _parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCompiler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x0006BDE0 File Offset: 0x00069FE0
		// (set) Token: 0x06001360 RID: 4960 RVA: 0x0006BE14 File Offset: 0x0006A014
		public unsafe StackGuard _guard
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__guard);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StackGuard>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.NativeFieldInfoPtr__guard), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x0006BE3C File Offset: 0x0006A03C
		// (set) Token: 0x06001362 RID: 4962 RVA: 0x0006BE67 File Offset: 0x0006A067
		public unsafe static Il2CppReferenceArray<LocalDefinition> s_emptyLocals
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LightCompiler.NativeFieldInfoPtr_s_emptyLocals, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LocalDefinition>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LightCompiler.NativeFieldInfoPtr_s_emptyLocals, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D07 RID: 3335
		private static readonly IntPtr NativeFieldInfoPtr__instructions;

		// Token: 0x04000D08 RID: 3336
		private static readonly IntPtr NativeFieldInfoPtr__locals;

		// Token: 0x04000D09 RID: 3337
		private static readonly IntPtr NativeFieldInfoPtr__debugInfos;

		// Token: 0x04000D0A RID: 3338
		private static readonly IntPtr NativeFieldInfoPtr__treeLabels;

		// Token: 0x04000D0B RID: 3339
		private static readonly IntPtr NativeFieldInfoPtr__labelBlock;

		// Token: 0x04000D0C RID: 3340
		private static readonly IntPtr NativeFieldInfoPtr__exceptionForRethrowStack;

		// Token: 0x04000D0D RID: 3341
		private static readonly IntPtr NativeFieldInfoPtr__parent;

		// Token: 0x04000D0E RID: 3342
		private static readonly IntPtr NativeFieldInfoPtr__guard;

		// Token: 0x04000D0F RID: 3343
		private static readonly IntPtr NativeFieldInfoPtr_s_emptyLocals;

		// Token: 0x04000D10 RID: 3344
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D11 RID: 3345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_LightCompiler_0;

		// Token: 0x04000D12 RID: 3346
		private static readonly IntPtr NativeMethodInfoPtr_get_Instructions_Public_get_InstructionList_0;

		// Token: 0x04000D13 RID: 3347
		private static readonly IntPtr NativeMethodInfoPtr_CompileTop_Public_LightDelegateCreator_LambdaExpression_0;

		// Token: 0x04000D14 RID: 3348
		private static readonly IntPtr NativeMethodInfoPtr_MakeInterpreter_Private_Interpreter_String_0;

		// Token: 0x04000D15 RID: 3349
		private static readonly IntPtr NativeMethodInfoPtr_CompileConstantExpression_Private_Void_Expression_0;

		// Token: 0x04000D16 RID: 3350
		private static readonly IntPtr NativeMethodInfoPtr_CompileDefaultExpression_Private_Void_Expression_0;

		// Token: 0x04000D17 RID: 3351
		private static readonly IntPtr NativeMethodInfoPtr_CompileDefaultExpression_Private_Void_Type_0;

		// Token: 0x04000D18 RID: 3352
		private static readonly IntPtr NativeMethodInfoPtr_EnsureAvailableForClosure_Private_LocalVariable_ParameterExpression_0;

		// Token: 0x04000D19 RID: 3353
		private static readonly IntPtr NativeMethodInfoPtr_ResolveLocal_Private_LocalVariable_ParameterExpression_0;

		// Token: 0x04000D1A RID: 3354
		private static readonly IntPtr NativeMethodInfoPtr_CompileGetVariable_Private_Void_ParameterExpression_0;

		// Token: 0x04000D1B RID: 3355
		private static readonly IntPtr NativeMethodInfoPtr_EmitCopyValueType_Private_Void_Type_0;

		// Token: 0x04000D1C RID: 3356
		private static readonly IntPtr NativeMethodInfoPtr_LoadLocalNoValueTypeCopy_Private_Void_ParameterExpression_0;

		// Token: 0x04000D1D RID: 3357
		private static readonly IntPtr NativeMethodInfoPtr_MaybeMutableValueType_Private_Boolean_Type_0;

		// Token: 0x04000D1E RID: 3358
		private static readonly IntPtr NativeMethodInfoPtr_CompileGetBoxedVariable_Private_Void_ParameterExpression_0;

		// Token: 0x04000D1F RID: 3359
		private static readonly IntPtr NativeMethodInfoPtr_CompileSetVariable_Private_Void_ParameterExpression_Boolean_0;

		// Token: 0x04000D20 RID: 3360
		private static readonly IntPtr NativeMethodInfoPtr_CompileParameterExpression_Private_Void_Expression_0;

		// Token: 0x04000D21 RID: 3361
		private static readonly IntPtr NativeMethodInfoPtr_CompileBlockExpression_Private_Void_Expression_Boolean_0;

		// Token: 0x04000D22 RID: 3362
		private static readonly IntPtr NativeMethodInfoPtr_CompileBlockStart_Private_Il2CppReferenceArray_1_LocalDefinition_BlockExpression_0;

		// Token: 0x04000D23 RID: 3363
		private static readonly IntPtr NativeMethodInfoPtr_CompileBlockEnd_Private_Void_Il2CppReferenceArray_1_LocalDefinition_0;

		// Token: 0x04000D24 RID: 3364
		private static readonly IntPtr NativeMethodInfoPtr_CompileIndexExpression_Private_Void_Expression_0;

		// Token: 0x04000D25 RID: 3365
		private static readonly IntPtr NativeMethodInfoPtr_EmitIndexGet_Private_Void_IndexExpression_0;

		// Token: 0x04000D26 RID: 3366
		private static readonly IntPtr NativeMethodInfoPtr_CompileIndexAssignment_Private_Void_BinaryExpression_Boolean_0;

		// Token: 0x04000D27 RID: 3367
		private static readonly IntPtr NativeMethodInfoPtr_CompileMemberAssignment_Private_Void_BinaryExpression_Boolean_0;

		// Token: 0x04000D28 RID: 3368
		private static readonly IntPtr NativeMethodInfoPtr_CompileMemberAssignment_Private_Void_Boolean_MemberInfo_Expression_Boolean_0;

		// Token: 0x04000D29 RID: 3369
		private static readonly IntPtr NativeMethodInfoPtr_CompileVariableAssignment_Private_Void_BinaryExpression_Boolean_0;

		// Token: 0x04000D2A RID: 3370
		private static readonly IntPtr NativeMethodInfoPtr_CompileAssignBinaryExpression_Private_Void_Expression_Boolean_0;

		// Token: 0x04000D2B RID: 3371
		private static readonly IntPtr NativeMethodInfoPtr_CompileBinaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D2C RID: 3372
		private static readonly IntPtr NativeMethodInfoPtr_CompileEqual_Private_Void_Expression_Expression_Boolean_0;

		// Token: 0x04000D2D RID: 3373
		private static readonly IntPtr NativeMethodInfoPtr_CompileNotEqual_Private_Void_Expression_Expression_Boolean_0;

		// Token: 0x04000D2E RID: 3374
		private static readonly IntPtr NativeMethodInfoPtr_CompileComparison_Private_Void_BinaryExpression_0;

		// Token: 0x04000D2F RID: 3375
		private static readonly IntPtr NativeMethodInfoPtr_CompileArithmetic_Private_Void_ExpressionType_Expression_Expression_0;

		// Token: 0x04000D30 RID: 3376
		private static readonly IntPtr NativeMethodInfoPtr_CompileConvertUnaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D31 RID: 3377
		private static readonly IntPtr NativeMethodInfoPtr_CompileConvertToType_Private_Void_Type_Type_Boolean_Boolean_0;

		// Token: 0x04000D32 RID: 3378
		private static readonly IntPtr NativeMethodInfoPtr_CompileNotExpression_Private_Void_UnaryExpression_0;

		// Token: 0x04000D33 RID: 3379
		private static readonly IntPtr NativeMethodInfoPtr_CompileUnaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D34 RID: 3380
		private static readonly IntPtr NativeMethodInfoPtr_EmitUnaryMethodCall_Private_Void_UnaryExpression_0;

		// Token: 0x04000D35 RID: 3381
		private static readonly IntPtr NativeMethodInfoPtr_EmitUnaryBoolCheck_Private_Void_UnaryExpression_0;

		// Token: 0x04000D36 RID: 3382
		private static readonly IntPtr NativeMethodInfoPtr_CompileAndAlsoBinaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D37 RID: 3383
		private static readonly IntPtr NativeMethodInfoPtr_CompileOrElseBinaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D38 RID: 3384
		private static readonly IntPtr NativeMethodInfoPtr_CompileLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0;

		// Token: 0x04000D39 RID: 3385
		private static readonly IntPtr NativeMethodInfoPtr_CompileMethodLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0;

		// Token: 0x04000D3A RID: 3386
		private static readonly IntPtr NativeMethodInfoPtr_CompileLiftedLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0;

		// Token: 0x04000D3B RID: 3387
		private static readonly IntPtr NativeMethodInfoPtr_CompileUnliftedLogicalBinaryExpression_Private_Void_BinaryExpression_Boolean_0;

		// Token: 0x04000D3C RID: 3388
		private static readonly IntPtr NativeMethodInfoPtr_CompileConditionalExpression_Private_Void_Expression_Boolean_0;

		// Token: 0x04000D3D RID: 3389
		private static readonly IntPtr NativeMethodInfoPtr_CompileLoopExpression_Private_Void_Expression_0;

		// Token: 0x04000D3E RID: 3390
		private static readonly IntPtr NativeMethodInfoPtr_CompileSwitchExpression_Private_Void_Expression_0;

		// Token: 0x04000D3F RID: 3391
		private static readonly IntPtr NativeMethodInfoPtr_CompileIntSwitchExpression_Private_Void_SwitchExpression_0;

		// Token: 0x04000D40 RID: 3392
		private static readonly IntPtr NativeMethodInfoPtr_CompileStringSwitchExpression_Private_Void_SwitchExpression_0;

		// Token: 0x04000D41 RID: 3393
		private static readonly IntPtr NativeMethodInfoPtr_CompileLabelExpression_Private_Void_Expression_0;

		// Token: 0x04000D42 RID: 3394
		private static readonly IntPtr NativeMethodInfoPtr_CompileGotoExpression_Private_Void_Expression_0;

		// Token: 0x04000D43 RID: 3395
		private static readonly IntPtr NativeMethodInfoPtr_PushLabelBlock_Private_Void_LabelScopeKind_0;

		// Token: 0x04000D44 RID: 3396
		private static readonly IntPtr NativeMethodInfoPtr_PopLabelBlock_Private_Void_LabelScopeKind_0;

		// Token: 0x04000D45 RID: 3397
		private static readonly IntPtr NativeMethodInfoPtr_EnsureLabel_Private_LabelInfo_LabelTarget_0;

		// Token: 0x04000D46 RID: 3398
		private static readonly IntPtr NativeMethodInfoPtr_ReferenceLabel_Private_LabelInfo_LabelTarget_0;

		// Token: 0x04000D47 RID: 3399
		private static readonly IntPtr NativeMethodInfoPtr_DefineLabel_Private_LabelInfo_LabelTarget_0;

		// Token: 0x04000D48 RID: 3400
		private static readonly IntPtr NativeMethodInfoPtr_TryPushLabelBlock_Private_Boolean_Expression_0;

		// Token: 0x04000D49 RID: 3401
		private static readonly IntPtr NativeMethodInfoPtr_DefineBlockLabels_Private_Void_Expression_0;

		// Token: 0x04000D4A RID: 3402
		private static readonly IntPtr NativeMethodInfoPtr_CheckRethrow_Private_Void_0;

		// Token: 0x04000D4B RID: 3403
		private static readonly IntPtr NativeMethodInfoPtr_CompileThrowUnaryExpression_Private_Void_Expression_Boolean_0;

		// Token: 0x04000D4C RID: 3404
		private static readonly IntPtr NativeMethodInfoPtr_CompileTryExpression_Private_Void_Expression_0;

		// Token: 0x04000D4D RID: 3405
		private static readonly IntPtr NativeMethodInfoPtr_CompileTryFaultExpression_Private_Void_TryExpression_0;

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeMethodInfoPtr_CompileMethodCallExpression_Private_Void_Expression_0;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeMethodInfoPtr_CompileMethodCallExpression_Private_Void_Expression_MethodInfo_IArgumentProvider_0;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeMethodInfoPtr_CompileArrayIndexAddress_Private_ByRefUpdater_Expression_Expression_Int32_0;

		// Token: 0x04000D51 RID: 3409
		private static readonly IntPtr NativeMethodInfoPtr_EmitThisForMethodCall_Private_Void_Expression_0;

		// Token: 0x04000D52 RID: 3410
		private static readonly IntPtr NativeMethodInfoPtr_ShouldWritebackNode_Private_Static_Boolean_Expression_0;

		// Token: 0x04000D53 RID: 3411
		private static readonly IntPtr NativeMethodInfoPtr_CompileAddress_Private_ByRefUpdater_Expression_Int32_0;

		// Token: 0x04000D54 RID: 3412
		private static readonly IntPtr NativeMethodInfoPtr_CompileMultiDimArrayAccess_Private_ByRefUpdater_Expression_IArgumentProvider_Int32_0;

		// Token: 0x04000D55 RID: 3413
		private static readonly IntPtr NativeMethodInfoPtr_CompileNewExpression_Private_Void_Expression_0;

		// Token: 0x04000D56 RID: 3414
		private static readonly IntPtr NativeMethodInfoPtr_CompileMemberExpression_Private_Void_Expression_0;

		// Token: 0x04000D57 RID: 3415
		private static readonly IntPtr NativeMethodInfoPtr_CompileMember_Private_Void_Expression_MemberInfo_Boolean_0;

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeMethodInfoPtr_CompileNewArrayExpression_Private_Void_Expression_0;

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeMethodInfoPtr_CompileDebugInfoExpression_Private_Void_Expression_0;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeMethodInfoPtr_CompileRuntimeVariablesExpression_Private_Void_Expression_0;

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeMethodInfoPtr_CompileLambdaExpression_Private_Void_Expression_0;

		// Token: 0x04000D5C RID: 3420
		private static readonly IntPtr NativeMethodInfoPtr_CompileCoalesceBinaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D5D RID: 3421
		private static readonly IntPtr NativeMethodInfoPtr_CompileInvocationExpression_Private_Void_Expression_0;

		// Token: 0x04000D5E RID: 3422
		private static readonly IntPtr NativeMethodInfoPtr_CompileListInitExpression_Private_Void_Expression_0;

		// Token: 0x04000D5F RID: 3423
		private static readonly IntPtr NativeMethodInfoPtr_CompileListInit_Private_Void_ReadOnlyCollection_1_ElementInit_0;

		// Token: 0x04000D60 RID: 3424
		private static readonly IntPtr NativeMethodInfoPtr_CompileMemberInitExpression_Private_Void_Expression_0;

		// Token: 0x04000D61 RID: 3425
		private static readonly IntPtr NativeMethodInfoPtr_CompileMemberInit_Private_Void_ReadOnlyCollection_1_MemberBinding_0;

		// Token: 0x04000D62 RID: 3426
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberType_Private_Static_Type_MemberInfo_0;

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeMethodInfoPtr_CompileQuoteUnaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeMethodInfoPtr_CompileUnboxUnaryExpression_Private_Void_Expression_0;

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeMethodInfoPtr_CompileTypeEqualExpression_Private_Void_Expression_0;

		// Token: 0x04000D66 RID: 3430
		private static readonly IntPtr NativeMethodInfoPtr_CompileTypeAsExpression_Private_Void_UnaryExpression_0;

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeMethodInfoPtr_CompileTypeIsExpression_Private_Void_Expression_0;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeMethodInfoPtr_Compile_Private_Void_Expression_Boolean_0;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeMethodInfoPtr_CompileAsVoid_Private_Void_Expression_0;

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeMethodInfoPtr_CompileNoLabelPush_Private_Void_Expression_0;

		// Token: 0x04000D6B RID: 3435
		private static readonly IntPtr NativeMethodInfoPtr_Compile_Private_Void_Expression_0;

		// Token: 0x02000205 RID: 517
		public sealed class QuoteVisitor : ExpressionVisitor
		{
			// Token: 0x06001363 RID: 4963 RVA: 0x0006BE7C File Offset: 0x0006A07C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865157, XrefRangeEnd = 865163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitParameter(ParameterExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06001364 RID: 4964 RVA: 0x0006BEEC File Offset: 0x0006A0EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865163, XrefRangeEnd = 865168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitBlock(BlockExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06001365 RID: 4965 RVA: 0x0006BF5C File Offset: 0x0006A15C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865168, XrefRangeEnd = 865179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override CatchBlock VisitCatchBlock(CatchBlock node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CatchBlock>(intPtr3) : null;
				}
			}

			// Token: 0x06001366 RID: 4966 RVA: 0x0006BFCC File Offset: 0x0006A1CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865179, XrefRangeEnd = 865196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitLambda<T>(Expression<T> node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.QuoteVisitor.MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06001367 RID: 4967 RVA: 0x0006C03C File Offset: 0x0006A23C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 865222, RefRangeEnd = 865225, XrefRangeStart = 865196, XrefRangeEnd = 865222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PushParameters(IEnumerable<ParameterExpression> parameters)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.QuoteVisitor.NativeMethodInfoPtr_PushParameters_Private_Void_IEnumerable_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001368 RID: 4968 RVA: 0x0006C098 File Offset: 0x0006A298
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 865252, RefRangeEnd = 865255, XrefRangeStart = 865225, XrefRangeEnd = 865252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PopParameters(IEnumerable<ParameterExpression> parameters)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.QuoteVisitor.NativeMethodInfoPtr_PopParameters_Private_Void_IEnumerable_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001369 RID: 4969 RVA: 0x0006C0F4 File Offset: 0x0006A2F4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 865271, RefRangeEnd = 865272, XrefRangeStart = 865255, XrefRangeEnd = 865271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe QuoteVisitor()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.QuoteVisitor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600136A RID: 4970 RVA: 0x0006C140 File Offset: 0x0006A340
			// Note: this type is marked as 'beforefieldinit'.
			static QuoteVisitor()
			{
				Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "QuoteVisitor");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr);
				LightCompiler.QuoteVisitor.NativeFieldInfoPtr__definedParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, "_definedParameters");
				LightCompiler.QuoteVisitor.NativeFieldInfoPtr__hoistedParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, "_hoistedParameters");
				LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, 100665734);
				LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, 100665735);
				LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, 100665736);
				LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, 100665737);
				LightCompiler.QuoteVisitor.NativeMethodInfoPtr_PushParameters_Private_Void_IEnumerable_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, 100665738);
				LightCompiler.QuoteVisitor.NativeMethodInfoPtr_PopParameters_Private_Void_IEnumerable_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, 100665739);
				LightCompiler.QuoteVisitor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr, 100665740);
			}

			// Token: 0x0600136B RID: 4971 RVA: 0x00031D91 File Offset: 0x0002FF91
			public QuoteVisitor(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000517 RID: 1303
			// (get) Token: 0x0600136C RID: 4972 RVA: 0x0006C220 File Offset: 0x0006A420
			// (set) Token: 0x0600136D RID: 4973 RVA: 0x0006C254 File Offset: 0x0006A454
			public unsafe Dictionary<ParameterExpression, int> _definedParameters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.QuoteVisitor.NativeFieldInfoPtr__definedParameters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ParameterExpression, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.QuoteVisitor.NativeFieldInfoPtr__definedParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000518 RID: 1304
			// (get) Token: 0x0600136E RID: 4974 RVA: 0x0006C27C File Offset: 0x0006A47C
			// (set) Token: 0x0600136F RID: 4975 RVA: 0x0006C2B0 File Offset: 0x0006A4B0
			public unsafe HashSet<ParameterExpression> _hoistedParameters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.QuoteVisitor.NativeFieldInfoPtr__hoistedParameters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ParameterExpression>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCompiler.QuoteVisitor.NativeFieldInfoPtr__hoistedParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D6C RID: 3436
			private static readonly IntPtr NativeFieldInfoPtr__definedParameters;

			// Token: 0x04000D6D RID: 3437
			private static readonly IntPtr NativeFieldInfoPtr__hoistedParameters;

			// Token: 0x04000D6E RID: 3438
			private static readonly IntPtr NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0;

			// Token: 0x04000D6F RID: 3439
			private static readonly IntPtr NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0;

			// Token: 0x04000D70 RID: 3440
			private static readonly IntPtr NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0;

			// Token: 0x04000D71 RID: 3441
			private static readonly IntPtr NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0;

			// Token: 0x04000D72 RID: 3442
			private static readonly IntPtr NativeMethodInfoPtr_PushParameters_Private_Void_IEnumerable_1_ParameterExpression_0;

			// Token: 0x04000D73 RID: 3443
			private static readonly IntPtr NativeMethodInfoPtr_PopParameters_Private_Void_IEnumerable_1_ParameterExpression_0;

			// Token: 0x04000D74 RID: 3444
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000206 RID: 518
			private sealed class MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0<T>
			{
				// Token: 0x04000D75 RID: 3445
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCompiler.QuoteVisitor.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0, Il2CppClassPointerStore<LightCompiler.QuoteVisitor>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}
		}

		// Token: 0x02000207 RID: 519
		[ObfuscatedName("System.Linq.Expressions.Interpreter.LightCompiler/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique : Object
		{
			// Token: 0x06001371 RID: 4977 RVA: 0x0006C32C File Offset: 0x0006A52C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001372 RID: 4978 RVA: 0x0006C378 File Offset: 0x0006A578
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865272, XrefRangeEnd = 865291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CompileSwitchExpression_b__56_0(SwitchCase c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__CompileSwitchExpression_b__56_0_Internal_Boolean_SwitchCase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001373 RID: 4979 RVA: 0x0006C3E0 File Offset: 0x0006A5E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865291, XrefRangeEnd = 865292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CompileSwitchExpression_b__56_1(Expression t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__CompileSwitchExpression_b__56_1_Internal_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001374 RID: 4980 RVA: 0x0006C448 File Offset: 0x0006A648
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865292, XrefRangeEnd = 865294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CompileNoLabelPush_b__101_0(LightCompiler @this, Expression e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@this);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__CompileNoLabelPush_b__101_0_Internal_Void_LightCompiler_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001375 RID: 4981 RVA: 0x0006C4BC File Offset: 0x0006A6BC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique()
			{
				Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCompiler>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr);
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, "<>9");
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__56_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, "<>9__56_1");
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__56_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, "<>9__56_0");
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__101_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, "<>9__101_0");
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, 100665742);
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__CompileSwitchExpression_b__56_0_Internal_Boolean_SwitchCase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, 100665743);
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__CompileSwitchExpression_b__56_1_Internal_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, 100665744);
				LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeMethodInfoPtr__CompileNoLabelPush_b__101_0_Internal_Void_LightCompiler_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>.NativeClassPtr, 100665745);
			}

			// Token: 0x06001376 RID: 4982 RVA: 0x00002075 File Offset: 0x00000275
			public ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000519 RID: 1305
			// (get) Token: 0x06001377 RID: 4983 RVA: 0x0006C588 File Offset: 0x0006A788
			// (set) Token: 0x06001378 RID: 4984 RVA: 0x0006C5B3 File Offset: 0x0006A7B3
			public unsafe static LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700051A RID: 1306
			// (get) Token: 0x06001379 RID: 4985 RVA: 0x0006C5C8 File Offset: 0x0006A7C8
			// (set) Token: 0x0600137A RID: 4986 RVA: 0x0006C5F3 File Offset: 0x0006A7F3
			public unsafe static Func<Expression, bool> __9__56_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__56_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Expression, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__56_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700051B RID: 1307
			// (get) Token: 0x0600137B RID: 4987 RVA: 0x0006C608 File Offset: 0x0006A808
			// (set) Token: 0x0600137C RID: 4988 RVA: 0x0006C633 File Offset: 0x0006A833
			public unsafe static Func<SwitchCase, bool> __9__56_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__56_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SwitchCase, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__56_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700051C RID: 1308
			// (get) Token: 0x0600137D RID: 4989 RVA: 0x0006C648 File Offset: 0x0006A848
			// (set) Token: 0x0600137E RID: 4990 RVA: 0x0006C673 File Offset: 0x0006A873
			public unsafe static Action<LightCompiler, Expression> __9__101_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__101_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<LightCompiler, Expression>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCompiler.ObjectCompilerGeneratedNPrivateSealedObFu2ExBoSwFu2AcBoUnique.NativeFieldInfoPtr___9__101_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D76 RID: 3446
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000D77 RID: 3447
			private static readonly IntPtr NativeFieldInfoPtr___9__56_1;

			// Token: 0x04000D78 RID: 3448
			private static readonly IntPtr NativeFieldInfoPtr___9__56_0;

			// Token: 0x04000D79 RID: 3449
			private static readonly IntPtr NativeFieldInfoPtr___9__101_0;

			// Token: 0x04000D7A RID: 3450
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000D7B RID: 3451
			private static readonly IntPtr NativeMethodInfoPtr__CompileSwitchExpression_b__56_0_Internal_Boolean_SwitchCase_0;

			// Token: 0x04000D7C RID: 3452
			private static readonly IntPtr NativeMethodInfoPtr__CompileSwitchExpression_b__56_1_Internal_Boolean_Expression_0;

			// Token: 0x04000D7D RID: 3453
			private static readonly IntPtr NativeMethodInfoPtr__CompileNoLabelPush_b__101_0_Internal_Void_LightCompiler_Expression_0;
		}

		// Token: 0x02000208 RID: 520
		private sealed class MethodInfoStoreGeneric_CompileIntSwitchExpression_Private_Void_SwitchExpression_0<T>
		{
			// Token: 0x04000D7E RID: 3454
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCompiler.NativeMethodInfoPtr_CompileIntSwitchExpression_Private_Void_SwitchExpression_0, Il2CppClassPointerStore<LightCompiler>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
