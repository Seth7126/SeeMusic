using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x0200036E RID: 878
	public class Expression : Object
	{
		// Token: 0x06002F7E RID: 12158 RVA: 0x000DEC5C File Offset: 0x000DCE5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676112, RefRangeEnd = 676114, XrefRangeStart = 676109, XrefRangeEnd = 676112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression(ExpressionType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Expression>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr__ctor_Public_Void_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000DECBC File Offset: 0x000DCEBC
		// Note: this type is marked as 'beforefieldinit'.
		static Expression()
		{
			Il2CppClassPointerStore<Expression>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets.Syntax", "Expression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression>.NativeClassPtr);
			Expression.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "type");
			Expression.NativeFieldInfoPtr_multiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "multiplier");
			Expression.NativeFieldInfoPtr_dataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "dataType");
			Expression.NativeFieldInfoPtr_combinator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "combinator");
			Expression.NativeFieldInfoPtr_subExpressions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "subExpressions");
			Expression.NativeFieldInfoPtr_keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "keyword");
			Expression.NativeMethodInfoPtr__ctor_Public_Void_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100668660);
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000022B4 File Offset: 0x000004B4
		public Expression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x000DED78 File Offset: 0x000DCF78
		// (set) Token: 0x06002F82 RID: 12162 RVA: 0x000DEDA0 File Offset: 0x000DCFA0
		public unsafe ExpressionType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x000DEDC4 File Offset: 0x000DCFC4
		// (set) Token: 0x06002F84 RID: 12164 RVA: 0x000DEDEC File Offset: 0x000DCFEC
		public unsafe ExpressionMultiplier multiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_multiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_multiplier)) = value;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06002F85 RID: 12165 RVA: 0x000DEE10 File Offset: 0x000DD010
		// (set) Token: 0x06002F86 RID: 12166 RVA: 0x000DEE38 File Offset: 0x000DD038
		public unsafe DataType dataType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_dataType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_dataType)) = value;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x000DEE5C File Offset: 0x000DD05C
		// (set) Token: 0x06002F88 RID: 12168 RVA: 0x000DEE84 File Offset: 0x000DD084
		public unsafe ExpressionCombinator combinator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_combinator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_combinator)) = value;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x000DEEA8 File Offset: 0x000DD0A8
		// (set) Token: 0x06002F8A RID: 12170 RVA: 0x000DEEDC File Offset: 0x000DD0DC
		public unsafe Il2CppReferenceArray<Expression> subExpressions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_subExpressions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_subExpressions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06002F8B RID: 12171 RVA: 0x000DEF04 File Offset: 0x000DD104
		// (set) Token: 0x06002F8C RID: 12172 RVA: 0x000DEF2D File Offset: 0x000DD12D
		public unsafe string keyword
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_keyword);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.NativeFieldInfoPtr_keyword), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040021B8 RID: 8632
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040021B9 RID: 8633
		private static readonly IntPtr NativeFieldInfoPtr_multiplier;

		// Token: 0x040021BA RID: 8634
		private static readonly IntPtr NativeFieldInfoPtr_dataType;

		// Token: 0x040021BB RID: 8635
		private static readonly IntPtr NativeFieldInfoPtr_combinator;

		// Token: 0x040021BC RID: 8636
		private static readonly IntPtr NativeFieldInfoPtr_subExpressions;

		// Token: 0x040021BD RID: 8637
		private static readonly IntPtr NativeFieldInfoPtr_keyword;

		// Token: 0x040021BE RID: 8638
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionType_0;
	}
}
