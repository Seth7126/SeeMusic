using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003D3 RID: 979
	public static class Utils : Object
	{
		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002F92 RID: 12178 RVA: 0x0010C6D0 File Offset: 0x0010A8D0
		public unsafe static RNGCryptoServiceProvider StaticRandomNumberGenerator
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1314589, RefRangeEnd = 1314598, XrefRangeStart = 1314576, XrefRangeEnd = 1314589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_get_StaticRandomNumberGenerator_Internal_Static_get_RNGCryptoServiceProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RNGCryptoServiceProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x0010C718 File Offset: 0x0010A918
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1314602, RefRangeEnd = 1314617, XrefRangeStart = 1314598, XrefRangeEnd = 1314602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GenerateRandom(int keySize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keySize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_GenerateRandom_Internal_Static_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x0010C774 File Offset: 0x0010A974
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasAlgorithm(int dwCalg, int dwKeySize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwCalg;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwKeySize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_HasAlgorithm_Internal_Static_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x0010C7DC File Offset: 0x0010A9DC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1314636, RefRangeEnd = 1314652, XrefRangeStart = 1314617, XrefRangeEnd = 1314636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DiscardWhiteSpaces(string inputBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(inputBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_DiscardWhiteSpaces_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x0010C830 File Offset: 0x0010AA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314652, XrefRangeEnd = 1314671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DiscardWhiteSpaces(string inputBuffer, int inputOffset, int inputCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(inputBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_DiscardWhiteSpaces_Internal_Static_String_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x0010C8AC File Offset: 0x0010AAAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1314672, RefRangeEnd = 1314673, XrefRangeStart = 1314671, XrefRangeEnd = 1314672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConvertByteArrayToInt(Il2CppStructArray<byte> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_ConvertByteArrayToInt_Internal_Static_Int32_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x0010C904 File Offset: 0x0010AB04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1314681, RefRangeEnd = 1314682, XrefRangeStart = 1314673, XrefRangeEnd = 1314681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ConvertIntToByteArray(int dwInput)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwInput;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_ConvertIntToByteArray_Internal_Static_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x0010C960 File Offset: 0x0010AB60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1314686, RefRangeEnd = 1314688, XrefRangeStart = 1314682, XrefRangeEnd = 1314686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FixupKeyParity(Il2CppStructArray<byte> key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_FixupKeyParity_Internal_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x0010C9C0 File Offset: 0x0010ABC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1314688, RefRangeEnd = 1314689, XrefRangeStart = 1314688, XrefRangeEnd = 1314688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DWORDFromLittleEndian(uint* x, int digits, byte* block)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(block);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_DWORDFromLittleEndian_Internal_Static_Void_ptr_UInt32_Int32_ptr_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x0010CA38 File Offset: 0x0010AC38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1314689, RefRangeEnd = 1314690, XrefRangeStart = 1314689, XrefRangeEnd = 1314689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DWORDToLittleEndian(Il2CppStructArray<byte> block, Il2CppStructArray<uint> x, int digits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_DWORDToLittleEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x0010CAB0 File Offset: 0x0010ACB0
		[CallerCount(0)]
		public unsafe static void DWORDFromBigEndian(uint* x, int digits, byte* block)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(block);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_DWORDFromBigEndian_Internal_Static_Void_ptr_UInt32_Int32_ptr_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x0010CB28 File Offset: 0x0010AD28
		[CallerCount(0)]
		public unsafe static void DWORDToBigEndian(Il2CppStructArray<byte> block, Il2CppStructArray<uint> x, int digits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_DWORDToBigEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x0010CBA0 File Offset: 0x0010ADA0
		[CallerCount(0)]
		public unsafe static void QuadWordFromBigEndian(ulong* x, int digits, byte* block)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(block);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_QuadWordFromBigEndian_Internal_Static_Void_ptr_UInt64_Int32_ptr_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x0010CC18 File Offset: 0x0010AE18
		[CallerCount(0)]
		public unsafe static void QuadWordToBigEndian(Il2CppStructArray<byte> block, Il2CppStructArray<ulong> x, int digits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_QuadWordToBigEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x0010CC90 File Offset: 0x0010AE90
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _ProduceLegacyHmacValues()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr__ProduceLegacyHmacValues_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x0010CCD4 File Offset: 0x0010AED4
		// Note: this type is marked as 'beforefieldinit'.
		static Utils()
		{
			Il2CppClassPointerStore<Utils>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "Utils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Utils>.NativeClassPtr);
			Utils.NativeFieldInfoPtr__rng = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "_rng");
			Utils.NativeMethodInfoPtr_get_StaticRandomNumberGenerator_Internal_Static_get_RNGCryptoServiceProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670016);
			Utils.NativeMethodInfoPtr_GenerateRandom_Internal_Static_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670017);
			Utils.NativeMethodInfoPtr_HasAlgorithm_Internal_Static_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670018);
			Utils.NativeMethodInfoPtr_DiscardWhiteSpaces_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670019);
			Utils.NativeMethodInfoPtr_DiscardWhiteSpaces_Internal_Static_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670020);
			Utils.NativeMethodInfoPtr_ConvertByteArrayToInt_Internal_Static_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670021);
			Utils.NativeMethodInfoPtr_ConvertIntToByteArray_Internal_Static_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670022);
			Utils.NativeMethodInfoPtr_FixupKeyParity_Internal_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670023);
			Utils.NativeMethodInfoPtr_DWORDFromLittleEndian_Internal_Static_Void_ptr_UInt32_Int32_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670024);
			Utils.NativeMethodInfoPtr_DWORDToLittleEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670025);
			Utils.NativeMethodInfoPtr_DWORDFromBigEndian_Internal_Static_Void_ptr_UInt32_Int32_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670026);
			Utils.NativeMethodInfoPtr_DWORDToBigEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670027);
			Utils.NativeMethodInfoPtr_QuadWordFromBigEndian_Internal_Static_Void_ptr_UInt64_Int32_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670028);
			Utils.NativeMethodInfoPtr_QuadWordToBigEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670029);
			Utils.NativeMethodInfoPtr__ProduceLegacyHmacValues_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100670030);
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x0000215C File Offset: 0x0000035C
		public Utils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x0010CE44 File Offset: 0x0010B044
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x0010CE6F File Offset: 0x0010B06F
		public unsafe static RNGCryptoServiceProvider _rng
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr__rng, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RNGCryptoServiceProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr__rng, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400298D RID: 10637
		private static readonly IntPtr NativeFieldInfoPtr__rng;

		// Token: 0x0400298E RID: 10638
		private static readonly IntPtr NativeMethodInfoPtr_get_StaticRandomNumberGenerator_Internal_Static_get_RNGCryptoServiceProvider_0;

		// Token: 0x0400298F RID: 10639
		private static readonly IntPtr NativeMethodInfoPtr_GenerateRandom_Internal_Static_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002990 RID: 10640
		private static readonly IntPtr NativeMethodInfoPtr_HasAlgorithm_Internal_Static_Boolean_Int32_Int32_0;

		// Token: 0x04002991 RID: 10641
		private static readonly IntPtr NativeMethodInfoPtr_DiscardWhiteSpaces_Internal_Static_String_String_0;

		// Token: 0x04002992 RID: 10642
		private static readonly IntPtr NativeMethodInfoPtr_DiscardWhiteSpaces_Internal_Static_String_String_Int32_Int32_0;

		// Token: 0x04002993 RID: 10643
		private static readonly IntPtr NativeMethodInfoPtr_ConvertByteArrayToInt_Internal_Static_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002994 RID: 10644
		private static readonly IntPtr NativeMethodInfoPtr_ConvertIntToByteArray_Internal_Static_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002995 RID: 10645
		private static readonly IntPtr NativeMethodInfoPtr_FixupKeyParity_Internal_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002996 RID: 10646
		private static readonly IntPtr NativeMethodInfoPtr_DWORDFromLittleEndian_Internal_Static_Void_ptr_UInt32_Int32_ptr_Byte_0;

		// Token: 0x04002997 RID: 10647
		private static readonly IntPtr NativeMethodInfoPtr_DWORDToLittleEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Int32_0;

		// Token: 0x04002998 RID: 10648
		private static readonly IntPtr NativeMethodInfoPtr_DWORDFromBigEndian_Internal_Static_Void_ptr_UInt32_Int32_ptr_Byte_0;

		// Token: 0x04002999 RID: 10649
		private static readonly IntPtr NativeMethodInfoPtr_DWORDToBigEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Int32_0;

		// Token: 0x0400299A RID: 10650
		private static readonly IntPtr NativeMethodInfoPtr_QuadWordFromBigEndian_Internal_Static_Void_ptr_UInt64_Int32_ptr_Byte_0;

		// Token: 0x0400299B RID: 10651
		private static readonly IntPtr NativeMethodInfoPtr_QuadWordToBigEndian_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt64_Int32_0;

		// Token: 0x0400299C RID: 10652
		private static readonly IntPtr NativeMethodInfoPtr__ProduceLegacyHmacValues_Internal_Static_Boolean_0;
	}
}
