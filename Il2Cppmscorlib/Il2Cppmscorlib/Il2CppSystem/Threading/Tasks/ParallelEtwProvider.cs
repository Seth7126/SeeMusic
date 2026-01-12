using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Diagnostics.Tracing;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D0 RID: 720
	public sealed class ParallelEtwProvider : EventSource
	{
		// Token: 0x06002330 RID: 9008 RVA: 0x000CAA04 File Offset: 0x000C8C04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParallelEtwProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelEtwProvider.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x000CAA50 File Offset: 0x000C8C50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297884, RefRangeEnd = 1297885, XrefRangeStart = 1297875, XrefRangeEnd = 1297884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParallelLoopBegin(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID, ParallelEtwProvider.ForkJoinOperationType OperationType, long InclusiveFrom, long ExclusiveTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ForkJoinContextID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OperationType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref InclusiveFrom;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ExclusiveTo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelEtwProvider.NativeMethodInfoPtr_ParallelLoopBegin_Public_Void_Int32_Int32_Int32_ForkJoinOperationType_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000CAB04 File Offset: 0x000C8D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297885, XrefRangeEnd = 1297892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParallelLoopEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID, long TotalIterations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ForkJoinContextID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref TotalIterations;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelEtwProvider.NativeMethodInfoPtr_ParallelLoopEnd_Public_Void_Int32_Int32_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000CAB94 File Offset: 0x000C8D94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297900, RefRangeEnd = 1297901, XrefRangeStart = 1297892, XrefRangeEnd = 1297900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParallelInvokeBegin(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID, ParallelEtwProvider.ForkJoinOperationType OperationType, int ActionCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ForkJoinContextID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OperationType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ActionCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelEtwProvider.NativeMethodInfoPtr_ParallelInvokeBegin_Public_Void_Int32_Int32_Int32_ForkJoinOperationType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000CAC34 File Offset: 0x000C8E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297901, XrefRangeEnd = 1297903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParallelInvokeEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ForkJoinContextID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelEtwProvider.NativeMethodInfoPtr_ParallelInvokeEnd_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x000CACB0 File Offset: 0x000C8EB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297905, RefRangeEnd = 1297906, XrefRangeStart = 1297903, XrefRangeEnd = 1297905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParallelFork(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ForkJoinContextID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelEtwProvider.NativeMethodInfoPtr_ParallelFork_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x000CAD2C File Offset: 0x000C8F2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297908, RefRangeEnd = 1297909, XrefRangeStart = 1297906, XrefRangeEnd = 1297908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParallelJoin(int OriginatingTaskSchedulerID, int OriginatingTaskID, int ForkJoinContextID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref OriginatingTaskSchedulerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref OriginatingTaskID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ForkJoinContextID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelEtwProvider.NativeMethodInfoPtr_ParallelJoin_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x000CADA8 File Offset: 0x000C8FA8
		// Note: this type is marked as 'beforefieldinit'.
		static ParallelEtwProvider()
		{
			Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ParallelEtwProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr);
			ParallelEtwProvider.NativeFieldInfoPtr_Log = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, "Log");
			ParallelEtwProvider.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, 100668469);
			ParallelEtwProvider.NativeMethodInfoPtr_ParallelLoopBegin_Public_Void_Int32_Int32_Int32_ForkJoinOperationType_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, 100668470);
			ParallelEtwProvider.NativeMethodInfoPtr_ParallelLoopEnd_Public_Void_Int32_Int32_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, 100668471);
			ParallelEtwProvider.NativeMethodInfoPtr_ParallelInvokeBegin_Public_Void_Int32_Int32_Int32_ForkJoinOperationType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, 100668472);
			ParallelEtwProvider.NativeMethodInfoPtr_ParallelInvokeEnd_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, 100668473);
			ParallelEtwProvider.NativeMethodInfoPtr_ParallelFork_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, 100668474);
			ParallelEtwProvider.NativeMethodInfoPtr_ParallelJoin_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, 100668475);
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x000CAE78 File Offset: 0x000C9078
		public ParallelEtwProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x000CAE84 File Offset: 0x000C9084
		// (set) Token: 0x0600233A RID: 9018 RVA: 0x000CAEAF File Offset: 0x000C90AF
		public unsafe static ParallelEtwProvider Log
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParallelEtwProvider.NativeFieldInfoPtr_Log, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParallelEtwProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParallelEtwProvider.NativeFieldInfoPtr_Log, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040020A4 RID: 8356
		private static readonly IntPtr NativeFieldInfoPtr_Log;

		// Token: 0x040020A5 RID: 8357
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040020A6 RID: 8358
		private static readonly IntPtr NativeMethodInfoPtr_ParallelLoopBegin_Public_Void_Int32_Int32_Int32_ForkJoinOperationType_Int64_Int64_0;

		// Token: 0x040020A7 RID: 8359
		private static readonly IntPtr NativeMethodInfoPtr_ParallelLoopEnd_Public_Void_Int32_Int32_Int32_Int64_0;

		// Token: 0x040020A8 RID: 8360
		private static readonly IntPtr NativeMethodInfoPtr_ParallelInvokeBegin_Public_Void_Int32_Int32_Int32_ForkJoinOperationType_Int32_0;

		// Token: 0x040020A9 RID: 8361
		private static readonly IntPtr NativeMethodInfoPtr_ParallelInvokeEnd_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040020AA RID: 8362
		private static readonly IntPtr NativeMethodInfoPtr_ParallelFork_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040020AB RID: 8363
		private static readonly IntPtr NativeMethodInfoPtr_ParallelJoin_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x020002D1 RID: 721
		public enum ForkJoinOperationType
		{
			// Token: 0x040020AD RID: 8365
			ParallelInvoke = 1,
			// Token: 0x040020AE RID: 8366
			ParallelFor,
			// Token: 0x040020AF RID: 8367
			ParallelForEach
		}

		// Token: 0x020002D2 RID: 722
		public class Tasks : Object
		{
			// Token: 0x0600233B RID: 9019 RVA: 0x000CAEC4 File Offset: 0x000C90C4
			// Note: this type is marked as 'beforefieldinit'.
			static Tasks()
			{
				Il2CppClassPointerStore<ParallelEtwProvider.Tasks>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParallelEtwProvider>.NativeClassPtr, "Tasks");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelEtwProvider.Tasks>.NativeClassPtr);
				ParallelEtwProvider.Tasks.NativeFieldInfoPtr_Loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelEtwProvider.Tasks>.NativeClassPtr, "Loop");
				ParallelEtwProvider.Tasks.NativeFieldInfoPtr_Invoke = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelEtwProvider.Tasks>.NativeClassPtr, "Invoke");
				ParallelEtwProvider.Tasks.NativeFieldInfoPtr_ForkJoin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelEtwProvider.Tasks>.NativeClassPtr, "ForkJoin");
			}

			// Token: 0x0600233C RID: 9020 RVA: 0x0000215C File Offset: 0x0000035C
			public Tasks(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006E2 RID: 1762
			// (get) Token: 0x0600233D RID: 9021 RVA: 0x000CAF2C File Offset: 0x000C912C
			// (set) Token: 0x0600233E RID: 9022 RVA: 0x000CAF4A File Offset: 0x000C914A
			public unsafe static EventTask Loop
			{
				get
				{
					EventTask eventTask;
					IL2CPP.il2cpp_field_static_get_value(ParallelEtwProvider.Tasks.NativeFieldInfoPtr_Loop, (void*)(&eventTask));
					return eventTask;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParallelEtwProvider.Tasks.NativeFieldInfoPtr_Loop, (void*)(&value));
				}
			}

			// Token: 0x170006E3 RID: 1763
			// (get) Token: 0x0600233F RID: 9023 RVA: 0x000CAF5C File Offset: 0x000C915C
			// (set) Token: 0x06002340 RID: 9024 RVA: 0x000CAF7A File Offset: 0x000C917A
			public unsafe static EventTask Invoke
			{
				get
				{
					EventTask eventTask;
					IL2CPP.il2cpp_field_static_get_value(ParallelEtwProvider.Tasks.NativeFieldInfoPtr_Invoke, (void*)(&eventTask));
					return eventTask;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParallelEtwProvider.Tasks.NativeFieldInfoPtr_Invoke, (void*)(&value));
				}
			}

			// Token: 0x170006E4 RID: 1764
			// (get) Token: 0x06002341 RID: 9025 RVA: 0x000CAF8C File Offset: 0x000C918C
			// (set) Token: 0x06002342 RID: 9026 RVA: 0x000CAFAA File Offset: 0x000C91AA
			public unsafe static EventTask ForkJoin
			{
				get
				{
					EventTask eventTask;
					IL2CPP.il2cpp_field_static_get_value(ParallelEtwProvider.Tasks.NativeFieldInfoPtr_ForkJoin, (void*)(&eventTask));
					return eventTask;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParallelEtwProvider.Tasks.NativeFieldInfoPtr_ForkJoin, (void*)(&value));
				}
			}

			// Token: 0x040020B0 RID: 8368
			private static readonly IntPtr NativeFieldInfoPtr_Loop;

			// Token: 0x040020B1 RID: 8369
			private static readonly IntPtr NativeFieldInfoPtr_Invoke;

			// Token: 0x040020B2 RID: 8370
			private static readonly IntPtr NativeFieldInfoPtr_ForkJoin;
		}
	}
}
