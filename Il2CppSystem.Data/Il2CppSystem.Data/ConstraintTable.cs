using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data
{
	// Token: 0x02000096 RID: 150
	public sealed class ConstraintTable : Object
	{
		// Token: 0x06000C1C RID: 3100 RVA: 0x0004762C File Offset: 0x0004582C
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstraintTable(DataTable t, XmlSchemaIdentityConstraint c)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstraintTable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstraintTable.NativeMethodInfoPtr__ctor_Public_Void_DataTable_XmlSchemaIdentityConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000476A8 File Offset: 0x000458A8
		// Note: this type is marked as 'beforefieldinit'.
		static ConstraintTable()
		{
			Il2CppClassPointerStore<ConstraintTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "ConstraintTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstraintTable>.NativeClassPtr);
			ConstraintTable.NativeFieldInfoPtr_table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintTable>.NativeClassPtr, "table");
			ConstraintTable.NativeFieldInfoPtr_constraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintTable>.NativeClassPtr, "constraint");
			ConstraintTable.NativeMethodInfoPtr__ctor_Public_Void_DataTable_XmlSchemaIdentityConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintTable>.NativeClassPtr, 100665159);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000022B0 File Offset: 0x000004B0
		public ConstraintTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x00047714 File Offset: 0x00045914
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x00047748 File Offset: 0x00045948
		public unsafe DataTable table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintTable.NativeFieldInfoPtr_table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintTable.NativeFieldInfoPtr_table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00047770 File Offset: 0x00045970
		// (set) Token: 0x06000C22 RID: 3106 RVA: 0x000477A4 File Offset: 0x000459A4
		public unsafe XmlSchemaIdentityConstraint constraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintTable.NativeFieldInfoPtr_constraint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaIdentityConstraint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintTable.NativeFieldInfoPtr_constraint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A0E RID: 2574
		private static readonly IntPtr NativeFieldInfoPtr_table;

		// Token: 0x04000A0F RID: 2575
		private static readonly IntPtr NativeFieldInfoPtr_constraint;

		// Token: 0x04000A10 RID: 2576
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataTable_XmlSchemaIdentityConstraint_0;
	}
}
