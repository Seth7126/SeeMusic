using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.ConstrainedExecution;

namespace Il2CppSystem.IO.Enumeration
{
	// Token: 0x020007AF RID: 1967
	public class FileSystemEnumerator<TResult> : CriticalFinalizerObject
	{
		// Token: 0x060062A3 RID: 25251 RVA: 0x00219608 File Offset: 0x00217808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376111, XrefRangeEnd = 1376116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetDataUWP()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_GetDataUWP_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062A4 RID: 25252 RVA: 0x00219658 File Offset: 0x00217858
		[CallerCount(0)]
		public unsafe IntPtr CreateRelativeDirectoryHandleUWP(ReadOnlySpan<char> relativePath, string fullPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(relativePath));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CreateRelativeDirectoryHandleUWP_Private_IntPtr_ReadOnlySpan_1_Char_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062A5 RID: 25253 RVA: 0x002196DC File Offset: 0x002178DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376116, XrefRangeEnd = 1376156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileSystemEnumerator(string directory, EnumerationOptions options = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr__ctor_Public_Void_String_EnumerationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060062A6 RID: 25254 RVA: 0x00219758 File Offset: 0x00217958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376156, XrefRangeEnd = 1376162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseDirectoryHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CloseDirectoryHandle_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x0021979C File Offset: 0x0021799C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376162, XrefRangeEnd = 1376185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr CreateDirectoryHandle(string path, bool ignoreNotFound = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNotFound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CreateDirectoryHandle_Private_IntPtr_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062A8 RID: 25256 RVA: 0x00219818 File Offset: 0x00217A18
		[CallerCount(0)]
		public unsafe bool ContinueOnDirectoryError(int error, bool ignoreNotFound)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNotFound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ContinueOnDirectoryError_Private_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062A9 RID: 25257 RVA: 0x00219890 File Offset: 0x00217A90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376185, XrefRangeEnd = 1376232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062AA RID: 25258 RVA: 0x002198E0 File Offset: 0x00217AE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376232, XrefRangeEnd = 1376234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindNextEntry()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_FindNextEntry_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060062AB RID: 25259 RVA: 0x00219924 File Offset: 0x00217B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376234, XrefRangeEnd = 1376239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DequeueNextDirectory()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_DequeueNextDirectory_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062AC RID: 25260 RVA: 0x00219974 File Offset: 0x00217B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376239, XrefRangeEnd = 1376255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalDispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_InternalDispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060062AD RID: 25261 RVA: 0x002199C8 File Offset: 0x00217BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376255, XrefRangeEnd = 1376258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_GetData_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062AE RID: 25262 RVA: 0x00219A18 File Offset: 0x00217C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376258, XrefRangeEnd = 1376263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr CreateRelativeDirectoryHandle(ReadOnlySpan<char> relativePath, string fullPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(relativePath));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CreateRelativeDirectoryHandle_Private_IntPtr_ReadOnlySpan_1_Char_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060062AF RID: 25263 RVA: 0x00219A9C File Offset: 0x00217C9C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldIncludeEntry(ref FileSystemEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ShouldIncludeEntry_Protected_Virtual_New_Boolean_byref_FileSystemEntry_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060062B0 RID: 25264 RVA: 0x00219B10 File Offset: 0x00217D10
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldRecurseIntoEntry(ref FileSystemEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ShouldRecurseIntoEntry_Protected_Virtual_New_Boolean_byref_FileSystemEntry_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060062B1 RID: 25265 RVA: 0x00219B84 File Offset: 0x00217D84
		[CallerCount(0)]
		public unsafe virtual TResult TransformEntry(ref FileSystemEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemEnumerator<TResult>.NativeMethodInfoPtr_TransformEntry_Protected_Abstract_Virtual_New_TResult_byref_FileSystemEntry_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}
		}

		// Token: 0x060062B2 RID: 25266 RVA: 0x00219BF4 File Offset: 0x00217DF4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDirectoryFinished(ReadOnlySpan<char> directory)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(directory));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemEnumerator<TResult>.NativeMethodInfoPtr_OnDirectoryFinished_Protected_Virtual_New_Void_ReadOnlySpan_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060062B3 RID: 25267 RVA: 0x00219C60 File Offset: 0x00217E60
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ContinueOnError(int error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ContinueOnError_Protected_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x060062B4 RID: 25268 RVA: 0x00219CD0 File Offset: 0x00217ED0
		public unsafe virtual TResult Current
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}
		}

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x060062B5 RID: 25269 RVA: 0x00219D20 File Offset: 0x00217F20
		public unsafe virtual Object System.Collections.IEnumerator.Current
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060062B6 RID: 25270 RVA: 0x00219D78 File Offset: 0x00217F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376263, XrefRangeEnd = 1376266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DirectoryFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_DirectoryFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060062B7 RID: 25271 RVA: 0x00219DBC File Offset: 0x00217FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376266, XrefRangeEnd = 1376272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060062B8 RID: 25272 RVA: 0x00219E00 File Offset: 0x00218000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376272, XrefRangeEnd = 1376276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060062B9 RID: 25273 RVA: 0x00219E44 File Offset: 0x00218044
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060062BA RID: 25274 RVA: 0x00219EA4 File Offset: 0x002180A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376276, XrefRangeEnd = 1376279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060062BB RID: 25275 RVA: 0x00219EF4 File Offset: 0x002180F4
		// Note: this type is marked as 'beforefieldinit'.
		static FileSystemEnumerator()
		{
			Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO.Enumeration", "FileSystemEnumerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr);
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__originalRootDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_originalRootDirectory");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__rootDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_rootDirectory");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_options");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_lock");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__entry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_entry");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_current");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_buffer");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__bufferLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_bufferLength");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__directoryHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_directoryHandle");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__currentPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_currentPath");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__lastEntryFound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_lastEntryFound");
			FileSystemEnumerator<TResult>.NativeFieldInfoPtr__pending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, "_pending");
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_GetDataUWP_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676549);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CreateRelativeDirectoryHandleUWP_Private_IntPtr_ReadOnlySpan_1_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676550);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr__ctor_Public_Void_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676551);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CloseDirectoryHandle_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676552);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CreateDirectoryHandle_Private_IntPtr_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676553);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ContinueOnDirectoryError_Private_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676554);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676555);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_FindNextEntry_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676556);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_DequeueNextDirectory_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676557);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_InternalDispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676558);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_GetData_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676559);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_CreateRelativeDirectoryHandle_Private_IntPtr_ReadOnlySpan_1_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676560);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ShouldIncludeEntry_Protected_Virtual_New_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676561);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ShouldRecurseIntoEntry_Protected_Virtual_New_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676562);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_TransformEntry_Protected_Abstract_Virtual_New_TResult_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676563);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_OnDirectoryFinished_Protected_Virtual_New_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676564);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_ContinueOnError_Protected_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676565);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676566);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676567);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_DirectoryFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676568);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676569);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676570);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676571);
			FileSystemEnumerator<TResult>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerator<TResult>>.NativeClassPtr, 100676572);
		}

		// Token: 0x060062BC RID: 25276 RVA: 0x000474DC File Offset: 0x000456DC
		public FileSystemEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001902 RID: 6402
		// (get) Token: 0x060062BD RID: 25277 RVA: 0x0021A230 File Offset: 0x00218430
		// (set) Token: 0x060062BE RID: 25278 RVA: 0x0021A259 File Offset: 0x00218459
		public unsafe string _originalRootDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__originalRootDirectory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__originalRootDirectory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001903 RID: 6403
		// (get) Token: 0x060062BF RID: 25279 RVA: 0x0021A280 File Offset: 0x00218480
		// (set) Token: 0x060062C0 RID: 25280 RVA: 0x0021A2A9 File Offset: 0x002184A9
		public unsafe string _rootDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__rootDirectory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__rootDirectory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x060062C1 RID: 25281 RVA: 0x0021A2D0 File Offset: 0x002184D0
		// (set) Token: 0x060062C2 RID: 25282 RVA: 0x0021A304 File Offset: 0x00218504
		public unsafe EnumerationOptions _options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__options);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__options), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x060062C3 RID: 25283 RVA: 0x0021A32C File Offset: 0x0021852C
		// (set) Token: 0x060062C4 RID: 25284 RVA: 0x0021A360 File Offset: 0x00218560
		public unsafe Object _lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x060062C5 RID: 25285 RVA: 0x0021A388 File Offset: 0x00218588
		// (set) Token: 0x060062C6 RID: 25286 RVA: 0x0021A3BC File Offset: 0x002185BC
		public unsafe Interop.NtDll.FILE_FULL_DIR_INFORMATION* _entry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__entry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Interop.NtDll.FILE_FULL_DIR_INFORMATION*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__entry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x060062C7 RID: 25287 RVA: 0x0021A3E4 File Offset: 0x002185E4
		// (set) Token: 0x060062C8 RID: 25288 RVA: 0x0021A410 File Offset: 0x00218610
		public unsafe TResult _current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__current);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__current);
				Type typeFromHandle = typeof(TResult);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x060062C9 RID: 25289 RVA: 0x0021A4CC File Offset: 0x002186CC
		// (set) Token: 0x060062CA RID: 25290 RVA: 0x0021A4F4 File Offset: 0x002186F4
		public unsafe IntPtr _buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__buffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__buffer)) = value;
			}
		}

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x060062CB RID: 25291 RVA: 0x0021A518 File Offset: 0x00218718
		// (set) Token: 0x060062CC RID: 25292 RVA: 0x0021A540 File Offset: 0x00218740
		public unsafe int _bufferLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__bufferLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__bufferLength)) = value;
			}
		}

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x060062CD RID: 25293 RVA: 0x0021A564 File Offset: 0x00218764
		// (set) Token: 0x060062CE RID: 25294 RVA: 0x0021A58C File Offset: 0x0021878C
		public unsafe IntPtr _directoryHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__directoryHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__directoryHandle)) = value;
			}
		}

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x060062CF RID: 25295 RVA: 0x0021A5B0 File Offset: 0x002187B0
		// (set) Token: 0x060062D0 RID: 25296 RVA: 0x0021A5D9 File Offset: 0x002187D9
		public unsafe string _currentPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__currentPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__currentPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x060062D1 RID: 25297 RVA: 0x0021A600 File Offset: 0x00218800
		// (set) Token: 0x060062D2 RID: 25298 RVA: 0x0021A628 File Offset: 0x00218828
		public unsafe bool _lastEntryFound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__lastEntryFound);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__lastEntryFound)) = value;
			}
		}

		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x060062D3 RID: 25299 RVA: 0x0021A64C File Offset: 0x0021884C
		// (set) Token: 0x060062D4 RID: 25300 RVA: 0x0021A680 File Offset: 0x00218880
		public unsafe Queue<ValueTuple<IntPtr, string>> _pending
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__pending);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<ValueTuple<IntPtr, string>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerator<TResult>.NativeFieldInfoPtr__pending), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040051FB RID: 20987
		private static readonly IntPtr NativeFieldInfoPtr__originalRootDirectory;

		// Token: 0x040051FC RID: 20988
		private static readonly IntPtr NativeFieldInfoPtr__rootDirectory;

		// Token: 0x040051FD RID: 20989
		private static readonly IntPtr NativeFieldInfoPtr__options;

		// Token: 0x040051FE RID: 20990
		private static readonly IntPtr NativeFieldInfoPtr__lock;

		// Token: 0x040051FF RID: 20991
		private static readonly IntPtr NativeFieldInfoPtr__entry;

		// Token: 0x04005200 RID: 20992
		private static readonly IntPtr NativeFieldInfoPtr__current;

		// Token: 0x04005201 RID: 20993
		private static readonly IntPtr NativeFieldInfoPtr__buffer;

		// Token: 0x04005202 RID: 20994
		private static readonly IntPtr NativeFieldInfoPtr__bufferLength;

		// Token: 0x04005203 RID: 20995
		private static readonly IntPtr NativeFieldInfoPtr__directoryHandle;

		// Token: 0x04005204 RID: 20996
		private static readonly IntPtr NativeFieldInfoPtr__currentPath;

		// Token: 0x04005205 RID: 20997
		private static readonly IntPtr NativeFieldInfoPtr__lastEntryFound;

		// Token: 0x04005206 RID: 20998
		private static readonly IntPtr NativeFieldInfoPtr__pending;

		// Token: 0x04005207 RID: 20999
		private static readonly IntPtr NativeMethodInfoPtr_GetDataUWP_Private_Boolean_0;

		// Token: 0x04005208 RID: 21000
		private static readonly IntPtr NativeMethodInfoPtr_CreateRelativeDirectoryHandleUWP_Private_IntPtr_ReadOnlySpan_1_Char_String_0;

		// Token: 0x04005209 RID: 21001
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_EnumerationOptions_0;

		// Token: 0x0400520A RID: 21002
		private static readonly IntPtr NativeMethodInfoPtr_CloseDirectoryHandle_Private_Void_0;

		// Token: 0x0400520B RID: 21003
		private static readonly IntPtr NativeMethodInfoPtr_CreateDirectoryHandle_Private_IntPtr_String_Boolean_0;

		// Token: 0x0400520C RID: 21004
		private static readonly IntPtr NativeMethodInfoPtr_ContinueOnDirectoryError_Private_Boolean_Int32_Boolean_0;

		// Token: 0x0400520D RID: 21005
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400520E RID: 21006
		private static readonly IntPtr NativeMethodInfoPtr_FindNextEntry_Private_Void_0;

		// Token: 0x0400520F RID: 21007
		private static readonly IntPtr NativeMethodInfoPtr_DequeueNextDirectory_Private_Boolean_0;

		// Token: 0x04005210 RID: 21008
		private static readonly IntPtr NativeMethodInfoPtr_InternalDispose_Private_Void_Boolean_0;

		// Token: 0x04005211 RID: 21009
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Private_Boolean_0;

		// Token: 0x04005212 RID: 21010
		private static readonly IntPtr NativeMethodInfoPtr_CreateRelativeDirectoryHandle_Private_IntPtr_ReadOnlySpan_1_Char_String_0;

		// Token: 0x04005213 RID: 21011
		private static readonly IntPtr NativeMethodInfoPtr_ShouldIncludeEntry_Protected_Virtual_New_Boolean_byref_FileSystemEntry_0;

		// Token: 0x04005214 RID: 21012
		private static readonly IntPtr NativeMethodInfoPtr_ShouldRecurseIntoEntry_Protected_Virtual_New_Boolean_byref_FileSystemEntry_0;

		// Token: 0x04005215 RID: 21013
		private static readonly IntPtr NativeMethodInfoPtr_TransformEntry_Protected_Abstract_Virtual_New_TResult_byref_FileSystemEntry_0;

		// Token: 0x04005216 RID: 21014
		private static readonly IntPtr NativeMethodInfoPtr_OnDirectoryFinished_Protected_Virtual_New_Void_ReadOnlySpan_1_Char_0;

		// Token: 0x04005217 RID: 21015
		private static readonly IntPtr NativeMethodInfoPtr_ContinueOnError_Protected_Virtual_New_Boolean_Int32_0;

		// Token: 0x04005218 RID: 21016
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_TResult_0;

		// Token: 0x04005219 RID: 21017
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400521A RID: 21018
		private static readonly IntPtr NativeMethodInfoPtr_DirectoryFinished_Private_Void_0;

		// Token: 0x0400521B RID: 21019
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400521C RID: 21020
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400521D RID: 21021
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400521E RID: 21022
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
	}
}
