using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000D0 RID: 208
	public class FullConditionalExpression : ConditionalExpression
	{
		// Token: 0x060006E7 RID: 1767 RVA: 0x0002E1FC File Offset: 0x0002C3FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856842, XrefRangeEnd = 856844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FullConditionalExpression(Expression test, Expression ifTrue, Expression ifFalse)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FullConditionalExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(test);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifTrue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifFalse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FullConditionalExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002E290 File Offset: 0x0002C490
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression GetFalse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FullConditionalExpression.NativeMethodInfoPtr_GetFalse_Internal_Virtual_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0002E2F4 File Offset: 0x0002C4F4
		// Note: this type is marked as 'beforefieldinit'.
		static FullConditionalExpression()
		{
			Il2CppClassPointerStore<FullConditionalExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "FullConditionalExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FullConditionalExpression>.NativeClassPtr);
			FullConditionalExpression.NativeFieldInfoPtr__false = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FullConditionalExpression>.NativeClassPtr, "_false");
			FullConditionalExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FullConditionalExpression>.NativeClassPtr, 100664132);
			FullConditionalExpression.NativeMethodInfoPtr_GetFalse_Internal_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FullConditionalExpression>.NativeClassPtr, 100664133);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0002E360 File Offset: 0x0002C560
		public FullConditionalExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x0002E36C File Offset: 0x0002C56C
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x0002E3A0 File Offset: 0x0002C5A0
		public unsafe Expression _false
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullConditionalExpression.NativeFieldInfoPtr__false);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FullConditionalExpression.NativeFieldInfoPtr__false), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeFieldInfoPtr__false;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_Expression_0;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeMethodInfoPtr_GetFalse_Internal_Virtual_Expression_0;
	}
}
