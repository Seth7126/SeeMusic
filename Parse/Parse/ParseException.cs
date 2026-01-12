using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse
{
	// Token: 0x02000021 RID: 33
	public class ParseException : Exception
	{
		// Token: 0x06000150 RID: 336 RVA: 0x00009070 File Offset: 0x00007270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1009266, RefRangeEnd = 1009267, XrefRangeStart = 1009262, XrefRangeEnd = 1009266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseException(ParseException.ErrorCode code, string message, Exception cause = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cause);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseException.NativeMethodInfoPtr__ctor_Internal_Void_ErrorCode_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00009100 File Offset: 0x00007300
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00009150 File Offset: 0x00007350
		public unsafe ParseException.ErrorCode Code
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseException.NativeMethodInfoPtr_get_Code_Public_get_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseException.NativeMethodInfoPtr_set_Code_Private_set_Void_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000091A4 File Offset: 0x000073A4
		// Note: this type is marked as 'beforefieldinit'.
		static ParseException()
		{
			Il2CppClassPointerStore<ParseException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseException>.NativeClassPtr);
			ParseException.NativeFieldInfoPtr_field_Private_ErrorCode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseException>.NativeClassPtr, "<Code>k__BackingField");
			ParseException.NativeMethodInfoPtr__ctor_Internal_Void_ErrorCode_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseException>.NativeClassPtr, 100663465);
			ParseException.NativeMethodInfoPtr_get_Code_Public_get_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseException>.NativeClassPtr, 100663466);
			ParseException.NativeMethodInfoPtr_set_Code_Private_set_Void_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseException>.NativeClassPtr, 100663467);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00009224 File Offset: 0x00007424
		public ParseException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00009230 File Offset: 0x00007430
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00009258 File Offset: 0x00007458
		public unsafe ParseException.ErrorCode field_Private_ErrorCode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseException.NativeFieldInfoPtr_field_Private_ErrorCode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseException.NativeFieldInfoPtr_field_Private_ErrorCode_0)) = value;
			}
		}

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ErrorCode_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ErrorCode_String_Exception_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_get_Code_Public_get_ErrorCode_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_set_Code_Private_set_Void_ErrorCode_0;

		// Token: 0x02000022 RID: 34
		public enum ErrorCode
		{
			// Token: 0x040000E7 RID: 231
			OtherCause = -1,
			// Token: 0x040000E8 RID: 232
			InternalServerError = 1,
			// Token: 0x040000E9 RID: 233
			ConnectionFailed = 100,
			// Token: 0x040000EA RID: 234
			ObjectNotFound,
			// Token: 0x040000EB RID: 235
			InvalidQuery,
			// Token: 0x040000EC RID: 236
			InvalidClassName,
			// Token: 0x040000ED RID: 237
			MissingObjectId,
			// Token: 0x040000EE RID: 238
			InvalidKeyName,
			// Token: 0x040000EF RID: 239
			InvalidPointer,
			// Token: 0x040000F0 RID: 240
			InvalidJSON,
			// Token: 0x040000F1 RID: 241
			CommandUnavailable,
			// Token: 0x040000F2 RID: 242
			NotInitialized,
			// Token: 0x040000F3 RID: 243
			IncorrectType = 111,
			// Token: 0x040000F4 RID: 244
			InvalidChannelName,
			// Token: 0x040000F5 RID: 245
			PushMisconfigured = 115,
			// Token: 0x040000F6 RID: 246
			ObjectTooLarge,
			// Token: 0x040000F7 RID: 247
			OperationForbidden = 119,
			// Token: 0x040000F8 RID: 248
			CacheMiss,
			// Token: 0x040000F9 RID: 249
			InvalidNestedKey,
			// Token: 0x040000FA RID: 250
			InvalidFileName,
			// Token: 0x040000FB RID: 251
			InvalidACL,
			// Token: 0x040000FC RID: 252
			Timeout,
			// Token: 0x040000FD RID: 253
			InvalidEmailAddress,
			// Token: 0x040000FE RID: 254
			DuplicateValue = 137,
			// Token: 0x040000FF RID: 255
			InvalidRoleName = 139,
			// Token: 0x04000100 RID: 256
			ExceededQuota,
			// Token: 0x04000101 RID: 257
			ScriptFailed,
			// Token: 0x04000102 RID: 258
			ValidationFailed,
			// Token: 0x04000103 RID: 259
			FileDeleteFailed = 153,
			// Token: 0x04000104 RID: 260
			RequestLimitExceeded = 155,
			// Token: 0x04000105 RID: 261
			InvalidEventName = 160,
			// Token: 0x04000106 RID: 262
			UsernameMissing = 200,
			// Token: 0x04000107 RID: 263
			PasswordMissing,
			// Token: 0x04000108 RID: 264
			UsernameTaken,
			// Token: 0x04000109 RID: 265
			EmailTaken,
			// Token: 0x0400010A RID: 266
			EmailMissing,
			// Token: 0x0400010B RID: 267
			EmailNotFound,
			// Token: 0x0400010C RID: 268
			SessionMissing,
			// Token: 0x0400010D RID: 269
			MustCreateUserThroughSignup,
			// Token: 0x0400010E RID: 270
			AccountAlreadyLinked,
			// Token: 0x0400010F RID: 271
			InvalidSessionToken,
			// Token: 0x04000110 RID: 272
			LinkedIdMissing = 250,
			// Token: 0x04000111 RID: 273
			InvalidLinkedSession,
			// Token: 0x04000112 RID: 274
			UnsupportedService
		}
	}
}
