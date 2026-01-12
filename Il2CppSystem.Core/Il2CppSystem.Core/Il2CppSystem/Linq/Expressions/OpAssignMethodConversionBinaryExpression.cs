using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200009A RID: 154
	public sealed class OpAssignMethodConversionBinaryExpression : MethodBinaryExpression
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x0001FAAC File Offset: 0x0001DCAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851366, XrefRangeEnd = 851370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OpAssignMethodConversionBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type, MethodInfo method, LambdaExpression conversion)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OpAssignMethodConversionBinaryExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpAssignMethodConversionBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Expression_Type_MethodInfo_LambdaExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001FB84 File Offset: 0x0001DD84
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override LambdaExpression GetConversion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpAssignMethodConversionBinaryExpression.NativeMethodInfoPtr_GetConversion_Internal_Virtual_LambdaExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr3) : null;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001FBDC File Offset: 0x0001DDDC
		// Note: this type is marked as 'beforefieldinit'.
		static OpAssignMethodConversionBinaryExpression()
		{
			Il2CppClassPointerStore<OpAssignMethodConversionBinaryExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "OpAssignMethodConversionBinaryExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OpAssignMethodConversionBinaryExpression>.NativeClassPtr);
			OpAssignMethodConversionBinaryExpression.NativeFieldInfoPtr__conversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpAssignMethodConversionBinaryExpression>.NativeClassPtr, "_conversion");
			OpAssignMethodConversionBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Expression_Type_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpAssignMethodConversionBinaryExpression>.NativeClassPtr, 100663777);
			OpAssignMethodConversionBinaryExpression.NativeMethodInfoPtr_GetConversion_Internal_Virtual_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpAssignMethodConversionBinaryExpression>.NativeClassPtr, 100663778);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001FC48 File Offset: 0x0001DE48
		public OpAssignMethodConversionBinaryExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001FC54 File Offset: 0x0001DE54
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001FC88 File Offset: 0x0001DE88
		public unsafe LambdaExpression _conversion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpAssignMethodConversionBinaryExpression.NativeFieldInfoPtr__conversion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpAssignMethodConversionBinaryExpression.NativeFieldInfoPtr__conversion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr__conversion;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Expression_Type_MethodInfo_LambdaExpression_0;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_GetConversion_Internal_Virtual_LambdaExpression_0;
	}
}
