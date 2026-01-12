using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Internal.Cryptography
{
	// Token: 0x02000095 RID: 149
	public static class Helpers : Object
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x0001F754 File Offset: 0x0001D954
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1192878, RefRangeEnd = 1192884, XrefRangeStart = 1192875, XrefRangeEnd = 1192878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CloneByteArray(this Il2CppStructArray<byte> src)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helpers.NativeMethodInfoPtr_CloneByteArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001F7B4 File Offset: 0x0001D9B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192888, RefRangeEnd = 1192890, XrefRangeStart = 1192884, XrefRangeEnd = 1192888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> ToHexArrayUpper(this Il2CppStructArray<byte> bytes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helpers.NativeMethodInfoPtr_ToHexArrayUpper_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001F814 File Offset: 0x0001DA14
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1192897, RefRangeEnd = 1192901, XrefRangeStart = 1192890, XrefRangeEnd = 1192897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToHexStringUpper(this Il2CppStructArray<byte> bytes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helpers.NativeMethodInfoPtr_ToHexStringUpper_Public_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001F868 File Offset: 0x0001DA68
		[CallerCount(0)]
		public unsafe static char NibbleToHex(byte b)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helpers.NativeMethodInfoPtr_NibbleToHex_Private_Static_Char_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001F8BC File Offset: 0x0001DABC
		// Note: this type is marked as 'beforefieldinit'.
		static Helpers()
		{
			Il2CppClassPointerStore<Helpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Internal.Cryptography", "Helpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Helpers>.NativeClassPtr);
			Helpers.NativeMethodInfoPtr_CloneByteArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helpers>.NativeClassPtr, 100663960);
			Helpers.NativeMethodInfoPtr_ToHexArrayUpper_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helpers>.NativeClassPtr, 100663961);
			Helpers.NativeMethodInfoPtr_ToHexStringUpper_Public_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helpers>.NativeClassPtr, 100663962);
			Helpers.NativeMethodInfoPtr_NibbleToHex_Private_Static_Char_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helpers>.NativeClassPtr, 100663963);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0000215C File Offset: 0x0000035C
		public Helpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeMethodInfoPtr_CloneByteArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr_ToHexArrayUpper_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_ToHexStringUpper_Public_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr_NibbleToHex_Private_Static_Char_Byte_0;
	}
}
