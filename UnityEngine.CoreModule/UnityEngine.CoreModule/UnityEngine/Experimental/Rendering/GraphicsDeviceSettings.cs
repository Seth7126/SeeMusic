using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000CAA RID: 3242
	public static class GraphicsDeviceSettings
	{
		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x000B5A9E File Offset: 0x000B3C9E
		// (set) Token: 0x06003D26 RID: 15654 RVA: 0x000B5AE8 File Offset: 0x000B3CE8
		public static WaitForPresentSyncPoint waitForPresentSyncPoint
		{
			get
			{
				return GraphicsDeviceSettings.get_waitForPresentSyncPointDelegateField();
			}
			set
			{
				GraphicsDeviceSettings.set_waitForPresentSyncPointDelegateField(value);
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06003D27 RID: 15655 RVA: 0x000B5AF8 File Offset: 0x000B3CF8
		// (set) Token: 0x06003D28 RID: 15656 RVA: 0x000B5B04 File Offset: 0x000B3D04
		public static GraphicsJobsSyncPoint graphicsJobsSyncPoint
		{
			get
			{
				return GraphicsDeviceSettings.get_graphicsJobsSyncPointDelegateField();
			}
			set
			{
				GraphicsDeviceSettings.set_graphicsJobsSyncPointDelegateField(value);
			}
		}

		// Token: 0x040027B1 RID: 10161
		private static readonly GraphicsDeviceSettings.get_waitForPresentSyncPointDelegate get_waitForPresentSyncPointDelegateField = IL2CPP.ResolveICall<GraphicsDeviceSettings.get_waitForPresentSyncPointDelegate>("UnityEngine.Experimental.Rendering.GraphicsDeviceSettings::get_waitForPresentSyncPoint");

		// Token: 0x040027B2 RID: 10162
		private static readonly GraphicsDeviceSettings.set_waitForPresentSyncPointDelegate set_waitForPresentSyncPointDelegateField = IL2CPP.ResolveICall<GraphicsDeviceSettings.set_waitForPresentSyncPointDelegate>("UnityEngine.Experimental.Rendering.GraphicsDeviceSettings::set_waitForPresentSyncPoint");

		// Token: 0x040027B3 RID: 10163
		private static readonly GraphicsDeviceSettings.get_graphicsJobsSyncPointDelegate get_graphicsJobsSyncPointDelegateField = IL2CPP.ResolveICall<GraphicsDeviceSettings.get_graphicsJobsSyncPointDelegate>("UnityEngine.Experimental.Rendering.GraphicsDeviceSettings::get_graphicsJobsSyncPoint");

		// Token: 0x040027B4 RID: 10164
		private static readonly GraphicsDeviceSettings.set_graphicsJobsSyncPointDelegate set_graphicsJobsSyncPointDelegateField = IL2CPP.ResolveICall<GraphicsDeviceSettings.set_graphicsJobsSyncPointDelegate>("UnityEngine.Experimental.Rendering.GraphicsDeviceSettings::set_graphicsJobsSyncPoint");

		// Token: 0x02000CAB RID: 3243
		// (Invoke) Token: 0x06003D2A RID: 15658
		private delegate WaitForPresentSyncPoint get_waitForPresentSyncPointDelegate();

		// Token: 0x02000CAC RID: 3244
		// (Invoke) Token: 0x06003D2C RID: 15660
		private delegate void set_waitForPresentSyncPointDelegate(WaitForPresentSyncPoint value);

		// Token: 0x02000CAD RID: 3245
		// (Invoke) Token: 0x06003D2E RID: 15662
		private delegate GraphicsJobsSyncPoint get_graphicsJobsSyncPointDelegate();

		// Token: 0x02000CAE RID: 3246
		// (Invoke) Token: 0x06003D30 RID: 15664
		private delegate void set_graphicsJobsSyncPointDelegate(GraphicsJobsSyncPoint value);
	}
}
