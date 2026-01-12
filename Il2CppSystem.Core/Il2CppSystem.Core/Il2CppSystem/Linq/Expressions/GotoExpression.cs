using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000F0 RID: 240
	public sealed class GotoExpression : Expression
	{
		// Token: 0x06000888 RID: 2184 RVA: 0x00039470 File Offset: 0x00037670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859189, RefRangeEnd = 859190, XrefRangeStart = 859182, XrefRangeEnd = 859189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GotoExpression(GotoExpressionKind kind, LabelTarget target, Expression value, Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr__ctor_Internal_Void_GotoExpressionKind_LabelTarget_Expression_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00039518 File Offset: 0x00037718
		public unsafe override Type Type
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00039570 File Offset: 0x00037770
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x000395C0 File Offset: 0x000377C0
		public unsafe Expression Value
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr_get_Value_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00039618 File Offset: 0x00037818
		public unsafe LabelTarget Target
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr_get_Target_Public_get_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr3) : null;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00039670 File Offset: 0x00037870
		public unsafe GotoExpressionKind Kind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr_get_Kind_Public_get_GotoExpressionKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x000396C0 File Offset: 0x000378C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859190, XrefRangeEnd = 859191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression Accept(ExpressionVisitor visitor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00039730 File Offset: 0x00037930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859191, XrefRangeEnd = 859192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GotoExpression Update(LabelTarget target, Expression value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoExpression.NativeMethodInfoPtr_Update_Public_GotoExpression_LabelTarget_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoExpression>(intPtr3) : null;
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x000397B8 File Offset: 0x000379B8
		// Note: this type is marked as 'beforefieldinit'.
		static GotoExpression()
		{
			Il2CppClassPointerStore<GotoExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "GotoExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr);
			GotoExpression.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, "<Type>k__BackingField");
			GotoExpression.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, "<Value>k__BackingField");
			GotoExpression.NativeFieldInfoPtr_field_Private_LabelTarget_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, "<Target>k__BackingField");
			GotoExpression.NativeFieldInfoPtr_field_Private_GotoExpressionKind_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, "<Kind>k__BackingField");
			GotoExpression.NativeMethodInfoPtr__ctor_Internal_Void_GotoExpressionKind_LabelTarget_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664439);
			GotoExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664440);
			GotoExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664441);
			GotoExpression.NativeMethodInfoPtr_get_Value_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664442);
			GotoExpression.NativeMethodInfoPtr_get_Target_Public_get_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664443);
			GotoExpression.NativeMethodInfoPtr_get_Kind_Public_get_GotoExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664444);
			GotoExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664445);
			GotoExpression.NativeMethodInfoPtr_Update_Public_GotoExpression_LabelTarget_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoExpression>.NativeClassPtr, 100664446);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public GotoExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x000398D8 File Offset: 0x00037AD8
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x0003990C File Offset: 0x00037B0C
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00039934 File Offset: 0x00037B34
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00039968 File Offset: 0x00037B68
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00039990 File Offset: 0x00037B90
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x000399C4 File Offset: 0x00037BC4
		public unsafe LabelTarget field_Private_LabelTarget_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_LabelTarget_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_LabelTarget_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x000399EC File Offset: 0x00037BEC
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00039A14 File Offset: 0x00037C14
		public unsafe GotoExpressionKind field_Private_GotoExpressionKind_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_GotoExpressionKind_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoExpression.NativeFieldInfoPtr_field_Private_GotoExpressionKind_0)) = value;
			}
		}

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LabelTarget_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GotoExpressionKind_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_GotoExpressionKind_LabelTarget_Expression_Type_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Expression_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_get_Target_Public_get_LabelTarget_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr_get_Kind_Public_get_GotoExpressionKind_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_GotoExpression_LabelTarget_Expression_0;
	}
}
