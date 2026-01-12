using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200012E RID: 302
	public class ProcessThread : Component
	{
		// Token: 0x06001211 RID: 4625 RVA: 0x0005D690 File Offset: 0x0005B890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583816, XrefRangeEnd = 583820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessThread()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x0005D6DC File Offset: 0x0005B8DC
		public unsafe int BasePriority
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_BasePriority_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0005D72C File Offset: 0x0005B92C
		public unsafe int CurrentPriority
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_CurrentPriority_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x0005D77C File Offset: 0x0005B97C
		public unsafe int Id
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_Id_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000527 RID: 1319
		// (set) Token: 0x06001215 RID: 4629 RVA: 0x0005D7CC File Offset: 0x0005B9CC
		public unsafe int IdealProcessor
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_set_IdealProcessor_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x0005D820 File Offset: 0x0005BA20
		// (set) Token: 0x06001217 RID: 4631 RVA: 0x0005D870 File Offset: 0x0005BA70
		public unsafe bool PriorityBoostEnabled
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_PriorityBoostEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_set_PriorityBoostEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x0005D8C4 File Offset: 0x0005BAC4
		// (set) Token: 0x06001219 RID: 4633 RVA: 0x0005D914 File Offset: 0x0005BB14
		public unsafe ThreadPriorityLevel PriorityLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_PriorityLevel_Public_get_ThreadPriorityLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_set_PriorityLevel_Public_set_Void_ThreadPriorityLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0005D968 File Offset: 0x0005BB68
		public unsafe TimeSpan PrivilegedProcessorTime
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052B RID: 1323
		// (set) Token: 0x0600121B RID: 4635 RVA: 0x0005D9B8 File Offset: 0x0005BBB8
		public unsafe IntPtr ProcessorAffinity
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_set_ProcessorAffinity_Public_set_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600121C RID: 4636 RVA: 0x0005DA0C File Offset: 0x0005BC0C
		public unsafe IntPtr StartAddress
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_StartAddress_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x0005DA5C File Offset: 0x0005BC5C
		public unsafe DateTime StartTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583820, XrefRangeEnd = 583821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x0005DAAC File Offset: 0x0005BCAC
		public unsafe ThreadState ThreadState
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_ThreadState_Public_get_ThreadState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x0005DAFC File Offset: 0x0005BCFC
		public unsafe TimeSpan TotalProcessorTime
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x0005DB4C File Offset: 0x0005BD4C
		public unsafe TimeSpan UserProcessorTime
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x0005DB9C File Offset: 0x0005BD9C
		public unsafe ThreadWaitReason WaitReason
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_get_WaitReason_Public_get_ThreadWaitReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x0005DBEC File Offset: 0x0005BDEC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetIdealProcessor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessThread.NativeMethodInfoPtr_ResetIdealProcessor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0005DC30 File Offset: 0x0005BE30
		// Note: this type is marked as 'beforefieldinit'.
		static ProcessThread()
		{
			Il2CppClassPointerStore<ProcessThread>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ProcessThread");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr);
			ProcessThread.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665593);
			ProcessThread.NativeMethodInfoPtr_get_BasePriority_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665594);
			ProcessThread.NativeMethodInfoPtr_get_CurrentPriority_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665595);
			ProcessThread.NativeMethodInfoPtr_get_Id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665596);
			ProcessThread.NativeMethodInfoPtr_set_IdealProcessor_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665597);
			ProcessThread.NativeMethodInfoPtr_get_PriorityBoostEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665598);
			ProcessThread.NativeMethodInfoPtr_set_PriorityBoostEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665599);
			ProcessThread.NativeMethodInfoPtr_get_PriorityLevel_Public_get_ThreadPriorityLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665600);
			ProcessThread.NativeMethodInfoPtr_set_PriorityLevel_Public_set_Void_ThreadPriorityLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665601);
			ProcessThread.NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665602);
			ProcessThread.NativeMethodInfoPtr_set_ProcessorAffinity_Public_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665603);
			ProcessThread.NativeMethodInfoPtr_get_StartAddress_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665604);
			ProcessThread.NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665605);
			ProcessThread.NativeMethodInfoPtr_get_ThreadState_Public_get_ThreadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665606);
			ProcessThread.NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665607);
			ProcessThread.NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665608);
			ProcessThread.NativeMethodInfoPtr_get_WaitReason_Public_get_ThreadWaitReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665609);
			ProcessThread.NativeMethodInfoPtr_ResetIdealProcessor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessThread>.NativeClassPtr, 100665610);
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00030B70 File Offset: 0x0002ED70
		public ProcessThread(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E1F RID: 3615
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000E20 RID: 3616
		private static readonly IntPtr NativeMethodInfoPtr_get_BasePriority_Public_get_Int32_0;

		// Token: 0x04000E21 RID: 3617
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentPriority_Public_get_Int32_0;

		// Token: 0x04000E22 RID: 3618
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_Int32_0;

		// Token: 0x04000E23 RID: 3619
		private static readonly IntPtr NativeMethodInfoPtr_set_IdealProcessor_Public_set_Void_Int32_0;

		// Token: 0x04000E24 RID: 3620
		private static readonly IntPtr NativeMethodInfoPtr_get_PriorityBoostEnabled_Public_get_Boolean_0;

		// Token: 0x04000E25 RID: 3621
		private static readonly IntPtr NativeMethodInfoPtr_set_PriorityBoostEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04000E26 RID: 3622
		private static readonly IntPtr NativeMethodInfoPtr_get_PriorityLevel_Public_get_ThreadPriorityLevel_0;

		// Token: 0x04000E27 RID: 3623
		private static readonly IntPtr NativeMethodInfoPtr_set_PriorityLevel_Public_set_Void_ThreadPriorityLevel_0;

		// Token: 0x04000E28 RID: 3624
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivilegedProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000E29 RID: 3625
		private static readonly IntPtr NativeMethodInfoPtr_set_ProcessorAffinity_Public_set_Void_IntPtr_0;

		// Token: 0x04000E2A RID: 3626
		private static readonly IntPtr NativeMethodInfoPtr_get_StartAddress_Public_get_IntPtr_0;

		// Token: 0x04000E2B RID: 3627
		private static readonly IntPtr NativeMethodInfoPtr_get_StartTime_Public_get_DateTime_0;

		// Token: 0x04000E2C RID: 3628
		private static readonly IntPtr NativeMethodInfoPtr_get_ThreadState_Public_get_ThreadState_0;

		// Token: 0x04000E2D RID: 3629
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000E2E RID: 3630
		private static readonly IntPtr NativeMethodInfoPtr_get_UserProcessorTime_Public_get_TimeSpan_0;

		// Token: 0x04000E2F RID: 3631
		private static readonly IntPtr NativeMethodInfoPtr_get_WaitReason_Public_get_ThreadWaitReason_0;

		// Token: 0x04000E30 RID: 3632
		private static readonly IntPtr NativeMethodInfoPtr_ResetIdealProcessor_Public_Void_0;
	}
}
