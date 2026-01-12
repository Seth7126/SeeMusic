using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000128 RID: 296
	public sealed class RuntimeVariablesExpression : Expression
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0004498C File Offset: 0x00042B8C
		public unsafe ReadOnlyCollection<ParameterExpression> Variables
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeVariablesExpression.NativeMethodInfoPtr_get_Variables_Public_get_ReadOnlyCollection_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ParameterExpression>>(intPtr3) : null;
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000449E4 File Offset: 0x00042BE4
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeVariablesExpression()
		{
			Il2CppClassPointerStore<RuntimeVariablesExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "RuntimeVariablesExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeVariablesExpression>.NativeClassPtr);
			RuntimeVariablesExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeVariablesExpression>.NativeClassPtr, "<Variables>k__BackingField");
			RuntimeVariablesExpression.NativeMethodInfoPtr_get_Variables_Public_get_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeVariablesExpression>.NativeClassPtr, 100664703);
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public RuntimeVariablesExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x00044A3C File Offset: 0x00042C3C
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x00044A70 File Offset: 0x00042C70
		public unsafe ReadOnlyCollection<ParameterExpression> field_Private_ReadOnlyCollection_1_ParameterExpression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeVariablesExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ParameterExpression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ParameterExpression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeVariablesExpression.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ParameterExpression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ParameterExpression_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_get_Variables_Public_get_ReadOnlyCollection_1_ParameterExpression_0;
	}
}
