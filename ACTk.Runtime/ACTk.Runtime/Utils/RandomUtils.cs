using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000003 RID: 3
	public static class RandomUtils : Object
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002238 File Offset: 0x00000438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092037, XrefRangeEnd = 1092049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GenerateRandomString(int length)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateRandomString_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002288 File Offset: 0x00000488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092049, XrefRangeEnd = 1092053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte GenerateByteKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateByteKey_Internal_Static_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022CC File Offset: 0x000004CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092053, XrefRangeEnd = 1092057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte GenerateSByteKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateSByteKey_Internal_Static_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002310 File Offset: 0x00000510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092057, XrefRangeEnd = 1092061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char GenerateCharKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateCharKey_Internal_Static_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002354 File Offset: 0x00000554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092061, XrefRangeEnd = 1092065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short GenerateShortKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateShortKey_Internal_Static_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002398 File Offset: 0x00000598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092065, XrefRangeEnd = 1092069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort GenerateUShortKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateUShortKey_Internal_Static_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023DC File Offset: 0x000005DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092069, XrefRangeEnd = 1092073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateIntKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateIntKey_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002420 File Offset: 0x00000620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GenerateUIntKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateUIntKey_Internal_Static_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002464 File Offset: 0x00000664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092073, XrefRangeEnd = 1092077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GenerateLongKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateLongKey_Internal_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000024A8 File Offset: 0x000006A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong GenerateULongKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateULongKey_Internal_Static_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024EC File Offset: 0x000006EC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1092085, RefRangeEnd = 1092094, XrefRangeStart = 1092077, XrefRangeEnd = 1092085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GenerateCharArrayKey(ref Il2CppStructArray<char> arrayToFill)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(arrayToFill);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomUtils.NativeMethodInfoPtr_GenerateCharArrayKey_Internal_Static_Void_byref_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002538 File Offset: 0x00000738
		// Note: this type is marked as 'beforefieldinit'.
		static RandomUtils()
		{
			Il2CppClassPointerStore<RandomUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Utils", "RandomUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr);
			RandomUtils.NativeMethodInfoPtr_GenerateRandomString_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663301);
			RandomUtils.NativeMethodInfoPtr_GenerateByteKey_Internal_Static_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663302);
			RandomUtils.NativeMethodInfoPtr_GenerateSByteKey_Internal_Static_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663303);
			RandomUtils.NativeMethodInfoPtr_GenerateCharKey_Internal_Static_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663304);
			RandomUtils.NativeMethodInfoPtr_GenerateShortKey_Internal_Static_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663305);
			RandomUtils.NativeMethodInfoPtr_GenerateUShortKey_Internal_Static_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663306);
			RandomUtils.NativeMethodInfoPtr_GenerateIntKey_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663307);
			RandomUtils.NativeMethodInfoPtr_GenerateUIntKey_Internal_Static_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663308);
			RandomUtils.NativeMethodInfoPtr_GenerateLongKey_Internal_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663309);
			RandomUtils.NativeMethodInfoPtr_GenerateULongKey_Internal_Static_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663310);
			RandomUtils.NativeMethodInfoPtr_GenerateCharArrayKey_Internal_Static_Void_byref_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomUtils>.NativeClassPtr, 100663311);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000222C File Offset: 0x0000042C
		public RandomUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_GenerateRandomString_Public_Static_String_Int32_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_GenerateByteKey_Internal_Static_Byte_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSByteKey_Internal_Static_SByte_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCharKey_Internal_Static_Char_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_GenerateShortKey_Internal_Static_Int16_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUShortKey_Internal_Static_UInt16_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_GenerateIntKey_Internal_Static_Int32_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUIntKey_Internal_Static_UInt32_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_GenerateLongKey_Internal_Static_Int64_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_GenerateULongKey_Internal_Static_UInt64_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCharArrayKey_Internal_Static_Void_byref_Il2CppStructArray_1_Char_0;
	}
}
