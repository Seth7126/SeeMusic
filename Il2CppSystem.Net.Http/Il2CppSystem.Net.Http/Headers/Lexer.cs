using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000042 RID: 66
	public class Lexer : Object
	{
		// Token: 0x06000335 RID: 821 RVA: 0x00011BD4 File Offset: 0x0000FDD4
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lexer(string stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lexer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00011C38 File Offset: 0x0000FE38
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00011C88 File Offset: 0x0000FE88
		public unsafe int Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_get_Position_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_set_Position_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00011CDC File Offset: 0x0000FEDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130338, XrefRangeEnd = 1130343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStringValue(Token token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_GetStringValue_Public_String_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00011D3C File Offset: 0x0000FF3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130343, XrefRangeEnd = 1130348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStringValue(Token start, Token end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_GetStringValue_Public_String_Token_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00011DAC File Offset: 0x0000FFAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130348, XrefRangeEnd = 1130353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetQuotedStringValue(Token start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_GetQuotedStringValue_Public_String_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00011E0C File Offset: 0x0001000C
		[CallerCount(0)]
		public unsafe string GetRemainingStringValue(int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_GetRemainingStringValue_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00011E6C File Offset: 0x0001006C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1130357, RefRangeEnd = 1130359, XrefRangeStart = 1130353, XrefRangeEnd = 1130357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsStarStringValue(Token token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_IsStarStringValue_Public_Boolean_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00011ED0 File Offset: 0x000100D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130359, XrefRangeEnd = 1130368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetNumericValue(Token token, out int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_TryGetNumericValue_Public_Boolean_Token_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00011F48 File Offset: 0x00010148
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1130377, RefRangeEnd = 1130380, XrefRangeStart = 1130368, XrefRangeEnd = 1130377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetNumericValue(Token token, out long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_TryGetNumericValue_Public_Boolean_Token_byref_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00011FC0 File Offset: 0x000101C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1130391, RefRangeEnd = 1130394, XrefRangeStart = 1130380, XrefRangeEnd = 1130391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<TimeSpan> TryGetTimeSpanValue(Token token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_TryGetTimeSpanValue_Public_Nullable_1_TimeSpan_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00012020 File Offset: 0x00010220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130394, XrefRangeEnd = 1130409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetDateValue(Token token, out DateTimeOffset value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_TryGetDateValue_Public_Boolean_Token_byref_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00012098 File Offset: 0x00010298
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1130421, RefRangeEnd = 1130425, XrefRangeStart = 1130409, XrefRangeEnd = 1130421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetDateValue(string text, out DateTimeOffset value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_TryGetDateValue_Public_Static_Boolean_String_byref_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00012104 File Offset: 0x00010304
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130425, XrefRangeEnd = 1130434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetDoubleValue(Token token, out double value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_TryGetDoubleValue_Public_Boolean_Token_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0001217C File Offset: 0x0001037C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1130446, RefRangeEnd = 1130450, XrefRangeStart = 1130434, XrefRangeEnd = 1130446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidToken(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_IsValidToken_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000121D4 File Offset: 0x000103D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130450, XrefRangeEnd = 1130454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidCharacter(char input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_IsValidCharacter_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00012228 File Offset: 0x00010428
		[CallerCount(0)]
		public unsafe void EatChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_EatChar_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0001226C File Offset: 0x0001046C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130455, RefRangeEnd = 1130456, XrefRangeStart = 1130454, XrefRangeEnd = 1130455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int PeekChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_PeekChar_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000122BC File Offset: 0x000104BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130462, RefRangeEnd = 1130463, XrefRangeStart = 1130456, XrefRangeEnd = 1130462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ScanCommentOptional(out string value, out Token readToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &readToken;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_ScanCommentOptional_Public_Boolean_byref_String_byref_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00012348 File Offset: 0x00010548
		[CallerCount(84)]
		[CachedScanResults(RefRangeStart = 1130466, RefRangeEnd = 1130550, XrefRangeStart = 1130463, XrefRangeEnd = 1130466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Token Scan(bool recognizeDash = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recognizeDash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lexer.NativeMethodInfoPtr_Scan_Public_Token_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000123AC File Offset: 0x000105AC
		// Note: this type is marked as 'beforefieldinit'.
		static Lexer()
		{
			Il2CppClassPointerStore<Lexer>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "Lexer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lexer>.NativeClassPtr);
			Lexer.NativeFieldInfoPtr_token_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lexer>.NativeClassPtr, "token_chars");
			Lexer.NativeFieldInfoPtr_last_token_char = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lexer>.NativeClassPtr, "last_token_char");
			Lexer.NativeFieldInfoPtr_dt_formats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lexer>.NativeClassPtr, "dt_formats");
			Lexer.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lexer>.NativeClassPtr, "s");
			Lexer.NativeFieldInfoPtr_pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lexer>.NativeClassPtr, "pos");
			Lexer.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663646);
			Lexer.NativeMethodInfoPtr_get_Position_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663647);
			Lexer.NativeMethodInfoPtr_set_Position_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663648);
			Lexer.NativeMethodInfoPtr_GetStringValue_Public_String_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663649);
			Lexer.NativeMethodInfoPtr_GetStringValue_Public_String_Token_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663650);
			Lexer.NativeMethodInfoPtr_GetQuotedStringValue_Public_String_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663651);
			Lexer.NativeMethodInfoPtr_GetRemainingStringValue_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663652);
			Lexer.NativeMethodInfoPtr_IsStarStringValue_Public_Boolean_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663653);
			Lexer.NativeMethodInfoPtr_TryGetNumericValue_Public_Boolean_Token_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663654);
			Lexer.NativeMethodInfoPtr_TryGetNumericValue_Public_Boolean_Token_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663655);
			Lexer.NativeMethodInfoPtr_TryGetTimeSpanValue_Public_Nullable_1_TimeSpan_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663656);
			Lexer.NativeMethodInfoPtr_TryGetDateValue_Public_Boolean_Token_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663657);
			Lexer.NativeMethodInfoPtr_TryGetDateValue_Public_Static_Boolean_String_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663658);
			Lexer.NativeMethodInfoPtr_TryGetDoubleValue_Public_Boolean_Token_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663659);
			Lexer.NativeMethodInfoPtr_IsValidToken_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663660);
			Lexer.NativeMethodInfoPtr_IsValidCharacter_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663661);
			Lexer.NativeMethodInfoPtr_EatChar_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663662);
			Lexer.NativeMethodInfoPtr_PeekChar_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663663);
			Lexer.NativeMethodInfoPtr_ScanCommentOptional_Public_Boolean_byref_String_byref_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663664);
			Lexer.NativeMethodInfoPtr_Scan_Public_Token_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lexer>.NativeClassPtr, 100663665);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00002823 File Offset: 0x00000A23
		public Lexer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600034B RID: 843 RVA: 0x000125D0 File Offset: 0x000107D0
		// (set) Token: 0x0600034C RID: 844 RVA: 0x000125FB File Offset: 0x000107FB
		public unsafe static Il2CppStructArray<bool> token_chars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Lexer.NativeFieldInfoPtr_token_chars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Lexer.NativeFieldInfoPtr_token_chars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00012610 File Offset: 0x00010810
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0001262E File Offset: 0x0001082E
		public unsafe static int last_token_char
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Lexer.NativeFieldInfoPtr_last_token_char, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Lexer.NativeFieldInfoPtr_last_token_char, (void*)(&value));
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00012640 File Offset: 0x00010840
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0001266B File Offset: 0x0001086B
		public unsafe static Il2CppStringArray dt_formats
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Lexer.NativeFieldInfoPtr_dt_formats, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Lexer.NativeFieldInfoPtr_dt_formats, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00012680 File Offset: 0x00010880
		// (set) Token: 0x06000352 RID: 850 RVA: 0x000126A9 File Offset: 0x000108A9
		public unsafe string s
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lexer.NativeFieldInfoPtr_s);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lexer.NativeFieldInfoPtr_s), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000353 RID: 851 RVA: 0x000126D0 File Offset: 0x000108D0
		// (set) Token: 0x06000354 RID: 852 RVA: 0x000126F8 File Offset: 0x000108F8
		public unsafe int pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lexer.NativeFieldInfoPtr_pos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lexer.NativeFieldInfoPtr_pos)) = value;
			}
		}

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeFieldInfoPtr_token_chars;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeFieldInfoPtr_last_token_char;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_dt_formats;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeFieldInfoPtr_s;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeFieldInfoPtr_pos;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_get_Int32_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_set_Void_Int32_0;

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeMethodInfoPtr_GetStringValue_Public_String_Token_0;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeMethodInfoPtr_GetStringValue_Public_String_Token_Token_0;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeMethodInfoPtr_GetQuotedStringValue_Public_String_Token_0;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeMethodInfoPtr_GetRemainingStringValue_Public_String_Int32_0;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeMethodInfoPtr_IsStarStringValue_Public_Boolean_Token_0;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeMethodInfoPtr_TryGetNumericValue_Public_Boolean_Token_byref_Int32_0;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeMethodInfoPtr_TryGetNumericValue_Public_Boolean_Token_byref_Int64_0;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeMethodInfoPtr_TryGetTimeSpanValue_Public_Nullable_1_TimeSpan_Token_0;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDateValue_Public_Boolean_Token_byref_DateTimeOffset_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDateValue_Public_Static_Boolean_String_byref_DateTimeOffset_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDoubleValue_Public_Boolean_Token_byref_Double_0;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeMethodInfoPtr_IsValidToken_Public_Static_Boolean_String_0;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_IsValidCharacter_Public_Static_Boolean_Char_0;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeMethodInfoPtr_EatChar_Public_Void_0;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeMethodInfoPtr_PeekChar_Public_Int32_0;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeMethodInfoPtr_ScanCommentOptional_Public_Boolean_byref_String_byref_Token_0;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeMethodInfoPtr_Scan_Public_Token_Boolean_0;
	}
}
