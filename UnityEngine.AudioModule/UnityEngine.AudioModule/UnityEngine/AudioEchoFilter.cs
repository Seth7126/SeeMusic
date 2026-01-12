using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000F3 RID: 243
	public sealed class AudioEchoFilter : Behaviour
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00008F70 File Offset: 0x00007170
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00009009 File Offset: 0x00007209
		public float delay
		{
			get
			{
				return AudioEchoFilter.get_delayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioEchoFilter.set_delayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000901F File Offset: 0x0000721F
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00009031 File Offset: 0x00007231
		public float decayRatio
		{
			get
			{
				return AudioEchoFilter.get_decayRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioEchoFilter.set_decayRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00009047 File Offset: 0x00007247
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00009059 File Offset: 0x00007259
		public float dryMix
		{
			get
			{
				return AudioEchoFilter.get_dryMixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioEchoFilter.set_dryMixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0000906F File Offset: 0x0000726F
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00009081 File Offset: 0x00007281
		public float wetMix
		{
			get
			{
				return AudioEchoFilter.get_wetMixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioEchoFilter.set_wetMixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040001BE RID: 446
		private static readonly AudioEchoFilter.get_delayDelegate get_delayDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.get_delayDelegate>("UnityEngine.AudioEchoFilter::get_delay");

		// Token: 0x040001BF RID: 447
		private static readonly AudioEchoFilter.set_delayDelegate set_delayDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.set_delayDelegate>("UnityEngine.AudioEchoFilter::set_delay");

		// Token: 0x040001C0 RID: 448
		private static readonly AudioEchoFilter.get_decayRatioDelegate get_decayRatioDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.get_decayRatioDelegate>("UnityEngine.AudioEchoFilter::get_decayRatio");

		// Token: 0x040001C1 RID: 449
		private static readonly AudioEchoFilter.set_decayRatioDelegate set_decayRatioDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.set_decayRatioDelegate>("UnityEngine.AudioEchoFilter::set_decayRatio");

		// Token: 0x040001C2 RID: 450
		private static readonly AudioEchoFilter.get_dryMixDelegate get_dryMixDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.get_dryMixDelegate>("UnityEngine.AudioEchoFilter::get_dryMix");

		// Token: 0x040001C3 RID: 451
		private static readonly AudioEchoFilter.set_dryMixDelegate set_dryMixDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.set_dryMixDelegate>("UnityEngine.AudioEchoFilter::set_dryMix");

		// Token: 0x040001C4 RID: 452
		private static readonly AudioEchoFilter.get_wetMixDelegate get_wetMixDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.get_wetMixDelegate>("UnityEngine.AudioEchoFilter::get_wetMix");

		// Token: 0x040001C5 RID: 453
		private static readonly AudioEchoFilter.set_wetMixDelegate set_wetMixDelegateField = IL2CPP.ResolveICall<AudioEchoFilter.set_wetMixDelegate>("UnityEngine.AudioEchoFilter::set_wetMix");

		// Token: 0x020000F4 RID: 244
		// (Invoke) Token: 0x060003B0 RID: 944
		private delegate float get_delayDelegate(IntPtr @this);

		// Token: 0x020000F5 RID: 245
		// (Invoke) Token: 0x060003B2 RID: 946
		private delegate void set_delayDelegate(IntPtr @this, float value);

		// Token: 0x020000F6 RID: 246
		// (Invoke) Token: 0x060003B4 RID: 948
		private delegate float get_decayRatioDelegate(IntPtr @this);

		// Token: 0x020000F7 RID: 247
		// (Invoke) Token: 0x060003B6 RID: 950
		private delegate void set_decayRatioDelegate(IntPtr @this, float value);

		// Token: 0x020000F8 RID: 248
		// (Invoke) Token: 0x060003B8 RID: 952
		private delegate float get_dryMixDelegate(IntPtr @this);

		// Token: 0x020000F9 RID: 249
		// (Invoke) Token: 0x060003BA RID: 954
		private delegate void set_dryMixDelegate(IntPtr @this, float value);

		// Token: 0x020000FA RID: 250
		// (Invoke) Token: 0x060003BC RID: 956
		private delegate float get_wetMixDelegate(IntPtr @this);

		// Token: 0x020000FB RID: 251
		// (Invoke) Token: 0x060003BE RID: 958
		private delegate void set_wetMixDelegate(IntPtr @this, float value);
	}
}
