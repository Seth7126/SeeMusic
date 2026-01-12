using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200010C RID: 268
	public class TraceEventCache : Object
	{
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x0004AF84 File Offset: 0x00049184
		public unsafe Guid ActivityId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578945, XrefRangeEnd = 578951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_get_ActivityId_Internal_get_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x0004AFD4 File Offset: 0x000491D4
		public unsafe string Callstack
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 578953, RefRangeEnd = 578954, XrefRangeStart = 578951, XrefRangeEnd = 578953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_get_Callstack_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x0004B020 File Offset: 0x00049220
		public unsafe Stack LogicalOperationStack
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 578957, RefRangeEnd = 578958, XrefRangeStart = 578954, XrefRangeEnd = 578957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_get_LogicalOperationStack_Public_get_Stack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr3) : null;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x0004B078 File Offset: 0x00049278
		public unsafe DateTime DateTime
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 578966, RefRangeEnd = 578967, XrefRangeStart = 578958, XrefRangeEnd = 578966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_get_DateTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x0004B0C8 File Offset: 0x000492C8
		public unsafe int ProcessId
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 578971, RefRangeEnd = 578972, XrefRangeStart = 578967, XrefRangeEnd = 578971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_get_ProcessId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x0004B118 File Offset: 0x00049318
		public unsafe string ThreadId
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 578979, RefRangeEnd = 578980, XrefRangeStart = 578972, XrefRangeEnd = 578979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_get_ThreadId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x0004B164 File Offset: 0x00049364
		public unsafe long Timestamp
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 578984, RefRangeEnd = 578985, XrefRangeStart = 578980, XrefRangeEnd = 578984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_get_Timestamp_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0004B1B4 File Offset: 0x000493B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 579000, RefRangeEnd = 579004, XrefRangeStart = 578985, XrefRangeEnd = 579000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitProcessInfo()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_InitProcessInfo_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0004B1E8 File Offset: 0x000493E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 578971, RefRangeEnd = 578972, XrefRangeStart = 578971, XrefRangeEnd = 578972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetProcessId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_GetProcessId_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0004B22C File Offset: 0x0004942C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 579004, XrefRangeEnd = 579008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetProcessName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_GetProcessName_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0004B268 File Offset: 0x00049468
		[CallerCount(124)]
		[CachedScanResults(RefRangeStart = 579011, RefRangeEnd = 579135, XrefRangeStart = 579008, XrefRangeEnd = 579011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetThreadId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr_GetThreadId_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0004B2AC File Offset: 0x000494AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 579140, RefRangeEnd = 579146, XrefRangeStart = 579135, XrefRangeEnd = 579140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TraceEventCache()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceEventCache.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0004B2F8 File Offset: 0x000494F8
		// Note: this type is marked as 'beforefieldinit'.
		static TraceEventCache()
		{
			Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "TraceEventCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr);
			TraceEventCache.NativeFieldInfoPtr_processId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, "processId");
			TraceEventCache.NativeFieldInfoPtr_processName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, "processName");
			TraceEventCache.NativeFieldInfoPtr_timeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, "timeStamp");
			TraceEventCache.NativeFieldInfoPtr_dateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, "dateTime");
			TraceEventCache.NativeFieldInfoPtr_stackTrace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, "stackTrace");
			TraceEventCache.NativeMethodInfoPtr_get_ActivityId_Internal_get_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665087);
			TraceEventCache.NativeMethodInfoPtr_get_Callstack_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665088);
			TraceEventCache.NativeMethodInfoPtr_get_LogicalOperationStack_Public_get_Stack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665089);
			TraceEventCache.NativeMethodInfoPtr_get_DateTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665090);
			TraceEventCache.NativeMethodInfoPtr_get_ProcessId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665091);
			TraceEventCache.NativeMethodInfoPtr_get_ThreadId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665092);
			TraceEventCache.NativeMethodInfoPtr_get_Timestamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665093);
			TraceEventCache.NativeMethodInfoPtr_InitProcessInfo_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665094);
			TraceEventCache.NativeMethodInfoPtr_GetProcessId_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665095);
			TraceEventCache.NativeMethodInfoPtr_GetProcessName_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665096);
			TraceEventCache.NativeMethodInfoPtr_GetThreadId_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665097);
			TraceEventCache.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceEventCache>.NativeClassPtr, 100665098);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0000257C File Offset: 0x0000077C
		public TraceEventCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0004B47C File Offset: 0x0004967C
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x0004B49A File Offset: 0x0004969A
		public unsafe static int processId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TraceEventCache.NativeFieldInfoPtr_processId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceEventCache.NativeFieldInfoPtr_processId, (void*)(&value));
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x0004B4AC File Offset: 0x000496AC
		// (set) Token: 0x06000E94 RID: 3732 RVA: 0x0004B4CC File Offset: 0x000496CC
		public unsafe static string processName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TraceEventCache.NativeFieldInfoPtr_processName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceEventCache.NativeFieldInfoPtr_processName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x0004B4E4 File Offset: 0x000496E4
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x0004B50C File Offset: 0x0004970C
		public unsafe long timeStamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceEventCache.NativeFieldInfoPtr_timeStamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceEventCache.NativeFieldInfoPtr_timeStamp)) = value;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0004B530 File Offset: 0x00049730
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x0004B558 File Offset: 0x00049758
		public unsafe DateTime dateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceEventCache.NativeFieldInfoPtr_dateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceEventCache.NativeFieldInfoPtr_dateTime)) = value;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x0004B57C File Offset: 0x0004977C
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x0004B5A5 File Offset: 0x000497A5
		public unsafe string stackTrace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceEventCache.NativeFieldInfoPtr_stackTrace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TraceEventCache.NativeFieldInfoPtr_stackTrace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeFieldInfoPtr_processId;

		// Token: 0x04000B53 RID: 2899
		private static readonly IntPtr NativeFieldInfoPtr_processName;

		// Token: 0x04000B54 RID: 2900
		private static readonly IntPtr NativeFieldInfoPtr_timeStamp;

		// Token: 0x04000B55 RID: 2901
		private static readonly IntPtr NativeFieldInfoPtr_dateTime;

		// Token: 0x04000B56 RID: 2902
		private static readonly IntPtr NativeFieldInfoPtr_stackTrace;

		// Token: 0x04000B57 RID: 2903
		private static readonly IntPtr NativeMethodInfoPtr_get_ActivityId_Internal_get_Guid_0;

		// Token: 0x04000B58 RID: 2904
		private static readonly IntPtr NativeMethodInfoPtr_get_Callstack_Public_get_String_0;

		// Token: 0x04000B59 RID: 2905
		private static readonly IntPtr NativeMethodInfoPtr_get_LogicalOperationStack_Public_get_Stack_0;

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTime_Public_get_DateTime_0;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessId_Public_get_Int32_0;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeMethodInfoPtr_get_ThreadId_Public_get_String_0;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeMethodInfoPtr_get_Timestamp_Public_get_Int64_0;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeMethodInfoPtr_InitProcessInfo_Private_Static_Void_0;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessId_Internal_Static_Int32_0;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessName_Internal_Static_String_0;

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeMethodInfoPtr_GetThreadId_Internal_Static_Int32_0;

		// Token: 0x04000B62 RID: 2914
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
