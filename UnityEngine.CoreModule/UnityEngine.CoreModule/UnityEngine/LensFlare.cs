using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B21 RID: 2849
	public sealed class LensFlare : Behaviour
	{
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060038A1 RID: 14497 RVA: 0x000B1340 File Offset: 0x000AF540
		// (set) Token: 0x060038A3 RID: 14499 RVA: 0x000B13D9 File Offset: 0x000AF5D9
		public float brightness
		{
			get
			{
				return LensFlare.get_brightnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LensFlare.set_brightnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060038A4 RID: 14500 RVA: 0x000B13EF File Offset: 0x000AF5EF
		// (set) Token: 0x060038A5 RID: 14501 RVA: 0x000B1401 File Offset: 0x000AF601
		public float fadeSpeed
		{
			get
			{
				return LensFlare.get_fadeSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LensFlare.set_fadeSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060038A6 RID: 14502 RVA: 0x000B1418 File Offset: 0x000AF618
		// (set) Token: 0x060038A7 RID: 14503 RVA: 0x000B142E File Offset: 0x000AF62E
		public Color color
		{
			get
			{
				Color color;
				this.get_color_Injected(out color);
				return color;
			}
			set
			{
				this.set_color_Injected(ref value);
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060038A8 RID: 14504 RVA: 0x000B1438 File Offset: 0x000AF638
		// (set) Token: 0x060038A9 RID: 14505 RVA: 0x000B146D File Offset: 0x000AF66D
		public Flare flare
		{
			get
			{
				IntPtr intPtr = LensFlare.get_flareDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Flare>(intPtr2) : null;
			}
			set
			{
				LensFlare.set_flareDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000B1488 File Offset: 0x000AF688
		public void get_color_Injected(out Color ret)
		{
			LensFlare.get_color_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x000B149E File Offset: 0x000AF69E
		public void set_color_Injected(ref Color value)
		{
			LensFlare.set_color_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x040024E3 RID: 9443
		private static readonly LensFlare.get_brightnessDelegate get_brightnessDelegateField = IL2CPP.ResolveICall<LensFlare.get_brightnessDelegate>("UnityEngine.LensFlare::get_brightness");

		// Token: 0x040024E4 RID: 9444
		private static readonly LensFlare.set_brightnessDelegate set_brightnessDelegateField = IL2CPP.ResolveICall<LensFlare.set_brightnessDelegate>("UnityEngine.LensFlare::set_brightness");

		// Token: 0x040024E5 RID: 9445
		private static readonly LensFlare.get_fadeSpeedDelegate get_fadeSpeedDelegateField = IL2CPP.ResolveICall<LensFlare.get_fadeSpeedDelegate>("UnityEngine.LensFlare::get_fadeSpeed");

		// Token: 0x040024E6 RID: 9446
		private static readonly LensFlare.set_fadeSpeedDelegate set_fadeSpeedDelegateField = IL2CPP.ResolveICall<LensFlare.set_fadeSpeedDelegate>("UnityEngine.LensFlare::set_fadeSpeed");

		// Token: 0x040024E7 RID: 9447
		private static readonly LensFlare.get_flareDelegate get_flareDelegateField = IL2CPP.ResolveICall<LensFlare.get_flareDelegate>("UnityEngine.LensFlare::get_flare");

		// Token: 0x040024E8 RID: 9448
		private static readonly LensFlare.set_flareDelegate set_flareDelegateField = IL2CPP.ResolveICall<LensFlare.set_flareDelegate>("UnityEngine.LensFlare::set_flare");

		// Token: 0x040024E9 RID: 9449
		private static readonly LensFlare.get_color_InjectedDelegate get_color_InjectedDelegateField = IL2CPP.ResolveICall<LensFlare.get_color_InjectedDelegate>("UnityEngine.LensFlare::get_color_Injected");

		// Token: 0x040024EA RID: 9450
		private static readonly LensFlare.set_color_InjectedDelegate set_color_InjectedDelegateField = IL2CPP.ResolveICall<LensFlare.set_color_InjectedDelegate>("UnityEngine.LensFlare::set_color_Injected");

		// Token: 0x02000B22 RID: 2850
		// (Invoke) Token: 0x060038AD RID: 14509
		private delegate float get_brightnessDelegate(IntPtr @this);

		// Token: 0x02000B23 RID: 2851
		// (Invoke) Token: 0x060038AF RID: 14511
		private delegate void set_brightnessDelegate(IntPtr @this, float value);

		// Token: 0x02000B24 RID: 2852
		// (Invoke) Token: 0x060038B1 RID: 14513
		private delegate float get_fadeSpeedDelegate(IntPtr @this);

		// Token: 0x02000B25 RID: 2853
		// (Invoke) Token: 0x060038B3 RID: 14515
		private delegate void set_fadeSpeedDelegate(IntPtr @this, float value);

		// Token: 0x02000B26 RID: 2854
		// (Invoke) Token: 0x060038B5 RID: 14517
		private delegate IntPtr get_flareDelegate(IntPtr @this);

		// Token: 0x02000B27 RID: 2855
		// (Invoke) Token: 0x060038B7 RID: 14519
		private delegate void set_flareDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000B28 RID: 2856
		// (Invoke) Token: 0x060038B9 RID: 14521
		private delegate void get_color_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000B29 RID: 2857
		// (Invoke) Token: 0x060038BB RID: 14523
		private delegate void set_color_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
