using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002E RID: 46
	public static class TextGeneratorUtilities : Object
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x00014070 File Offset: 0x00012270
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1046187, RefRangeEnd = 1046194, XrefRangeStart = 1046187, XrefRangeEnd = 1046187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Approximately(float a, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_Approximately_Public_Static_Boolean_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000140D8 File Offset: 0x000122D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1046194, XrefRangeEnd = 1046259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 HexCharsToColor(Il2CppStructArray<char> hexChars, int tagCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hexChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_HexCharsToColor_Public_Static_Color32_Il2CppStructArray_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00014144 File Offset: 0x00012344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1046259, XrefRangeEnd = 1046280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 HexCharsToColor(Il2CppStructArray<char> hexChars, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hexChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_HexCharsToColor_Public_Static_Color32_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000141C4 File Offset: 0x000123C4
		[CallerCount(66)]
		[CachedScanResults(RefRangeStart = 1046280, RefRangeEnd = 1046346, XrefRangeStart = 1046280, XrefRangeEnd = 1046280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int HexToInt(char hex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_HexToInt_Public_Static_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00014218 File Offset: 0x00012418
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1046350, RefRangeEnd = 1046354, XrefRangeStart = 1046346, XrefRangeEnd = 1046350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ConvertToFloat(Il2CppStructArray<char> chars, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_ConvertToFloat_Public_Static_Single_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00014298 File Offset: 0x00012498
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046354, RefRangeEnd = 1046355, XrefRangeStart = 1046354, XrefRangeEnd = 1046354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ConvertToFloat(Il2CppStructArray<char> chars, int startIndex, int length, out int lastIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_ConvertToFloat_Public_Static_Single_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001432C File Offset: 0x0001252C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1046355, RefRangeEnd = 1046367, XrefRangeStart = 1046355, XrefRangeEnd = 1046355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PackUV(float x, float y, float scale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_PackUV_Public_Static_Vector2_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000143A8 File Offset: 0x000125A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046473, RefRangeEnd = 1046474, XrefRangeStart = 1046367, XrefRangeEnd = 1046473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StringToCharArray(string sourceText, ref Il2CppStructArray<int> charBuffer, ref TextProcessingStack<int> styleStack, TextGenerationSettings generationSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(styleStack);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_StringToCharArray_Public_Static_Void_String_byref_Il2CppStructArray_1_Int32_byref_TextProcessingStack_1_Int32_TextGenerationSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001443C File Offset: 0x0001263C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1046476, RefRangeEnd = 1046492, XrefRangeStart = 1046474, XrefRangeEnd = 1046476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResizeInternalArray<T>(ref Il2CppArrayBase<T> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.MethodInfoStoreGeneric_ResizeInternalArray_Private_Static_Void_byref_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				array = ((intPtr4 == 0) ? null : new Il2CppArrayBase(intPtr4));
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000144A8 File Offset: 0x000126A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1046496, RefRangeEnd = 1046499, XrefRangeStart = 1046492, XrefRangeEnd = 1046496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTagName(ref string text, string tag, int index)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(text);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tag);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_IsTagName_Private_Static_Boolean_byref_String_String_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			text = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00014544 File Offset: 0x00012744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1046499, XrefRangeEnd = 1046502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTagName(ref Il2CppStructArray<int> text, string tag, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tag);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_IsTagName_Private_Static_Boolean_byref_Il2CppStructArray_1_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000145C8 File Offset: 0x000127C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1046554, RefRangeEnd = 1046557, XrefRangeStart = 1046502, XrefRangeEnd = 1046554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ReplaceOpeningStyleTag(ref Il2CppStructArray<int> sourceText, int srcIndex, out int srcOffset, ref Il2CppStructArray<int> charBuffer, ref int writeIndex, ref TextProcessingStack<int> styleStack, ref TextGenerationSettings generationSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &srcOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(styleStack);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Static_Boolean_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			generationSettings = ((intPtr4 == 0) ? null : new TextGenerationSettings(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000146C8 File Offset: 0x000128C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046611, RefRangeEnd = 1046612, XrefRangeStart = 1046557, XrefRangeEnd = 1046611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ReplaceOpeningStyleTag(ref string sourceText, int srcIndex, out int srcOffset, ref Il2CppStructArray<int> charBuffer, ref int writeIndex, ref TextProcessingStack<int> styleStack, ref TextGenerationSettings generationSettings)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &srcOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(styleStack);
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Static_Boolean_byref_String_Int32_byref_Int32_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			sourceText = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr5 = intPtr2;
			generationSettings = ((intPtr5 == 0) ? null : new TextGenerationSettings(intPtr5));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000147E0 File Offset: 0x000129E0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1046663, RefRangeEnd = 1046667, XrefRangeStart = 1046612, XrefRangeEnd = 1046663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReplaceClosingStyleTag(ref Il2CppStructArray<int> charBuffer, ref int writeIndex, ref TextProcessingStack<int> styleStack, ref TextGenerationSettings generationSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(styleStack);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Static_Void_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			generationSettings = ((intPtr4 == 0) ? null : new TextGenerationSettings(intPtr4));
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00014890 File Offset: 0x00012A90
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1046676, RefRangeEnd = 1046679, XrefRangeStart = 1046667, XrefRangeEnd = 1046676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TextStyle GetStyle(TextGenerationSettings generationSetting, int hashCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSetting);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_GetStyle_Private_Static_TextStyle_TextGenerationSettings_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextStyle>(intPtr3) : null;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00014904 File Offset: 0x00012B04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046698, RefRangeEnd = 1046699, XrefRangeStart = 1046679, XrefRangeEnd = 1046698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetUtf32(string text, int i)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_GetUtf32_Private_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00014970 File Offset: 0x00012B70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046710, RefRangeEnd = 1046711, XrefRangeStart = 1046699, XrefRangeEnd = 1046710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetUtf16(string text, int i)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_GetUtf16_Private_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000149DC File Offset: 0x00012BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1046711, XrefRangeEnd = 1046713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetTagHashCode(ref Il2CppStructArray<int> text, int index, out int closeIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &closeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_GetTagHashCode_Private_Static_Int32_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00014A5C File Offset: 0x00012C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1046713, XrefRangeEnd = 1046718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetTagHashCode(ref string text, int index, out int closeIndex)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(text);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &closeIndex;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_GetTagHashCode_Private_Static_Int32_byref_String_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			text = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00014AF4 File Offset: 0x00012CF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046726, RefRangeEnd = 1046727, XrefRangeStart = 1046718, XrefRangeEnd = 1046726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillCharacterVertexBuffers(int i, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_FillCharacterVertexBuffers_Public_Static_Void_Int32_TextGenerationSettings_TextInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00014B6C File Offset: 0x00012D6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046730, RefRangeEnd = 1046731, XrefRangeStart = 1046727, XrefRangeEnd = 1046730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillSpriteVertexBuffers(int i, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_FillSpriteVertexBuffers_Public_Static_Void_Int32_TextGenerationSettings_TextInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00014BE4 File Offset: 0x00012DE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1046731, RefRangeEnd = 1046734, XrefRangeStart = 1046731, XrefRangeEnd = 1046731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AdjustLineOffset(int startIndex, int endIndex, float offset, TextInfo textInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_AdjustLineOffset_Public_Static_Void_Int32_Int32_Single_TextInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00014C68 File Offset: 0x00012E68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1046749, RefRangeEnd = 1046751, XrefRangeStart = 1046734, XrefRangeEnd = 1046749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResizeLineExtents(int size, TextInfo textInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_ResizeLineExtents_Public_Static_Void_Int32_TextInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00014CC8 File Offset: 0x00012EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046751, RefRangeEnd = 1046752, XrefRangeStart = 1046751, XrefRangeEnd = 1046751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FontStyles LegacyStyleToNewStyle(FontStyle fontStyle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fontStyle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_LegacyStyleToNewStyle_Public_Static_FontStyles_FontStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00014D1C File Offset: 0x00012F1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046752, RefRangeEnd = 1046753, XrefRangeStart = 1046752, XrefRangeEnd = 1046752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TextAlignment LegacyAlignmentToNewAlignment(TextAnchor anchor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref anchor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGeneratorUtilities.NativeMethodInfoPtr_LegacyAlignmentToNewAlignment_Public_Static_TextAlignment_TextAnchor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00014D70 File Offset: 0x00012F70
		// Note: this type is marked as 'beforefieldinit'.
		static TextGeneratorUtilities()
		{
			Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextGeneratorUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr);
			TextGeneratorUtilities.NativeFieldInfoPtr_largePositiveVector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, "largePositiveVector2");
			TextGeneratorUtilities.NativeFieldInfoPtr_largeNegativeVector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, "largeNegativeVector2");
			TextGeneratorUtilities.NativeMethodInfoPtr_Approximately_Public_Static_Boolean_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663555);
			TextGeneratorUtilities.NativeMethodInfoPtr_HexCharsToColor_Public_Static_Color32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663556);
			TextGeneratorUtilities.NativeMethodInfoPtr_HexCharsToColor_Public_Static_Color32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663557);
			TextGeneratorUtilities.NativeMethodInfoPtr_HexToInt_Public_Static_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663558);
			TextGeneratorUtilities.NativeMethodInfoPtr_ConvertToFloat_Public_Static_Single_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663559);
			TextGeneratorUtilities.NativeMethodInfoPtr_ConvertToFloat_Public_Static_Single_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663560);
			TextGeneratorUtilities.NativeMethodInfoPtr_PackUV_Public_Static_Vector2_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663561);
			TextGeneratorUtilities.NativeMethodInfoPtr_StringToCharArray_Public_Static_Void_String_byref_Il2CppStructArray_1_Int32_byref_TextProcessingStack_1_Int32_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663562);
			TextGeneratorUtilities.NativeMethodInfoPtr_ResizeInternalArray_Private_Static_Void_byref_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663563);
			TextGeneratorUtilities.NativeMethodInfoPtr_IsTagName_Private_Static_Boolean_byref_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663564);
			TextGeneratorUtilities.NativeMethodInfoPtr_IsTagName_Private_Static_Boolean_byref_Il2CppStructArray_1_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663565);
			TextGeneratorUtilities.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Static_Boolean_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663566);
			TextGeneratorUtilities.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Static_Boolean_byref_String_Int32_byref_Int32_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663567);
			TextGeneratorUtilities.NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Static_Void_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663568);
			TextGeneratorUtilities.NativeMethodInfoPtr_GetStyle_Private_Static_TextStyle_TextGenerationSettings_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663569);
			TextGeneratorUtilities.NativeMethodInfoPtr_GetUtf32_Private_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663570);
			TextGeneratorUtilities.NativeMethodInfoPtr_GetUtf16_Private_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663571);
			TextGeneratorUtilities.NativeMethodInfoPtr_GetTagHashCode_Private_Static_Int32_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663572);
			TextGeneratorUtilities.NativeMethodInfoPtr_GetTagHashCode_Private_Static_Int32_byref_String_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663573);
			TextGeneratorUtilities.NativeMethodInfoPtr_FillCharacterVertexBuffers_Public_Static_Void_Int32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663574);
			TextGeneratorUtilities.NativeMethodInfoPtr_FillSpriteVertexBuffers_Public_Static_Void_Int32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663575);
			TextGeneratorUtilities.NativeMethodInfoPtr_AdjustLineOffset_Public_Static_Void_Int32_Int32_Single_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663576);
			TextGeneratorUtilities.NativeMethodInfoPtr_ResizeLineExtents_Public_Static_Void_Int32_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663577);
			TextGeneratorUtilities.NativeMethodInfoPtr_LegacyStyleToNewStyle_Public_Static_FontStyles_FontStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663578);
			TextGeneratorUtilities.NativeMethodInfoPtr_LegacyAlignmentToNewAlignment_Public_Static_TextAlignment_TextAnchor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr, 100663579);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000233C File Offset: 0x0000053C
		public TextGeneratorUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00014FBC File Offset: 0x000131BC
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00014FDA File Offset: 0x000131DA
		public unsafe static Vector2 largePositiveVector2
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TextGeneratorUtilities.NativeFieldInfoPtr_largePositiveVector2, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextGeneratorUtilities.NativeFieldInfoPtr_largePositiveVector2, (void*)(&value));
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00014FEC File Offset: 0x000131EC
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x0001500A File Offset: 0x0001320A
		public unsafe static Vector2 largeNegativeVector2
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TextGeneratorUtilities.NativeFieldInfoPtr_largeNegativeVector2, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextGeneratorUtilities.NativeFieldInfoPtr_largeNegativeVector2, (void*)(&value));
			}
		}

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeFieldInfoPtr_largePositiveVector2;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeFieldInfoPtr_largeNegativeVector2;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_Approximately_Public_Static_Boolean_Single_Single_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_HexCharsToColor_Public_Static_Color32_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_HexCharsToColor_Public_Static_Color32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_HexToInt_Public_Static_Int32_Char_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToFloat_Public_Static_Single_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToFloat_Public_Static_Single_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_PackUV_Public_Static_Vector2_Single_Single_Single_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr_StringToCharArray_Public_Static_Void_String_byref_Il2CppStructArray_1_Int32_byref_TextProcessingStack_1_Int32_TextGenerationSettings_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_ResizeInternalArray_Private_Static_Void_byref_Il2CppArrayBase_1_T_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_IsTagName_Private_Static_Boolean_byref_String_String_Int32_0;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeMethodInfoPtr_IsTagName_Private_Static_Boolean_byref_Il2CppStructArray_1_Int32_String_Int32_0;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Static_Boolean_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Static_Boolean_byref_String_Int32_byref_Int32_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Static_Void_byref_Il2CppStructArray_1_Int32_byref_Int32_byref_TextProcessingStack_1_Int32_byref_TextGenerationSettings_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_GetStyle_Private_Static_TextStyle_TextGenerationSettings_Int32_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_GetUtf32_Private_Static_Int32_String_Int32_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_GetUtf16_Private_Static_Int32_String_Int32_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_GetTagHashCode_Private_Static_Int32_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_GetTagHashCode_Private_Static_Int32_byref_String_Int32_byref_Int32_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_FillCharacterVertexBuffers_Public_Static_Void_Int32_TextGenerationSettings_TextInfo_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_FillSpriteVertexBuffers_Public_Static_Void_Int32_TextGenerationSettings_TextInfo_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_AdjustLineOffset_Public_Static_Void_Int32_Int32_Single_TextInfo_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_ResizeLineExtents_Public_Static_Void_Int32_TextInfo_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_LegacyStyleToNewStyle_Public_Static_FontStyles_FontStyle_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_LegacyAlignmentToNewAlignment_Public_Static_TextAlignment_TextAnchor_0;

		// Token: 0x0200002F RID: 47
		private sealed class MethodInfoStoreGeneric_ResizeInternalArray_Private_Static_Void_byref_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000341 RID: 833
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TextGeneratorUtilities.NativeMethodInfoPtr_ResizeInternalArray_Private_Static_Void_byref_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<TextGeneratorUtilities>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
