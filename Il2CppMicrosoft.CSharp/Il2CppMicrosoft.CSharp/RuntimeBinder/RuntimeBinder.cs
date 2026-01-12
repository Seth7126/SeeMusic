using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Dynamic;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x0200001E RID: 30
	public sealed class RuntimeBinder : ValueType
	{
		// Token: 0x06000132 RID: 306 RVA: 0x00009320 File Offset: 0x00007520
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 961195, RefRangeEnd = 961213, XrefRangeStart = 961174, XrefRangeEnd = 961195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeBinder(Type contextType, bool isChecked = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr__ctor_Public_Void_Type_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000939C File Offset: 0x0000759C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961224, RefRangeEnd = 961225, XrefRangeStart = 961213, XrefRangeEnd = 961224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression Bind(ICSharpBinder payload, Il2CppReferenceArray<Expression> parameters, Il2CppReferenceArray<DynamicMetaObject> args, out DynamicMetaObject deferredBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_Bind_Public_Expression_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_byref_DynamicMetaObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			deferredBinding = ((intPtr4 == 0) ? null : new DynamicMetaObject(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr5) : null;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00009470 File Offset: 0x00007670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961246, RefRangeEnd = 961247, XrefRangeStart = 961225, XrefRangeEnd = 961246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression BindCore(ICSharpBinder payload, Il2CppReferenceArray<Expression> parameters, Il2CppReferenceArray<DynamicMetaObject> args, out DynamicMetaObject deferredBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindCore_Private_Expression_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_byref_DynamicMetaObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			deferredBinding = ((intPtr4 == 0) ? null : new DynamicMetaObject(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr5) : null;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00009544 File Offset: 0x00007744
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961331, RefRangeEnd = 961332, XrefRangeStart = 961247, XrefRangeEnd = 961331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeferBinding(ICSharpBinder payload, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<DynamicMetaObject> args, Il2CppReferenceArray<LocalVariableSymbol> locals, out DynamicMetaObject deferredBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_DeferBinding_Private_Boolean_ICSharpBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_DynamicMetaObject_Il2CppReferenceArray_1_LocalVariableSymbol_byref_DynamicMetaObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			deferredBinding = ((intPtr4 == 0) ? null : new DynamicMetaObject(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009628 File Offset: 0x00007828
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961356, RefRangeEnd = 961357, XrefRangeStart = 961332, XrefRangeEnd = 961356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression CreateExpressionTreeFromResult(Il2CppReferenceArray<Expression> parameters, Scope pScope, Expr pResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pScope);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateExpressionTreeFromResult_Private_Static_Expression_Il2CppReferenceArray_1_Expression_Scope_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000096B8 File Offset: 0x000078B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961374, RefRangeEnd = 961375, XrefRangeStart = 961357, XrefRangeEnd = 961374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetArgumentType(ICSharpBinder p, CSharpArgumentInfo argInfo, Expression param, DynamicMetaObject arg, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_GetArgumentType_Private_Type_ICSharpBinder_CSharpArgumentInfo_Expression_DynamicMetaObject_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00009788 File Offset: 0x00007988
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961392, RefRangeEnd = 961393, XrefRangeStart = 961375, XrefRangeEnd = 961392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<ArgumentObject> CreateArgumentArray(ICSharpBinder payload, Il2CppReferenceArray<Expression> parameters, Il2CppReferenceArray<DynamicMetaObject> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateArgumentArray_Private_Il2CppReferenceArray_1_ArgumentObject_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ArgumentObject>>(intPtr3) : null;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000982C File Offset: 0x00007A2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 961429, RefRangeEnd = 961432, XrefRangeStart = 961393, XrefRangeEnd = 961429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateSymbolTableWithPayloadInformation(ICSharpInvokeOrInvokeMemberBinder callOrInvoke, Type callingType, Il2CppReferenceArray<ArgumentObject> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callOrInvoke);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_PopulateSymbolTableWithPayloadInformation_Internal_Static_Void_ICSharpInvokeOrInvokeMemberBinder_Type_Il2CppReferenceArray_1_ArgumentObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000098A8 File Offset: 0x00007AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 961432, XrefRangeEnd = 961437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddConversionsForArguments(Il2CppReferenceArray<ArgumentObject> arguments)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_AddConversionsForArguments_Private_Static_Void_Il2CppReferenceArray_1_ArgumentObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000098F4 File Offset: 0x00007AF4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 961442, RefRangeEnd = 961445, XrefRangeStart = 961437, XrefRangeEnd = 961442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWithArgs DispatchPayload(ICSharpInvokeOrInvokeMemberBinder payload, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_DispatchPayload_Internal_ExprWithArgs_ICSharpInvokeOrInvokeMemberBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprWithArgs>(intPtr3) : null;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00009998 File Offset: 0x00007B98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961486, RefRangeEnd = 961487, XrefRangeStart = 961445, XrefRangeEnd = 961486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<LocalVariableSymbol> PopulateLocalScope(ICSharpBinder payload, Scope pScope, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<Expression> parameterExpressions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pScope);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameterExpressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_PopulateLocalScope_Private_Static_Il2CppReferenceArray_1_LocalVariableSymbol_ICSharpBinder_Scope_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LocalVariableSymbol>>(intPtr3) : null;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00009A40 File Offset: 0x00007C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 961487, XrefRangeEnd = 961489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBoundLambda GenerateBoundLambda(Scope pScope, Expr call)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pScope);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_GenerateBoundLambda_Private_Static_ExprBoundLambda_Scope_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBoundLambda>(intPtr3) : null;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00009AB8 File Offset: 0x00007CB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 961512, RefRangeEnd = 961514, XrefRangeStart = 961489, XrefRangeEnd = 961512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr CreateLocal(Type type, bool isOut, LocalVariableSymbol local)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isOut;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(local);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateLocal_Private_Expr_Type_Boolean_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00009B58 File Offset: 0x00007D58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 961520, RefRangeEnd = 961522, XrefRangeStart = 961514, XrefRangeEnd = 961520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr CreateArgumentListEXPR(Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals, int startIndex, int endIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateArgumentListEXPR_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00009C08 File Offset: 0x00007E08
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 961555, RefRangeEnd = 961565, XrefRangeStart = 961522, XrefRangeEnd = 961555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr CreateArgumentEXPR(ArgumentObject argument, LocalVariableSymbol local)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(argument));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(local);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateArgumentEXPR_Private_Expr_ArgumentObject_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00009C98 File Offset: 0x00007E98
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 961672, RefRangeEnd = 961676, XrefRangeStart = 961565, XrefRangeEnd = 961672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprMemberGroup CreateMemberGroupExpr(string Name, Il2CppReferenceArray<Type> typeArguments, Expr callingObject, EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(Name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateMemberGroupExpr_Private_Static_ExprMemberGroup_String_Il2CppReferenceArray_1_Type_Expr_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMemberGroup>(intPtr3) : null;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00009D3C File Offset: 0x00007F3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961692, RefRangeEnd = 961693, XrefRangeStart = 961676, XrefRangeEnd = 961692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr CreateProperty(SymWithType swt, Expr callingObject, BindingFlag flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateProperty_Private_Expr_SymWithType_Expr_BindingFlag_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00009DDC File Offset: 0x00007FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 961693, XrefRangeEnd = 961704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWithArgs CreateIndexer(SymWithType swt, Expr callingObject, Expr arguments, BindingFlag bindFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateIndexer_Private_ExprWithArgs_SymWithType_Expr_Expr_BindingFlag_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprWithArgs>(intPtr3) : null;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00009E94 File Offset: 0x00008094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 961704, XrefRangeEnd = 961708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr CreateArray(Expr callingObject, Expr optionalIndexerArguments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalIndexerArguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateArray_Private_Expr_Expr_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00009F20 File Offset: 0x00008120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 961708, XrefRangeEnd = 961720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr CreateField(SymWithType swt, Expr callingObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateField_Private_Expr_SymWithType_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00009FAC File Offset: 0x000081AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961747, RefRangeEnd = 961748, XrefRangeStart = 961720, XrefRangeEnd = 961747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr CreateCallingObjectForCall(ICSharpInvokeOrInvokeMemberBinder payload, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CreateCallingObjectForCall_Private_Expr_ICSharpInvokeOrInvokeMemberBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000A050 File Offset: 0x00008250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961833, RefRangeEnd = 961834, XrefRangeStart = 961748, XrefRangeEnd = 961833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWithArgs BindCall(ICSharpInvokeOrInvokeMemberBinder payload, Expr callingObject, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindCall_Private_ExprWithArgs_ICSharpInvokeOrInvokeMemberBinder_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprWithArgs>(intPtr3) : null;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000A10C File Offset: 0x0000830C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961946, RefRangeEnd = 961947, XrefRangeStart = 961834, XrefRangeEnd = 961946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWithArgs BindWinRTEventAccessor(EventWithType ewt, Expr callingObject, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals, bool isAddAccessor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ewt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAddAccessor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindWinRTEventAccessor_Private_ExprWithArgs_EventWithType_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprWithArgs>(intPtr3) : null;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000A1DC File Offset: 0x000083DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 961947, XrefRangeEnd = 961954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckForConditionalMethodError(ExprCall call)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(call);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_CheckForConditionalMethodError_Private_Static_Void_ExprCall_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000A228 File Offset: 0x00008428
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961992, RefRangeEnd = 961993, XrefRangeStart = 961954, XrefRangeEnd = 961992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReorderArgumentsForNamedAndOptional(Expr callingObject, ExprWithArgs result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_ReorderArgumentsForNamedAndOptional_Private_Void_Expr_ExprWithArgs_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000A2A0 File Offset: 0x000084A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 962000, RefRangeEnd = 962004, XrefRangeStart = 961993, XrefRangeEnd = 962000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr StripNamedArgument(Expr pArg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pArg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_StripNamedArgument_Private_Expr_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000A314 File Offset: 0x00008514
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962029, RefRangeEnd = 962030, XrefRangeStart = 962004, XrefRangeEnd = 962029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr StripNamedArguments(Expr pArg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pArg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_StripNamedArguments_Private_Expr_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000A388 File Offset: 0x00008588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962051, RefRangeEnd = 962052, XrefRangeStart = 962030, XrefRangeEnd = 962051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindUnaryOperation(CSharpUnaryOperationBinder payload, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindUnaryOperation_Internal_Expr_CSharpUnaryOperationBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000A42C File Offset: 0x0000862C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962074, RefRangeEnd = 962075, XrefRangeStart = 962052, XrefRangeEnd = 962074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindBinaryOperation(CSharpBinaryOperationBinder payload, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindBinaryOperation_Internal_Expr_CSharpBinaryOperationBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000A4D0 File Offset: 0x000086D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962075, XrefRangeEnd = 962079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static OperatorKind GetOperatorKind(ExpressionType p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_GetOperatorKind_Private_Static_OperatorKind_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000A524 File Offset: 0x00008724
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 962079, RefRangeEnd = 962085, XrefRangeStart = 962079, XrefRangeEnd = 962079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static OperatorKind GetOperatorKind(ExpressionType p, bool bIsLogical)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsLogical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_GetOperatorKind_Private_Static_OperatorKind_ExpressionType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000A58C File Offset: 0x0000878C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 962126, RefRangeEnd = 962129, XrefRangeStart = 962085, XrefRangeEnd = 962126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindProperty(ICSharpBinder payload, ArgumentObject argument, LocalVariableSymbol local, Expr optionalIndexerArguments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(argument));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(local);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalIndexerArguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindProperty_Internal_Expr_ICSharpBinder_ArgumentObject_LocalVariableSymbol_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000A64C File Offset: 0x0000884C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962142, RefRangeEnd = 962144, XrefRangeStart = 962129, XrefRangeEnd = 962142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindImplicitConversion(Il2CppReferenceArray<ArgumentObject> arguments, Type returnType, Il2CppReferenceArray<LocalVariableSymbol> locals, bool bIsArrayCreationConversion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsArrayCreationConversion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindImplicitConversion_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Type_Il2CppReferenceArray_1_LocalVariableSymbol_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000A704 File Offset: 0x00008904
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962159, RefRangeEnd = 962160, XrefRangeStart = 962144, XrefRangeEnd = 962159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindExplicitConversion(Il2CppReferenceArray<ArgumentObject> arguments, Type returnType, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindExplicitConversion_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Type_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000A7A8 File Offset: 0x000089A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962184, RefRangeEnd = 962186, XrefRangeStart = 962160, XrefRangeEnd = 962184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindAssignment(ICSharpBinder payload, Il2CppReferenceArray<ArgumentObject> arguments, Il2CppReferenceArray<LocalVariableSymbol> locals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinder.NativeMethodInfoPtr_BindAssignment_Internal_Expr_ICSharpBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000A84C File Offset: 0x00008A4C
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeBinder()
		{
			Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "RuntimeBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr);
			RuntimeBinder.NativeFieldInfoPtr_s_bindLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, "s_bindLock");
			RuntimeBinder.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, "_binder");
			RuntimeBinder.NativeMethodInfoPtr__ctor_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663477);
			RuntimeBinder.NativeMethodInfoPtr_Bind_Public_Expression_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_byref_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663478);
			RuntimeBinder.NativeMethodInfoPtr_BindCore_Private_Expression_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_byref_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663479);
			RuntimeBinder.NativeMethodInfoPtr_DeferBinding_Private_Boolean_ICSharpBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_DynamicMetaObject_Il2CppReferenceArray_1_LocalVariableSymbol_byref_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663480);
			RuntimeBinder.NativeMethodInfoPtr_CreateExpressionTreeFromResult_Private_Static_Expression_Il2CppReferenceArray_1_Expression_Scope_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663481);
			RuntimeBinder.NativeMethodInfoPtr_GetArgumentType_Private_Type_ICSharpBinder_CSharpArgumentInfo_Expression_DynamicMetaObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663482);
			RuntimeBinder.NativeMethodInfoPtr_CreateArgumentArray_Private_Il2CppReferenceArray_1_ArgumentObject_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663483);
			RuntimeBinder.NativeMethodInfoPtr_PopulateSymbolTableWithPayloadInformation_Internal_Static_Void_ICSharpInvokeOrInvokeMemberBinder_Type_Il2CppReferenceArray_1_ArgumentObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663484);
			RuntimeBinder.NativeMethodInfoPtr_AddConversionsForArguments_Private_Static_Void_Il2CppReferenceArray_1_ArgumentObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663485);
			RuntimeBinder.NativeMethodInfoPtr_DispatchPayload_Internal_ExprWithArgs_ICSharpInvokeOrInvokeMemberBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663486);
			RuntimeBinder.NativeMethodInfoPtr_PopulateLocalScope_Private_Static_Il2CppReferenceArray_1_LocalVariableSymbol_ICSharpBinder_Scope_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663487);
			RuntimeBinder.NativeMethodInfoPtr_GenerateBoundLambda_Private_Static_ExprBoundLambda_Scope_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663488);
			RuntimeBinder.NativeMethodInfoPtr_CreateLocal_Private_Expr_Type_Boolean_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663489);
			RuntimeBinder.NativeMethodInfoPtr_CreateArgumentListEXPR_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663490);
			RuntimeBinder.NativeMethodInfoPtr_CreateArgumentEXPR_Private_Expr_ArgumentObject_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663491);
			RuntimeBinder.NativeMethodInfoPtr_CreateMemberGroupExpr_Private_Static_ExprMemberGroup_String_Il2CppReferenceArray_1_Type_Expr_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663492);
			RuntimeBinder.NativeMethodInfoPtr_CreateProperty_Private_Expr_SymWithType_Expr_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663493);
			RuntimeBinder.NativeMethodInfoPtr_CreateIndexer_Private_ExprWithArgs_SymWithType_Expr_Expr_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663494);
			RuntimeBinder.NativeMethodInfoPtr_CreateArray_Private_Expr_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663495);
			RuntimeBinder.NativeMethodInfoPtr_CreateField_Private_Expr_SymWithType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663496);
			RuntimeBinder.NativeMethodInfoPtr_CreateCallingObjectForCall_Private_Expr_ICSharpInvokeOrInvokeMemberBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663497);
			RuntimeBinder.NativeMethodInfoPtr_BindCall_Private_ExprWithArgs_ICSharpInvokeOrInvokeMemberBinder_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663498);
			RuntimeBinder.NativeMethodInfoPtr_BindWinRTEventAccessor_Private_ExprWithArgs_EventWithType_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663499);
			RuntimeBinder.NativeMethodInfoPtr_CheckForConditionalMethodError_Private_Static_Void_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663500);
			RuntimeBinder.NativeMethodInfoPtr_ReorderArgumentsForNamedAndOptional_Private_Void_Expr_ExprWithArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663501);
			RuntimeBinder.NativeMethodInfoPtr_StripNamedArgument_Private_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663502);
			RuntimeBinder.NativeMethodInfoPtr_StripNamedArguments_Private_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663503);
			RuntimeBinder.NativeMethodInfoPtr_BindUnaryOperation_Internal_Expr_CSharpUnaryOperationBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663504);
			RuntimeBinder.NativeMethodInfoPtr_BindBinaryOperation_Internal_Expr_CSharpBinaryOperationBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663505);
			RuntimeBinder.NativeMethodInfoPtr_GetOperatorKind_Private_Static_OperatorKind_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663506);
			RuntimeBinder.NativeMethodInfoPtr_GetOperatorKind_Private_Static_OperatorKind_ExpressionType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663507);
			RuntimeBinder.NativeMethodInfoPtr_BindProperty_Internal_Expr_ICSharpBinder_ArgumentObject_LocalVariableSymbol_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663508);
			RuntimeBinder.NativeMethodInfoPtr_BindImplicitConversion_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Type_Il2CppReferenceArray_1_LocalVariableSymbol_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663509);
			RuntimeBinder.NativeMethodInfoPtr_BindExplicitConversion_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Type_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663510);
			RuntimeBinder.NativeMethodInfoPtr_BindAssignment_Internal_Expr_ICSharpBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr, 100663511);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002218 File Offset: 0x00000418
		public RuntimeBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000AB60 File Offset: 0x00008D60
		public RuntimeBinder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeBinder>.NativeClassPtr))
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000AB74 File Offset: 0x00008D74
		// (set) Token: 0x06000159 RID: 345 RVA: 0x0000AB9F File Offset: 0x00008D9F
		public unsafe static Object s_bindLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RuntimeBinder.NativeFieldInfoPtr_s_bindLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeBinder.NativeFieldInfoPtr_s_bindLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600015A RID: 346 RVA: 0x0000ABB4 File Offset: 0x00008DB4
		// (set) Token: 0x0600015B RID: 347 RVA: 0x0000ABE6 File Offset: 0x00008DE6
		public ExpressionBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinder.NativeFieldInfoPtr__binder);
				return new ExpressionBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinder.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeFieldInfoPtr_s_bindLock;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_Boolean_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Expression_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_byref_DynamicMetaObject_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_BindCore_Private_Expression_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_byref_DynamicMetaObject_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_DeferBinding_Private_Boolean_ICSharpBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_DynamicMetaObject_Il2CppReferenceArray_1_LocalVariableSymbol_byref_DynamicMetaObject_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_CreateExpressionTreeFromResult_Private_Static_Expression_Il2CppReferenceArray_1_Expression_Scope_Expr_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_GetArgumentType_Private_Type_ICSharpBinder_CSharpArgumentInfo_Expression_DynamicMetaObject_Int32_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentArray_Private_Il2CppReferenceArray_1_ArgumentObject_ICSharpBinder_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSymbolTableWithPayloadInformation_Internal_Static_Void_ICSharpInvokeOrInvokeMemberBinder_Type_Il2CppReferenceArray_1_ArgumentObject_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_AddConversionsForArguments_Private_Static_Void_Il2CppReferenceArray_1_ArgumentObject_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_DispatchPayload_Internal_ExprWithArgs_ICSharpInvokeOrInvokeMemberBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_PopulateLocalScope_Private_Static_Il2CppReferenceArray_1_LocalVariableSymbol_ICSharpBinder_Scope_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBoundLambda_Private_Static_ExprBoundLambda_Scope_Expr_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_CreateLocal_Private_Expr_Type_Boolean_LocalVariableSymbol_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentListEXPR_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_Int32_Int32_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentEXPR_Private_Expr_ArgumentObject_LocalVariableSymbol_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_CreateMemberGroupExpr_Private_Static_ExprMemberGroup_String_Il2CppReferenceArray_1_Type_Expr_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_CreateProperty_Private_Expr_SymWithType_Expr_BindingFlag_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_CreateIndexer_Private_ExprWithArgs_SymWithType_Expr_Expr_BindingFlag_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_CreateArray_Private_Expr_Expr_Expr_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_CreateField_Private_Expr_SymWithType_Expr_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_CreateCallingObjectForCall_Private_Expr_ICSharpInvokeOrInvokeMemberBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_BindCall_Private_ExprWithArgs_ICSharpInvokeOrInvokeMemberBinder_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_BindWinRTEventAccessor_Private_ExprWithArgs_EventWithType_Expr_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_Boolean_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_CheckForConditionalMethodError_Private_Static_Void_ExprCall_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_ReorderArgumentsForNamedAndOptional_Private_Void_Expr_ExprWithArgs_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_StripNamedArgument_Private_Expr_Expr_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_StripNamedArguments_Private_Expr_Expr_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_BindUnaryOperation_Internal_Expr_CSharpUnaryOperationBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_BindBinaryOperation_Internal_Expr_CSharpBinaryOperationBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_GetOperatorKind_Private_Static_OperatorKind_ExpressionType_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_GetOperatorKind_Private_Static_OperatorKind_ExpressionType_Boolean_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_BindProperty_Internal_Expr_ICSharpBinder_ArgumentObject_LocalVariableSymbol_Expr_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_BindImplicitConversion_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Type_Il2CppReferenceArray_1_LocalVariableSymbol_Boolean_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_BindExplicitConversion_Internal_Expr_Il2CppReferenceArray_1_ArgumentObject_Type_Il2CppReferenceArray_1_LocalVariableSymbol_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_BindAssignment_Internal_Expr_ICSharpBinder_Il2CppReferenceArray_1_ArgumentObject_Il2CppReferenceArray_1_LocalVariableSymbol_0;
	}
}
