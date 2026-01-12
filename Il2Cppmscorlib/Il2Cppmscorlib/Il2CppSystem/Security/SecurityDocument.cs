using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security
{
	// Token: 0x02000376 RID: 886
	[Serializable]
	public sealed class SecurityDocument : Object
	{
		// Token: 0x06002AD9 RID: 10969 RVA: 0x000F6328 File Offset: 0x000F4528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310086, RefRangeEnd = 1310087, XrefRangeStart = 1310081, XrefRangeEnd = 1310086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityDocument(int numData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x000F6388 File Offset: 0x000F4588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310087, XrefRangeEnd = 1310092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GuaranteeSize(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_GuaranteeSize_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000F63DC File Offset: 0x000F45DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1310100, RefRangeEnd = 1310103, XrefRangeStart = 1310092, XrefRangeEnd = 1310100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddString(string str, ref int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_AddString_Public_Void_String_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000F644C File Offset: 0x000F464C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1310112, RefRangeEnd = 1310114, XrefRangeStart = 1310103, XrefRangeEnd = 1310112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendString(string str, ref int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_AppendString_Public_Void_String_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x000F64BC File Offset: 0x000F46BC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1310114, RefRangeEnd = 1310121, XrefRangeStart = 1310114, XrefRangeEnd = 1310114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int EncodedStringSize(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_EncodedStringSize_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000F6514 File Offset: 0x000F4714
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1310147, RefRangeEnd = 1310151, XrefRangeStart = 1310121, XrefRangeEnd = 1310147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetString(ref int position, bool bCreate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_GetString_Public_String_byref_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x000F6588 File Offset: 0x000F4788
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1310156, RefRangeEnd = 1310159, XrefRangeStart = 1310151, XrefRangeEnd = 1310156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToken(byte b, ref int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_AddToken_Public_Void_Byte_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000F65F0 File Offset: 0x000F47F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1310160, RefRangeEnd = 1310162, XrefRangeStart = 1310159, XrefRangeEnd = 1310160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityElement GetRootElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_GetRootElement_Public_SecurityElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x000F6648 File Offset: 0x000F4848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310162, XrefRangeEnd = 1310163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityElement GetElement(int position, bool bCreate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_GetElement_Public_SecurityElement_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x000F66C4 File Offset: 0x000F48C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1310177, RefRangeEnd = 1310180, XrefRangeStart = 1310163, XrefRangeEnd = 1310177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityElement InternalGetElement(ref int position, bool bCreate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityDocument.NativeMethodInfoPtr_InternalGetElement_Internal_SecurityElement_byref_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x000F6740 File Offset: 0x000F4940
		// Note: this type is marked as 'beforefieldinit'.
		static SecurityDocument()
		{
			Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "SecurityDocument");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr);
			SecurityDocument.NativeFieldInfoPtr_m_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, "m_data");
			SecurityDocument.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669498);
			SecurityDocument.NativeMethodInfoPtr_GuaranteeSize_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669499);
			SecurityDocument.NativeMethodInfoPtr_AddString_Public_Void_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669500);
			SecurityDocument.NativeMethodInfoPtr_AppendString_Public_Void_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669501);
			SecurityDocument.NativeMethodInfoPtr_EncodedStringSize_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669502);
			SecurityDocument.NativeMethodInfoPtr_GetString_Public_String_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669503);
			SecurityDocument.NativeMethodInfoPtr_AddToken_Public_Void_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669504);
			SecurityDocument.NativeMethodInfoPtr_GetRootElement_Public_SecurityElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669505);
			SecurityDocument.NativeMethodInfoPtr_GetElement_Public_SecurityElement_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669506);
			SecurityDocument.NativeMethodInfoPtr_InternalGetElement_Internal_SecurityElement_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityDocument>.NativeClassPtr, 100669507);
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x0000215C File Offset: 0x0000035C
		public SecurityDocument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000F684C File Offset: 0x000F4A4C
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000F6880 File Offset: 0x000F4A80
		public unsafe Il2CppStructArray<byte> m_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityDocument.NativeFieldInfoPtr_m_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityDocument.NativeFieldInfoPtr_m_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002656 RID: 9814
		private static readonly IntPtr NativeFieldInfoPtr_m_data;

		// Token: 0x04002657 RID: 9815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04002658 RID: 9816
		private static readonly IntPtr NativeMethodInfoPtr_GuaranteeSize_Public_Void_Int32_0;

		// Token: 0x04002659 RID: 9817
		private static readonly IntPtr NativeMethodInfoPtr_AddString_Public_Void_String_byref_Int32_0;

		// Token: 0x0400265A RID: 9818
		private static readonly IntPtr NativeMethodInfoPtr_AppendString_Public_Void_String_byref_Int32_0;

		// Token: 0x0400265B RID: 9819
		private static readonly IntPtr NativeMethodInfoPtr_EncodedStringSize_Public_Static_Int32_String_0;

		// Token: 0x0400265C RID: 9820
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_String_byref_Int32_Boolean_0;

		// Token: 0x0400265D RID: 9821
		private static readonly IntPtr NativeMethodInfoPtr_AddToken_Public_Void_Byte_byref_Int32_0;

		// Token: 0x0400265E RID: 9822
		private static readonly IntPtr NativeMethodInfoPtr_GetRootElement_Public_SecurityElement_0;

		// Token: 0x0400265F RID: 9823
		private static readonly IntPtr NativeMethodInfoPtr_GetElement_Public_SecurityElement_Int32_Boolean_0;

		// Token: 0x04002660 RID: 9824
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetElement_Internal_SecurityElement_byref_Int32_Boolean_0;
	}
}
