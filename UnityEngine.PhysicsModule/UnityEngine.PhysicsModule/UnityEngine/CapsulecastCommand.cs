using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;

namespace UnityEngine
{
	// Token: 0x02000142 RID: 322
	public struct CapsulecastCommand
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0000B144 File Offset: 0x00009344
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x0000B14C File Offset: 0x0000934C
		public Vector3 point1
		{
			get
			{
				return this.<point1>k__BackingField;
			}
			set
			{
				this.<point1>k__BackingField = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0000B155 File Offset: 0x00009355
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x0000B15D File Offset: 0x0000935D
		public Vector3 point2
		{
			get
			{
				return this.<point2>k__BackingField;
			}
			set
			{
				this.<point2>k__BackingField = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0000B166 File Offset: 0x00009366
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0000B16E File Offset: 0x0000936E
		public float radius
		{
			get
			{
				return this.<radius>k__BackingField;
			}
			set
			{
				this.<radius>k__BackingField = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000B177 File Offset: 0x00009377
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0000B17F File Offset: 0x0000937F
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

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0000B188 File Offset: 0x00009388
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0000B190 File Offset: 0x00009390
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

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0000B199 File Offset: 0x00009399
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0000B1A1 File Offset: 0x000093A1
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0000B1AA File Offset: 0x000093AA
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x0000B1B2 File Offset: 0x000093B2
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0000B1BB File Offset: 0x000093BB
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x0000B1C3 File Offset: 0x000093C3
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

		// Token: 0x060005A0 RID: 1440 RVA: 0x00002A37 File Offset: 0x00000C37
		public static JobHandle ScheduleBatch(NativeArray<CapsulecastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, [Optional] JobHandle dependsOn)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0000B1CC File Offset: 0x000093CC
		public unsafe static JobHandle ScheduleCapsulecastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			CapsulecastCommand.ScheduleCapsulecastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0000B1E9 File Offset: 0x000093E9
		public unsafe static void ScheduleCapsulecastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret)
		{
			CapsulecastCommand.ScheduleCapsulecastBatch_InjectedDelegateField(ref parameters, IL2CPP.Il2CppObjectBaseToPtr(commands), commandLen, IL2CPP.Il2CppObjectBaseToPtr(result), resultLen, minCommandsPerJob, out ret);
		}

		// Token: 0x0400020A RID: 522
		public Vector3 <point1>k__BackingField;

		// Token: 0x0400020B RID: 523
		public Vector3 <point2>k__BackingField;

		// Token: 0x0400020C RID: 524
		public float <radius>k__BackingField;

		// Token: 0x0400020D RID: 525
		public Vector3 <direction>k__BackingField;

		// Token: 0x0400020E RID: 526
		public float <distance>k__BackingField;

		// Token: 0x0400020F RID: 527
		public int <layerMask>k__BackingField;

		// Token: 0x04000210 RID: 528
		public int <maxHits>k__BackingField;

		// Token: 0x04000211 RID: 529
		public PhysicsScene <physicsScene>k__BackingField;

		// Token: 0x04000212 RID: 530
		private static readonly CapsulecastCommand.ScheduleCapsulecastBatch_InjectedDelegate ScheduleCapsulecastBatch_InjectedDelegateField = IL2CPP.ResolveICall<CapsulecastCommand.ScheduleCapsulecastBatch_InjectedDelegate>("UnityEngine.CapsulecastCommand::ScheduleCapsulecastBatch_Injected");

		// Token: 0x02000143 RID: 323
		// (Invoke) Token: 0x060005A5 RID: 1445
		private delegate void ScheduleCapsulecastBatch_InjectedDelegate(IntPtr parameters, IntPtr commands, int commandLen, IntPtr result, int resultLen, int minCommandsPerJob, [Out] IntPtr ret);
	}
}
