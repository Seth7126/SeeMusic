using System;

namespace UnityEngine
{
	// Token: 0x0200013C RID: 316
	public struct PhysicsJobOptions2D
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0000C194 File Offset: 0x0000A394
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0000C1AC File Offset: 0x0000A3AC
		public bool useMultithreading
		{
			get
			{
				return this.m_UseMultithreading;
			}
			set
			{
				this.m_UseMultithreading = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0000C1D0 File Offset: 0x0000A3D0
		public bool useConsistencySorting
		{
			get
			{
				return this.m_UseConsistencySorting;
			}
			set
			{
				this.m_UseConsistencySorting = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		public int interpolationPosesPerJob
		{
			get
			{
				return this.m_InterpolationPosesPerJob;
			}
			set
			{
				this.m_InterpolationPosesPerJob = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0000C200 File Offset: 0x0000A400
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0000C218 File Offset: 0x0000A418
		public int newContactsPerJob
		{
			get
			{
				return this.m_NewContactsPerJob;
			}
			set
			{
				this.m_NewContactsPerJob = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0000C224 File Offset: 0x0000A424
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x0000C23C File Offset: 0x0000A43C
		public int collideContactsPerJob
		{
			get
			{
				return this.m_CollideContactsPerJob;
			}
			set
			{
				this.m_CollideContactsPerJob = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0000C248 File Offset: 0x0000A448
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x0000C260 File Offset: 0x0000A460
		public int clearFlagsPerJob
		{
			get
			{
				return this.m_ClearFlagsPerJob;
			}
			set
			{
				this.m_ClearFlagsPerJob = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0000C26C File Offset: 0x0000A46C
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x0000C284 File Offset: 0x0000A484
		public int clearBodyForcesPerJob
		{
			get
			{
				return this.m_ClearBodyForcesPerJob;
			}
			set
			{
				this.m_ClearBodyForcesPerJob = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000C290 File Offset: 0x0000A490
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0000C2A8 File Offset: 0x0000A4A8
		public int syncDiscreteFixturesPerJob
		{
			get
			{
				return this.m_SyncDiscreteFixturesPerJob;
			}
			set
			{
				this.m_SyncDiscreteFixturesPerJob = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0000C2B4 File Offset: 0x0000A4B4
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0000C2CC File Offset: 0x0000A4CC
		public int syncContinuousFixturesPerJob
		{
			get
			{
				return this.m_SyncContinuousFixturesPerJob;
			}
			set
			{
				this.m_SyncContinuousFixturesPerJob = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0000C2F0 File Offset: 0x0000A4F0
		public int findNearestContactsPerJob
		{
			get
			{
				return this.m_FindNearestContactsPerJob;
			}
			set
			{
				this.m_FindNearestContactsPerJob = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0000C2FC File Offset: 0x0000A4FC
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x0000C314 File Offset: 0x0000A514
		public int updateTriggerContactsPerJob
		{
			get
			{
				return this.m_UpdateTriggerContactsPerJob;
			}
			set
			{
				this.m_UpdateTriggerContactsPerJob = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0000C320 File Offset: 0x0000A520
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0000C338 File Offset: 0x0000A538
		public int islandSolverCostThreshold
		{
			get
			{
				return this.m_IslandSolverCostThreshold;
			}
			set
			{
				this.m_IslandSolverCostThreshold = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0000C344 File Offset: 0x0000A544
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x0000C35C File Offset: 0x0000A55C
		public int islandSolverBodyCostScale
		{
			get
			{
				return this.m_IslandSolverBodyCostScale;
			}
			set
			{
				this.m_IslandSolverBodyCostScale = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0000C368 File Offset: 0x0000A568
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0000C380 File Offset: 0x0000A580
		public int islandSolverContactCostScale
		{
			get
			{
				return this.m_IslandSolverContactCostScale;
			}
			set
			{
				this.m_IslandSolverContactCostScale = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000C38C File Offset: 0x0000A58C
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0000C3A4 File Offset: 0x0000A5A4
		public int islandSolverJointCostScale
		{
			get
			{
				return this.m_IslandSolverJointCostScale;
			}
			set
			{
				this.m_IslandSolverJointCostScale = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0000C3C8 File Offset: 0x0000A5C8
		public int islandSolverBodiesPerJob
		{
			get
			{
				return this.m_IslandSolverBodiesPerJob;
			}
			set
			{
				this.m_IslandSolverBodiesPerJob = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0000C3D4 File Offset: 0x0000A5D4
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0000C3EC File Offset: 0x0000A5EC
		public int islandSolverContactsPerJob
		{
			get
			{
				return this.m_IslandSolverContactsPerJob;
			}
			set
			{
				this.m_IslandSolverContactsPerJob = value;
			}
		}

		// Token: 0x040001EA RID: 490
		public bool m_UseMultithreading;

		// Token: 0x040001EB RID: 491
		public bool m_UseConsistencySorting;

		// Token: 0x040001EC RID: 492
		public int m_InterpolationPosesPerJob;

		// Token: 0x040001ED RID: 493
		public int m_NewContactsPerJob;

		// Token: 0x040001EE RID: 494
		public int m_CollideContactsPerJob;

		// Token: 0x040001EF RID: 495
		public int m_ClearFlagsPerJob;

		// Token: 0x040001F0 RID: 496
		public int m_ClearBodyForcesPerJob;

		// Token: 0x040001F1 RID: 497
		public int m_SyncDiscreteFixturesPerJob;

		// Token: 0x040001F2 RID: 498
		public int m_SyncContinuousFixturesPerJob;

		// Token: 0x040001F3 RID: 499
		public int m_FindNearestContactsPerJob;

		// Token: 0x040001F4 RID: 500
		public int m_UpdateTriggerContactsPerJob;

		// Token: 0x040001F5 RID: 501
		public int m_IslandSolverCostThreshold;

		// Token: 0x040001F6 RID: 502
		public int m_IslandSolverBodyCostScale;

		// Token: 0x040001F7 RID: 503
		public int m_IslandSolverContactCostScale;

		// Token: 0x040001F8 RID: 504
		public int m_IslandSolverJointCostScale;

		// Token: 0x040001F9 RID: 505
		public int m_IslandSolverBodiesPerJob;

		// Token: 0x040001FA RID: 506
		public int m_IslandSolverContactsPerJob;
	}
}
