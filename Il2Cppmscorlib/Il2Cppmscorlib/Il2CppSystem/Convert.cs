using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000D1 RID: 209
	public static class Convert : Object
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x0003863C File Offset: 0x0003683C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1220818, RefRangeEnd = 1220820, XrefRangeStart = 1220797, XrefRangeEnd = 1220818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryDecodeFromUtf16(ReadOnlySpan<char> utf16, Span<byte> bytes, out int consumed, out int written)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(utf16));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bytes));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &consumed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &written;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_TryDecodeFromUtf16_Private_Static_Boolean_ReadOnlySpan_1_Char_Span_1_Byte_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000386E0 File Offset: 0x000368E0
		[CallerCount(0)]
		public unsafe static int Decode(ref char encodedChars, ref sbyte decodingMap)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &encodedChars;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &decodingMap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_Decode_Private_Static_Int32_byref_Char_byref_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00038748 File Offset: 0x00036948
		[CallerCount(0)]
		public unsafe static void WriteThreeLowOrderBytes(ref byte destination, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &destination;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_WriteThreeLowOrderBytes_Private_Static_Void_byref_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x000387A4 File Offset: 0x000369A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1220823, RefRangeEnd = 1220826, XrefRangeStart = 1220820, XrefRangeEnd = 1220823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeCode GetTypeCode(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_GetTypeCode_Public_Static_TypeCode_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x000387FC File Offset: 0x000369FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1220826, XrefRangeEnd = 1220849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ChangeType(Object value, TypeCode typeCode, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeCode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_TypeCode_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00038888 File Offset: 0x00036A88
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1220922, RefRangeEnd = 1220939, XrefRangeStart = 1220849, XrefRangeEnd = 1220922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object DefaultToType(IConvertible value, Type targetType, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_DefaultToType_Internal_Static_Object_IConvertible_Type_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00038918 File Offset: 0x00036B18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1220947, RefRangeEnd = 1220948, XrefRangeStart = 1220939, XrefRangeEnd = 1220947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ChangeType(Object value, Type conversionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversionType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00038990 File Offset: 0x00036B90
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1221011, RefRangeEnd = 1221030, XrefRangeStart = 1220948, XrefRangeEnd = 1221011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ChangeType(Object value, Type conversionType, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversionType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_Type_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00038A20 File Offset: 0x00036C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221030, XrefRangeEnd = 1221037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowCharOverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowCharOverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00038A54 File Offset: 0x00036C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221037, XrefRangeEnd = 1221044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowByteOverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowByteOverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00038A88 File Offset: 0x00036C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221044, XrefRangeEnd = 1221051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowSByteOverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowSByteOverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00038ABC File Offset: 0x00036CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221051, XrefRangeEnd = 1221058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInt16OverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowInt16OverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00038AF0 File Offset: 0x00036CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221058, XrefRangeEnd = 1221065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowUInt16OverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowUInt16OverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00038B24 File Offset: 0x00036D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221065, XrefRangeEnd = 1221072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInt32OverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowInt32OverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00038B58 File Offset: 0x00036D58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221072, XrefRangeEnd = 1221079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowUInt32OverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowUInt32OverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00038B8C File Offset: 0x00036D8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221079, XrefRangeEnd = 1221086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowInt64OverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowInt64OverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00038BC0 File Offset: 0x00036DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221086, XrefRangeEnd = 1221093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowUInt64OverflowException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ThrowUInt64OverflowException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00038BF4 File Offset: 0x00036DF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221094, RefRangeEnd = 1221095, XrefRangeStart = 1221093, XrefRangeEnd = 1221094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00038C4C File Offset: 0x00036E4C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1221096, RefRangeEnd = 1221105, XrefRangeStart = 1221095, XrefRangeEnd = 1221096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00038CBC File Offset: 0x00036EBC
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1221105, RefRangeEnd = 1221120, XrefRangeStart = 1221105, XrefRangeEnd = 1221105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00038D10 File Offset: 0x00036F10
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1221105, RefRangeEnd = 1221120, XrefRangeStart = 1221105, XrefRangeEnd = 1221120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00038D64 File Offset: 0x00036F64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221120, RefRangeEnd = 1221122, XrefRangeStart = 1221120, XrefRangeEnd = 1221120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00038DB8 File Offset: 0x00036FB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221120, RefRangeEnd = 1221122, XrefRangeStart = 1221120, XrefRangeEnd = 1221122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00038E0C File Offset: 0x0003700C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1117946, RefRangeEnd = 1117950, XrefRangeStart = 1117946, XrefRangeEnd = 1117950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00038E60 File Offset: 0x00037060
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1117946, RefRangeEnd = 1117950, XrefRangeStart = 1117946, XrefRangeEnd = 1117950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00038EB4 File Offset: 0x000370B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120448, RefRangeEnd = 1120450, XrefRangeStart = 1120448, XrefRangeEnd = 1120450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00038F08 File Offset: 0x00037108
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120448, RefRangeEnd = 1120450, XrefRangeStart = 1120448, XrefRangeEnd = 1120450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00038F5C File Offset: 0x0003715C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221134, RefRangeEnd = 1221135, XrefRangeStart = 1221122, XrefRangeEnd = 1221134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00038FCC File Offset: 0x000371CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221135, RefRangeEnd = 1221136, XrefRangeStart = 1221135, XrefRangeEnd = 1221135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00039020 File Offset: 0x00037220
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221136, RefRangeEnd = 1221137, XrefRangeStart = 1221136, XrefRangeEnd = 1221136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00039074 File Offset: 0x00037274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221142, RefRangeEnd = 1221143, XrefRangeStart = 1221137, XrefRangeEnd = 1221142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000390C8 File Offset: 0x000372C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221144, RefRangeEnd = 1221147, XrefRangeStart = 1221143, XrefRangeEnd = 1221144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00039138 File Offset: 0x00037338
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221148, RefRangeEnd = 1221149, XrefRangeStart = 1221147, XrefRangeEnd = 1221148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0003918C File Offset: 0x0003738C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x000391E0 File Offset: 0x000373E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221150, RefRangeEnd = 1221151, XrefRangeStart = 1221149, XrefRangeEnd = 1221150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00039234 File Offset: 0x00037434
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00039288 File Offset: 0x00037488
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1221158, RefRangeEnd = 1221167, XrefRangeStart = 1221157, XrefRangeEnd = 1221158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000392DC File Offset: 0x000374DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221168, RefRangeEnd = 1221169, XrefRangeStart = 1221167, XrefRangeEnd = 1221168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00039330 File Offset: 0x00037530
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221170, RefRangeEnd = 1221171, XrefRangeStart = 1221169, XrefRangeEnd = 1221170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00039384 File Offset: 0x00037584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221172, RefRangeEnd = 1221173, XrefRangeStart = 1221171, XrefRangeEnd = 1221172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000393D8 File Offset: 0x000375D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221173, XrefRangeEnd = 1221191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00039430 File Offset: 0x00037630
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221206, RefRangeEnd = 1221207, XrefRangeStart = 1221191, XrefRangeEnd = 1221206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000394A0 File Offset: 0x000376A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221208, RefRangeEnd = 1221211, XrefRangeStart = 1221207, XrefRangeEnd = 1221208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00039510 File Offset: 0x00037710
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1221105, RefRangeEnd = 1221120, XrefRangeStart = 1221105, XrefRangeEnd = 1221120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00039564 File Offset: 0x00037764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221211, XrefRangeEnd = 1221212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000395B8 File Offset: 0x000377B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221212, XrefRangeEnd = 1221213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0003960C File Offset: 0x0003780C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221214, RefRangeEnd = 1221215, XrefRangeStart = 1221213, XrefRangeEnd = 1221214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00039660 File Offset: 0x00037860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221216, RefRangeEnd = 1221217, XrefRangeStart = 1221215, XrefRangeEnd = 1221216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000396B4 File Offset: 0x000378B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221218, RefRangeEnd = 1221219, XrefRangeStart = 1221217, XrefRangeEnd = 1221218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00039708 File Offset: 0x00037908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221220, RefRangeEnd = 1221221, XrefRangeStart = 1221219, XrefRangeEnd = 1221220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0003975C File Offset: 0x0003795C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221222, RefRangeEnd = 1221223, XrefRangeStart = 1221221, XrefRangeEnd = 1221222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000397B0 File Offset: 0x000379B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221224, RefRangeEnd = 1221225, XrefRangeStart = 1221223, XrefRangeEnd = 1221224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00039804 File Offset: 0x00037A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221233, RefRangeEnd = 1221234, XrefRangeStart = 1221225, XrefRangeEnd = 1221233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00039858 File Offset: 0x00037A58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221239, RefRangeEnd = 1221240, XrefRangeStart = 1221234, XrefRangeEnd = 1221239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x000398AC File Offset: 0x00037AAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221245, RefRangeEnd = 1221247, XrefRangeStart = 1221240, XrefRangeEnd = 1221245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00039900 File Offset: 0x00037B00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221248, RefRangeEnd = 1221249, XrefRangeStart = 1221247, XrefRangeEnd = 1221248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00039970 File Offset: 0x00037B70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221250, RefRangeEnd = 1221251, XrefRangeStart = 1221249, XrefRangeEnd = 1221250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x000399C8 File Offset: 0x00037BC8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1221252, RefRangeEnd = 1221257, XrefRangeStart = 1221251, XrefRangeEnd = 1221252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00039A38 File Offset: 0x00037C38
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1221105, RefRangeEnd = 1221120, XrefRangeStart = 1221105, XrefRangeEnd = 1221120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00039A8C File Offset: 0x00037C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221257, XrefRangeEnd = 1221258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00039AE0 File Offset: 0x00037CE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221259, RefRangeEnd = 1221260, XrefRangeStart = 1221258, XrefRangeEnd = 1221259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00039B34 File Offset: 0x00037D34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221261, RefRangeEnd = 1221262, XrefRangeStart = 1221260, XrefRangeEnd = 1221261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00039B88 File Offset: 0x00037D88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221263, RefRangeEnd = 1221264, XrefRangeStart = 1221262, XrefRangeEnd = 1221263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00039BDC File Offset: 0x00037DDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221265, RefRangeEnd = 1221268, XrefRangeStart = 1221264, XrefRangeEnd = 1221265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00039C30 File Offset: 0x00037E30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221269, RefRangeEnd = 1221270, XrefRangeStart = 1221268, XrefRangeEnd = 1221269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00039C84 File Offset: 0x00037E84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221271, RefRangeEnd = 1221274, XrefRangeStart = 1221270, XrefRangeEnd = 1221271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00039CD8 File Offset: 0x00037ED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221275, RefRangeEnd = 1221276, XrefRangeStart = 1221274, XrefRangeEnd = 1221275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00039D2C File Offset: 0x00037F2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221284, RefRangeEnd = 1221285, XrefRangeStart = 1221276, XrefRangeEnd = 1221284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00039D80 File Offset: 0x00037F80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221290, RefRangeEnd = 1221291, XrefRangeStart = 1221285, XrefRangeEnd = 1221290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00039DD4 File Offset: 0x00037FD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221296, RefRangeEnd = 1221298, XrefRangeStart = 1221291, XrefRangeEnd = 1221296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00039E28 File Offset: 0x00038028
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221306, RefRangeEnd = 1221308, XrefRangeStart = 1221298, XrefRangeEnd = 1221306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00039E80 File Offset: 0x00038080
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221313, RefRangeEnd = 1221316, XrefRangeStart = 1221308, XrefRangeEnd = 1221313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00039EF0 File Offset: 0x000380F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221317, RefRangeEnd = 1221320, XrefRangeStart = 1221316, XrefRangeEnd = 1221317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00039F60 File Offset: 0x00038160
		[CallerCount(0)]
		public unsafe static short ToInt16(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00039FB4 File Offset: 0x000381B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221320, XrefRangeEnd = 1221321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0003A008 File Offset: 0x00038208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221321, RefRangeEnd = 1221322, XrefRangeStart = 1221321, XrefRangeEnd = 1221321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0003A05C File Offset: 0x0003825C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0003A0B0 File Offset: 0x000382B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221323, RefRangeEnd = 1221324, XrefRangeStart = 1221322, XrefRangeEnd = 1221323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0003A104 File Offset: 0x00038304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221325, RefRangeEnd = 1221326, XrefRangeStart = 1221324, XrefRangeEnd = 1221325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0003A158 File Offset: 0x00038358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221327, RefRangeEnd = 1221328, XrefRangeStart = 1221326, XrefRangeEnd = 1221327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0003A1AC File Offset: 0x000383AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221329, RefRangeEnd = 1221330, XrefRangeStart = 1221328, XrefRangeEnd = 1221329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0003A200 File Offset: 0x00038400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221331, RefRangeEnd = 1221332, XrefRangeStart = 1221330, XrefRangeEnd = 1221331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0003A254 File Offset: 0x00038454
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221340, RefRangeEnd = 1221346, XrefRangeStart = 1221332, XrefRangeEnd = 1221340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0003A2A8 File Offset: 0x000384A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221351, RefRangeEnd = 1221352, XrefRangeStart = 1221346, XrefRangeEnd = 1221351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0003A2FC File Offset: 0x000384FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221357, RefRangeEnd = 1221359, XrefRangeStart = 1221352, XrefRangeEnd = 1221357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0003A350 File Offset: 0x00038550
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1221360, RefRangeEnd = 1221368, XrefRangeStart = 1221359, XrefRangeEnd = 1221360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0003A3C0 File Offset: 0x000385C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221369, RefRangeEnd = 1221372, XrefRangeStart = 1221368, XrefRangeEnd = 1221369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0003A430 File Offset: 0x00038630
		[CallerCount(0)]
		public unsafe static ushort ToUInt16(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0003A484 File Offset: 0x00038684
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0003A4D8 File Offset: 0x000386D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221373, RefRangeEnd = 1221374, XrefRangeStart = 1221372, XrefRangeEnd = 1221373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0003A52C File Offset: 0x0003872C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0003A580 File Offset: 0x00038780
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221375, RefRangeEnd = 1221376, XrefRangeStart = 1221374, XrefRangeEnd = 1221375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0003A5D4 File Offset: 0x000387D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221377, RefRangeEnd = 1221380, XrefRangeStart = 1221376, XrefRangeEnd = 1221377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0003A628 File Offset: 0x00038828
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221381, RefRangeEnd = 1221382, XrefRangeStart = 1221380, XrefRangeEnd = 1221381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0003A67C File Offset: 0x0003887C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221383, RefRangeEnd = 1221384, XrefRangeStart = 1221382, XrefRangeEnd = 1221383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0003A6D0 File Offset: 0x000388D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221385, RefRangeEnd = 1221386, XrefRangeStart = 1221384, XrefRangeEnd = 1221385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0003A724 File Offset: 0x00038924
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221394, RefRangeEnd = 1221396, XrefRangeStart = 1221386, XrefRangeEnd = 1221394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0003A778 File Offset: 0x00038978
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221401, RefRangeEnd = 1221402, XrefRangeStart = 1221396, XrefRangeEnd = 1221401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0003A7CC File Offset: 0x000389CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221407, RefRangeEnd = 1221409, XrefRangeStart = 1221402, XrefRangeEnd = 1221407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0003A820 File Offset: 0x00038A20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221410, RefRangeEnd = 1221411, XrefRangeStart = 1221409, XrefRangeEnd = 1221410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0003A890 File Offset: 0x00038A90
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1221412, RefRangeEnd = 1221419, XrefRangeStart = 1221411, XrefRangeEnd = 1221412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0003A8E8 File Offset: 0x00038AE8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1221420, RefRangeEnd = 1221434, XrefRangeStart = 1221419, XrefRangeEnd = 1221420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0003A958 File Offset: 0x00038B58
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1117928, RefRangeEnd = 1117945, XrefRangeStart = 1117928, XrefRangeEnd = 1117945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0003A9AC File Offset: 0x00038BAC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0003AA00 File Offset: 0x00038C00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0003AA54 File Offset: 0x00038C54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221434, RefRangeEnd = 1221435, XrefRangeStart = 1221434, XrefRangeEnd = 1221434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0003AAA8 File Offset: 0x00038CA8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0003AAFC File Offset: 0x00038CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221436, RefRangeEnd = 1221437, XrefRangeStart = 1221435, XrefRangeEnd = 1221436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0003AB50 File Offset: 0x00038D50
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0003ABA4 File Offset: 0x00038DA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221438, RefRangeEnd = 1221440, XrefRangeStart = 1221437, XrefRangeEnd = 1221438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0003ABF8 File Offset: 0x00038DF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221441, RefRangeEnd = 1221442, XrefRangeStart = 1221440, XrefRangeEnd = 1221441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0003AC4C File Offset: 0x00038E4C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221446, RefRangeEnd = 1221452, XrefRangeStart = 1221442, XrefRangeEnd = 1221446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0003ACA0 File Offset: 0x00038EA0
		[CallerCount(216)]
		[CachedScanResults(RefRangeStart = 1221452, RefRangeEnd = 1221668, XrefRangeStart = 1221452, XrefRangeEnd = 1221452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0003ACF4 File Offset: 0x00038EF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221673, RefRangeEnd = 1221675, XrefRangeStart = 1221668, XrefRangeEnd = 1221673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0003AD48 File Offset: 0x00038F48
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221680, RefRangeEnd = 1221686, XrefRangeStart = 1221675, XrefRangeEnd = 1221680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0003ADA0 File Offset: 0x00038FA0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1221687, RefRangeEnd = 1221695, XrefRangeStart = 1221686, XrefRangeEnd = 1221687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0003AE10 File Offset: 0x00039010
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221696, RefRangeEnd = 1221699, XrefRangeStart = 1221695, XrefRangeEnd = 1221696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0003AE68 File Offset: 0x00039068
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221700, RefRangeEnd = 1221703, XrefRangeStart = 1221699, XrefRangeEnd = 1221700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0003AED8 File Offset: 0x000390D8
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1117928, RefRangeEnd = 1117945, XrefRangeStart = 1117928, XrefRangeEnd = 1117945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0003AF2C File Offset: 0x0003912C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0003AF80 File Offset: 0x00039180
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221704, RefRangeEnd = 1221705, XrefRangeStart = 1221703, XrefRangeEnd = 1221704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0003AFD4 File Offset: 0x000391D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0003B028 File Offset: 0x00039228
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221706, RefRangeEnd = 1221707, XrefRangeStart = 1221705, XrefRangeEnd = 1221706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0003B07C File Offset: 0x0003927C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0003B0D0 File Offset: 0x000392D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221708, RefRangeEnd = 1221709, XrefRangeStart = 1221707, XrefRangeEnd = 1221708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0003B124 File Offset: 0x00039324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221710, RefRangeEnd = 1221711, XrefRangeStart = 1221709, XrefRangeEnd = 1221710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0003B178 File Offset: 0x00039378
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221712, RefRangeEnd = 1221713, XrefRangeStart = 1221711, XrefRangeEnd = 1221712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0003B1CC File Offset: 0x000393CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221717, RefRangeEnd = 1221718, XrefRangeStart = 1221713, XrefRangeEnd = 1221717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0003B220 File Offset: 0x00039420
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221719, RefRangeEnd = 1221720, XrefRangeStart = 1221718, XrefRangeEnd = 1221719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0003B274 File Offset: 0x00039474
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221725, RefRangeEnd = 1221727, XrefRangeStart = 1221720, XrefRangeEnd = 1221725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0003B2C8 File Offset: 0x000394C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221728, RefRangeEnd = 1221729, XrefRangeStart = 1221727, XrefRangeEnd = 1221728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0003B338 File Offset: 0x00039538
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1221730, RefRangeEnd = 1221741, XrefRangeStart = 1221729, XrefRangeEnd = 1221730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0003B3A8 File Offset: 0x000395A8
		[CallerCount(0)]
		public unsafe static long ToInt64(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0003B3FC File Offset: 0x000395FC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0003B450 File Offset: 0x00039650
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221741, RefRangeEnd = 1221742, XrefRangeStart = 1221741, XrefRangeEnd = 1221741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0003B4A4 File Offset: 0x000396A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0003B4F8 File Offset: 0x000396F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221742, RefRangeEnd = 1221743, XrefRangeStart = 1221742, XrefRangeEnd = 1221742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0003B54C File Offset: 0x0003974C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0003B5A0 File Offset: 0x000397A0
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 1221743, RefRangeEnd = 1221781, XrefRangeStart = 1221743, XrefRangeEnd = 1221743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0003B5F4 File Offset: 0x000397F4
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0003B648 File Offset: 0x00039848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221782, RefRangeEnd = 1221783, XrefRangeStart = 1221781, XrefRangeEnd = 1221782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0003B69C File Offset: 0x0003989C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221791, RefRangeEnd = 1221793, XrefRangeStart = 1221783, XrefRangeEnd = 1221791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0003B6F0 File Offset: 0x000398F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221798, RefRangeEnd = 1221801, XrefRangeStart = 1221793, XrefRangeEnd = 1221798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0003B744 File Offset: 0x00039944
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221806, RefRangeEnd = 1221808, XrefRangeStart = 1221801, XrefRangeEnd = 1221806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0003B798 File Offset: 0x00039998
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221813, RefRangeEnd = 1221815, XrefRangeStart = 1221808, XrefRangeEnd = 1221813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0003B7F0 File Offset: 0x000399F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221816, RefRangeEnd = 1221819, XrefRangeStart = 1221815, XrefRangeEnd = 1221816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0003B860 File Offset: 0x00039A60
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1221820, RefRangeEnd = 1221825, XrefRangeStart = 1221819, XrefRangeEnd = 1221820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0003B8D0 File Offset: 0x00039AD0
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1117928, RefRangeEnd = 1117945, XrefRangeStart = 1117928, XrefRangeEnd = 1117945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0003B924 File Offset: 0x00039B24
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0003B978 File Offset: 0x00039B78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221826, RefRangeEnd = 1221827, XrefRangeStart = 1221825, XrefRangeEnd = 1221826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0003B9CC File Offset: 0x00039BCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0003BA20 File Offset: 0x00039C20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221828, RefRangeEnd = 1221829, XrefRangeStart = 1221827, XrefRangeEnd = 1221828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0003BA74 File Offset: 0x00039C74
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0003BAC8 File Offset: 0x00039CC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221830, RefRangeEnd = 1221831, XrefRangeStart = 1221829, XrefRangeEnd = 1221830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0003BB1C File Offset: 0x00039D1C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0003BB70 File Offset: 0x00039D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221832, RefRangeEnd = 1221833, XrefRangeStart = 1221831, XrefRangeEnd = 1221832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0003BBC4 File Offset: 0x00039DC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221841, RefRangeEnd = 1221842, XrefRangeStart = 1221833, XrefRangeEnd = 1221841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0003BC18 File Offset: 0x00039E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221847, RefRangeEnd = 1221848, XrefRangeStart = 1221842, XrefRangeEnd = 1221847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0003BC6C File Offset: 0x00039E6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221853, RefRangeEnd = 1221855, XrefRangeStart = 1221848, XrefRangeEnd = 1221853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0003BCC0 File Offset: 0x00039EC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221856, RefRangeEnd = 1221857, XrefRangeStart = 1221855, XrefRangeEnd = 1221856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0003BD30 File Offset: 0x00039F30
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221858, RefRangeEnd = 1221864, XrefRangeStart = 1221857, XrefRangeEnd = 1221858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0003BDA0 File Offset: 0x00039FA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221864, RefRangeEnd = 1221865, XrefRangeStart = 1221864, XrefRangeEnd = 1221864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0003BDF4 File Offset: 0x00039FF4
		[CallerCount(0)]
		public unsafe static float ToSingle(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0003BE48 File Offset: 0x0003A048
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221865, RefRangeEnd = 1221866, XrefRangeStart = 1221865, XrefRangeEnd = 1221865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0003BE9C File Offset: 0x0003A09C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221866, RefRangeEnd = 1221867, XrefRangeStart = 1221866, XrefRangeEnd = 1221866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0003BEF0 File Offset: 0x0003A0F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221867, RefRangeEnd = 1221868, XrefRangeStart = 1221867, XrefRangeEnd = 1221867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0003BF44 File Offset: 0x0003A144
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221868, RefRangeEnd = 1221869, XrefRangeStart = 1221868, XrefRangeEnd = 1221868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0003BF98 File Offset: 0x0003A198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221869, RefRangeEnd = 1221870, XrefRangeStart = 1221869, XrefRangeEnd = 1221869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0003BFEC File Offset: 0x0003A1EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221870, RefRangeEnd = 1221871, XrefRangeStart = 1221870, XrefRangeEnd = 1221870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0003C040 File Offset: 0x0003A240
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221871, RefRangeEnd = 1221872, XrefRangeStart = 1221871, XrefRangeEnd = 1221871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0003C094 File Offset: 0x0003A294
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221876, RefRangeEnd = 1221878, XrefRangeStart = 1221872, XrefRangeEnd = 1221876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0003C0E8 File Offset: 0x0003A2E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221879, RefRangeEnd = 1221881, XrefRangeStart = 1221878, XrefRangeEnd = 1221879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0003C158 File Offset: 0x0003A358
		[CallerCount(0)]
		public unsafe static float ToSingle(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0003C1AC File Offset: 0x0003A3AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221881, XrefRangeEnd = 1221882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0003C204 File Offset: 0x0003A404
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1221883, RefRangeEnd = 1221900, XrefRangeStart = 1221882, XrefRangeEnd = 1221883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0003C274 File Offset: 0x0003A474
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221900, RefRangeEnd = 1221901, XrefRangeStart = 1221900, XrefRangeEnd = 1221900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0003C2C8 File Offset: 0x0003A4C8
		[CallerCount(0)]
		public unsafe static double ToDouble(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0003C31C File Offset: 0x0003A51C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221901, RefRangeEnd = 1221902, XrefRangeStart = 1221901, XrefRangeEnd = 1221901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0003C370 File Offset: 0x0003A570
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221902, RefRangeEnd = 1221903, XrefRangeStart = 1221902, XrefRangeEnd = 1221902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0003C3C4 File Offset: 0x0003A5C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221903, RefRangeEnd = 1221904, XrefRangeStart = 1221903, XrefRangeEnd = 1221903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0003C418 File Offset: 0x0003A618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221904, RefRangeEnd = 1221905, XrefRangeStart = 1221904, XrefRangeEnd = 1221904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0003C46C File Offset: 0x0003A66C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221905, RefRangeEnd = 1221907, XrefRangeStart = 1221905, XrefRangeEnd = 1221905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0003C4C0 File Offset: 0x0003A6C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221907, RefRangeEnd = 1221908, XrefRangeStart = 1221907, XrefRangeEnd = 1221907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0003C514 File Offset: 0x0003A714
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221908, RefRangeEnd = 1221909, XrefRangeStart = 1221908, XrefRangeEnd = 1221908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0003C568 File Offset: 0x0003A768
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1221913, RefRangeEnd = 1221917, XrefRangeStart = 1221909, XrefRangeEnd = 1221913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0003C5BC File Offset: 0x0003A7BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221918, RefRangeEnd = 1221920, XrefRangeStart = 1221917, XrefRangeEnd = 1221918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0003C62C File Offset: 0x0003A82C
		[CallerCount(0)]
		public unsafe static double ToDouble(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0003C680 File Offset: 0x0003A880
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221925, RefRangeEnd = 1221926, XrefRangeStart = 1221920, XrefRangeEnd = 1221925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0003C6D8 File Offset: 0x0003A8D8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221931, RefRangeEnd = 1221937, XrefRangeStart = 1221926, XrefRangeEnd = 1221931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0003C748 File Offset: 0x0003A948
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221941, RefRangeEnd = 1221942, XrefRangeStart = 1221937, XrefRangeEnd = 1221941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0003C79C File Offset: 0x0003A99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1221942, XrefRangeEnd = 1221946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0003C7F0 File Offset: 0x0003A9F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221950, RefRangeEnd = 1221951, XrefRangeStart = 1221946, XrefRangeEnd = 1221950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0003C844 File Offset: 0x0003AA44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221955, RefRangeEnd = 1221956, XrefRangeStart = 1221951, XrefRangeEnd = 1221955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0003C898 File Offset: 0x0003AA98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221960, RefRangeEnd = 1221961, XrefRangeStart = 1221956, XrefRangeEnd = 1221960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0003C8EC File Offset: 0x0003AAEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221965, RefRangeEnd = 1221966, XrefRangeStart = 1221961, XrefRangeEnd = 1221965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0003C940 File Offset: 0x0003AB40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1221970, RefRangeEnd = 1221973, XrefRangeStart = 1221966, XrefRangeEnd = 1221970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0003C994 File Offset: 0x0003AB94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1221977, RefRangeEnd = 1221978, XrefRangeStart = 1221973, XrefRangeEnd = 1221977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0003C9E8 File Offset: 0x0003ABE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221982, RefRangeEnd = 1221984, XrefRangeStart = 1221978, XrefRangeEnd = 1221982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0003CA3C File Offset: 0x0003AC3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221988, RefRangeEnd = 1221990, XrefRangeStart = 1221984, XrefRangeEnd = 1221988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0003CA90 File Offset: 0x0003AC90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1221998, RefRangeEnd = 1222000, XrefRangeStart = 1221990, XrefRangeEnd = 1221998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0003CB00 File Offset: 0x0003AD00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0003CB54 File Offset: 0x0003AD54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222000, XrefRangeEnd = 1222004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0003CBA8 File Offset: 0x0003ADA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1222009, RefRangeEnd = 1222013, XrefRangeStart = 1222004, XrefRangeEnd = 1222009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ToDateTime(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0003CC18 File Offset: 0x0003AE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222018, RefRangeEnd = 1222019, XrefRangeStart = 1222013, XrefRangeEnd = 1222018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ToDateTime(string value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0003CC88 File Offset: 0x0003AE88
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1222027, RefRangeEnd = 1222041, XrefRangeStart = 1222019, XrefRangeEnd = 1222027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(Object value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Object_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0003CCF4 File Offset: 0x0003AEF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222048, RefRangeEnd = 1222049, XrefRangeStart = 1222041, XrefRangeEnd = 1222048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(char value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Char_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0003CD5C File Offset: 0x0003AF5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1222050, RefRangeEnd = 1222052, XrefRangeStart = 1222049, XrefRangeEnd = 1222050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(int value, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Int32_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0003CDC4 File Offset: 0x0003AFC4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1222057, RefRangeEnd = 1222063, XrefRangeStart = 1222052, XrefRangeEnd = 1222057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0003CE30 File Offset: 0x0003B030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222067, RefRangeEnd = 1222068, XrefRangeStart = 1222063, XrefRangeEnd = 1222067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0003CE9C File Offset: 0x0003B09C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222073, RefRangeEnd = 1222074, XrefRangeStart = 1222068, XrefRangeEnd = 1222073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0003CF08 File Offset: 0x0003B108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222079, RefRangeEnd = 1222080, XrefRangeStart = 1222074, XrefRangeEnd = 1222079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0003CF74 File Offset: 0x0003B174
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1222083, RefRangeEnd = 1222092, XrefRangeStart = 1222080, XrefRangeEnd = 1222083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0003CFE0 File Offset: 0x0003B1E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222095, RefRangeEnd = 1222096, XrefRangeStart = 1222092, XrefRangeEnd = 1222095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0003D04C File Offset: 0x0003B24C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1222099, RefRangeEnd = 1222108, XrefRangeStart = 1222096, XrefRangeEnd = 1222099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0003D0B8 File Offset: 0x0003B2B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222111, RefRangeEnd = 1222112, XrefRangeStart = 1222108, XrefRangeEnd = 1222111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(string value, int fromBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0003D124 File Offset: 0x0003B324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222113, RefRangeEnd = 1222114, XrefRangeStart = 1222112, XrefRangeEnd = 1222113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(byte value, int toBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0003D188 File Offset: 0x0003B388
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222115, RefRangeEnd = 1222116, XrefRangeStart = 1222114, XrefRangeEnd = 1222115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(int value, int toBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0003D1EC File Offset: 0x0003B3EC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1222117, RefRangeEnd = 1222126, XrefRangeStart = 1222116, XrefRangeEnd = 1222117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(long value, int toBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Int64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0003D250 File Offset: 0x0003B450
		[CallerCount(50)]
		[CachedScanResults(RefRangeStart = 1222131, RefRangeEnd = 1222181, XrefRangeStart = 1222126, XrefRangeEnd = 1222131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToBase64String(Il2CppStructArray<byte> inArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0003D2A4 File Offset: 0x0003B4A4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1222185, RefRangeEnd = 1222190, XrefRangeStart = 1222181, XrefRangeEnd = 1222185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToBase64String(Il2CppStructArray<byte> inArray, int offset, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0003D320 File Offset: 0x0003B520
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222196, RefRangeEnd = 1222197, XrefRangeStart = 1222190, XrefRangeEnd = 1222196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToBase64String(Il2CppStructArray<byte> inArray, int offset, int length, Base64FormattingOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_Base64FormattingOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0003D3AC File Offset: 0x0003B5AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1222211, RefRangeEnd = 1222213, XrefRangeStart = 1222197, XrefRangeEnd = 1222211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToBase64String(ReadOnlySpan<byte> bytes, Base64FormattingOptions options = Base64FormattingOptions.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bytes));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_ReadOnlySpan_1_Byte_Base64FormattingOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0003D418 File Offset: 0x0003B618
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1222217, RefRangeEnd = 1222219, XrefRangeStart = 1222213, XrefRangeEnd = 1222217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToBase64CharArray(Il2CppStructArray<byte> inArray, int offsetIn, int length, Il2CppStructArray<char> outArray, int offsetOut)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetIn;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outArray);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetOut;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBase64CharArray_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0003D4C4 File Offset: 0x0003B6C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222226, RefRangeEnd = 1222227, XrefRangeStart = 1222219, XrefRangeEnd = 1222226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToBase64CharArray(Il2CppStructArray<byte> inArray, int offsetIn, int length, Il2CppStructArray<char> outArray, int offsetOut, Base64FormattingOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetIn;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outArray);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetOut;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBase64CharArray_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_Base64FormattingOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0003D580 File Offset: 0x0003B780
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1222232, RefRangeEnd = 1222234, XrefRangeStart = 1222227, XrefRangeEnd = 1222232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConvertToBase64Array(char* outChars, byte* inData, int offset, int length, bool insertLineBreaks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref insertLineBreaks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ConvertToBase64Array_Private_Static_Int32_ptr_Char_ptr_Byte_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0003D62C File Offset: 0x0003B82C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1222234, RefRangeEnd = 1222236, XrefRangeStart = 1222234, XrefRangeEnd = 1222234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToBase64_CalculateAndValidateOutputLength(int inputLength, bool insertLineBreaks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref insertLineBreaks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_ToBase64_CalculateAndValidateOutputLength_Private_Static_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0003D694 File Offset: 0x0003B894
		[CallerCount(50)]
		[CachedScanResults(RefRangeStart = 1222248, RefRangeEnd = 1222298, XrefRangeStart = 1222236, XrefRangeEnd = 1222248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromBase64String(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_FromBase64String_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0003D6F4 File Offset: 0x0003B8F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222341, RefRangeEnd = 1222342, XrefRangeStart = 1222298, XrefRangeEnd = 1222341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryFromBase64Chars(ReadOnlySpan<char> chars, Span<byte> bytes, out int bytesWritten)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(chars));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bytes));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bytesWritten;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_TryFromBase64Chars_Public_Static_Boolean_ReadOnlySpan_1_Char_Span_1_Byte_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0003D784 File Offset: 0x0003B984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222342, XrefRangeEnd = 1222347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyToTempBufferWithoutWhiteSpace(ReadOnlySpan<char> chars, Span<char> tempBuffer, out int consumed, out int charsWritten)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(chars));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tempBuffer));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &consumed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_CopyToTempBufferWithoutWhiteSpace_Private_Static_Void_ReadOnlySpan_1_Char_Span_1_Char_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0003D818 File Offset: 0x0003BA18
		[CallerCount(0)]
		public unsafe static bool IsSpace(this char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_IsSpace_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0003D86C File Offset: 0x0003BA6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222356, RefRangeEnd = 1222357, XrefRangeStart = 1222347, XrefRangeEnd = 1222356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromBase64CharArray(Il2CppStructArray<char> inArray, int offset, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_FromBase64CharArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0003D8F0 File Offset: 0x0003BAF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1222372, RefRangeEnd = 1222374, XrefRangeStart = 1222357, XrefRangeEnd = 1222372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromBase64CharPtr(char* inputPtr, int inputLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputPtr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_FromBase64CharPtr_Private_Static_Il2CppStructArray_1_Byte_ptr_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0003D964 File Offset: 0x0003BB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222374, XrefRangeEnd = 1222376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FromBase64_ComputeResultLength(char* inputPtr, int inputLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputPtr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Convert.NativeMethodInfoPtr_FromBase64_ComputeResultLength_Private_Static_Int32_ptr_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0003D9D0 File Offset: 0x0003BBD0
		// Note: this type is marked as 'beforefieldinit'.
		static Convert()
		{
			Il2CppClassPointerStore<Convert>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Convert");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Convert>.NativeClassPtr);
			Convert.NativeFieldInfoPtr_s_decodingMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Convert>.NativeClassPtr, "s_decodingMap");
			Convert.NativeFieldInfoPtr_ConvertTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Convert>.NativeClassPtr, "ConvertTypes");
			Convert.NativeFieldInfoPtr_EnumType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Convert>.NativeClassPtr, "EnumType");
			Convert.NativeFieldInfoPtr_base64Table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Convert>.NativeClassPtr, "base64Table");
			Convert.NativeFieldInfoPtr_DBNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Convert>.NativeClassPtr, "DBNull");
			Convert.NativeMethodInfoPtr_TryDecodeFromUtf16_Private_Static_Boolean_ReadOnlySpan_1_Char_Span_1_Byte_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664609);
			Convert.NativeMethodInfoPtr_Decode_Private_Static_Int32_byref_Char_byref_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664610);
			Convert.NativeMethodInfoPtr_WriteThreeLowOrderBytes_Private_Static_Void_byref_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664611);
			Convert.NativeMethodInfoPtr_GetTypeCode_Public_Static_TypeCode_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664612);
			Convert.NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_TypeCode_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664613);
			Convert.NativeMethodInfoPtr_DefaultToType_Internal_Static_Object_IConvertible_Type_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664614);
			Convert.NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664615);
			Convert.NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_Type_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664616);
			Convert.NativeMethodInfoPtr_ThrowCharOverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664617);
			Convert.NativeMethodInfoPtr_ThrowByteOverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664618);
			Convert.NativeMethodInfoPtr_ThrowSByteOverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664619);
			Convert.NativeMethodInfoPtr_ThrowInt16OverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664620);
			Convert.NativeMethodInfoPtr_ThrowUInt16OverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664621);
			Convert.NativeMethodInfoPtr_ThrowInt32OverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664622);
			Convert.NativeMethodInfoPtr_ThrowUInt32OverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664623);
			Convert.NativeMethodInfoPtr_ThrowInt64OverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664624);
			Convert.NativeMethodInfoPtr_ThrowUInt64OverflowException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664625);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664626);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664627);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664628);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664629);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664630);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664631);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664632);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664633);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664634);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664635);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664636);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664637);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664638);
			Convert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664639);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664640);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664641);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664642);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664643);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664644);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664645);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664646);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664647);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664648);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664649);
			Convert.NativeMethodInfoPtr_ToChar_Public_Static_Char_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664650);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664651);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664652);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664653);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664654);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664655);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664656);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664657);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664658);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664659);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664660);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664661);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664662);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664663);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664664);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664665);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664666);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664667);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664668);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664669);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664670);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664671);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664672);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664673);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664674);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664675);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664676);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664677);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664678);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664679);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664680);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664681);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664682);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664683);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664684);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664685);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664686);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664687);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664688);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664689);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664690);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664691);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664692);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664693);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664694);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664695);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664696);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664697);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664698);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664699);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664700);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664701);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664702);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664703);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664704);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664705);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664706);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664707);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664708);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664709);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664710);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664711);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664712);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664713);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664714);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664715);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664716);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664717);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664718);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664719);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664720);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664721);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664722);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664723);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664724);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664725);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664726);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664727);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664728);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664729);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664730);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664731);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664732);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664733);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664734);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664735);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664736);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664737);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664738);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664739);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664740);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664741);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664742);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664743);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664744);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664745);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664746);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664747);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664748);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664749);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664750);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664751);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664752);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664753);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664754);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664755);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664756);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664757);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664758);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664759);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664760);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664761);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664762);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664763);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664764);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664765);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664766);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664767);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664768);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664769);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664770);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664771);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664772);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664773);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664774);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664775);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664776);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664777);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664778);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664779);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664780);
			Convert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664781);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664782);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664783);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664784);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664785);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664786);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664787);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664788);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664789);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664790);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664791);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664792);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664793);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664794);
			Convert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664795);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664796);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664797);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664798);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664799);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664800);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664801);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664802);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664803);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664804);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664805);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664806);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664807);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664808);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664809);
			Convert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664810);
			Convert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664811);
			Convert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664812);
			Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664813);
			Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664814);
			Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Int32_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664815);
			Convert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664816);
			Convert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664817);
			Convert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664818);
			Convert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664819);
			Convert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664820);
			Convert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664821);
			Convert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664822);
			Convert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664823);
			Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664824);
			Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664825);
			Convert.NativeMethodInfoPtr_ToString_Public_Static_String_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664826);
			Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664827);
			Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664828);
			Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_Base64FormattingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664829);
			Convert.NativeMethodInfoPtr_ToBase64String_Public_Static_String_ReadOnlySpan_1_Byte_Base64FormattingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664830);
			Convert.NativeMethodInfoPtr_ToBase64CharArray_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664831);
			Convert.NativeMethodInfoPtr_ToBase64CharArray_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_Base64FormattingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664832);
			Convert.NativeMethodInfoPtr_ConvertToBase64Array_Private_Static_Int32_ptr_Char_ptr_Byte_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664833);
			Convert.NativeMethodInfoPtr_ToBase64_CalculateAndValidateOutputLength_Private_Static_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664834);
			Convert.NativeMethodInfoPtr_FromBase64String_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664835);
			Convert.NativeMethodInfoPtr_TryFromBase64Chars_Public_Static_Boolean_ReadOnlySpan_1_Char_Span_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664836);
			Convert.NativeMethodInfoPtr_CopyToTempBufferWithoutWhiteSpace_Private_Static_Void_ReadOnlySpan_1_Char_Span_1_Char_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664837);
			Convert.NativeMethodInfoPtr_IsSpace_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664838);
			Convert.NativeMethodInfoPtr_FromBase64CharArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664839);
			Convert.NativeMethodInfoPtr_FromBase64CharPtr_Private_Static_Il2CppStructArray_1_Byte_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664840);
			Convert.NativeMethodInfoPtr_FromBase64_ComputeResultLength_Private_Static_Int32_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Convert>.NativeClassPtr, 100664841);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0000215C File Offset: 0x0000035C
		public Convert(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0003EC98 File Offset: 0x0003CE98
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0003ECC3 File Offset: 0x0003CEC3
		public unsafe static Il2CppStructArray<sbyte> s_decodingMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Convert.NativeFieldInfoPtr_s_decodingMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<sbyte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Convert.NativeFieldInfoPtr_s_decodingMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0003ECD8 File Offset: 0x0003CED8
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x0003ED03 File Offset: 0x0003CF03
		public unsafe static Il2CppReferenceArray<Type> ConvertTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Convert.NativeFieldInfoPtr_ConvertTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Convert.NativeFieldInfoPtr_ConvertTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0003ED18 File Offset: 0x0003CF18
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x0003ED43 File Offset: 0x0003CF43
		public unsafe static Type EnumType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Convert.NativeFieldInfoPtr_EnumType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Convert.NativeFieldInfoPtr_EnumType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0003ED58 File Offset: 0x0003CF58
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x0003ED83 File Offset: 0x0003CF83
		public unsafe static Il2CppStructArray<char> base64Table
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Convert.NativeFieldInfoPtr_base64Table, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Convert.NativeFieldInfoPtr_base64Table, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0003ED98 File Offset: 0x0003CF98
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x0003EDC3 File Offset: 0x0003CFC3
		public unsafe static Object DBNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Convert.NativeFieldInfoPtr_DBNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Convert.NativeFieldInfoPtr_DBNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeFieldInfoPtr_s_decodingMap;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeFieldInfoPtr_ConvertTypes;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeFieldInfoPtr_EnumType;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeFieldInfoPtr_base64Table;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeFieldInfoPtr_DBNull;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeMethodInfoPtr_TryDecodeFromUtf16_Private_Static_Boolean_ReadOnlySpan_1_Char_Span_1_Byte_byref_Int32_byref_Int32_0;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Private_Static_Int32_byref_Char_byref_SByte_0;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeMethodInfoPtr_WriteThreeLowOrderBytes_Private_Static_Void_byref_Byte_Int32_0;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeCode_Public_Static_TypeCode_Object_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_TypeCode_IFormatProvider_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr_DefaultToType_Internal_Static_Object_IConvertible_Type_IFormatProvider_0;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_Type_0;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Static_Object_Object_Type_IFormatProvider_0;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeMethodInfoPtr_ThrowCharOverflowException_Private_Static_Void_0;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeMethodInfoPtr_ThrowByteOverflowException_Private_Static_Void_0;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeMethodInfoPtr_ThrowSByteOverflowException_Private_Static_Void_0;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInt16OverflowException_Private_Static_Void_0;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUInt16OverflowException_Private_Static_Void_0;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInt32OverflowException_Private_Static_Void_0;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUInt32OverflowException_Private_Static_Void_0;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInt64OverflowException_Private_Static_Void_0;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUInt64OverflowException_Private_Static_Void_0;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Object_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Object_IFormatProvider_0;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_SByte_0;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Byte_0;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int16_0;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt16_0;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int32_0;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt32_0;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Int64_0;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_UInt64_0;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_String_IFormatProvider_0;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Single_0;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Double_0;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Decimal_0;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_Object_IFormatProvider_0;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_SByte_0;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_Byte_0;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_Int16_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt16_0;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_Int32_0;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt32_0;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_Int64_0;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_UInt64_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_String_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_String_IFormatProvider_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Object_IFormatProvider_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Boolean_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Char_0;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Byte_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int16_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt16_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int32_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt32_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Int64_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_UInt64_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Single_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Double_0;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Decimal_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_IFormatProvider_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Object_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Object_IFormatProvider_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Boolean_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Char_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_SByte_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int16_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt16_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int32_0;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt32_0;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Int64_0;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_UInt64_0;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Single_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Double_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Decimal_0;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_0;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_IFormatProvider_0;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Object_IFormatProvider_0;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Boolean_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Char_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_SByte_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Byte_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt16_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Int32_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt32_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Int64_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_UInt64_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Single_0;

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Double_0;

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Decimal_0;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_IFormatProvider_0;

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Object_IFormatProvider_0;

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Boolean_0;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Char_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_SByte_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Byte_0;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int16_0;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int32_0;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_UInt32_0;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Int64_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_UInt64_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Single_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Double_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Decimal_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_IFormatProvider_0;

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Object_0;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Object_IFormatProvider_0;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Boolean_0;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Char_0;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Byte_0;

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int16_0;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt16_0;

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt32_0;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int32_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Int64_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_UInt64_0;

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Single_0;

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Double_0;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Decimal_0;

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_0;

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_IFormatProvider_0;

		// Token: 0x040008FA RID: 2298
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Object_0;

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Object_IFormatProvider_0;

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Boolean_0;

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Char_0;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_SByte_0;

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Byte_0;

		// Token: 0x04000900 RID: 2304
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int16_0;

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_UInt16_0;

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int32_0;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Int64_0;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_UInt64_0;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Single_0;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Double_0;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Decimal_0;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_IFormatProvider_0;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Object_IFormatProvider_0;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Boolean_0;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Char_0;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_SByte_0;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Byte_0;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Int16_0;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt16_0;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Int32_0;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt32_0;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_UInt64_0;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Single_0;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Double_0;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Decimal_0;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_0;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_IFormatProvider_0;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Object_IFormatProvider_0;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Boolean_0;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Char_0;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_SByte_0;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Byte_0;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int16_0;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_UInt16_0;

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int32_0;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_UInt32_0;

		// Token: 0x04000921 RID: 2337
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Int64_0;

		// Token: 0x04000922 RID: 2338
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Single_0;

		// Token: 0x04000923 RID: 2339
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Double_0;

		// Token: 0x04000924 RID: 2340
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Decimal_0;

		// Token: 0x04000925 RID: 2341
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_IFormatProvider_0;

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Object_IFormatProvider_0;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_SByte_0;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Byte_0;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int16_0;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt16_0;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int32_0;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt32_0;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Int64_0;

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_UInt64_0;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Double_0;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Decimal_0;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_String_IFormatProvider_0;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Boolean_0;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Object_0;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Object_IFormatProvider_0;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_SByte_0;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Byte_0;

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int16_0;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt16_0;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int32_0;

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt32_0;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Int64_0;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_UInt64_0;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Single_0;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Decimal_0;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_String_IFormatProvider_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Boolean_0;

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Object_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Object_IFormatProvider_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_SByte_0;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Byte_0;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int16_0;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt16_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int32_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt32_0;

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Int64_0;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_UInt64_0;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Single_0;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Double_0;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_String_IFormatProvider_0;

		// Token: 0x0400094E RID: 2382
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Decimal_0;

		// Token: 0x0400094F RID: 2383
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_Boolean_0;

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_Object_IFormatProvider_0;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_IFormatProvider_0;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Object_IFormatProvider_0;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Char_IFormatProvider_0;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Int32_IFormatProvider_0;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_Int32_0;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_Int32_0;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_Int32_0;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_Int32_0;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_Int32_0;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_Int32_0;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_Int32_0;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_Int32_0;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Byte_Int32_0;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Int32_Int32_0;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Int64_Int32_0;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64String_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_Base64FormattingOptions_0;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64String_Public_Static_String_ReadOnlySpan_1_Byte_Base64FormattingOptions_0;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64CharArray_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64CharArray_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_Int32_Base64FormattingOptions_0;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToBase64Array_Private_Static_Int32_ptr_Char_ptr_Byte_Int32_Int32_Boolean_0;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64_CalculateAndValidateOutputLength_Private_Static_Int32_Int32_Boolean_0;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeMethodInfoPtr_FromBase64String_Public_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeMethodInfoPtr_TryFromBase64Chars_Public_Static_Boolean_ReadOnlySpan_1_Char_Span_1_Byte_byref_Int32_0;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr_CopyToTempBufferWithoutWhiteSpace_Private_Static_Void_ReadOnlySpan_1_Char_Span_1_Char_byref_Int32_byref_Int32_0;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_IsSpace_Private_Static_Boolean_Char_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_FromBase64CharArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_FromBase64CharPtr_Private_Static_Il2CppStructArray_1_Byte_ptr_Char_Int32_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_FromBase64_ComputeResultLength_Private_Static_Int32_ptr_Char_Int32_0;
	}
}
