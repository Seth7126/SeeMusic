using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security
{
	// Token: 0x02000063 RID: 99
	public class Uri : Object
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x00011DD8 File Offset: 0x0000FFD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188880, RefRangeEnd = 1188881, XrefRangeStart = 1188879, XrefRangeEnd = 1188880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(string uriString)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00011E3C File Offset: 0x0001003C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188907, RefRangeEnd = 1188909, XrefRangeStart = 1188881, XrefRangeEnd = 1188907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(string uriString, bool dontEscape)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dontEscape;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00011EB4 File Offset: 0x000100B4
		public unsafe string AbsolutePath
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_AbsolutePath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00011F00 File Offset: 0x00010100
		public unsafe bool IsFile
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188909, XrefRangeEnd = 1188914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsFile_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00011F50 File Offset: 0x00010150
		public unsafe bool IsUnc
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsUnc_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00011FA0 File Offset: 0x000101A0
		public unsafe string LocalPath
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1188962, RefRangeEnd = 1188963, XrefRangeStart = 1188914, XrefRangeEnd = 1188962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_LocalPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00011FEC File Offset: 0x000101EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188963, XrefRangeEnd = 1188986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object comparant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparant);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Uri.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00012060 File Offset: 0x00010260
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Uri.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000120BC File Offset: 0x000102BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188989, RefRangeEnd = 1188990, XrefRangeStart = 1188986, XrefRangeEnd = 1188989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetLeftPart(UriPartial part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref part;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetLeftPart_Public_String_UriPartial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001211C File Offset: 0x0001031C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188990, RefRangeEnd = 1188992, XrefRangeStart = 1188990, XrefRangeEnd = 1188990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FromHex(char digit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref digit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_FromHex_Public_Static_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00012170 File Offset: 0x00010370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189007, RefRangeEnd = 1189008, XrefRangeStart = 1188992, XrefRangeEnd = 1189007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string HexEscape(char character)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref character;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_HexEscape_Public_Static_String_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000121C0 File Offset: 0x000103C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189028, RefRangeEnd = 1189029, XrefRangeStart = 1189008, XrefRangeEnd = 1189028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char HexUnescape(string pattern, ref int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_HexUnescape_Public_Static_Char_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001222C File Offset: 0x0001042C
		[CallerCount(0)]
		public unsafe static bool IsHexDigit(char digit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref digit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsHexDigit_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00012280 File Offset: 0x00010480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189029, XrefRangeEnd = 1189037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsHexEncoding(string pattern, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsHexEncoding_Public_Static_Boolean_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000122EC File Offset: 0x000104EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189037, XrefRangeEnd = 1189050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Uri.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00012344 File Offset: 0x00010544
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189054, RefRangeEnd = 1189055, XrefRangeStart = 1189050, XrefRangeEnd = 1189054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EscapeString(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EscapeString_Protected_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00012398 File Offset: 0x00010598
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1189092, RefRangeEnd = 1189097, XrefRangeStart = 1189055, XrefRangeEnd = 1189092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EscapeString(string str, bool escapeReserved, bool escapeHex, bool escapeBrackets)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref escapeReserved;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref escapeHex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref escapeBrackets;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EscapeString_Internal_Static_String_String_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00012424 File Offset: 0x00010624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189097, XrefRangeEnd = 1189108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Parse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_Parse_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00012468 File Offset: 0x00010668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189108, XrefRangeEnd = 1189203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Unescape(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_Unescape_Protected_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000124CC File Offset: 0x000106CC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1189221, RefRangeEnd = 1189229, XrefRangeStart = 1189203, XrefRangeEnd = 1189221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Unescape(string str, bool excludeSharp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref excludeSharp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_Unescape_Internal_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00012544 File Offset: 0x00010744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189229, XrefRangeEnd = 1189259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAsWindowsUNC(string uriString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ParseAsWindowsUNC_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000125A0 File Offset: 0x000107A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189259, XrefRangeEnd = 1189287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAsWindowsAbsoluteFilePath(string uriString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ParseAsWindowsAbsoluteFilePath_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000125FC File Offset: 0x000107FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189287, XrefRangeEnd = 1189312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAsUnixAbsoluteFilePath(string uriString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ParseAsUnixAbsoluteFilePath_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00012658 File Offset: 0x00010858
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1189460, RefRangeEnd = 1189462, XrefRangeStart = 1189312, XrefRangeEnd = 1189460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Parse(string uriString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_Parse_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x000126B4 File Offset: 0x000108B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189500, RefRangeEnd = 1189501, XrefRangeStart = 1189462, XrefRangeEnd = 1189500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Reduce(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_Reduce_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00012708 File Offset: 0x00010908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189501, XrefRangeEnd = 1189512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetSchemeDelimiter(string scheme)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(scheme);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetSchemeDelimiter_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001275C File Offset: 0x0001095C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189523, RefRangeEnd = 1189524, XrefRangeStart = 1189512, XrefRangeEnd = 1189523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetDefaultPort(string scheme)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(scheme);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetDefaultPort_Internal_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000127B4 File Offset: 0x000109B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189524, XrefRangeEnd = 1189540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetOpaqueWiseSchemeDelimiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetOpaqueWiseSchemeDelimiter_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00012800 File Offset: 0x00010A00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189557, RefRangeEnd = 1189558, XrefRangeStart = 1189540, XrefRangeEnd = 1189557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPredefinedScheme(string scheme)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(scheme);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsPredefinedScheme_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00012858 File Offset: 0x00010A58
		// Note: this type is marked as 'beforefieldinit'.
		static Uri()
		{
			Il2CppClassPointerStore<Uri>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Security", "Uri");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Uri>.NativeClassPtr);
			Uri.NativeFieldInfoPtr_isUnixFilePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "isUnixFilePath");
			Uri.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "source");
			Uri.NativeFieldInfoPtr_scheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "scheme");
			Uri.NativeFieldInfoPtr_host = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "host");
			Uri.NativeFieldInfoPtr_port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "port");
			Uri.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "path");
			Uri.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "query");
			Uri.NativeFieldInfoPtr_fragment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "fragment");
			Uri.NativeFieldInfoPtr_userinfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "userinfo");
			Uri.NativeFieldInfoPtr_isUnc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "isUnc");
			Uri.NativeFieldInfoPtr_isOpaquePart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "isOpaquePart");
			Uri.NativeFieldInfoPtr_userEscaped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "userEscaped");
			Uri.NativeFieldInfoPtr_cachedToString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "cachedToString");
			Uri.NativeFieldInfoPtr_cachedLocalPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "cachedLocalPath");
			Uri.NativeFieldInfoPtr_cachedHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "cachedHashCode");
			Uri.NativeFieldInfoPtr_reduce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "reduce");
			Uri.NativeFieldInfoPtr_hexUpperChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "hexUpperChars");
			Uri.NativeFieldInfoPtr_SchemeDelimiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "SchemeDelimiter");
			Uri.NativeFieldInfoPtr_UriSchemeFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeFile");
			Uri.NativeFieldInfoPtr_UriSchemeFtp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeFtp");
			Uri.NativeFieldInfoPtr_UriSchemeGopher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeGopher");
			Uri.NativeFieldInfoPtr_UriSchemeHttp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeHttp");
			Uri.NativeFieldInfoPtr_UriSchemeHttps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeHttps");
			Uri.NativeFieldInfoPtr_UriSchemeMailto = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeMailto");
			Uri.NativeFieldInfoPtr_UriSchemeNews = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeNews");
			Uri.NativeFieldInfoPtr_UriSchemeNntp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeNntp");
			Uri.NativeFieldInfoPtr_schemes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "schemes");
			Uri.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663612);
			Uri.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663613);
			Uri.NativeMethodInfoPtr_get_AbsolutePath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663614);
			Uri.NativeMethodInfoPtr_get_IsFile_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663615);
			Uri.NativeMethodInfoPtr_get_IsUnc_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663616);
			Uri.NativeMethodInfoPtr_get_LocalPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663617);
			Uri.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663618);
			Uri.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663619);
			Uri.NativeMethodInfoPtr_GetLeftPart_Public_String_UriPartial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663620);
			Uri.NativeMethodInfoPtr_FromHex_Public_Static_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663621);
			Uri.NativeMethodInfoPtr_HexEscape_Public_Static_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663622);
			Uri.NativeMethodInfoPtr_HexUnescape_Public_Static_Char_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663623);
			Uri.NativeMethodInfoPtr_IsHexDigit_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663624);
			Uri.NativeMethodInfoPtr_IsHexEncoding_Public_Static_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663625);
			Uri.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663626);
			Uri.NativeMethodInfoPtr_EscapeString_Protected_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663627);
			Uri.NativeMethodInfoPtr_EscapeString_Internal_Static_String_String_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663628);
			Uri.NativeMethodInfoPtr_Parse_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663629);
			Uri.NativeMethodInfoPtr_Unescape_Protected_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663630);
			Uri.NativeMethodInfoPtr_Unescape_Internal_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663631);
			Uri.NativeMethodInfoPtr_ParseAsWindowsUNC_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663632);
			Uri.NativeMethodInfoPtr_ParseAsWindowsAbsoluteFilePath_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663633);
			Uri.NativeMethodInfoPtr_ParseAsUnixAbsoluteFilePath_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663634);
			Uri.NativeMethodInfoPtr_Parse_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663635);
			Uri.NativeMethodInfoPtr_Reduce_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663636);
			Uri.NativeMethodInfoPtr_GetSchemeDelimiter_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663637);
			Uri.NativeMethodInfoPtr_GetDefaultPort_Internal_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663638);
			Uri.NativeMethodInfoPtr_GetOpaqueWiseSchemeDelimiter_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663639);
			Uri.NativeMethodInfoPtr_IsPredefinedScheme_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100663640);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000215C File Offset: 0x0000035C
		public Uri(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00012CE8 File Offset: 0x00010EE8
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00012D10 File Offset: 0x00010F10
		public unsafe bool isUnixFilePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_isUnixFilePath);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_isUnixFilePath)) = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00012D34 File Offset: 0x00010F34
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00012D5D File Offset: 0x00010F5D
		public unsafe string source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_source);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_source), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00012D84 File Offset: 0x00010F84
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00012DAD File Offset: 0x00010FAD
		public unsafe string scheme
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_scheme);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_scheme), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00012DD4 File Offset: 0x00010FD4
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00012DFD File Offset: 0x00010FFD
		public unsafe string host
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_host);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_host), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00012E24 File Offset: 0x00011024
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00012E4C File Offset: 0x0001104C
		public unsafe int port
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_port);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_port)) = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00012E70 File Offset: 0x00011070
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00012E99 File Offset: 0x00011099
		public unsafe string path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00012EC0 File Offset: 0x000110C0
		// (set) Token: 0x0600030F RID: 783 RVA: 0x00012EE9 File Offset: 0x000110E9
		public unsafe string query
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_query);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00012F10 File Offset: 0x00011110
		// (set) Token: 0x06000311 RID: 785 RVA: 0x00012F39 File Offset: 0x00011139
		public unsafe string fragment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_fragment);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_fragment), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00012F60 File Offset: 0x00011160
		// (set) Token: 0x06000313 RID: 787 RVA: 0x00012F89 File Offset: 0x00011189
		public unsafe string userinfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_userinfo);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_userinfo), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00012FB0 File Offset: 0x000111B0
		// (set) Token: 0x06000315 RID: 789 RVA: 0x00012FD8 File Offset: 0x000111D8
		public unsafe bool isUnc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_isUnc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_isUnc)) = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00012FFC File Offset: 0x000111FC
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00013024 File Offset: 0x00011224
		public unsafe bool isOpaquePart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_isOpaquePart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_isOpaquePart)) = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00013048 File Offset: 0x00011248
		// (set) Token: 0x06000319 RID: 793 RVA: 0x00013070 File Offset: 0x00011270
		public unsafe bool userEscaped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_userEscaped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_userEscaped)) = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00013094 File Offset: 0x00011294
		// (set) Token: 0x0600031B RID: 795 RVA: 0x000130BD File Offset: 0x000112BD
		public unsafe string cachedToString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_cachedToString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_cachedToString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600031C RID: 796 RVA: 0x000130E4 File Offset: 0x000112E4
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0001310D File Offset: 0x0001130D
		public unsafe string cachedLocalPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_cachedLocalPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_cachedLocalPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00013134 File Offset: 0x00011334
		// (set) Token: 0x0600031F RID: 799 RVA: 0x0001315C File Offset: 0x0001135C
		public unsafe int cachedHashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_cachedHashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_cachedHashCode)) = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00013180 File Offset: 0x00011380
		// (set) Token: 0x06000321 RID: 801 RVA: 0x000131A8 File Offset: 0x000113A8
		public unsafe bool reduce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_reduce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_reduce)) = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000322 RID: 802 RVA: 0x000131CC File Offset: 0x000113CC
		// (set) Token: 0x06000323 RID: 803 RVA: 0x000131EC File Offset: 0x000113EC
		public unsafe static string hexUpperChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_hexUpperChars, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_hexUpperChars, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00013204 File Offset: 0x00011404
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00013224 File Offset: 0x00011424
		public unsafe static string SchemeDelimiter
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_SchemeDelimiter, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_SchemeDelimiter, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0001323C File Offset: 0x0001143C
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0001325C File Offset: 0x0001145C
		public unsafe static string UriSchemeFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00013274 File Offset: 0x00011474
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00013294 File Offset: 0x00011494
		public unsafe static string UriSchemeFtp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeFtp, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeFtp, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600032A RID: 810 RVA: 0x000132AC File Offset: 0x000114AC
		// (set) Token: 0x0600032B RID: 811 RVA: 0x000132CC File Offset: 0x000114CC
		public unsafe static string UriSchemeGopher
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeGopher, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeGopher, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600032C RID: 812 RVA: 0x000132E4 File Offset: 0x000114E4
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00013304 File Offset: 0x00011504
		public unsafe static string UriSchemeHttp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeHttp, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeHttp, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0001331C File Offset: 0x0001151C
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0001333C File Offset: 0x0001153C
		public unsafe static string UriSchemeHttps
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeHttps, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeHttps, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00013354 File Offset: 0x00011554
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00013374 File Offset: 0x00011574
		public unsafe static string UriSchemeMailto
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeMailto, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeMailto, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0001338C File Offset: 0x0001158C
		// (set) Token: 0x06000333 RID: 819 RVA: 0x000133AC File Offset: 0x000115AC
		public unsafe static string UriSchemeNews
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeNews, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeNews, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000334 RID: 820 RVA: 0x000133C4 File Offset: 0x000115C4
		// (set) Token: 0x06000335 RID: 821 RVA: 0x000133E4 File Offset: 0x000115E4
		public unsafe static string UriSchemeNntp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeNntp, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeNntp, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000133FC File Offset: 0x000115FC
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00013427 File Offset: 0x00011627
		public unsafe static Il2CppReferenceArray<Uri.UriScheme> schemes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_schemes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Uri.UriScheme>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_schemes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeFieldInfoPtr_isUnixFilePath;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr_scheme;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeFieldInfoPtr_host;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeFieldInfoPtr_port;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeFieldInfoPtr_path;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr_query;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr_fragment;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr_userinfo;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr_isUnc;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_isOpaquePart;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_userEscaped;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr_cachedToString;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeFieldInfoPtr_cachedLocalPath;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeFieldInfoPtr_cachedHashCode;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeFieldInfoPtr_reduce;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeFieldInfoPtr_hexUpperChars;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeFieldInfoPtr_SchemeDelimiter;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeFile;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeFtp;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeGopher;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeHttp;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeHttps;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeMailto;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeNews;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeNntp;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeFieldInfoPtr_schemes;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_get_AbsolutePath_Public_get_String_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFile_Public_get_Boolean_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUnc_Public_get_Boolean_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalPath_Public_get_String_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_GetLeftPart_Public_String_UriPartial_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_FromHex_Public_Static_Int32_Char_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_HexEscape_Public_Static_String_Char_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_HexUnescape_Public_Static_Char_String_byref_Int32_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_IsHexDigit_Public_Static_Boolean_Char_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_IsHexEncoding_Public_Static_Boolean_String_Int32_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_EscapeString_Protected_Static_String_String_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_EscapeString_Internal_Static_String_String_Boolean_Boolean_Boolean_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Protected_Void_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_Unescape_Protected_String_String_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_Unescape_Internal_String_String_Boolean_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_ParseAsWindowsUNC_Private_Void_String_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_ParseAsWindowsAbsoluteFilePath_Private_Void_String_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_ParseAsUnixAbsoluteFilePath_Private_Void_String_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Private_Void_String_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_Reduce_Private_Static_String_String_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_GetSchemeDelimiter_Internal_Static_String_String_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPort_Internal_Static_Int32_String_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_GetOpaqueWiseSchemeDelimiter_Private_String_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_IsPredefinedScheme_Private_Static_Boolean_String_0;

		// Token: 0x02000064 RID: 100
		public sealed class UriScheme : ValueType
		{
			// Token: 0x06000338 RID: 824 RVA: 0x0001343C File Offset: 0x0001163C
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1188870, RefRangeEnd = 1188879, XrefRangeStart = 1188868, XrefRangeEnd = 1188870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UriScheme(string s, string d, int p)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(d);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.UriScheme.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000339 RID: 825 RVA: 0x000134D0 File Offset: 0x000116D0
			// Note: this type is marked as 'beforefieldinit'.
			static UriScheme()
			{
				Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriScheme");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr);
				Uri.UriScheme.NativeFieldInfoPtr_scheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr, "scheme");
				Uri.UriScheme.NativeFieldInfoPtr_delimiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr, "delimiter");
				Uri.UriScheme.NativeFieldInfoPtr_defaultPort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr, "defaultPort");
				Uri.UriScheme.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr, 100663642);
			}

			// Token: 0x0600033A RID: 826 RVA: 0x00007B0B File Offset: 0x00005D0B
			public UriScheme(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600033B RID: 827 RVA: 0x0001354B File Offset: 0x0001174B
			public UriScheme()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri.UriScheme>.NativeClassPtr))
			{
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x0600033C RID: 828 RVA: 0x00013560 File Offset: 0x00011760
			// (set) Token: 0x0600033D RID: 829 RVA: 0x00013589 File Offset: 0x00011789
			public unsafe string scheme
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriScheme.NativeFieldInfoPtr_scheme);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriScheme.NativeFieldInfoPtr_scheme), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x0600033E RID: 830 RVA: 0x000135B0 File Offset: 0x000117B0
			// (set) Token: 0x0600033F RID: 831 RVA: 0x000135D9 File Offset: 0x000117D9
			public unsafe string delimiter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriScheme.NativeFieldInfoPtr_delimiter);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriScheme.NativeFieldInfoPtr_delimiter), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06000340 RID: 832 RVA: 0x00013600 File Offset: 0x00011800
			// (set) Token: 0x06000341 RID: 833 RVA: 0x00013628 File Offset: 0x00011828
			public unsafe int defaultPort
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriScheme.NativeFieldInfoPtr_defaultPort);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriScheme.NativeFieldInfoPtr_defaultPort)) = value;
				}
			}

			// Token: 0x040003B0 RID: 944
			private static readonly IntPtr NativeFieldInfoPtr_scheme;

			// Token: 0x040003B1 RID: 945
			private static readonly IntPtr NativeFieldInfoPtr_delimiter;

			// Token: 0x040003B2 RID: 946
			private static readonly IntPtr NativeFieldInfoPtr_defaultPort;

			// Token: 0x040003B3 RID: 947
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;
		}
	}
}
