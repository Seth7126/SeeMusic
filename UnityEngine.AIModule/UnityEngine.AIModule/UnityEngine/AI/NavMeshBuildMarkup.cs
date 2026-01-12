using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x0200003F RID: 63
	public struct NavMeshBuildMarkup
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002FB0 File Offset: 0x000011B0
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002FCB File Offset: 0x000011CB
		public bool overrideArea
		{
			get
			{
				return this.m_OverrideArea != 0;
			}
			set
			{
				this.m_OverrideArea = (value ? 1 : 0);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00002FDC File Offset: 0x000011DC
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00002FF4 File Offset: 0x000011F4
		public int area
		{
			get
			{
				return this.m_Area;
			}
			set
			{
				this.m_Area = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00003000 File Offset: 0x00001200
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000301B File Offset: 0x0000121B
		public bool ignoreFromBuild
		{
			get
			{
				return this.m_IgnoreFromBuild != 0;
			}
			set
			{
				this.m_IgnoreFromBuild = (value ? 1 : 0);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000302C File Offset: 0x0000122C
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00003049 File Offset: 0x00001249
		public Transform root
		{
			get
			{
				return NavMeshBuildMarkup.InternalGetRootGO(this.m_InstanceID);
			}
			set
			{
				this.m_InstanceID = ((value != null) ? value.GetInstanceID() : 0);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003064 File Offset: 0x00001264
		public static Transform InternalGetRootGO(int instanceID)
		{
			IntPtr intPtr = NavMeshBuildMarkup.InternalGetRootGODelegateField(instanceID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
		}

		// Token: 0x04000073 RID: 115
		public int m_OverrideArea;

		// Token: 0x04000074 RID: 116
		public int m_Area;

		// Token: 0x04000075 RID: 117
		public int m_IgnoreFromBuild;

		// Token: 0x04000076 RID: 118
		public int m_InstanceID;

		// Token: 0x04000077 RID: 119
		private static readonly NavMeshBuildMarkup.InternalGetRootGODelegate InternalGetRootGODelegateField = IL2CPP.ResolveICall<NavMeshBuildMarkup.InternalGetRootGODelegate>("UnityEngine.AI.NavMeshBuildMarkup::InternalGetRootGO");

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x060000EF RID: 239
		private delegate IntPtr InternalGetRootGODelegate(int instanceID);
	}
}
