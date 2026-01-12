using System;

namespace UnityEngine.AI
{
	// Token: 0x02000038 RID: 56
	public struct NavMeshBuildDebugSettings
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00002E04 File Offset: 0x00001004
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00002E1C File Offset: 0x0000101C
		public NavMeshBuildDebugFlags flags
		{
			get
			{
				return (NavMeshBuildDebugFlags)this.m_Flags;
			}
			set
			{
				this.m_Flags = (byte)value;
			}
		}

		// Token: 0x04000056 RID: 86
		public byte m_Flags;
	}
}
