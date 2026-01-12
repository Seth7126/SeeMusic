using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000086 RID: 134
	public sealed class IndexField : ValueType
	{
		// Token: 0x06000ADB RID: 2779 RVA: 0x0004035C File Offset: 0x0003E55C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 696692, RefRangeEnd = 696708, XrefRangeStart = 696691, XrefRangeEnd = 696692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexField(DataColumn column, bool isDescending)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexField>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDescending;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexField.NativeMethodInfoPtr__ctor_Internal_Void_DataColumn_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x000403D8 File Offset: 0x0003E5D8
		[CallerCount(0)]
		public unsafe static bool operator ==(IndexField if1, IndexField if2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(if1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(if2));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexField.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_IndexField_IndexField_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00040454 File Offset: 0x0003E654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696708, XrefRangeEnd = 696711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexField.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000404C0 File Offset: 0x0003E6C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696711, XrefRangeEnd = 696715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexField.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00040518 File Offset: 0x0003E718
		// Note: this type is marked as 'beforefieldinit'.
		static IndexField()
		{
			Il2CppClassPointerStore<IndexField>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "IndexField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexField>.NativeClassPtr);
			IndexField.NativeFieldInfoPtr_Column = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexField>.NativeClassPtr, "Column");
			IndexField.NativeFieldInfoPtr_IsDescending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexField>.NativeClassPtr, "IsDescending");
			IndexField.NativeMethodInfoPtr__ctor_Internal_Void_DataColumn_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexField>.NativeClassPtr, 100664985);
			IndexField.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_IndexField_IndexField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexField>.NativeClassPtr, 100664986);
			IndexField.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexField>.NativeClassPtr, 100664987);
			IndexField.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexField>.NativeClassPtr, 100664988);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0000E777 File Offset: 0x0000C977
		public IndexField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x000405C0 File Offset: 0x0003E7C0
		public IndexField()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexField>.NativeClassPtr))
		{
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x000405D4 File Offset: 0x0003E7D4
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x00040608 File Offset: 0x0003E808
		public unsafe DataColumn Column
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexField.NativeFieldInfoPtr_Column);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexField.NativeFieldInfoPtr_Column), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00040630 File Offset: 0x0003E830
		// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x00040658 File Offset: 0x0003E858
		public unsafe bool IsDescending
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexField.NativeFieldInfoPtr_IsDescending);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexField.NativeFieldInfoPtr_IsDescending)) = value;
			}
		}

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeFieldInfoPtr_Column;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeFieldInfoPtr_IsDescending;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataColumn_Boolean_0;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_IndexField_IndexField_0;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
