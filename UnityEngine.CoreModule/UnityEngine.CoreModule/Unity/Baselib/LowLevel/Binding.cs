using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Unity.Baselib.LowLevel
{
	// Token: 0x02000A04 RID: 2564
	public static class Binding
	{
		// Token: 0x060035DB RID: 13787 RVA: 0x000AEA37 File Offset: 0x000ACC37
		public unsafe static uint Baselib_ErrorState_Explain(Binding.Baselib_ErrorState* errorState, byte* buffer, uint bufferLen, Binding.Baselib_ErrorState_ExplainVerbosity verbosity)
		{
			return Binding.Baselib_ErrorState_ExplainDelegateField(IL2CPP.Il2CppObjectBaseToPtr(errorState), IL2CPP.Il2CppObjectBaseToPtr(buffer), bufferLen, verbosity);
		}

		// Token: 0x060035DD RID: 13789 RVA: 0x000AEBC6 File Offset: 0x000ACDC6
		public unsafe static void Baselib_Memory_GetPageSizeInfo(Binding.Baselib_Memory_PageSizeInfo* outPagesSizeInfo)
		{
			Binding.Baselib_Memory_GetPageSizeInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtr(outPagesSizeInfo));
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x000AEBDB File Offset: 0x000ACDDB
		public static IntPtr Baselib_Memory_Allocate(UIntPtr size)
		{
			return Binding.Baselib_Memory_AllocateDelegateField(size);
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x000AEBEB File Offset: 0x000ACDEB
		public static IntPtr Baselib_Memory_Reallocate(IntPtr ptr, UIntPtr newSize)
		{
			return Binding.Baselib_Memory_ReallocateDelegateField(ptr, newSize);
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x000AEBFF File Offset: 0x000ACDFF
		public static void Baselib_Memory_Free(IntPtr ptr)
		{
			Binding.Baselib_Memory_FreeDelegateField(ptr);
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x000AEC0F File Offset: 0x000ACE0F
		public static IntPtr Baselib_Memory_AlignedAllocate(UIntPtr size, UIntPtr alignment)
		{
			return Binding.Baselib_Memory_AlignedAllocateDelegateField(size, alignment);
		}

		// Token: 0x060035E2 RID: 13794 RVA: 0x000AEC23 File Offset: 0x000ACE23
		public static IntPtr Baselib_Memory_AlignedReallocate(IntPtr ptr, UIntPtr newSize, UIntPtr alignment)
		{
			return Binding.Baselib_Memory_AlignedReallocateDelegateField(ptr, newSize, alignment);
		}

		// Token: 0x060035E3 RID: 13795 RVA: 0x000AEC3B File Offset: 0x000ACE3B
		public static void Baselib_Memory_AlignedFree(IntPtr ptr)
		{
			Binding.Baselib_Memory_AlignedFreeDelegateField(ptr);
		}

		// Token: 0x060035E4 RID: 13796 RVA: 0x000AEC4B File Offset: 0x000ACE4B
		public unsafe static void Baselib_Memory_SetPageState(IntPtr addressOfFirstPage, ulong pageSize, ulong pageCount, Binding.Baselib_Memory_PageState pageState, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Memory_SetPageStateDelegateField(addressOfFirstPage, pageSize, pageCount, pageState, IL2CPP.Il2CppObjectBaseToPtr(errorState));
		}

		// Token: 0x060035E5 RID: 13797 RVA: 0x000AEC70 File Offset: 0x000ACE70
		public unsafe static void Baselib_NetworkAddress_Encode(Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_NetworkAddress_Family family, byte* ip, ushort port, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_NetworkAddress_EncodeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(dstAddress), family, IL2CPP.Il2CppObjectBaseToPtr(ip), port, IL2CPP.Il2CppObjectBaseToPtr(errorState));
		}

		// Token: 0x060035E6 RID: 13798 RVA: 0x000AEC9F File Offset: 0x000ACE9F
		public unsafe static void Baselib_NetworkAddress_Decode(Binding.Baselib_NetworkAddress* srcAddress, Binding.Baselib_NetworkAddress_Family* family, byte* ipAddressBuffer, uint ipAddressBufferLen, ushort* port, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_NetworkAddress_DecodeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(srcAddress), IL2CPP.Il2CppObjectBaseToPtr(family), IL2CPP.Il2CppObjectBaseToPtr(ipAddressBuffer), ipAddressBufferLen, IL2CPP.Il2CppObjectBaseToPtr(port), IL2CPP.Il2CppObjectBaseToPtr(errorState));
		}

		// Token: 0x060035E7 RID: 13799 RVA: 0x000AECDC File Offset: 0x000ACEDC
		public static Binding.Baselib_RegisteredNetwork_Endpoint Baselib_RegisteredNetwork_Endpoint_Empty()
		{
			Binding.Baselib_RegisteredNetwork_Endpoint baselib_RegisteredNetwork_Endpoint;
			Binding.Baselib_RegisteredNetwork_Endpoint_Empty_Injected(out baselib_RegisteredNetwork_Endpoint);
			return baselib_RegisteredNetwork_Endpoint;
		}

		// Token: 0x060035E8 RID: 13800 RVA: 0x000AECF1 File Offset: 0x000ACEF1
		public unsafe static void Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress(Binding.Baselib_RegisteredNetwork_Endpoint endpoint, Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_Injected(ref endpoint, dstAddress, errorState);
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x000AECFC File Offset: 0x000ACEFC
		public static void Baselib_Thread_YieldExecution()
		{
			Binding.Baselib_Thread_YieldExecutionDelegateField();
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x000AED08 File Offset: 0x000ACF08
		public static IntPtr Baselib_Thread_GetCurrentThreadId()
		{
			return Binding.Baselib_Thread_GetCurrentThreadIdDelegateField();
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x000AED14 File Offset: 0x000ACF14
		public static UIntPtr Baselib_TLS_Alloc()
		{
			return Binding.Baselib_TLS_AllocDelegateField();
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x000AED20 File Offset: 0x000ACF20
		public static void Baselib_TLS_Free(UIntPtr handle)
		{
			Binding.Baselib_TLS_FreeDelegateField(handle);
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x000AED30 File Offset: 0x000ACF30
		public static void Baselib_TLS_Set(UIntPtr handle, UIntPtr value)
		{
			Binding.Baselib_TLS_SetDelegateField(handle, value);
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x000AED44 File Offset: 0x000ACF44
		public static UIntPtr Baselib_TLS_Get(UIntPtr handle)
		{
			return Binding.Baselib_TLS_GetDelegateField(handle);
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x000AED54 File Offset: 0x000ACF54
		public static Binding.Baselib_Timer_TickToNanosecondConversionRatio Baselib_Timer_GetTicksToNanosecondsConversionRatio()
		{
			Binding.Baselib_Timer_TickToNanosecondConversionRatio baselib_Timer_TickToNanosecondConversionRatio;
			Binding.Baselib_Timer_GetTicksToNanosecondsConversionRatio_Injected(out baselib_Timer_TickToNanosecondConversionRatio);
			return baselib_Timer_TickToNanosecondConversionRatio;
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x000AED69 File Offset: 0x000ACF69
		public static ulong Baselib_Timer_GetHighPrecisionTimerTicks()
		{
			return Binding.Baselib_Timer_GetHighPrecisionTimerTicksDelegateField();
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x000AED75 File Offset: 0x000ACF75
		public static void Baselib_Timer_WaitForAtLeast(uint timeInMilliseconds)
		{
			Binding.Baselib_Timer_WaitForAtLeastDelegateField(timeInMilliseconds);
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x000AED85 File Offset: 0x000ACF85
		public static double Baselib_Timer_GetTimeSinceStartupInSeconds()
		{
			return Binding.Baselib_Timer_GetTimeSinceStartupInSecondsDelegateField();
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x000AED91 File Offset: 0x000ACF91
		public static void Baselib_RegisteredNetwork_Endpoint_Empty_Injected(out Binding.Baselib_RegisteredNetwork_Endpoint ret)
		{
			Binding.Baselib_RegisteredNetwork_Endpoint_Empty_InjectedDelegateField(out ret);
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x000AEDA1 File Offset: 0x000ACFA1
		public unsafe static void Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_Injected(ref Binding.Baselib_RegisteredNetwork_Endpoint endpoint, Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_InjectedDelegateField(ref endpoint, IL2CPP.Il2CppObjectBaseToPtr(dstAddress), IL2CPP.Il2CppObjectBaseToPtr(errorState));
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x000AEDC3 File Offset: 0x000ACFC3
		public static void Baselib_Timer_GetTicksToNanosecondsConversionRatio_Injected(out Binding.Baselib_Timer_TickToNanosecondConversionRatio ret)
		{
			Binding.Baselib_Timer_GetTicksToNanosecondsConversionRatio_InjectedDelegateField(out ret);
		}

		// Token: 0x04002361 RID: 9057
		private static readonly Binding.Baselib_ErrorState_ExplainDelegate Baselib_ErrorState_ExplainDelegateField = IL2CPP.ResolveICall<Binding.Baselib_ErrorState_ExplainDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_ErrorState_Explain");

		// Token: 0x04002362 RID: 9058
		private static readonly Binding.Baselib_Memory_GetPageSizeInfoDelegate Baselib_Memory_GetPageSizeInfoDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_GetPageSizeInfoDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_GetPageSizeInfo");

		// Token: 0x04002363 RID: 9059
		private static readonly Binding.Baselib_Memory_AllocateDelegate Baselib_Memory_AllocateDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_AllocateDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_Allocate");

		// Token: 0x04002364 RID: 9060
		private static readonly Binding.Baselib_Memory_ReallocateDelegate Baselib_Memory_ReallocateDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_ReallocateDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_Reallocate");

		// Token: 0x04002365 RID: 9061
		private static readonly Binding.Baselib_Memory_FreeDelegate Baselib_Memory_FreeDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_FreeDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_Free");

		// Token: 0x04002366 RID: 9062
		private static readonly Binding.Baselib_Memory_AlignedAllocateDelegate Baselib_Memory_AlignedAllocateDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_AlignedAllocateDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_AlignedAllocate");

		// Token: 0x04002367 RID: 9063
		private static readonly Binding.Baselib_Memory_AlignedReallocateDelegate Baselib_Memory_AlignedReallocateDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_AlignedReallocateDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_AlignedReallocate");

		// Token: 0x04002368 RID: 9064
		private static readonly Binding.Baselib_Memory_AlignedFreeDelegate Baselib_Memory_AlignedFreeDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_AlignedFreeDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_AlignedFree");

		// Token: 0x04002369 RID: 9065
		private static readonly Binding.Baselib_Memory_SetPageStateDelegate Baselib_Memory_SetPageStateDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Memory_SetPageStateDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Memory_SetPageState");

		// Token: 0x0400236A RID: 9066
		private static readonly Binding.Baselib_NetworkAddress_EncodeDelegate Baselib_NetworkAddress_EncodeDelegateField = IL2CPP.ResolveICall<Binding.Baselib_NetworkAddress_EncodeDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_NetworkAddress_Encode");

		// Token: 0x0400236B RID: 9067
		private static readonly Binding.Baselib_NetworkAddress_DecodeDelegate Baselib_NetworkAddress_DecodeDelegateField = IL2CPP.ResolveICall<Binding.Baselib_NetworkAddress_DecodeDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_NetworkAddress_Decode");

		// Token: 0x0400236C RID: 9068
		private static readonly Binding.Baselib_Thread_YieldExecutionDelegate Baselib_Thread_YieldExecutionDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Thread_YieldExecutionDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Thread_YieldExecution");

		// Token: 0x0400236D RID: 9069
		private static readonly Binding.Baselib_Thread_GetCurrentThreadIdDelegate Baselib_Thread_GetCurrentThreadIdDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Thread_GetCurrentThreadIdDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Thread_GetCurrentThreadId");

		// Token: 0x0400236E RID: 9070
		private static readonly Binding.Baselib_TLS_AllocDelegate Baselib_TLS_AllocDelegateField = IL2CPP.ResolveICall<Binding.Baselib_TLS_AllocDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_TLS_Alloc");

		// Token: 0x0400236F RID: 9071
		private static readonly Binding.Baselib_TLS_FreeDelegate Baselib_TLS_FreeDelegateField = IL2CPP.ResolveICall<Binding.Baselib_TLS_FreeDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_TLS_Free");

		// Token: 0x04002370 RID: 9072
		private static readonly Binding.Baselib_TLS_SetDelegate Baselib_TLS_SetDelegateField = IL2CPP.ResolveICall<Binding.Baselib_TLS_SetDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_TLS_Set");

		// Token: 0x04002371 RID: 9073
		private static readonly Binding.Baselib_TLS_GetDelegate Baselib_TLS_GetDelegateField = IL2CPP.ResolveICall<Binding.Baselib_TLS_GetDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_TLS_Get");

		// Token: 0x04002372 RID: 9074
		private static readonly Binding.Baselib_Timer_GetHighPrecisionTimerTicksDelegate Baselib_Timer_GetHighPrecisionTimerTicksDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Timer_GetHighPrecisionTimerTicksDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Timer_GetHighPrecisionTimerTicks");

		// Token: 0x04002373 RID: 9075
		private static readonly Binding.Baselib_Timer_WaitForAtLeastDelegate Baselib_Timer_WaitForAtLeastDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Timer_WaitForAtLeastDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Timer_WaitForAtLeast");

		// Token: 0x04002374 RID: 9076
		private static readonly Binding.Baselib_Timer_GetTimeSinceStartupInSecondsDelegate Baselib_Timer_GetTimeSinceStartupInSecondsDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Timer_GetTimeSinceStartupInSecondsDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Timer_GetTimeSinceStartupInSeconds");

		// Token: 0x04002375 RID: 9077
		private static readonly Binding.Baselib_RegisteredNetwork_Endpoint_Empty_InjectedDelegate Baselib_RegisteredNetwork_Endpoint_Empty_InjectedDelegateField = IL2CPP.ResolveICall<Binding.Baselib_RegisteredNetwork_Endpoint_Empty_InjectedDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_RegisteredNetwork_Endpoint_Empty_Injected");

		// Token: 0x04002376 RID: 9078
		private static readonly Binding.Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_InjectedDelegate Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_InjectedDelegateField = IL2CPP.ResolveICall<Binding.Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_InjectedDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_Injected");

		// Token: 0x04002377 RID: 9079
		private static readonly Binding.Baselib_Timer_GetTicksToNanosecondsConversionRatio_InjectedDelegate Baselib_Timer_GetTicksToNanosecondsConversionRatio_InjectedDelegateField = IL2CPP.ResolveICall<Binding.Baselib_Timer_GetTicksToNanosecondsConversionRatio_InjectedDelegate>("Unity.Baselib.LowLevel.Binding::Baselib_Timer_GetTicksToNanosecondsConversionRatio_Injected");

		// Token: 0x02000A05 RID: 2565
		public enum Baselib_ErrorCode
		{
			// Token: 0x04002379 RID: 9081
			Success,
			// Token: 0x0400237A RID: 9082
			OutOfMemory = 16777216,
			// Token: 0x0400237B RID: 9083
			OutOfSystemResources,
			// Token: 0x0400237C RID: 9084
			InvalidAddressRange,
			// Token: 0x0400237D RID: 9085
			InvalidArgument,
			// Token: 0x0400237E RID: 9086
			InvalidBufferSize,
			// Token: 0x0400237F RID: 9087
			InvalidState,
			// Token: 0x04002380 RID: 9088
			NotSupported,
			// Token: 0x04002381 RID: 9089
			Timeout,
			// Token: 0x04002382 RID: 9090
			UnsupportedAlignment = 33554432,
			// Token: 0x04002383 RID: 9091
			InvalidPageSize,
			// Token: 0x04002384 RID: 9092
			InvalidPageCount,
			// Token: 0x04002385 RID: 9093
			UnsupportedPageState,
			// Token: 0x04002386 RID: 9094
			ThreadCannotJoinSelf = 50331648,
			// Token: 0x04002387 RID: 9095
			NetworkInitializationError = 67108864,
			// Token: 0x04002388 RID: 9096
			AddressInUse,
			// Token: 0x04002389 RID: 9097
			AddressUnreachable,
			// Token: 0x0400238A RID: 9098
			AddressFamilyNotSupported,
			// Token: 0x0400238B RID: 9099
			Disconnected,
			// Token: 0x0400238C RID: 9100
			InvalidPathname = 83886080,
			// Token: 0x0400238D RID: 9101
			RequestedAccessIsNotAllowed,
			// Token: 0x0400238E RID: 9102
			IOError,
			// Token: 0x0400238F RID: 9103
			FailedToOpenDynamicLibrary = 100663296,
			// Token: 0x04002390 RID: 9104
			FunctionNotFound,
			// Token: 0x04002391 RID: 9105
			UnexpectedError = -1
		}

		// Token: 0x02000A06 RID: 2566
		public enum Baselib_ErrorState_NativeErrorCodeType : byte
		{
			// Token: 0x04002393 RID: 9107
			None,
			// Token: 0x04002394 RID: 9108
			PlatformDefined
		}

		// Token: 0x02000A07 RID: 2567
		public enum Baselib_ErrorState_ExtraInformationType : byte
		{
			// Token: 0x04002396 RID: 9110
			None,
			// Token: 0x04002397 RID: 9111
			StaticString,
			// Token: 0x04002398 RID: 9112
			GenerationCounter
		}

		// Token: 0x02000A08 RID: 2568
		public struct Baselib_ErrorState
		{
		}

		// Token: 0x02000A09 RID: 2569
		public enum Baselib_ErrorState_ExplainVerbosity
		{
			// Token: 0x0400239A RID: 9114
			ErrorType,
			// Token: 0x0400239B RID: 9115
			ErrorType_SourceLocation_Explanation
		}

		// Token: 0x02000A0A RID: 2570
		public enum Baselib_FileIO_OpenFlags : uint
		{
			// Token: 0x0400239D RID: 9117
			Read = 1U,
			// Token: 0x0400239E RID: 9118
			Write,
			// Token: 0x0400239F RID: 9119
			OpenAlways = 4U,
			// Token: 0x040023A0 RID: 9120
			CreateAlways = 8U
		}

		// Token: 0x02000A0B RID: 2571
		public enum Baselib_FileIO_Priority
		{
			// Token: 0x040023A2 RID: 9122
			Normal,
			// Token: 0x040023A3 RID: 9123
			High
		}

		// Token: 0x02000A0C RID: 2572
		public enum Baselib_FileIO_EventQueue_ResultType
		{
			// Token: 0x040023A5 RID: 9125
			Baselib_FileIO_EventQueue_Callback = 1,
			// Token: 0x040023A6 RID: 9126
			Baselib_FileIO_EventQueue_OpenFile,
			// Token: 0x040023A7 RID: 9127
			Baselib_FileIO_EventQueue_ReadFile,
			// Token: 0x040023A8 RID: 9128
			Baselib_FileIO_EventQueue_CloseFile
		}

		// Token: 0x02000A0D RID: 2573
		public struct Baselib_FileIO_EventQueue_Result_OpenFile
		{
		}

		// Token: 0x02000A0E RID: 2574
		public struct Baselib_FileIO_EventQueue_Result_ReadFile
		{
		}

		// Token: 0x02000A0F RID: 2575
		[StructLayout(2)]
		public struct Baselib_FileIO_EventQueue_Result
		{
		}

		// Token: 0x02000A10 RID: 2576
		public struct Baselib_Memory_PageSizeInfo
		{
		}

		// Token: 0x02000A11 RID: 2577
		public enum Baselib_Memory_PageState
		{
			// Token: 0x040023AA RID: 9130
			Reserved,
			// Token: 0x040023AB RID: 9131
			NoAccess,
			// Token: 0x040023AC RID: 9132
			ReadOnly,
			// Token: 0x040023AD RID: 9133
			ReadWrite = 4,
			// Token: 0x040023AE RID: 9134
			ReadOnly_Executable = 18,
			// Token: 0x040023AF RID: 9135
			ReadWrite_Executable = 20
		}

		// Token: 0x02000A12 RID: 2578
		public enum Baselib_NetworkAddress_Family
		{
			// Token: 0x040023B1 RID: 9137
			Invalid,
			// Token: 0x040023B2 RID: 9138
			IPv4,
			// Token: 0x040023B3 RID: 9139
			IPv6
		}

		// Token: 0x02000A13 RID: 2579
		[StructLayout(2)]
		public struct Baselib_NetworkAddress
		{
		}

		// Token: 0x02000A14 RID: 2580
		public enum Baselib_NetworkAddress_AddressReuse
		{
			// Token: 0x040023B5 RID: 9141
			DoNotAllow,
			// Token: 0x040023B6 RID: 9142
			Allow
		}

		// Token: 0x02000A15 RID: 2581
		public struct Baselib_RegisteredNetwork_Endpoint
		{
		}

		// Token: 0x02000A16 RID: 2582
		public enum Baselib_RegisteredNetwork_CompletionStatus
		{
			// Token: 0x040023B8 RID: 9144
			Failed,
			// Token: 0x040023B9 RID: 9145
			Success
		}

		// Token: 0x02000A17 RID: 2583
		public enum Baselib_RegisteredNetwork_ProcessStatus
		{
			// Token: 0x040023BB RID: 9147
			NonePendingImmediately,
			// Token: 0x040023BC RID: 9148
			Done = 0,
			// Token: 0x040023BD RID: 9149
			Pending
		}

		// Token: 0x02000A18 RID: 2584
		public enum Baselib_RegisteredNetwork_CompletionQueueStatus
		{
			// Token: 0x040023BF RID: 9151
			NoResultsAvailable,
			// Token: 0x040023C0 RID: 9152
			ResultsAvailable
		}

		// Token: 0x02000A19 RID: 2585
		public enum Baselib_Socket_Protocol
		{
			// Token: 0x040023C2 RID: 9154
			UDP = 1,
			// Token: 0x040023C3 RID: 9155
			TCP
		}

		// Token: 0x02000A1A RID: 2586
		public enum Baselib_Socket_PollEvents
		{
			// Token: 0x040023C5 RID: 9157
			Readable = 1,
			// Token: 0x040023C6 RID: 9158
			Writable,
			// Token: 0x040023C7 RID: 9159
			Connected = 4
		}

		// Token: 0x02000A1B RID: 2587
		public struct Baselib_Timer_TickToNanosecondConversionRatio
		{
		}

		// Token: 0x02000A1C RID: 2588
		// (Invoke) Token: 0x060035F7 RID: 13815
		private delegate uint Baselib_ErrorState_ExplainDelegate(IntPtr errorState, IntPtr buffer, uint bufferLen, Binding.Baselib_ErrorState_ExplainVerbosity verbosity);

		// Token: 0x02000A1D RID: 2589
		// (Invoke) Token: 0x060035F9 RID: 13817
		private delegate void Baselib_Memory_GetPageSizeInfoDelegate(IntPtr outPagesSizeInfo);

		// Token: 0x02000A1E RID: 2590
		// (Invoke) Token: 0x060035FB RID: 13819
		private delegate IntPtr Baselib_Memory_AllocateDelegate(UIntPtr size);

		// Token: 0x02000A1F RID: 2591
		// (Invoke) Token: 0x060035FD RID: 13821
		private delegate IntPtr Baselib_Memory_ReallocateDelegate(IntPtr ptr, UIntPtr newSize);

		// Token: 0x02000A20 RID: 2592
		// (Invoke) Token: 0x060035FF RID: 13823
		private delegate void Baselib_Memory_FreeDelegate(IntPtr ptr);

		// Token: 0x02000A21 RID: 2593
		// (Invoke) Token: 0x06003601 RID: 13825
		private delegate IntPtr Baselib_Memory_AlignedAllocateDelegate(UIntPtr size, UIntPtr alignment);

		// Token: 0x02000A22 RID: 2594
		// (Invoke) Token: 0x06003603 RID: 13827
		private delegate IntPtr Baselib_Memory_AlignedReallocateDelegate(IntPtr ptr, UIntPtr newSize, UIntPtr alignment);

		// Token: 0x02000A23 RID: 2595
		// (Invoke) Token: 0x06003605 RID: 13829
		private delegate void Baselib_Memory_AlignedFreeDelegate(IntPtr ptr);

		// Token: 0x02000A24 RID: 2596
		// (Invoke) Token: 0x06003607 RID: 13831
		private delegate void Baselib_Memory_SetPageStateDelegate(IntPtr addressOfFirstPage, ulong pageSize, ulong pageCount, Binding.Baselib_Memory_PageState pageState, IntPtr errorState);

		// Token: 0x02000A25 RID: 2597
		// (Invoke) Token: 0x06003609 RID: 13833
		private delegate void Baselib_NetworkAddress_EncodeDelegate(IntPtr dstAddress, Binding.Baselib_NetworkAddress_Family family, IntPtr ip, ushort port, IntPtr errorState);

		// Token: 0x02000A26 RID: 2598
		// (Invoke) Token: 0x0600360B RID: 13835
		private delegate void Baselib_NetworkAddress_DecodeDelegate(IntPtr srcAddress, IntPtr family, IntPtr ipAddressBuffer, uint ipAddressBufferLen, IntPtr port, IntPtr errorState);

		// Token: 0x02000A27 RID: 2599
		// (Invoke) Token: 0x0600360D RID: 13837
		private delegate void Baselib_Thread_YieldExecutionDelegate();

		// Token: 0x02000A28 RID: 2600
		// (Invoke) Token: 0x0600360F RID: 13839
		private delegate IntPtr Baselib_Thread_GetCurrentThreadIdDelegate();

		// Token: 0x02000A29 RID: 2601
		// (Invoke) Token: 0x06003611 RID: 13841
		private delegate UIntPtr Baselib_TLS_AllocDelegate();

		// Token: 0x02000A2A RID: 2602
		// (Invoke) Token: 0x06003613 RID: 13843
		private delegate void Baselib_TLS_FreeDelegate(UIntPtr handle);

		// Token: 0x02000A2B RID: 2603
		// (Invoke) Token: 0x06003615 RID: 13845
		private delegate void Baselib_TLS_SetDelegate(UIntPtr handle, UIntPtr value);

		// Token: 0x02000A2C RID: 2604
		// (Invoke) Token: 0x06003617 RID: 13847
		private delegate UIntPtr Baselib_TLS_GetDelegate(UIntPtr handle);

		// Token: 0x02000A2D RID: 2605
		// (Invoke) Token: 0x06003619 RID: 13849
		private delegate ulong Baselib_Timer_GetHighPrecisionTimerTicksDelegate();

		// Token: 0x02000A2E RID: 2606
		// (Invoke) Token: 0x0600361B RID: 13851
		private delegate void Baselib_Timer_WaitForAtLeastDelegate(uint timeInMilliseconds);

		// Token: 0x02000A2F RID: 2607
		// (Invoke) Token: 0x0600361D RID: 13853
		private delegate double Baselib_Timer_GetTimeSinceStartupInSecondsDelegate();

		// Token: 0x02000A30 RID: 2608
		// (Invoke) Token: 0x0600361F RID: 13855
		private delegate void Baselib_RegisteredNetwork_Endpoint_Empty_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000A31 RID: 2609
		// (Invoke) Token: 0x06003621 RID: 13857
		private delegate void Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_InjectedDelegate(IntPtr endpoint, IntPtr dstAddress, IntPtr errorState);

		// Token: 0x02000A32 RID: 2610
		// (Invoke) Token: 0x06003623 RID: 13859
		private delegate void Baselib_Timer_GetTicksToNanosecondsConversionRatio_InjectedDelegate([Out] IntPtr ret);
	}
}
