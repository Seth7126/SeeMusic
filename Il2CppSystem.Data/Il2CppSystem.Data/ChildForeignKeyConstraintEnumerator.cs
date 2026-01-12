using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000017 RID: 23
	public sealed class ChildForeignKeyConstraintEnumerator : ForeignKeyConstraintEnumerator
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00006900 File Offset: 0x00004B00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 678046, RefRangeEnd = 678052, XrefRangeStart = 678040, XrefRangeEnd = 678046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChildForeignKeyConstraintEnumerator(DataSet dataSet, DataTable inTable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChildForeignKeyConstraintEnumerator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChildForeignKeyConstraintEnumerator.NativeMethodInfoPtr__ctor_Public_Void_DataSet_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000697C File Offset: 0x00004B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 678052, XrefRangeEnd = 678054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValidCandidate(Constraint constraint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChildForeignKeyConstraintEnumerator.NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_Boolean_Constraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000069E4 File Offset: 0x00004BE4
		// Note: this type is marked as 'beforefieldinit'.
		static ChildForeignKeyConstraintEnumerator()
		{
			Il2CppClassPointerStore<ChildForeignKeyConstraintEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "ChildForeignKeyConstraintEnumerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChildForeignKeyConstraintEnumerator>.NativeClassPtr);
			ChildForeignKeyConstraintEnumerator.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChildForeignKeyConstraintEnumerator>.NativeClassPtr, "_table");
			ChildForeignKeyConstraintEnumerator.NativeMethodInfoPtr__ctor_Public_Void_DataSet_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChildForeignKeyConstraintEnumerator>.NativeClassPtr, 100663399);
			ChildForeignKeyConstraintEnumerator.NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_Boolean_Constraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChildForeignKeyConstraintEnumerator>.NativeClassPtr, 100663400);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00006A50 File Offset: 0x00004C50
		public ChildForeignKeyConstraintEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00006A5C File Offset: 0x00004C5C
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00006A90 File Offset: 0x00004C90
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChildForeignKeyConstraintEnumerator.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChildForeignKeyConstraintEnumerator.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataSet_DataTable_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_Boolean_Constraint_0;
	}
}
