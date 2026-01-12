using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Buffers;

namespace Il2CppSystem
{
	// Token: 0x020000CA RID: 202
	public static class BitConverter : Object
	{
		// Token: 0x06000893 RID: 2195 RVA: 0x0003361C File Offset: 0x0003181C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1218995, RefRangeEnd = 1218997, XrefRangeStart = 1218992, XrefRangeEnd = 1218995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00033678 File Offset: 0x00031878
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1219000, RefRangeEnd = 1219001, XrefRangeStart = 1218997, XrefRangeEnd = 1219000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x000336D4 File Offset: 0x000318D4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1219004, RefRangeEnd = 1219012, XrefRangeStart = 1219001, XrefRangeEnd = 1219004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00033730 File Offset: 0x00031930
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 1219015, RefRangeEnd = 1219048, XrefRangeStart = 1219012, XrefRangeEnd = 1219015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0003378C File Offset: 0x0003198C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1219051, RefRangeEnd = 1219059, XrefRangeStart = 1219048, XrefRangeEnd = 1219051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000337E8 File Offset: 0x000319E8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1219062, RefRangeEnd = 1219086, XrefRangeStart = 1219059, XrefRangeEnd = 1219062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00033844 File Offset: 0x00031A44
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1219089, RefRangeEnd = 1219102, XrefRangeStart = 1219086, XrefRangeEnd = 1219089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000338A0 File Offset: 0x00031AA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1219106, RefRangeEnd = 1219107, XrefRangeStart = 1219102, XrefRangeEnd = 1219106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryWriteBytes(Span<byte> destination, uint value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_TryWriteBytes_Public_Static_Boolean_Span_1_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00033910 File Offset: 0x00031B10
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1219110, RefRangeEnd = 1219116, XrefRangeStart = 1219107, XrefRangeEnd = 1219110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0003396C File Offset: 0x00031B6C
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1219119, RefRangeEnd = 1219151, XrefRangeStart = 1219116, XrefRangeEnd = 1219119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x000339C8 File Offset: 0x00031BC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1219154, RefRangeEnd = 1219157, XrefRangeStart = 1219151, XrefRangeEnd = 1219154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetBytes(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00033A24 File Offset: 0x00031C24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1219159, RefRangeEnd = 1219160, XrefRangeStart = 1219157, XrefRangeEnd = 1219159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00033A90 File Offset: 0x00031C90
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1219162, RefRangeEnd = 1219179, XrefRangeStart = 1219160, XrefRangeEnd = 1219162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00033AFC File Offset: 0x00031CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1219181, RefRangeEnd = 1219182, XrefRangeStart = 1219179, XrefRangeEnd = 1219181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00033B68 File Offset: 0x00031D68
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1219187, RefRangeEnd = 1219191, XrefRangeStart = 1219182, XrefRangeEnd = 1219187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00033BD4 File Offset: 0x00031DD4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1219196, RefRangeEnd = 1219200, XrefRangeStart = 1219191, XrefRangeEnd = 1219196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00033C40 File Offset: 0x00031E40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1219205, RefRangeEnd = 1219208, XrefRangeStart = 1219200, XrefRangeEnd = 1219205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00033CAC File Offset: 0x00031EAC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1219213, RefRangeEnd = 1219227, XrefRangeStart = 1219208, XrefRangeEnd = 1219213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00033D18 File Offset: 0x00031F18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1219232, RefRangeEnd = 1219233, XrefRangeStart = 1219227, XrefRangeEnd = 1219232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00033D84 File Offset: 0x00031F84
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1219258, RefRangeEnd = 1219263, XrefRangeStart = 1219233, XrefRangeEnd = 1219258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(Il2CppStructArray<byte> value, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00033E00 File Offset: 0x00032000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1219263, XrefRangeEnd = 1219269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(Il2CppStructArray<byte> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToString_Public_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00033E54 File Offset: 0x00032054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1219272, RefRangeEnd = 1219273, XrefRangeStart = 1219269, XrefRangeEnd = 1219272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(Il2CppStructArray<byte> value, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00033EC0 File Offset: 0x000320C0
		[CallerCount(0)]
		public unsafe static long DoubleToInt64Bits(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_DoubleToInt64Bits_Public_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00033F14 File Offset: 0x00032114
		[CallerCount(0)]
		public unsafe static double Int64BitsToDouble(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_Int64BitsToDouble_Public_Static_Double_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00033F68 File Offset: 0x00032168
		[CallerCount(0)]
		public unsafe static int SingleToInt32Bits(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_SingleToInt32Bits_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00033FBC File Offset: 0x000321BC
		[CallerCount(0)]
		public unsafe static float Int32BitsToSingle(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.NativeMethodInfoPtr_Int32BitsToSingle_Public_Static_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00034010 File Offset: 0x00032210
		// Note: this type is marked as 'beforefieldinit'.
		static BitConverter()
		{
			Il2CppClassPointerStore<BitConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "BitConverter");
			BitConverter.NativeFieldInfoPtr_IsLittleEndian = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, "IsLittleEndian");
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664441);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664442);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664443);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664444);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664445);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664446);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664447);
			BitConverter.NativeMethodInfoPtr_TryWriteBytes_Public_Static_Boolean_Span_1_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664448);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664449);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664450);
			BitConverter.NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664451);
			BitConverter.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664452);
			BitConverter.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664453);
			BitConverter.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664454);
			BitConverter.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664455);
			BitConverter.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664456);
			BitConverter.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664457);
			BitConverter.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664458);
			BitConverter.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664459);
			BitConverter.NativeMethodInfoPtr_ToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664460);
			BitConverter.NativeMethodInfoPtr_ToString_Public_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664461);
			BitConverter.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664462);
			BitConverter.NativeMethodInfoPtr_DoubleToInt64Bits_Public_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664463);
			BitConverter.NativeMethodInfoPtr_Int64BitsToDouble_Public_Static_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664464);
			BitConverter.NativeMethodInfoPtr_SingleToInt32Bits_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664465);
			BitConverter.NativeMethodInfoPtr_Int32BitsToSingle_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, 100664466);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0000215C File Offset: 0x0000035C
		public BitConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00034254 File Offset: 0x00032454
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x00034272 File Offset: 0x00032472
		public unsafe static bool IsLittleEndian
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BitConverter.NativeFieldInfoPtr_IsLittleEndian, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BitConverter.NativeFieldInfoPtr_IsLittleEndian, (void*)(&value));
			}
		}

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeFieldInfoPtr_IsLittleEndian;

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Char_0;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int16_0;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Int64_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt16_0;

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt32_0;

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeMethodInfoPtr_TryWriteBytes_Public_Static_Boolean_Span_1_Byte_UInt32_0;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_UInt64_0;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Single_0;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Static_Il2CppStructArray_1_Byte_Double_0;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeMethodInfoPtr_DoubleToInt64Bits_Public_Static_Int64_Double_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeMethodInfoPtr_Int64BitsToDouble_Public_Static_Double_Int64_0;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeMethodInfoPtr_SingleToInt32Bits_Public_Static_Int32_Single_0;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeMethodInfoPtr_Int32BitsToSingle_Public_Static_Single_Int32_0;

		// Token: 0x020000CB RID: 203
		[ObfuscatedName("System.BitConverter/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique : Object
		{
			// Token: 0x060008B1 RID: 2225 RVA: 0x00034284 File Offset: 0x00032484
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B2 RID: 2226 RVA: 0x000342D0 File Offset: 0x000324D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1218978, XrefRangeEnd = 1218992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ToString_b__38_0(Span<char> dst, ValueTuple<Il2CppStructArray<byte>, int, int> state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dst));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(state));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeMethodInfoPtr__ToString_b__38_0_Internal_Void_Span_1_Char_ValueTuple_3_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B3 RID: 2227 RVA: 0x0003434C File Offset: 0x0003254C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique()
			{
				Il2CppClassPointerStore<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BitConverter>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>.NativeClassPtr);
				BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>.NativeClassPtr, "<>9");
				BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>.NativeClassPtr, "<>9__38_0");
				BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>.NativeClassPtr, 100664469);
				BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeMethodInfoPtr__ToString_b__38_0_Internal_Void_Span_1_Char_ValueTuple_3_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>.NativeClassPtr, 100664470);
			}

			// Token: 0x060008B4 RID: 2228 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x060008B5 RID: 2229 RVA: 0x000343C8 File Offset: 0x000325C8
			// (set) Token: 0x060008B6 RID: 2230 RVA: 0x000343F3 File Offset: 0x000325F3
			public unsafe static BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00034408 File Offset: 0x00032608
			// (set) Token: 0x060008B8 RID: 2232 RVA: 0x00034433 File Offset: 0x00032633
			public unsafe static SpanAction<char, ValueTuple<Il2CppStructArray<byte>, int, int>> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpanAction<char, ValueTuple<Il2CppStructArray<byte>, int, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BitConverter.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa3ByInInUnique.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007DB RID: 2011
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040007DC RID: 2012
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x040007DD RID: 2013
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040007DE RID: 2014
			private static readonly IntPtr NativeMethodInfoPtr__ToString_b__38_0_Internal_Void_Span_1_Char_ValueTuple_3_Il2CppStructArray_1_Byte_Int32_Int32_0;
		}
	}
}
