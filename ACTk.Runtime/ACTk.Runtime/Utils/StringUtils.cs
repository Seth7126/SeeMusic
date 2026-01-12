using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000004 RID: 4
	public static class StringUtils : Object
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002644 File Offset: 0x00000844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092094, XrefRangeEnd = 1092096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CharsToBytes(Il2CppStructArray<char> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_CharsToBytes_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000026A4 File Offset: 0x000008A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1092108, RefRangeEnd = 1092110, XrefRangeStart = 1092096, XrefRangeEnd = 1092108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> StringToBytes(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_StringToBytes_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002704 File Offset: 0x00000904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092110, XrefRangeEnd = 1092112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> BytesToChars(Il2CppStructArray<byte> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_BytesToChars_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002764 File Offset: 0x00000964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092112, XrefRangeEnd = 1092114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BytesToString(Il2CppStructArray<byte> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_BytesToString_Public_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000027B8 File Offset: 0x000009B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1092115, RefRangeEnd = 1092116, XrefRangeStart = 1092114, XrefRangeEnd = 1092115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BytesToString(Il2CppStructArray<byte> input, int index, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_BytesToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002834 File Offset: 0x00000A34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1092128, RefRangeEnd = 1092131, XrefRangeStart = 1092116, XrefRangeEnd = 1092128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string HashBytesToHexString(Il2CppStructArray<byte> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_HashBytesToHexString_Public_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002888 File Offset: 0x00000A88
		// Note: this type is marked as 'beforefieldinit'.
		static StringUtils()
		{
			Il2CppClassPointerStore<StringUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Utils", "StringUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringUtils>.NativeClassPtr);
			StringUtils.NativeFieldInfoPtr_HexArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, "HexArray");
			StringUtils.NativeMethodInfoPtr_CharsToBytes_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100663312);
			StringUtils.NativeMethodInfoPtr_StringToBytes_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100663313);
			StringUtils.NativeMethodInfoPtr_BytesToChars_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100663314);
			StringUtils.NativeMethodInfoPtr_BytesToString_Public_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100663315);
			StringUtils.NativeMethodInfoPtr_BytesToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100663316);
			StringUtils.NativeMethodInfoPtr_HashBytesToHexString_Public_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100663317);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000222C File Offset: 0x0000042C
		public StringUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002944 File Offset: 0x00000B44
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000296F File Offset: 0x00000B6F
		public unsafe static Il2CppStructArray<char> HexArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringUtils.NativeFieldInfoPtr_HexArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringUtils.NativeFieldInfoPtr_HexArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_HexArray;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_CharsToBytes_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_StringToBytes_Public_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_BytesToChars_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_BytesToString_Public_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_BytesToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_HashBytesToHexString_Public_Static_String_Il2CppStructArray_1_Byte_0;
	}
}
