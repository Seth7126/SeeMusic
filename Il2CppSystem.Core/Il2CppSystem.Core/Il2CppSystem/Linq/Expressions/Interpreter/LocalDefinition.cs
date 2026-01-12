using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000269 RID: 617
	public sealed class LocalDefinition : ValueType
	{
		// Token: 0x06001507 RID: 5383 RVA: 0x0007B69C File Offset: 0x0007989C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 496178, RefRangeEnd = 496191, XrefRangeStart = 496178, XrefRangeEnd = 496191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDefinition(int localIndex, ParameterExpression parameter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref localIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDefinition.NativeMethodInfoPtr__ctor_Internal_Void_Int32_ParameterExpression_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x0007B718 File Offset: 0x00079918
		public unsafe int Index
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDefinition.NativeMethodInfoPtr_get_Index_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x0007B770 File Offset: 0x00079970
		public unsafe ParameterExpression Parameter
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDefinition.NativeMethodInfoPtr_get_Parameter_Public_get_ParameterExpression_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x0007B7CC File Offset: 0x000799CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869207, XrefRangeEnd = 869210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDefinition.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0007B838 File Offset: 0x00079A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869210, XrefRangeEnd = 869211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDefinition.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0007B890 File Offset: 0x00079A90
		// Note: this type is marked as 'beforefieldinit'.
		static LocalDefinition()
		{
			Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LocalDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr);
			LocalDefinition.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, "<Index>k__BackingField");
			LocalDefinition.NativeFieldInfoPtr_field_Private_ParameterExpression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, "<Parameter>k__BackingField");
			LocalDefinition.NativeMethodInfoPtr__ctor_Internal_Void_Int32_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, 100665942);
			LocalDefinition.NativeMethodInfoPtr_get_Index_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, 100665943);
			LocalDefinition.NativeMethodInfoPtr_get_Parameter_Public_get_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, 100665944);
			LocalDefinition.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, 100665945);
			LocalDefinition.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr, 100665946);
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		public LocalDefinition(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0007B94C File Offset: 0x00079B4C
		public LocalDefinition()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalDefinition>.NativeClassPtr))
		{
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x0007B960 File Offset: 0x00079B60
		// (set) Token: 0x06001510 RID: 5392 RVA: 0x0007B988 File Offset: 0x00079B88
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDefinition.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDefinition.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x0007B9AC File Offset: 0x00079BAC
		// (set) Token: 0x06001512 RID: 5394 RVA: 0x0007B9E0 File Offset: 0x00079BE0
		public unsafe ParameterExpression field_Private_ParameterExpression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDefinition.NativeFieldInfoPtr_field_Private_ParameterExpression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDefinition.NativeFieldInfoPtr_field_Private_ParameterExpression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EA1 RID: 3745
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000EA2 RID: 3746
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ParameterExpression_0;

		// Token: 0x04000EA3 RID: 3747
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_ParameterExpression_0;

		// Token: 0x04000EA4 RID: 3748
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_get_Int32_0;

		// Token: 0x04000EA5 RID: 3749
		private static readonly IntPtr NativeMethodInfoPtr_get_Parameter_Public_get_ParameterExpression_0;

		// Token: 0x04000EA6 RID: 3750
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000EA7 RID: 3751
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
