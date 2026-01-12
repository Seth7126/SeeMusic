using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000159 RID: 345
	public sealed class ConstraintStruct : Object
	{
		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001B5E RID: 7006 RVA: 0x00097CBC File Offset: 0x00095EBC
		public unsafe int TableDim
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstraintStruct.NativeMethodInfoPtr_get_TableDim_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00097D0C File Offset: 0x00095F0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 523338, RefRangeEnd = 523340, XrefRangeStart = 523315, XrefRangeEnd = 523338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstraintStruct(CompiledIdentityConstraint constraint)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstraintStruct.NativeMethodInfoPtr__ctor_Internal_Void_CompiledIdentityConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00097D70 File Offset: 0x00095F70
		// Note: this type is marked as 'beforefieldinit'.
		static ConstraintStruct()
		{
			Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ConstraintStruct");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr);
			ConstraintStruct.NativeFieldInfoPtr_constraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, "constraint");
			ConstraintStruct.NativeFieldInfoPtr_axisSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, "axisSelector");
			ConstraintStruct.NativeFieldInfoPtr_axisFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, "axisFields");
			ConstraintStruct.NativeFieldInfoPtr_qualifiedTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, "qualifiedTable");
			ConstraintStruct.NativeFieldInfoPtr_keyrefTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, "keyrefTable");
			ConstraintStruct.NativeFieldInfoPtr_tableDim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, "tableDim");
			ConstraintStruct.NativeMethodInfoPtr_get_TableDim_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, 100667124);
			ConstraintStruct.NativeMethodInfoPtr__ctor_Internal_Void_CompiledIdentityConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintStruct>.NativeClassPtr, 100667125);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000021EC File Offset: 0x000003EC
		public ConstraintStruct(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001B62 RID: 7010 RVA: 0x00097E40 File Offset: 0x00096040
		// (set) Token: 0x06001B63 RID: 7011 RVA: 0x00097E74 File Offset: 0x00096074
		public unsafe CompiledIdentityConstraint constraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_constraint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompiledIdentityConstraint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_constraint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001B64 RID: 7012 RVA: 0x00097E9C File Offset: 0x0009609C
		// (set) Token: 0x06001B65 RID: 7013 RVA: 0x00097ED0 File Offset: 0x000960D0
		public unsafe SelectorActiveAxis axisSelector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_axisSelector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SelectorActiveAxis>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_axisSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x00097EF8 File Offset: 0x000960F8
		// (set) Token: 0x06001B67 RID: 7015 RVA: 0x00097F2C File Offset: 0x0009612C
		public unsafe ArrayList axisFields
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_axisFields);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_axisFields), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x00097F54 File Offset: 0x00096154
		// (set) Token: 0x06001B69 RID: 7017 RVA: 0x00097F88 File Offset: 0x00096188
		public unsafe Hashtable qualifiedTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_qualifiedTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_qualifiedTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x00097FB0 File Offset: 0x000961B0
		// (set) Token: 0x06001B6B RID: 7019 RVA: 0x00097FE4 File Offset: 0x000961E4
		public unsafe Hashtable keyrefTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_keyrefTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_keyrefTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x0009800C File Offset: 0x0009620C
		// (set) Token: 0x06001B6D RID: 7021 RVA: 0x00098034 File Offset: 0x00096234
		public unsafe int tableDim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_tableDim);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintStruct.NativeFieldInfoPtr_tableDim)) = value;
			}
		}

		// Token: 0x04001623 RID: 5667
		private static readonly IntPtr NativeFieldInfoPtr_constraint;

		// Token: 0x04001624 RID: 5668
		private static readonly IntPtr NativeFieldInfoPtr_axisSelector;

		// Token: 0x04001625 RID: 5669
		private static readonly IntPtr NativeFieldInfoPtr_axisFields;

		// Token: 0x04001626 RID: 5670
		private static readonly IntPtr NativeFieldInfoPtr_qualifiedTable;

		// Token: 0x04001627 RID: 5671
		private static readonly IntPtr NativeFieldInfoPtr_keyrefTable;

		// Token: 0x04001628 RID: 5672
		private static readonly IntPtr NativeFieldInfoPtr_tableDim;

		// Token: 0x04001629 RID: 5673
		private static readonly IntPtr NativeMethodInfoPtr_get_TableDim_Internal_get_Int32_0;

		// Token: 0x0400162A RID: 5674
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CompiledIdentityConstraint_0;
	}
}
