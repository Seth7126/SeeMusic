using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000DB RID: 219
	public class DynamicExpression2 : DynamicExpression
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x00030464 File Offset: 0x0002E664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857058, XrefRangeEnd = 857061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicExpression2(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicExpression2.NativeMethodInfoPtr__ctor_Internal_Void_Type_CallSiteBinder_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00030510 File Offset: 0x0002E710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857061, XrefRangeEnd = 857064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe virtual Expression System_Linq_Expressions_IArgumentProvider_GetArgument(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicExpression2.NativeMethodInfoPtr_System_Linq_Expressions_IArgumentProvider_GetArgument_Private_Virtual_Final_New_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00030578 File Offset: 0x0002E778
		public new unsafe virtual int System.Linq.Expressions.IArgumentProvider.ArgumentCount
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicExpression2.NativeMethodInfoPtr_System_Linq_Expressions_IArgumentProvider_get_ArgumentCount_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000305C8 File Offset: 0x0002E7C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ReadOnlyCollection<Expression> GetOrMakeArguments()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicExpression2.NativeMethodInfoPtr_GetOrMakeArguments_Internal_Virtual_ReadOnlyCollection_1_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr3) : null;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0003062C File Offset: 0x0002E82C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857064, XrefRangeEnd = 857065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicExpression Rewrite(Il2CppReferenceArray<Expression> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicExpression2.NativeMethodInfoPtr_Rewrite_Internal_Virtual_DynamicExpression_Il2CppReferenceArray_1_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicExpression>(intPtr3) : null;
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000306A4 File Offset: 0x0002E8A4
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicExpression2()
		{
			Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "DynamicExpression2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr);
			DynamicExpression2.NativeFieldInfoPtr__arg0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr, "_arg0");
			DynamicExpression2.NativeFieldInfoPtr__arg1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr, "_arg1");
			DynamicExpression2.NativeMethodInfoPtr__ctor_Internal_Void_Type_CallSiteBinder_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr, 100664183);
			DynamicExpression2.NativeMethodInfoPtr_System_Linq_Expressions_IArgumentProvider_GetArgument_Private_Virtual_Final_New_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr, 100664184);
			DynamicExpression2.NativeMethodInfoPtr_System_Linq_Expressions_IArgumentProvider_get_ArgumentCount_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr, 100664185);
			DynamicExpression2.NativeMethodInfoPtr_GetOrMakeArguments_Internal_Virtual_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr, 100664186);
			DynamicExpression2.NativeMethodInfoPtr_Rewrite_Internal_Virtual_DynamicExpression_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicExpression2>.NativeClassPtr, 100664187);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0002FD20 File Offset: 0x0002DF20
		public DynamicExpression2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00030760 File Offset: 0x0002E960
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x00030794 File Offset: 0x0002E994
		public unsafe Object _arg0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicExpression2.NativeFieldInfoPtr__arg0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicExpression2.NativeFieldInfoPtr__arg0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x000307BC File Offset: 0x0002E9BC
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x000307F0 File Offset: 0x0002E9F0
		public unsafe Expression _arg1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicExpression2.NativeFieldInfoPtr__arg1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicExpression2.NativeFieldInfoPtr__arg1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeFieldInfoPtr__arg0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr__arg1;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_CallSiteBinder_Expression_Expression_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_System_Linq_Expressions_IArgumentProvider_GetArgument_Private_Virtual_Final_New_Expression_Int32_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_System_Linq_Expressions_IArgumentProvider_get_ArgumentCount_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_GetOrMakeArguments_Internal_Virtual_ReadOnlyCollection_1_Expression_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_Rewrite_Internal_Virtual_DynamicExpression_Il2CppReferenceArray_1_Expression_0;
	}
}
