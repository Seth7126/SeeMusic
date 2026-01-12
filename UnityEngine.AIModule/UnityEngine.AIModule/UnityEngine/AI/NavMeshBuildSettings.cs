using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x02000036 RID: 54
	public struct NavMeshBuildSettings
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00002BA4 File Offset: 0x00000DA4
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00002BBC File Offset: 0x00000DBC
		public int agentTypeID
		{
			get
			{
				return this.m_AgentTypeID;
			}
			set
			{
				this.m_AgentTypeID = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public float agentRadius
		{
			get
			{
				return this.m_AgentRadius;
			}
			set
			{
				this.m_AgentRadius = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00002BEC File Offset: 0x00000DEC
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00002C04 File Offset: 0x00000E04
		public float agentHeight
		{
			get
			{
				return this.m_AgentHeight;
			}
			set
			{
				this.m_AgentHeight = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002C10 File Offset: 0x00000E10
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00002C28 File Offset: 0x00000E28
		public float agentSlope
		{
			get
			{
				return this.m_AgentSlope;
			}
			set
			{
				this.m_AgentSlope = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00002C34 File Offset: 0x00000E34
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00002C4C File Offset: 0x00000E4C
		public float agentClimb
		{
			get
			{
				return this.m_AgentClimb;
			}
			set
			{
				this.m_AgentClimb = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00002C58 File Offset: 0x00000E58
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00002C70 File Offset: 0x00000E70
		public float minRegionArea
		{
			get
			{
				return this.m_MinRegionArea;
			}
			set
			{
				this.m_MinRegionArea = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00002C7C File Offset: 0x00000E7C
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00002C97 File Offset: 0x00000E97
		public bool overrideVoxelSize
		{
			get
			{
				return this.m_OverrideVoxelSize != 0;
			}
			set
			{
				this.m_OverrideVoxelSize = (value ? 1 : 0);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00002CA8 File Offset: 0x00000EA8
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00002CC0 File Offset: 0x00000EC0
		public float voxelSize
		{
			get
			{
				return this.m_VoxelSize;
			}
			set
			{
				this.m_VoxelSize = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00002CCC File Offset: 0x00000ECC
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00002CE7 File Offset: 0x00000EE7
		public bool overrideTileSize
		{
			get
			{
				return this.m_OverrideTileSize != 0;
			}
			set
			{
				this.m_OverrideTileSize = (value ? 1 : 0);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00002CF8 File Offset: 0x00000EF8
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00002D10 File Offset: 0x00000F10
		public int tileSize
		{
			get
			{
				return this.m_TileSize;
			}
			set
			{
				this.m_TileSize = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002D1C File Offset: 0x00000F1C
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00002D34 File Offset: 0x00000F34
		public uint maxJobWorkers
		{
			get
			{
				return this.m_MaxJobWorkers;
			}
			set
			{
				this.m_MaxJobWorkers = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00002D40 File Offset: 0x00000F40
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00002D5B File Offset: 0x00000F5B
		public bool preserveTilesOutsideBounds
		{
			get
			{
				return this.m_PreserveTilesOutsideBounds != 0;
			}
			set
			{
				this.m_PreserveTilesOutsideBounds = (value ? 1 : 0);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002D6C File Offset: 0x00000F6C
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00002D84 File Offset: 0x00000F84
		public NavMeshBuildDebugSettings debug
		{
			get
			{
				return this.m_Debug;
			}
			set
			{
				this.m_Debug = value;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002D90 File Offset: 0x00000F90
		public Il2CppStringArray ValidationReport(Bounds buildBounds)
		{
			return NavMeshBuildSettings.InternalValidationReport(this, buildBounds);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002DAE File Offset: 0x00000FAE
		public static Il2CppStringArray InternalValidationReport(NavMeshBuildSettings buildSettings, Bounds buildBounds)
		{
			return NavMeshBuildSettings.InternalValidationReport_Injected(ref buildSettings, ref buildBounds);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002DBC File Offset: 0x00000FBC
		public static Il2CppStringArray InternalValidationReport_Injected(ref NavMeshBuildSettings buildSettings, ref Bounds buildBounds)
		{
			IntPtr intPtr = NavMeshBuildSettings.InternalValidationReport_InjectedDelegateField(ref buildSettings, ref buildBounds);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x04000045 RID: 69
		public int m_AgentTypeID;

		// Token: 0x04000046 RID: 70
		public float m_AgentRadius;

		// Token: 0x04000047 RID: 71
		public float m_AgentHeight;

		// Token: 0x04000048 RID: 72
		public float m_AgentSlope;

		// Token: 0x04000049 RID: 73
		public float m_AgentClimb;

		// Token: 0x0400004A RID: 74
		public float m_LedgeDropHeight;

		// Token: 0x0400004B RID: 75
		public float m_MaxJumpAcrossDistance;

		// Token: 0x0400004C RID: 76
		public float m_MinRegionArea;

		// Token: 0x0400004D RID: 77
		public int m_OverrideVoxelSize;

		// Token: 0x0400004E RID: 78
		public float m_VoxelSize;

		// Token: 0x0400004F RID: 79
		public int m_OverrideTileSize;

		// Token: 0x04000050 RID: 80
		public int m_TileSize;

		// Token: 0x04000051 RID: 81
		public int m_AccuratePlacement;

		// Token: 0x04000052 RID: 82
		public uint m_MaxJobWorkers;

		// Token: 0x04000053 RID: 83
		public int m_PreserveTilesOutsideBounds;

		// Token: 0x04000054 RID: 84
		public NavMeshBuildDebugSettings m_Debug;

		// Token: 0x04000055 RID: 85
		private static readonly NavMeshBuildSettings.InternalValidationReport_InjectedDelegate InternalValidationReport_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshBuildSettings.InternalValidationReport_InjectedDelegate>("UnityEngine.AI.NavMeshBuildSettings::InternalValidationReport_Injected");

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x060000CE RID: 206
		private delegate IntPtr InternalValidationReport_InjectedDelegate(IntPtr buildSettings, IntPtr buildBounds);
	}
}
