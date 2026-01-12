using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000107 RID: 263
	public sealed class ListInitExpression : Expression
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0003E9A0 File Offset: 0x0003CBA0
		public unsafe NewExpression NewExpression
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListInitExpression.NativeMethodInfoPtr_get_NewExpression_Public_get_NewExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr3) : null;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x0003E9F8 File Offset: 0x0003CBF8
		public unsafe ReadOnlyCollection<ElementInit> Initializers
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListInitExpression.NativeMethodInfoPtr_get_Initializers_Public_get_ReadOnlyCollection_1_ElementInit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ElementInit>>(intPtr3) : null;
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0003EA50 File Offset: 0x0003CC50
		// Note: this type is marked as 'beforefieldinit'.
		static ListInitExpression()
		{
			Il2CppClassPointerStore<ListInitExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ListInitExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListInitExpression>.NativeClassPtr);
			ListInitExpression.NativeFieldInfoPtr_field_Private_NewExpression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListInitExpression>.NativeClassPtr, "<NewExpression>k__BackingField");
			ListInitExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListInitExpression>.NativeClassPtr, "<Initializers>k__BackingField");
			ListInitExpression.NativeMethodInfoPtr_get_NewExpression_Public_get_NewExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListInitExpression>.NativeClassPtr, 100664563);
			ListInitExpression.NativeMethodInfoPtr_get_Initializers_Public_get_ReadOnlyCollection_1_ElementInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListInitExpression>.NativeClassPtr, 100664564);
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public ListInitExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0003EAD0 File Offset: 0x0003CCD0
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x0003EB04 File Offset: 0x0003CD04
		public unsafe NewExpression field_Private_NewExpression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListInitExpression.NativeFieldInfoPtr_field_Private_NewExpression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListInitExpression.NativeFieldInfoPtr_field_Private_NewExpression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0003EB2C File Offset: 0x0003CD2C
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x0003EB60 File Offset: 0x0003CD60
		public unsafe ReadOnlyCollection<ElementInit> field_Private_ReadOnlyCollection_1_ElementInit_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListInitExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ElementInit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListInitExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_NewExpression_0;

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0;

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeMethodInfoPtr_get_NewExpression_Public_get_NewExpression_0;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeMethodInfoPtr_get_Initializers_Public_get_ReadOnlyCollection_1_ElementInit_0;
	}
}
