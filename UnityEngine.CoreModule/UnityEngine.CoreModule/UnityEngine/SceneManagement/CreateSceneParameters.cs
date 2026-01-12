using System;

namespace UnityEngine.SceneManagement
{
	// Token: 0x02000C74 RID: 3188
	[Serializable]
	public struct CreateSceneParameters
	{
		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06003C96 RID: 15510 RVA: 0x000B522C File Offset: 0x000B342C
		// (set) Token: 0x06003C97 RID: 15511 RVA: 0x000B5244 File Offset: 0x000B3444
		public LocalPhysicsMode localPhysicsMode
		{
			get
			{
				return this.m_LocalPhysicsMode;
			}
			set
			{
				this.m_LocalPhysicsMode = value;
			}
		}

		// Token: 0x04002758 RID: 10072
		public LocalPhysicsMode m_LocalPhysicsMode;
	}
}
