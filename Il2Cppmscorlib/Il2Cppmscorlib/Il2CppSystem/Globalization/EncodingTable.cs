using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000692 RID: 1682
	public static class EncodingTable : Object
	{
		// Token: 0x06005176 RID: 20854 RVA: 0x001B9668 File Offset: 0x001B7868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1353166, XrefRangeEnd = 1353170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetNumEncodingItems()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingTable.NativeMethodInfoPtr_GetNumEncodingItems_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x001B96AC File Offset: 0x001B78AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1353170, XrefRangeEnd = 1353171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InternalEncodingDataItem Method_Private_Static_InternalEncodingDataItem_String_UInt16_PDM_0(string name, ushort cp)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingTable.NativeMethodInfoPtr_Method_Private_Static_InternalEncodingDataItem_String_UInt16_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new InternalEncodingDataItem(intPtr);
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x001B9714 File Offset: 0x001B7914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1353171, XrefRangeEnd = 1353172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InternalCodePageDataItem MapCodePageDataItem(ushort cp, ushort fcp, string names, uint flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fcp;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(names);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingTable.NativeMethodInfoPtr_MapCodePageDataItem_Private_Static_InternalCodePageDataItem_UInt16_UInt16_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new InternalCodePageDataItem(intPtr);
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x001B97A0 File Offset: 0x001B79A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353189, RefRangeEnd = 1353190, XrefRangeStart = 1353172, XrefRangeEnd = 1353189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int internalGetCodePageFromName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingTable.NativeMethodInfoPtr_internalGetCodePageFromName_Private_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x001B97F8 File Offset: 0x001B79F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1353216, RefRangeEnd = 1353218, XrefRangeStart = 1353190, XrefRangeEnd = 1353216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCodePageFromName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingTable.NativeMethodInfoPtr_GetCodePageFromName_Internal_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x001B9850 File Offset: 0x001B7A50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1353251, RefRangeEnd = 1353253, XrefRangeStart = 1353218, XrefRangeEnd = 1353251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CodePageDataItem GetCodePageDataItem(int codepage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codepage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingTable.NativeMethodInfoPtr_GetCodePageDataItem_Internal_Static_CodePageDataItem_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CodePageDataItem>(intPtr3) : null;
			}
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x001B98AC File Offset: 0x001B7AAC
		// Note: this type is marked as 'beforefieldinit'.
		static EncodingTable()
		{
			Il2CppClassPointerStore<EncodingTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "EncodingTable");
			EncodingTable.NativeFieldInfoPtr_encodingDataPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, "encodingDataPtr");
			EncodingTable.NativeFieldInfoPtr_codePageDataPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, "codePageDataPtr");
			EncodingTable.NativeFieldInfoPtr_lastEncodingItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, "lastEncodingItem");
			EncodingTable.NativeFieldInfoPtr_hashByName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, "hashByName");
			EncodingTable.NativeFieldInfoPtr_hashByCodePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, "hashByCodePage");
			EncodingTable.NativeMethodInfoPtr_GetNumEncodingItems_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, 100674185);
			EncodingTable.NativeMethodInfoPtr_Method_Private_Static_InternalEncodingDataItem_String_UInt16_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, 100674186);
			EncodingTable.NativeMethodInfoPtr_MapCodePageDataItem_Private_Static_InternalCodePageDataItem_UInt16_UInt16_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, 100674187);
			EncodingTable.NativeMethodInfoPtr_internalGetCodePageFromName_Private_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, 100674189);
			EncodingTable.NativeMethodInfoPtr_GetCodePageFromName_Internal_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, 100674190);
			EncodingTable.NativeMethodInfoPtr_GetCodePageDataItem_Internal_Static_CodePageDataItem_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingTable>.NativeClassPtr, 100674191);
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x0000215C File Offset: 0x0000035C
		public EncodingTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x0600517E RID: 20862 RVA: 0x001B99B0 File Offset: 0x001B7BB0
		// (set) Token: 0x0600517F RID: 20863 RVA: 0x001B99DB File Offset: 0x001B7BDB
		public unsafe static Il2CppReferenceArray<InternalEncodingDataItem> encodingDataPtr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingTable.NativeFieldInfoPtr_encodingDataPtr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InternalEncodingDataItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingTable.NativeFieldInfoPtr_encodingDataPtr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x06005180 RID: 20864 RVA: 0x001B99F0 File Offset: 0x001B7BF0
		// (set) Token: 0x06005181 RID: 20865 RVA: 0x001B9A1B File Offset: 0x001B7C1B
		public unsafe static Il2CppReferenceArray<InternalCodePageDataItem> codePageDataPtr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingTable.NativeFieldInfoPtr_codePageDataPtr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InternalCodePageDataItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingTable.NativeFieldInfoPtr_codePageDataPtr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x06005182 RID: 20866 RVA: 0x001B9A30 File Offset: 0x001B7C30
		// (set) Token: 0x06005183 RID: 20867 RVA: 0x001B9A4E File Offset: 0x001B7C4E
		public unsafe static int lastEncodingItem
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(EncodingTable.NativeFieldInfoPtr_lastEncodingItem, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingTable.NativeFieldInfoPtr_lastEncodingItem, (void*)(&value));
			}
		}

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x06005184 RID: 20868 RVA: 0x001B9A60 File Offset: 0x001B7C60
		// (set) Token: 0x06005185 RID: 20869 RVA: 0x001B9A8B File Offset: 0x001B7C8B
		public unsafe static Dictionary<string, int> hashByName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingTable.NativeFieldInfoPtr_hashByName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingTable.NativeFieldInfoPtr_hashByName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x06005186 RID: 20870 RVA: 0x001B9AA0 File Offset: 0x001B7CA0
		// (set) Token: 0x06005187 RID: 20871 RVA: 0x001B9ACB File Offset: 0x001B7CCB
		public unsafe static Dictionary<int, CodePageDataItem> hashByCodePage
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingTable.NativeFieldInfoPtr_hashByCodePage, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, CodePageDataItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingTable.NativeFieldInfoPtr_hashByCodePage, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004525 RID: 17701
		private static readonly IntPtr NativeFieldInfoPtr_encodingDataPtr;

		// Token: 0x04004526 RID: 17702
		private static readonly IntPtr NativeFieldInfoPtr_codePageDataPtr;

		// Token: 0x04004527 RID: 17703
		private static readonly IntPtr NativeFieldInfoPtr_lastEncodingItem;

		// Token: 0x04004528 RID: 17704
		private static readonly IntPtr NativeFieldInfoPtr_hashByName;

		// Token: 0x04004529 RID: 17705
		private static readonly IntPtr NativeFieldInfoPtr_hashByCodePage;

		// Token: 0x0400452A RID: 17706
		private static readonly IntPtr NativeMethodInfoPtr_GetNumEncodingItems_Private_Static_Int32_0;

		// Token: 0x0400452B RID: 17707
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_InternalEncodingDataItem_String_UInt16_PDM_0;

		// Token: 0x0400452C RID: 17708
		private static readonly IntPtr NativeMethodInfoPtr_MapCodePageDataItem_Private_Static_InternalCodePageDataItem_UInt16_UInt16_String_UInt32_0;

		// Token: 0x0400452D RID: 17709
		private static readonly IntPtr NativeMethodInfoPtr_internalGetCodePageFromName_Private_Static_Int32_String_0;

		// Token: 0x0400452E RID: 17710
		private static readonly IntPtr NativeMethodInfoPtr_GetCodePageFromName_Internal_Static_Int32_String_0;

		// Token: 0x0400452F RID: 17711
		private static readonly IntPtr NativeMethodInfoPtr_GetCodePageDataItem_Internal_Static_CodePageDataItem_Int32_0;
	}
}
