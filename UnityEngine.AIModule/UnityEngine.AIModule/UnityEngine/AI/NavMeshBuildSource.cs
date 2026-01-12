using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x0200003C RID: 60
	public struct NavMeshBuildSource
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00002E28 File Offset: 0x00001028
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00002E40 File Offset: 0x00001040
		public Matrix4x4 transform
		{
			get
			{
				return this.m_Transform;
			}
			set
			{
				this.m_Transform = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00002E4C File Offset: 0x0000104C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00002E64 File Offset: 0x00001064
		public Vector3 size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00002E70 File Offset: 0x00001070
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00002E88 File Offset: 0x00001088
		public NavMeshBuildSourceShape shape
		{
			get
			{
				return this.m_Shape;
			}
			set
			{
				this.m_Shape = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00002E94 File Offset: 0x00001094
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00002EAC File Offset: 0x000010AC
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00002EB8 File Offset: 0x000010B8
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00002ED5 File Offset: 0x000010D5
		public Object sourceObject
		{
			get
			{
				return NavMeshBuildSource.InternalGetObject(this.m_InstanceID);
			}
			set
			{
				this.m_InstanceID = ((value != null) ? value.GetInstanceID() : 0);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00002EF0 File Offset: 0x000010F0
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00002F0D File Offset: 0x0000110D
		public Component component
		{
			get
			{
				return NavMeshBuildSource.InternalGetComponent(this.m_ComponentID);
			}
			set
			{
				this.m_ComponentID = ((value != null) ? value.GetInstanceID() : 0);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002F28 File Offset: 0x00001128
		public static Component InternalGetComponent(int instanceID)
		{
			IntPtr intPtr = NavMeshBuildSource.InternalGetComponentDelegateField(instanceID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Component>(intPtr2) : null;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002F7C File Offset: 0x0000117C
		public static Object InternalGetObject(int instanceID)
		{
			IntPtr intPtr = NavMeshBuildSource.InternalGetObjectDelegateField(instanceID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x0400006B RID: 107
		public Matrix4x4 m_Transform;

		// Token: 0x0400006C RID: 108
		public Vector3 m_Size;

		// Token: 0x0400006D RID: 109
		public NavMeshBuildSourceShape m_Shape;

		// Token: 0x0400006E RID: 110
		public int m_Area;

		// Token: 0x0400006F RID: 111
		public int m_InstanceID;

		// Token: 0x04000070 RID: 112
		public int m_ComponentID;

		// Token: 0x04000071 RID: 113
		private static readonly NavMeshBuildSource.InternalGetComponentDelegate InternalGetComponentDelegateField = IL2CPP.ResolveICall<NavMeshBuildSource.InternalGetComponentDelegate>("UnityEngine.AI.NavMeshBuildSource::InternalGetComponent");

		// Token: 0x04000072 RID: 114
		private static readonly NavMeshBuildSource.InternalGetObjectDelegate InternalGetObjectDelegateField = IL2CPP.ResolveICall<NavMeshBuildSource.InternalGetObjectDelegate>("UnityEngine.AI.NavMeshBuildSource::InternalGetObject");

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x060000E1 RID: 225
		private delegate IntPtr InternalGetComponentDelegate(int instanceID);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x060000E3 RID: 227
		private delegate IntPtr InternalGetObjectDelegate(int instanceID);
	}
}
