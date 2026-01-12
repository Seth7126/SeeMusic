using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000072 RID: 114
	public struct ParticleCollisionEvent
	{
		// Token: 0x060001FB RID: 507 RVA: 0x000077B4 File Offset: 0x000059B4
		public static Component InstanceIDToColliderComponent(int instanceID)
		{
			IntPtr intPtr = ParticleCollisionEvent.InstanceIDToColliderComponentDelegateField(instanceID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Component>(intPtr2) : null;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000077F8 File Offset: 0x000059F8
		public Vector3 intersection
		{
			get
			{
				return this.m_Intersection;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00007810 File Offset: 0x00005A10
		public Vector3 normal
		{
			get
			{
				return this.m_Normal;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00007828 File Offset: 0x00005A28
		public Vector3 velocity
		{
			get
			{
				return this.m_Velocity;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00007840 File Offset: 0x00005A40
		public Component colliderComponent
		{
			get
			{
				return ParticleCollisionEvent.InstanceIDToColliderComponent(this.m_ColliderInstanceID);
			}
		}

		// Token: 0x04000145 RID: 325
		public Vector3 m_Intersection;

		// Token: 0x04000146 RID: 326
		public Vector3 m_Normal;

		// Token: 0x04000147 RID: 327
		public Vector3 m_Velocity;

		// Token: 0x04000148 RID: 328
		public int m_ColliderInstanceID;

		// Token: 0x04000149 RID: 329
		private static readonly ParticleCollisionEvent.InstanceIDToColliderComponentDelegate InstanceIDToColliderComponentDelegateField = IL2CPP.ResolveICall<ParticleCollisionEvent.InstanceIDToColliderComponentDelegate>("UnityEngine.ParticleCollisionEvent::InstanceIDToColliderComponent");

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x06000202 RID: 514
		private delegate IntPtr InstanceIDToColliderComponentDelegate(int instanceID);
	}
}
