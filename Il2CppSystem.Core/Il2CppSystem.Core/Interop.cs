using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Threading;

// Token: 0x02000002 RID: 2
public static class Interop : Object
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	// Note: this type is marked as 'beforefieldinit'.
	static Interop()
	{
		Il2CppClassPointerStore<global::Interop>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "", "Interop");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::Interop>.NativeClassPtr);
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00002075 File Offset: 0x00000275
	public Interop(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x02000003 RID: 3
	[ObfuscatedName("Interop/BOOL")]
	public enum EnumNInternalSealedvaFATR3vUnique
	{
		// Token: 0x04000002 RID: 2
		EnumValue0,
		// Token: 0x04000003 RID: 3
		EnumValue1
	}

	// Token: 0x02000004 RID: 4
	public static class Advapi32 : Object
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847369, RefRangeEnd = 847370, XrefRangeStart = 847365, XrefRangeEnd = 847369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ImpersonateNamedPipeClient(SafePipeHandle hNamedPipe)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hNamedPipe);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Advapi32.NativeMethodInfoPtr_ImpersonateNamedPipeClient_Internal_Static_Boolean_SafePipeHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020D8 File Offset: 0x000002D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847373, RefRangeEnd = 847374, XrefRangeStart = 847370, XrefRangeEnd = 847373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RevertToSelf()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Advapi32.NativeMethodInfoPtr_RevertToSelf_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000211C File Offset: 0x0000031C
		// Note: this type is marked as 'beforefieldinit'.
		static Advapi32()
		{
			Il2CppClassPointerStore<global::Interop.Advapi32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::Interop>.NativeClassPtr, "Advapi32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::Interop.Advapi32>.NativeClassPtr);
			global::Interop.Advapi32.NativeMethodInfoPtr_ImpersonateNamedPipeClient_Internal_Static_Boolean_SafePipeHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Advapi32>.NativeClassPtr, 100663297);
			global::Interop.Advapi32.NativeMethodInfoPtr_RevertToSelf_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Advapi32>.NativeClassPtr, 100663298);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002075 File Offset: 0x00000275
		public Advapi32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_ImpersonateNamedPipeClient_Internal_Static_Boolean_SafePipeHandle_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_RevertToSelf_Internal_Static_Boolean_0;
	}

	// Token: 0x02000005 RID: 5
	public class Kernel32 : Object
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002170 File Offset: 0x00000370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847378, RefRangeEnd = 847379, XrefRangeStart = 847374, XrefRangeEnd = 847378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CancelIoEx(SafeHandle handle, NativeOverlapped* lpOverlapped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpOverlapped);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_CancelIoEx_Internal_Static_Boolean_SafeHandle_ptr_NativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E0 File Offset: 0x000003E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847379, XrefRangeEnd = 847382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CloseHandle(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002234 File Offset: 0x00000434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847386, RefRangeEnd = 847387, XrefRangeStart = 847382, XrefRangeEnd = 847386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ConnectNamedPipe(SafePipeHandle handle, NativeOverlapped* overlapped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_ConnectNamedPipe_Internal_Static_Boolean_SafePipeHandle_ptr_NativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022A4 File Offset: 0x000004A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847391, RefRangeEnd = 847392, XrefRangeStart = 847387, XrefRangeEnd = 847391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ConnectNamedPipe(SafePipeHandle handle, IntPtr overlapped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapped;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_ConnectNamedPipe_Internal_Static_Boolean_SafePipeHandle_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002310 File Offset: 0x00000510
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847400, RefRangeEnd = 847401, XrefRangeStart = 847392, XrefRangeEnd = 847400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafePipeHandle CreateNamedPipe(string pipeName, int openMode, int pipeMode, int maxInstances, int outBufferSize, int inBufferSize, int defaultTimeout, ref global::Interop.Kernel32.SECURITY_ATTRIBUTES securityAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pipeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref openMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pipeMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxInstances;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outBufferSize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inBufferSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultTimeout;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &securityAttributes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_CreateNamedPipe_Internal_Static_SafePipeHandle_String_Int32_Int32_Int32_Int32_Int32_Int32_byref_SECURITY_ATTRIBUTES_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafePipeHandle>(intPtr3) : null;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023F4 File Offset: 0x000005F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 847409, RefRangeEnd = 847411, XrefRangeStart = 847401, XrefRangeEnd = 847409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafePipeHandle CreateNamedPipeClient(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, ref global::Interop.Kernel32.SECURITY_ATTRIBUTES secAttrs, FileMode dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lpFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwDesiredAccess;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwShareMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &secAttrs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwCreationDisposition;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwFlagsAndAttributes;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hTemplateFile;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_CreateNamedPipeClient_Internal_Static_SafePipeHandle_String_Int32_FileShare_byref_SECURITY_ATTRIBUTES_FileMode_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafePipeHandle>(intPtr3) : null;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000024C8 File Offset: 0x000006C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847415, RefRangeEnd = 847416, XrefRangeStart = 847411, XrefRangeEnd = 847415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadFile(SafeHandle handle, byte* bytes, int numBytesToRead, out int numBytesRead, IntPtr mustBeZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytesToRead;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &numBytesRead;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mustBeZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_ReadFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_byref_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002574 File Offset: 0x00000774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847420, RefRangeEnd = 847421, XrefRangeStart = 847416, XrefRangeEnd = 847420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadFile(SafeHandle handle, byte* bytes, int numBytesToRead, IntPtr numBytesRead_mustBeZero, NativeOverlapped* overlapped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytesToRead;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytesRead_mustBeZero;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_ReadFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_IntPtr_ptr_NativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002624 File Offset: 0x00000824
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847424, RefRangeEnd = 847425, XrefRangeStart = 847421, XrefRangeEnd = 847424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool WaitNamedPipe(string name, int timeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_WaitNamedPipe_Internal_Static_Boolean_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002690 File Offset: 0x00000890
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847429, RefRangeEnd = 847430, XrefRangeStart = 847425, XrefRangeEnd = 847429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteFile(SafeHandle handle, byte* bytes, int numBytesToWrite, out int numBytesWritten, IntPtr mustBeZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytesToWrite;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &numBytesWritten;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mustBeZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_WriteFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_byref_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000273C File Offset: 0x0000093C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 847434, RefRangeEnd = 847435, XrefRangeStart = 847430, XrefRangeEnd = 847434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteFile(SafeHandle handle, byte* bytes, int numBytesToWrite, IntPtr numBytesWritten_mustBeZero, NativeOverlapped* lpOverlapped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytesToWrite;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytesWritten_mustBeZero;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpOverlapped);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::Interop.Kernel32.NativeMethodInfoPtr_WriteFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_IntPtr_ptr_NativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000027EC File Offset: 0x000009EC
		// Note: this type is marked as 'beforefieldinit'.
		static Kernel32()
		{
			Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::Interop>.NativeClassPtr, "Kernel32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr);
			global::Interop.Kernel32.NativeMethodInfoPtr_CancelIoEx_Internal_Static_Boolean_SafeHandle_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663299);
			global::Interop.Kernel32.NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663300);
			global::Interop.Kernel32.NativeMethodInfoPtr_ConnectNamedPipe_Internal_Static_Boolean_SafePipeHandle_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663301);
			global::Interop.Kernel32.NativeMethodInfoPtr_ConnectNamedPipe_Internal_Static_Boolean_SafePipeHandle_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663302);
			global::Interop.Kernel32.NativeMethodInfoPtr_CreateNamedPipe_Internal_Static_SafePipeHandle_String_Int32_Int32_Int32_Int32_Int32_Int32_byref_SECURITY_ATTRIBUTES_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663303);
			global::Interop.Kernel32.NativeMethodInfoPtr_CreateNamedPipeClient_Internal_Static_SafePipeHandle_String_Int32_FileShare_byref_SECURITY_ATTRIBUTES_FileMode_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663304);
			global::Interop.Kernel32.NativeMethodInfoPtr_ReadFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_byref_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663305);
			global::Interop.Kernel32.NativeMethodInfoPtr_ReadFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_IntPtr_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663306);
			global::Interop.Kernel32.NativeMethodInfoPtr_WaitNamedPipe_Internal_Static_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663307);
			global::Interop.Kernel32.NativeMethodInfoPtr_WriteFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_byref_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663308);
			global::Interop.Kernel32.NativeMethodInfoPtr_WriteFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_IntPtr_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, 100663309);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002075 File Offset: 0x00000275
		public Kernel32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_CancelIoEx_Internal_Static_Boolean_SafeHandle_ptr_NativeOverlapped_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_ConnectNamedPipe_Internal_Static_Boolean_SafePipeHandle_ptr_NativeOverlapped_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_ConnectNamedPipe_Internal_Static_Boolean_SafePipeHandle_IntPtr_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_CreateNamedPipe_Internal_Static_SafePipeHandle_String_Int32_Int32_Int32_Int32_Int32_Int32_byref_SECURITY_ATTRIBUTES_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_CreateNamedPipeClient_Internal_Static_SafePipeHandle_String_Int32_FileShare_byref_SECURITY_ATTRIBUTES_FileMode_Int32_IntPtr_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_ReadFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_byref_Int32_IntPtr_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_ReadFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_IntPtr_ptr_NativeOverlapped_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_WaitNamedPipe_Internal_Static_Boolean_String_Int32_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_WriteFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_byref_Int32_IntPtr_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_WriteFile_Internal_Static_Int32_SafeHandle_ptr_Byte_Int32_IntPtr_ptr_NativeOverlapped_0;

		// Token: 0x02000006 RID: 6
		[StructLayout(2)]
		public struct SECURITY_ATTRIBUTES
		{
			// Token: 0x06000014 RID: 20 RVA: 0x000028F4 File Offset: 0x00000AF4
			// Note: this type is marked as 'beforefieldinit'.
			static SECURITY_ATTRIBUTES()
			{
				Il2CppClassPointerStore<global::Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::Interop.Kernel32>.NativeClassPtr, "SECURITY_ATTRIBUTES");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr);
				global::Interop.Kernel32.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_nLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, "nLength");
				global::Interop.Kernel32.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_lpSecurityDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, "lpSecurityDescriptor");
				global::Interop.Kernel32.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_bInheritHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, "bInheritHandle");
			}

			// Token: 0x06000015 RID: 21 RVA: 0x0000295B File Offset: 0x00000B5B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, ref this));
			}

			// Token: 0x04000011 RID: 17
			private static readonly IntPtr NativeFieldInfoPtr_nLength;

			// Token: 0x04000012 RID: 18
			private static readonly IntPtr NativeFieldInfoPtr_lpSecurityDescriptor;

			// Token: 0x04000013 RID: 19
			private static readonly IntPtr NativeFieldInfoPtr_bInheritHandle;

			// Token: 0x04000014 RID: 20
			[FieldOffset(0)]
			public uint nLength;

			// Token: 0x04000015 RID: 21
			[FieldOffset(8)]
			public IntPtr lpSecurityDescriptor;

			// Token: 0x04000016 RID: 22
			[FieldOffset(16)]
			public global::Interop.EnumNInternalSealedvaFATR3vUnique bInheritHandle;
		}
	}
}
