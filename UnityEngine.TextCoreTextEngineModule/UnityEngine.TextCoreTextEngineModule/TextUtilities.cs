using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000041 RID: 65
	public static class TextUtilities : Object
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x0001A13C File Offset: 0x0001833C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1047580, RefRangeEnd = 1047591, XrefRangeStart = 1047577, XrefRangeEnd = 1047580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToUpperFast(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_ToUpperFast_Internal_Static_Char_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001A190 File Offset: 0x00018390
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1047594, RefRangeEnd = 1047601, XrefRangeStart = 1047591, XrefRangeEnd = 1047594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUpperASCIIFast(uint c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_ToUpperASCIIFast_Internal_Static_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001A1E4 File Offset: 0x000183E4
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1047606, RefRangeEnd = 1047624, XrefRangeStart = 1047601, XrefRangeEnd = 1047606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetHashCodeCaseInSensitive(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetHashCodeCaseInSensitive_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001A23C File Offset: 0x0001843C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047635, RefRangeEnd = 1047636, XrefRangeStart = 1047624, XrefRangeEnd = 1047635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UintToString(this List<uint> unicodes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unicodes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_UintToString_Internal_Static_String_List_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001A290 File Offset: 0x00018490
		// Note: this type is marked as 'beforefieldinit'.
		static TextUtilities()
		{
			Il2CppClassPointerStore<TextUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr);
			TextUtilities.NativeMethodInfoPtr_ToUpperFast_Internal_Static_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100663657);
			TextUtilities.NativeMethodInfoPtr_ToUpperASCIIFast_Internal_Static_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100663658);
			TextUtilities.NativeMethodInfoPtr_GetHashCodeCaseInSensitive_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100663659);
			TextUtilities.NativeMethodInfoPtr_UintToString_Internal_Static_String_List_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100663660);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0000233C File Offset: 0x0000053C
		public TextUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001A310 File Offset: 0x00018510
		public static int NextPowerOfTwo(int v)
		{
			v |= v >> 16;
			v |= v >> 8;
			v |= v >> 4;
			v |= v >> 2;
			v |= v >> 1;
			return v + 1;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001A34C File Offset: 0x0001854C
		public static char ToLowerFast(char c)
		{
			bool flag = (int)c > "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-".Length - 1;
			char c2;
			if (flag)
			{
				c2 = c;
			}
			else
			{
				c2 = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-".get_Chars((int)c);
			}
			return c2;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001A380 File Offset: 0x00018580
		public static uint ToLowerASCIIFast(uint c)
		{
			bool flag = (ulong)c > (ulong)((long)("-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-".Length - 1));
			uint num;
			if (flag)
			{
				num = c;
			}
			else
			{
				num = (uint)"-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-".get_Chars((int)c);
			}
			return num;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001A3B8 File Offset: 0x000185B8
		public static int GetHashCodeCaseSensitive(string s)
		{
			int num = 0;
			for (int i = 0; i < s.Length; i++)
			{
				num = ((num << 5) + num) ^ (int)s.get_Chars(i);
			}
			return num;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001A3F0 File Offset: 0x000185F0
		public static uint GetSimpleHashCodeLowercase(string s)
		{
			uint num = 0U;
			for (int i = 0; i < s.Length; i++)
			{
				num = ((num << 5) + num) ^ (uint)TextUtilities.ToLowerFast(s.get_Chars(i));
			}
			return num;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001A430 File Offset: 0x00018630
		public static uint ConvertToUTF32(uint highSurrogate, uint lowSurrogate)
		{
			return (highSurrogate - 55296U) * 1024U + (lowSurrogate - 56320U + 65536U);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001A460 File Offset: 0x00018660
		public static uint ReadUTF16(Il2CppStructArray<uint> text, int index)
		{
			uint num = 0U;
			num += TextUtilities.HexToInt(text[index]) << 12;
			num += TextUtilities.HexToInt(text[index + 1]) << 8;
			num += TextUtilities.HexToInt(text[index + 2]) << 4;
			return num + TextUtilities.HexToInt(text[index + 3]);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001A4B4 File Offset: 0x000186B4
		public static uint ReadUTF32(Il2CppStructArray<uint> text, int index)
		{
			uint num = 0U;
			num += TextUtilities.HexToInt(text[index]) << 30;
			num += TextUtilities.HexToInt(text[index + 1]) << 24;
			num += TextUtilities.HexToInt(text[index + 2]) << 20;
			num += TextUtilities.HexToInt(text[index + 3]) << 16;
			num += TextUtilities.HexToInt(text[index + 4]) << 12;
			num += TextUtilities.HexToInt(text[index + 5]) << 8;
			num += TextUtilities.HexToInt(text[index + 6]) << 4;
			return num + TextUtilities.HexToInt(text[index + 7]);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001A54C File Offset: 0x0001874C
		public static uint HexToInt(char hex)
		{
			switch (hex)
			{
			case '0':
				return 0U;
			case '1':
				return 1U;
			case '2':
				return 2U;
			case '3':
				return 3U;
			case '4':
				return 4U;
			case '5':
				return 5U;
			case '6':
				return 6U;
			case '7':
				return 7U;
			case '8':
				return 8U;
			case '9':
				return 9U;
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
				break;
			case 'A':
				return 10U;
			case 'B':
				return 11U;
			case 'C':
				return 12U;
			case 'D':
				return 13U;
			case 'E':
				return 14U;
			case 'F':
				return 15U;
			default:
				switch (hex)
				{
				case 'a':
					return 10U;
				case 'b':
					return 11U;
				case 'c':
					return 12U;
				case 'd':
					return 13U;
				case 'e':
					return 14U;
				case 'f':
					return 15U;
				}
				break;
			}
			return 15U;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001A654 File Offset: 0x00018854
		public static uint StringHexToInt(string s)
		{
			uint num = 0U;
			int length = s.Length;
			for (int i = 0; i < length; i++)
			{
				num += TextUtilities.HexToInt(s.get_Chars(i)) * (uint)Mathf.Pow(16f, (float)(length - 1 - i));
			}
			return num;
		}

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeMethodInfoPtr_ToUpperFast_Internal_Static_Char_Char_0;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr_ToUpperASCIIFast_Internal_Static_UInt32_UInt32_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCodeCaseInSensitive_Public_Static_Int32_String_0;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeMethodInfoPtr_UintToString_Internal_Static_String_List_1_UInt32_0;
	}
}
