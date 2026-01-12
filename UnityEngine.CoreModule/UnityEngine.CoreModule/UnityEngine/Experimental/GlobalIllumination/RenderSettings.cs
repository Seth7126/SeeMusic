using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000C8B RID: 3211
	public class RenderSettings
	{
		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06003CDE RID: 15582 RVA: 0x000B5699 File Offset: 0x000B3899
		// (set) Token: 0x06003CE0 RID: 15584 RVA: 0x000B56C5 File Offset: 0x000B38C5
		public static bool useRadianceAmbientProbe
		{
			get
			{
				return RenderSettings.get_useRadianceAmbientProbeDelegateField();
			}
			set
			{
				RenderSettings.set_useRadianceAmbientProbeDelegateField(value);
			}
		}

		// Token: 0x0400276F RID: 10095
		private static readonly RenderSettings.get_useRadianceAmbientProbeDelegate get_useRadianceAmbientProbeDelegateField = IL2CPP.ResolveICall<RenderSettings.get_useRadianceAmbientProbeDelegate>("UnityEngine.Experimental.GlobalIllumination.RenderSettings::get_useRadianceAmbientProbe");

		// Token: 0x04002770 RID: 10096
		private static readonly RenderSettings.set_useRadianceAmbientProbeDelegate set_useRadianceAmbientProbeDelegateField = IL2CPP.ResolveICall<RenderSettings.set_useRadianceAmbientProbeDelegate>("UnityEngine.Experimental.GlobalIllumination.RenderSettings::set_useRadianceAmbientProbe");

		// Token: 0x02000C8C RID: 3212
		// (Invoke) Token: 0x06003CE2 RID: 15586
		private delegate bool get_useRadianceAmbientProbeDelegate();

		// Token: 0x02000C8D RID: 3213
		// (Invoke) Token: 0x06003CE4 RID: 15588
		private delegate void set_useRadianceAmbientProbeDelegate(bool value);
	}
}
