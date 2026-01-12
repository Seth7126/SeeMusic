using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.IO
{
	// Token: 0x020007A4 RID: 1956
	public static class MonoIO : Object
	{
		// Token: 0x06006207 RID: 25095 RVA: 0x00215D9C File Offset: 0x00213F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374383, XrefRangeEnd = 1374393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetException(MonoIOError error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_GetException_Public_Static_Exception_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06006208 RID: 25096 RVA: 0x00215DF8 File Offset: 0x00213FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374393, XrefRangeEnd = 1374425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetException(string path, MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_GetException_Public_Static_Exception_String_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06006209 RID: 25097 RVA: 0x00215E6C File Offset: 0x0021406C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1374426, RefRangeEnd = 1374427, XrefRangeStart = 1374425, XrefRangeEnd = 1374426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCurrentDirectory(out MonoIOError error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_GetCurrentDirectory_Public_Static_String_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600620A RID: 25098 RVA: 0x00215EBC File Offset: 0x002140BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374427, XrefRangeEnd = 1374428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoFileType GetFileType(IntPtr handle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_GetFileType_Private_Static_MonoFileType_IntPtr_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600620B RID: 25099 RVA: 0x00215F24 File Offset: 0x00214124
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1374436, RefRangeEnd = 1374438, XrefRangeStart = 1374428, XrefRangeEnd = 1374436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoFileType GetFileType(SafeHandle safeHandle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_GetFileType_Public_Static_MonoFileType_SafeHandle_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600620C RID: 25100 RVA: 0x00215F90 File Offset: 0x00214190
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1374439, RefRangeEnd = 1374440, XrefRangeStart = 1374438, XrefRangeEnd = 1374439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FindCloseFile(IntPtr hnd)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hnd;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_FindCloseFile_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600620D RID: 25101 RVA: 0x00215FE4 File Offset: 0x002141E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374440, XrefRangeEnd = 1374441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Open(char* filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref access;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref share;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Open_Private_Static_IntPtr_ptr_Char_FileMode_FileAccess_FileShare_FileOptions_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600620E RID: 25102 RVA: 0x0021609C File Offset: 0x0021429C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374441, XrefRangeEnd = 1374446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref access;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref share;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Open_Public_Static_IntPtr_String_FileMode_FileAccess_FileShare_FileOptions_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600620F RID: 25103 RVA: 0x00216154 File Offset: 0x00214354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374446, XrefRangeEnd = 1374447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Cancel_internal(IntPtr handle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Cancel_internal_Private_Static_Boolean_IntPtr_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006210 RID: 25104 RVA: 0x002161BC File Offset: 0x002143BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1374455, RefRangeEnd = 1374456, XrefRangeStart = 1374447, XrefRangeEnd = 1374455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Cancel(SafeHandle safeHandle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Cancel_Internal_Static_Boolean_SafeHandle_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006211 RID: 25105 RVA: 0x00216228 File Offset: 0x00214428
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1374457, RefRangeEnd = 1374462, XrefRangeStart = 1374456, XrefRangeEnd = 1374457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Close(IntPtr handle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Close_Public_Static_Boolean_IntPtr_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006212 RID: 25106 RVA: 0x00216290 File Offset: 0x00214490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374462, XrefRangeEnd = 1374463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Read(IntPtr handle, Il2CppStructArray<byte> dest, int dest_offset, int count, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest_offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Read_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006213 RID: 25107 RVA: 0x00216338 File Offset: 0x00214538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1374471, RefRangeEnd = 1374472, XrefRangeStart = 1374463, XrefRangeEnd = 1374471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Read(SafeHandle safeHandle, Il2CppStructArray<byte> dest, int dest_offset, int count, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest_offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Read_Public_Static_Int32_SafeHandle_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006214 RID: 25108 RVA: 0x002163E4 File Offset: 0x002145E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374472, XrefRangeEnd = 1374480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Write(IntPtr handle, [In] Il2CppStructArray<byte> src, int src_offset, int count, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref src_offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Write_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006215 RID: 25109 RVA: 0x0021648C File Offset: 0x0021468C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1374488, RefRangeEnd = 1374490, XrefRangeStart = 1374480, XrefRangeEnd = 1374488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Write(SafeHandle safeHandle, Il2CppStructArray<byte> src, int src_offset, int count, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref src_offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Write_Public_Static_Int32_SafeHandle_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006216 RID: 25110 RVA: 0x00216538 File Offset: 0x00214738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374490, XrefRangeEnd = 1374491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Seek(IntPtr handle, long offset, SeekOrigin origin, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Seek_Private_Static_Int64_IntPtr_Int64_SeekOrigin_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006217 RID: 25111 RVA: 0x002165C8 File Offset: 0x002147C8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1374499, RefRangeEnd = 1374504, XrefRangeStart = 1374491, XrefRangeEnd = 1374499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Seek(SafeHandle safeHandle, long offset, SeekOrigin origin, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_Seek_Public_Static_Int64_SafeHandle_Int64_SeekOrigin_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006218 RID: 25112 RVA: 0x0021665C File Offset: 0x0021485C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374504, XrefRangeEnd = 1374505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetLength(IntPtr handle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_GetLength_Private_Static_Int64_IntPtr_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006219 RID: 25113 RVA: 0x002166C4 File Offset: 0x002148C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1374513, RefRangeEnd = 1374514, XrefRangeStart = 1374505, XrefRangeEnd = 1374513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetLength(SafeHandle safeHandle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_GetLength_Public_Static_Int64_SafeHandle_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600621A RID: 25114 RVA: 0x00216730 File Offset: 0x00214930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374514, XrefRangeEnd = 1374515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetLength(IntPtr handle, long length, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_SetLength_Private_Static_Boolean_IntPtr_Int64_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600621B RID: 25115 RVA: 0x002167AC File Offset: 0x002149AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1374523, RefRangeEnd = 1374524, XrefRangeStart = 1374515, XrefRangeEnd = 1374523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetLength(SafeHandle safeHandle, long length, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_SetLength_Public_Static_Boolean_SafeHandle_Int64_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x0600621C RID: 25116 RVA: 0x0021682C File Offset: 0x00214A2C
		public unsafe static IntPtr ConsoleOutput
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1374525, RefRangeEnd = 1374528, XrefRangeStart = 1374524, XrefRangeEnd = 1374525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_get_ConsoleOutput_Public_Static_get_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x0600621D RID: 25117 RVA: 0x00216870 File Offset: 0x00214A70
		public unsafe static IntPtr ConsoleInput
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1374529, RefRangeEnd = 1374532, XrefRangeStart = 1374528, XrefRangeEnd = 1374529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_get_ConsoleInput_Public_Static_get_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x0600621E RID: 25118 RVA: 0x002168B4 File Offset: 0x00214AB4
		public unsafe static IntPtr ConsoleError
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1374533, RefRangeEnd = 1374535, XrefRangeStart = 1374532, XrefRangeEnd = 1374533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_get_ConsoleError_Public_Static_get_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600621F RID: 25119 RVA: 0x002168F8 File Offset: 0x00214AF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1374536, RefRangeEnd = 1374537, XrefRangeStart = 1374535, XrefRangeEnd = 1374536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreatePipe(out IntPtr read_handle, out IntPtr write_handle, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &read_handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &write_handle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_CreatePipe_Public_Static_Boolean_byref_IntPtr_byref_IntPtr_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006220 RID: 25120 RVA: 0x00216974 File Offset: 0x00214B74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1374538, RefRangeEnd = 1374541, XrefRangeStart = 1374537, XrefRangeEnd = 1374538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DuplicateHandle(IntPtr source_process_handle, IntPtr source_handle, IntPtr target_process_handle, out IntPtr target_handle, int access, int inherit, int options, out MonoIOError error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source_process_handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source_handle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target_process_handle;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &target_handle;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref access;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_IntPtr_IntPtr_IntPtr_byref_IntPtr_Int32_Int32_Int32_byref_MonoIOError_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x06006221 RID: 25121 RVA: 0x00216A50 File Offset: 0x00214C50
		public unsafe static char VolumeSeparatorChar
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374541, XrefRangeEnd = 1374542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_get_VolumeSeparatorChar_Public_Static_get_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x06006222 RID: 25122 RVA: 0x00216A94 File Offset: 0x00214C94
		public unsafe static char DirectorySeparatorChar
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374542, XrefRangeEnd = 1374543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_get_DirectorySeparatorChar_Public_Static_get_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x06006223 RID: 25123 RVA: 0x00216AD8 File Offset: 0x00214CD8
		public unsafe static char AltDirectorySeparatorChar
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374543, XrefRangeEnd = 1374544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_get_AltDirectorySeparatorChar_Public_Static_get_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x06006224 RID: 25124 RVA: 0x00216B1C File Offset: 0x00214D1C
		public unsafe static char PathSeparator
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374544, XrefRangeEnd = 1374545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_get_PathSeparator_Public_Static_get_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006225 RID: 25125 RVA: 0x00216B60 File Offset: 0x00214D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DumpHandles()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_DumpHandles_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006226 RID: 25126 RVA: 0x00216B94 File Offset: 0x00214D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374545, XrefRangeEnd = 1374546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RemapPath(string path, out string newPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MonoIO.NativeMethodInfoPtr_RemapPath_Public_Static_Boolean_String_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			newPath = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06006227 RID: 25127 RVA: 0x00216C14 File Offset: 0x00214E14
		// Note: this type is marked as 'beforefieldinit'.
		static MonoIO()
		{
			Il2CppClassPointerStore<MonoIO>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "MonoIO");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoIO>.NativeClassPtr);
			MonoIO.NativeFieldInfoPtr_InvalidHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, "InvalidHandle");
			MonoIO.NativeFieldInfoPtr_dump_handles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, "dump_handles");
			MonoIO.NativeMethodInfoPtr_GetException_Public_Static_Exception_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676447);
			MonoIO.NativeMethodInfoPtr_GetException_Public_Static_Exception_String_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676448);
			MonoIO.NativeMethodInfoPtr_GetCurrentDirectory_Public_Static_String_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676449);
			MonoIO.NativeMethodInfoPtr_GetFileType_Private_Static_MonoFileType_IntPtr_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676450);
			MonoIO.NativeMethodInfoPtr_GetFileType_Public_Static_MonoFileType_SafeHandle_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676451);
			MonoIO.NativeMethodInfoPtr_FindCloseFile_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676452);
			MonoIO.NativeMethodInfoPtr_Open_Private_Static_IntPtr_ptr_Char_FileMode_FileAccess_FileShare_FileOptions_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676453);
			MonoIO.NativeMethodInfoPtr_Open_Public_Static_IntPtr_String_FileMode_FileAccess_FileShare_FileOptions_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676454);
			MonoIO.NativeMethodInfoPtr_Cancel_internal_Private_Static_Boolean_IntPtr_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676455);
			MonoIO.NativeMethodInfoPtr_Cancel_Internal_Static_Boolean_SafeHandle_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676456);
			MonoIO.NativeMethodInfoPtr_Close_Public_Static_Boolean_IntPtr_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676457);
			MonoIO.NativeMethodInfoPtr_Read_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676458);
			MonoIO.NativeMethodInfoPtr_Read_Public_Static_Int32_SafeHandle_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676459);
			MonoIO.NativeMethodInfoPtr_Write_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676460);
			MonoIO.NativeMethodInfoPtr_Write_Public_Static_Int32_SafeHandle_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676461);
			MonoIO.NativeMethodInfoPtr_Seek_Private_Static_Int64_IntPtr_Int64_SeekOrigin_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676462);
			MonoIO.NativeMethodInfoPtr_Seek_Public_Static_Int64_SafeHandle_Int64_SeekOrigin_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676463);
			MonoIO.NativeMethodInfoPtr_GetLength_Private_Static_Int64_IntPtr_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676464);
			MonoIO.NativeMethodInfoPtr_GetLength_Public_Static_Int64_SafeHandle_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676465);
			MonoIO.NativeMethodInfoPtr_SetLength_Private_Static_Boolean_IntPtr_Int64_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676466);
			MonoIO.NativeMethodInfoPtr_SetLength_Public_Static_Boolean_SafeHandle_Int64_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676467);
			MonoIO.NativeMethodInfoPtr_get_ConsoleOutput_Public_Static_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676468);
			MonoIO.NativeMethodInfoPtr_get_ConsoleInput_Public_Static_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676469);
			MonoIO.NativeMethodInfoPtr_get_ConsoleError_Public_Static_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676470);
			MonoIO.NativeMethodInfoPtr_CreatePipe_Public_Static_Boolean_byref_IntPtr_byref_IntPtr_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676471);
			MonoIO.NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_IntPtr_IntPtr_IntPtr_byref_IntPtr_Int32_Int32_Int32_byref_MonoIOError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676472);
			MonoIO.NativeMethodInfoPtr_get_VolumeSeparatorChar_Public_Static_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676473);
			MonoIO.NativeMethodInfoPtr_get_DirectorySeparatorChar_Public_Static_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676474);
			MonoIO.NativeMethodInfoPtr_get_AltDirectorySeparatorChar_Public_Static_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676475);
			MonoIO.NativeMethodInfoPtr_get_PathSeparator_Public_Static_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676476);
			MonoIO.NativeMethodInfoPtr_DumpHandles_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676477);
			MonoIO.NativeMethodInfoPtr_RemapPath_Public_Static_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoIO>.NativeClassPtr, 100676478);
		}

		// Token: 0x06006228 RID: 25128 RVA: 0x0000215C File Offset: 0x0000035C
		public MonoIO(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x06006229 RID: 25129 RVA: 0x00216EEC File Offset: 0x002150EC
		// (set) Token: 0x0600622A RID: 25130 RVA: 0x00216F0A File Offset: 0x0021510A
		public unsafe static IntPtr InvalidHandle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoIO.NativeFieldInfoPtr_InvalidHandle, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoIO.NativeFieldInfoPtr_InvalidHandle, (void*)(&value));
			}
		}

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x0600622B RID: 25131 RVA: 0x00216F1C File Offset: 0x0021511C
		// (set) Token: 0x0600622C RID: 25132 RVA: 0x00216F3A File Offset: 0x0021513A
		public unsafe static bool dump_handles
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MonoIO.NativeFieldInfoPtr_dump_handles, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoIO.NativeFieldInfoPtr_dump_handles, (void*)(&value));
			}
		}

		// Token: 0x0400515F RID: 20831
		private static readonly IntPtr NativeFieldInfoPtr_InvalidHandle;

		// Token: 0x04005160 RID: 20832
		private static readonly IntPtr NativeFieldInfoPtr_dump_handles;

		// Token: 0x04005161 RID: 20833
		private static readonly IntPtr NativeMethodInfoPtr_GetException_Public_Static_Exception_MonoIOError_0;

		// Token: 0x04005162 RID: 20834
		private static readonly IntPtr NativeMethodInfoPtr_GetException_Public_Static_Exception_String_MonoIOError_0;

		// Token: 0x04005163 RID: 20835
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentDirectory_Public_Static_String_byref_MonoIOError_0;

		// Token: 0x04005164 RID: 20836
		private static readonly IntPtr NativeMethodInfoPtr_GetFileType_Private_Static_MonoFileType_IntPtr_byref_MonoIOError_0;

		// Token: 0x04005165 RID: 20837
		private static readonly IntPtr NativeMethodInfoPtr_GetFileType_Public_Static_MonoFileType_SafeHandle_byref_MonoIOError_0;

		// Token: 0x04005166 RID: 20838
		private static readonly IntPtr NativeMethodInfoPtr_FindCloseFile_Public_Static_Boolean_IntPtr_0;

		// Token: 0x04005167 RID: 20839
		private static readonly IntPtr NativeMethodInfoPtr_Open_Private_Static_IntPtr_ptr_Char_FileMode_FileAccess_FileShare_FileOptions_byref_MonoIOError_0;

		// Token: 0x04005168 RID: 20840
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Static_IntPtr_String_FileMode_FileAccess_FileShare_FileOptions_byref_MonoIOError_0;

		// Token: 0x04005169 RID: 20841
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_internal_Private_Static_Boolean_IntPtr_byref_MonoIOError_0;

		// Token: 0x0400516A RID: 20842
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_Internal_Static_Boolean_SafeHandle_byref_MonoIOError_0;

		// Token: 0x0400516B RID: 20843
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Static_Boolean_IntPtr_byref_MonoIOError_0;

		// Token: 0x0400516C RID: 20844
		private static readonly IntPtr NativeMethodInfoPtr_Read_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0;

		// Token: 0x0400516D RID: 20845
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_Int32_SafeHandle_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0;

		// Token: 0x0400516E RID: 20846
		private static readonly IntPtr NativeMethodInfoPtr_Write_Private_Static_Int32_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0;

		// Token: 0x0400516F RID: 20847
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Int32_SafeHandle_Il2CppStructArray_1_Byte_Int32_Int32_byref_MonoIOError_0;

		// Token: 0x04005170 RID: 20848
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Private_Static_Int64_IntPtr_Int64_SeekOrigin_byref_MonoIOError_0;

		// Token: 0x04005171 RID: 20849
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Static_Int64_SafeHandle_Int64_SeekOrigin_byref_MonoIOError_0;

		// Token: 0x04005172 RID: 20850
		private static readonly IntPtr NativeMethodInfoPtr_GetLength_Private_Static_Int64_IntPtr_byref_MonoIOError_0;

		// Token: 0x04005173 RID: 20851
		private static readonly IntPtr NativeMethodInfoPtr_GetLength_Public_Static_Int64_SafeHandle_byref_MonoIOError_0;

		// Token: 0x04005174 RID: 20852
		private static readonly IntPtr NativeMethodInfoPtr_SetLength_Private_Static_Boolean_IntPtr_Int64_byref_MonoIOError_0;

		// Token: 0x04005175 RID: 20853
		private static readonly IntPtr NativeMethodInfoPtr_SetLength_Public_Static_Boolean_SafeHandle_Int64_byref_MonoIOError_0;

		// Token: 0x04005176 RID: 20854
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsoleOutput_Public_Static_get_IntPtr_0;

		// Token: 0x04005177 RID: 20855
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsoleInput_Public_Static_get_IntPtr_0;

		// Token: 0x04005178 RID: 20856
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsoleError_Public_Static_get_IntPtr_0;

		// Token: 0x04005179 RID: 20857
		private static readonly IntPtr NativeMethodInfoPtr_CreatePipe_Public_Static_Boolean_byref_IntPtr_byref_IntPtr_byref_MonoIOError_0;

		// Token: 0x0400517A RID: 20858
		private static readonly IntPtr NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_IntPtr_IntPtr_IntPtr_byref_IntPtr_Int32_Int32_Int32_byref_MonoIOError_0;

		// Token: 0x0400517B RID: 20859
		private static readonly IntPtr NativeMethodInfoPtr_get_VolumeSeparatorChar_Public_Static_get_Char_0;

		// Token: 0x0400517C RID: 20860
		private static readonly IntPtr NativeMethodInfoPtr_get_DirectorySeparatorChar_Public_Static_get_Char_0;

		// Token: 0x0400517D RID: 20861
		private static readonly IntPtr NativeMethodInfoPtr_get_AltDirectorySeparatorChar_Public_Static_get_Char_0;

		// Token: 0x0400517E RID: 20862
		private static readonly IntPtr NativeMethodInfoPtr_get_PathSeparator_Public_Static_get_Char_0;

		// Token: 0x0400517F RID: 20863
		private static readonly IntPtr NativeMethodInfoPtr_DumpHandles_Private_Static_Void_0;

		// Token: 0x04005180 RID: 20864
		private static readonly IntPtr NativeMethodInfoPtr_RemapPath_Public_Static_Boolean_String_byref_String_0;
	}
}
