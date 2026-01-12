using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000C4 RID: 196
	public class ScopeExpression : BlockExpression
	{
		// Token: 0x06000676 RID: 1654 RVA: 0x0002BBF8 File Offset: 0x00029DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScopeExpression(IReadOnlyList<ParameterExpression> variables)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variables);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScopeExpression.NativeMethodInfoPtr__ctor_Internal_Void_IReadOnlyList_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0002BC5C File Offset: 0x00029E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856624, XrefRangeEnd = 856627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ReadOnlyCollection<ParameterExpression> GetOrMakeVariables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScopeExpression.NativeMethodInfoPtr_GetOrMakeVariables_Internal_Virtual_ReadOnlyCollection_1_ParameterExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ParameterExpression>>(intPtr3) : null;
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0002BCC0 File Offset: 0x00029EC0
		public unsafe IReadOnlyList<ParameterExpression> VariablesList
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScopeExpression.NativeMethodInfoPtr_get_VariablesList_Protected_get_IReadOnlyList_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<ParameterExpression>>(intPtr3) : null;
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0002BD18 File Offset: 0x00029F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856627, XrefRangeEnd = 856633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyList<ParameterExpression> ReuseOrValidateVariables(ReadOnlyCollection<ParameterExpression> variables)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variables);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScopeExpression.NativeMethodInfoPtr_ReuseOrValidateVariables_Internal_IReadOnlyList_1_ParameterExpression_ReadOnlyCollection_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<ParameterExpression>>(intPtr3) : null;
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0002BD88 File Offset: 0x00029F88
		// Note: this type is marked as 'beforefieldinit'.
		static ScopeExpression()
		{
			Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ScopeExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr);
			ScopeExpression.NativeFieldInfoPtr__variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr, "_variables");
			ScopeExpression.NativeMethodInfoPtr__ctor_Internal_Void_IReadOnlyList_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr, 100664072);
			ScopeExpression.NativeMethodInfoPtr_GetOrMakeVariables_Internal_Virtual_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr, 100664073);
			ScopeExpression.NativeMethodInfoPtr_get_VariablesList_Protected_get_IReadOnlyList_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr, 100664074);
			ScopeExpression.NativeMethodInfoPtr_ReuseOrValidateVariables_Internal_IReadOnlyList_1_ParameterExpression_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScopeExpression>.NativeClassPtr, 100664075);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0002AA40 File Offset: 0x00028C40
		public ScopeExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0002BE1C File Offset: 0x0002A01C
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x0002BE50 File Offset: 0x0002A050
		public unsafe IReadOnlyList<ParameterExpression> _variables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScopeExpression.NativeFieldInfoPtr__variables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<ParameterExpression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScopeExpression.NativeFieldInfoPtr__variables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeFieldInfoPtr__variables;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IReadOnlyList_1_ParameterExpression_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_GetOrMakeVariables_Internal_Virtual_ReadOnlyCollection_1_ParameterExpression_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_get_VariablesList_Protected_get_IReadOnlyList_1_ParameterExpression_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_ReuseOrValidateVariables_Internal_IReadOnlyList_1_ParameterExpression_ReadOnlyCollection_1_ParameterExpression_0;
	}
}
