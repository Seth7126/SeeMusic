using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F6 RID: 246
	public sealed class RegexParser : Object
	{
		// Token: 0x06000C6A RID: 3178 RVA: 0x0003FF24 File Offset: 0x0003E124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575987, XrefRangeEnd = 576020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexTree Parse(string re, RegexOptions op)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(re);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_Parse_Public_Static_RegexTree_String_RegexOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexTree>(intPtr3) : null;
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0003FF98 File Offset: 0x0003E198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576020, XrefRangeEnd = 576041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexReplacement ParseReplacement(string rep, Hashtable caps, int capsize, Hashtable capnames, RegexOptions op)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rep);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caps);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capsize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capnames);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ParseReplacement_Public_Static_RegexReplacement_String_Hashtable_Int32_Hashtable_RegexOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexReplacement>(intPtr3) : null;
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0004004C File Offset: 0x0003E24C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576062, RefRangeEnd = 576063, XrefRangeStart = 576041, XrefRangeEnd = 576062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Escape(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_Escape_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x000400A0 File Offset: 0x0003E2A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576083, RefRangeEnd = 576084, XrefRangeStart = 576063, XrefRangeEnd = 576083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Unescape(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_Unescape_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x000400F4 File Offset: 0x0003E2F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 576106, RefRangeEnd = 576110, XrefRangeStart = 576084, XrefRangeEnd = 576106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexParser(CultureInfo culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexParser>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr__ctor_Private_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00040158 File Offset: 0x0003E358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576110, XrefRangeEnd = 576113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPattern(string Re)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(Re);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_SetPattern_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x000401B4 File Offset: 0x0003E3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576113, XrefRangeEnd = 576119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset(RegexOptions topopts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref topopts;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_Reset_Private_Void_RegexOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00040208 File Offset: 0x0003E408
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576202, RefRangeEnd = 576203, XrefRangeStart = 576119, XrefRangeEnd = 576202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ScanRegex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanRegex_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00040260 File Offset: 0x0003E460
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576216, RefRangeEnd = 576218, XrefRangeStart = 576203, XrefRangeEnd = 576216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ScanReplacement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanReplacement_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x000402B8 File Offset: 0x0003E4B8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 576267, RefRangeEnd = 576272, XrefRangeStart = 576218, XrefRangeEnd = 576267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref caseInsensitive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scanOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanCharClass_Private_RegexCharClass_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexCharClass>(intPtr3) : null;
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00040334 File Offset: 0x0003E534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576343, RefRangeEnd = 576344, XrefRangeStart = 576272, XrefRangeEnd = 576343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ScanGroupOpen()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanGroupOpen_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0004038C File Offset: 0x0003E58C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 576368, RefRangeEnd = 576374, XrefRangeStart = 576344, XrefRangeEnd = 576368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanBlank()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanBlank_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x000403D0 File Offset: 0x0003E5D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576401, RefRangeEnd = 576402, XrefRangeStart = 576374, XrefRangeEnd = 576401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ScanBackslash(bool scanOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scanOnly;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanBackslash_Private_RegexNode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00040438 File Offset: 0x0003E638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576421, RefRangeEnd = 576422, XrefRangeStart = 576402, XrefRangeEnd = 576421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ScanBasicBackslash(bool scanOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scanOnly;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanBasicBackslash_Private_RegexNode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x000404A0 File Offset: 0x0003E6A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576434, RefRangeEnd = 576435, XrefRangeStart = 576422, XrefRangeEnd = 576434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ScanDollar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanDollar_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x000404F8 File Offset: 0x0003E6F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 576442, RefRangeEnd = 576447, XrefRangeStart = 576435, XrefRangeEnd = 576442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ScanCapname()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanCapname_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00040544 File Offset: 0x0003E744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576447, XrefRangeEnd = 576448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char ScanOctal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanOctal_Private_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00040594 File Offset: 0x0003E794
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 576450, RefRangeEnd = 576457, XrefRangeStart = 576448, XrefRangeEnd = 576450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ScanDecimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanDecimal_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000405E4 File Offset: 0x0003E7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576457, XrefRangeEnd = 576462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char ScanHex(int c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanHex_Private_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00040648 File Offset: 0x0003E848
		[CallerCount(0)]
		public unsafe static int HexDigit(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_HexDigit_Private_Static_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0004069C File Offset: 0x0003E89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576462, XrefRangeEnd = 576463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char ScanControl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanControl_Private_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x000406EC File Offset: 0x0003E8EC
		[CallerCount(0)]
		public unsafe bool IsOnlyTopOption(RegexOptions option)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref option;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsOnlyTopOption_Private_Boolean_RegexOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00040750 File Offset: 0x0003E950
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576472, RefRangeEnd = 576474, XrefRangeStart = 576463, XrefRangeEnd = 576472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanOptions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00040794 File Offset: 0x0003E994
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576477, RefRangeEnd = 576479, XrefRangeStart = 576474, XrefRangeEnd = 576477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char ScanCharEscape()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ScanCharEscape_Private_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x000407E4 File Offset: 0x0003E9E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576487, RefRangeEnd = 576489, XrefRangeStart = 576479, XrefRangeEnd = 576487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ParseProperty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_ParseProperty_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00040830 File Offset: 0x0003EA30
		[CallerCount(0)]
		public unsafe int TypeFromCode(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_TypeFromCode_Private_Int32_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00040894 File Offset: 0x0003EA94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576489, RefRangeEnd = 576490, XrefRangeStart = 576489, XrefRangeEnd = 576489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexOptions OptionFromCode(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_OptionFromCode_Private_Static_RegexOptions_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x000408E8 File Offset: 0x0003EAE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576550, RefRangeEnd = 576551, XrefRangeStart = 576490, XrefRangeEnd = 576550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CountCaptures()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_CountCaptures_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0004092C File Offset: 0x0003EB2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 576558, RefRangeEnd = 576561, XrefRangeStart = 576551, XrefRangeEnd = 576558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoteCaptureSlot(int i, int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_NoteCaptureSlot_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00040994 File Offset: 0x0003EB94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576579, RefRangeEnd = 576580, XrefRangeStart = 576561, XrefRangeEnd = 576579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoteCaptureName(string name, int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_NoteCaptureName_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00040A00 File Offset: 0x0003EC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576580, XrefRangeEnd = 576582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoteCaptures(Hashtable caps, int capsize, Hashtable capnames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(caps);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capsize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capnames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_NoteCaptures_Private_Void_Hashtable_Int32_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00040A84 File Offset: 0x0003EC84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576659, RefRangeEnd = 576660, XrefRangeStart = 576582, XrefRangeEnd = 576659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignNameSlots()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AssignNameSlots_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00040AC8 File Offset: 0x0003ECC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 576663, RefRangeEnd = 576666, XrefRangeStart = 576660, XrefRangeEnd = 576663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CaptureSlotFromName(string capname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(capname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_CaptureSlotFromName_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00040B30 File Offset: 0x0003ED30
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 576667, RefRangeEnd = 576676, XrefRangeStart = 576666, XrefRangeEnd = 576667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCaptureSlot(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsCaptureSlot_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00040B94 File Offset: 0x0003ED94
		[CallerCount(0)]
		public unsafe bool IsCaptureName(string capname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(capname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsCaptureName_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00040BFC File Offset: 0x0003EDFC
		[CallerCount(0)]
		public unsafe bool UseOptionN()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_UseOptionN_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00040C4C File Offset: 0x0003EE4C
		[CallerCount(0)]
		public unsafe bool UseOptionI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_UseOptionI_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00040C9C File Offset: 0x0003EE9C
		[CallerCount(0)]
		public unsafe bool UseOptionM()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_UseOptionM_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00040CEC File Offset: 0x0003EEEC
		[CallerCount(0)]
		public unsafe bool UseOptionS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_UseOptionS_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00040D3C File Offset: 0x0003EF3C
		[CallerCount(0)]
		public unsafe bool UseOptionX()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_UseOptionX_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00040D8C File Offset: 0x0003EF8C
		[CallerCount(0)]
		public unsafe bool UseOptionE()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_UseOptionE_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00040DDC File Offset: 0x0003EFDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576677, RefRangeEnd = 576679, XrefRangeStart = 576676, XrefRangeEnd = 576677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSpecial(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsSpecial_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00040E30 File Offset: 0x0003F030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576680, RefRangeEnd = 576681, XrefRangeStart = 576679, XrefRangeEnd = 576680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsStopperX(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsStopperX_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00040E84 File Offset: 0x0003F084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576682, RefRangeEnd = 576683, XrefRangeStart = 576681, XrefRangeEnd = 576682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsQuantifier(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsQuantifier_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00040ED8 File Offset: 0x0003F0D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 576687, RefRangeEnd = 576690, XrefRangeStart = 576683, XrefRangeEnd = 576687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTrueQuantifier()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsTrueQuantifier_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00040F28 File Offset: 0x0003F128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576690, XrefRangeEnd = 576691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSpace(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsSpace_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00040F7C File Offset: 0x0003F17C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576692, RefRangeEnd = 576694, XrefRangeStart = 576691, XrefRangeEnd = 576692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMetachar(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_IsMetachar_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00040FD0 File Offset: 0x0003F1D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576711, RefRangeEnd = 576713, XrefRangeStart = 576694, XrefRangeEnd = 576711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddConcatenate(int pos, int cch, bool isReplacement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cch;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isReplacement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddConcatenate_Private_Void_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0004104C File Offset: 0x0003F24C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576718, RefRangeEnd = 576719, XrefRangeStart = 576713, XrefRangeEnd = 576718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_PushGroup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00041090 File Offset: 0x0003F290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576726, RefRangeEnd = 576727, XrefRangeStart = 576719, XrefRangeEnd = 576726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_PopGroup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x000410D4 File Offset: 0x0003F2D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 576727, RefRangeEnd = 576730, XrefRangeStart = 576727, XrefRangeEnd = 576727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EmptyStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_EmptyStack_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00041124 File Offset: 0x0003F324
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576741, RefRangeEnd = 576743, XrefRangeStart = 576730, XrefRangeEnd = 576741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartGroup(RegexNode openGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(openGroup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_StartGroup_Private_Void_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00041180 File Offset: 0x0003F380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576756, RefRangeEnd = 576757, XrefRangeStart = 576743, XrefRangeEnd = 576756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAlternate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddAlternate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000411C4 File Offset: 0x0003F3C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576760, RefRangeEnd = 576762, XrefRangeStart = 576757, XrefRangeEnd = 576760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddConcatenate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddConcatenate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00041208 File Offset: 0x0003F408
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576775, RefRangeEnd = 576776, XrefRangeStart = 576762, XrefRangeEnd = 576775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddConcatenate(bool lazy, int min, int max)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lazy;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddConcatenate_Private_Void_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00041284 File Offset: 0x0003F484
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode Unit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_Unit_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x000412DC File Offset: 0x0003F4DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576782, RefRangeEnd = 576783, XrefRangeStart = 576776, XrefRangeEnd = 576782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUnitOne(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddUnitOne_Private_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00041330 File Offset: 0x0003F530
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576789, RefRangeEnd = 576790, XrefRangeStart = 576783, XrefRangeEnd = 576789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUnitNotone(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddUnitNotone_Private_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00041384 File Offset: 0x0003F584
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576797, RefRangeEnd = 576799, XrefRangeStart = 576790, XrefRangeEnd = 576797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUnitSet(string cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(cc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddUnitSet_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x000413E0 File Offset: 0x0003F5E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUnitNode(RegexNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddUnitNode_Private_Void_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0004143C File Offset: 0x0003F63C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576805, RefRangeEnd = 576807, XrefRangeStart = 576799, XrefRangeEnd = 576805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUnitType(int type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddUnitType_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00041490 File Offset: 0x0003F690
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576824, RefRangeEnd = 576826, XrefRangeStart = 576807, XrefRangeEnd = 576824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_AddGroup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x000414D4 File Offset: 0x0003F6D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576828, RefRangeEnd = 576830, XrefRangeStart = 576826, XrefRangeEnd = 576828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_PushOptions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00041518 File Offset: 0x0003F718
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576838, RefRangeEnd = 576840, XrefRangeStart = 576830, XrefRangeEnd = 576838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_PopOptions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0004155C File Offset: 0x0003F75C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 576841, RefRangeEnd = 576842, XrefRangeStart = 576840, XrefRangeEnd = 576841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EmptyOptionsStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_EmptyOptionsStack_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x000415AC File Offset: 0x0003F7AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576847, RefRangeEnd = 576849, XrefRangeStart = 576842, XrefRangeEnd = 576847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopKeepOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_PopKeepOptions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000415F0 File Offset: 0x0003F7F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576856, RefRangeEnd = 576858, XrefRangeStart = 576849, XrefRangeEnd = 576856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArgumentException MakeException(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_MakeException_Private_ArgumentException_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentException>(intPtr3) : null;
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00041660 File Offset: 0x0003F860
		[CallerCount(0)]
		public unsafe int Textpos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_Textpos_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x000416B0 File Offset: 0x0003F8B0
		[CallerCount(0)]
		public unsafe void Textto(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_Textto_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00041704 File Offset: 0x0003F904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576858, XrefRangeEnd = 576860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char RightCharMoveRight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_RightCharMoveRight_Private_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00041754 File Offset: 0x0003F954
		[CallerCount(0)]
		public unsafe void MoveRight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_MoveRight_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00041798 File Offset: 0x0003F998
		[CallerCount(0)]
		public unsafe void MoveRight(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_MoveRight_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x000417EC File Offset: 0x0003F9EC
		[CallerCount(0)]
		public unsafe void MoveLeft()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_MoveLeft_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00041830 File Offset: 0x0003FA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576860, XrefRangeEnd = 576862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char CharAt(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_CharAt_Private_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00041894 File Offset: 0x0003FA94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576862, XrefRangeEnd = 576864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char RightChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_RightChar_Internal_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x000418E4 File Offset: 0x0003FAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576864, XrefRangeEnd = 576866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char RightChar(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_RightChar_Private_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00041948 File Offset: 0x0003FB48
		[CallerCount(0)]
		public unsafe int CharsRight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexParser.NativeMethodInfoPtr_CharsRight_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00041998 File Offset: 0x0003FB98
		// Note: this type is marked as 'beforefieldinit'.
		static RegexParser()
		{
			Il2CppClassPointerStore<RegexParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexParser>.NativeClassPtr);
			RegexParser.NativeFieldInfoPtr__stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_stack");
			RegexParser.NativeFieldInfoPtr__group = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_group");
			RegexParser.NativeFieldInfoPtr__alternation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_alternation");
			RegexParser.NativeFieldInfoPtr__concatenation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_concatenation");
			RegexParser.NativeFieldInfoPtr__unit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_unit");
			RegexParser.NativeFieldInfoPtr__pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_pattern");
			RegexParser.NativeFieldInfoPtr__currentPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_currentPos");
			RegexParser.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_culture");
			RegexParser.NativeFieldInfoPtr__autocap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_autocap");
			RegexParser.NativeFieldInfoPtr__capcount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_capcount");
			RegexParser.NativeFieldInfoPtr__captop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_captop");
			RegexParser.NativeFieldInfoPtr__capsize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_capsize");
			RegexParser.NativeFieldInfoPtr__caps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_caps");
			RegexParser.NativeFieldInfoPtr__capnames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_capnames");
			RegexParser.NativeFieldInfoPtr__capnumlist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_capnumlist");
			RegexParser.NativeFieldInfoPtr__capnamelist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_capnamelist");
			RegexParser.NativeFieldInfoPtr__options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_options");
			RegexParser.NativeFieldInfoPtr__optionsStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_optionsStack");
			RegexParser.NativeFieldInfoPtr__ignoreNextParen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "_ignoreNextParen");
			RegexParser.NativeFieldInfoPtr_s_category = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, "s_category");
			RegexParser.NativeMethodInfoPtr_Parse_Public_Static_RegexTree_String_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664781);
			RegexParser.NativeMethodInfoPtr_ParseReplacement_Public_Static_RegexReplacement_String_Hashtable_Int32_Hashtable_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664782);
			RegexParser.NativeMethodInfoPtr_Escape_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664783);
			RegexParser.NativeMethodInfoPtr_Unescape_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664784);
			RegexParser.NativeMethodInfoPtr__ctor_Private_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664785);
			RegexParser.NativeMethodInfoPtr_SetPattern_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664786);
			RegexParser.NativeMethodInfoPtr_Reset_Private_Void_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664787);
			RegexParser.NativeMethodInfoPtr_ScanRegex_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664788);
			RegexParser.NativeMethodInfoPtr_ScanReplacement_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664789);
			RegexParser.NativeMethodInfoPtr_ScanCharClass_Private_RegexCharClass_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664790);
			RegexParser.NativeMethodInfoPtr_ScanGroupOpen_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664791);
			RegexParser.NativeMethodInfoPtr_ScanBlank_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664792);
			RegexParser.NativeMethodInfoPtr_ScanBackslash_Private_RegexNode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664793);
			RegexParser.NativeMethodInfoPtr_ScanBasicBackslash_Private_RegexNode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664794);
			RegexParser.NativeMethodInfoPtr_ScanDollar_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664795);
			RegexParser.NativeMethodInfoPtr_ScanCapname_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664796);
			RegexParser.NativeMethodInfoPtr_ScanOctal_Private_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664797);
			RegexParser.NativeMethodInfoPtr_ScanDecimal_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664798);
			RegexParser.NativeMethodInfoPtr_ScanHex_Private_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664799);
			RegexParser.NativeMethodInfoPtr_HexDigit_Private_Static_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664800);
			RegexParser.NativeMethodInfoPtr_ScanControl_Private_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664801);
			RegexParser.NativeMethodInfoPtr_IsOnlyTopOption_Private_Boolean_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664802);
			RegexParser.NativeMethodInfoPtr_ScanOptions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664803);
			RegexParser.NativeMethodInfoPtr_ScanCharEscape_Private_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664804);
			RegexParser.NativeMethodInfoPtr_ParseProperty_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664805);
			RegexParser.NativeMethodInfoPtr_TypeFromCode_Private_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664806);
			RegexParser.NativeMethodInfoPtr_OptionFromCode_Private_Static_RegexOptions_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664807);
			RegexParser.NativeMethodInfoPtr_CountCaptures_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664808);
			RegexParser.NativeMethodInfoPtr_NoteCaptureSlot_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664809);
			RegexParser.NativeMethodInfoPtr_NoteCaptureName_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664810);
			RegexParser.NativeMethodInfoPtr_NoteCaptures_Private_Void_Hashtable_Int32_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664811);
			RegexParser.NativeMethodInfoPtr_AssignNameSlots_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664812);
			RegexParser.NativeMethodInfoPtr_CaptureSlotFromName_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664813);
			RegexParser.NativeMethodInfoPtr_IsCaptureSlot_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664814);
			RegexParser.NativeMethodInfoPtr_IsCaptureName_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664815);
			RegexParser.NativeMethodInfoPtr_UseOptionN_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664816);
			RegexParser.NativeMethodInfoPtr_UseOptionI_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664817);
			RegexParser.NativeMethodInfoPtr_UseOptionM_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664818);
			RegexParser.NativeMethodInfoPtr_UseOptionS_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664819);
			RegexParser.NativeMethodInfoPtr_UseOptionX_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664820);
			RegexParser.NativeMethodInfoPtr_UseOptionE_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664821);
			RegexParser.NativeMethodInfoPtr_IsSpecial_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664822);
			RegexParser.NativeMethodInfoPtr_IsStopperX_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664823);
			RegexParser.NativeMethodInfoPtr_IsQuantifier_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664824);
			RegexParser.NativeMethodInfoPtr_IsTrueQuantifier_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664825);
			RegexParser.NativeMethodInfoPtr_IsSpace_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664826);
			RegexParser.NativeMethodInfoPtr_IsMetachar_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664827);
			RegexParser.NativeMethodInfoPtr_AddConcatenate_Private_Void_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664828);
			RegexParser.NativeMethodInfoPtr_PushGroup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664829);
			RegexParser.NativeMethodInfoPtr_PopGroup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664830);
			RegexParser.NativeMethodInfoPtr_EmptyStack_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664831);
			RegexParser.NativeMethodInfoPtr_StartGroup_Private_Void_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664832);
			RegexParser.NativeMethodInfoPtr_AddAlternate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664833);
			RegexParser.NativeMethodInfoPtr_AddConcatenate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664834);
			RegexParser.NativeMethodInfoPtr_AddConcatenate_Private_Void_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664835);
			RegexParser.NativeMethodInfoPtr_Unit_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664836);
			RegexParser.NativeMethodInfoPtr_AddUnitOne_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664837);
			RegexParser.NativeMethodInfoPtr_AddUnitNotone_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664838);
			RegexParser.NativeMethodInfoPtr_AddUnitSet_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664839);
			RegexParser.NativeMethodInfoPtr_AddUnitNode_Private_Void_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664840);
			RegexParser.NativeMethodInfoPtr_AddUnitType_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664841);
			RegexParser.NativeMethodInfoPtr_AddGroup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664842);
			RegexParser.NativeMethodInfoPtr_PushOptions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664843);
			RegexParser.NativeMethodInfoPtr_PopOptions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664844);
			RegexParser.NativeMethodInfoPtr_EmptyOptionsStack_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664845);
			RegexParser.NativeMethodInfoPtr_PopKeepOptions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664846);
			RegexParser.NativeMethodInfoPtr_MakeException_Private_ArgumentException_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664847);
			RegexParser.NativeMethodInfoPtr_Textpos_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664848);
			RegexParser.NativeMethodInfoPtr_Textto_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664849);
			RegexParser.NativeMethodInfoPtr_RightCharMoveRight_Private_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664850);
			RegexParser.NativeMethodInfoPtr_MoveRight_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664851);
			RegexParser.NativeMethodInfoPtr_MoveRight_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664852);
			RegexParser.NativeMethodInfoPtr_MoveLeft_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664853);
			RegexParser.NativeMethodInfoPtr_CharAt_Private_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664854);
			RegexParser.NativeMethodInfoPtr_RightChar_Internal_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664855);
			RegexParser.NativeMethodInfoPtr_RightChar_Private_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664856);
			RegexParser.NativeMethodInfoPtr_CharsRight_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexParser>.NativeClassPtr, 100664857);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0004215C File Offset: 0x0004035C
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x00042190 File Offset: 0x00040390
		public unsafe RegexNode _stack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__stack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__stack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x000421B8 File Offset: 0x000403B8
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x000421EC File Offset: 0x000403EC
		public unsafe RegexNode _group
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__group);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__group), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x00042214 File Offset: 0x00040414
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x00042248 File Offset: 0x00040448
		public unsafe RegexNode _alternation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__alternation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__alternation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00042270 File Offset: 0x00040470
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x000422A4 File Offset: 0x000404A4
		public unsafe RegexNode _concatenation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__concatenation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__concatenation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x000422CC File Offset: 0x000404CC
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x00042300 File Offset: 0x00040500
		public unsafe RegexNode _unit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__unit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__unit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x00042328 File Offset: 0x00040528
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x00042351 File Offset: 0x00040551
		public unsafe string _pattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__pattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__pattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00042378 File Offset: 0x00040578
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x000423A0 File Offset: 0x000405A0
		public unsafe int _currentPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__currentPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__currentPos)) = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x000423C4 File Offset: 0x000405C4
		// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x000423F8 File Offset: 0x000405F8
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x00042420 File Offset: 0x00040620
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x00042448 File Offset: 0x00040648
		public unsafe int _autocap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__autocap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__autocap)) = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0004246C File Offset: 0x0004066C
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x00042494 File Offset: 0x00040694
		public unsafe int _capcount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capcount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capcount)) = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x000424B8 File Offset: 0x000406B8
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x000424E0 File Offset: 0x000406E0
		public unsafe int _captop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__captop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__captop)) = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00042504 File Offset: 0x00040704
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x0004252C File Offset: 0x0004072C
		public unsafe int _capsize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capsize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capsize)) = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x00042550 File Offset: 0x00040750
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x00042584 File Offset: 0x00040784
		public unsafe Hashtable _caps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__caps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__caps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x000425AC File Offset: 0x000407AC
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x000425E0 File Offset: 0x000407E0
		public unsafe Hashtable _capnames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capnames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capnames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x00042608 File Offset: 0x00040808
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x0004263C File Offset: 0x0004083C
		public unsafe Il2CppStructArray<int> _capnumlist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capnumlist);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capnumlist), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x00042664 File Offset: 0x00040864
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x00042698 File Offset: 0x00040898
		public unsafe List<string> _capnamelist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capnamelist);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__capnamelist), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x000426C0 File Offset: 0x000408C0
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x000426E8 File Offset: 0x000408E8
		public unsafe RegexOptions _options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__options);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__options)) = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x0004270C File Offset: 0x0004090C
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x00042740 File Offset: 0x00040940
		public unsafe List<RegexOptions> _optionsStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__optionsStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RegexOptions>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__optionsStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00042768 File Offset: 0x00040968
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x00042790 File Offset: 0x00040990
		public unsafe bool _ignoreNextParen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__ignoreNextParen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexParser.NativeFieldInfoPtr__ignoreNextParen)) = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x000427B4 File Offset: 0x000409B4
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x000427DF File Offset: 0x000409DF
		public unsafe static Il2CppStructArray<byte> s_category
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexParser.NativeFieldInfoPtr_s_category, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexParser.NativeFieldInfoPtr_s_category, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeFieldInfoPtr__stack;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeFieldInfoPtr__group;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeFieldInfoPtr__alternation;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeFieldInfoPtr__concatenation;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeFieldInfoPtr__unit;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeFieldInfoPtr__pattern;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeFieldInfoPtr__currentPos;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeFieldInfoPtr__autocap;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeFieldInfoPtr__capcount;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeFieldInfoPtr__captop;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeFieldInfoPtr__capsize;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeFieldInfoPtr__caps;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeFieldInfoPtr__capnames;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeFieldInfoPtr__capnumlist;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeFieldInfoPtr__capnamelist;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeFieldInfoPtr__options;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeFieldInfoPtr__optionsStack;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeFieldInfoPtr__ignoreNextParen;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeFieldInfoPtr_s_category;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_RegexTree_String_RegexOptions_0;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeMethodInfoPtr_ParseReplacement_Public_Static_RegexReplacement_String_Hashtable_Int32_Hashtable_RegexOptions_0;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeMethodInfoPtr_Escape_Public_Static_String_String_0;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeMethodInfoPtr_Unescape_Public_Static_String_String_0;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_CultureInfo_0;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeMethodInfoPtr_SetPattern_Private_Void_String_0;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_RegexOptions_0;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeMethodInfoPtr_ScanRegex_Private_RegexNode_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeMethodInfoPtr_ScanReplacement_Private_RegexNode_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_ScanCharClass_Private_RegexCharClass_Boolean_Boolean_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_ScanGroupOpen_Private_RegexNode_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_ScanBlank_Private_Void_0;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeMethodInfoPtr_ScanBackslash_Private_RegexNode_Boolean_0;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeMethodInfoPtr_ScanBasicBackslash_Private_RegexNode_Boolean_0;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeMethodInfoPtr_ScanDollar_Private_RegexNode_0;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeMethodInfoPtr_ScanCapname_Private_String_0;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeMethodInfoPtr_ScanOctal_Private_Char_0;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeMethodInfoPtr_ScanDecimal_Private_Int32_0;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeMethodInfoPtr_ScanHex_Private_Char_Int32_0;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeMethodInfoPtr_HexDigit_Private_Static_Int32_Char_0;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeMethodInfoPtr_ScanControl_Private_Char_0;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeMethodInfoPtr_IsOnlyTopOption_Private_Boolean_RegexOptions_0;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeMethodInfoPtr_ScanOptions_Private_Void_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeMethodInfoPtr_ScanCharEscape_Private_Char_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeMethodInfoPtr_ParseProperty_Private_String_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_TypeFromCode_Private_Int32_Char_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_OptionFromCode_Private_Static_RegexOptions_Char_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_CountCaptures_Private_Void_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_NoteCaptureSlot_Private_Void_Int32_Int32_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_NoteCaptureName_Private_Void_String_Int32_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_NoteCaptures_Private_Void_Hashtable_Int32_Hashtable_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_AssignNameSlots_Private_Void_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_CaptureSlotFromName_Private_Int32_String_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_IsCaptureSlot_Private_Boolean_Int32_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_IsCaptureName_Private_Boolean_String_0;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionN_Private_Boolean_0;

		// Token: 0x040009F7 RID: 2551
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionI_Private_Boolean_0;

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionM_Private_Boolean_0;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionS_Private_Boolean_0;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionX_Private_Boolean_0;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionE_Private_Boolean_0;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeMethodInfoPtr_IsSpecial_Private_Static_Boolean_Char_0;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeMethodInfoPtr_IsStopperX_Private_Static_Boolean_Char_0;

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeMethodInfoPtr_IsQuantifier_Private_Static_Boolean_Char_0;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeMethodInfoPtr_IsTrueQuantifier_Private_Boolean_0;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeMethodInfoPtr_IsSpace_Private_Static_Boolean_Char_0;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeMethodInfoPtr_IsMetachar_Private_Static_Boolean_Char_0;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeMethodInfoPtr_AddConcatenate_Private_Void_Int32_Int32_Boolean_0;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeMethodInfoPtr_PushGroup_Private_Void_0;

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeMethodInfoPtr_PopGroup_Private_Void_0;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeMethodInfoPtr_EmptyStack_Private_Boolean_0;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeMethodInfoPtr_StartGroup_Private_Void_RegexNode_0;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeMethodInfoPtr_AddAlternate_Private_Void_0;

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeMethodInfoPtr_AddConcatenate_Private_Void_0;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeMethodInfoPtr_AddConcatenate_Private_Void_Boolean_Int32_Int32_0;

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeMethodInfoPtr_Unit_Private_RegexNode_0;

		// Token: 0x04000A0B RID: 2571
		private static readonly IntPtr NativeMethodInfoPtr_AddUnitOne_Private_Void_Char_0;

		// Token: 0x04000A0C RID: 2572
		private static readonly IntPtr NativeMethodInfoPtr_AddUnitNotone_Private_Void_Char_0;

		// Token: 0x04000A0D RID: 2573
		private static readonly IntPtr NativeMethodInfoPtr_AddUnitSet_Private_Void_String_0;

		// Token: 0x04000A0E RID: 2574
		private static readonly IntPtr NativeMethodInfoPtr_AddUnitNode_Private_Void_RegexNode_0;

		// Token: 0x04000A0F RID: 2575
		private static readonly IntPtr NativeMethodInfoPtr_AddUnitType_Private_Void_Int32_0;

		// Token: 0x04000A10 RID: 2576
		private static readonly IntPtr NativeMethodInfoPtr_AddGroup_Private_Void_0;

		// Token: 0x04000A11 RID: 2577
		private static readonly IntPtr NativeMethodInfoPtr_PushOptions_Private_Void_0;

		// Token: 0x04000A12 RID: 2578
		private static readonly IntPtr NativeMethodInfoPtr_PopOptions_Private_Void_0;

		// Token: 0x04000A13 RID: 2579
		private static readonly IntPtr NativeMethodInfoPtr_EmptyOptionsStack_Private_Boolean_0;

		// Token: 0x04000A14 RID: 2580
		private static readonly IntPtr NativeMethodInfoPtr_PopKeepOptions_Private_Void_0;

		// Token: 0x04000A15 RID: 2581
		private static readonly IntPtr NativeMethodInfoPtr_MakeException_Private_ArgumentException_String_0;

		// Token: 0x04000A16 RID: 2582
		private static readonly IntPtr NativeMethodInfoPtr_Textpos_Private_Int32_0;

		// Token: 0x04000A17 RID: 2583
		private static readonly IntPtr NativeMethodInfoPtr_Textto_Private_Void_Int32_0;

		// Token: 0x04000A18 RID: 2584
		private static readonly IntPtr NativeMethodInfoPtr_RightCharMoveRight_Private_Char_0;

		// Token: 0x04000A19 RID: 2585
		private static readonly IntPtr NativeMethodInfoPtr_MoveRight_Private_Void_0;

		// Token: 0x04000A1A RID: 2586
		private static readonly IntPtr NativeMethodInfoPtr_MoveRight_Private_Void_Int32_0;

		// Token: 0x04000A1B RID: 2587
		private static readonly IntPtr NativeMethodInfoPtr_MoveLeft_Private_Void_0;

		// Token: 0x04000A1C RID: 2588
		private static readonly IntPtr NativeMethodInfoPtr_CharAt_Private_Char_Int32_0;

		// Token: 0x04000A1D RID: 2589
		private static readonly IntPtr NativeMethodInfoPtr_RightChar_Internal_Char_0;

		// Token: 0x04000A1E RID: 2590
		private static readonly IntPtr NativeMethodInfoPtr_RightChar_Private_Char_Int32_0;

		// Token: 0x04000A1F RID: 2591
		private static readonly IntPtr NativeMethodInfoPtr_CharsRight_Private_Int32_0;
	}
}
