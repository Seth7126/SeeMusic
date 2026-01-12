using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Util
{
	// Token: 0x02000009 RID: 9
	public static class IOHelper : Object
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123908, XrefRangeEnd = 1123912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> Read8BitChars(BinaryReader reader, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOHelper.NativeMethodInfoPtr_Read8BitChars_Public_Static_Il2CppStructArray_1_Char_BinaryReader_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002C6C File Offset: 0x00000E6C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1123918, RefRangeEnd = 1123942, XrefRangeStart = 1123912, XrefRangeEnd = 1123918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Read8BitString(BinaryReader reader, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOHelper.NativeMethodInfoPtr_Read8BitString_Public_Static_String_BinaryReader_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002CD4 File Offset: 0x00000ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123942, XrefRangeEnd = 1123947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetExtension(string fileName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOHelper.NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002D28 File Offset: 0x00000F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123947, XrefRangeEnd = 1123949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFileNameWithExtension(string fileName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOHelper.NativeMethodInfoPtr_GetFileNameWithExtension_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002D7C File Offset: 0x00000F7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1123954, RefRangeEnd = 1123955, XrefRangeStart = 1123949, XrefRangeEnd = 1123954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFileNameWithoutExtension(string fileName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOHelper.NativeMethodInfoPtr_GetFileNameWithoutExtension_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002DD0 File Offset: 0x00000FD0
		// Note: this type is marked as 'beforefieldinit'.
		static IOHelper()
		{
			Il2CppClassPointerStore<IOHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Util", "IOHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IOHelper>.NativeClassPtr);
			IOHelper.NativeMethodInfoPtr_Read8BitChars_Public_Static_Il2CppStructArray_1_Char_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOHelper>.NativeClassPtr, 100663314);
			IOHelper.NativeMethodInfoPtr_Read8BitString_Public_Static_String_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOHelper>.NativeClassPtr, 100663315);
			IOHelper.NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOHelper>.NativeClassPtr, 100663316);
			IOHelper.NativeMethodInfoPtr_GetFileNameWithExtension_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOHelper>.NativeClassPtr, 100663317);
			IOHelper.NativeMethodInfoPtr_GetFileNameWithoutExtension_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOHelper>.NativeClassPtr, 100663318);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000245C File Offset: 0x0000065C
		public IOHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_Read8BitChars_Public_Static_Il2CppStructArray_1_Char_BinaryReader_Int32_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_Read8BitString_Public_Static_String_BinaryReader_Int32_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_GetFileNameWithExtension_Public_Static_String_String_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_GetFileNameWithoutExtension_Public_Static_String_String_0;
	}
}
