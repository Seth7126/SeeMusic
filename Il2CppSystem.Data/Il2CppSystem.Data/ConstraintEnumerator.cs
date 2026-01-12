using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Data
{
	// Token: 0x02000015 RID: 21
	public class ConstraintEnumerator : Object
	{
		// Token: 0x06000094 RID: 148 RVA: 0x0000639C File Offset: 0x0000459C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678003, RefRangeEnd = 678004, XrefRangeStart = 677998, XrefRangeEnd = 678003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstraintEnumerator(DataSet dataSet)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstraintEnumerator.NativeMethodInfoPtr__ctor_Public_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00006400 File Offset: 0x00004600
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 678023, RefRangeEnd = 678031, XrefRangeStart = 678004, XrefRangeEnd = 678023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstraintEnumerator.NativeMethodInfoPtr_GetNext_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00006450 File Offset: 0x00004650
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Constraint GetConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstraintEnumerator.NativeMethodInfoPtr_GetConstraint_Public_Constraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Constraint>(intPtr3) : null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000064A8 File Offset: 0x000046A8
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsValidCandidate(Constraint constraint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstraintEnumerator.NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_New_Boolean_Constraint_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000098 RID: 152 RVA: 0x0000651C File Offset: 0x0000471C
		public unsafe Constraint CurrentObject
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstraintEnumerator.NativeMethodInfoPtr_get_CurrentObject_Protected_get_Constraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Constraint>(intPtr3) : null;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00006574 File Offset: 0x00004774
		// Note: this type is marked as 'beforefieldinit'.
		static ConstraintEnumerator()
		{
			Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "ConstraintEnumerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr);
			ConstraintEnumerator.NativeFieldInfoPtr__tables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, "_tables");
			ConstraintEnumerator.NativeFieldInfoPtr__constraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, "_constraints");
			ConstraintEnumerator.NativeFieldInfoPtr__currentObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, "_currentObject");
			ConstraintEnumerator.NativeMethodInfoPtr__ctor_Public_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, 100663391);
			ConstraintEnumerator.NativeMethodInfoPtr_GetNext_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, 100663392);
			ConstraintEnumerator.NativeMethodInfoPtr_GetConstraint_Public_Constraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, 100663393);
			ConstraintEnumerator.NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_New_Boolean_Constraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, 100663394);
			ConstraintEnumerator.NativeMethodInfoPtr_get_CurrentObject_Protected_get_Constraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstraintEnumerator>.NativeClassPtr, 100663395);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000022B0 File Offset: 0x000004B0
		public ConstraintEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00006644 File Offset: 0x00004844
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00006678 File Offset: 0x00004878
		public unsafe IEnumerator _tables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintEnumerator.NativeFieldInfoPtr__tables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintEnumerator.NativeFieldInfoPtr__tables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000066A0 File Offset: 0x000048A0
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000066D4 File Offset: 0x000048D4
		public unsafe IEnumerator _constraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintEnumerator.NativeFieldInfoPtr__constraints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintEnumerator.NativeFieldInfoPtr__constraints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000066FC File Offset: 0x000048FC
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00006730 File Offset: 0x00004930
		public unsafe Constraint _currentObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintEnumerator.NativeFieldInfoPtr__currentObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Constraint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstraintEnumerator.NativeFieldInfoPtr__currentObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeFieldInfoPtr__tables;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr__constraints;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr__currentObject;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataSet_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_GetNext_Public_Boolean_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_GetConstraint_Public_Constraint_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_IsValidCandidate_Protected_Virtual_New_Boolean_Constraint_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentObject_Protected_get_Constraint_0;
	}
}
