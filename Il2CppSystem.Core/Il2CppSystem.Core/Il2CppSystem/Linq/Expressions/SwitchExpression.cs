using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200012F RID: 303
	public sealed class SwitchExpression : Expression
	{
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x000486AC File Offset: 0x000468AC
		public unsafe Expression SwitchValue
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchExpression.NativeMethodInfoPtr_get_SwitchValue_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00048704 File Offset: 0x00046904
		public unsafe ReadOnlyCollection<SwitchCase> Cases
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchExpression.NativeMethodInfoPtr_get_Cases_Public_get_ReadOnlyCollection_1_SwitchCase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<SwitchCase>>(intPtr3) : null;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x0004875C File Offset: 0x0004695C
		public unsafe Expression DefaultBody
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchExpression.NativeMethodInfoPtr_get_DefaultBody_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x000487B4 File Offset: 0x000469B4
		public unsafe MethodInfo Comparison
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchExpression.NativeMethodInfoPtr_get_Comparison_Public_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0004880C File Offset: 0x00046A0C
		// Note: this type is marked as 'beforefieldinit'.
		static SwitchExpression()
		{
			Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "SwitchExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr);
			SwitchExpression.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, "<SwitchValue>k__BackingField");
			SwitchExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_SwitchCase_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, "<Cases>k__BackingField");
			SwitchExpression.NativeFieldInfoPtr_field_Private_Expression_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, "<DefaultBody>k__BackingField");
			SwitchExpression.NativeFieldInfoPtr_field_Private_MethodInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, "<Comparison>k__BackingField");
			SwitchExpression.NativeMethodInfoPtr_get_SwitchValue_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, 100664846);
			SwitchExpression.NativeMethodInfoPtr_get_Cases_Public_get_ReadOnlyCollection_1_SwitchCase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, 100664847);
			SwitchExpression.NativeMethodInfoPtr_get_DefaultBody_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, 100664848);
			SwitchExpression.NativeMethodInfoPtr_get_Comparison_Public_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchExpression>.NativeClassPtr, 100664849);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public SwitchExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x000488DC File Offset: 0x00046ADC
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00048910 File Offset: 0x00046B10
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00048938 File Offset: 0x00046B38
		// (set) Token: 0x06000B59 RID: 2905 RVA: 0x0004896C File Offset: 0x00046B6C
		public unsafe ReadOnlyCollection<SwitchCase> field_Private_ReadOnlyCollection_1_SwitchCase_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_SwitchCase_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<SwitchCase>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_SwitchCase_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00048994 File Offset: 0x00046B94
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x000489C8 File Offset: 0x00046BC8
		public unsafe Expression field_Private_Expression_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_Expression_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_Expression_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x000489F0 File Offset: 0x00046BF0
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x00048A24 File Offset: 0x00046C24
		public unsafe MethodInfo field_Private_MethodInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_MethodInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchExpression.NativeFieldInfoPtr_field_Private_MethodInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_SwitchCase_0;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_1;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodInfo_0;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeMethodInfoPtr_get_SwitchValue_Public_get_Expression_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr_get_Cases_Public_get_ReadOnlyCollection_1_SwitchCase_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultBody_Public_get_Expression_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_get_Comparison_Public_get_MethodInfo_0;
	}
}
