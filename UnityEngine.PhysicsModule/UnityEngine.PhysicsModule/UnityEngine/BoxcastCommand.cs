using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;

namespace UnityEngine
{
	// Token: 0x02000144 RID: 324
	public struct BoxcastCommand
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0000B22C File Offset: 0x0000942C
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x0000B234 File Offset: 0x00009434
		public Vector3 center
		{
			get
			{
				return this.<center>k__BackingField;
			}
			set
			{
				this.<center>k__BackingField = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0000B23D File Offset: 0x0000943D
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0000B245 File Offset: 0x00009445
		public Vector3 halfExtents
		{
			get
			{
				return this.<halfExtents>k__BackingField;
			}
			set
			{
				this.<halfExtents>k__BackingField = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0000B24E File Offset: 0x0000944E
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x0000B256 File Offset: 0x00009456
		public Quaternion orientation
		{
			get
			{
				return this.<orientation>k__BackingField;
			}
			set
			{
				this.<orientation>k__BackingField = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0000B25F File Offset: 0x0000945F
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x0000B267 File Offset: 0x00009467
		public Vector3 direction
		{
			get
			{
				return this.<direction>k__BackingField;
			}
			set
			{
				this.<direction>k__BackingField = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0000B270 File Offset: 0x00009470
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x0000B278 File Offset: 0x00009478
		public float distance
		{
			get
			{
				return this.<distance>k__BackingField;
			}
			set
			{
				this.<distance>k__BackingField = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0000B281 File Offset: 0x00009481
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0000B289 File Offset: 0x00009489
		public int layerMask
		{
			get
			{
				return this.<layerMask>k__BackingField;
			}
			set
			{
				this.<layerMask>k__BackingField = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0000B292 File Offset: 0x00009492
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0000B29A File Offset: 0x0000949A
		public int maxHits
		{
			get
			{
				return this.<maxHits>k__BackingField;
			}
			set
			{
				this.<maxHits>k__BackingField = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0000B2A3 File Offset: 0x000094A3
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x0000B2AB File Offset: 0x000094AB
		public PhysicsScene physicsScene
		{
			get
			{
				return this.<physicsScene>k__BackingField;
			}
			set
			{
				this.<physicsScene>k__BackingField = value;
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00002A37 File Offset: 0x00000C37
		public static JobHandle ScheduleBatch(NativeArray<BoxcastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, [Optional] JobHandle dependsOn)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0000B2B4 File Offset: 0x000094B4
		public unsafe static JobHandle ScheduleBoxcastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			BoxcastCommand.ScheduleBoxcastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0000B2D1 File Offset: 0x000094D1
		public unsafe static void ScheduleBoxcastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret)
		{
			BoxcastCommand.ScheduleBoxcastBatch_InjectedDelegateField(ref parameters, IL2CPP.Il2CppObjectBaseToPtr(commands), commandLen, IL2CPP.Il2CppObjectBaseToPtr(result), resultLen, minCommandsPerJob, out ret);
		}

		// Token: 0x04000213 RID: 531
		public Vector3 <center>k__BackingField;

		// Token: 0x04000214 RID: 532
		public Vector3 <halfExtents>k__BackingField;

		// Token: 0x04000215 RID: 533
		public Quaternion <orientation>k__BackingField;

		// Token: 0x04000216 RID: 534
		public Vector3 <direction>k__BackingField;

		// Token: 0x04000217 RID: 535
		public float <distance>k__BackingField;

		// Token: 0x04000218 RID: 536
		public int <layerMask>k__BackingField;

		// Token: 0x04000219 RID: 537
		public int <maxHits>k__BackingField;

		// Token: 0x0400021A RID: 538
		public PhysicsScene <physicsScene>k__BackingField;

		// Token: 0x0400021B RID: 539
		private static readonly BoxcastCommand.ScheduleBoxcastBatch_InjectedDelegate ScheduleBoxcastBatch_InjectedDelegateField = IL2CPP.ResolveICall<BoxcastCommand.ScheduleBoxcastBatch_InjectedDelegate>("UnityEngine.BoxcastCommand::ScheduleBoxcastBatch_Injected");

		// Token: 0x02000145 RID: 325
		// (Invoke) Token: 0x060005BB RID: 1467
		private delegate void ScheduleBoxcastBatch_InjectedDelegate(IntPtr parameters, IntPtr commands, int commandLen, IntPtr result, int resultLen, int minCommandsPerJob, [Out] IntPtr ret);
	}
}
