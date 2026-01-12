using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;

namespace Unity.Profiling
{
	// Token: 0x0200000F RID: 15
	[StructLayout(2)]
	public struct ProfilerRecorder
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00002B9C File Offset: 0x00000D9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 748493, RefRangeEnd = 748497, XrefRangeStart = 748491, XrefRangeEnd = 748493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilerRecorder(Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle statHandle, int capacity = 1, ProfilerRecorderOptions options = ProfilerRecorderOptions.Default)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref statHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr__ctor_Public_Void_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002C08 File Offset: 0x00000E08
		public unsafe bool Valid
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 748497, RefRangeEnd = 748505, XrefRangeStart = 748497, XrefRangeEnd = 748497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_get_Valid_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002C4C File Offset: 0x00000E4C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 748507, RefRangeEnd = 748511, XrefRangeStart = 748505, XrefRangeEnd = 748507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_Start_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002C80 File Offset: 0x00000E80
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 748513, RefRangeEnd = 748517, XrefRangeStart = 748511, XrefRangeEnd = 748513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_Stop_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002CB4 File Offset: 0x00000EB4
		public unsafe long LastValue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 748519, RefRangeEnd = 748521, XrefRangeStart = 748517, XrefRangeEnd = 748519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_get_LastValue_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public unsafe int Count
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 748523, RefRangeEnd = 748525, XrefRangeStart = 748521, XrefRangeEnd = 748523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002D3C File Offset: 0x00000F3C
		public unsafe bool IsRunning
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 748527, RefRangeEnd = 748528, XrefRangeStart = 748525, XrefRangeEnd = 748527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002D80 File Offset: 0x00000F80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 748530, RefRangeEnd = 748532, XrefRangeStart = 748528, XrefRangeEnd = 748530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilerRecorderSample GetSample(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetSample_Public_ProfilerRecorderSample_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002DD4 File Offset: 0x00000FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748532, XrefRangeEnd = 748534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProfilerRecorder Create(Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref statHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSampleCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_Create_Private_Static_ProfilerRecorder_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002E50 File Offset: 0x00001050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748534, XrefRangeEnd = 748536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Control(ProfilerRecorder handle, ProfilerRecorder.ControlOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_Control_Private_Static_Void_ProfilerRecorder_ControlOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002EA8 File Offset: 0x000010A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748536, XrefRangeEnd = 748538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetLastValue(ProfilerRecorder handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetLastValue_Private_Static_Int64_ProfilerRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002EFC File Offset: 0x000010FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748538, XrefRangeEnd = 748540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCount(ProfilerRecorder handle, ProfilerRecorder.CountOptions countOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetCount_Private_Static_Int32_ProfilerRecorder_CountOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002F64 File Offset: 0x00001164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748540, XrefRangeEnd = 748542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetValid(ProfilerRecorder handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetValid_Private_Static_Boolean_ProfilerRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002FB8 File Offset: 0x000011B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748542, XrefRangeEnd = 748544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetRunning(ProfilerRecorder handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetRunning_Private_Static_Boolean_ProfilerRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000300C File Offset: 0x0000120C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748544, XrefRangeEnd = 748546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProfilerRecorderSample GetSampleInternal(ProfilerRecorder handle, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetSampleInternal_Private_Static_ProfilerRecorderSample_ProfilerRecorder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003074 File Offset: 0x00001274
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 748548, RefRangeEnd = 748550, XrefRangeStart = 748546, XrefRangeEnd = 748548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000030A8 File Offset: 0x000012A8
		[CallerCount(0)]
		public unsafe void CheckInitializedAndThrow()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_CheckInitializedAndThrow_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000030DC File Offset: 0x000012DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748550, XrefRangeEnd = 748552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Create_Injected(ref Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options, out ProfilerRecorder ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &statHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSampleCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_Create_Injected_Private_Static_Void_byref_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_byref_ProfilerRecorder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000315C File Offset: 0x0000135C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748552, XrefRangeEnd = 748554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Control_Injected(ref ProfilerRecorder handle, ProfilerRecorder.ControlOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_Control_Injected_Private_Static_Void_byref_ProfilerRecorder_ControlOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000031B8 File Offset: 0x000013B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748554, XrefRangeEnd = 748556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetLastValue_Injected(ref ProfilerRecorder handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetLastValue_Injected_Private_Static_Int64_byref_ProfilerRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000320C File Offset: 0x0000140C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748556, XrefRangeEnd = 748558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCount_Injected(ref ProfilerRecorder handle, ProfilerRecorder.CountOptions countOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetCount_Injected_Private_Static_Int32_byref_ProfilerRecorder_CountOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003274 File Offset: 0x00001474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748558, XrefRangeEnd = 748560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetValid_Injected(ref ProfilerRecorder handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetValid_Injected_Private_Static_Boolean_byref_ProfilerRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000032C8 File Offset: 0x000014C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748560, XrefRangeEnd = 748562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetRunning_Injected(ref ProfilerRecorder handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetRunning_Injected_Private_Static_Boolean_byref_ProfilerRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000331C File Offset: 0x0000151C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748562, XrefRangeEnd = 748564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSampleInternal_Injected(ref ProfilerRecorder handle, int index, out ProfilerRecorderSample ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorder.NativeMethodInfoPtr_GetSampleInternal_Injected_Private_Static_Void_byref_ProfilerRecorder_Int32_byref_ProfilerRecorderSample_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000338C File Offset: 0x0000158C
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilerRecorder()
		{
			Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Profiling", "ProfilerRecorder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr);
			ProfilerRecorder.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, "handle");
			ProfilerRecorder.NativeFieldInfoPtr_SharedRecorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, "SharedRecorder");
			ProfilerRecorder.NativeMethodInfoPtr__ctor_Public_Void_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663316);
			ProfilerRecorder.NativeMethodInfoPtr_get_Valid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663317);
			ProfilerRecorder.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663318);
			ProfilerRecorder.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663319);
			ProfilerRecorder.NativeMethodInfoPtr_get_LastValue_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663320);
			ProfilerRecorder.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663321);
			ProfilerRecorder.NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663322);
			ProfilerRecorder.NativeMethodInfoPtr_GetSample_Public_ProfilerRecorderSample_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663323);
			ProfilerRecorder.NativeMethodInfoPtr_Create_Private_Static_ProfilerRecorder_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663324);
			ProfilerRecorder.NativeMethodInfoPtr_Control_Private_Static_Void_ProfilerRecorder_ControlOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663325);
			ProfilerRecorder.NativeMethodInfoPtr_GetLastValue_Private_Static_Int64_ProfilerRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663326);
			ProfilerRecorder.NativeMethodInfoPtr_GetCount_Private_Static_Int32_ProfilerRecorder_CountOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663327);
			ProfilerRecorder.NativeMethodInfoPtr_GetValid_Private_Static_Boolean_ProfilerRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663328);
			ProfilerRecorder.NativeMethodInfoPtr_GetRunning_Private_Static_Boolean_ProfilerRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663329);
			ProfilerRecorder.NativeMethodInfoPtr_GetSampleInternal_Private_Static_ProfilerRecorderSample_ProfilerRecorder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663330);
			ProfilerRecorder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663331);
			ProfilerRecorder.NativeMethodInfoPtr_CheckInitializedAndThrow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663332);
			ProfilerRecorder.NativeMethodInfoPtr_Create_Injected_Private_Static_Void_byref_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_byref_ProfilerRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663333);
			ProfilerRecorder.NativeMethodInfoPtr_Control_Injected_Private_Static_Void_byref_ProfilerRecorder_ControlOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663334);
			ProfilerRecorder.NativeMethodInfoPtr_GetLastValue_Injected_Private_Static_Int64_byref_ProfilerRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663335);
			ProfilerRecorder.NativeMethodInfoPtr_GetCount_Injected_Private_Static_Int32_byref_ProfilerRecorder_CountOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663336);
			ProfilerRecorder.NativeMethodInfoPtr_GetValid_Injected_Private_Static_Boolean_byref_ProfilerRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663337);
			ProfilerRecorder.NativeMethodInfoPtr_GetRunning_Injected_Private_Static_Boolean_byref_ProfilerRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663338);
			ProfilerRecorder.NativeMethodInfoPtr_GetSampleInternal_Injected_Private_Static_Void_byref_ProfilerRecorder_Int32_byref_ProfilerRecorderSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, 100663339);
			ProfilerRecorder.GetValueUnitType_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.GetValueUnitType_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::GetValueUnitType_Injected");
			ProfilerRecorder.GetValueDataType_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.GetValueDataType_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::GetValueDataType_Injected");
			ProfilerRecorder.GetCurrentValue_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.GetCurrentValue_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::GetCurrentValue_Injected");
			ProfilerRecorder.GetCurrentValueAsDouble_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.GetCurrentValueAsDouble_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::GetCurrentValueAsDouble_Injected");
			ProfilerRecorder.GetLastValueAsDouble_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.GetLastValueAsDouble_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::GetLastValueAsDouble_Injected");
			ProfilerRecorder.GetWrapped_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.GetWrapped_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::GetWrapped_Injected");
			ProfilerRecorder.CopyTo_List_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.CopyTo_List_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::CopyTo_List_Injected");
			ProfilerRecorder.CopyTo_Pointer_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorder.CopyTo_Pointer_InjectedDelegate>("Unity.Profiling.ProfilerRecorder::CopyTo_Pointer_Injected");
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000363C File Offset: 0x0000183C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProfilerRecorder>.NativeClassPtr, ref this));
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003650 File Offset: 0x00001850
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000366E File Offset: 0x0000186E
		public unsafe static ProfilerRecorderOptions SharedRecorder
		{
			get
			{
				ProfilerRecorderOptions profilerRecorderOptions;
				IL2CPP.il2cpp_field_static_get_value(ProfilerRecorder.NativeFieldInfoPtr_SharedRecorder, (void*)(&profilerRecorderOptions));
				return profilerRecorderOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProfilerRecorder.NativeFieldInfoPtr_SharedRecorder, (void*)(&value));
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003680 File Offset: 0x00001880
		public unsafe static ProfilerRecorder StartNew(ProfilerCategory category, string statName, [Optional] int capacity, [Optional] ProfilerRecorderOptions options)
		{
			char* ptr = statName;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			return new ProfilerRecorder(category, ptr, statName.Length, capacity, options | ProfilerRecorderOptions.StartImmediately);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000036B4 File Offset: 0x000018B4
		public static ProfilerRecorder StartNew(ProfilerMarker marker, [Optional] int capacity, [Optional] ProfilerRecorderOptions options)
		{
			return new ProfilerRecorder(marker, capacity, options | ProfilerRecorderOptions.StartImmediately);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000036D0 File Offset: 0x000018D0
		public static ProfilerRecorder StartNew()
		{
			return ProfilerRecorder.Create(default(Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle), 0, ProfilerRecorderOptions.StartImmediately);
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000036F4 File Offset: 0x000018F4
		public Unity.Profiling.LowLevel.ProfilerMarkerDataType DataType
		{
			get
			{
				this.CheckInitializedAndThrow();
				return ProfilerRecorder.GetValueDataType(this);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003718 File Offset: 0x00001918
		public ProfilerMarkerDataUnit UnitType
		{
			get
			{
				this.CheckInitializedAndThrow();
				return ProfilerRecorder.GetValueUnitType(this);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000373C File Offset: 0x0000193C
		public void Reset()
		{
			this.CheckInitializedAndThrow();
			ProfilerRecorder.Control(this, ProfilerRecorder.ControlOptions.Reset);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003754 File Offset: 0x00001954
		public long CurrentValue
		{
			get
			{
				this.CheckInitializedAndThrow();
				return ProfilerRecorder.GetCurrentValue(this);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003778 File Offset: 0x00001978
		public double CurrentValueAsDouble
		{
			get
			{
				this.CheckInitializedAndThrow();
				return ProfilerRecorder.GetCurrentValueAsDouble(this);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000379C File Offset: 0x0000199C
		public double LastValueAsDouble
		{
			get
			{
				this.CheckInitializedAndThrow();
				return ProfilerRecorder.GetLastValueAsDouble(this);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000037C0 File Offset: 0x000019C0
		public int Capacity
		{
			get
			{
				this.CheckInitializedAndThrow();
				return ProfilerRecorder.GetCount(this, ProfilerRecorder.CountOptions.MaxCount);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000037E8 File Offset: 0x000019E8
		public bool WrappedAround
		{
			get
			{
				this.CheckInitializedAndThrow();
				return ProfilerRecorder.GetWrapped(this);
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000380C File Offset: 0x00001A0C
		public void CopyTo(List<ProfilerRecorderSample> outSamples, [Optional] bool reset)
		{
			bool flag = outSamples == null;
			if (flag)
			{
				throw new ArgumentNullException("outSamples");
			}
			this.CheckInitializedAndThrow();
			ProfilerRecorder.CopyTo_List(this, outSamples, reset);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003844 File Offset: 0x00001A44
		public unsafe int CopyTo(ProfilerRecorderSample* dest, int destSize, [Optional] bool reset)
		{
			this.CheckInitializedWithParamsAndThrow(dest);
			return ProfilerRecorder.CopyTo_Pointer(this, dest, destSize, reset);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<ProfilerRecorderSample> ToArray()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003879 File Offset: 0x00001A79
		public void FilterToCurrentThread()
		{
			this.CheckInitializedAndThrow();
			ProfilerRecorder.Control(this, ProfilerRecorder.ControlOptions.SetFilterToCurrentThread);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003890 File Offset: 0x00001A90
		public void CollectFromAllThreads()
		{
			this.CheckInitializedAndThrow();
			ProfilerRecorder.Control(this, ProfilerRecorder.ControlOptions.SetToCollectFromAllThreads);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000038A7 File Offset: 0x00001AA7
		public static ProfilerMarkerDataUnit GetValueUnitType(ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetValueUnitType_Injected(ref handle);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000038B0 File Offset: 0x00001AB0
		public static Unity.Profiling.LowLevel.ProfilerMarkerDataType GetValueDataType(ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetValueDataType_Injected(ref handle);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000038B9 File Offset: 0x00001AB9
		public static long GetCurrentValue(ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetCurrentValue_Injected(ref handle);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000038C2 File Offset: 0x00001AC2
		public static double GetCurrentValueAsDouble(ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetCurrentValueAsDouble_Injected(ref handle);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000038CB File Offset: 0x00001ACB
		public static double GetLastValueAsDouble(ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetLastValueAsDouble_Injected(ref handle);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000038D4 File Offset: 0x00001AD4
		public static bool GetWrapped(ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetWrapped_Injected(ref handle);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000038DD File Offset: 0x00001ADD
		public static void CopyTo_List(ProfilerRecorder handle, List<ProfilerRecorderSample> outSamples, bool reset)
		{
			ProfilerRecorder.CopyTo_List_Injected(ref handle, outSamples, reset);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000038E8 File Offset: 0x00001AE8
		public unsafe static int CopyTo_Pointer(ProfilerRecorder handle, ProfilerRecorderSample* outSamples, int outSamplesSize, bool reset)
		{
			return ProfilerRecorder.CopyTo_Pointer_Injected(ref handle, outSamples, outSamplesSize, reset);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000038F4 File Offset: 0x00001AF4
		public unsafe void CheckInitializedWithParamsAndThrow(ProfilerRecorderSample* dest)
		{
			bool flag = this.handle == 0UL;
			if (flag)
			{
				throw new InvalidOperationException("ProfilerRecorder object is not initialized or has been disposed.");
			}
			bool flag2 = dest == null;
			if (flag2)
			{
				throw new ArgumentNullException("dest");
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000392F File Offset: 0x00001B2F
		public static ProfilerMarkerDataUnit GetValueUnitType_Injected(ref ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetValueUnitType_InjectedDelegateField(ref handle);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000393F File Offset: 0x00001B3F
		public static Unity.Profiling.LowLevel.ProfilerMarkerDataType GetValueDataType_Injected(ref ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetValueDataType_InjectedDelegateField(ref handle);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000394F File Offset: 0x00001B4F
		public static long GetCurrentValue_Injected(ref ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetCurrentValue_InjectedDelegateField(ref handle);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000395F File Offset: 0x00001B5F
		public static double GetCurrentValueAsDouble_Injected(ref ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetCurrentValueAsDouble_InjectedDelegateField(ref handle);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000396F File Offset: 0x00001B6F
		public static double GetLastValueAsDouble_Injected(ref ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetLastValueAsDouble_InjectedDelegateField(ref handle);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000397F File Offset: 0x00001B7F
		public static bool GetWrapped_Injected(ref ProfilerRecorder handle)
		{
			return ProfilerRecorder.GetWrapped_InjectedDelegateField(ref handle);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000398F File Offset: 0x00001B8F
		public static void CopyTo_List_Injected(ref ProfilerRecorder handle, List<ProfilerRecorderSample> outSamples, bool reset)
		{
			ProfilerRecorder.CopyTo_List_InjectedDelegateField(ref handle, IL2CPP.Il2CppObjectBaseToPtr(outSamples), reset);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000039AC File Offset: 0x00001BAC
		public unsafe static int CopyTo_Pointer_Injected(ref ProfilerRecorder handle, ProfilerRecorderSample* outSamples, int outSamplesSize, bool reset)
		{
			return ProfilerRecorder.CopyTo_Pointer_InjectedDelegateField(ref handle, IL2CPP.Il2CppObjectBaseToPtr(outSamples), outSamplesSize, reset);
		}

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr_SharedRecorder;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_get_Valid_Public_get_Boolean_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_get_LastValue_Public_get_Int64_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_GetSample_Public_ProfilerRecorderSample_Int32_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_ProfilerRecorder_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_Control_Private_Static_Void_ProfilerRecorder_ControlOptions_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_GetLastValue_Private_Static_Int64_ProfilerRecorder_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_GetCount_Private_Static_Int32_ProfilerRecorder_CountOptions_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_GetValid_Private_Static_Boolean_ProfilerRecorder_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_GetRunning_Private_Static_Boolean_ProfilerRecorder_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_GetSampleInternal_Private_Static_ProfilerRecorderSample_ProfilerRecorder_Int32_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_CheckInitializedAndThrow_Private_Void_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_Create_Injected_Private_Static_Void_byref_ProfilerRecorderHandle_Int32_ProfilerRecorderOptions_byref_ProfilerRecorder_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_Control_Injected_Private_Static_Void_byref_ProfilerRecorder_ControlOptions_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_GetLastValue_Injected_Private_Static_Int64_byref_ProfilerRecorder_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_GetCount_Injected_Private_Static_Int32_byref_ProfilerRecorder_CountOptions_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_GetValid_Injected_Private_Static_Boolean_byref_ProfilerRecorder_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_GetRunning_Injected_Private_Static_Boolean_byref_ProfilerRecorder_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_GetSampleInternal_Injected_Private_Static_Void_byref_ProfilerRecorder_Int32_byref_ProfilerRecorderSample_0;

		// Token: 0x04000051 RID: 81
		[FieldOffset(0)]
		public ulong handle;

		// Token: 0x04000052 RID: 82
		private static readonly ProfilerRecorder.GetValueUnitType_InjectedDelegate GetValueUnitType_InjectedDelegateField;

		// Token: 0x04000053 RID: 83
		private static readonly ProfilerRecorder.GetValueDataType_InjectedDelegate GetValueDataType_InjectedDelegateField;

		// Token: 0x04000054 RID: 84
		private static readonly ProfilerRecorder.GetCurrentValue_InjectedDelegate GetCurrentValue_InjectedDelegateField;

		// Token: 0x04000055 RID: 85
		private static readonly ProfilerRecorder.GetCurrentValueAsDouble_InjectedDelegate GetCurrentValueAsDouble_InjectedDelegateField;

		// Token: 0x04000056 RID: 86
		private static readonly ProfilerRecorder.GetLastValueAsDouble_InjectedDelegate GetLastValueAsDouble_InjectedDelegateField;

		// Token: 0x04000057 RID: 87
		private static readonly ProfilerRecorder.GetWrapped_InjectedDelegate GetWrapped_InjectedDelegateField;

		// Token: 0x04000058 RID: 88
		private static readonly ProfilerRecorder.CopyTo_List_InjectedDelegate CopyTo_List_InjectedDelegateField;

		// Token: 0x04000059 RID: 89
		private static readonly ProfilerRecorder.CopyTo_Pointer_InjectedDelegate CopyTo_Pointer_InjectedDelegateField;

		// Token: 0x02000010 RID: 16
		public enum ControlOptions
		{
			// Token: 0x0400005B RID: 91
			Start,
			// Token: 0x0400005C RID: 92
			Stop,
			// Token: 0x0400005D RID: 93
			Reset,
			// Token: 0x0400005E RID: 94
			Release = 4,
			// Token: 0x0400005F RID: 95
			SetFilterToCurrentThread,
			// Token: 0x04000060 RID: 96
			SetToCollectFromAllThreads
		}

		// Token: 0x02000011 RID: 17
		public enum CountOptions
		{
			// Token: 0x04000062 RID: 98
			Count,
			// Token: 0x04000063 RID: 99
			MaxCount
		}

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000086 RID: 134
		private delegate ProfilerMarkerDataUnit GetValueUnitType_InjectedDelegate(IntPtr handle);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000088 RID: 136
		private delegate Unity.Profiling.LowLevel.ProfilerMarkerDataType GetValueDataType_InjectedDelegate(IntPtr handle);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600008A RID: 138
		private delegate long GetCurrentValue_InjectedDelegate(IntPtr handle);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600008C RID: 140
		private delegate double GetCurrentValueAsDouble_InjectedDelegate(IntPtr handle);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600008E RID: 142
		private delegate double GetLastValueAsDouble_InjectedDelegate(IntPtr handle);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000090 RID: 144
		private delegate bool GetWrapped_InjectedDelegate(IntPtr handle);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000092 RID: 146
		private delegate void CopyTo_List_InjectedDelegate(IntPtr handle, IntPtr outSamples, bool reset);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000094 RID: 148
		private delegate int CopyTo_Pointer_InjectedDelegate(IntPtr handle, IntPtr outSamples, int outSamplesSize, bool reset);
	}
}
