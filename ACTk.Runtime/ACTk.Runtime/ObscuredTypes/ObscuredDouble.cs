using System;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	[StructLayout(2)]
	public struct ObscuredDouble
	{
		// Token: 0x0600018F RID: 399 RVA: 0x0000A5CC File Offset: 0x000087CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095355, RefRangeEnd = 1095356, XrefRangeStart = 1095349, XrefRangeEnd = 1095355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredDouble(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr__ctor_Private_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000A614 File Offset: 0x00008814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Encrypt(double value, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_Encrypt_Public_Static_Int64_Double_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000A67C File Offset: 0x0000887C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double Decrypt(long value, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_Decrypt_Public_Static_Double_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000A6E4 File Offset: 0x000088E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long MigrateEncrypted(long encrypted, byte fromVersion = 0, byte toVersion = 2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromVersion;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toVersion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_MigrateEncrypted_Public_Static_Int64_Int64_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000A760 File Offset: 0x00008960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095356, XrefRangeEnd = 1095357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDouble FromEncrypted(long encrypted, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDouble_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000A7C8 File Offset: 0x000089C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GenerateKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_GenerateKey_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000A80C File Offset: 0x00008A0C
		[CallerCount(0)]
		public unsafe long GetEncrypted(out long key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_GetEncrypted_Public_Int64_byref_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000A860 File Offset: 0x00008A60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095374, RefRangeEnd = 1095375, XrefRangeStart = 1095357, XrefRangeEnd = 1095374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(long encrypted, long key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int64_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000A8B8 File Offset: 0x00008AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095375, XrefRangeEnd = 1095376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetDecrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_GetDecrypted_Public_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000A8FC File Offset: 0x00008AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095376, XrefRangeEnd = 1095382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000A930 File Offset: 0x00008B30
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1095392, RefRangeEnd = 1095411, XrefRangeStart = 1095382, XrefRangeEnd = 1095392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double InternalDecrypt()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_InternalDecrypt_Private_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000A974 File Offset: 0x00008B74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1095412, RefRangeEnd = 1095415, XrefRangeStart = 1095411, XrefRangeEnd = 1095412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ObscuredDouble(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredDouble_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1095416, RefRangeEnd = 1095419, XrefRangeStart = 1095415, XrefRangeEnd = 1095416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator double(ObscuredDouble value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_Double_ObscuredDouble_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000AA1C File Offset: 0x00008C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095419, XrefRangeEnd = 1095426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator ObscuredDouble(ObscuredFloat f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref f;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_op_Explicit_Public_Static_ObscuredDouble_ObscuredFloat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000AA70 File Offset: 0x00008C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095426, XrefRangeEnd = 1095430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDouble operator ++(ObscuredDouble input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredDouble_ObscuredDouble_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000AAC4 File Offset: 0x00008CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095430, XrefRangeEnd = 1095434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDouble operator --(ObscuredDouble input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredDouble_ObscuredDouble_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000AB18 File Offset: 0x00008D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095434, XrefRangeEnd = 1095438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDouble Increment(ObscuredDouble input, double increment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref increment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_Increment_Private_Static_ObscuredDouble_ObscuredDouble_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000AB80 File Offset: 0x00008D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095438, XrefRangeEnd = 1095442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000ABC4 File Offset: 0x00008DC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095444, RefRangeEnd = 1095445, XrefRangeStart = 1095442, XrefRangeEnd = 1095444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000AC00 File Offset: 0x00008E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095445, XrefRangeEnd = 1095447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000AC54 File Offset: 0x00008E54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095447, XrefRangeEnd = 1095449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000ACA8 File Offset: 0x00008EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095449, XrefRangeEnd = 1095451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000AD14 File Offset: 0x00008F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095451, XrefRangeEnd = 1095457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000AD6C File Offset: 0x00008F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095457, XrefRangeEnd = 1095460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ObscuredDouble obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredDouble_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000ADC0 File Offset: 0x00008FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095460, XrefRangeEnd = 1095463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(ObscuredDouble other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredDouble_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000AE14 File Offset: 0x00009014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095463, XrefRangeEnd = 1095465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(double other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000AE68 File Offset: 0x00009068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095465, XrefRangeEnd = 1095467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000AEC0 File Offset: 0x000090C0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetNewCryptoKey(long newKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newKey;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000AF08 File Offset: 0x00009108
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyNewCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000AF3C File Offset: 0x0000913C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095467, XrefRangeEnd = 1095473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Encrypt(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_Encrypt_Public_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000AF90 File Offset: 0x00009190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095473, XrefRangeEnd = 1095479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double Decrypt(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_Decrypt_Public_Static_Double_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000AFE4 File Offset: 0x000091E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095479, XrefRangeEnd = 1095485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredDouble FromEncrypted(long encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDouble_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000B038 File Offset: 0x00009238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095485, XrefRangeEnd = 1095491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetEncrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_GetEncrypted_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000B07C File Offset: 0x0000927C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(long encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000B0C4 File Offset: 0x000092C4
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredDouble()
		{
			Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.ObscuredTypes", "ObscuredDouble");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr);
			ObscuredDouble.NativeFieldInfoPtr_currentCryptoKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, "currentCryptoKey");
			ObscuredDouble.NativeFieldInfoPtr_hiddenValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, "hiddenValue");
			ObscuredDouble.NativeFieldInfoPtr_hiddenValueOldByte8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, "hiddenValueOldByte8");
			ObscuredDouble.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, "inited");
			ObscuredDouble.NativeFieldInfoPtr_fakeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, "fakeValue");
			ObscuredDouble.NativeFieldInfoPtr_fakeValueActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, "fakeValueActive");
			ObscuredDouble.NativeMethodInfoPtr__ctor_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663572);
			ObscuredDouble.NativeMethodInfoPtr_Encrypt_Public_Static_Int64_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663573);
			ObscuredDouble.NativeMethodInfoPtr_Decrypt_Public_Static_Double_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663574);
			ObscuredDouble.NativeMethodInfoPtr_MigrateEncrypted_Public_Static_Int64_Int64_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663575);
			ObscuredDouble.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDouble_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663576);
			ObscuredDouble.NativeMethodInfoPtr_GenerateKey_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663577);
			ObscuredDouble.NativeMethodInfoPtr_GetEncrypted_Public_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663578);
			ObscuredDouble.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663579);
			ObscuredDouble.NativeMethodInfoPtr_GetDecrypted_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663580);
			ObscuredDouble.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663581);
			ObscuredDouble.NativeMethodInfoPtr_InternalDecrypt_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663582);
			ObscuredDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredDouble_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663583);
			ObscuredDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_Double_ObscuredDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663584);
			ObscuredDouble.NativeMethodInfoPtr_op_Explicit_Public_Static_ObscuredDouble_ObscuredFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663585);
			ObscuredDouble.NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredDouble_ObscuredDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663586);
			ObscuredDouble.NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredDouble_ObscuredDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663587);
			ObscuredDouble.NativeMethodInfoPtr_Increment_Private_Static_ObscuredDouble_ObscuredDouble_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663588);
			ObscuredDouble.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663589);
			ObscuredDouble.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663590);
			ObscuredDouble.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663591);
			ObscuredDouble.NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663592);
			ObscuredDouble.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663593);
			ObscuredDouble.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663594);
			ObscuredDouble.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663595);
			ObscuredDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663596);
			ObscuredDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663597);
			ObscuredDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663598);
			ObscuredDouble.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663599);
			ObscuredDouble.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663600);
			ObscuredDouble.NativeMethodInfoPtr_Encrypt_Public_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663601);
			ObscuredDouble.NativeMethodInfoPtr_Decrypt_Public_Static_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663602);
			ObscuredDouble.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDouble_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663603);
			ObscuredDouble.NativeMethodInfoPtr_GetEncrypted_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663604);
			ObscuredDouble.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, 100663605);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000B414 File Offset: 0x00009614
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, ref this));
		}

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeFieldInfoPtr_currentCryptoKey;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValue;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValueOldByte8;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr_fakeValue;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr_fakeValueActive;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Double_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_Int64_Double_Int64_0;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Double_Int64_Int64_0;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr_MigrateEncrypted_Public_Static_Int64_Int64_Byte_Byte_0;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDouble_Int64_Int64_0;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKey_Public_Static_Int64_0;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_Int64_byref_Int64_0;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_Int64_Int64_0;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_GetDecrypted_Public_Double_0;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_InternalDecrypt_Private_Double_0;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredDouble_Double_0;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Double_ObscuredDouble_0;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_ObscuredDouble_ObscuredFloat_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredDouble_ObscuredDouble_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredDouble_ObscuredDouble_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Private_Static_ObscuredDouble_ObscuredDouble_Double_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredDouble_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredDouble_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Double_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int64_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_Int64_Double_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Double_Int64_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredDouble_Int64_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_Int64_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_Int64_0;

		// Token: 0x040001B0 RID: 432
		[FieldOffset(0)]
		public long currentCryptoKey;

		// Token: 0x040001B1 RID: 433
		[FieldOffset(8)]
		public long hiddenValue;

		// Token: 0x040001B2 RID: 434
		[FieldOffset(16)]
		public ACTkByte8 hiddenValueOldByte8;

		// Token: 0x040001B3 RID: 435
		[FieldOffset(24)]
		[MarshalAs(4)]
		public bool inited;

		// Token: 0x040001B4 RID: 436
		[FieldOffset(32)]
		public double fakeValue;

		// Token: 0x040001B5 RID: 437
		[FieldOffset(40)]
		[MarshalAs(4)]
		public bool fakeValueActive;

		// Token: 0x02000015 RID: 21
		[StructLayout(2)]
		public struct DoubleLongBytesUnion
		{
			// Token: 0x060001B3 RID: 435 RVA: 0x0000B428 File Offset: 0x00009628
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095344, XrefRangeEnd = 1095345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static long Migrate(long value, byte fromVersion, byte toVersion)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromVersion;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toVersion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_Migrate_Internal_Static_Int64_Int64_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x0000B4A4 File Offset: 0x000096A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095345, XrefRangeEnd = 1095346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static long XorDoubleToLong(double value, long key)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_XorDoubleToLong_Internal_Static_Int64_Double_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001B5 RID: 437 RVA: 0x0000B50C File Offset: 0x0000970C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095346, XrefRangeEnd = 1095347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double XorLongToDouble(long value, long key)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_XorLongToDouble_Internal_Static_Double_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001B6 RID: 438 RVA: 0x0000B574 File Offset: 0x00009774
			[CallerCount(0)]
			public unsafe static ObscuredDouble.DoubleLongBytesUnion FromDouble(double value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_FromDouble_Private_Static_DoubleLongBytesUnion_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001B7 RID: 439 RVA: 0x0000B5C8 File Offset: 0x000097C8
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ObscuredDouble.DoubleLongBytesUnion FromLong(long value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_FromLong_Private_Static_DoubleLongBytesUnion_Int64_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001B8 RID: 440 RVA: 0x0000B61C File Offset: 0x0000981C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095347, XrefRangeEnd = 1095348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObscuredDouble.DoubleLongBytesUnion Shuffle(long key)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_Shuffle_Private_DoubleLongBytesUnion_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001B9 RID: 441 RVA: 0x0000B670 File Offset: 0x00009870
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095348, XrefRangeEnd = 1095349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObscuredDouble.DoubleLongBytesUnion UnShuffle(long key)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_UnShuffle_Private_DoubleLongBytesUnion_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001BA RID: 442 RVA: 0x0000B6C4 File Offset: 0x000098C4
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleLongBytesUnion()
			{
				Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObscuredDouble>.NativeClassPtr, "DoubleLongBytesUnion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr);
				ObscuredDouble.DoubleLongBytesUnion.NativeFieldInfoPtr_d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, "d");
				ObscuredDouble.DoubleLongBytesUnion.NativeFieldInfoPtr_l = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, "l");
				ObscuredDouble.DoubleLongBytesUnion.NativeFieldInfoPtr_b8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, "b8");
				ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_Migrate_Internal_Static_Int64_Int64_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, 100663606);
				ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_XorDoubleToLong_Internal_Static_Int64_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, 100663607);
				ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_XorLongToDouble_Internal_Static_Double_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, 100663608);
				ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_FromDouble_Private_Static_DoubleLongBytesUnion_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, 100663609);
				ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_FromLong_Private_Static_DoubleLongBytesUnion_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, 100663610);
				ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_Shuffle_Private_DoubleLongBytesUnion_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, 100663611);
				ObscuredDouble.DoubleLongBytesUnion.NativeMethodInfoPtr_UnShuffle_Private_DoubleLongBytesUnion_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, 100663612);
			}

			// Token: 0x060001BB RID: 443 RVA: 0x0000B7B7 File Offset: 0x000099B7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredDouble.DoubleLongBytesUnion>.NativeClassPtr, ref this));
			}

			// Token: 0x040001B6 RID: 438
			private static readonly IntPtr NativeFieldInfoPtr_d;

			// Token: 0x040001B7 RID: 439
			private static readonly IntPtr NativeFieldInfoPtr_l;

			// Token: 0x040001B8 RID: 440
			private static readonly IntPtr NativeFieldInfoPtr_b8;

			// Token: 0x040001B9 RID: 441
			private static readonly IntPtr NativeMethodInfoPtr_Migrate_Internal_Static_Int64_Int64_Byte_Byte_0;

			// Token: 0x040001BA RID: 442
			private static readonly IntPtr NativeMethodInfoPtr_XorDoubleToLong_Internal_Static_Int64_Double_Int64_0;

			// Token: 0x040001BB RID: 443
			private static readonly IntPtr NativeMethodInfoPtr_XorLongToDouble_Internal_Static_Double_Int64_Int64_0;

			// Token: 0x040001BC RID: 444
			private static readonly IntPtr NativeMethodInfoPtr_FromDouble_Private_Static_DoubleLongBytesUnion_Double_0;

			// Token: 0x040001BD RID: 445
			private static readonly IntPtr NativeMethodInfoPtr_FromLong_Private_Static_DoubleLongBytesUnion_Int64_0;

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Private_DoubleLongBytesUnion_Int64_0;

			// Token: 0x040001BF RID: 447
			private static readonly IntPtr NativeMethodInfoPtr_UnShuffle_Private_DoubleLongBytesUnion_Int64_0;

			// Token: 0x040001C0 RID: 448
			[FieldOffset(0)]
			public double d;

			// Token: 0x040001C1 RID: 449
			[FieldOffset(0)]
			public long l;

			// Token: 0x040001C2 RID: 450
			[FieldOffset(0)]
			public ACTkByte8 b8;
		}
	}
}
