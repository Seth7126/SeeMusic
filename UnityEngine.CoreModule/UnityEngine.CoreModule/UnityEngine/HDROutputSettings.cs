using System;
using Il2CppInterop.Runtime;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine
{
	// Token: 0x02000B9A RID: 2970
	public class HDROutputSettings
	{
		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060039A1 RID: 14753 RVA: 0x0000386C File Offset: 0x00001A6C
		public static HDROutputSettings main
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060039A2 RID: 14754 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool active
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060039A3 RID: 14755 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool available
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060039A5 RID: 14757 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool automaticHDRTonemapping
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060039A6 RID: 14758 RVA: 0x0000386C File Offset: 0x00001A6C
		public ColorGamut displayColorGamut
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060039A7 RID: 14759 RVA: 0x0000386C File Offset: 0x00001A6C
		public RenderTextureFormat format
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060039A8 RID: 14760 RVA: 0x0000386C File Offset: 0x00001A6C
		public UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060039A9 RID: 14761 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060039AA RID: 14762 RVA: 0x0000386C File Offset: 0x00001A6C
		public float paperWhiteNits
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060039AB RID: 14763 RVA: 0x0000386C File Offset: 0x00001A6C
		public int maxFullFrameToneMapLuminance
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060039AC RID: 14764 RVA: 0x0000386C File Offset: 0x00001A6C
		public int maxToneMapLuminance
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060039AD RID: 14765 RVA: 0x0000386C File Offset: 0x00001A6C
		public int minToneMapLuminance
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060039AE RID: 14766 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool HDRModeChangeRequested
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestHDRModeChange(bool enabled)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x000B20F0 File Offset: 0x000B02F0
		public static void SetPaperWhiteInNits(float paperWhite)
		{
			int num = 0;
			bool available = HDROutputSettings.GetAvailable(num);
			if (available)
			{
				HDROutputSettings.SetPaperWhiteNits(num, paperWhite);
			}
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x000B2112 File Offset: 0x000B0312
		public static bool GetActive(int displayIndex)
		{
			return HDROutputSettings.GetActiveDelegateField(displayIndex);
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x000B21F4 File Offset: 0x000B03F4
		public static bool GetAvailable(int displayIndex)
		{
			return HDROutputSettings.GetAvailableDelegateField(displayIndex);
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x000B2204 File Offset: 0x000B0404
		public static bool GetAutomaticHDRTonemapping(int displayIndex)
		{
			return HDROutputSettings.GetAutomaticHDRTonemappingDelegateField(displayIndex);
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x000B2214 File Offset: 0x000B0414
		public static void SetAutomaticHDRTonemapping(int displayIndex, bool scripted)
		{
			HDROutputSettings.SetAutomaticHDRTonemappingDelegateField(displayIndex, scripted);
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x000B2228 File Offset: 0x000B0428
		public static ColorGamut GetDisplayColorGamut(int displayIndex)
		{
			return HDROutputSettings.GetDisplayColorGamutDelegateField(displayIndex);
		}

		// Token: 0x060039B7 RID: 14775 RVA: 0x000B2238 File Offset: 0x000B0438
		public static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat(int displayIndex)
		{
			return HDROutputSettings.GetGraphicsFormatDelegateField(displayIndex);
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x000B2248 File Offset: 0x000B0448
		public static float GetPaperWhiteNits(int displayIndex)
		{
			return HDROutputSettings.GetPaperWhiteNitsDelegateField(displayIndex);
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x000B2258 File Offset: 0x000B0458
		public static void SetPaperWhiteNits(int displayIndex, float paperWhite)
		{
			HDROutputSettings.SetPaperWhiteNitsDelegateField(displayIndex, paperWhite);
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x000B226C File Offset: 0x000B046C
		public static int GetMaxFullFrameToneMapLuminance(int displayIndex)
		{
			return HDROutputSettings.GetMaxFullFrameToneMapLuminanceDelegateField(displayIndex);
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x000B227C File Offset: 0x000B047C
		public static int GetMaxToneMapLuminance(int displayIndex)
		{
			return HDROutputSettings.GetMaxToneMapLuminanceDelegateField(displayIndex);
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x000B228C File Offset: 0x000B048C
		public static int GetMinToneMapLuminance(int displayIndex)
		{
			return HDROutputSettings.GetMinToneMapLuminanceDelegateField(displayIndex);
		}

		// Token: 0x060039BD RID: 14781 RVA: 0x000B229C File Offset: 0x000B049C
		public static bool GetHDRModeChangeRequested(int displayIndex)
		{
			return HDROutputSettings.GetHDRModeChangeRequestedDelegateField(displayIndex);
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x000B22AC File Offset: 0x000B04AC
		public static void RequestHDRModeChangeInternal(int displayIndex, bool enabled)
		{
			HDROutputSettings.RequestHDRModeChangeInternalDelegateField(displayIndex, enabled);
		}

		// Token: 0x040025B4 RID: 9652
		private static readonly HDROutputSettings.GetActiveDelegate GetActiveDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetActiveDelegate>("UnityEngine.HDROutputSettings::GetActive");

		// Token: 0x040025B5 RID: 9653
		private static readonly HDROutputSettings.GetAvailableDelegate GetAvailableDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetAvailableDelegate>("UnityEngine.HDROutputSettings::GetAvailable");

		// Token: 0x040025B6 RID: 9654
		private static readonly HDROutputSettings.GetAutomaticHDRTonemappingDelegate GetAutomaticHDRTonemappingDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetAutomaticHDRTonemappingDelegate>("UnityEngine.HDROutputSettings::GetAutomaticHDRTonemapping");

		// Token: 0x040025B7 RID: 9655
		private static readonly HDROutputSettings.SetAutomaticHDRTonemappingDelegate SetAutomaticHDRTonemappingDelegateField = IL2CPP.ResolveICall<HDROutputSettings.SetAutomaticHDRTonemappingDelegate>("UnityEngine.HDROutputSettings::SetAutomaticHDRTonemapping");

		// Token: 0x040025B8 RID: 9656
		private static readonly HDROutputSettings.GetDisplayColorGamutDelegate GetDisplayColorGamutDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetDisplayColorGamutDelegate>("UnityEngine.HDROutputSettings::GetDisplayColorGamut");

		// Token: 0x040025B9 RID: 9657
		private static readonly HDROutputSettings.GetGraphicsFormatDelegate GetGraphicsFormatDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetGraphicsFormatDelegate>("UnityEngine.HDROutputSettings::GetGraphicsFormat");

		// Token: 0x040025BA RID: 9658
		private static readonly HDROutputSettings.GetPaperWhiteNitsDelegate GetPaperWhiteNitsDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetPaperWhiteNitsDelegate>("UnityEngine.HDROutputSettings::GetPaperWhiteNits");

		// Token: 0x040025BB RID: 9659
		private static readonly HDROutputSettings.SetPaperWhiteNitsDelegate SetPaperWhiteNitsDelegateField = IL2CPP.ResolveICall<HDROutputSettings.SetPaperWhiteNitsDelegate>("UnityEngine.HDROutputSettings::SetPaperWhiteNits");

		// Token: 0x040025BC RID: 9660
		private static readonly HDROutputSettings.GetMaxFullFrameToneMapLuminanceDelegate GetMaxFullFrameToneMapLuminanceDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetMaxFullFrameToneMapLuminanceDelegate>("UnityEngine.HDROutputSettings::GetMaxFullFrameToneMapLuminance");

		// Token: 0x040025BD RID: 9661
		private static readonly HDROutputSettings.GetMaxToneMapLuminanceDelegate GetMaxToneMapLuminanceDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetMaxToneMapLuminanceDelegate>("UnityEngine.HDROutputSettings::GetMaxToneMapLuminance");

		// Token: 0x040025BE RID: 9662
		private static readonly HDROutputSettings.GetMinToneMapLuminanceDelegate GetMinToneMapLuminanceDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetMinToneMapLuminanceDelegate>("UnityEngine.HDROutputSettings::GetMinToneMapLuminance");

		// Token: 0x040025BF RID: 9663
		private static readonly HDROutputSettings.GetHDRModeChangeRequestedDelegate GetHDRModeChangeRequestedDelegateField = IL2CPP.ResolveICall<HDROutputSettings.GetHDRModeChangeRequestedDelegate>("UnityEngine.HDROutputSettings::GetHDRModeChangeRequested");

		// Token: 0x040025C0 RID: 9664
		private static readonly HDROutputSettings.RequestHDRModeChangeInternalDelegate RequestHDRModeChangeInternalDelegateField = IL2CPP.ResolveICall<HDROutputSettings.RequestHDRModeChangeInternalDelegate>("UnityEngine.HDROutputSettings::RequestHDRModeChangeInternal");

		// Token: 0x02000B9B RID: 2971
		// (Invoke) Token: 0x060039C0 RID: 14784
		private delegate bool GetActiveDelegate(int displayIndex);

		// Token: 0x02000B9C RID: 2972
		// (Invoke) Token: 0x060039C2 RID: 14786
		private delegate bool GetAvailableDelegate(int displayIndex);

		// Token: 0x02000B9D RID: 2973
		// (Invoke) Token: 0x060039C4 RID: 14788
		private delegate bool GetAutomaticHDRTonemappingDelegate(int displayIndex);

		// Token: 0x02000B9E RID: 2974
		// (Invoke) Token: 0x060039C6 RID: 14790
		private delegate void SetAutomaticHDRTonemappingDelegate(int displayIndex, bool scripted);

		// Token: 0x02000B9F RID: 2975
		// (Invoke) Token: 0x060039C8 RID: 14792
		private delegate ColorGamut GetDisplayColorGamutDelegate(int displayIndex);

		// Token: 0x02000BA0 RID: 2976
		// (Invoke) Token: 0x060039CA RID: 14794
		private delegate UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormatDelegate(int displayIndex);

		// Token: 0x02000BA1 RID: 2977
		// (Invoke) Token: 0x060039CC RID: 14796
		private delegate float GetPaperWhiteNitsDelegate(int displayIndex);

		// Token: 0x02000BA2 RID: 2978
		// (Invoke) Token: 0x060039CE RID: 14798
		private delegate void SetPaperWhiteNitsDelegate(int displayIndex, float paperWhite);

		// Token: 0x02000BA3 RID: 2979
		// (Invoke) Token: 0x060039D0 RID: 14800
		private delegate int GetMaxFullFrameToneMapLuminanceDelegate(int displayIndex);

		// Token: 0x02000BA4 RID: 2980
		// (Invoke) Token: 0x060039D2 RID: 14802
		private delegate int GetMaxToneMapLuminanceDelegate(int displayIndex);

		// Token: 0x02000BA5 RID: 2981
		// (Invoke) Token: 0x060039D4 RID: 14804
		private delegate int GetMinToneMapLuminanceDelegate(int displayIndex);

		// Token: 0x02000BA6 RID: 2982
		// (Invoke) Token: 0x060039D6 RID: 14806
		private delegate bool GetHDRModeChangeRequestedDelegate(int displayIndex);

		// Token: 0x02000BA7 RID: 2983
		// (Invoke) Token: 0x060039D8 RID: 14808
		private delegate void RequestHDRModeChangeInternalDelegate(int displayIndex, bool enabled);
	}
}
