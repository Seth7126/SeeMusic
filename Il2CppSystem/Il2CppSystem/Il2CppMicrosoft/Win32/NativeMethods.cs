using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppMicrosoft.Win32
{
	// Token: 0x020000A8 RID: 168
	public static class NativeMethods : Object
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x00022E80 File Offset: 0x00021080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566564, RefRangeEnd = 566565, XrefRangeStart = 566551, XrefRangeEnd = 566564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DuplicateHandle(HandleRef hSourceProcessHandle, SafeHandle hSourceHandle, HandleRef hTargetProcess, out SafeWaitHandle targetHandle, int dwDesiredAccess, bool bInheritHandle, int dwOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hSourceProcessHandle));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hSourceHandle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hTargetProcess));
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwDesiredAccess;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bInheritHandle;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwOptions;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_HandleRef_SafeHandle_HandleRef_byref_SafeWaitHandle_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			targetHandle = ((intPtr4 == 0) ? null : new SafeWaitHandle(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00022F7C File Offset: 0x0002117C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566574, RefRangeEnd = 566575, XrefRangeStart = 566565, XrefRangeEnd = 566574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DuplicateHandle(HandleRef hSourceProcessHandle, HandleRef hSourceHandle, HandleRef hTargetProcess, out SafeProcessHandle targetHandle, int dwDesiredAccess, bool bInheritHandle, int dwOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hSourceProcessHandle));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hSourceHandle));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hTargetProcess));
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwDesiredAccess;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bInheritHandle;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwOptions;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_HandleRef_HandleRef_HandleRef_byref_SafeProcessHandle_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			targetHandle = ((intPtr4 == 0) ? null : new SafeProcessHandle(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0002307C File Offset: 0x0002127C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 566576, RefRangeEnd = 566579, XrefRangeStart = 566575, XrefRangeEnd = 566576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetCurrentProcess()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetCurrentProcess_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000230C0 File Offset: 0x000212C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566579, XrefRangeEnd = 566580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetExitCodeProcess(IntPtr processHandle, out int exitCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &exitCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetExitCodeProcess_Public_Static_Boolean_IntPtr_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00023128 File Offset: 0x00021328
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 566585, RefRangeEnd = 566588, XrefRangeStart = 566580, XrefRangeEnd = 566585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetExitCodeProcess(SafeProcessHandle processHandle, out int exitCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &exitCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetExitCodeProcess_Public_Static_Boolean_SafeProcessHandle_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00023194 File Offset: 0x00021394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566588, XrefRangeEnd = 566589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TerminateProcess(IntPtr processHandle, int exitCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_TerminateProcess_Public_Static_Boolean_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000231FC File Offset: 0x000213FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 566594, RefRangeEnd = 566596, XrefRangeStart = 566589, XrefRangeEnd = 566594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TerminateProcess(SafeProcessHandle processHandle, int exitCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_TerminateProcess_Public_Static_Boolean_SafeProcessHandle_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00023268 File Offset: 0x00021468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566596, XrefRangeEnd = 566597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WaitForInputIdle(IntPtr handle, int milliseconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref milliseconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_WaitForInputIdle_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000232D0 File Offset: 0x000214D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566602, RefRangeEnd = 566603, XrefRangeStart = 566597, XrefRangeEnd = 566602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WaitForInputIdle(SafeProcessHandle handle, int milliseconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref milliseconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_WaitForInputIdle_Public_Static_Int32_SafeProcessHandle_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0002333C File Offset: 0x0002153C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566603, XrefRangeEnd = 566604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetProcessWorkingSetSize(IntPtr handle, out IntPtr min, out IntPtr max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetProcessWorkingSetSize_Public_Static_Boolean_IntPtr_byref_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x000233B8 File Offset: 0x000215B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 566609, RefRangeEnd = 566612, XrefRangeStart = 566604, XrefRangeEnd = 566609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetProcessWorkingSetSize(SafeProcessHandle handle, out IntPtr min, out IntPtr max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetProcessWorkingSetSize_Public_Static_Boolean_SafeProcessHandle_byref_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00023438 File Offset: 0x00021638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566612, XrefRangeEnd = 566613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetProcessWorkingSetSize(IntPtr handle, IntPtr min, IntPtr max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SetProcessWorkingSetSize_Public_Static_Boolean_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000234B4 File Offset: 0x000216B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566618, RefRangeEnd = 566619, XrefRangeStart = 566613, XrefRangeEnd = 566618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetProcessWorkingSetSize(SafeProcessHandle handle, IntPtr min, IntPtr max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SetProcessWorkingSetSize_Public_Static_Boolean_SafeProcessHandle_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00023534 File Offset: 0x00021734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566619, XrefRangeEnd = 566620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetProcessTimes(IntPtr handle, out long creation, out long exit, out long kernel, out long user)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &creation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &exit;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &kernel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &user;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetProcessTimes_Public_Static_Boolean_IntPtr_byref_Int64_byref_Int64_byref_Int64_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000235D8 File Offset: 0x000217D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566625, RefRangeEnd = 566626, XrefRangeStart = 566620, XrefRangeEnd = 566625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetProcessTimes(SafeProcessHandle handle, out long creation, out long exit, out long kernel, out long user)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &creation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &exit;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &kernel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &user;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetProcessTimes_Public_Static_Boolean_SafeProcessHandle_byref_Int64_byref_Int64_byref_Int64_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00023680 File Offset: 0x00021880
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 566627, RefRangeEnd = 566629, XrefRangeStart = 566626, XrefRangeEnd = 566627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCurrentProcessId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetCurrentProcessId_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000236C4 File Offset: 0x000218C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566629, XrefRangeEnd = 566630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPriorityClass(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetPriorityClass_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00023718 File Offset: 0x00021918
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566635, RefRangeEnd = 566636, XrefRangeStart = 566630, XrefRangeEnd = 566635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPriorityClass(SafeProcessHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetPriorityClass_Public_Static_Int32_SafeProcessHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00023770 File Offset: 0x00021970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566636, XrefRangeEnd = 566637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetPriorityClass(IntPtr handle, int priorityClass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref priorityClass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SetPriorityClass_Public_Static_Boolean_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x000237D8 File Offset: 0x000219D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566642, RefRangeEnd = 566643, XrefRangeStart = 566637, XrefRangeEnd = 566642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetPriorityClass(SafeProcessHandle handle, int priorityClass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref priorityClass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SetPriorityClass_Public_Static_Boolean_SafeProcessHandle_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00023844 File Offset: 0x00021A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566643, XrefRangeEnd = 566644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CloseProcess(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_CloseProcess_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00023898 File Offset: 0x00021A98
		// Note: this type is marked as 'beforefieldinit'.
		static NativeMethods()
		{
			Il2CppClassPointerStore<NativeMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Microsoft.Win32", "NativeMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr);
			NativeMethods.NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_HandleRef_SafeHandle_HandleRef_byref_SafeWaitHandle_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664107);
			NativeMethods.NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_HandleRef_HandleRef_HandleRef_byref_SafeProcessHandle_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664108);
			NativeMethods.NativeMethodInfoPtr_GetCurrentProcess_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664109);
			NativeMethods.NativeMethodInfoPtr_GetExitCodeProcess_Public_Static_Boolean_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664110);
			NativeMethods.NativeMethodInfoPtr_GetExitCodeProcess_Public_Static_Boolean_SafeProcessHandle_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664111);
			NativeMethods.NativeMethodInfoPtr_TerminateProcess_Public_Static_Boolean_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664112);
			NativeMethods.NativeMethodInfoPtr_TerminateProcess_Public_Static_Boolean_SafeProcessHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664113);
			NativeMethods.NativeMethodInfoPtr_WaitForInputIdle_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664114);
			NativeMethods.NativeMethodInfoPtr_WaitForInputIdle_Public_Static_Int32_SafeProcessHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664115);
			NativeMethods.NativeMethodInfoPtr_GetProcessWorkingSetSize_Public_Static_Boolean_IntPtr_byref_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664116);
			NativeMethods.NativeMethodInfoPtr_GetProcessWorkingSetSize_Public_Static_Boolean_SafeProcessHandle_byref_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664117);
			NativeMethods.NativeMethodInfoPtr_SetProcessWorkingSetSize_Public_Static_Boolean_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664118);
			NativeMethods.NativeMethodInfoPtr_SetProcessWorkingSetSize_Public_Static_Boolean_SafeProcessHandle_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664119);
			NativeMethods.NativeMethodInfoPtr_GetProcessTimes_Public_Static_Boolean_IntPtr_byref_Int64_byref_Int64_byref_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664120);
			NativeMethods.NativeMethodInfoPtr_GetProcessTimes_Public_Static_Boolean_SafeProcessHandle_byref_Int64_byref_Int64_byref_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664121);
			NativeMethods.NativeMethodInfoPtr_GetCurrentProcessId_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664122);
			NativeMethods.NativeMethodInfoPtr_GetPriorityClass_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664123);
			NativeMethods.NativeMethodInfoPtr_GetPriorityClass_Public_Static_Int32_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664124);
			NativeMethods.NativeMethodInfoPtr_SetPriorityClass_Public_Static_Boolean_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664125);
			NativeMethods.NativeMethodInfoPtr_SetPriorityClass_Public_Static_Boolean_SafeProcessHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664126);
			NativeMethods.NativeMethodInfoPtr_CloseProcess_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664127);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0000257C File Offset: 0x0000077C
		public NativeMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_HandleRef_SafeHandle_HandleRef_byref_SafeWaitHandle_Int32_Boolean_Int32_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_DuplicateHandle_Public_Static_Boolean_HandleRef_HandleRef_HandleRef_byref_SafeProcessHandle_Int32_Boolean_Int32_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentProcess_Public_Static_IntPtr_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_GetExitCodeProcess_Public_Static_Boolean_IntPtr_byref_Int32_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_GetExitCodeProcess_Public_Static_Boolean_SafeProcessHandle_byref_Int32_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_TerminateProcess_Public_Static_Boolean_IntPtr_Int32_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_TerminateProcess_Public_Static_Boolean_SafeProcessHandle_Int32_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_WaitForInputIdle_Public_Static_Int32_IntPtr_Int32_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_WaitForInputIdle_Public_Static_Int32_SafeProcessHandle_Int32_0;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessWorkingSetSize_Public_Static_Boolean_IntPtr_byref_IntPtr_byref_IntPtr_0;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessWorkingSetSize_Public_Static_Boolean_SafeProcessHandle_byref_IntPtr_byref_IntPtr_0;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_SetProcessWorkingSetSize_Public_Static_Boolean_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_SetProcessWorkingSetSize_Public_Static_Boolean_SafeProcessHandle_IntPtr_IntPtr_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessTimes_Public_Static_Boolean_IntPtr_byref_Int64_byref_Int64_byref_Int64_byref_Int64_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessTimes_Public_Static_Boolean_SafeProcessHandle_byref_Int64_byref_Int64_byref_Int64_byref_Int64_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentProcessId_Public_Static_Int32_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_GetPriorityClass_Public_Static_Int32_IntPtr_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_GetPriorityClass_Public_Static_Int32_SafeProcessHandle_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_SetPriorityClass_Public_Static_Boolean_IntPtr_Int32_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_SetPriorityClass_Public_Static_Boolean_SafeProcessHandle_Int32_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_CloseProcess_Public_Static_Boolean_IntPtr_0;
	}
}
