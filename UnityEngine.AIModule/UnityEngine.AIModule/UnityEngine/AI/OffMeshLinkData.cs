using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x02000059 RID: 89
	public struct OffMeshLinkData
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00003402 File Offset: 0x00001602
		public bool valid
		{
			get
			{
				return this.m_Valid != 0;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000340D File Offset: 0x0000160D
		public bool activated
		{
			get
			{
				return this.m_Activated != 0;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00003418 File Offset: 0x00001618
		public OffMeshLinkType linkType
		{
			get
			{
				return this.m_LinkType;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00003420 File Offset: 0x00001620
		public Vector3 startPos
		{
			get
			{
				return this.m_StartPos;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00003428 File Offset: 0x00001628
		public Vector3 endPos
		{
			get
			{
				return this.m_EndPos;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00003430 File Offset: 0x00001630
		public OffMeshLink offMeshLink
		{
			get
			{
				return OffMeshLinkData.GetOffMeshLinkInternal(this.m_InstanceID);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00003440 File Offset: 0x00001640
		public static OffMeshLink GetOffMeshLinkInternal(int instanceID)
		{
			IntPtr intPtr = OffMeshLinkData.GetOffMeshLinkInternalDelegateField(instanceID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<OffMeshLink>(intPtr2) : null;
		}

		// Token: 0x04000094 RID: 148
		public int m_Valid;

		// Token: 0x04000095 RID: 149
		public int m_Activated;

		// Token: 0x04000096 RID: 150
		public int m_InstanceID;

		// Token: 0x04000097 RID: 151
		public OffMeshLinkType m_LinkType;

		// Token: 0x04000098 RID: 152
		public Vector3 m_StartPos;

		// Token: 0x04000099 RID: 153
		public Vector3 m_EndPos;

		// Token: 0x0400009A RID: 154
		private static readonly OffMeshLinkData.GetOffMeshLinkInternalDelegate GetOffMeshLinkInternalDelegateField = IL2CPP.ResolveICall<OffMeshLinkData.GetOffMeshLinkInternalDelegate>("UnityEngine.AI.OffMeshLinkData::GetOffMeshLinkInternal");

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x0600013F RID: 319
		private delegate IntPtr GetOffMeshLinkInternalDelegate(int instanceID);
	}
}
