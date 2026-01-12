using System;
using Unity.Collections;

namespace UnityEngine.ParticleSystemJobs
{
	// Token: 0x020000CC RID: 204
	public struct ParticleSystemJobData
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00008324 File Offset: 0x00006524
		public int count
		{
			get
			{
				return this.<count>k__BackingField;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000832C File Offset: 0x0000652C
		public ParticleSystemNativeArray3 positions
		{
			get
			{
				return this.<positions>k__BackingField;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00008334 File Offset: 0x00006534
		public ParticleSystemNativeArray3 velocities
		{
			get
			{
				return this.<velocities>k__BackingField;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000833C File Offset: 0x0000653C
		public ParticleSystemNativeArray3 axisOfRotations
		{
			get
			{
				return this.<axisOfRotations>k__BackingField;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00008344 File Offset: 0x00006544
		public ParticleSystemNativeArray3 rotations
		{
			get
			{
				return this.<rotations>k__BackingField;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000834C File Offset: 0x0000654C
		public ParticleSystemNativeArray3 rotationalSpeeds
		{
			get
			{
				return this.<rotationalSpeeds>k__BackingField;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00008354 File Offset: 0x00006554
		public ParticleSystemNativeArray3 sizes
		{
			get
			{
				return this.<sizes>k__BackingField;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000835C File Offset: 0x0000655C
		public NativeArray<Color32> startColors
		{
			get
			{
				return this.<startColors>k__BackingField;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00008364 File Offset: 0x00006564
		public NativeArray<float> aliveTimePercent
		{
			get
			{
				return this.<aliveTimePercent>k__BackingField;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000836C File Offset: 0x0000656C
		public NativeArray<float> inverseStartLifetimes
		{
			get
			{
				return this.<inverseStartLifetimes>k__BackingField;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00008374 File Offset: 0x00006574
		public NativeArray<uint> randomSeeds
		{
			get
			{
				return this.<randomSeeds>k__BackingField;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000837C File Offset: 0x0000657C
		public ParticleSystemNativeArray4 customData1
		{
			get
			{
				return this.<customData1>k__BackingField;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00008384 File Offset: 0x00006584
		public ParticleSystemNativeArray4 customData2
		{
			get
			{
				return this.<customData2>k__BackingField;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000838C File Offset: 0x0000658C
		public NativeArray<int> meshIndices
		{
			get
			{
				return this.<meshIndices>k__BackingField;
			}
		}

		// Token: 0x04000253 RID: 595
		public readonly int <count>k__BackingField;

		// Token: 0x04000254 RID: 596
		public readonly ParticleSystemNativeArray3 <positions>k__BackingField;

		// Token: 0x04000255 RID: 597
		public readonly ParticleSystemNativeArray3 <velocities>k__BackingField;

		// Token: 0x04000256 RID: 598
		public readonly ParticleSystemNativeArray3 <axisOfRotations>k__BackingField;

		// Token: 0x04000257 RID: 599
		public readonly ParticleSystemNativeArray3 <rotations>k__BackingField;

		// Token: 0x04000258 RID: 600
		public readonly ParticleSystemNativeArray3 <rotationalSpeeds>k__BackingField;

		// Token: 0x04000259 RID: 601
		public readonly ParticleSystemNativeArray3 <sizes>k__BackingField;

		// Token: 0x0400025A RID: 602
		public readonly NativeArray<Color32> <startColors>k__BackingField;

		// Token: 0x0400025B RID: 603
		public readonly NativeArray<float> <aliveTimePercent>k__BackingField;

		// Token: 0x0400025C RID: 604
		public readonly NativeArray<float> <inverseStartLifetimes>k__BackingField;

		// Token: 0x0400025D RID: 605
		public readonly NativeArray<uint> <randomSeeds>k__BackingField;

		// Token: 0x0400025E RID: 606
		public readonly ParticleSystemNativeArray4 <customData1>k__BackingField;

		// Token: 0x0400025F RID: 607
		public readonly ParticleSystemNativeArray4 <customData2>k__BackingField;

		// Token: 0x04000260 RID: 608
		public readonly NativeArray<int> <meshIndices>k__BackingField;
	}
}
