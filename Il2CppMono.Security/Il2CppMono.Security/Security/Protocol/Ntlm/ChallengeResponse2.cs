using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Protocol.Ntlm
{
	// Token: 0x02000030 RID: 48
	public static class ChallengeResponse2 : Object
	{
		// Token: 0x06000275 RID: 629 RVA: 0x0000D7E8 File Offset: 0x0000B9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105827, XrefRangeEnd = 1105863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> Compute_LM(string password, Il2CppStructArray<byte> challenge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(challenge);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_Compute_LM_Private_Static_Il2CppStructArray_1_Byte_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000D860 File Offset: 0x0000BA60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1105875, RefRangeEnd = 1105878, XrefRangeStart = 1105863, XrefRangeEnd = 1105875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> Compute_NTLM_Password(string password)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLM_Password_Private_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000D8C0 File Offset: 0x0000BAC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105878, XrefRangeEnd = 1105883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> Compute_NTLM(string password, Il2CppStructArray<byte> challenge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(challenge);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLM_Private_Static_Il2CppStructArray_1_Byte_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000D938 File Offset: 0x0000BB38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1105914, RefRangeEnd = 1105915, XrefRangeStart = 1105883, XrefRangeEnd = 1105914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Compute_NTLMv2_Session(string password, Il2CppStructArray<byte> challenge, out Il2CppStructArray<byte> lm, out Il2CppStructArray<byte> ntlm)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(challenge);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLMv2_Session_Private_Static_Void_String_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			lm = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			ntlm = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1105970, RefRangeEnd = 1105971, XrefRangeStart = 1105915, XrefRangeEnd = 1105970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> Compute_NTLMv2(Type2Message type2, string username, string password, string domain)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type2);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(username);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(domain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLMv2_Private_Static_Il2CppStructArray_1_Byte_Type2Message_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000DAA0 File Offset: 0x0000BCA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1105986, RefRangeEnd = 1105987, XrefRangeStart = 1105971, XrefRangeEnd = 1105986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Compute(Type2Message type2, NtlmAuthLevel level, string username, string password, string domain, out Il2CppStructArray<byte> lm, out Il2CppStructArray<byte> ntlm)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type2);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(username);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(domain);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_Compute_Public_Static_Void_Type2Message_NtlmAuthLevel_String_String_String_byref_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			lm = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			ntlm = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000DBA4 File Offset: 0x0000BDA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1106007, RefRangeEnd = 1106010, XrefRangeStart = 1105987, XrefRangeEnd = 1106007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetResponse(Il2CppStructArray<byte> challenge, Il2CppStructArray<byte> pwd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(challenge);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pwd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_GetResponse_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000DC1C File Offset: 0x0000BE1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1106013, RefRangeEnd = 1106017, XrefRangeStart = 1106010, XrefRangeEnd = 1106013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> PrepareDESKey(Il2CppStructArray<byte> key56bits, int position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key56bits);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_PrepareDESKey_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000DC90 File Offset: 0x0000BE90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1106035, RefRangeEnd = 1106037, XrefRangeStart = 1106017, XrefRangeEnd = 1106035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> PasswordToKey(string password, int position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChallengeResponse2.NativeMethodInfoPtr_PasswordToKey_Private_Static_Il2CppStructArray_1_Byte_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000DD04 File Offset: 0x0000BF04
		// Note: this type is marked as 'beforefieldinit'.
		static ChallengeResponse2()
		{
			Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Protocol.Ntlm", "ChallengeResponse2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr);
			ChallengeResponse2.NativeFieldInfoPtr_magic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, "magic");
			ChallengeResponse2.NativeFieldInfoPtr_nullEncMagic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, "nullEncMagic");
			ChallengeResponse2.NativeMethodInfoPtr_Compute_LM_Private_Static_Il2CppStructArray_1_Byte_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663573);
			ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLM_Password_Private_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663574);
			ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLM_Private_Static_Il2CppStructArray_1_Byte_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663575);
			ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLMv2_Session_Private_Static_Void_String_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663576);
			ChallengeResponse2.NativeMethodInfoPtr_Compute_NTLMv2_Private_Static_Il2CppStructArray_1_Byte_Type2Message_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663577);
			ChallengeResponse2.NativeMethodInfoPtr_Compute_Public_Static_Void_Type2Message_NtlmAuthLevel_String_String_String_byref_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663578);
			ChallengeResponse2.NativeMethodInfoPtr_GetResponse_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663579);
			ChallengeResponse2.NativeMethodInfoPtr_PrepareDESKey_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663580);
			ChallengeResponse2.NativeMethodInfoPtr_PasswordToKey_Private_Static_Il2CppStructArray_1_Byte_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChallengeResponse2>.NativeClassPtr, 100663581);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002190 File Offset: 0x00000390
		public ChallengeResponse2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000DE10 File Offset: 0x0000C010
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000DE3B File Offset: 0x0000C03B
		public unsafe static Il2CppStructArray<byte> magic
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ChallengeResponse2.NativeFieldInfoPtr_magic, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ChallengeResponse2.NativeFieldInfoPtr_magic, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000DE50 File Offset: 0x0000C050
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000DE7B File Offset: 0x0000C07B
		public unsafe static Il2CppStructArray<byte> nullEncMagic
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ChallengeResponse2.NativeFieldInfoPtr_nullEncMagic, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ChallengeResponse2.NativeFieldInfoPtr_nullEncMagic, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_magic;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeFieldInfoPtr_nullEncMagic;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_Compute_LM_Private_Static_Il2CppStructArray_1_Byte_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_Compute_NTLM_Password_Private_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_Compute_NTLM_Private_Static_Il2CppStructArray_1_Byte_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_Compute_NTLMv2_Session_Private_Static_Void_String_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_Compute_NTLMv2_Private_Static_Il2CppStructArray_1_Byte_Type2Message_String_String_String_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_Compute_Public_Static_Void_Type2Message_NtlmAuthLevel_String_String_String_byref_Il2CppStructArray_1_Byte_byref_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_GetResponse_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_PrepareDESKey_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_PasswordToKey_Private_Static_Il2CppStructArray_1_Byte_String_Int32_0;
	}
}
