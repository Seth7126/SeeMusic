using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000016 RID: 22
	public class ForeignKeyConstraintEnumerator : ConstraintEnumerator
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00006758 File Offset: 0x00004958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678003, RefRangeEnd = 678004, XrefRangeStart = 678003, XrefRangeEnd = 678004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForeignKeyConstraintEnumerator(DataSet dataSet)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForeignKeyConstraintEnumerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraintEnumerator.NativeMethodInfoPtr__ctor_Public_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000067BC File Offset: 0x000049BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 678031, XrefRangeEnd = 678032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValidCandidate(Constraint constraint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraintEnumerator.NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_Boolean_Constraint_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00006830 File Offset: 0x00004A30
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 678034, RefRangeEnd = 678040, XrefRangeStart = 678032, XrefRangeEnd = 678034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForeignKeyConstraint GetForeignKeyConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraintEnumerator.NativeMethodInfoPtr_GetForeignKeyConstraint_Public_ForeignKeyConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ForeignKeyConstraint>(intPtr3) : null;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00006888 File Offset: 0x00004A88
		// Note: this type is marked as 'beforefieldinit'.
		static ForeignKeyConstraintEnumerator()
		{
			Il2CppClassPointerStore<ForeignKeyConstraintEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "ForeignKeyConstraintEnumerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForeignKeyConstraintEnumerator>.NativeClassPtr);
			ForeignKeyConstraintEnumerator.NativeMethodInfoPtr__ctor_Public_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraintEnumerator>.NativeClassPtr, 100663396);
			ForeignKeyConstraintEnumerator.NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_Boolean_Constraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraintEnumerator>.NativeClassPtr, 100663397);
			ForeignKeyConstraintEnumerator.NativeMethodInfoPtr_GetForeignKeyConstraint_Public_ForeignKeyConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraintEnumerator>.NativeClassPtr, 100663398);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000068F4 File Offset: 0x00004AF4
		public ForeignKeyConstraintEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataSet_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_Boolean_Constraint_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_GetForeignKeyConstraint_Public_ForeignKeyConstraint_0;
	}
}
