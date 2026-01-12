using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000CA RID: 202
	public sealed class CatchBlock : Object
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x0002D444 File Offset: 0x0002B644
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856753, RefRangeEnd = 856754, XrefRangeStart = 856748, XrefRangeEnd = 856753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CatchBlock(Type test, ParameterExpression variable, Expression body, Expression filter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(test);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(variable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatchBlock.NativeMethodInfoPtr__ctor_Internal_Void_Type_ParameterExpression_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0002D4F0 File Offset: 0x0002B6F0
		public unsafe ParameterExpression Variable
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatchBlock.NativeMethodInfoPtr_get_Variable_Public_get_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0002D548 File Offset: 0x0002B748
		public unsafe Type Test
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatchBlock.NativeMethodInfoPtr_get_Test_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0002D5A0 File Offset: 0x0002B7A0
		public unsafe Expression Body
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatchBlock.NativeMethodInfoPtr_get_Body_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0002D5F8 File Offset: 0x0002B7F8
		public unsafe Expression Filter
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatchBlock.NativeMethodInfoPtr_get_Filter_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0002D650 File Offset: 0x0002B850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856754, XrefRangeEnd = 856759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatchBlock.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0002D69C File Offset: 0x0002B89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856759, XrefRangeEnd = 856764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CatchBlock Update(ParameterExpression variable, Expression filter, Expression body)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CatchBlock.NativeMethodInfoPtr_Update_Public_CatchBlock_ParameterExpression_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CatchBlock>(intPtr3) : null;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0002D73C File Offset: 0x0002B93C
		// Note: this type is marked as 'beforefieldinit'.
		static CatchBlock()
		{
			Il2CppClassPointerStore<CatchBlock>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "CatchBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr);
			CatchBlock.NativeFieldInfoPtr_field_Private_ParameterExpression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, "<Variable>k__BackingField");
			CatchBlock.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, "<Test>k__BackingField");
			CatchBlock.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, "<Body>k__BackingField");
			CatchBlock.NativeFieldInfoPtr_field_Private_Expression_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, "<Filter>k__BackingField");
			CatchBlock.NativeMethodInfoPtr__ctor_Internal_Void_Type_ParameterExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, 100664112);
			CatchBlock.NativeMethodInfoPtr_get_Variable_Public_get_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, 100664113);
			CatchBlock.NativeMethodInfoPtr_get_Test_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, 100664114);
			CatchBlock.NativeMethodInfoPtr_get_Body_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, 100664115);
			CatchBlock.NativeMethodInfoPtr_get_Filter_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, 100664116);
			CatchBlock.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, 100664117);
			CatchBlock.NativeMethodInfoPtr_Update_Public_CatchBlock_ParameterExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CatchBlock>.NativeClassPtr, 100664118);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00002075 File Offset: 0x00000275
		public CatchBlock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0002D848 File Offset: 0x0002BA48
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0002D87C File Offset: 0x0002BA7C
		public unsafe ParameterExpression field_Private_ParameterExpression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_ParameterExpression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_ParameterExpression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0002D8A4 File Offset: 0x0002BAA4
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0002D8D8 File Offset: 0x0002BAD8
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0002D900 File Offset: 0x0002BB00
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0002D934 File Offset: 0x0002BB34
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0002D95C File Offset: 0x0002BB5C
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0002D990 File Offset: 0x0002BB90
		public unsafe Expression field_Private_Expression_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_Expression_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CatchBlock.NativeFieldInfoPtr_field_Private_Expression_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ParameterExpression_0;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_1;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_ParameterExpression_Expression_Expression_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_get_Variable_Public_get_ParameterExpression_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_get_Test_Public_get_Type_0;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeMethodInfoPtr_get_Body_Public_get_Expression_0;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_get_Filter_Public_get_Expression_0;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_CatchBlock_ParameterExpression_Expression_Expression_0;
	}
}
