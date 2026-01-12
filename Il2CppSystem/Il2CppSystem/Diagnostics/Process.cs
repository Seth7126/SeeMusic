using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.IO;
using Il2CppSystem.Security;
using Il2CppSystem.Text;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000119 RID: 281
	public class Process : Component
	{
		// Token: 0x06000FB7 RID: 4023 RVA: 0x00051964 File Offset: 0x0004FB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581898, XrefRangeEnd = 581902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OutputDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_add_OutputDataReceived_Public_add_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x000519C0 File Offset: 0x0004FBC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581902, XrefRangeEnd = 581906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OutputDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_remove_OutputDataReceived_Public_rem_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00051A1C File Offset: 0x0004FC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581906, XrefRangeEnd = 581910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ErrorDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_add_ErrorDataReceived_Public_add_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00051A78 File Offset: 0x0004FC78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581910, XrefRangeEnd = 581914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ErrorDataReceived(DataReceivedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_remove_ErrorDataReceived_Public_rem_Void_DataReceivedEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00051AD4 File Offset: 0x0004FCD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 581922, RefRangeEnd = 581923, XrefRangeStart = 581914, XrefRangeEnd = 581922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Process()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Process>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00051B20 File Offset: 0x0004FD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581923, XrefRangeEnd = 581928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Process(string machineName, bool isRemoteMachine, int processId, ProcessInfo processInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Process>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(machineName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRemoteMachine;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref processId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(processInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr__ctor_Private_Void_String_Boolean_Int32_ProcessInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00051BC0 File Offset: 0x0004FDC0
		public unsafe bool Associated
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_Associated_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x00051C10 File Offset: 0x0004FE10
		public unsafe int ExitCode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581928, XrefRangeEnd = 581940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_ExitCode_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00051C60 File Offset: 0x0004FE60
		public unsafe bool HasExited
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 581957, RefRangeEnd = 581962, XrefRangeStart = 581940, XrefRangeEnd = 581957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_HasExited_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00051CB0 File Offset: 0x0004FEB0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 581972, RefRangeEnd = 581977, XrefRangeStart = 581962, XrefRangeEnd = 581972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessThreadTimes GetProcessTimes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessTimes_Private_ProcessThreadTimes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProcessThreadTimes>(intPtr3) : null;
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x00051D08 File Offset: 0x0004FF08
		public unsafe DateTime ExitTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581977, XrefRangeEnd = 581983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x00051D58 File Offset: 0x0004FF58
		public unsafe IntPtr Handle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581983, XrefRangeEnd = 581985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x00051DA8 File Offset: 0x0004FFA8
		public unsafe SafeProcessHandle SafeHandle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581985, XrefRangeEnd = 581987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_SafeHandle_Public_get_SafeProcessHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeProcessHandle>(intPtr3) : null;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x00051E00 File Offset: 0x00050000
		public unsafe int Id
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 581988, RefRangeEnd = 581989, XrefRangeStart = 581987, XrefRangeEnd = 581988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_Id_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x00051E50 File Offset: 0x00050050
		public unsafe string MachineName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581989, XrefRangeEnd = 581990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_MachineName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00051E9C File Offset: 0x0005009C
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x00051EEC File Offset: 0x000500EC
		public unsafe IntPtr MaxWorkingSet
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581990, XrefRangeEnd = 581991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_MaxWorkingSet_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581991, XrefRangeEnd = 581995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_MaxWorkingSet_Public_set_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x00051F40 File Offset: 0x00050140
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x00051F90 File Offset: 0x00050190
		public unsafe IntPtr MinWorkingSet
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581995, XrefRangeEnd = 581996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_MinWorkingSet_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581996, XrefRangeEnd = 582000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_MinWorkingSet_Public_set_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00051FE4 File Offset: 0x000501E4
		public unsafe OperatingSystem OperatingSystem
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582000, XrefRangeEnd = 582002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_OperatingSystem_Private_get_OperatingSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OperatingSystem>(intPtr3) : null;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0005203C File Offset: 0x0005023C
		// (set) Token: 0x06000FCC RID: 4044 RVA: 0x0005208C File Offset: 0x0005028C
		public unsafe ProcessPriorityClass PriorityClass
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582002, XrefRangeEnd = 582007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PriorityClass_Public_get_ProcessPriorityClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582007, XrefRangeEnd = 582025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_PriorityClass_Public_set_Void_ProcessPriorityClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x000520E0 File Offset: 0x000502E0
		public unsafe TimeSpan PrivilegedProcessorTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582025, XrefRangeEnd = 582027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x00052130 File Offset: 0x00050330
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x00052188 File Offset: 0x00050388
		public unsafe ProcessStartInfo StartInfo
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 582037, RefRangeEnd = 582040, XrefRangeStart = 582027, XrefRangeEnd = 582037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_StartInfo_Public_get_ProcessStartInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProcessStartInfo>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582040, XrefRangeEnd = 582048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_StartInfo_Public_set_Void_ProcessStartInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x000521E4 File Offset: 0x000503E4
		public unsafe DateTime StartTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582048, XrefRangeEnd = 582055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x00052234 File Offset: 0x00050434
		// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x0005228C File Offset: 0x0005048C
		public unsafe ISynchronizeInvoke SynchronizingObject
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 582075, RefRangeEnd = 582084, XrefRangeStart = 582055, XrefRangeEnd = 582075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_SynchronizingObject_Public_get_ISynchronizeInvoke_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISynchronizeInvoke>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_SynchronizingObject_Public_set_Void_ISynchronizeInvoke_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x000522E8 File Offset: 0x000504E8
		public unsafe TimeSpan TotalProcessorTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582084, XrefRangeEnd = 582086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00052338 File Offset: 0x00050538
		public unsafe TimeSpan UserProcessorTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582086, XrefRangeEnd = 582088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x00052388 File Offset: 0x00050588
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x000523D8 File Offset: 0x000505D8
		public unsafe bool EnableRaisingEvents
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_EnableRaisingEvents_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 582089, RefRangeEnd = 582090, XrefRangeStart = 582088, XrefRangeEnd = 582089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_EnableRaisingEvents_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0005242C File Offset: 0x0005062C
		public unsafe StreamWriter StandardInput
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 582090, RefRangeEnd = 582092, XrefRangeStart = 582090, XrefRangeEnd = 582090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_StandardInput_Public_get_StreamWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr3) : null;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x00052484 File Offset: 0x00050684
		public unsafe StreamReader StandardOutput
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 582093, RefRangeEnd = 582095, XrefRangeStart = 582092, XrefRangeEnd = 582093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_StandardOutput_Public_get_StreamReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr3) : null;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x000524DC File Offset: 0x000506DC
		public unsafe StreamReader StandardError
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 582096, RefRangeEnd = 582098, XrefRangeStart = 582095, XrefRangeEnd = 582096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_StandardError_Public_get_StreamReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr3) : null;
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x00052534 File Offset: 0x00050734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582098, XrefRangeEnd = 582106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Exited(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_add_Exited_Public_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00052590 File Offset: 0x00050790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582106, XrefRangeEnd = 582114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Exited(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_remove_Exited_Public_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x000525EC File Offset: 0x000507EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582114, XrefRangeEnd = 582115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseProcessHandle(SafeProcessHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_ReleaseProcessHandle_Private_Void_SafeProcessHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00052648 File Offset: 0x00050848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582115, XrefRangeEnd = 582117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompletionCallback(Object context, bool wasSignaled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wasSignaled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_CompletionCallback_Private_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000526B4 File Offset: 0x000508B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582117, XrefRangeEnd = 582119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Process.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x00052714 File Offset: 0x00050914
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 582133, RefRangeEnd = 582136, XrefRangeStart = 582119, XrefRangeEnd = 582133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00052758 File Offset: 0x00050958
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 582137, RefRangeEnd = 582153, XrefRangeStart = 582136, XrefRangeEnd = 582137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureState(Process.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_EnsureState_Private_Void_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x000527AC File Offset: 0x000509AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 582172, RefRangeEnd = 582177, XrefRangeStart = 582153, XrefRangeEnd = 582172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureWatchingForExit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_EnsureWatchingForExit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x000527F0 File Offset: 0x000509F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 582183, RefRangeEnd = 582185, XrefRangeStart = 582177, XrefRangeEnd = 582183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureWorkingSetLimits()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_EnsureWorkingSetLimits_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00052834 File Offset: 0x00050A34
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnterDebugMode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_EnterDebugMode_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00052868 File Offset: 0x00050A68
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LeaveDebugMode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_LeaveDebugMode_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0005289C File Offset: 0x00050A9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582188, RefRangeEnd = 582189, XrefRangeStart = 582185, XrefRangeEnd = 582188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process GetProcessById(int processId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessById_Public_Static_Process_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
			}
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x000528F8 File Offset: 0x00050AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582189, XrefRangeEnd = 582192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Process> GetProcessesByName(string processName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(processName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessesByName_Public_Static_Il2CppReferenceArray_1_Process_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Process>>(intPtr3) : null;
			}
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00052958 File Offset: 0x00050B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582192, XrefRangeEnd = 582195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Process> GetProcesses()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcesses_Public_Static_Il2CppReferenceArray_1_Process_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Process>>(intPtr3) : null;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x000529A0 File Offset: 0x00050BA0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 582206, RefRangeEnd = 582210, XrefRangeStart = 582195, XrefRangeEnd = 582206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process GetCurrentProcess()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetCurrentProcess_Public_Static_Process_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x000529E8 File Offset: 0x00050BE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582233, RefRangeEnd = 582234, XrefRangeStart = 582210, XrefRangeEnd = 582233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnExited()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_OnExited_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x00052A2C File Offset: 0x00050C2C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 582252, RefRangeEnd = 582266, XrefRangeStart = 582234, XrefRangeEnd = 582252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeProcessHandle GetProcessHandle(int access, bool throwIfExited)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref access;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwIfExited;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessHandle_Private_SafeProcessHandle_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeProcessHandle>(intPtr3) : null;
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x00052AA8 File Offset: 0x00050CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582266, XrefRangeEnd = 582267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeProcessHandle GetProcessHandle(int access)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref access;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessHandle_Private_SafeProcessHandle_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeProcessHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00052B10 File Offset: 0x00050D10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582267, XrefRangeEnd = 582268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeProcessHandle OpenProcessHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_OpenProcessHandle_Private_SafeProcessHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeProcessHandle>(intPtr3) : null;
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x00052B68 File Offset: 0x00050D68
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 582271, RefRangeEnd = 582276, XrefRangeStart = 582268, XrefRangeEnd = 582271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeProcessHandle OpenProcessHandle(int access)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref access;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_OpenProcessHandle_Private_SafeProcessHandle_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeProcessHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x00052BD0 File Offset: 0x00050DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582276, XrefRangeEnd = 582278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Refresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Refresh_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x00052C14 File Offset: 0x00050E14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582280, RefRangeEnd = 582281, XrefRangeStart = 582278, XrefRangeEnd = 582280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProcessHandle(SafeProcessHandle processHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processHandle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_SetProcessHandle_Private_Void_SafeProcessHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00052C70 File Offset: 0x00050E70
		[CallerCount(0)]
		public unsafe void SetProcessId(int processId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_SetProcessId_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x00052CC4 File Offset: 0x00050EC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 582297, RefRangeEnd = 582299, XrefRangeStart = 582281, XrefRangeEnd = 582297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetWorkingSetLimits(Object newMin, Object newMax)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newMin);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newMax);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_SetWorkingSetLimits_Private_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00052D38 File Offset: 0x00050F38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582313, RefRangeEnd = 582314, XrefRangeStart = 582299, XrefRangeEnd = 582313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Start_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x00052D88 File Offset: 0x00050F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582314, XrefRangeEnd = 582324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process Start(string fileName, string userName, SecureString password, string domain)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(domain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_String_SecureString_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00052E30 File Offset: 0x00051030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582324, XrefRangeEnd = 582335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process Start(string fileName, string arguments, string userName, SecureString password, string domain)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(domain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_String_String_SecureString_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00052EF0 File Offset: 0x000510F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582335, XrefRangeEnd = 582342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process Start(string fileName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00052F50 File Offset: 0x00051150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582342, XrefRangeEnd = 582350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process Start(string fileName, string arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00052FC8 File Offset: 0x000511C8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 582378, RefRangeEnd = 582391, XrefRangeStart = 582350, XrefRangeEnd = 582378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process Start(ProcessStartInfo startInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Start_Public_Static_Process_ProcessStartInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x00053028 File Offset: 0x00051228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582391, XrefRangeEnd = 582396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Kill()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_Kill_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0005306C File Offset: 0x0005126C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 582403, RefRangeEnd = 582406, XrefRangeStart = 582396, XrefRangeEnd = 582403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopWatchingForExit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_StopWatchingForExit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x000530B0 File Offset: 0x000512B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582406, XrefRangeEnd = 582419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Process.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00053108 File Offset: 0x00051308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582432, RefRangeEnd = 582433, XrefRangeStart = 582419, XrefRangeEnd = 582432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WaitForExit(int milliseconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref milliseconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_WaitForExit_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0005316C File Offset: 0x0005136C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 582434, RefRangeEnd = 582445, XrefRangeStart = 582433, XrefRangeEnd = 582434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitForExit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_WaitForExit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x000531B0 File Offset: 0x000513B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582452, RefRangeEnd = 582453, XrefRangeStart = 582445, XrefRangeEnd = 582452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WaitForInputIdle(int milliseconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref milliseconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_WaitForInputIdle_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00053214 File Offset: 0x00051414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582453, XrefRangeEnd = 582454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WaitForInputIdle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_WaitForInputIdle_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00053264 File Offset: 0x00051464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582454, XrefRangeEnd = 582492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginOutputReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_BeginOutputReadLine_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x000532A8 File Offset: 0x000514A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582492, XrefRangeEnd = 582530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginErrorReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_BeginErrorReadLine_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x000532EC File Offset: 0x000514EC
		[CallerCount(0)]
		public unsafe void CancelOutputRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_CancelOutputRead_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00053330 File Offset: 0x00051530
		[CallerCount(0)]
		public unsafe void CancelErrorRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_CancelErrorRead_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00053374 File Offset: 0x00051574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582530, XrefRangeEnd = 582553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OutputReadNotifyUser(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_OutputReadNotifyUser_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x000533D0 File Offset: 0x000515D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582553, XrefRangeEnd = 582576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrorReadNotifyUser(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_ErrorReadNotifyUser_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0005342C File Offset: 0x0005162C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582576, XrefRangeEnd = 582582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Process(SafeProcessHandle handle, int id)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Process>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr__ctor_Private_Void_SafeProcessHandle_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x000534A4 File Offset: 0x000516A4
		public unsafe int BasePriority
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_BasePriority_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x000534F4 File Offset: 0x000516F4
		public unsafe int HandleCount
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_HandleCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x00053544 File Offset: 0x00051744
		public unsafe ProcessModule MainModule
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 582593, RefRangeEnd = 582594, XrefRangeStart = 582582, XrefRangeEnd = 582593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_MainModule_Public_get_ProcessModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProcessModule>(intPtr3) : null;
			}
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0005359C File Offset: 0x0005179C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582594, XrefRangeEnd = 582595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr MainWindowHandle_icall(int pid)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pid;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_MainWindowHandle_icall_Private_Static_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x000535F0 File Offset: 0x000517F0
		public unsafe IntPtr MainWindowHandle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582595, XrefRangeEnd = 582596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_MainWindowHandle_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x00053640 File Offset: 0x00051840
		public unsafe string MainWindowTitle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582596, XrefRangeEnd = 582598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_MainWindowTitle_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0005368C File Offset: 0x0005188C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582598, XrefRangeEnd = 582619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendArguments(StringBuilder stringBuilder, Collection<string> argumentList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_AppendArguments_Private_Static_Void_StringBuilder_Collection_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x000536F0 File Offset: 0x000518F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582619, XrefRangeEnd = 582620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<ProcessModule> GetModules_icall(IntPtr handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetModules_icall_Private_Il2CppReferenceArray_1_ProcessModule_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ProcessModule>>(intPtr3) : null;
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00053758 File Offset: 0x00051958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582625, RefRangeEnd = 582626, XrefRangeStart = 582620, XrefRangeEnd = 582625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<ProcessModule> GetModules_internal(SafeProcessHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetModules_internal_Private_Il2CppReferenceArray_1_ProcessModule_SafeProcessHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ProcessModule>>(intPtr3) : null;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x000537C8 File Offset: 0x000519C8
		public unsafe ProcessModuleCollection Modules
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 582637, RefRangeEnd = 582639, XrefRangeStart = 582626, XrefRangeEnd = 582637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_Modules_Public_get_ProcessModuleCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProcessModuleCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00053820 File Offset: 0x00051A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582639, XrefRangeEnd = 582640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetProcessData(int pid, int data_type, out int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data_type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessData_Private_Static_Int64_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0005389C File Offset: 0x00051A9C
		public unsafe int NonpagedSystemMemorySize
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_NonpagedSystemMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x000538EC File Offset: 0x00051AEC
		public unsafe int PagedMemorySize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582640, XrefRangeEnd = 582641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PagedMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0005393C File Offset: 0x00051B3C
		public unsafe int PagedSystemMemorySize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PagedSystemMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x0005398C File Offset: 0x00051B8C
		public unsafe int PeakPagedMemorySize
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PeakPagedMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x000539DC File Offset: 0x00051BDC
		public unsafe int PeakVirtualMemorySize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582641, XrefRangeEnd = 582642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PeakVirtualMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x00053A2C File Offset: 0x00051C2C
		public unsafe int PeakWorkingSet
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582642, XrefRangeEnd = 582643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PeakWorkingSet_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x00053A7C File Offset: 0x00051C7C
		public unsafe long NonpagedSystemMemorySize64
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_NonpagedSystemMemorySize64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00053ACC File Offset: 0x00051CCC
		public unsafe long PagedMemorySize64
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PagedMemorySize64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x00053B1C File Offset: 0x00051D1C
		public unsafe long PagedSystemMemorySize64
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PagedSystemMemorySize64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x00053B6C File Offset: 0x00051D6C
		public unsafe long PeakPagedMemorySize64
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PeakPagedMemorySize64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x00053BBC File Offset: 0x00051DBC
		public unsafe long PeakVirtualMemorySize64
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PeakVirtualMemorySize64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x00053C0C File Offset: 0x00051E0C
		public unsafe long PeakWorkingSet64
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PeakWorkingSet64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00053C5C File Offset: 0x00051E5C
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00053CAC File Offset: 0x00051EAC
		public unsafe bool PriorityBoostEnabled
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PriorityBoostEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_PriorityBoostEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00053D00 File Offset: 0x00051F00
		public unsafe int PrivateMemorySize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582643, XrefRangeEnd = 582644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PrivateMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x00053D50 File Offset: 0x00051F50
		public unsafe int SessionId
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_SessionId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x00053DA0 File Offset: 0x00051FA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582644, XrefRangeEnd = 582645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ProcessName_icall(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_ProcessName_icall_Private_Static_String_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x00053DF0 File Offset: 0x00051FF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582650, RefRangeEnd = 582651, XrefRangeStart = 582645, XrefRangeEnd = 582650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ProcessName_internal(SafeProcessHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_ProcessName_internal_Private_Static_String_SafeProcessHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00053E44 File Offset: 0x00052044
		public unsafe string ProcessName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 582668, RefRangeEnd = 582671, XrefRangeStart = 582651, XrefRangeEnd = 582668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_ProcessName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x00053E90 File Offset: 0x00052090
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x00053EE0 File Offset: 0x000520E0
		public unsafe IntPtr ProcessorAffinity
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582671, XrefRangeEnd = 582672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_ProcessorAffinity_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_set_ProcessorAffinity_Public_set_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x00053F34 File Offset: 0x00052134
		public unsafe bool Responding
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_Responding_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x00053F84 File Offset: 0x00052184
		public unsafe ProcessThreadCollection Threads
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582672, XrefRangeEnd = 582683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_Threads_Public_get_ProcessThreadCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProcessThreadCollection>(intPtr3) : null;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x00053FDC File Offset: 0x000521DC
		public unsafe int VirtualMemorySize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582683, XrefRangeEnd = 582684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_VirtualMemorySize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0005402C File Offset: 0x0005222C
		public unsafe int WorkingSet
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582684, XrefRangeEnd = 582685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_WorkingSet_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0005407C File Offset: 0x0005227C
		public unsafe long PrivateMemorySize64
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_PrivateMemorySize64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x000540CC File Offset: 0x000522CC
		public unsafe long VirtualMemorySize64
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_VirtualMemorySize64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x0005411C File Offset: 0x0005231C
		public unsafe long WorkingSet64
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_WorkingSet64_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0005416C File Offset: 0x0005236C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 582690, RefRangeEnd = 582692, XrefRangeStart = 582685, XrefRangeEnd = 582690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CloseMainWindow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_CloseMainWindow_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x000541BC File Offset: 0x000523BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582692, XrefRangeEnd = 582693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetProcess_internal(int pid)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pid;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcess_internal_Private_Static_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x00054210 File Offset: 0x00052410
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582715, RefRangeEnd = 582716, XrefRangeStart = 582693, XrefRangeEnd = 582715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Process GetProcessById(int processId, string machineName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(machineName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessById_Public_Static_Process_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Process>(intPtr3) : null;
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00054284 File Offset: 0x00052484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582735, RefRangeEnd = 582736, XrefRangeStart = 582716, XrefRangeEnd = 582735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Process> GetProcessesByName(string processName, string machineName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(processName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(machineName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcessesByName_Public_Static_Il2CppReferenceArray_1_Process_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Process>>(intPtr3) : null;
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x000542FC File Offset: 0x000524FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> GetProcesses_internal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcesses_internal_Private_Static_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00054344 File Offset: 0x00052544
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 582775, RefRangeEnd = 582777, XrefRangeStart = 582736, XrefRangeEnd = 582775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Process> GetProcesses(string machineName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(machineName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_GetProcesses_Public_Static_Il2CppReferenceArray_1_Process_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Process>>(intPtr3) : null;
			}
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x000543A4 File Offset: 0x000525A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582777, XrefRangeEnd = 582782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLocalMachine(string machineName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(machineName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_IsLocalMachine_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x000543FC File Offset: 0x000525FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShellExecuteEx_internal(ProcessStartInfo startInfo, ref Process.ProcInfo procInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(procInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_ShellExecuteEx_internal_Private_Static_Boolean_ProcessStartInfo_byref_ProcInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00054470 File Offset: 0x00052670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateProcess_internal(ProcessStartInfo startInfo, IntPtr stdin, IntPtr stdout, IntPtr stderr, ref Process.ProcInfo procInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stdin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stdout;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stderr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(procInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_CreateProcess_internal_Private_Static_Boolean_ProcessStartInfo_IntPtr_IntPtr_IntPtr_byref_ProcInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0005451C File Offset: 0x0005271C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 582797, RefRangeEnd = 582798, XrefRangeStart = 582782, XrefRangeEnd = 582797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartWithShellExecuteEx(ProcessStartInfo startInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_StartWithShellExecuteEx_Private_Boolean_ProcessStartInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x00054584 File Offset: 0x00052784
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 582815, RefRangeEnd = 582818, XrefRangeStart = 582798, XrefRangeEnd = 582815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreatePipe(out IntPtr read, out IntPtr write, bool writeDirection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &read;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &write;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeDirection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_CreatePipe_Private_Static_Void_byref_IntPtr_byref_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x000545F4 File Offset: 0x000527F4
		public unsafe static bool IsWindows
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582818, XrefRangeEnd = 582819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_get_IsWindows_Private_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x00054638 File Offset: 0x00052838
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 582963, RefRangeEnd = 582965, XrefRangeStart = 582819, XrefRangeEnd = 582963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartWithCreateProcess(ProcessStartInfo startInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_StartWithCreateProcess_Private_Boolean_ProcessStartInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x000546A0 File Offset: 0x000528A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 582980, RefRangeEnd = 582982, XrefRangeStart = 582965, XrefRangeEnd = 582980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillUserInfo(ProcessStartInfo startInfo, ref Process.ProcInfo procInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(startInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(procInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_FillUserInfo_Private_Static_Void_ProcessStartInfo_byref_ProcInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x00054704 File Offset: 0x00052904
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 582987, RefRangeEnd = 582990, XrefRangeStart = 582982, XrefRangeEnd = 582987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseOnExited()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Process.NativeMethodInfoPtr_RaiseOnExited_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x00054748 File Offset: 0x00052948
		// Note: this type is marked as 'beforefieldinit'.
		static Process()
		{
			Il2CppClassPointerStore<Process>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "Process");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Process>.NativeClassPtr);
			Process.NativeFieldInfoPtr_haveProcessId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "haveProcessId");
			Process.NativeFieldInfoPtr_processId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "processId");
			Process.NativeFieldInfoPtr_haveProcessHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "haveProcessHandle");
			Process.NativeFieldInfoPtr_m_processHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "m_processHandle");
			Process.NativeFieldInfoPtr_isRemoteMachine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "isRemoteMachine");
			Process.NativeFieldInfoPtr_machineName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "machineName");
			Process.NativeFieldInfoPtr_m_processAccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "m_processAccess");
			Process.NativeFieldInfoPtr_threads = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "threads");
			Process.NativeFieldInfoPtr_modules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "modules");
			Process.NativeFieldInfoPtr_haveWorkingSetLimits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "haveWorkingSetLimits");
			Process.NativeFieldInfoPtr_minWorkingSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "minWorkingSet");
			Process.NativeFieldInfoPtr_maxWorkingSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "maxWorkingSet");
			Process.NativeFieldInfoPtr_havePriorityClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "havePriorityClass");
			Process.NativeFieldInfoPtr_priorityClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "priorityClass");
			Process.NativeFieldInfoPtr_startInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "startInfo");
			Process.NativeFieldInfoPtr_watchForExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "watchForExit");
			Process.NativeFieldInfoPtr_watchingForExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "watchingForExit");
			Process.NativeFieldInfoPtr_onExited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "onExited");
			Process.NativeFieldInfoPtr_exited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "exited");
			Process.NativeFieldInfoPtr_exitCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "exitCode");
			Process.NativeFieldInfoPtr_signaled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "signaled");
			Process.NativeFieldInfoPtr_exitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "exitTime");
			Process.NativeFieldInfoPtr_haveExitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "haveExitTime");
			Process.NativeFieldInfoPtr_raisedOnExited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "raisedOnExited");
			Process.NativeFieldInfoPtr_registeredWaitHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "registeredWaitHandle");
			Process.NativeFieldInfoPtr_waitHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "waitHandle");
			Process.NativeFieldInfoPtr_synchronizingObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "synchronizingObject");
			Process.NativeFieldInfoPtr_standardOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "standardOutput");
			Process.NativeFieldInfoPtr_standardInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "standardInput");
			Process.NativeFieldInfoPtr_standardError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "standardError");
			Process.NativeFieldInfoPtr_operatingSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "operatingSystem");
			Process.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "disposed");
			Process.NativeFieldInfoPtr_outputStreamReadMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "outputStreamReadMode");
			Process.NativeFieldInfoPtr_errorStreamReadMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "errorStreamReadMode");
			Process.NativeFieldInfoPtr_inputStreamReadMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "inputStreamReadMode");
			Process.NativeFieldInfoPtr_OutputDataReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "OutputDataReceived");
			Process.NativeFieldInfoPtr_ErrorDataReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "ErrorDataReceived");
			Process.NativeFieldInfoPtr_output = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "output");
			Process.NativeFieldInfoPtr_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "error");
			Process.NativeFieldInfoPtr_pendingOutputRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "pendingOutputRead");
			Process.NativeFieldInfoPtr_pendingErrorRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "pendingErrorRead");
			Process.NativeFieldInfoPtr_processTracing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "processTracing");
			Process.NativeFieldInfoPtr_process_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "process_name");
			Process.NativeFieldInfoPtr_current_main_module = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process>.NativeClassPtr, "current_main_module");
			Process.NativeMethodInfoPtr_add_OutputDataReceived_Public_add_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665272);
			Process.NativeMethodInfoPtr_remove_OutputDataReceived_Public_rem_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665273);
			Process.NativeMethodInfoPtr_add_ErrorDataReceived_Public_add_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665274);
			Process.NativeMethodInfoPtr_remove_ErrorDataReceived_Public_rem_Void_DataReceivedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665275);
			Process.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665276);
			Process.NativeMethodInfoPtr__ctor_Private_Void_String_Boolean_Int32_ProcessInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665277);
			Process.NativeMethodInfoPtr_get_Associated_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665278);
			Process.NativeMethodInfoPtr_get_ExitCode_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665279);
			Process.NativeMethodInfoPtr_get_HasExited_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665280);
			Process.NativeMethodInfoPtr_GetProcessTimes_Private_ProcessThreadTimes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665281);
			Process.NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665282);
			Process.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665283);
			Process.NativeMethodInfoPtr_get_SafeHandle_Public_get_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665284);
			Process.NativeMethodInfoPtr_get_Id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665285);
			Process.NativeMethodInfoPtr_get_MachineName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665286);
			Process.NativeMethodInfoPtr_get_MaxWorkingSet_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665287);
			Process.NativeMethodInfoPtr_set_MaxWorkingSet_Public_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665288);
			Process.NativeMethodInfoPtr_get_MinWorkingSet_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665289);
			Process.NativeMethodInfoPtr_set_MinWorkingSet_Public_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665290);
			Process.NativeMethodInfoPtr_get_OperatingSystem_Private_get_OperatingSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665291);
			Process.NativeMethodInfoPtr_get_PriorityClass_Public_get_ProcessPriorityClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665292);
			Process.NativeMethodInfoPtr_set_PriorityClass_Public_set_Void_ProcessPriorityClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665293);
			Process.NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665294);
			Process.NativeMethodInfoPtr_get_StartInfo_Public_get_ProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665295);
			Process.NativeMethodInfoPtr_set_StartInfo_Public_set_Void_ProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665296);
			Process.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665297);
			Process.NativeMethodInfoPtr_get_SynchronizingObject_Public_get_ISynchronizeInvoke_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665298);
			Process.NativeMethodInfoPtr_set_SynchronizingObject_Public_set_Void_ISynchronizeInvoke_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665299);
			Process.NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665300);
			Process.NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665301);
			Process.NativeMethodInfoPtr_get_EnableRaisingEvents_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665302);
			Process.NativeMethodInfoPtr_set_EnableRaisingEvents_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665303);
			Process.NativeMethodInfoPtr_get_StandardInput_Public_get_StreamWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665304);
			Process.NativeMethodInfoPtr_get_StandardOutput_Public_get_StreamReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665305);
			Process.NativeMethodInfoPtr_get_StandardError_Public_get_StreamReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665306);
			Process.NativeMethodInfoPtr_add_Exited_Public_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665307);
			Process.NativeMethodInfoPtr_remove_Exited_Public_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665308);
			Process.NativeMethodInfoPtr_ReleaseProcessHandle_Private_Void_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665309);
			Process.NativeMethodInfoPtr_CompletionCallback_Private_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665310);
			Process.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665311);
			Process.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665312);
			Process.NativeMethodInfoPtr_EnsureState_Private_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665313);
			Process.NativeMethodInfoPtr_EnsureWatchingForExit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665314);
			Process.NativeMethodInfoPtr_EnsureWorkingSetLimits_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665315);
			Process.NativeMethodInfoPtr_EnterDebugMode_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665316);
			Process.NativeMethodInfoPtr_LeaveDebugMode_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665317);
			Process.NativeMethodInfoPtr_GetProcessById_Public_Static_Process_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665318);
			Process.NativeMethodInfoPtr_GetProcessesByName_Public_Static_Il2CppReferenceArray_1_Process_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665319);
			Process.NativeMethodInfoPtr_GetProcesses_Public_Static_Il2CppReferenceArray_1_Process_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665320);
			Process.NativeMethodInfoPtr_GetCurrentProcess_Public_Static_Process_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665321);
			Process.NativeMethodInfoPtr_OnExited_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665322);
			Process.NativeMethodInfoPtr_GetProcessHandle_Private_SafeProcessHandle_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665323);
			Process.NativeMethodInfoPtr_GetProcessHandle_Private_SafeProcessHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665324);
			Process.NativeMethodInfoPtr_OpenProcessHandle_Private_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665325);
			Process.NativeMethodInfoPtr_OpenProcessHandle_Private_SafeProcessHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665326);
			Process.NativeMethodInfoPtr_Refresh_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665327);
			Process.NativeMethodInfoPtr_SetProcessHandle_Private_Void_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665328);
			Process.NativeMethodInfoPtr_SetProcessId_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665329);
			Process.NativeMethodInfoPtr_SetWorkingSetLimits_Private_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665330);
			Process.NativeMethodInfoPtr_Start_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665331);
			Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_String_SecureString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665332);
			Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_String_String_SecureString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665333);
			Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665334);
			Process.NativeMethodInfoPtr_Start_Public_Static_Process_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665335);
			Process.NativeMethodInfoPtr_Start_Public_Static_Process_ProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665336);
			Process.NativeMethodInfoPtr_Kill_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665337);
			Process.NativeMethodInfoPtr_StopWatchingForExit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665338);
			Process.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665339);
			Process.NativeMethodInfoPtr_WaitForExit_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665340);
			Process.NativeMethodInfoPtr_WaitForExit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665341);
			Process.NativeMethodInfoPtr_WaitForInputIdle_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665342);
			Process.NativeMethodInfoPtr_WaitForInputIdle_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665343);
			Process.NativeMethodInfoPtr_BeginOutputReadLine_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665344);
			Process.NativeMethodInfoPtr_BeginErrorReadLine_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665345);
			Process.NativeMethodInfoPtr_CancelOutputRead_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665346);
			Process.NativeMethodInfoPtr_CancelErrorRead_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665347);
			Process.NativeMethodInfoPtr_OutputReadNotifyUser_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665348);
			Process.NativeMethodInfoPtr_ErrorReadNotifyUser_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665349);
			Process.NativeMethodInfoPtr__ctor_Private_Void_SafeProcessHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665350);
			Process.NativeMethodInfoPtr_get_BasePriority_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665351);
			Process.NativeMethodInfoPtr_get_HandleCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665352);
			Process.NativeMethodInfoPtr_get_MainModule_Public_get_ProcessModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665353);
			Process.NativeMethodInfoPtr_MainWindowHandle_icall_Private_Static_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665354);
			Process.NativeMethodInfoPtr_get_MainWindowHandle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665355);
			Process.NativeMethodInfoPtr_get_MainWindowTitle_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665356);
			Process.NativeMethodInfoPtr_AppendArguments_Private_Static_Void_StringBuilder_Collection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665357);
			Process.NativeMethodInfoPtr_GetModules_icall_Private_Il2CppReferenceArray_1_ProcessModule_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665358);
			Process.NativeMethodInfoPtr_GetModules_internal_Private_Il2CppReferenceArray_1_ProcessModule_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665359);
			Process.NativeMethodInfoPtr_get_Modules_Public_get_ProcessModuleCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665360);
			Process.NativeMethodInfoPtr_GetProcessData_Private_Static_Int64_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665361);
			Process.NativeMethodInfoPtr_get_NonpagedSystemMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665362);
			Process.NativeMethodInfoPtr_get_PagedMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665363);
			Process.NativeMethodInfoPtr_get_PagedSystemMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665364);
			Process.NativeMethodInfoPtr_get_PeakPagedMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665365);
			Process.NativeMethodInfoPtr_get_PeakVirtualMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665366);
			Process.NativeMethodInfoPtr_get_PeakWorkingSet_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665367);
			Process.NativeMethodInfoPtr_get_NonpagedSystemMemorySize64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665368);
			Process.NativeMethodInfoPtr_get_PagedMemorySize64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665369);
			Process.NativeMethodInfoPtr_get_PagedSystemMemorySize64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665370);
			Process.NativeMethodInfoPtr_get_PeakPagedMemorySize64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665371);
			Process.NativeMethodInfoPtr_get_PeakVirtualMemorySize64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665372);
			Process.NativeMethodInfoPtr_get_PeakWorkingSet64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665373);
			Process.NativeMethodInfoPtr_get_PriorityBoostEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665374);
			Process.NativeMethodInfoPtr_set_PriorityBoostEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665375);
			Process.NativeMethodInfoPtr_get_PrivateMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665376);
			Process.NativeMethodInfoPtr_get_SessionId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665377);
			Process.NativeMethodInfoPtr_ProcessName_icall_Private_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665378);
			Process.NativeMethodInfoPtr_ProcessName_internal_Private_Static_String_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665379);
			Process.NativeMethodInfoPtr_get_ProcessName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665380);
			Process.NativeMethodInfoPtr_get_ProcessorAffinity_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665381);
			Process.NativeMethodInfoPtr_set_ProcessorAffinity_Public_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665382);
			Process.NativeMethodInfoPtr_get_Responding_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665383);
			Process.NativeMethodInfoPtr_get_Threads_Public_get_ProcessThreadCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665384);
			Process.NativeMethodInfoPtr_get_VirtualMemorySize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665385);
			Process.NativeMethodInfoPtr_get_WorkingSet_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665386);
			Process.NativeMethodInfoPtr_get_PrivateMemorySize64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665387);
			Process.NativeMethodInfoPtr_get_VirtualMemorySize64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665388);
			Process.NativeMethodInfoPtr_get_WorkingSet64_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665389);
			Process.NativeMethodInfoPtr_CloseMainWindow_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665390);
			Process.NativeMethodInfoPtr_GetProcess_internal_Private_Static_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665391);
			Process.NativeMethodInfoPtr_GetProcessById_Public_Static_Process_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665392);
			Process.NativeMethodInfoPtr_GetProcessesByName_Public_Static_Il2CppReferenceArray_1_Process_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665393);
			Process.NativeMethodInfoPtr_GetProcesses_internal_Private_Static_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665394);
			Process.NativeMethodInfoPtr_GetProcesses_Public_Static_Il2CppReferenceArray_1_Process_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665395);
			Process.NativeMethodInfoPtr_IsLocalMachine_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665396);
			Process.NativeMethodInfoPtr_ShellExecuteEx_internal_Private_Static_Boolean_ProcessStartInfo_byref_ProcInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665397);
			Process.NativeMethodInfoPtr_CreateProcess_internal_Private_Static_Boolean_ProcessStartInfo_IntPtr_IntPtr_IntPtr_byref_ProcInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665398);
			Process.NativeMethodInfoPtr_StartWithShellExecuteEx_Private_Boolean_ProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665399);
			Process.NativeMethodInfoPtr_CreatePipe_Private_Static_Void_byref_IntPtr_byref_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665400);
			Process.NativeMethodInfoPtr_get_IsWindows_Private_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665401);
			Process.NativeMethodInfoPtr_StartWithCreateProcess_Private_Boolean_ProcessStartInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665402);
			Process.NativeMethodInfoPtr_FillUserInfo_Private_Static_Void_ProcessStartInfo_byref_ProcInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665403);
			Process.NativeMethodInfoPtr_RaiseOnExited_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Process>.NativeClassPtr, 100665404);
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x00030B70 File Offset: 0x0002ED70
		public Process(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0005554C File Offset: 0x0005374C
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x00055574 File Offset: 0x00053774
		public unsafe bool haveProcessId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveProcessId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveProcessId)) = value;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00055598 File Offset: 0x00053798
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x000555C0 File Offset: 0x000537C0
		public unsafe int processId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_processId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_processId)) = value;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x000555E4 File Offset: 0x000537E4
		// (set) Token: 0x06001043 RID: 4163 RVA: 0x0005560C File Offset: 0x0005380C
		public unsafe bool haveProcessHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveProcessHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveProcessHandle)) = value;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x00055630 File Offset: 0x00053830
		// (set) Token: 0x06001045 RID: 4165 RVA: 0x00055664 File Offset: 0x00053864
		public unsafe SafeProcessHandle m_processHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_m_processHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeProcessHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_m_processHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0005568C File Offset: 0x0005388C
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x000556B4 File Offset: 0x000538B4
		public unsafe bool isRemoteMachine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_isRemoteMachine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_isRemoteMachine)) = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x000556D8 File Offset: 0x000538D8
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x00055701 File Offset: 0x00053901
		public unsafe string machineName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_machineName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_machineName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x00055728 File Offset: 0x00053928
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x00055750 File Offset: 0x00053950
		public unsafe int m_processAccess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_m_processAccess);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_m_processAccess)) = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x00055774 File Offset: 0x00053974
		// (set) Token: 0x0600104D RID: 4173 RVA: 0x000557A8 File Offset: 0x000539A8
		public unsafe ProcessThreadCollection threads
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_threads);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProcessThreadCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_threads), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x000557D0 File Offset: 0x000539D0
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x00055804 File Offset: 0x00053A04
		public unsafe ProcessModuleCollection modules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_modules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProcessModuleCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_modules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0005582C File Offset: 0x00053A2C
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x00055854 File Offset: 0x00053A54
		public unsafe bool haveWorkingSetLimits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveWorkingSetLimits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveWorkingSetLimits)) = value;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x00055878 File Offset: 0x00053A78
		// (set) Token: 0x06001053 RID: 4179 RVA: 0x000558A0 File Offset: 0x00053AA0
		public unsafe IntPtr minWorkingSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_minWorkingSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_minWorkingSet)) = value;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x000558C4 File Offset: 0x00053AC4
		// (set) Token: 0x06001055 RID: 4181 RVA: 0x000558EC File Offset: 0x00053AEC
		public unsafe IntPtr maxWorkingSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_maxWorkingSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_maxWorkingSet)) = value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x00055910 File Offset: 0x00053B10
		// (set) Token: 0x06001057 RID: 4183 RVA: 0x00055938 File Offset: 0x00053B38
		public unsafe bool havePriorityClass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_havePriorityClass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_havePriorityClass)) = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x0005595C File Offset: 0x00053B5C
		// (set) Token: 0x06001059 RID: 4185 RVA: 0x00055984 File Offset: 0x00053B84
		public unsafe ProcessPriorityClass priorityClass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_priorityClass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_priorityClass)) = value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x000559A8 File Offset: 0x00053BA8
		// (set) Token: 0x0600105B RID: 4187 RVA: 0x000559DC File Offset: 0x00053BDC
		public unsafe ProcessStartInfo startInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_startInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProcessStartInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_startInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00055A04 File Offset: 0x00053C04
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x00055A2C File Offset: 0x00053C2C
		public unsafe bool watchForExit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_watchForExit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_watchForExit)) = value;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00055A50 File Offset: 0x00053C50
		// (set) Token: 0x0600105F RID: 4191 RVA: 0x00055A78 File Offset: 0x00053C78
		public unsafe bool watchingForExit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_watchingForExit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_watchingForExit)) = value;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00055A9C File Offset: 0x00053C9C
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x00055AD0 File Offset: 0x00053CD0
		public unsafe EventHandler onExited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_onExited);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_onExited), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x00055AF8 File Offset: 0x00053CF8
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x00055B20 File Offset: 0x00053D20
		public unsafe bool exited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_exited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_exited)) = value;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00055B44 File Offset: 0x00053D44
		// (set) Token: 0x06001065 RID: 4197 RVA: 0x00055B6C File Offset: 0x00053D6C
		public unsafe int exitCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_exitCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_exitCode)) = value;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x00055B90 File Offset: 0x00053D90
		// (set) Token: 0x06001067 RID: 4199 RVA: 0x00055BB8 File Offset: 0x00053DB8
		public unsafe bool signaled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_signaled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_signaled)) = value;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x00055BDC File Offset: 0x00053DDC
		// (set) Token: 0x06001069 RID: 4201 RVA: 0x00055C04 File Offset: 0x00053E04
		public unsafe DateTime exitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_exitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_exitTime)) = value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x00055C28 File Offset: 0x00053E28
		// (set) Token: 0x0600106B RID: 4203 RVA: 0x00055C50 File Offset: 0x00053E50
		public unsafe bool haveExitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveExitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_haveExitTime)) = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00055C74 File Offset: 0x00053E74
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x00055C9C File Offset: 0x00053E9C
		public unsafe bool raisedOnExited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_raisedOnExited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_raisedOnExited)) = value;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x00055CC0 File Offset: 0x00053EC0
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x00055CF4 File Offset: 0x00053EF4
		public unsafe RegisteredWaitHandle registeredWaitHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_registeredWaitHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegisteredWaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_registeredWaitHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x00055D1C File Offset: 0x00053F1C
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x00055D50 File Offset: 0x00053F50
		public unsafe WaitHandle waitHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_waitHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_waitHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x00055D78 File Offset: 0x00053F78
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x00055DAC File Offset: 0x00053FAC
		public unsafe ISynchronizeInvoke synchronizingObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_synchronizingObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISynchronizeInvoke>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_synchronizingObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x00055DD4 File Offset: 0x00053FD4
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x00055E08 File Offset: 0x00054008
		public unsafe StreamReader standardOutput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_standardOutput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_standardOutput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x00055E30 File Offset: 0x00054030
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x00055E64 File Offset: 0x00054064
		public unsafe StreamWriter standardInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_standardInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_standardInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x00055E8C File Offset: 0x0005408C
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x00055EC0 File Offset: 0x000540C0
		public unsafe StreamReader standardError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_standardError);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_standardError), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x00055EE8 File Offset: 0x000540E8
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x00055F1C File Offset: 0x0005411C
		public unsafe OperatingSystem operatingSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_operatingSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OperatingSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_operatingSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x00055F44 File Offset: 0x00054144
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x00055F6C File Offset: 0x0005416C
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x00055F90 File Offset: 0x00054190
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x00055FB8 File Offset: 0x000541B8
		public unsafe Process.StreamReadMode outputStreamReadMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_outputStreamReadMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_outputStreamReadMode)) = value;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x00055FDC File Offset: 0x000541DC
		// (set) Token: 0x06001081 RID: 4225 RVA: 0x00056004 File Offset: 0x00054204
		public unsafe Process.StreamReadMode errorStreamReadMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_errorStreamReadMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_errorStreamReadMode)) = value;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x00056028 File Offset: 0x00054228
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x00056050 File Offset: 0x00054250
		public unsafe Process.StreamReadMode inputStreamReadMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_inputStreamReadMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_inputStreamReadMode)) = value;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x00056074 File Offset: 0x00054274
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x000560A8 File Offset: 0x000542A8
		public unsafe DataReceivedEventHandler OutputDataReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_OutputDataReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataReceivedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_OutputDataReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x000560D0 File Offset: 0x000542D0
		// (set) Token: 0x06001087 RID: 4231 RVA: 0x00056104 File Offset: 0x00054304
		public unsafe DataReceivedEventHandler ErrorDataReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_ErrorDataReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataReceivedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_ErrorDataReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0005612C File Offset: 0x0005432C
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x00056160 File Offset: 0x00054360
		public unsafe AsyncStreamReader output
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_output);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncStreamReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_output), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x00056188 File Offset: 0x00054388
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x000561BC File Offset: 0x000543BC
		public unsafe AsyncStreamReader error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_error);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncStreamReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_error), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x000561E4 File Offset: 0x000543E4
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x0005620C File Offset: 0x0005440C
		public unsafe bool pendingOutputRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_pendingOutputRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_pendingOutputRead)) = value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x00056230 File Offset: 0x00054430
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x00056258 File Offset: 0x00054458
		public unsafe bool pendingErrorRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_pendingErrorRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_pendingErrorRead)) = value;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0005627C File Offset: 0x0005447C
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x000562A7 File Offset: 0x000544A7
		public unsafe static TraceSwitch processTracing
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Process.NativeFieldInfoPtr_processTracing, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TraceSwitch>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Process.NativeFieldInfoPtr_processTracing, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x000562BC File Offset: 0x000544BC
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x000562E5 File Offset: 0x000544E5
		public unsafe string process_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_process_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.NativeFieldInfoPtr_process_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0005630C File Offset: 0x0005450C
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x00056337 File Offset: 0x00054537
		public unsafe static ProcessModule current_main_module
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Process.NativeFieldInfoPtr_current_main_module, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProcessModule>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Process.NativeFieldInfoPtr_current_main_module, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C52 RID: 3154
		private static readonly IntPtr NativeFieldInfoPtr_haveProcessId;

		// Token: 0x04000C53 RID: 3155
		private static readonly IntPtr NativeFieldInfoPtr_processId;

		// Token: 0x04000C54 RID: 3156
		private static readonly IntPtr NativeFieldInfoPtr_haveProcessHandle;

		// Token: 0x04000C55 RID: 3157
		private static readonly IntPtr NativeFieldInfoPtr_m_processHandle;

		// Token: 0x04000C56 RID: 3158
		private static readonly IntPtr NativeFieldInfoPtr_isRemoteMachine;

		// Token: 0x04000C57 RID: 3159
		private static readonly IntPtr NativeFieldInfoPtr_machineName;

		// Token: 0x04000C58 RID: 3160
		private static readonly IntPtr NativeFieldInfoPtr_m_processAccess;

		// Token: 0x04000C59 RID: 3161
		private static readonly IntPtr NativeFieldInfoPtr_threads;

		// Token: 0x04000C5A RID: 3162
		private static readonly IntPtr NativeFieldInfoPtr_modules;

		// Token: 0x04000C5B RID: 3163
		private static readonly IntPtr NativeFieldInfoPtr_haveWorkingSetLimits;

		// Token: 0x04000C5C RID: 3164
		private static readonly IntPtr NativeFieldInfoPtr_minWorkingSet;

		// Token: 0x04000C5D RID: 3165
		private static readonly IntPtr NativeFieldInfoPtr_maxWorkingSet;

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeFieldInfoPtr_havePriorityClass;

		// Token: 0x04000C5F RID: 3167
		private static readonly IntPtr NativeFieldInfoPtr_priorityClass;

		// Token: 0x04000C60 RID: 3168
		private static readonly IntPtr NativeFieldInfoPtr_startInfo;

		// Token: 0x04000C61 RID: 3169
		private static readonly IntPtr NativeFieldInfoPtr_watchForExit;

		// Token: 0x04000C62 RID: 3170
		private static readonly IntPtr NativeFieldInfoPtr_watchingForExit;

		// Token: 0x04000C63 RID: 3171
		private static readonly IntPtr NativeFieldInfoPtr_onExited;

		// Token: 0x04000C64 RID: 3172
		private static readonly IntPtr NativeFieldInfoPtr_exited;

		// Token: 0x04000C65 RID: 3173
		private static readonly IntPtr NativeFieldInfoPtr_exitCode;

		// Token: 0x04000C66 RID: 3174
		private static readonly IntPtr NativeFieldInfoPtr_signaled;

		// Token: 0x04000C67 RID: 3175
		private static readonly IntPtr NativeFieldInfoPtr_exitTime;

		// Token: 0x04000C68 RID: 3176
		private static readonly IntPtr NativeFieldInfoPtr_haveExitTime;

		// Token: 0x04000C69 RID: 3177
		private static readonly IntPtr NativeFieldInfoPtr_raisedOnExited;

		// Token: 0x04000C6A RID: 3178
		private static readonly IntPtr NativeFieldInfoPtr_registeredWaitHandle;

		// Token: 0x04000C6B RID: 3179
		private static readonly IntPtr NativeFieldInfoPtr_waitHandle;

		// Token: 0x04000C6C RID: 3180
		private static readonly IntPtr NativeFieldInfoPtr_synchronizingObject;

		// Token: 0x04000C6D RID: 3181
		private static readonly IntPtr NativeFieldInfoPtr_standardOutput;

		// Token: 0x04000C6E RID: 3182
		private static readonly IntPtr NativeFieldInfoPtr_standardInput;

		// Token: 0x04000C6F RID: 3183
		private static readonly IntPtr NativeFieldInfoPtr_standardError;

		// Token: 0x04000C70 RID: 3184
		private static readonly IntPtr NativeFieldInfoPtr_operatingSystem;

		// Token: 0x04000C71 RID: 3185
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x04000C72 RID: 3186
		private static readonly IntPtr NativeFieldInfoPtr_outputStreamReadMode;

		// Token: 0x04000C73 RID: 3187
		private static readonly IntPtr NativeFieldInfoPtr_errorStreamReadMode;

		// Token: 0x04000C74 RID: 3188
		private static readonly IntPtr NativeFieldInfoPtr_inputStreamReadMode;

		// Token: 0x04000C75 RID: 3189
		private static readonly IntPtr NativeFieldInfoPtr_OutputDataReceived;

		// Token: 0x04000C76 RID: 3190
		private static readonly IntPtr NativeFieldInfoPtr_ErrorDataReceived;

		// Token: 0x04000C77 RID: 3191
		private static readonly IntPtr NativeFieldInfoPtr_output;

		// Token: 0x04000C78 RID: 3192
		private static readonly IntPtr NativeFieldInfoPtr_error;

		// Token: 0x04000C79 RID: 3193
		private static readonly IntPtr NativeFieldInfoPtr_pendingOutputRead;

		// Token: 0x04000C7A RID: 3194
		private static readonly IntPtr NativeFieldInfoPtr_pendingErrorRead;

		// Token: 0x04000C7B RID: 3195
		private static readonly IntPtr NativeFieldInfoPtr_processTracing;

		// Token: 0x04000C7C RID: 3196
		private static readonly IntPtr NativeFieldInfoPtr_process_name;

		// Token: 0x04000C7D RID: 3197
		private static readonly IntPtr NativeFieldInfoPtr_current_main_module;

		// Token: 0x04000C7E RID: 3198
		private static readonly IntPtr NativeMethodInfoPtr_add_OutputDataReceived_Public_add_Void_DataReceivedEventHandler_0;

		// Token: 0x04000C7F RID: 3199
		private static readonly IntPtr NativeMethodInfoPtr_remove_OutputDataReceived_Public_rem_Void_DataReceivedEventHandler_0;

		// Token: 0x04000C80 RID: 3200
		private static readonly IntPtr NativeMethodInfoPtr_add_ErrorDataReceived_Public_add_Void_DataReceivedEventHandler_0;

		// Token: 0x04000C81 RID: 3201
		private static readonly IntPtr NativeMethodInfoPtr_remove_ErrorDataReceived_Public_rem_Void_DataReceivedEventHandler_0;

		// Token: 0x04000C82 RID: 3202
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000C83 RID: 3203
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_Boolean_Int32_ProcessInfo_0;

		// Token: 0x04000C84 RID: 3204
		private static readonly IntPtr NativeMethodInfoPtr_get_Associated_Private_get_Boolean_0;

		// Token: 0x04000C85 RID: 3205
		private static readonly IntPtr NativeMethodInfoPtr_get_ExitCode_Public_get_Int32_0;

		// Token: 0x04000C86 RID: 3206
		private static readonly IntPtr NativeMethodInfoPtr_get_HasExited_Public_get_Boolean_0;

		// Token: 0x04000C87 RID: 3207
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessTimes_Private_ProcessThreadTimes_0;

		// Token: 0x04000C88 RID: 3208
		private static readonly IntPtr NativeMethodInfoPtr_get_ExitTime_Public_get_DateTime_0;

		// Token: 0x04000C89 RID: 3209
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0;

		// Token: 0x04000C8A RID: 3210
		private static readonly IntPtr NativeMethodInfoPtr_get_SafeHandle_Public_get_SafeProcessHandle_0;

		// Token: 0x04000C8B RID: 3211
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_Int32_0;

		// Token: 0x04000C8C RID: 3212
		private static readonly IntPtr NativeMethodInfoPtr_get_MachineName_Public_get_String_0;

		// Token: 0x04000C8D RID: 3213
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxWorkingSet_Public_get_IntPtr_0;

		// Token: 0x04000C8E RID: 3214
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxWorkingSet_Public_set_Void_IntPtr_0;

		// Token: 0x04000C8F RID: 3215
		private static readonly IntPtr NativeMethodInfoPtr_get_MinWorkingSet_Public_get_IntPtr_0;

		// Token: 0x04000C90 RID: 3216
		private static readonly IntPtr NativeMethodInfoPtr_set_MinWorkingSet_Public_set_Void_IntPtr_0;

		// Token: 0x04000C91 RID: 3217
		private static readonly IntPtr NativeMethodInfoPtr_get_OperatingSystem_Private_get_OperatingSystem_0;

		// Token: 0x04000C92 RID: 3218
		private static readonly IntPtr NativeMethodInfoPtr_get_PriorityClass_Public_get_ProcessPriorityClass_0;

		// Token: 0x04000C93 RID: 3219
		private static readonly IntPtr NativeMethodInfoPtr_set_PriorityClass_Public_set_Void_ProcessPriorityClass_0;

		// Token: 0x04000C94 RID: 3220
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000C95 RID: 3221
		private static readonly IntPtr NativeMethodInfoPtr_get_StartInfo_Public_get_ProcessStartInfo_0;

		// Token: 0x04000C96 RID: 3222
		private static readonly IntPtr NativeMethodInfoPtr_set_StartInfo_Public_set_Void_ProcessStartInfo_0;

		// Token: 0x04000C97 RID: 3223
		private static readonly IntPtr NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0;

		// Token: 0x04000C98 RID: 3224
		private static readonly IntPtr NativeMethodInfoPtr_get_SynchronizingObject_Public_get_ISynchronizeInvoke_0;

		// Token: 0x04000C99 RID: 3225
		private static readonly IntPtr NativeMethodInfoPtr_set_SynchronizingObject_Public_set_Void_ISynchronizeInvoke_0;

		// Token: 0x04000C9A RID: 3226
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000C9C RID: 3228
		private static readonly IntPtr NativeMethodInfoPtr_get_EnableRaisingEvents_Public_get_Boolean_0;

		// Token: 0x04000C9D RID: 3229
		private static readonly IntPtr NativeMethodInfoPtr_set_EnableRaisingEvents_Public_set_Void_Boolean_0;

		// Token: 0x04000C9E RID: 3230
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardInput_Public_get_StreamWriter_0;

		// Token: 0x04000C9F RID: 3231
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardOutput_Public_get_StreamReader_0;

		// Token: 0x04000CA0 RID: 3232
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardError_Public_get_StreamReader_0;

		// Token: 0x04000CA1 RID: 3233
		private static readonly IntPtr NativeMethodInfoPtr_add_Exited_Public_add_Void_EventHandler_0;

		// Token: 0x04000CA2 RID: 3234
		private static readonly IntPtr NativeMethodInfoPtr_remove_Exited_Public_rem_Void_EventHandler_0;

		// Token: 0x04000CA3 RID: 3235
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseProcessHandle_Private_Void_SafeProcessHandle_0;

		// Token: 0x04000CA4 RID: 3236
		private static readonly IntPtr NativeMethodInfoPtr_CompletionCallback_Private_Void_Object_Boolean_0;

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000CA6 RID: 3238
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x04000CA7 RID: 3239
		private static readonly IntPtr NativeMethodInfoPtr_EnsureState_Private_Void_State_0;

		// Token: 0x04000CA8 RID: 3240
		private static readonly IntPtr NativeMethodInfoPtr_EnsureWatchingForExit_Private_Void_0;

		// Token: 0x04000CA9 RID: 3241
		private static readonly IntPtr NativeMethodInfoPtr_EnsureWorkingSetLimits_Private_Void_0;

		// Token: 0x04000CAA RID: 3242
		private static readonly IntPtr NativeMethodInfoPtr_EnterDebugMode_Public_Static_Void_0;

		// Token: 0x04000CAB RID: 3243
		private static readonly IntPtr NativeMethodInfoPtr_LeaveDebugMode_Public_Static_Void_0;

		// Token: 0x04000CAC RID: 3244
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessById_Public_Static_Process_Int32_0;

		// Token: 0x04000CAD RID: 3245
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessesByName_Public_Static_Il2CppReferenceArray_1_Process_String_0;

		// Token: 0x04000CAE RID: 3246
		private static readonly IntPtr NativeMethodInfoPtr_GetProcesses_Public_Static_Il2CppReferenceArray_1_Process_0;

		// Token: 0x04000CAF RID: 3247
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentProcess_Public_Static_Process_0;

		// Token: 0x04000CB0 RID: 3248
		private static readonly IntPtr NativeMethodInfoPtr_OnExited_Protected_Void_0;

		// Token: 0x04000CB1 RID: 3249
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessHandle_Private_SafeProcessHandle_Int32_Boolean_0;

		// Token: 0x04000CB2 RID: 3250
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessHandle_Private_SafeProcessHandle_Int32_0;

		// Token: 0x04000CB3 RID: 3251
		private static readonly IntPtr NativeMethodInfoPtr_OpenProcessHandle_Private_SafeProcessHandle_0;

		// Token: 0x04000CB4 RID: 3252
		private static readonly IntPtr NativeMethodInfoPtr_OpenProcessHandle_Private_SafeProcessHandle_Int32_0;

		// Token: 0x04000CB5 RID: 3253
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Void_0;

		// Token: 0x04000CB6 RID: 3254
		private static readonly IntPtr NativeMethodInfoPtr_SetProcessHandle_Private_Void_SafeProcessHandle_0;

		// Token: 0x04000CB7 RID: 3255
		private static readonly IntPtr NativeMethodInfoPtr_SetProcessId_Private_Void_Int32_0;

		// Token: 0x04000CB8 RID: 3256
		private static readonly IntPtr NativeMethodInfoPtr_SetWorkingSetLimits_Private_Void_Object_Object_0;

		// Token: 0x04000CB9 RID: 3257
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Boolean_0;

		// Token: 0x04000CBA RID: 3258
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Process_String_String_SecureString_String_0;

		// Token: 0x04000CBB RID: 3259
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Process_String_String_String_SecureString_String_0;

		// Token: 0x04000CBC RID: 3260
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Process_String_0;

		// Token: 0x04000CBD RID: 3261
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Process_String_String_0;

		// Token: 0x04000CBE RID: 3262
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Process_ProcessStartInfo_0;

		// Token: 0x04000CBF RID: 3263
		private static readonly IntPtr NativeMethodInfoPtr_Kill_Public_Void_0;

		// Token: 0x04000CC0 RID: 3264
		private static readonly IntPtr NativeMethodInfoPtr_StopWatchingForExit_Private_Void_0;

		// Token: 0x04000CC1 RID: 3265
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000CC2 RID: 3266
		private static readonly IntPtr NativeMethodInfoPtr_WaitForExit_Public_Boolean_Int32_0;

		// Token: 0x04000CC3 RID: 3267
		private static readonly IntPtr NativeMethodInfoPtr_WaitForExit_Public_Void_0;

		// Token: 0x04000CC4 RID: 3268
		private static readonly IntPtr NativeMethodInfoPtr_WaitForInputIdle_Public_Boolean_Int32_0;

		// Token: 0x04000CC5 RID: 3269
		private static readonly IntPtr NativeMethodInfoPtr_WaitForInputIdle_Public_Boolean_0;

		// Token: 0x04000CC6 RID: 3270
		private static readonly IntPtr NativeMethodInfoPtr_BeginOutputReadLine_Public_Void_0;

		// Token: 0x04000CC7 RID: 3271
		private static readonly IntPtr NativeMethodInfoPtr_BeginErrorReadLine_Public_Void_0;

		// Token: 0x04000CC8 RID: 3272
		private static readonly IntPtr NativeMethodInfoPtr_CancelOutputRead_Public_Void_0;

		// Token: 0x04000CC9 RID: 3273
		private static readonly IntPtr NativeMethodInfoPtr_CancelErrorRead_Public_Void_0;

		// Token: 0x04000CCA RID: 3274
		private static readonly IntPtr NativeMethodInfoPtr_OutputReadNotifyUser_Internal_Void_String_0;

		// Token: 0x04000CCB RID: 3275
		private static readonly IntPtr NativeMethodInfoPtr_ErrorReadNotifyUser_Internal_Void_String_0;

		// Token: 0x04000CCC RID: 3276
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SafeProcessHandle_Int32_0;

		// Token: 0x04000CCD RID: 3277
		private static readonly IntPtr NativeMethodInfoPtr_get_BasePriority_Public_get_Int32_0;

		// Token: 0x04000CCE RID: 3278
		private static readonly IntPtr NativeMethodInfoPtr_get_HandleCount_Public_get_Int32_0;

		// Token: 0x04000CCF RID: 3279
		private static readonly IntPtr NativeMethodInfoPtr_get_MainModule_Public_get_ProcessModule_0;

		// Token: 0x04000CD0 RID: 3280
		private static readonly IntPtr NativeMethodInfoPtr_MainWindowHandle_icall_Private_Static_IntPtr_Int32_0;

		// Token: 0x04000CD1 RID: 3281
		private static readonly IntPtr NativeMethodInfoPtr_get_MainWindowHandle_Public_get_IntPtr_0;

		// Token: 0x04000CD2 RID: 3282
		private static readonly IntPtr NativeMethodInfoPtr_get_MainWindowTitle_Public_get_String_0;

		// Token: 0x04000CD3 RID: 3283
		private static readonly IntPtr NativeMethodInfoPtr_AppendArguments_Private_Static_Void_StringBuilder_Collection_1_String_0;

		// Token: 0x04000CD4 RID: 3284
		private static readonly IntPtr NativeMethodInfoPtr_GetModules_icall_Private_Il2CppReferenceArray_1_ProcessModule_IntPtr_0;

		// Token: 0x04000CD5 RID: 3285
		private static readonly IntPtr NativeMethodInfoPtr_GetModules_internal_Private_Il2CppReferenceArray_1_ProcessModule_SafeProcessHandle_0;

		// Token: 0x04000CD6 RID: 3286
		private static readonly IntPtr NativeMethodInfoPtr_get_Modules_Public_get_ProcessModuleCollection_0;

		// Token: 0x04000CD7 RID: 3287
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessData_Private_Static_Int64_Int32_Int32_byref_Int32_0;

		// Token: 0x04000CD8 RID: 3288
		private static readonly IntPtr NativeMethodInfoPtr_get_NonpagedSystemMemorySize_Public_get_Int32_0;

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeMethodInfoPtr_get_PagedMemorySize_Public_get_Int32_0;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeMethodInfoPtr_get_PagedSystemMemorySize_Public_get_Int32_0;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeMethodInfoPtr_get_PeakPagedMemorySize_Public_get_Int32_0;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeMethodInfoPtr_get_PeakVirtualMemorySize_Public_get_Int32_0;

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeMethodInfoPtr_get_PeakWorkingSet_Public_get_Int32_0;

		// Token: 0x04000CDE RID: 3294
		private static readonly IntPtr NativeMethodInfoPtr_get_NonpagedSystemMemorySize64_Public_get_Int64_0;

		// Token: 0x04000CDF RID: 3295
		private static readonly IntPtr NativeMethodInfoPtr_get_PagedMemorySize64_Public_get_Int64_0;

		// Token: 0x04000CE0 RID: 3296
		private static readonly IntPtr NativeMethodInfoPtr_get_PagedSystemMemorySize64_Public_get_Int64_0;

		// Token: 0x04000CE1 RID: 3297
		private static readonly IntPtr NativeMethodInfoPtr_get_PeakPagedMemorySize64_Public_get_Int64_0;

		// Token: 0x04000CE2 RID: 3298
		private static readonly IntPtr NativeMethodInfoPtr_get_PeakVirtualMemorySize64_Public_get_Int64_0;

		// Token: 0x04000CE3 RID: 3299
		private static readonly IntPtr NativeMethodInfoPtr_get_PeakWorkingSet64_Public_get_Int64_0;

		// Token: 0x04000CE4 RID: 3300
		private static readonly IntPtr NativeMethodInfoPtr_get_PriorityBoostEnabled_Public_get_Boolean_0;

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeMethodInfoPtr_set_PriorityBoostEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateMemorySize_Public_get_Int32_0;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeMethodInfoPtr_get_SessionId_Public_get_Int32_0;

		// Token: 0x04000CE8 RID: 3304
		private static readonly IntPtr NativeMethodInfoPtr_ProcessName_icall_Private_Static_String_IntPtr_0;

		// Token: 0x04000CE9 RID: 3305
		private static readonly IntPtr NativeMethodInfoPtr_ProcessName_internal_Private_Static_String_SafeProcessHandle_0;

		// Token: 0x04000CEA RID: 3306
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessName_Public_get_String_0;

		// Token: 0x04000CEB RID: 3307
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessorAffinity_Public_get_IntPtr_0;

		// Token: 0x04000CEC RID: 3308
		private static readonly IntPtr NativeMethodInfoPtr_set_ProcessorAffinity_Public_set_Void_IntPtr_0;

		// Token: 0x04000CED RID: 3309
		private static readonly IntPtr NativeMethodInfoPtr_get_Responding_Public_get_Boolean_0;

		// Token: 0x04000CEE RID: 3310
		private static readonly IntPtr NativeMethodInfoPtr_get_Threads_Public_get_ProcessThreadCollection_0;

		// Token: 0x04000CEF RID: 3311
		private static readonly IntPtr NativeMethodInfoPtr_get_VirtualMemorySize_Public_get_Int32_0;

		// Token: 0x04000CF0 RID: 3312
		private static readonly IntPtr NativeMethodInfoPtr_get_WorkingSet_Public_get_Int32_0;

		// Token: 0x04000CF1 RID: 3313
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateMemorySize64_Public_get_Int64_0;

		// Token: 0x04000CF2 RID: 3314
		private static readonly IntPtr NativeMethodInfoPtr_get_VirtualMemorySize64_Public_get_Int64_0;

		// Token: 0x04000CF3 RID: 3315
		private static readonly IntPtr NativeMethodInfoPtr_get_WorkingSet64_Public_get_Int64_0;

		// Token: 0x04000CF4 RID: 3316
		private static readonly IntPtr NativeMethodInfoPtr_CloseMainWindow_Public_Boolean_0;

		// Token: 0x04000CF5 RID: 3317
		private static readonly IntPtr NativeMethodInfoPtr_GetProcess_internal_Private_Static_IntPtr_Int32_0;

		// Token: 0x04000CF6 RID: 3318
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessById_Public_Static_Process_Int32_String_0;

		// Token: 0x04000CF7 RID: 3319
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessesByName_Public_Static_Il2CppReferenceArray_1_Process_String_String_0;

		// Token: 0x04000CF8 RID: 3320
		private static readonly IntPtr NativeMethodInfoPtr_GetProcesses_internal_Private_Static_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000CF9 RID: 3321
		private static readonly IntPtr NativeMethodInfoPtr_GetProcesses_Public_Static_Il2CppReferenceArray_1_Process_String_0;

		// Token: 0x04000CFA RID: 3322
		private static readonly IntPtr NativeMethodInfoPtr_IsLocalMachine_Private_Static_Boolean_String_0;

		// Token: 0x04000CFB RID: 3323
		private static readonly IntPtr NativeMethodInfoPtr_ShellExecuteEx_internal_Private_Static_Boolean_ProcessStartInfo_byref_ProcInfo_0;

		// Token: 0x04000CFC RID: 3324
		private static readonly IntPtr NativeMethodInfoPtr_CreateProcess_internal_Private_Static_Boolean_ProcessStartInfo_IntPtr_IntPtr_IntPtr_byref_ProcInfo_0;

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeMethodInfoPtr_StartWithShellExecuteEx_Private_Boolean_ProcessStartInfo_0;

		// Token: 0x04000CFE RID: 3326
		private static readonly IntPtr NativeMethodInfoPtr_CreatePipe_Private_Static_Void_byref_IntPtr_byref_IntPtr_Boolean_0;

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeMethodInfoPtr_get_IsWindows_Private_Static_get_Boolean_0;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeMethodInfoPtr_StartWithCreateProcess_Private_Boolean_ProcessStartInfo_0;

		// Token: 0x04000D01 RID: 3329
		private static readonly IntPtr NativeMethodInfoPtr_FillUserInfo_Private_Static_Void_ProcessStartInfo_byref_ProcInfo_0;

		// Token: 0x04000D02 RID: 3330
		private static readonly IntPtr NativeMethodInfoPtr_RaiseOnExited_Private_Void_0;

		// Token: 0x0200011A RID: 282
		public enum StreamReadMode
		{
			// Token: 0x04000D04 RID: 3332
			undefined,
			// Token: 0x04000D05 RID: 3333
			syncMode,
			// Token: 0x04000D06 RID: 3334
			asyncMode
		}

		// Token: 0x0200011B RID: 283
		public enum State
		{
			// Token: 0x04000D08 RID: 3336
			HaveId = 1,
			// Token: 0x04000D09 RID: 3337
			IsLocal,
			// Token: 0x04000D0A RID: 3338
			IsNt = 4,
			// Token: 0x04000D0B RID: 3339
			HaveProcessInfo = 8,
			// Token: 0x04000D0C RID: 3340
			Exited = 16,
			// Token: 0x04000D0D RID: 3341
			Associated = 32,
			// Token: 0x04000D0E RID: 3342
			IsWin2k = 64,
			// Token: 0x04000D0F RID: 3343
			HaveNtProcessInfo = 12
		}

		// Token: 0x0200011C RID: 284
		public sealed class ProcInfo : ValueType
		{
			// Token: 0x06001096 RID: 4246 RVA: 0x0005634C File Offset: 0x0005454C
			// Note: this type is marked as 'beforefieldinit'.
			static ProcInfo()
			{
				Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Process>.NativeClassPtr, "ProcInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr);
				Process.ProcInfo.NativeFieldInfoPtr_process_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr, "process_handle");
				Process.ProcInfo.NativeFieldInfoPtr_pid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr, "pid");
				Process.ProcInfo.NativeFieldInfoPtr_envVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr, "envVariables");
				Process.ProcInfo.NativeFieldInfoPtr_UserName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr, "UserName");
				Process.ProcInfo.NativeFieldInfoPtr_Domain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr, "Domain");
				Process.ProcInfo.NativeFieldInfoPtr_Password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr, "Password");
				Process.ProcInfo.NativeFieldInfoPtr_LoadUserProfile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr, "LoadUserProfile");
			}

			// Token: 0x06001097 RID: 4247 RVA: 0x000042F3 File Offset: 0x000024F3
			public ProcInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001098 RID: 4248 RVA: 0x00056403 File Offset: 0x00054603
			public ProcInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Process.ProcInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000490 RID: 1168
			// (get) Token: 0x06001099 RID: 4249 RVA: 0x00056418 File Offset: 0x00054618
			// (set) Token: 0x0600109A RID: 4250 RVA: 0x00056440 File Offset: 0x00054640
			public unsafe IntPtr process_handle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_process_handle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_process_handle)) = value;
				}
			}

			// Token: 0x17000491 RID: 1169
			// (get) Token: 0x0600109B RID: 4251 RVA: 0x00056464 File Offset: 0x00054664
			// (set) Token: 0x0600109C RID: 4252 RVA: 0x0005648C File Offset: 0x0005468C
			public unsafe int pid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_pid);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_pid)) = value;
				}
			}

			// Token: 0x17000492 RID: 1170
			// (get) Token: 0x0600109D RID: 4253 RVA: 0x000564B0 File Offset: 0x000546B0
			// (set) Token: 0x0600109E RID: 4254 RVA: 0x000564E4 File Offset: 0x000546E4
			public unsafe Il2CppStringArray envVariables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_envVariables);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_envVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000493 RID: 1171
			// (get) Token: 0x0600109F RID: 4255 RVA: 0x0005650C File Offset: 0x0005470C
			// (set) Token: 0x060010A0 RID: 4256 RVA: 0x00056535 File Offset: 0x00054735
			public unsafe string UserName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_UserName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_UserName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000494 RID: 1172
			// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0005655C File Offset: 0x0005475C
			// (set) Token: 0x060010A2 RID: 4258 RVA: 0x00056585 File Offset: 0x00054785
			public unsafe string Domain
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_Domain);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_Domain), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000495 RID: 1173
			// (get) Token: 0x060010A3 RID: 4259 RVA: 0x000565AC File Offset: 0x000547AC
			// (set) Token: 0x060010A4 RID: 4260 RVA: 0x000565D4 File Offset: 0x000547D4
			public unsafe IntPtr Password
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_Password);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_Password)) = value;
				}
			}

			// Token: 0x17000496 RID: 1174
			// (get) Token: 0x060010A5 RID: 4261 RVA: 0x000565F8 File Offset: 0x000547F8
			// (set) Token: 0x060010A6 RID: 4262 RVA: 0x00056620 File Offset: 0x00054820
			public unsafe bool LoadUserProfile
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_LoadUserProfile);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Process.ProcInfo.NativeFieldInfoPtr_LoadUserProfile)) = value;
				}
			}

			// Token: 0x04000D10 RID: 3344
			private static readonly IntPtr NativeFieldInfoPtr_process_handle;

			// Token: 0x04000D11 RID: 3345
			private static readonly IntPtr NativeFieldInfoPtr_pid;

			// Token: 0x04000D12 RID: 3346
			private static readonly IntPtr NativeFieldInfoPtr_envVariables;

			// Token: 0x04000D13 RID: 3347
			private static readonly IntPtr NativeFieldInfoPtr_UserName;

			// Token: 0x04000D14 RID: 3348
			private static readonly IntPtr NativeFieldInfoPtr_Domain;

			// Token: 0x04000D15 RID: 3349
			private static readonly IntPtr NativeFieldInfoPtr_Password;

			// Token: 0x04000D16 RID: 3350
			private static readonly IntPtr NativeFieldInfoPtr_LoadUserProfile;
		}
	}
}
