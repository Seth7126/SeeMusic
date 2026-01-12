using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000F0 RID: 240
	public sealed class AudioDistortionFilter : Behaviour
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00008F28 File Offset: 0x00007128
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00008F5A File Offset: 0x0000715A
		public float distortionLevel
		{
			get
			{
				return AudioDistortionFilter.get_distortionLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioDistortionFilter.set_distortionLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040001BC RID: 444
		private static readonly AudioDistortionFilter.get_distortionLevelDelegate get_distortionLevelDelegateField = IL2CPP.ResolveICall<AudioDistortionFilter.get_distortionLevelDelegate>("UnityEngine.AudioDistortionFilter::get_distortionLevel");

		// Token: 0x040001BD RID: 445
		private static readonly AudioDistortionFilter.set_distortionLevelDelegate set_distortionLevelDelegateField = IL2CPP.ResolveICall<AudioDistortionFilter.set_distortionLevelDelegate>("UnityEngine.AudioDistortionFilter::set_distortionLevel");

		// Token: 0x020000F1 RID: 241
		// (Invoke) Token: 0x060003A3 RID: 931
		private delegate float get_distortionLevelDelegate(IntPtr @this);

		// Token: 0x020000F2 RID: 242
		// (Invoke) Token: 0x060003A5 RID: 933
		private delegate void set_distortionLevelDelegate(IntPtr @this, float value);
	}
}
