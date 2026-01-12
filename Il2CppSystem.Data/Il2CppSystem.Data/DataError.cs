using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000021 RID: 33
	public sealed class DataError : Object
	{
		// Token: 0x06000206 RID: 518 RVA: 0x0000E094 File Offset: 0x0000C294
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 680228, RefRangeEnd = 680231, XrefRangeStart = 680224, XrefRangeEnd = 680228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataError()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataError>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000E0E0 File Offset: 0x0000C2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680231, XrefRangeEnd = 680238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataError(string rowError)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataError>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rowError);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000E144 File Offset: 0x0000C344
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000E190 File Offset: 0x0000C390
		public unsafe string Text
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_get_Text_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 680241, RefRangeEnd = 680242, XrefRangeStart = 680238, XrefRangeEnd = 680241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_set_Text_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000E1EC File Offset: 0x0000C3EC
		public unsafe bool HasErrors
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_get_HasErrors_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000E23C File Offset: 0x0000C43C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680257, RefRangeEnd = 680258, XrefRangeStart = 680242, XrefRangeEnd = 680257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColumnError(DataColumn column, string error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_SetColumnError_Internal_Void_DataColumn_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 680260, RefRangeEnd = 680262, XrefRangeStart = 680258, XrefRangeEnd = 680260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetColumnError(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_GetColumnError_Internal_String_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000E314 File Offset: 0x0000C514
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680263, RefRangeEnd = 680264, XrefRangeStart = 680262, XrefRangeEnd = 680263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_Clear_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000E370 File Offset: 0x0000C570
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680269, RefRangeEnd = 680270, XrefRangeStart = 680264, XrefRangeEnd = 680269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000E3B4 File Offset: 0x0000C5B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680275, RefRangeEnd = 680276, XrefRangeStart = 680270, XrefRangeEnd = 680275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataColumn> GetColumnsInError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_GetColumnsInError_Internal_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000E40C File Offset: 0x0000C60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680276, XrefRangeEnd = 680279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string errorText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(errorText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_SetText_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000E468 File Offset: 0x0000C668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680279, XrefRangeEnd = 680288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataError.NativeMethodInfoPtr_IndexOf_Internal_Int32_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000E4D0 File Offset: 0x0000C6D0
		// Note: this type is marked as 'beforefieldinit'.
		static DataError()
		{
			Il2CppClassPointerStore<DataError>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataError");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataError>.NativeClassPtr);
			DataError.NativeFieldInfoPtr__rowError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataError>.NativeClassPtr, "_rowError");
			DataError.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataError>.NativeClassPtr, "_count");
			DataError.NativeFieldInfoPtr__errorList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataError>.NativeClassPtr, "_errorList");
			DataError.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663608);
			DataError.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663609);
			DataError.NativeMethodInfoPtr_get_Text_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663610);
			DataError.NativeMethodInfoPtr_set_Text_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663611);
			DataError.NativeMethodInfoPtr_get_HasErrors_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663612);
			DataError.NativeMethodInfoPtr_SetColumnError_Internal_Void_DataColumn_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663613);
			DataError.NativeMethodInfoPtr_GetColumnError_Internal_String_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663614);
			DataError.NativeMethodInfoPtr_Clear_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663615);
			DataError.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663616);
			DataError.NativeMethodInfoPtr_GetColumnsInError_Internal_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663617);
			DataError.NativeMethodInfoPtr_SetText_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663618);
			DataError.NativeMethodInfoPtr_IndexOf_Internal_Int32_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataError>.NativeClassPtr, 100663619);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataError(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000E62C File Offset: 0x0000C82C
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000E655 File Offset: 0x0000C855
		public unsafe string _rowError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.NativeFieldInfoPtr__rowError);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.NativeFieldInfoPtr__rowError), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000E67C File Offset: 0x0000C87C
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000E6FC File Offset: 0x0000C8FC
		public unsafe Il2CppReferenceArray<DataError.ColumnError> _errorList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.NativeFieldInfoPtr__errorList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataError.ColumnError>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.NativeFieldInfoPtr__errorList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr__rowError;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr__errorList;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_get_Text_Internal_get_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_set_Text_Internal_set_Void_String_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_get_HasErrors_Internal_get_Boolean_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_SetColumnError_Internal_Void_DataColumn_String_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnError_Internal_String_DataColumn_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_DataColumn_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnsInError_Internal_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Private_Void_String_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Internal_Int32_DataColumn_0;

		// Token: 0x02000022 RID: 34
		public sealed class ColumnError : ValueType
		{
			// Token: 0x0600021A RID: 538 RVA: 0x0000E724 File Offset: 0x0000C924
			// Note: this type is marked as 'beforefieldinit'.
			static ColumnError()
			{
				Il2CppClassPointerStore<DataError.ColumnError>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DataError>.NativeClassPtr, "ColumnError");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataError.ColumnError>.NativeClassPtr);
				DataError.ColumnError.NativeFieldInfoPtr__column = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataError.ColumnError>.NativeClassPtr, "_column");
				DataError.ColumnError.NativeFieldInfoPtr__error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataError.ColumnError>.NativeClassPtr, "_error");
			}

			// Token: 0x0600021B RID: 539 RVA: 0x0000E777 File Offset: 0x0000C977
			public ColumnError(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600021C RID: 540 RVA: 0x0000E780 File Offset: 0x0000C980
			public ColumnError()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataError.ColumnError>.NativeClassPtr))
			{
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x0600021D RID: 541 RVA: 0x0000E794 File Offset: 0x0000C994
			// (set) Token: 0x0600021E RID: 542 RVA: 0x0000E7C8 File Offset: 0x0000C9C8
			public unsafe DataColumn _column
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.ColumnError.NativeFieldInfoPtr__column);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.ColumnError.NativeFieldInfoPtr__column), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x0600021F RID: 543 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
			// (set) Token: 0x06000220 RID: 544 RVA: 0x0000E819 File Offset: 0x0000CA19
			public unsafe string _error
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.ColumnError.NativeFieldInfoPtr__error);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataError.ColumnError.NativeFieldInfoPtr__error), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeFieldInfoPtr__column;

			// Token: 0x040001AB RID: 427
			private static readonly IntPtr NativeFieldInfoPtr__error;
		}
	}
}
