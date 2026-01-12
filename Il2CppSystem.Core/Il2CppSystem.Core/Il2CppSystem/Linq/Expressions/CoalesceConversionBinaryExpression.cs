using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000099 RID: 153
	public sealed class CoalesceConversionBinaryExpression : BinaryExpression
	{
		// Token: 0x060004BC RID: 1212 RVA: 0x0001F828 File Offset: 0x0001DA28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851364, XrefRangeEnd = 851366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoalesceConversionBinaryExpression(Expression left, Expression right, LambdaExpression conversion)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoalesceConversionBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_LambdaExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001F8BC File Offset: 0x0001DABC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override LambdaExpression GetConversion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoalesceConversionBinaryExpression.NativeMethodInfoPtr_GetConversion_Internal_Virtual_LambdaExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr3) : null;
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0001F914 File Offset: 0x0001DB14
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoalesceConversionBinaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0001F964 File Offset: 0x0001DB64
		public unsafe override Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoalesceConversionBinaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001F9BC File Offset: 0x0001DBBC
		// Note: this type is marked as 'beforefieldinit'.
		static CoalesceConversionBinaryExpression()
		{
			Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "CoalesceConversionBinaryExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr);
			CoalesceConversionBinaryExpression.NativeFieldInfoPtr__conversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr, "_conversion");
			CoalesceConversionBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr, 100663773);
			CoalesceConversionBinaryExpression.NativeMethodInfoPtr_GetConversion_Internal_Virtual_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr, 100663774);
			CoalesceConversionBinaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr, 100663775);
			CoalesceConversionBinaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoalesceConversionBinaryExpression>.NativeClassPtr, 100663776);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001F640 File Offset: 0x0001D840
		public CoalesceConversionBinaryExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001FA50 File Offset: 0x0001DC50
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0001FA84 File Offset: 0x0001DC84
		public unsafe LambdaExpression _conversion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoalesceConversionBinaryExpression.NativeFieldInfoPtr__conversion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoalesceConversionBinaryExpression.NativeFieldInfoPtr__conversion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeFieldInfoPtr__conversion;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_LambdaExpression_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr_GetConversion_Internal_Virtual_LambdaExpression_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}
