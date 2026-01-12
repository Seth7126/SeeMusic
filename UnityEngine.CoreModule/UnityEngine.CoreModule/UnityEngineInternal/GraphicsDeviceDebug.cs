using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngineInternal
{
	// Token: 0x020009ED RID: 2541
	public static class GraphicsDeviceDebug
	{
		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x000AE828 File Offset: 0x000ACA28
		// (set) Token: 0x060035A6 RID: 13734 RVA: 0x000AE83D File Offset: 0x000ACA3D
		public static GraphicsDeviceDebugSettings settings
		{
			get
			{
				GraphicsDeviceDebugSettings graphicsDeviceDebugSettings;
				GraphicsDeviceDebug.get_settings_Injected(out graphicsDeviceDebugSettings);
				return graphicsDeviceDebugSettings;
			}
			set
			{
				GraphicsDeviceDebug.set_settings_Injected(ref value);
			}
		}

		// Token: 0x060035A7 RID: 13735 RVA: 0x000AE846 File Offset: 0x000ACA46
		public static void get_settings_Injected(out GraphicsDeviceDebugSettings ret)
		{
			GraphicsDeviceDebug.get_settings_InjectedDelegateField(out ret);
		}

		// Token: 0x060035A9 RID: 13737 RVA: 0x000AE876 File Offset: 0x000ACA76
		public static void set_settings_Injected(ref GraphicsDeviceDebugSettings value)
		{
			GraphicsDeviceDebug.set_settings_InjectedDelegateField(ref value);
		}

		// Token: 0x0400233A RID: 9018
		private static readonly GraphicsDeviceDebug.get_settings_InjectedDelegate get_settings_InjectedDelegateField = IL2CPP.ResolveICall<GraphicsDeviceDebug.get_settings_InjectedDelegate>("UnityEngineInternal.GraphicsDeviceDebug::get_settings_Injected");

		// Token: 0x0400233B RID: 9019
		private static readonly GraphicsDeviceDebug.set_settings_InjectedDelegate set_settings_InjectedDelegateField = IL2CPP.ResolveICall<GraphicsDeviceDebug.set_settings_InjectedDelegate>("UnityEngineInternal.GraphicsDeviceDebug::set_settings_Injected");

		// Token: 0x020009EE RID: 2542
		// (Invoke) Token: 0x060035AB RID: 13739
		private delegate void get_settings_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x020009EF RID: 2543
		// (Invoke) Token: 0x060035AD RID: 13741
		private delegate void set_settings_InjectedDelegate(IntPtr value);
	}
}
