using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace Il2CppSystem.IO
{
	// Token: 0x02000781 RID: 1921
	public static class File : Object
	{
		// Token: 0x06005EFB RID: 24315 RVA: 0x0020535C File Offset: 0x0020355C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369882, RefRangeEnd = 1369883, XrefRangeStart = 1369877, XrefRangeEnd = 1369882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StreamReader OpenText(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_OpenText_Public_Static_StreamReader_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr3) : null;
			}
		}

		// Token: 0x06005EFC RID: 24316 RVA: 0x002053BC File Offset: 0x002035BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1369887, RefRangeEnd = 1369889, XrefRangeStart = 1369883, XrefRangeEnd = 1369887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StreamWriter CreateText(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_CreateText_Public_Static_StreamWriter_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr3) : null;
			}
		}

		// Token: 0x06005EFD RID: 24317 RVA: 0x0020541C File Offset: 0x0020361C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1369890, RefRangeEnd = 1369918, XrefRangeStart = 1369889, XrefRangeEnd = 1369890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(string sourceFileName, string destFileName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFileName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Copy_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x00205480 File Offset: 0x00203680
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1369956, RefRangeEnd = 1369959, XrefRangeStart = 1369918, XrefRangeEnd = 1369956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(string sourceFileName, string destFileName, bool overwrite)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFileName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overwrite;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Copy_Public_Static_Void_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x002054F8 File Offset: 0x002036F8
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1369963, RefRangeEnd = 1369981, XrefRangeStart = 1369959, XrefRangeEnd = 1369963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileStream Create(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Create_Public_Static_FileStream_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
			}
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x00205558 File Offset: 0x00203758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369981, XrefRangeEnd = 1369985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileStream Create(string path, int bufferSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Create_Public_Static_FileStream_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
		}

		// Token: 0x06005F01 RID: 24321 RVA: 0x002055CC File Offset: 0x002037CC
		[CallerCount(129)]
		[CachedScanResults(RefRangeStart = 1369997, RefRangeEnd = 1370126, XrefRangeStart = 1369985, XrefRangeEnd = 1369997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Delete(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Delete_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F02 RID: 24322 RVA: 0x00205618 File Offset: 0x00203818
		[CallerCount(216)]
		[CachedScanResults(RefRangeStart = 1370138, RefRangeEnd = 1370354, XrefRangeStart = 1370126, XrefRangeEnd = 1370138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Exists(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Exists_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F03 RID: 24323 RVA: 0x00205670 File Offset: 0x00203870
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1370355, RefRangeEnd = 1370359, XrefRangeStart = 1370354, XrefRangeEnd = 1370355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileStream Open(string path, FileMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
		}

		// Token: 0x06005F04 RID: 24324 RVA: 0x002056E4 File Offset: 0x002038E4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1370360, RefRangeEnd = 1370366, XrefRangeStart = 1370359, XrefRangeEnd = 1370360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileStream Open(string path, FileMode mode, FileAccess access)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref access;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_FileAccess_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
		}

		// Token: 0x06005F05 RID: 24325 RVA: 0x00205768 File Offset: 0x00203968
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1370370, RefRangeEnd = 1370372, XrefRangeStart = 1370366, XrefRangeEnd = 1370370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref access;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref share;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_FileAccess_FileShare_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
		}

		// Token: 0x06005F06 RID: 24326 RVA: 0x00205800 File Offset: 0x00203A00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1370381, RefRangeEnd = 1370383, XrefRangeStart = 1370372, XrefRangeEnd = 1370381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime GetCreationTimeUtc(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_GetCreationTimeUtc_Public_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F07 RID: 24327 RVA: 0x00205858 File Offset: 0x00203A58
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1370387, RefRangeEnd = 1370397, XrefRangeStart = 1370383, XrefRangeEnd = 1370387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileStream OpenRead(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_OpenRead_Public_Static_FileStream_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
			}
		}

		// Token: 0x06005F08 RID: 24328 RVA: 0x002058B8 File Offset: 0x00203AB8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1370401, RefRangeEnd = 1370407, XrefRangeStart = 1370397, XrefRangeEnd = 1370401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileStream OpenWrite(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_OpenWrite_Public_Static_FileStream_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
			}
		}

		// Token: 0x06005F09 RID: 24329 RVA: 0x00205918 File Offset: 0x00203B18
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1370424, RefRangeEnd = 1370433, XrefRangeStart = 1370407, XrefRangeEnd = 1370424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadAllText(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005F0A RID: 24330 RVA: 0x0020596C File Offset: 0x00203B6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370456, RefRangeEnd = 1370457, XrefRangeStart = 1370433, XrefRangeEnd = 1370456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadAllText(string path, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x002059D8 File Offset: 0x00203BD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1370467, RefRangeEnd = 1370469, XrefRangeStart = 1370457, XrefRangeEnd = 1370467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InternalReadAllText(string path, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_InternalReadAllText_Private_Static_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005F0C RID: 24332 RVA: 0x00205A44 File Offset: 0x00203C44
		[CallerCount(92)]
		[CachedScanResults(RefRangeStart = 1370486, RefRangeEnd = 1370578, XrefRangeStart = 1370469, XrefRangeEnd = 1370486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteAllText(string path, string contents)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(contents);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_WriteAllText_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F0D RID: 24333 RVA: 0x00205AA8 File Offset: 0x00203CA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370588, RefRangeEnd = 1370589, XrefRangeStart = 1370578, XrefRangeEnd = 1370588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteAllText(string path, string contents, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(contents);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_WriteAllText_Public_Static_Void_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F0E RID: 24334 RVA: 0x00205B24 File Offset: 0x00203D24
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1370607, RefRangeEnd = 1370619, XrefRangeStart = 1370589, XrefRangeEnd = 1370607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ReadAllBytes(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06005F0F RID: 24335 RVA: 0x00205B84 File Offset: 0x00203D84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370668, RefRangeEnd = 1370669, XrefRangeStart = 1370619, XrefRangeEnd = 1370668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ReadAllBytesUnknownLength(FileStream fs)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_ReadAllBytesUnknownLength_Private_Static_Il2CppStructArray_1_Byte_FileStream_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x00205BE4 File Offset: 0x00203DE4
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1370693, RefRangeEnd = 1370719, XrefRangeStart = 1370669, XrefRangeEnd = 1370693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteAllBytes(string path, Il2CppStructArray<byte> bytes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_WriteAllBytes_Public_Static_Void_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F11 RID: 24337 RVA: 0x00205C48 File Offset: 0x00203E48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370729, RefRangeEnd = 1370730, XrefRangeStart = 1370719, XrefRangeEnd = 1370729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalWriteAllBytes(string path, Il2CppStructArray<byte> bytes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_InternalWriteAllBytes_Private_Static_Void_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F12 RID: 24338 RVA: 0x00205CAC File Offset: 0x00203EAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370753, RefRangeEnd = 1370754, XrefRangeStart = 1370730, XrefRangeEnd = 1370753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray ReadAllLines(string path, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005F13 RID: 24339 RVA: 0x00205D24 File Offset: 0x00203F24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370778, RefRangeEnd = 1370779, XrefRangeStart = 1370754, XrefRangeEnd = 1370778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray InternalReadAllLines(string path, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_InternalReadAllLines_Private_Static_Il2CppStringArray_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x00205D9C File Offset: 0x00203F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370814, RefRangeEnd = 1370815, XrefRangeStart = 1370779, XrefRangeEnd = 1370814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteAllLines(string path, Il2CppStringArray contents, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contents);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_WriteAllLines_Public_Static_Void_String_Il2CppStringArray_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x00205E18 File Offset: 0x00204018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370814, RefRangeEnd = 1370815, XrefRangeStart = 1370814, XrefRangeEnd = 1370815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteAllLines(string path, IEnumerable<string> contents, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contents);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_WriteAllLines_Public_Static_Void_String_IEnumerable_1_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x00205E94 File Offset: 0x00204094
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1370838, RefRangeEnd = 1370840, XrefRangeStart = 1370815, XrefRangeEnd = 1370838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalWriteAllLines(TextWriter writer, IEnumerable<string> contents)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contents);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_InternalWriteAllLines_Private_Static_Void_TextWriter_IEnumerable_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x00205EF8 File Offset: 0x002040F8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1370887, RefRangeEnd = 1370900, XrefRangeStart = 1370840, XrefRangeEnd = 1370887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Move(string sourceFileName, string destFileName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFileName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(File.NativeMethodInfoPtr_Move_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x00205F5C File Offset: 0x0020415C
		// Note: this type is marked as 'beforefieldinit'.
		static File()
		{
			Il2CppClassPointerStore<File>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "File");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<File>.NativeClassPtr);
			File.NativeMethodInfoPtr_OpenText_Public_Static_StreamReader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676051);
			File.NativeMethodInfoPtr_CreateText_Public_Static_StreamWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676052);
			File.NativeMethodInfoPtr_Copy_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676053);
			File.NativeMethodInfoPtr_Copy_Public_Static_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676054);
			File.NativeMethodInfoPtr_Create_Public_Static_FileStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676055);
			File.NativeMethodInfoPtr_Create_Public_Static_FileStream_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676056);
			File.NativeMethodInfoPtr_Delete_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676057);
			File.NativeMethodInfoPtr_Exists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676058);
			File.NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676059);
			File.NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_FileAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676060);
			File.NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_FileAccess_FileShare_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676061);
			File.NativeMethodInfoPtr_GetCreationTimeUtc_Public_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676062);
			File.NativeMethodInfoPtr_OpenRead_Public_Static_FileStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676063);
			File.NativeMethodInfoPtr_OpenWrite_Public_Static_FileStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676064);
			File.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676065);
			File.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676066);
			File.NativeMethodInfoPtr_InternalReadAllText_Private_Static_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676067);
			File.NativeMethodInfoPtr_WriteAllText_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676068);
			File.NativeMethodInfoPtr_WriteAllText_Public_Static_Void_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676069);
			File.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676070);
			File.NativeMethodInfoPtr_ReadAllBytesUnknownLength_Private_Static_Il2CppStructArray_1_Byte_FileStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676071);
			File.NativeMethodInfoPtr_WriteAllBytes_Public_Static_Void_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676072);
			File.NativeMethodInfoPtr_InternalWriteAllBytes_Private_Static_Void_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676073);
			File.NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676074);
			File.NativeMethodInfoPtr_InternalReadAllLines_Private_Static_Il2CppStringArray_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676075);
			File.NativeMethodInfoPtr_WriteAllLines_Public_Static_Void_String_Il2CppStringArray_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676076);
			File.NativeMethodInfoPtr_WriteAllLines_Public_Static_Void_String_IEnumerable_1_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676077);
			File.NativeMethodInfoPtr_InternalWriteAllLines_Private_Static_Void_TextWriter_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676078);
			File.NativeMethodInfoPtr_Move_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<File>.NativeClassPtr, 100676079);
		}

		// Token: 0x06005F19 RID: 24345 RVA: 0x0000215C File Offset: 0x0000035C
		public File(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004F16 RID: 20246
		private static readonly IntPtr NativeMethodInfoPtr_OpenText_Public_Static_StreamReader_String_0;

		// Token: 0x04004F17 RID: 20247
		private static readonly IntPtr NativeMethodInfoPtr_CreateText_Public_Static_StreamWriter_String_0;

		// Token: 0x04004F18 RID: 20248
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_String_String_0;

		// Token: 0x04004F19 RID: 20249
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_String_String_Boolean_0;

		// Token: 0x04004F1A RID: 20250
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_FileStream_String_0;

		// Token: 0x04004F1B RID: 20251
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_FileStream_String_Int32_0;

		// Token: 0x04004F1C RID: 20252
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Static_Void_String_0;

		// Token: 0x04004F1D RID: 20253
		private static readonly IntPtr NativeMethodInfoPtr_Exists_Public_Static_Boolean_String_0;

		// Token: 0x04004F1E RID: 20254
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_0;

		// Token: 0x04004F1F RID: 20255
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_FileAccess_0;

		// Token: 0x04004F20 RID: 20256
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Static_FileStream_String_FileMode_FileAccess_FileShare_0;

		// Token: 0x04004F21 RID: 20257
		private static readonly IntPtr NativeMethodInfoPtr_GetCreationTimeUtc_Public_Static_DateTime_String_0;

		// Token: 0x04004F22 RID: 20258
		private static readonly IntPtr NativeMethodInfoPtr_OpenRead_Public_Static_FileStream_String_0;

		// Token: 0x04004F23 RID: 20259
		private static readonly IntPtr NativeMethodInfoPtr_OpenWrite_Public_Static_FileStream_String_0;

		// Token: 0x04004F24 RID: 20260
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_0;

		// Token: 0x04004F25 RID: 20261
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_Encoding_0;

		// Token: 0x04004F26 RID: 20262
		private static readonly IntPtr NativeMethodInfoPtr_InternalReadAllText_Private_Static_String_String_Encoding_0;

		// Token: 0x04004F27 RID: 20263
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllText_Public_Static_Void_String_String_0;

		// Token: 0x04004F28 RID: 20264
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllText_Public_Static_Void_String_String_Encoding_0;

		// Token: 0x04004F29 RID: 20265
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04004F2A RID: 20266
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllBytesUnknownLength_Private_Static_Il2CppStructArray_1_Byte_FileStream_0;

		// Token: 0x04004F2B RID: 20267
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllBytes_Public_Static_Void_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04004F2C RID: 20268
		private static readonly IntPtr NativeMethodInfoPtr_InternalWriteAllBytes_Private_Static_Void_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04004F2D RID: 20269
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_Encoding_0;

		// Token: 0x04004F2E RID: 20270
		private static readonly IntPtr NativeMethodInfoPtr_InternalReadAllLines_Private_Static_Il2CppStringArray_String_Encoding_0;

		// Token: 0x04004F2F RID: 20271
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllLines_Public_Static_Void_String_Il2CppStringArray_Encoding_0;

		// Token: 0x04004F30 RID: 20272
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllLines_Public_Static_Void_String_IEnumerable_1_String_Encoding_0;

		// Token: 0x04004F31 RID: 20273
		private static readonly IntPtr NativeMethodInfoPtr_InternalWriteAllLines_Private_Static_Void_TextWriter_IEnumerable_1_String_0;

		// Token: 0x04004F32 RID: 20274
		private static readonly IntPtr NativeMethodInfoPtr_Move_Public_Static_Void_String_String_0;
	}
}
