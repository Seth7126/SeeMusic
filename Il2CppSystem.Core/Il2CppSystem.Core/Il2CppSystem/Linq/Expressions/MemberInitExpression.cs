using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200010F RID: 271
	public sealed class MemberInitExpression : Expression
	{
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0003FCF4 File Offset: 0x0003DEF4
		public unsafe NewExpression NewExpression
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberInitExpression.NativeMethodInfoPtr_get_NewExpression_Public_get_NewExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr3) : null;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0003FD4C File Offset: 0x0003DF4C
		public unsafe ReadOnlyCollection<MemberBinding> Bindings
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberInitExpression.NativeMethodInfoPtr_get_Bindings_Public_get_ReadOnlyCollection_1_MemberBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<MemberBinding>>(intPtr3) : null;
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0003FDA4 File Offset: 0x0003DFA4
		// Note: this type is marked as 'beforefieldinit'.
		static MemberInitExpression()
		{
			Il2CppClassPointerStore<MemberInitExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "MemberInitExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberInitExpression>.NativeClassPtr);
			MemberInitExpression.NativeFieldInfoPtr_field_Private_NewExpression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInitExpression>.NativeClassPtr, "<NewExpression>k__BackingField");
			MemberInitExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInitExpression>.NativeClassPtr, "<Bindings>k__BackingField");
			MemberInitExpression.NativeMethodInfoPtr_get_NewExpression_Public_get_NewExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberInitExpression>.NativeClassPtr, 100664591);
			MemberInitExpression.NativeMethodInfoPtr_get_Bindings_Public_get_ReadOnlyCollection_1_MemberBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberInitExpression>.NativeClassPtr, 100664592);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public MemberInitExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0003FE24 File Offset: 0x0003E024
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x0003FE58 File Offset: 0x0003E058
		public unsafe NewExpression field_Private_NewExpression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInitExpression.NativeFieldInfoPtr_field_Private_NewExpression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInitExpression.NativeFieldInfoPtr_field_Private_NewExpression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x0003FE80 File Offset: 0x0003E080
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x0003FEB4 File Offset: 0x0003E0B4
		public unsafe ReadOnlyCollection<MemberBinding> field_Private_ReadOnlyCollection_1_MemberBinding_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInitExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<MemberBinding>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInitExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_NewExpression_0;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0;

		// Token: 0x0400074C RID: 1868
		private static readonly IntPtr NativeMethodInfoPtr_get_NewExpression_Public_get_NewExpression_0;

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeMethodInfoPtr_get_Bindings_Public_get_ReadOnlyCollection_1_MemberBinding_0;
	}
}
