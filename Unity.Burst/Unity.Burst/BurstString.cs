using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Burst
{
	// Token: 0x0200000A RID: 10
	public static class BurstString : Object
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002B94 File Offset: 0x00000D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174929, XrefRangeEnd = 1174930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyFixedString(byte* dest, int destLength, byte* src, int srcLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_CopyFixedString_Public_Static_Void_ptr_Byte_Int32_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002C1C File Offset: 0x00000E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174930, XrefRangeEnd = 1174937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, byte* src, int srcLength, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcLength;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_ptr_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002CCC File Offset: 0x00000ECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174937, XrefRangeEnd = 1174941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, float value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002D64 File Offset: 0x00000F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174941, XrefRangeEnd = 1174945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, double value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Double_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002DFC File Offset: 0x00000FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174945, XrefRangeEnd = 1174952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, bool value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002E94 File Offset: 0x00001094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174952, XrefRangeEnd = 1174963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, char value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002F2C File Offset: 0x0000112C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174963, XrefRangeEnd = 1174970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, byte value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002FC4 File Offset: 0x000011C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174970, XrefRangeEnd = 1174977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, ushort value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt16_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000305C File Offset: 0x0000125C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174977, XrefRangeEnd = 1174981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, uint value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000030F4 File Offset: 0x000012F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174981, XrefRangeEnd = 1174985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, ulong value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000318C File Offset: 0x0000138C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174985, XrefRangeEnd = 1174992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, sbyte value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_SByte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003224 File Offset: 0x00001424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174992, XrefRangeEnd = 1174999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, short value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int16_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000032BC File Offset: 0x000014BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174999, XrefRangeEnd = 1175006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, int value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003354 File Offset: 0x00001554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175006, XrefRangeEnd = 1175013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Format(byte* dest, ref int destIndex, int destLength, long value, int formatOptionsRaw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptionsRaw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000033EC File Offset: 0x000015EC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1175024, RefRangeEnd = 1175032, XrefRangeStart = 1175013, XrefRangeEnd = 1175024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConvertUnsignedIntegerToString(byte* dest, ref int destIndex, int destLength, ulong value, BurstString.FormatOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_ConvertUnsignedIntegerToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_FormatOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003484 File Offset: 0x00001684
		[CallerCount(0)]
		public unsafe static int GetLengthIntegerToString(long value, int basis, int zeroPadding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref basis;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zeroPadding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_GetLengthIntegerToString_Private_Static_Int32_Int64_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003500 File Offset: 0x00001700
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1175044, RefRangeEnd = 1175049, XrefRangeStart = 1175032, XrefRangeEnd = 1175044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConvertIntegerToString(byte* dest, ref int destIndex, int destLength, long value, BurstString.FormatOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_ConvertIntegerToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Int64_FormatOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003598 File Offset: 0x00001798
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1175069, RefRangeEnd = 1175073, XrefRangeStart = 1175049, XrefRangeEnd = 1175069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatNumber(byte* dest, ref int destIndex, int destLength, ref BurstString.NumberBuffer number, int nMaxDigits, BurstString.FormatOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_FormatNumber_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_FormatOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003644 File Offset: 0x00001844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175073, XrefRangeEnd = 1175074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatDecimalOrHexadecimal(byte* dest, ref int destIndex, int destLength, ref BurstString.NumberBuffer number, int zeroPadding, bool outputPositiveSign)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zeroPadding;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outputPositiveSign;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_FormatDecimalOrHexadecimal_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000036F0 File Offset: 0x000018F0
		[CallerCount(0)]
		public unsafe static byte ValueToIntegerChar(int value, bool uppercase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uppercase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_ValueToIntegerChar_Private_Static_Byte_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003758 File Offset: 0x00001958
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1175077, RefRangeEnd = 1175082, XrefRangeStart = 1175074, XrefRangeEnd = 1175077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AlignRight(byte* dest, ref int destIndex, int destLength, int align, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref align;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_AlignRight_Private_Static_Boolean_ptr_Byte_byref_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003800 File Offset: 0x00001A00
		[CallerCount(0)]
		public unsafe static bool AlignLeft(byte* dest, ref int destIndex, int destLength, int align, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref align;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_AlignLeft_Private_Static_Boolean_ptr_Byte_byref_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000038A8 File Offset: 0x00001AA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175086, RefRangeEnd = 1175087, XrefRangeStart = 1175082, XrefRangeEnd = 1175086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLengthForFormatGeneral(ref BurstString.NumberBuffer number, int nMaxDigits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &number;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_GetLengthForFormatGeneral_Private_Static_Int32_byref_NumberBuffer_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003910 File Offset: 0x00001B10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175093, RefRangeEnd = 1175094, XrefRangeStart = 1175087, XrefRangeEnd = 1175093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatGeneral(byte* dest, ref int destIndex, int destLength, ref BurstString.NumberBuffer number, int nMaxDigits, byte expChar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_FormatGeneral_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000039BC File Offset: 0x00001BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175094, XrefRangeEnd = 1175099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RoundNumber(ref BurstString.NumberBuffer number, int pos, bool isCorrectlyRounded)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &number;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCorrectlyRounded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_RoundNumber_Private_Static_Void_byref_NumberBuffer_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003A28 File Offset: 0x00001C28
		[CallerCount(0)]
		public unsafe static bool ShouldRoundUp(byte* dig, int i, bool isCorrectlyRounded)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dig);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCorrectlyRounded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_ShouldRoundUp_Private_Static_Boolean_ptr_Byte_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003AA8 File Offset: 0x00001CA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1175103, RefRangeEnd = 1175106, XrefRangeStart = 1175099, XrefRangeEnd = 1175103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint LogBase2(uint val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_LogBase2_Private_Static_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003AFC File Offset: 0x00001CFC
		[CallerCount(0)]
		public unsafe static int BigInt_Compare([In] ref BurstString.tBigInt lhs, [In] ref BurstString.tBigInt rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Compare_Private_Static_Int32_byref_tBigInt_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003B64 File Offset: 0x00001D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175106, XrefRangeEnd = 1175112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BigInt_Add(out BurstString.tBigInt pResult, [In] ref BurstString.tBigInt lhs, [In] ref BurstString.tBigInt rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Add_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003BD4 File Offset: 0x00001DD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1175113, RefRangeEnd = 1175115, XrefRangeStart = 1175112, XrefRangeEnd = 1175113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BigInt_Add_internal(out BurstString.tBigInt pResult, [In] ref BurstString.tBigInt pLarge, [In] ref BurstString.tBigInt pSmall)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pLarge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pSmall;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Add_internal_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003C44 File Offset: 0x00001E44
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1175121, RefRangeEnd = 1175124, XrefRangeStart = 1175115, XrefRangeEnd = 1175121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BigInt_Multiply(out BurstString.tBigInt pResult, [In] ref BurstString.tBigInt lhs, [In] ref BurstString.tBigInt rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Multiply_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003CB4 File Offset: 0x00001EB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1175126, RefRangeEnd = 1175129, XrefRangeStart = 1175124, XrefRangeEnd = 1175126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BigInt_Multiply_internal(out BurstString.tBigInt pResult, [In] ref BurstString.tBigInt pLarge, [In] ref BurstString.tBigInt pSmall)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pLarge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pSmall;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Multiply_internal_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003D24 File Offset: 0x00001F24
		[CallerCount(0)]
		public unsafe static void BigInt_Multiply(out BurstString.tBigInt pResult, [In] ref BurstString.tBigInt lhs, uint rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Multiply_Private_Static_Void_byref_tBigInt_byref_tBigInt_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003D94 File Offset: 0x00001F94
		[CallerCount(0)]
		public unsafe static void BigInt_Multiply2(out BurstString.tBigInt pResult, [In] ref BurstString.tBigInt input)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &input;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Multiply2_Private_Static_Void_byref_tBigInt_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003DF0 File Offset: 0x00001FF0
		[CallerCount(0)]
		public unsafe static void BigInt_Multiply2(ref BurstString.tBigInt pResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Multiply2_Private_Static_Void_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003E38 File Offset: 0x00002038
		[CallerCount(0)]
		public unsafe static void BigInt_Multiply10(ref BurstString.tBigInt pResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Multiply10_Private_Static_Void_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003E80 File Offset: 0x00002080
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1175129, RefRangeEnd = 1175132, XrefRangeStart = 1175129, XrefRangeEnd = 1175129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BurstString.tBigInt g_PowerOf10_Big(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_g_PowerOf10_Big_Private_Static_tBigInt_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003ED4 File Offset: 0x000020D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175132, XrefRangeEnd = 1175141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BigInt_Pow10(out BurstString.tBigInt pResult, uint exponent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exponent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Pow10_Private_Static_Void_byref_tBigInt_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003F30 File Offset: 0x00002130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175151, RefRangeEnd = 1175152, XrefRangeStart = 1175141, XrefRangeEnd = 1175151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BigInt_MultiplyPow10(out BurstString.tBigInt pResult, [In] ref BurstString.tBigInt input, uint exponent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &input;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exponent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_MultiplyPow10_Private_Static_Void_byref_tBigInt_byref_tBigInt_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003FA0 File Offset: 0x000021A0
		[CallerCount(0)]
		public unsafe static void BigInt_Pow2(out BurstString.tBigInt pResult, uint exponent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exponent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_Pow2_Private_Static_Void_byref_tBigInt_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003FFC File Offset: 0x000021FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1175157, RefRangeEnd = 1175159, XrefRangeStart = 1175152, XrefRangeEnd = 1175157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint BigInt_DivideWithRemainder_MaxQuotient9(ref BurstString.tBigInt pDividend, [In] ref BurstString.tBigInt divisor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pDividend;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &divisor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_DivideWithRemainder_MaxQuotient9_Private_Static_UInt32_byref_tBigInt_byref_tBigInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004064 File Offset: 0x00002264
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1175159, RefRangeEnd = 1175166, XrefRangeStart = 1175159, XrefRangeEnd = 1175159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BigInt_ShiftLeft(ref BurstString.tBigInt pResult, uint shift)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_BigInt_ShiftLeft_Private_Static_Void_byref_tBigInt_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000040C0 File Offset: 0x000022C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1175274, RefRangeEnd = 1175276, XrefRangeStart = 1175166, XrefRangeEnd = 1175274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint Dragon4(ulong mantissa, int exponent, uint mantissaHighBitIdx, bool hasUnequalMargins, BurstString.CutoffMode cutoffMode, uint cutoffNumber, byte* pOutBuffer, uint bufferSize, out int pOutExponent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mantissa;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exponent;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mantissaHighBitIdx;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasUnequalMargins;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cutoffMode;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cutoffNumber;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pOutBuffer);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pOutExponent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_Dragon4_Private_Static_UInt32_UInt64_Int32_UInt32_Boolean_CutoffMode_UInt32_ptr_Byte_UInt32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000041B4 File Offset: 0x000023B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1175289, RefRangeEnd = 1175291, XrefRangeStart = 1175276, XrefRangeEnd = 1175289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatInfinityNaN(byte* dest, ref int destIndex, int destLength, ulong mantissa, bool isNegative, BurstString.FormatOptions formatOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mantissa;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNegative;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_FormatInfinityNaN_Private_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_Boolean_FormatOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004260 File Offset: 0x00002460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175313, RefRangeEnd = 1175314, XrefRangeStart = 1175291, XrefRangeEnd = 1175313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConvertFloatToString(byte* dest, ref int destIndex, int destLength, float value, BurstString.FormatOptions formatOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_ConvertFloatToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Single_FormatOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000042F8 File Offset: 0x000024F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175336, RefRangeEnd = 1175337, XrefRangeStart = 1175314, XrefRangeEnd = 1175336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConvertDoubleToString(byte* dest, ref int destIndex, int destLength, double value, BurstString.FormatOptions formatOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NativeMethodInfoPtr_ConvertDoubleToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Double_FormatOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004390 File Offset: 0x00002590
		// Note: this type is marked as 'beforefieldinit'.
		static BurstString()
		{
			Il2CppClassPointerStore<BurstString>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Burst.dll", "Unity.Burst", "BurstString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString>.NativeClassPtr);
			BurstString.NativeFieldInfoPtr_SplitByColon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "SplitByColon");
			BurstString.NativeFieldInfoPtr_logTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "logTable");
			BurstString.NativeFieldInfoPtr_g_PowerOf10_U32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "g_PowerOf10_U32");
			BurstString.NativeFieldInfoPtr_InfinityString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "InfinityString");
			BurstString.NativeFieldInfoPtr_NanString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "NanString");
			BurstString.NativeMethodInfoPtr_CopyFixedString_Public_Static_Void_ptr_Byte_Int32_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663315);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_ptr_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663316);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663317);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663318);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663319);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663320);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663321);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663322);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663323);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663324);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663325);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663326);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663327);
			BurstString.NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663328);
			BurstString.NativeMethodInfoPtr_ConvertUnsignedIntegerToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_FormatOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663329);
			BurstString.NativeMethodInfoPtr_GetLengthIntegerToString_Private_Static_Int32_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663330);
			BurstString.NativeMethodInfoPtr_ConvertIntegerToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Int64_FormatOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663331);
			BurstString.NativeMethodInfoPtr_FormatNumber_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_FormatOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663332);
			BurstString.NativeMethodInfoPtr_FormatDecimalOrHexadecimal_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663333);
			BurstString.NativeMethodInfoPtr_ValueToIntegerChar_Private_Static_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663334);
			BurstString.NativeMethodInfoPtr_AlignRight_Private_Static_Boolean_ptr_Byte_byref_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663335);
			BurstString.NativeMethodInfoPtr_AlignLeft_Private_Static_Boolean_ptr_Byte_byref_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663336);
			BurstString.NativeMethodInfoPtr_GetLengthForFormatGeneral_Private_Static_Int32_byref_NumberBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663337);
			BurstString.NativeMethodInfoPtr_FormatGeneral_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663338);
			BurstString.NativeMethodInfoPtr_RoundNumber_Private_Static_Void_byref_NumberBuffer_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663339);
			BurstString.NativeMethodInfoPtr_ShouldRoundUp_Private_Static_Boolean_ptr_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663340);
			BurstString.NativeMethodInfoPtr_LogBase2_Private_Static_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663341);
			BurstString.NativeMethodInfoPtr_BigInt_Compare_Private_Static_Int32_byref_tBigInt_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663342);
			BurstString.NativeMethodInfoPtr_BigInt_Add_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663343);
			BurstString.NativeMethodInfoPtr_BigInt_Add_internal_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663344);
			BurstString.NativeMethodInfoPtr_BigInt_Multiply_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663345);
			BurstString.NativeMethodInfoPtr_BigInt_Multiply_internal_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663346);
			BurstString.NativeMethodInfoPtr_BigInt_Multiply_Private_Static_Void_byref_tBigInt_byref_tBigInt_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663347);
			BurstString.NativeMethodInfoPtr_BigInt_Multiply2_Private_Static_Void_byref_tBigInt_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663348);
			BurstString.NativeMethodInfoPtr_BigInt_Multiply2_Private_Static_Void_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663349);
			BurstString.NativeMethodInfoPtr_BigInt_Multiply10_Private_Static_Void_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663350);
			BurstString.NativeMethodInfoPtr_g_PowerOf10_Big_Private_Static_tBigInt_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663351);
			BurstString.NativeMethodInfoPtr_BigInt_Pow10_Private_Static_Void_byref_tBigInt_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663352);
			BurstString.NativeMethodInfoPtr_BigInt_MultiplyPow10_Private_Static_Void_byref_tBigInt_byref_tBigInt_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663353);
			BurstString.NativeMethodInfoPtr_BigInt_Pow2_Private_Static_Void_byref_tBigInt_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663354);
			BurstString.NativeMethodInfoPtr_BigInt_DivideWithRemainder_MaxQuotient9_Private_Static_UInt32_byref_tBigInt_byref_tBigInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663355);
			BurstString.NativeMethodInfoPtr_BigInt_ShiftLeft_Private_Static_Void_byref_tBigInt_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663356);
			BurstString.NativeMethodInfoPtr_Dragon4_Private_Static_UInt32_UInt64_Int32_UInt32_Boolean_CutoffMode_UInt32_ptr_Byte_UInt32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663357);
			BurstString.NativeMethodInfoPtr_FormatInfinityNaN_Private_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_Boolean_FormatOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663358);
			BurstString.NativeMethodInfoPtr_ConvertFloatToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Single_FormatOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663359);
			BurstString.NativeMethodInfoPtr_ConvertDoubleToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Double_FormatOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString>.NativeClassPtr, 100663360);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000229C File Offset: 0x0000049C
		public BurstString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000047BC File Offset: 0x000029BC
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000047E7 File Offset: 0x000029E7
		public unsafe static Il2CppStructArray<char> SplitByColon
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BurstString.NativeFieldInfoPtr_SplitByColon, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstString.NativeFieldInfoPtr_SplitByColon, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000047FC File Offset: 0x000029FC
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00004827 File Offset: 0x00002A27
		public unsafe static Il2CppStructArray<byte> logTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BurstString.NativeFieldInfoPtr_logTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstString.NativeFieldInfoPtr_logTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000483C File Offset: 0x00002A3C
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00004867 File Offset: 0x00002A67
		public unsafe static Il2CppStructArray<uint> g_PowerOf10_U32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BurstString.NativeFieldInfoPtr_g_PowerOf10_U32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstString.NativeFieldInfoPtr_g_PowerOf10_U32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600006D RID: 109 RVA: 0x0000487C File Offset: 0x00002A7C
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000048A7 File Offset: 0x00002AA7
		public unsafe static Il2CppStructArray<byte> InfinityString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BurstString.NativeFieldInfoPtr_InfinityString, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstString.NativeFieldInfoPtr_InfinityString, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000048BC File Offset: 0x00002ABC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000048E7 File Offset: 0x00002AE7
		public unsafe static Il2CppStructArray<byte> NanString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BurstString.NativeFieldInfoPtr_NanString, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstString.NativeFieldInfoPtr_NanString, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_SplitByColon;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_logTable;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_g_PowerOf10_U32;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_InfinityString;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr_NanString;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_CopyFixedString_Public_Static_Void_ptr_Byte_Int32_ptr_Byte_Int32_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_ptr_Byte_Int32_Int32_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Single_Int32_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Double_Int32_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Boolean_Int32_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Char_Int32_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Byte_Int32_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt16_Int32_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt32_Int32_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_Int32_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_SByte_Int32_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int16_Int32_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Void_ptr_Byte_byref_Int32_Int32_Int64_Int32_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_ConvertUnsignedIntegerToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_FormatOptions_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_GetLengthIntegerToString_Private_Static_Int32_Int64_Int32_Int32_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_ConvertIntegerToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Int64_FormatOptions_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_FormatNumber_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_FormatOptions_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_FormatDecimalOrHexadecimal_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_Boolean_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_ValueToIntegerChar_Private_Static_Byte_Int32_Boolean_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_AlignRight_Private_Static_Boolean_ptr_Byte_byref_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_AlignLeft_Private_Static_Boolean_ptr_Byte_byref_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_GetLengthForFormatGeneral_Private_Static_Int32_byref_NumberBuffer_Int32_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_FormatGeneral_Private_Static_Void_ptr_Byte_byref_Int32_Int32_byref_NumberBuffer_Int32_Byte_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_RoundNumber_Private_Static_Void_byref_NumberBuffer_Int32_Boolean_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_ShouldRoundUp_Private_Static_Boolean_ptr_Byte_Int32_Boolean_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_LogBase2_Private_Static_UInt32_UInt32_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Compare_Private_Static_Int32_byref_tBigInt_byref_tBigInt_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Add_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Add_internal_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Multiply_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Multiply_internal_Private_Static_Void_byref_tBigInt_byref_tBigInt_byref_tBigInt_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Multiply_Private_Static_Void_byref_tBigInt_byref_tBigInt_UInt32_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Multiply2_Private_Static_Void_byref_tBigInt_byref_tBigInt_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Multiply2_Private_Static_Void_byref_tBigInt_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Multiply10_Private_Static_Void_byref_tBigInt_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_g_PowerOf10_Big_Private_Static_tBigInt_Int32_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Pow10_Private_Static_Void_byref_tBigInt_UInt32_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_MultiplyPow10_Private_Static_Void_byref_tBigInt_byref_tBigInt_UInt32_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_Pow2_Private_Static_Void_byref_tBigInt_UInt32_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_DivideWithRemainder_MaxQuotient9_Private_Static_UInt32_byref_tBigInt_byref_tBigInt_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_BigInt_ShiftLeft_Private_Static_Void_byref_tBigInt_UInt32_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_Dragon4_Private_Static_UInt32_UInt64_Int32_UInt32_Boolean_CutoffMode_UInt32_ptr_Byte_UInt32_byref_Int32_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_FormatInfinityNaN_Private_Static_Void_ptr_Byte_byref_Int32_Int32_UInt64_Boolean_FormatOptions_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFloatToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Single_FormatOptions_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_ConvertDoubleToString_Private_Static_Void_ptr_Byte_byref_Int32_Int32_Double_FormatOptions_0;

		// Token: 0x0200000B RID: 11
		public class PreserveAttribute : Attribute
		{
			// Token: 0x06000071 RID: 113 RVA: 0x000048FC File Offset: 0x00002AFC
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PreserveAttribute()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BurstString.PreserveAttribute>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.PreserveAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000072 RID: 114 RVA: 0x00004947 File Offset: 0x00002B47
			// Note: this type is marked as 'beforefieldinit'.
			static PreserveAttribute()
			{
				Il2CppClassPointerStore<BurstString.PreserveAttribute>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "PreserveAttribute");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString.PreserveAttribute>.NativeClassPtr);
				BurstString.PreserveAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.PreserveAttribute>.NativeClassPtr, 100663362);
			}

			// Token: 0x06000073 RID: 115 RVA: 0x000020D4 File Offset: 0x000002D4
			public PreserveAttribute(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000C RID: 12
		public enum NumberBufferKind
		{
			// Token: 0x04000051 RID: 81
			Integer,
			// Token: 0x04000052 RID: 82
			Float
		}

		// Token: 0x0200000D RID: 13
		[StructLayout(2)]
		public struct NumberBuffer
		{
			// Token: 0x06000074 RID: 116 RVA: 0x0000497C File Offset: 0x00002B7C
			[CallerCount(0)]
			public unsafe NumberBuffer(BurstString.NumberBufferKind kind, byte* buffer, int digitsCount, int scale, bool isNegative)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref kind;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digitsCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNegative;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NumberBuffer.NativeMethodInfoPtr__ctor_Public_Void_NumberBufferKind_ptr_Byte_Int32_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000075 RID: 117 RVA: 0x00004A14 File Offset: 0x00002C14
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe byte* GetDigitsPointer()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.NumberBuffer.NativeMethodInfoPtr_GetDigitsPointer_Public_ptr_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr3) : null;
			}

			// Token: 0x06000076 RID: 118 RVA: 0x00004A5C File Offset: 0x00002C5C
			// Note: this type is marked as 'beforefieldinit'.
			static NumberBuffer()
			{
				Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "NumberBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr);
				BurstString.NumberBuffer.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, "_buffer");
				BurstString.NumberBuffer.NativeFieldInfoPtr_Kind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, "Kind");
				BurstString.NumberBuffer.NativeFieldInfoPtr_DigitsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, "DigitsCount");
				BurstString.NumberBuffer.NativeFieldInfoPtr_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, "Scale");
				BurstString.NumberBuffer.NativeFieldInfoPtr_IsNegative = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, "IsNegative");
				BurstString.NumberBuffer.NativeMethodInfoPtr__ctor_Public_Void_NumberBufferKind_ptr_Byte_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, 100663363);
				BurstString.NumberBuffer.NativeMethodInfoPtr_GetDigitsPointer_Public_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, 100663364);
			}

			// Token: 0x06000077 RID: 119 RVA: 0x00004B13 File Offset: 0x00002D13
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BurstString.NumberBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeFieldInfoPtr__buffer;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeFieldInfoPtr_Kind;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeFieldInfoPtr_DigitsCount;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeFieldInfoPtr_Scale;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeFieldInfoPtr_IsNegative;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NumberBufferKind_ptr_Byte_Int32_Int32_Boolean_0;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeMethodInfoPtr_GetDigitsPointer_Public_ptr_Byte_0;

			// Token: 0x0400005A RID: 90
			[FieldOffset(0)]
			public readonly IntPtr _buffer;

			// Token: 0x0400005B RID: 91
			[FieldOffset(8)]
			public BurstString.NumberBufferKind Kind;

			// Token: 0x0400005C RID: 92
			[FieldOffset(12)]
			public int DigitsCount;

			// Token: 0x0400005D RID: 93
			[FieldOffset(16)]
			public int Scale;

			// Token: 0x0400005E RID: 94
			[FieldOffset(20)]
			[MarshalAs(4)]
			public readonly bool IsNegative;
		}

		// Token: 0x0200000E RID: 14
		public enum NumberFormatKind : byte
		{
			// Token: 0x04000060 RID: 96
			General,
			// Token: 0x04000061 RID: 97
			Decimal,
			// Token: 0x04000062 RID: 98
			DecimalForceSigned,
			// Token: 0x04000063 RID: 99
			Hexadecimal
		}

		// Token: 0x0200000F RID: 15
		[StructLayout(2)]
		public struct FormatOptions
		{
			// Token: 0x06000078 RID: 120 RVA: 0x00004B28 File Offset: 0x00002D28
			[CallerCount(0)]
			public unsafe FormatOptions(BurstString.NumberFormatKind kind, sbyte alignAndSize, byte specifier, bool lowercase)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref kind;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignAndSize;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref specifier;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowercase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.FormatOptions.NativeMethodInfoPtr__ctor_Public_Void_NumberFormatKind_SByte_Byte_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000079 RID: 121 RVA: 0x00004BA8 File Offset: 0x00002DA8
			public unsafe bool Uppercase
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.FormatOptions.NativeMethodInfoPtr_get_Uppercase_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600007A RID: 122 RVA: 0x00004BEC File Offset: 0x00002DEC
			[CallerCount(0)]
			public unsafe int GetBase()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.FormatOptions.NativeMethodInfoPtr_GetBase_Public_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600007B RID: 123 RVA: 0x00004C30 File Offset: 0x00002E30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174883, XrefRangeEnd = 1174929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.FormatOptions.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00004C6C File Offset: 0x00002E6C
			// Note: this type is marked as 'beforefieldinit'.
			static FormatOptions()
			{
				Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "FormatOptions");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr);
				BurstString.FormatOptions.NativeFieldInfoPtr_Kind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, "Kind");
				BurstString.FormatOptions.NativeFieldInfoPtr_AlignAndSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, "AlignAndSize");
				BurstString.FormatOptions.NativeFieldInfoPtr_Specifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, "Specifier");
				BurstString.FormatOptions.NativeFieldInfoPtr_Lowercase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, "Lowercase");
				BurstString.FormatOptions.NativeMethodInfoPtr__ctor_Public_Void_NumberFormatKind_SByte_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, 100663365);
				BurstString.FormatOptions.NativeMethodInfoPtr_get_Uppercase_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, 100663366);
				BurstString.FormatOptions.NativeMethodInfoPtr_GetBase_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, 100663367);
				BurstString.FormatOptions.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, 100663368);
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00004D37 File Offset: 0x00002F37
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BurstString.FormatOptions>.NativeClassPtr, ref this));
			}

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeFieldInfoPtr_Kind;

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeFieldInfoPtr_AlignAndSize;

			// Token: 0x04000066 RID: 102
			private static readonly IntPtr NativeFieldInfoPtr_Specifier;

			// Token: 0x04000067 RID: 103
			private static readonly IntPtr NativeFieldInfoPtr_Lowercase;

			// Token: 0x04000068 RID: 104
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NumberFormatKind_SByte_Byte_Boolean_0;

			// Token: 0x04000069 RID: 105
			private static readonly IntPtr NativeMethodInfoPtr_get_Uppercase_Public_get_Boolean_0;

			// Token: 0x0400006A RID: 106
			private static readonly IntPtr NativeMethodInfoPtr_GetBase_Public_Int32_0;

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x0400006C RID: 108
			[FieldOffset(0)]
			public BurstString.NumberFormatKind Kind;

			// Token: 0x0400006D RID: 109
			[FieldOffset(1)]
			public sbyte AlignAndSize;

			// Token: 0x0400006E RID: 110
			[FieldOffset(2)]
			public byte Specifier;

			// Token: 0x0400006F RID: 111
			[FieldOffset(3)]
			[MarshalAs(4)]
			public bool Lowercase;
		}

		// Token: 0x02000010 RID: 16
		[StructLayout(2)]
		public struct tBigInt
		{
			// Token: 0x0600007E RID: 126 RVA: 0x00004D4C File Offset: 0x00002F4C
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetLength()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tBigInt.NativeMethodInfoPtr_GetLength_Public_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600007F RID: 127 RVA: 0x00004D90 File Offset: 0x00002F90
			[CallerCount(0)]
			public unsafe uint GetBlock(int idx)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref idx;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tBigInt.NativeMethodInfoPtr_GetBlock_Public_UInt32_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00004DE4 File Offset: 0x00002FE4
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 934306, RefRangeEnd = 934311, XrefRangeStart = 934306, XrefRangeEnd = 934311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsZero()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tBigInt.NativeMethodInfoPtr_IsZero_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00004E28 File Offset: 0x00003028
			[CallerCount(0)]
			public unsafe void SetU64(ulong val)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref val;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tBigInt.NativeMethodInfoPtr_SetU64_Public_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000082 RID: 130 RVA: 0x00004E70 File Offset: 0x00003070
			[CallerCount(0)]
			public unsafe void SetU32(uint val)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref val;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tBigInt.NativeMethodInfoPtr_SetU32_Public_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000083 RID: 131 RVA: 0x00004EB8 File Offset: 0x000030B8
			// Note: this type is marked as 'beforefieldinit'.
			static tBigInt()
			{
				Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "tBigInt");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr);
				BurstString.tBigInt.NativeFieldInfoPtr_m_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, "m_length");
				BurstString.tBigInt.NativeFieldInfoPtr_m_blocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, "m_blocks");
				BurstString.tBigInt.NativeMethodInfoPtr_GetLength_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, 100663369);
				BurstString.tBigInt.NativeMethodInfoPtr_GetBlock_Public_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, 100663370);
				BurstString.tBigInt.NativeMethodInfoPtr_IsZero_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, 100663371);
				BurstString.tBigInt.NativeMethodInfoPtr_SetU64_Public_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, 100663372);
				BurstString.tBigInt.NativeMethodInfoPtr_SetU32_Public_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, 100663373);
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00004F6F File Offset: 0x0000316F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, ref this));
			}

			// Token: 0x04000070 RID: 112
			private static readonly IntPtr NativeFieldInfoPtr_m_length;

			// Token: 0x04000071 RID: 113
			private static readonly IntPtr NativeFieldInfoPtr_m_blocks;

			// Token: 0x04000072 RID: 114
			private static readonly IntPtr NativeMethodInfoPtr_GetLength_Public_Int32_0;

			// Token: 0x04000073 RID: 115
			private static readonly IntPtr NativeMethodInfoPtr_GetBlock_Public_UInt32_Int32_0;

			// Token: 0x04000074 RID: 116
			private static readonly IntPtr NativeMethodInfoPtr_IsZero_Public_Boolean_0;

			// Token: 0x04000075 RID: 117
			private static readonly IntPtr NativeMethodInfoPtr_SetU64_Public_Void_UInt64_0;

			// Token: 0x04000076 RID: 118
			private static readonly IntPtr NativeMethodInfoPtr_SetU32_Public_Void_UInt32_0;

			// Token: 0x04000077 RID: 119
			[FieldOffset(0)]
			public int m_length;

			// Token: 0x04000078 RID: 120
			[FieldOffset(4)]
			public BurstString.tBigInt._m_blocks_e__FixedBuffer m_blocks;

			// Token: 0x02000011 RID: 17
			[ObfuscatedName("Unity.Burst.BurstString/tBigInt/<m_blocks>e__FixedBuffer")]
			[StructLayout(2)]
			public struct _m_blocks_e__FixedBuffer
			{
				// Token: 0x06000085 RID: 133 RVA: 0x00004F81 File Offset: 0x00003181
				// Note: this type is marked as 'beforefieldinit'.
				static _m_blocks_e__FixedBuffer()
				{
					Il2CppClassPointerStore<BurstString.tBigInt._m_blocks_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstString.tBigInt>.NativeClassPtr, "<m_blocks>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString.tBigInt._m_blocks_e__FixedBuffer>.NativeClassPtr);
					BurstString.tBigInt._m_blocks_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.tBigInt._m_blocks_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000086 RID: 134 RVA: 0x00004FB5 File Offset: 0x000031B5
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BurstString.tBigInt._m_blocks_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000079 RID: 121
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x0400007A RID: 122
				[FieldOffset(0)]
				public uint FixedElementField;
			}
		}

		// Token: 0x02000012 RID: 18
		public enum CutoffMode
		{
			// Token: 0x0400007C RID: 124
			Unique,
			// Token: 0x0400007D RID: 125
			TotalLength,
			// Token: 0x0400007E RID: 126
			FractionLength
		}

		// Token: 0x02000013 RID: 19
		[StructLayout(2)]
		public struct tFloatUnion32
		{
			// Token: 0x06000087 RID: 135 RVA: 0x00004FC8 File Offset: 0x000031C8
			[CallerCount(0)]
			public unsafe bool IsNegative()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tFloatUnion32.NativeMethodInfoPtr_IsNegative_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000088 RID: 136 RVA: 0x0000500C File Offset: 0x0000320C
			[CallerCount(0)]
			public unsafe uint GetExponent()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tFloatUnion32.NativeMethodInfoPtr_GetExponent_Public_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00005050 File Offset: 0x00003250
			[CallerCount(0)]
			public unsafe uint GetMantissa()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tFloatUnion32.NativeMethodInfoPtr_GetMantissa_Public_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600008A RID: 138 RVA: 0x00005094 File Offset: 0x00003294
			// Note: this type is marked as 'beforefieldinit'.
			static tFloatUnion32()
			{
				Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "tFloatUnion32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr);
				BurstString.tFloatUnion32.NativeFieldInfoPtr_m_floatingPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr, "m_floatingPoint");
				BurstString.tFloatUnion32.NativeFieldInfoPtr_m_integer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr, "m_integer");
				BurstString.tFloatUnion32.NativeMethodInfoPtr_IsNegative_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr, 100663374);
				BurstString.tFloatUnion32.NativeMethodInfoPtr_GetExponent_Public_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr, 100663375);
				BurstString.tFloatUnion32.NativeMethodInfoPtr_GetMantissa_Public_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr, 100663376);
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00005123 File Offset: 0x00003323
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BurstString.tFloatUnion32>.NativeClassPtr, ref this));
			}

			// Token: 0x0400007F RID: 127
			private static readonly IntPtr NativeFieldInfoPtr_m_floatingPoint;

			// Token: 0x04000080 RID: 128
			private static readonly IntPtr NativeFieldInfoPtr_m_integer;

			// Token: 0x04000081 RID: 129
			private static readonly IntPtr NativeMethodInfoPtr_IsNegative_Public_Boolean_0;

			// Token: 0x04000082 RID: 130
			private static readonly IntPtr NativeMethodInfoPtr_GetExponent_Public_UInt32_0;

			// Token: 0x04000083 RID: 131
			private static readonly IntPtr NativeMethodInfoPtr_GetMantissa_Public_UInt32_0;

			// Token: 0x04000084 RID: 132
			[FieldOffset(0)]
			public float m_floatingPoint;

			// Token: 0x04000085 RID: 133
			[FieldOffset(0)]
			public uint m_integer;
		}

		// Token: 0x02000014 RID: 20
		[StructLayout(2)]
		public struct tFloatUnion64
		{
			// Token: 0x0600008C RID: 140 RVA: 0x00005138 File Offset: 0x00003338
			[CallerCount(0)]
			public unsafe bool IsNegative()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tFloatUnion64.NativeMethodInfoPtr_IsNegative_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600008D RID: 141 RVA: 0x0000517C File Offset: 0x0000337C
			[CallerCount(0)]
			public unsafe uint GetExponent()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tFloatUnion64.NativeMethodInfoPtr_GetExponent_Public_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600008E RID: 142 RVA: 0x000051C0 File Offset: 0x000033C0
			[CallerCount(0)]
			public unsafe ulong GetMantissa()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstString.tFloatUnion64.NativeMethodInfoPtr_GetMantissa_Public_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600008F RID: 143 RVA: 0x00005204 File Offset: 0x00003404
			// Note: this type is marked as 'beforefieldinit'.
			static tFloatUnion64()
			{
				Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstString>.NativeClassPtr, "tFloatUnion64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr);
				BurstString.tFloatUnion64.NativeFieldInfoPtr_m_floatingPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr, "m_floatingPoint");
				BurstString.tFloatUnion64.NativeFieldInfoPtr_m_integer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr, "m_integer");
				BurstString.tFloatUnion64.NativeMethodInfoPtr_IsNegative_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr, 100663377);
				BurstString.tFloatUnion64.NativeMethodInfoPtr_GetExponent_Public_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr, 100663378);
				BurstString.tFloatUnion64.NativeMethodInfoPtr_GetMantissa_Public_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr, 100663379);
			}

			// Token: 0x06000090 RID: 144 RVA: 0x00005293 File Offset: 0x00003493
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BurstString.tFloatUnion64>.NativeClassPtr, ref this));
			}

			// Token: 0x04000086 RID: 134
			private static readonly IntPtr NativeFieldInfoPtr_m_floatingPoint;

			// Token: 0x04000087 RID: 135
			private static readonly IntPtr NativeFieldInfoPtr_m_integer;

			// Token: 0x04000088 RID: 136
			private static readonly IntPtr NativeMethodInfoPtr_IsNegative_Public_Boolean_0;

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeMethodInfoPtr_GetExponent_Public_UInt32_0;

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeMethodInfoPtr_GetMantissa_Public_UInt64_0;

			// Token: 0x0400008B RID: 139
			[FieldOffset(0)]
			public double m_floatingPoint;

			// Token: 0x0400008C RID: 140
			[FieldOffset(0)]
			public ulong m_integer;
		}
	}
}
