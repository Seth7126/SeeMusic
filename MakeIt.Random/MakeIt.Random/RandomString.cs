using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x0200022F RID: 559
	public static class RandomString : Object
	{
		// Token: 0x06000EAD RID: 3757 RVA: 0x0005D080 File Offset: 0x0005B280
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 985368, RefRangeEnd = 985372, XrefRangeStart = 985360, XrefRangeEnd = 985368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string String(this IRandom random, int length, Il2CppStructArray<char> characters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(characters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_String_Public_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0005D100 File Offset: 0x0005B300
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 985520, RefRangeEnd = 985524, XrefRangeStart = 985372, XrefRangeEnd = 985520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string String(this IRandom random, int length, Il2CppStructArray<char> characters, char separator, float separatorProbability, bool allowSeparatorAtEnd = false, bool allowSeparatorAtBegin = false, bool forceSeparatorAtBegin = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(characters);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorProbability;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowSeparatorAtEnd;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowSeparatorAtBegin;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceSeparatorAtBegin;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_String_Public_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_Char_Single_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x0005D1E0 File Offset: 0x0005B3E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 985528, RefRangeEnd = 985531, XrefRangeStart = 985524, XrefRangeEnd = 985528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Characters(this IRandom random, Il2CppStructArray<char> buffer, int start, int length, Il2CppStructArray<char> characters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(characters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Characters_Public_Static_Void_IRandom_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x0005D280 File Offset: 0x0005B480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985531, XrefRangeEnd = 985541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Characters(this IRandom random, Il2CppStructArray<char> buffer, int start, int length, Il2CppStructArray<char> characters, char separator, float separatorProbability, bool allowSeparatorAtEnd = false, bool allowSeparatorAtBegin = false, bool forceSeparatorAtBegin = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(characters);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorProbability;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowSeparatorAtEnd;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowSeparatorAtBegin;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceSeparatorAtBegin;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Characters_Public_Static_Void_IRandom_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_Char_Single_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0005D384 File Offset: 0x0005B584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985541, XrefRangeEnd = 985552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BinaryString(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_BinaryString_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0005D3EC File Offset: 0x0005B5EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985552, XrefRangeEnd = 985563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string OctalString(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_OctalString_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0005D454 File Offset: 0x0005B654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985563, XrefRangeEnd = 985574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DecimalString(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_DecimalString_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0005D4BC File Offset: 0x0005B6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985574, XrefRangeEnd = 985579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetHexadecimalCharacters(RandomString.Casing casing)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref casing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_GetHexadecimalCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0005D518 File Offset: 0x0005B718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985579, XrefRangeEnd = 985594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string HexadecimalString(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_HexadecimalString_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0005D580 File Offset: 0x0005B780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985594, XrefRangeEnd = 985617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string HexadecimalString(this IRandom random, int length, RandomString.Casing casing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref casing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_HexadecimalString_Public_Static_String_IRandom_Int32_Casing_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0005D5FC File Offset: 0x0005B7FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985617, XrefRangeEnd = 985622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Base64String(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Base64String_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0005D664 File Offset: 0x0005B864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985622, XrefRangeEnd = 985661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Base64String(this IRandom random, int length, RandomString.Base64CharacterPairs characterPairs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref characterPairs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Base64String_Public_Static_String_IRandom_Int32_Base64CharacterPairs_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0005D6E0 File Offset: 0x0005B8E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 985672, RefRangeEnd = 985674, XrefRangeStart = 985661, XrefRangeEnd = 985672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Base64String(this IRandom random, int length, Il2CppStructArray<char> characters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(characters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Base64String_Private_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0005D760 File Offset: 0x0005B960
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 985678, RefRangeEnd = 985682, XrefRangeStart = 985674, XrefRangeEnd = 985678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetAlphaNumericCharacters(RandomString.Casing casing)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref casing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_GetAlphaNumericCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0005D7BC File Offset: 0x0005B9BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985682, XrefRangeEnd = 985687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphaNumericString(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0005D824 File Offset: 0x0005BA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985687, XrefRangeEnd = 985692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphaNumericString(this IRandom random, int length, char separator, float separatorProbability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorProbability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Char_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0005D8B0 File Offset: 0x0005BAB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985692, XrefRangeEnd = 985697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphaNumericString(this IRandom random, int length, RandomString.Casing casing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref casing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Casing_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0005D92C File Offset: 0x0005BB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985697, XrefRangeEnd = 985702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphaNumericString(this IRandom random, int length, RandomString.Casing casing, char separator, float separatorProbability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref casing;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorProbability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Casing_Char_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0005D9CC File Offset: 0x0005BBCC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 985706, RefRangeEnd = 985710, XrefRangeStart = 985702, XrefRangeEnd = 985706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetAlphabeticCharacters(RandomString.Casing casing)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref casing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_GetAlphabeticCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0005DA28 File Offset: 0x0005BC28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985710, XrefRangeEnd = 985715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphabeticString(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0005DA90 File Offset: 0x0005BC90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985715, XrefRangeEnd = 985720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphabeticString(this IRandom random, int length, char separator, float separatorProbability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorProbability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Char_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0005DB1C File Offset: 0x0005BD1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985720, XrefRangeEnd = 985725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphabeticString(this IRandom random, int length, RandomString.Casing casing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref casing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Casing_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0005DB98 File Offset: 0x0005BD98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985725, XrefRangeEnd = 985730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string AlphabeticString(this IRandom random, int length, RandomString.Casing casing, char separator, float separatorProbability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref casing;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorProbability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Casing_Char_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0005DC38 File Offset: 0x0005BE38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985730, XrefRangeEnd = 985734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetIdentifierFirstCharacters(RandomString.Casing casing)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref casing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_GetIdentifierFirstCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0005DC94 File Offset: 0x0005BE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985734, XrefRangeEnd = 985738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetIdentifierCharacters(RandomString.Casing casing)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref casing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_GetIdentifierCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0005DCF0 File Offset: 0x0005BEF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985738, XrefRangeEnd = 985753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Identifier(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0005DD58 File Offset: 0x0005BF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985753, XrefRangeEnd = 985781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Identifier(this IRandom random, int length, float underscoreProbability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref underscoreProbability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0005DDD4 File Offset: 0x0005BFD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985781, XrefRangeEnd = 985796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Identifier(this IRandom random, int length, RandomString.Casing casing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref casing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Casing_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0005DE50 File Offset: 0x0005C050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985796, XrefRangeEnd = 985824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Identifier(this IRandom random, int length, RandomString.Casing casing, float underscoreProbability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref casing;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref underscoreProbability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Casing_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0005DEDC File Offset: 0x0005C0DC
		// Note: this type is marked as 'beforefieldinit'.
		static RandomString()
		{
			Il2CppClassPointerStore<RandomString>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomString>.NativeClassPtr);
			RandomString.NativeFieldInfoPtr__lowerHexadecimalCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_lowerHexadecimalCharacters");
			RandomString.NativeFieldInfoPtr__upperHexadecimalCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_upperHexadecimalCharacters");
			RandomString.NativeFieldInfoPtr__base64PlusSlashCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64PlusSlashCharacters");
			RandomString.NativeFieldInfoPtr__base64HyphenUnderscoreCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64HyphenUnderscoreCharacters");
			RandomString.NativeFieldInfoPtr__base64PeriodUnderscoreCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64PeriodUnderscoreCharacters");
			RandomString.NativeFieldInfoPtr__base64PeriodHyphenCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64PeriodHyphenCharacters");
			RandomString.NativeFieldInfoPtr__base64UnderscoreColonCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64UnderscoreColonCharacters");
			RandomString.NativeFieldInfoPtr__base64UnderscoreHyphenCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64UnderscoreHyphenCharacters");
			RandomString.NativeFieldInfoPtr__base64BangHyphenCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64BangHyphenCharacters");
			RandomString.NativeFieldInfoPtr__base64TildeHyphenCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_base64TildeHyphenCharacters");
			RandomString.NativeFieldInfoPtr__alphaNumericCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_alphaNumericCharacters");
			RandomString.NativeFieldInfoPtr__lowerAlphaNumericCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_lowerAlphaNumericCharacters");
			RandomString.NativeFieldInfoPtr__upperAlphaNumericCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_upperAlphaNumericCharacters");
			RandomString.NativeFieldInfoPtr__alphabeticCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_alphabeticCharacters");
			RandomString.NativeFieldInfoPtr__lowerAlphabeticCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_lowerAlphabeticCharacters");
			RandomString.NativeFieldInfoPtr__upperAlphabeticCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomString>.NativeClassPtr, "_upperAlphabeticCharacters");
			RandomString.NativeMethodInfoPtr_String_Public_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665376);
			RandomString.NativeMethodInfoPtr_String_Public_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_Char_Single_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665377);
			RandomString.NativeMethodInfoPtr_Characters_Public_Static_Void_IRandom_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665378);
			RandomString.NativeMethodInfoPtr_Characters_Public_Static_Void_IRandom_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_Char_Single_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665379);
			RandomString.NativeMethodInfoPtr_BinaryString_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665380);
			RandomString.NativeMethodInfoPtr_OctalString_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665381);
			RandomString.NativeMethodInfoPtr_DecimalString_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665382);
			RandomString.NativeMethodInfoPtr_GetHexadecimalCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665383);
			RandomString.NativeMethodInfoPtr_HexadecimalString_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665384);
			RandomString.NativeMethodInfoPtr_HexadecimalString_Public_Static_String_IRandom_Int32_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665385);
			RandomString.NativeMethodInfoPtr_Base64String_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665386);
			RandomString.NativeMethodInfoPtr_Base64String_Public_Static_String_IRandom_Int32_Base64CharacterPairs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665387);
			RandomString.NativeMethodInfoPtr_Base64String_Private_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665388);
			RandomString.NativeMethodInfoPtr_GetAlphaNumericCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665389);
			RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665390);
			RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Char_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665391);
			RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665392);
			RandomString.NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Casing_Char_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665393);
			RandomString.NativeMethodInfoPtr_GetAlphabeticCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665394);
			RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665395);
			RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Char_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665396);
			RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665397);
			RandomString.NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Casing_Char_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665398);
			RandomString.NativeMethodInfoPtr_GetIdentifierFirstCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665399);
			RandomString.NativeMethodInfoPtr_GetIdentifierCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665400);
			RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665401);
			RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665402);
			RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Casing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665403);
			RandomString.NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Casing_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomString>.NativeClassPtr, 100665404);
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0005E290 File Offset: 0x0005C490
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x0005E2BB File Offset: 0x0005C4BB
		public unsafe static Il2CppStructArray<char> _lowerHexadecimalCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__lowerHexadecimalCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__lowerHexadecimalCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0005E2D0 File Offset: 0x0005C4D0
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x0005E2FB File Offset: 0x0005C4FB
		public unsafe static Il2CppStructArray<char> _upperHexadecimalCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__upperHexadecimalCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__upperHexadecimalCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x0005E310 File Offset: 0x0005C510
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x0005E33B File Offset: 0x0005C53B
		public unsafe static Il2CppStructArray<char> _base64PlusSlashCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64PlusSlashCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64PlusSlashCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0005E350 File Offset: 0x0005C550
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x0005E37B File Offset: 0x0005C57B
		public unsafe static Il2CppStructArray<char> _base64HyphenUnderscoreCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64HyphenUnderscoreCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64HyphenUnderscoreCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0005E390 File Offset: 0x0005C590
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x0005E3BB File Offset: 0x0005C5BB
		public unsafe static Il2CppStructArray<char> _base64PeriodUnderscoreCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64PeriodUnderscoreCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64PeriodUnderscoreCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0005E3D0 File Offset: 0x0005C5D0
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0005E3FB File Offset: 0x0005C5FB
		public unsafe static Il2CppStructArray<char> _base64PeriodHyphenCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64PeriodHyphenCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64PeriodHyphenCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0005E410 File Offset: 0x0005C610
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x0005E43B File Offset: 0x0005C63B
		public unsafe static Il2CppStructArray<char> _base64UnderscoreColonCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64UnderscoreColonCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64UnderscoreColonCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0005E450 File Offset: 0x0005C650
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x0005E47B File Offset: 0x0005C67B
		public unsafe static Il2CppStructArray<char> _base64UnderscoreHyphenCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64UnderscoreHyphenCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64UnderscoreHyphenCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x0005E490 File Offset: 0x0005C690
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0005E4BB File Offset: 0x0005C6BB
		public unsafe static Il2CppStructArray<char> _base64BangHyphenCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64BangHyphenCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64BangHyphenCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x0005E4D0 File Offset: 0x0005C6D0
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x0005E4FB File Offset: 0x0005C6FB
		public unsafe static Il2CppStructArray<char> _base64TildeHyphenCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__base64TildeHyphenCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__base64TildeHyphenCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x0005E510 File Offset: 0x0005C710
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x0005E53B File Offset: 0x0005C73B
		public unsafe static Il2CppStructArray<char> _alphaNumericCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__alphaNumericCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__alphaNumericCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x0005E550 File Offset: 0x0005C750
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x0005E57B File Offset: 0x0005C77B
		public unsafe static Il2CppStructArray<char> _lowerAlphaNumericCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__lowerAlphaNumericCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__lowerAlphaNumericCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x0005E590 File Offset: 0x0005C790
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x0005E5BB File Offset: 0x0005C7BB
		public unsafe static Il2CppStructArray<char> _upperAlphaNumericCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__upperAlphaNumericCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__upperAlphaNumericCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x0005E5D0 File Offset: 0x0005C7D0
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x0005E5FB File Offset: 0x0005C7FB
		public unsafe static Il2CppStructArray<char> _alphabeticCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__alphabeticCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__alphabeticCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x0005E610 File Offset: 0x0005C810
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x0005E63B File Offset: 0x0005C83B
		public unsafe static Il2CppStructArray<char> _lowerAlphabeticCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__lowerAlphabeticCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__lowerAlphabeticCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x0005E650 File Offset: 0x0005C850
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x0005E67B File Offset: 0x0005C87B
		public unsafe static Il2CppStructArray<char> _upperAlphabeticCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomString.NativeFieldInfoPtr__upperAlphabeticCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomString.NativeFieldInfoPtr__upperAlphabeticCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeFieldInfoPtr__lowerHexadecimalCharacters;

		// Token: 0x04000AC8 RID: 2760
		private static readonly IntPtr NativeFieldInfoPtr__upperHexadecimalCharacters;

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeFieldInfoPtr__base64PlusSlashCharacters;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeFieldInfoPtr__base64HyphenUnderscoreCharacters;

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeFieldInfoPtr__base64PeriodUnderscoreCharacters;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeFieldInfoPtr__base64PeriodHyphenCharacters;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeFieldInfoPtr__base64UnderscoreColonCharacters;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeFieldInfoPtr__base64UnderscoreHyphenCharacters;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeFieldInfoPtr__base64BangHyphenCharacters;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeFieldInfoPtr__base64TildeHyphenCharacters;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeFieldInfoPtr__alphaNumericCharacters;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeFieldInfoPtr__lowerAlphaNumericCharacters;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeFieldInfoPtr__upperAlphaNumericCharacters;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeFieldInfoPtr__alphabeticCharacters;

		// Token: 0x04000AD5 RID: 2773
		private static readonly IntPtr NativeFieldInfoPtr__lowerAlphabeticCharacters;

		// Token: 0x04000AD6 RID: 2774
		private static readonly IntPtr NativeFieldInfoPtr__upperAlphabeticCharacters;

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeMethodInfoPtr_String_Public_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_0;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeMethodInfoPtr_String_Public_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_Char_Single_Boolean_Boolean_Boolean_0;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeMethodInfoPtr_Characters_Public_Static_Void_IRandom_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_0;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeMethodInfoPtr_Characters_Public_Static_Void_IRandom_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_Char_Single_Boolean_Boolean_Boolean_0;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeMethodInfoPtr_BinaryString_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeMethodInfoPtr_OctalString_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeMethodInfoPtr_DecimalString_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeMethodInfoPtr_GetHexadecimalCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr_HexadecimalString_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_HexadecimalString_Public_Static_String_IRandom_Int32_Casing_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_Base64String_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_Base64String_Public_Static_String_IRandom_Int32_Base64CharacterPairs_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_Base64String_Private_Static_String_IRandom_Int32_Il2CppStructArray_1_Char_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_GetAlphaNumericCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Char_Single_0;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Casing_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_AlphaNumericString_Public_Static_String_IRandom_Int32_Casing_Char_Single_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_GetAlphabeticCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Char_Single_0;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Casing_0;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeMethodInfoPtr_AlphabeticString_Public_Static_String_IRandom_Int32_Casing_Char_Single_0;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeMethodInfoPtr_GetIdentifierFirstCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeMethodInfoPtr_GetIdentifierCharacters_Private_Static_Il2CppStructArray_1_Char_Casing_0;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_0;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Single_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Casing_0;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr_Identifier_Public_Static_String_IRandom_Int32_Casing_Single_0;

		// Token: 0x02000230 RID: 560
		public enum Casing
		{
			// Token: 0x04000AF5 RID: 2805
			Lower,
			// Token: 0x04000AF6 RID: 2806
			Upper,
			// Token: 0x04000AF7 RID: 2807
			Any
		}

		// Token: 0x02000231 RID: 561
		public enum Base64CharacterPairs
		{
			// Token: 0x04000AF9 RID: 2809
			PlusSlash,
			// Token: 0x04000AFA RID: 2810
			HyphenUnderscore,
			// Token: 0x04000AFB RID: 2811
			PeriodUnderscore,
			// Token: 0x04000AFC RID: 2812
			PeriodHyphen,
			// Token: 0x04000AFD RID: 2813
			UnderscoreColon,
			// Token: 0x04000AFE RID: 2814
			UnderscoreHyphen,
			// Token: 0x04000AFF RID: 2815
			BangHyphen,
			// Token: 0x04000B00 RID: 2816
			TildeHyphen
		}
	}
}
