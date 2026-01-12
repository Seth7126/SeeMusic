using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000EA RID: 234
	public class ExpressionVisitor : Object
	{
		// Token: 0x06000860 RID: 2144 RVA: 0x0003802C File Offset: 0x0003622C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionVisitor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00038078 File Offset: 0x00036278
		[CallerCount(0)]
		public unsafe virtual Expression Visit(Expression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_Visit_Public_Virtual_New_Expression_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x000380F0 File Offset: 0x000362F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859018, RefRangeEnd = 859019, XrefRangeStart = 858990, XrefRangeEnd = 859018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadOnlyCollection<Expression> Visit(ReadOnlyCollection<Expression> nodes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.NativeMethodInfoPtr_Visit_Public_ReadOnlyCollection_1_Expression_ReadOnlyCollection_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00038160 File Offset: 0x00036360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859019, XrefRangeEnd = 859020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Expression> VisitArguments(IArgumentProvider nodes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.NativeMethodInfoPtr_VisitArguments_Private_Il2CppReferenceArray_1_Expression_IArgumentProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x000381D0 File Offset: 0x000363D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859021, RefRangeEnd = 859022, XrefRangeStart = 859020, XrefRangeEnd = 859021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<ParameterExpression> VisitParameters(IParameterProvider nodes, string callerName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(callerName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.NativeMethodInfoPtr_VisitParameters_Private_Il2CppReferenceArray_1_ParameterExpression_IParameterProvider_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterExpression>>(intPtr3) : null;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00038258 File Offset: 0x00036458
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859034, RefRangeEnd = 859035, XrefRangeStart = 859022, XrefRangeEnd = 859034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlyCollection<T> Visit<T>(ReadOnlyCollection<T> nodes, Func<T, T> elementVisitor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementVisitor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.MethodInfoStoreGeneric_Visit_Public_Static_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_Func_2_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<T>>(intPtr3) : null;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000382D0 File Offset: 0x000364D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 859040, RefRangeEnd = 859043, XrefRangeStart = 859035, XrefRangeEnd = 859040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T VisitAndConvert<T>(T node, string callerName) where T : Expression
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = node;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref node;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(callerName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.MethodInfoStoreGeneric_VisitAndConvert_Public_T_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0003838C File Offset: 0x0003658C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859056, RefRangeEnd = 859057, XrefRangeStart = 859043, XrefRangeEnd = 859056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadOnlyCollection<T> VisitAndConvert<T>(ReadOnlyCollection<T> nodes, string callerName) where T : Expression
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(callerName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.MethodInfoStoreGeneric_VisitAndConvert_Public_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<T>>(intPtr3) : null;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00038414 File Offset: 0x00036614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859057, XrefRangeEnd = 859066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitBinary(BinaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitBinary_FamOrAssem_Virtual_New_Expression_BinaryExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0003848C File Offset: 0x0003668C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859072, RefRangeEnd = 859073, XrefRangeStart = 859066, XrefRangeEnd = 859072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitBlock(BlockExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_New_Expression_BlockExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00038504 File Offset: 0x00036704
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859077, RefRangeEnd = 859078, XrefRangeStart = 859073, XrefRangeEnd = 859077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitConditional(ConditionalExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitConditional_FamOrAssem_Virtual_New_Expression_ConditionalExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0003857C File Offset: 0x0003677C
		[CallerCount(0)]
		public unsafe virtual Expression VisitConstant(ConstantExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitConstant_FamOrAssem_Virtual_New_Expression_ConstantExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x000385F4 File Offset: 0x000367F4
		[CallerCount(0)]
		public unsafe virtual Expression VisitDefault(DefaultExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitDefault_FamOrAssem_Virtual_New_Expression_DefaultExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0003866C File Offset: 0x0003686C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitExtension(Expression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitExtension_FamOrAssem_Virtual_New_Expression_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x000386E4 File Offset: 0x000368E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859078, XrefRangeEnd = 859082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitGoto(GotoExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitGoto_FamOrAssem_Virtual_New_Expression_GotoExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0003875C File Offset: 0x0003695C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859082, XrefRangeEnd = 859083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitInvocation(InvocationExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitInvocation_FamOrAssem_Virtual_New_Expression_InvocationExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x000387D4 File Offset: 0x000369D4
		[CallerCount(0)]
		public unsafe virtual LabelTarget VisitLabelTarget(LabelTarget node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitLabelTarget_Protected_Virtual_New_LabelTarget_LabelTarget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr3) : null;
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0003884C File Offset: 0x00036A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859083, XrefRangeEnd = 859087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitLabel(LabelExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitLabel_FamOrAssem_Virtual_New_Expression_LabelExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x000388C4 File Offset: 0x00036AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859087, XrefRangeEnd = 859090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitLambda<T>(Expression<T> node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_New_Expression_Expression_1_T_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0003893C File Offset: 0x00036B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859090, XrefRangeEnd = 859094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitLoop(LoopExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitLoop_FamOrAssem_Virtual_New_Expression_LoopExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x000389B4 File Offset: 0x00036BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859094, XrefRangeEnd = 859098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitMember(MemberExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitMember_FamOrAssem_Virtual_New_Expression_MemberExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00038A2C File Offset: 0x00036C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859098, XrefRangeEnd = 859099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitIndex(IndexExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitIndex_FamOrAssem_Virtual_New_Expression_IndexExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00038AA4 File Offset: 0x00036CA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859099, XrefRangeEnd = 859100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitMethodCall(MethodCallExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitMethodCall_FamOrAssem_Virtual_New_Expression_MethodCallExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00038B1C File Offset: 0x00036D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859100, XrefRangeEnd = 859111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitNewArray(NewArrayExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitNewArray_FamOrAssem_Virtual_New_Expression_NewArrayExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00038B94 File Offset: 0x00036D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859111, XrefRangeEnd = 859122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitNew(NewExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitNew_FamOrAssem_Virtual_New_Expression_NewExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00038C0C File Offset: 0x00036E0C
		[CallerCount(0)]
		public unsafe virtual Expression VisitParameter(ParameterExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_New_Expression_ParameterExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00038C84 File Offset: 0x00036E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859122, XrefRangeEnd = 859131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual CatchBlock VisitCatchBlock(CatchBlock node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_New_CatchBlock_CatchBlock_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CatchBlock>(intPtr3) : null;
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00038CFC File Offset: 0x00036EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859131, XrefRangeEnd = 859145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitTry(TryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitTry_FamOrAssem_Virtual_New_Expression_TryExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00038D74 File Offset: 0x00036F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859145, XrefRangeEnd = 859149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitTypeBinary(TypeBinaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitTypeBinary_FamOrAssem_Virtual_New_Expression_TypeBinaryExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00038DEC File Offset: 0x00036FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859149, XrefRangeEnd = 859159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitUnary(UnaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitUnary_FamOrAssem_Virtual_New_Expression_UnaryExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00038E64 File Offset: 0x00037064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859159, XrefRangeEnd = 859164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression ValidateUnary(UnaryExpression before, UnaryExpression after)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(before);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(after);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.NativeMethodInfoPtr_ValidateUnary_Private_Static_UnaryExpression_UnaryExpression_UnaryExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00038EDC File Offset: 0x000370DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859173, RefRangeEnd = 859174, XrefRangeStart = 859164, XrefRangeEnd = 859173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ValidateBinary(BinaryExpression before, BinaryExpression after)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(before);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(after);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.NativeMethodInfoPtr_ValidateBinary_Private_Static_BinaryExpression_BinaryExpression_BinaryExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00038F54 File Offset: 0x00037154
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 859177, RefRangeEnd = 859181, XrefRangeStart = 859174, XrefRangeEnd = 859177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateChildType(Type before, Type after, string methodName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(before);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(after);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitor.NativeMethodInfoPtr_ValidateChildType_Private_Static_Void_Type_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00038FD0 File Offset: 0x000371D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859181, XrefRangeEnd = 859182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitDynamic(DynamicExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionVisitor.NativeMethodInfoPtr_VisitDynamic_FamOrAssem_Virtual_New_Expression_DynamicExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00039048 File Offset: 0x00037248
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionVisitor()
		{
			Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ExpressionVisitor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr);
			ExpressionVisitor.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664405);
			ExpressionVisitor.NativeMethodInfoPtr_Visit_Public_Virtual_New_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664406);
			ExpressionVisitor.NativeMethodInfoPtr_Visit_Public_ReadOnlyCollection_1_Expression_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664407);
			ExpressionVisitor.NativeMethodInfoPtr_VisitArguments_Private_Il2CppReferenceArray_1_Expression_IArgumentProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664408);
			ExpressionVisitor.NativeMethodInfoPtr_VisitParameters_Private_Il2CppReferenceArray_1_ParameterExpression_IParameterProvider_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664409);
			ExpressionVisitor.NativeMethodInfoPtr_Visit_Public_Static_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_Func_2_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664410);
			ExpressionVisitor.NativeMethodInfoPtr_VisitAndConvert_Public_T_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664411);
			ExpressionVisitor.NativeMethodInfoPtr_VisitAndConvert_Public_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664412);
			ExpressionVisitor.NativeMethodInfoPtr_VisitBinary_FamOrAssem_Virtual_New_Expression_BinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664413);
			ExpressionVisitor.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_New_Expression_BlockExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664414);
			ExpressionVisitor.NativeMethodInfoPtr_VisitConditional_FamOrAssem_Virtual_New_Expression_ConditionalExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664415);
			ExpressionVisitor.NativeMethodInfoPtr_VisitConstant_FamOrAssem_Virtual_New_Expression_ConstantExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664416);
			ExpressionVisitor.NativeMethodInfoPtr_VisitDefault_FamOrAssem_Virtual_New_Expression_DefaultExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664417);
			ExpressionVisitor.NativeMethodInfoPtr_VisitExtension_FamOrAssem_Virtual_New_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664418);
			ExpressionVisitor.NativeMethodInfoPtr_VisitGoto_FamOrAssem_Virtual_New_Expression_GotoExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664419);
			ExpressionVisitor.NativeMethodInfoPtr_VisitInvocation_FamOrAssem_Virtual_New_Expression_InvocationExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664420);
			ExpressionVisitor.NativeMethodInfoPtr_VisitLabelTarget_Protected_Virtual_New_LabelTarget_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664421);
			ExpressionVisitor.NativeMethodInfoPtr_VisitLabel_FamOrAssem_Virtual_New_Expression_LabelExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664422);
			ExpressionVisitor.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_New_Expression_Expression_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664423);
			ExpressionVisitor.NativeMethodInfoPtr_VisitLoop_FamOrAssem_Virtual_New_Expression_LoopExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664424);
			ExpressionVisitor.NativeMethodInfoPtr_VisitMember_FamOrAssem_Virtual_New_Expression_MemberExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664425);
			ExpressionVisitor.NativeMethodInfoPtr_VisitIndex_FamOrAssem_Virtual_New_Expression_IndexExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664426);
			ExpressionVisitor.NativeMethodInfoPtr_VisitMethodCall_FamOrAssem_Virtual_New_Expression_MethodCallExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664427);
			ExpressionVisitor.NativeMethodInfoPtr_VisitNewArray_FamOrAssem_Virtual_New_Expression_NewArrayExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664428);
			ExpressionVisitor.NativeMethodInfoPtr_VisitNew_FamOrAssem_Virtual_New_Expression_NewExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664429);
			ExpressionVisitor.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_New_Expression_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664430);
			ExpressionVisitor.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_New_CatchBlock_CatchBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664431);
			ExpressionVisitor.NativeMethodInfoPtr_VisitTry_FamOrAssem_Virtual_New_Expression_TryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664432);
			ExpressionVisitor.NativeMethodInfoPtr_VisitTypeBinary_FamOrAssem_Virtual_New_Expression_TypeBinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664433);
			ExpressionVisitor.NativeMethodInfoPtr_VisitUnary_FamOrAssem_Virtual_New_Expression_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664434);
			ExpressionVisitor.NativeMethodInfoPtr_ValidateUnary_Private_Static_UnaryExpression_UnaryExpression_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664435);
			ExpressionVisitor.NativeMethodInfoPtr_ValidateBinary_Private_Static_BinaryExpression_BinaryExpression_BinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664436);
			ExpressionVisitor.NativeMethodInfoPtr_ValidateChildType_Private_Static_Void_Type_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664437);
			ExpressionVisitor.NativeMethodInfoPtr_VisitDynamic_FamOrAssem_Virtual_New_Expression_DynamicExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr, 100664438);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00002075 File Offset: 0x00000275
		public ExpressionVisitor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000651 RID: 1617
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000652 RID: 1618
		private static readonly IntPtr NativeMethodInfoPtr_Visit_Public_Virtual_New_Expression_Expression_0;

		// Token: 0x04000653 RID: 1619
		private static readonly IntPtr NativeMethodInfoPtr_Visit_Public_ReadOnlyCollection_1_Expression_ReadOnlyCollection_1_Expression_0;

		// Token: 0x04000654 RID: 1620
		private static readonly IntPtr NativeMethodInfoPtr_VisitArguments_Private_Il2CppReferenceArray_1_Expression_IArgumentProvider_0;

		// Token: 0x04000655 RID: 1621
		private static readonly IntPtr NativeMethodInfoPtr_VisitParameters_Private_Il2CppReferenceArray_1_ParameterExpression_IParameterProvider_String_0;

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeMethodInfoPtr_Visit_Public_Static_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_Func_2_T_T_0;

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeMethodInfoPtr_VisitAndConvert_Public_T_T_String_0;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeMethodInfoPtr_VisitAndConvert_Public_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_String_0;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeMethodInfoPtr_VisitBinary_FamOrAssem_Virtual_New_Expression_BinaryExpression_0;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_New_Expression_BlockExpression_0;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeMethodInfoPtr_VisitConditional_FamOrAssem_Virtual_New_Expression_ConditionalExpression_0;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeMethodInfoPtr_VisitConstant_FamOrAssem_Virtual_New_Expression_ConstantExpression_0;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeMethodInfoPtr_VisitDefault_FamOrAssem_Virtual_New_Expression_DefaultExpression_0;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeMethodInfoPtr_VisitExtension_FamOrAssem_Virtual_New_Expression_Expression_0;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeMethodInfoPtr_VisitGoto_FamOrAssem_Virtual_New_Expression_GotoExpression_0;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeMethodInfoPtr_VisitInvocation_FamOrAssem_Virtual_New_Expression_InvocationExpression_0;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeMethodInfoPtr_VisitLabelTarget_Protected_Virtual_New_LabelTarget_LabelTarget_0;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeMethodInfoPtr_VisitLabel_FamOrAssem_Virtual_New_Expression_LabelExpression_0;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_New_Expression_Expression_1_T_0;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeMethodInfoPtr_VisitLoop_FamOrAssem_Virtual_New_Expression_LoopExpression_0;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeMethodInfoPtr_VisitMember_FamOrAssem_Virtual_New_Expression_MemberExpression_0;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr_VisitIndex_FamOrAssem_Virtual_New_Expression_IndexExpression_0;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_VisitMethodCall_FamOrAssem_Virtual_New_Expression_MethodCallExpression_0;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeMethodInfoPtr_VisitNewArray_FamOrAssem_Virtual_New_Expression_NewArrayExpression_0;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeMethodInfoPtr_VisitNew_FamOrAssem_Virtual_New_Expression_NewExpression_0;

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_New_Expression_ParameterExpression_0;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_New_CatchBlock_CatchBlock_0;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeMethodInfoPtr_VisitTry_FamOrAssem_Virtual_New_Expression_TryExpression_0;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeMethodInfoPtr_VisitTypeBinary_FamOrAssem_Virtual_New_Expression_TypeBinaryExpression_0;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr_VisitUnary_FamOrAssem_Virtual_New_Expression_UnaryExpression_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr_ValidateUnary_Private_Static_UnaryExpression_UnaryExpression_UnaryExpression_0;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeMethodInfoPtr_ValidateBinary_Private_Static_BinaryExpression_BinaryExpression_BinaryExpression_0;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeMethodInfoPtr_ValidateChildType_Private_Static_Void_Type_Type_String_0;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeMethodInfoPtr_VisitDynamic_FamOrAssem_Virtual_New_Expression_DynamicExpression_0;

		// Token: 0x020000EB RID: 235
		private sealed class MethodInfoStoreGeneric_Visit_Public_Static_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_Func_2_T_T_0<T>
		{
			// Token: 0x04000673 RID: 1651
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionVisitor.NativeMethodInfoPtr_Visit_Public_Static_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_Func_2_T_T_0, Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000EC RID: 236
		private sealed class MethodInfoStoreGeneric_VisitAndConvert_Public_T_T_String_0<T>
		{
			// Token: 0x04000674 RID: 1652
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionVisitor.NativeMethodInfoPtr_VisitAndConvert_Public_T_T_String_0, Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000ED RID: 237
		private sealed class MethodInfoStoreGeneric_VisitAndConvert_Public_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_String_0<T>
		{
			// Token: 0x04000675 RID: 1653
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionVisitor.NativeMethodInfoPtr_VisitAndConvert_Public_ReadOnlyCollection_1_T_ReadOnlyCollection_1_T_String_0, Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000EE RID: 238
		private sealed class MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_New_Expression_Expression_1_T_0<T>
		{
			// Token: 0x04000676 RID: 1654
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionVisitor.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_New_Expression_Expression_1_T_0, Il2CppClassPointerStore<ExpressionVisitor>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
