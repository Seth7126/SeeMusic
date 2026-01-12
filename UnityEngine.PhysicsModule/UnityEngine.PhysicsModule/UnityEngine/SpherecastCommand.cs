using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;

namespace UnityEngine
{
	// Token: 0x02000140 RID: 320
	public struct SpherecastCommand
	{
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0000B06C File Offset: 0x0000926C
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x0000B074 File Offset: 0x00009274
		public Vector3 origin
		{
			get
			{
				return this.<origin>k__BackingField;
			}
			set
			{
				this.<origin>k__BackingField = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0000B07D File Offset: 0x0000927D
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x0000B085 File Offset: 0x00009285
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

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0000B08E File Offset: 0x0000928E
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x0000B096 File Offset: 0x00009296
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

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0000B09F File Offset: 0x0000929F
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0000B0A7 File Offset: 0x000092A7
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

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0000B0B0 File Offset: 0x000092B0
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0000B0B8 File Offset: 0x000092B8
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0000B0C1 File Offset: 0x000092C1
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x0000B0C9 File Offset: 0x000092C9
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

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000B0D2 File Offset: 0x000092D2
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x0000B0DA File Offset: 0x000092DA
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

		// Token: 0x0600058A RID: 1418 RVA: 0x00002A37 File Offset: 0x00000C37
		public static JobHandle ScheduleBatch(NativeArray<SpherecastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, [Optional] JobHandle dependsOn)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0000B0E4 File Offset: 0x000092E4
		public unsafe static JobHandle ScheduleSpherecastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			SpherecastCommand.ScheduleSpherecastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0000B101 File Offset: 0x00009301
		public unsafe static void ScheduleSpherecastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret)
		{
			SpherecastCommand.ScheduleSpherecastBatch_InjectedDelegateField(ref parameters, IL2CPP.Il2CppObjectBaseToPtr(commands), commandLen, IL2CPP.Il2CppObjectBaseToPtr(result), resultLen, minCommandsPerJob, out ret);
		}

		// Token: 0x04000202 RID: 514
		public Vector3 <origin>k__BackingField;

		// Token: 0x04000203 RID: 515
		public float <radius>k__BackingField;

		// Token: 0x04000204 RID: 516
		public Vector3 <direction>k__BackingField;

		// Token: 0x04000205 RID: 517
		public float <distance>k__BackingField;

		// Token: 0x04000206 RID: 518
		public int <layerMask>k__BackingField;

		// Token: 0x04000207 RID: 519
		public int <maxHits>k__BackingField;

		// Token: 0x04000208 RID: 520
		public PhysicsScene <physicsScene>k__BackingField;

		// Token: 0x04000209 RID: 521
		private static readonly SpherecastCommand.ScheduleSpherecastBatch_InjectedDelegate ScheduleSpherecastBatch_InjectedDelegateField = IL2CPP.ResolveICall<SpherecastCommand.ScheduleSpherecastBatch_InjectedDelegate>("UnityEngine.SpherecastCommand::ScheduleSpherecastBatch_Injected");

		// Token: 0x02000141 RID: 321
		// (Invoke) Token: 0x0600058F RID: 1423
		private delegate void ScheduleSpherecastBatch_InjectedDelegate(IntPtr parameters, IntPtr commands, int commandLen, IntPtr result, int resultLen, int minCommandsPerJob, [Out] IntPtr ret);
	}
}
