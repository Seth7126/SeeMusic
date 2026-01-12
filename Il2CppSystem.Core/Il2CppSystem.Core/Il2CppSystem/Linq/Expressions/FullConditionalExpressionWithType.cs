using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000D1 RID: 209
	public sealed class FullConditionalExpressionWithType : FullConditionalExpression
	{
		// Token: 0x060006ED RID: 1773 RVA: 0x0002E3C8 File Offset: 0x0002C5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856844, XrefRangeEnd = 856847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FullConditionalExpressionWithType(Expression test, Expression ifTrue, Expression ifFalse, Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FullConditionalExpressionWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(test);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifTrue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifFalse);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FullConditionalExpressionWithType.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_Expression_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0002E474 File Offset: 0x0002C674
		public unsafe override Type Type
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FullConditionalExpressionWithType.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0002E4CC File Offset: 0x0002C6CC
		// Note: this type is marked as 'beforefieldinit'.
		static FullConditionalExpressionWithType()
		{
			Il2CppClassPointerStore<FullConditionalExpressionWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "FullConditionalExpressionWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FullConditionalExpressionWithType>.NativeClassPtr);
			FullConditionalExpressionWithType.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FullConditionalExpressionWithType>.NativeClassPtr, "<Type>k__BackingField");
			FullConditionalExpressionWithType.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FullConditionalExpressionWithType>.NativeClassPtr, 100664134);
			FullConditionalExpressionWithType.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FullConditionalExpressionWithType>.NativeClassPtr, 100664135);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0002E538 File Offset: 0x0002C738
		public FullConditionalExpressionWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0002E544 File Offset: 0x0002C744
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0002E578 File Offset: 0x0002C778
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullConditionalExpressionWithType.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullConditionalExpressionWithType.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_Expression_Type_0;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}
