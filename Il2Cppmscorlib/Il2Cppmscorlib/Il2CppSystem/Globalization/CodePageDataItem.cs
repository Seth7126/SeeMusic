using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000691 RID: 1681
	[Serializable]
	public class CodePageDataItem : Object
	{
		// Token: 0x06005164 RID: 20836 RVA: 0x001B924C File Offset: 0x001B744C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353141, RefRangeEnd = 1353142, XrefRangeStart = 1353135, XrefRangeEnd = 1353141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodePageDataItem(int dataIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dataIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodePageDataItem.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x001B92AC File Offset: 0x001B74AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1353144, RefRangeEnd = 1353146, XrefRangeStart = 1353142, XrefRangeEnd = 1353144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateString(string pStrings, uint index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pStrings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodePageDataItem.NativeMethodInfoPtr_CreateString_Internal_Static_String_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x06005166 RID: 20838 RVA: 0x001B9314 File Offset: 0x001B7514
		public unsafe string WebName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1353155, RefRangeEnd = 1353156, XrefRangeStart = 1353146, XrefRangeEnd = 1353155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodePageDataItem.NativeMethodInfoPtr_get_WebName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x06005167 RID: 20839 RVA: 0x001B9360 File Offset: 0x001B7560
		public unsafe string HeaderName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1353165, RefRangeEnd = 1353166, XrefRangeStart = 1353156, XrefRangeEnd = 1353165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodePageDataItem.NativeMethodInfoPtr_get_HeaderName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005168 RID: 20840 RVA: 0x001B93AC File Offset: 0x001B75AC
		// Note: this type is marked as 'beforefieldinit'.
		static CodePageDataItem()
		{
			Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "CodePageDataItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr);
			CodePageDataItem.NativeFieldInfoPtr_m_dataIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, "m_dataIndex");
			CodePageDataItem.NativeFieldInfoPtr_m_uiFamilyCodePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, "m_uiFamilyCodePage");
			CodePageDataItem.NativeFieldInfoPtr_m_webName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, "m_webName");
			CodePageDataItem.NativeFieldInfoPtr_m_headerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, "m_headerName");
			CodePageDataItem.NativeFieldInfoPtr_m_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, "m_flags");
			CodePageDataItem.NativeFieldInfoPtr_sep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, "sep");
			CodePageDataItem.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, 100674180);
			CodePageDataItem.NativeMethodInfoPtr_CreateString_Internal_Static_String_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, 100674181);
			CodePageDataItem.NativeMethodInfoPtr_get_WebName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, 100674182);
			CodePageDataItem.NativeMethodInfoPtr_get_HeaderName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodePageDataItem>.NativeClassPtr, 100674183);
		}

		// Token: 0x06005169 RID: 20841 RVA: 0x0000215C File Offset: 0x0000035C
		public CodePageDataItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x0600516A RID: 20842 RVA: 0x001B94A4 File Offset: 0x001B76A4
		// (set) Token: 0x0600516B RID: 20843 RVA: 0x001B94CC File Offset: 0x001B76CC
		public unsafe int m_dataIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_dataIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_dataIndex)) = value;
			}
		}

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x0600516C RID: 20844 RVA: 0x001B94F0 File Offset: 0x001B76F0
		// (set) Token: 0x0600516D RID: 20845 RVA: 0x001B9518 File Offset: 0x001B7718
		public unsafe int m_uiFamilyCodePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_uiFamilyCodePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_uiFamilyCodePage)) = value;
			}
		}

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x0600516E RID: 20846 RVA: 0x001B953C File Offset: 0x001B773C
		// (set) Token: 0x0600516F RID: 20847 RVA: 0x001B9565 File Offset: 0x001B7765
		public unsafe string m_webName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_webName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_webName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x06005170 RID: 20848 RVA: 0x001B958C File Offset: 0x001B778C
		// (set) Token: 0x06005171 RID: 20849 RVA: 0x001B95B5 File Offset: 0x001B77B5
		public unsafe string m_headerName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_headerName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_headerName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x06005172 RID: 20850 RVA: 0x001B95DC File Offset: 0x001B77DC
		// (set) Token: 0x06005173 RID: 20851 RVA: 0x001B9604 File Offset: 0x001B7804
		public unsafe uint m_flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePageDataItem.NativeFieldInfoPtr_m_flags)) = value;
			}
		}

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x06005174 RID: 20852 RVA: 0x001B9628 File Offset: 0x001B7828
		// (set) Token: 0x06005175 RID: 20853 RVA: 0x001B9653 File Offset: 0x001B7853
		public unsafe static Il2CppStructArray<char> sep
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CodePageDataItem.NativeFieldInfoPtr_sep, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePageDataItem.NativeFieldInfoPtr_sep, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400451B RID: 17691
		private static readonly IntPtr NativeFieldInfoPtr_m_dataIndex;

		// Token: 0x0400451C RID: 17692
		private static readonly IntPtr NativeFieldInfoPtr_m_uiFamilyCodePage;

		// Token: 0x0400451D RID: 17693
		private static readonly IntPtr NativeFieldInfoPtr_m_webName;

		// Token: 0x0400451E RID: 17694
		private static readonly IntPtr NativeFieldInfoPtr_m_headerName;

		// Token: 0x0400451F RID: 17695
		private static readonly IntPtr NativeFieldInfoPtr_m_flags;

		// Token: 0x04004520 RID: 17696
		private static readonly IntPtr NativeFieldInfoPtr_sep;

		// Token: 0x04004521 RID: 17697
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04004522 RID: 17698
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Internal_Static_String_String_UInt32_0;

		// Token: 0x04004523 RID: 17699
		private static readonly IntPtr NativeMethodInfoPtr_get_WebName_Public_get_String_0;

		// Token: 0x04004524 RID: 17700
		private static readonly IntPtr NativeMethodInfoPtr_get_HeaderName_Public_get_String_0;
	}
}
