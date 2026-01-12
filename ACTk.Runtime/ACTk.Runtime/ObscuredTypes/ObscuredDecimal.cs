using System;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	[StructLayout(2)]
	public struct ObscuredDecimal
	{
		// Token: 0x06000161 RID: 353 RVA: 0x0000938C File Offset: 0x0000758C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1095180, RefRangeEnd = 1095182, XrefRangeStart = 1095170, XrefRangeEnd = 1095180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredDecimal(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr__ctor_Private_Void_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000093D4 File Offset: 0x000075D4
		[CallerCount(0)]
		public unsafe static Decimal Encrypt(Decimal value, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_Encrypt_Public_Static_Decimal_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000943C File Offset: 0x0000763C
		[CallerCount(0)]
		public unsafe static Decimal Decrypt(Decimal value, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_Decrypt_Public_Static_Decimal_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000094A4 File Offset: 0x000076A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095182, XrefRangeEnd = 1095183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDecimal FromEncrypted(Decimal encrypted, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDecimal_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000950C File Offset: 0x0000770C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GenerateKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_GenerateKey_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00009550 File Offset: 0x00007750
		[CallerCount(0)]
		public unsafe Decimal GetEncrypted(out long key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_GetEncrypted_Public_Decimal_byref_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000095A4 File Offset: 0x000077A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095192, RefRangeEnd = 1095193, XrefRangeStart = 1095183, XrefRangeEnd = 1095192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(Decimal encrypted, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_SetEncrypted_Public_Void_Decimal_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000095FC File Offset: 0x000077FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095193, XrefRangeEnd = 1095194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal GetDecrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_GetDecrypted_Public_Decimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00009640 File Offset: 0x00007840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095194, XrefRangeEnd = 1095199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00009674 File Offset: 0x00007874
		[CallerCount(0)]
		public unsafe static ACTkByte16 InternalEncrypt(Decimal value, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_InternalEncrypt_Private_Static_ACTkByte16_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000096DC File Offset: 0x000078DC
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1095207, RefRangeEnd = 1095226, XrefRangeStart = 1095199, XrefRangeEnd = 1095207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal InternalDecrypt()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_InternalDecrypt_Private_Decimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00009720 File Offset: 0x00007920
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095227, RefRangeEnd = 1095228, XrefRangeStart = 1095226, XrefRangeEnd = 1095227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ObscuredDecimal(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredDecimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00009774 File Offset: 0x00007974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(ObscuredDecimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_ObscuredDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000097C8 File Offset: 0x000079C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095228, XrefRangeEnd = 1095234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator ObscuredDecimal(ObscuredFloat f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref f;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_op_Explicit_Public_Static_ObscuredDecimal_ObscuredFloat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000981C File Offset: 0x00007A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095234, XrefRangeEnd = 1095245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDecimal operator ++(ObscuredDecimal input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredDecimal_ObscuredDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00009870 File Offset: 0x00007A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095245, XrefRangeEnd = 1095256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDecimal operator --(ObscuredDecimal input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredDecimal_ObscuredDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000098C4 File Offset: 0x00007AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095256, XrefRangeEnd = 1095263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDecimal Increment(ObscuredDecimal input, Decimal increment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref increment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_Increment_Private_Static_ObscuredDecimal_ObscuredDecimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000992C File Offset: 0x00007B2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095263, XrefRangeEnd = 1095268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00009970 File Offset: 0x00007B70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095273, RefRangeEnd = 1095274, XrefRangeStart = 1095268, XrefRangeEnd = 1095273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000099AC File Offset: 0x00007BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095274, XrefRangeEnd = 1095279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00009A00 File Offset: 0x00007C00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095279, XrefRangeEnd = 1095284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00009A54 File Offset: 0x00007C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095284, XrefRangeEnd = 1095289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00009AC0 File Offset: 0x00007CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095289, XrefRangeEnd = 1095298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00009B18 File Offset: 0x00007D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095298, XrefRangeEnd = 1095304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ObscuredDecimal obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredDecimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00009B6C File Offset: 0x00007D6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095304, XrefRangeEnd = 1095310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(ObscuredDecimal other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredDecimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00009BC0 File Offset: 0x00007DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095310, XrefRangeEnd = 1095315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Decimal other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00009C14 File Offset: 0x00007E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095315, XrefRangeEnd = 1095320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00009C6C File Offset: 0x00007E6C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetNewCryptoKey(long newKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newKey;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00009CB4 File Offset: 0x00007EB4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyNewCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00009CE8 File Offset: 0x00007EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095320, XrefRangeEnd = 1095326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Encrypt(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_Encrypt_Public_Static_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00009D3C File Offset: 0x00007F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095326, XrefRangeEnd = 1095332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Decrypt(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_Decrypt_Public_Static_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00009D90 File Offset: 0x00007F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095332, XrefRangeEnd = 1095338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDecimal FromEncrypted(Decimal encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDecimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00009DE4 File Offset: 0x00007FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095338, XrefRangeEnd = 1095344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal GetEncrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_GetEncrypted_Public_Decimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009E28 File Offset: 0x00008028
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(Decimal encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.NativeMethodInfoPtr_SetEncrypted_Public_Void_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009E70 File Offset: 0x00008070
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredDecimal()
		{
			Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.ObscuredTypes", "ObscuredDecimal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr);
			ObscuredDecimal.NativeFieldInfoPtr_currentCryptoKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, "currentCryptoKey");
			ObscuredDecimal.NativeFieldInfoPtr_hiddenValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, "hiddenValue");
			ObscuredDecimal.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, "inited");
			ObscuredDecimal.NativeFieldInfoPtr_fakeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, "fakeValue");
			ObscuredDecimal.NativeFieldInfoPtr_fakeValueActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, "fakeValueActive");
			ObscuredDecimal.NativeMethodInfoPtr__ctor_Private_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663530);
			ObscuredDecimal.NativeMethodInfoPtr_Encrypt_Public_Static_Decimal_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663531);
			ObscuredDecimal.NativeMethodInfoPtr_Decrypt_Public_Static_Decimal_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663532);
			ObscuredDecimal.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDecimal_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663533);
			ObscuredDecimal.NativeMethodInfoPtr_GenerateKey_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663534);
			ObscuredDecimal.NativeMethodInfoPtr_GetEncrypted_Public_Decimal_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663535);
			ObscuredDecimal.NativeMethodInfoPtr_SetEncrypted_Public_Void_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663536);
			ObscuredDecimal.NativeMethodInfoPtr_GetDecrypted_Public_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663537);
			ObscuredDecimal.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663538);
			ObscuredDecimal.NativeMethodInfoPtr_InternalEncrypt_Private_Static_ACTkByte16_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663539);
			ObscuredDecimal.NativeMethodInfoPtr_InternalDecrypt_Private_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663540);
			ObscuredDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredDecimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663541);
			ObscuredDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_ObscuredDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663542);
			ObscuredDecimal.NativeMethodInfoPtr_op_Explicit_Public_Static_ObscuredDecimal_ObscuredFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663543);
			ObscuredDecimal.NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredDecimal_ObscuredDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663544);
			ObscuredDecimal.NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredDecimal_ObscuredDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663545);
			ObscuredDecimal.NativeMethodInfoPtr_Increment_Private_Static_ObscuredDecimal_ObscuredDecimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663546);
			ObscuredDecimal.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663547);
			ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663548);
			ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663549);
			ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663550);
			ObscuredDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663551);
			ObscuredDecimal.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663552);
			ObscuredDecimal.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663553);
			ObscuredDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663554);
			ObscuredDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663555);
			ObscuredDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663556);
			ObscuredDecimal.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663557);
			ObscuredDecimal.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663558);
			ObscuredDecimal.NativeMethodInfoPtr_Encrypt_Public_Static_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663559);
			ObscuredDecimal.NativeMethodInfoPtr_Decrypt_Public_Static_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663560);
			ObscuredDecimal.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDecimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663561);
			ObscuredDecimal.NativeMethodInfoPtr_GetEncrypted_Public_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663562);
			ObscuredDecimal.NativeMethodInfoPtr_SetEncrypted_Public_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, 100663563);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000A1AC File Offset: 0x000083AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, ref this));
		}

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeFieldInfoPtr_currentCryptoKey;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValue;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeFieldInfoPtr_fakeValue;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeFieldInfoPtr_fakeValueActive;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Decimal_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_Decimal_Decimal_Int64_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Decimal_Decimal_Int64_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDecimal_Decimal_Int64_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKey_Public_Static_Int64_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_Decimal_byref_Int64_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_Decimal_Int64_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_GetDecrypted_Public_Decimal_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_InternalEncrypt_Private_Static_ACTkByte16_Decimal_Int64_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_InternalDecrypt_Private_Decimal_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredDecimal_Decimal_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_ObscuredDecimal_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_ObscuredDecimal_ObscuredFloat_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredDecimal_ObscuredDecimal_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredDecimal_ObscuredDecimal_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Private_Static_ObscuredDecimal_ObscuredDecimal_Decimal_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredDecimal_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredDecimal_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Decimal_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int64_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_Decimal_Decimal_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Decimal_Decimal_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDecimal_Decimal_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_Decimal_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_Decimal_0;

		// Token: 0x04000173 RID: 371
		[FieldOffset(0)]
		public long currentCryptoKey;

		// Token: 0x04000174 RID: 372
		[FieldOffset(8)]
		public ACTkByte16 hiddenValue;

		// Token: 0x04000175 RID: 373
		[FieldOffset(24)]
		[MarshalAs(4)]
		public bool inited;

		// Token: 0x04000176 RID: 374
		[FieldOffset(32)]
		public Decimal fakeValue;

		// Token: 0x04000177 RID: 375
		[FieldOffset(48)]
		[MarshalAs(4)]
		public bool fakeValueActive;

		// Token: 0x02000013 RID: 19
		[StructLayout(2)]
		public struct DecimalLongBytesUnion
		{
			// Token: 0x06000185 RID: 389 RVA: 0x0000A1C0 File Offset: 0x000083C0
			[CallerCount(0)]
			public unsafe static Decimal XorDecimalToDecimal(Decimal value, long key)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorDecimalToDecimal_Internal_Static_Decimal_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000186 RID: 390 RVA: 0x0000A228 File Offset: 0x00008428
			[CallerCount(0)]
			public unsafe static ACTkByte16 XorDecimalToB16(Decimal value, long key)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorDecimalToB16_Internal_Static_ACTkByte16_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000187 RID: 391 RVA: 0x0000A290 File Offset: 0x00008490
			[CallerCount(0)]
			public unsafe static Decimal XorB16ToDecimal(ACTkByte16 value, long key)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorB16ToDecimal_Internal_Static_Decimal_ACTkByte16_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000188 RID: 392 RVA: 0x0000A2F8 File Offset: 0x000084F8
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Decimal ConvertB16ToDecimal(ACTkByte16 value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_ConvertB16ToDecimal_Internal_Static_Decimal_ACTkByte16_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000189 RID: 393 RVA: 0x0000A34C File Offset: 0x0000854C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ACTkByte16 ConvertDecimalToB16(Decimal value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_ConvertDecimalToB16_Internal_Static_ACTkByte16_Decimal_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600018A RID: 394 RVA: 0x0000A3A0 File Offset: 0x000085A0
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ObscuredDecimal.DecimalLongBytesUnion FromDecimal(Decimal value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_FromDecimal_Private_Static_DecimalLongBytesUnion_Decimal_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600018B RID: 395 RVA: 0x0000A3F4 File Offset: 0x000085F4
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ObscuredDecimal.DecimalLongBytesUnion FromB16(ACTkByte16 value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_FromB16_Private_Static_DecimalLongBytesUnion_ACTkByte16_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600018C RID: 396 RVA: 0x0000A448 File Offset: 0x00008648
			[CallerCount(0)]
			public unsafe ObscuredDecimal.DecimalLongBytesUnion XorLongs(long key)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorLongs_Private_DecimalLongBytesUnion_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600018D RID: 397 RVA: 0x0000A49C File Offset: 0x0000869C
			// Note: this type is marked as 'beforefieldinit'.
			static DecimalLongBytesUnion()
			{
				Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObscuredDecimal>.NativeClassPtr, "DecimalLongBytesUnion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr);
				ObscuredDecimal.DecimalLongBytesUnion.NativeFieldInfoPtr_d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, "d");
				ObscuredDecimal.DecimalLongBytesUnion.NativeFieldInfoPtr_l1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, "l1");
				ObscuredDecimal.DecimalLongBytesUnion.NativeFieldInfoPtr_l2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, "l2");
				ObscuredDecimal.DecimalLongBytesUnion.NativeFieldInfoPtr_b16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, "b16");
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorDecimalToDecimal_Internal_Static_Decimal_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663564);
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorDecimalToB16_Internal_Static_ACTkByte16_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663565);
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorB16ToDecimal_Internal_Static_Decimal_ACTkByte16_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663566);
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_ConvertB16ToDecimal_Internal_Static_Decimal_ACTkByte16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663567);
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_ConvertDecimalToB16_Internal_Static_ACTkByte16_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663568);
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_FromDecimal_Private_Static_DecimalLongBytesUnion_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663569);
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_FromB16_Private_Static_DecimalLongBytesUnion_ACTkByte16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663570);
				ObscuredDecimal.DecimalLongBytesUnion.NativeMethodInfoPtr_XorLongs_Private_DecimalLongBytesUnion_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, 100663571);
			}

			// Token: 0x0600018E RID: 398 RVA: 0x0000A5B7 File Offset: 0x000087B7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredDecimal.DecimalLongBytesUnion>.NativeClassPtr, ref this));
			}

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeFieldInfoPtr_d;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeFieldInfoPtr_l1;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr_l2;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr_b16;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr_XorDecimalToDecimal_Internal_Static_Decimal_Decimal_Int64_0;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr_XorDecimalToB16_Internal_Static_ACTkByte16_Decimal_Int64_0;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeMethodInfoPtr_XorB16ToDecimal_Internal_Static_Decimal_ACTkByte16_Int64_0;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeMethodInfoPtr_ConvertB16ToDecimal_Internal_Static_Decimal_ACTkByte16_0;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeMethodInfoPtr_ConvertDecimalToB16_Internal_Static_ACTkByte16_Decimal_0;

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeMethodInfoPtr_FromDecimal_Private_Static_DecimalLongBytesUnion_Decimal_0;

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeMethodInfoPtr_FromB16_Private_Static_DecimalLongBytesUnion_ACTkByte16_0;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeMethodInfoPtr_XorLongs_Private_DecimalLongBytesUnion_Int64_0;

			// Token: 0x04000184 RID: 388
			[FieldOffset(0)]
			public Decimal d;

			// Token: 0x04000185 RID: 389
			[FieldOffset(0)]
			public long l1;

			// Token: 0x04000186 RID: 390
			[FieldOffset(8)]
			public long l2;

			// Token: 0x04000187 RID: 391
			[FieldOffset(0)]
			public ACTkByte16 b16;
		}
	}
}
