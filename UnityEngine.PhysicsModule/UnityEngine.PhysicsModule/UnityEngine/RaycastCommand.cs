using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;

namespace UnityEngine
{
	// Token: 0x0200013E RID: 318
	public struct RaycastCommand
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0000AFA3 File Offset: 0x000091A3
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0000AFAB File Offset: 0x000091AB
		public Vector3 from
		{
			get
			{
				return this.<from>k__BackingField;
			}
			set
			{
				this.<from>k__BackingField = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0000AFB4 File Offset: 0x000091B4
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x0000AFBC File Offset: 0x000091BC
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

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0000AFC5 File Offset: 0x000091C5
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x0000AFCD File Offset: 0x000091CD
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

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0000AFD6 File Offset: 0x000091D6
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x0000AFDE File Offset: 0x000091DE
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

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x0000AFE7 File Offset: 0x000091E7
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x0000AFEF File Offset: 0x000091EF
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0000AFF8 File Offset: 0x000091F8
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x0000B000 File Offset: 0x00009200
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

		// Token: 0x06000576 RID: 1398 RVA: 0x00002A37 File Offset: 0x00000C37
		public static JobHandle ScheduleBatch(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, [Optional] JobHandle dependsOn)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0000B00C File Offset: 0x0000920C
		public unsafe static JobHandle ScheduleRaycastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob)
		{
			JobHandle jobHandle;
			RaycastCommand.ScheduleRaycastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0000B029 File Offset: 0x00009229
		public unsafe static void ScheduleRaycastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, out JobHandle ret)
		{
			RaycastCommand.ScheduleRaycastBatch_InjectedDelegateField(ref parameters, IL2CPP.Il2CppObjectBaseToPtr(commands), commandLen, IL2CPP.Il2CppObjectBaseToPtr(result), resultLen, minCommandsPerJob, out ret);
		}

		// Token: 0x040001FB RID: 507
		public Vector3 <from>k__BackingField;

		// Token: 0x040001FC RID: 508
		public Vector3 <direction>k__BackingField;

		// Token: 0x040001FD RID: 509
		public float <distance>k__BackingField;

		// Token: 0x040001FE RID: 510
		public int <layerMask>k__BackingField;

		// Token: 0x040001FF RID: 511
		public int <maxHits>k__BackingField;

		// Token: 0x04000200 RID: 512
		public PhysicsScene <physicsScene>k__BackingField;

		// Token: 0x04000201 RID: 513
		private static readonly RaycastCommand.ScheduleRaycastBatch_InjectedDelegate ScheduleRaycastBatch_InjectedDelegateField = IL2CPP.ResolveICall<RaycastCommand.ScheduleRaycastBatch_InjectedDelegate>("UnityEngine.RaycastCommand::ScheduleRaycastBatch_Injected");

		// Token: 0x0200013F RID: 319
		// (Invoke) Token: 0x0600057B RID: 1403
		private delegate void ScheduleRaycastBatch_InjectedDelegate(IntPtr parameters, IntPtr commands, int commandLen, IntPtr result, int resultLen, int minCommandsPerJob, [Out] IntPtr ret);
	}
}
