using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Device
{
	// Token: 0x02000C32 RID: 3122
	public static class Screen
	{
		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06003B7F RID: 15231 RVA: 0x000B4683 File Offset: 0x000B2883
		// (set) Token: 0x06003B80 RID: 15232 RVA: 0x000B468A File Offset: 0x000B288A
		public static float brightness
		{
			get
			{
				return Screen.brightness;
			}
			set
			{
				Screen.brightness = value;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06003B81 RID: 15233 RVA: 0x000B4693 File Offset: 0x000B2893
		// (set) Token: 0x06003B82 RID: 15234 RVA: 0x000B469A File Offset: 0x000B289A
		public static bool autorotateToLandscapeLeft
		{
			get
			{
				return Screen.autorotateToLandscapeLeft;
			}
			set
			{
				Screen.autorotateToLandscapeLeft = value;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06003B83 RID: 15235 RVA: 0x000B46A3 File Offset: 0x000B28A3
		// (set) Token: 0x06003B84 RID: 15236 RVA: 0x000B46AA File Offset: 0x000B28AA
		public static bool autorotateToLandscapeRight
		{
			get
			{
				return Screen.autorotateToLandscapeRight;
			}
			set
			{
				Screen.autorotateToLandscapeRight = value;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06003B85 RID: 15237 RVA: 0x000B46B3 File Offset: 0x000B28B3
		// (set) Token: 0x06003B86 RID: 15238 RVA: 0x000B46BA File Offset: 0x000B28BA
		public static bool autorotateToPortrait
		{
			get
			{
				return Screen.autorotateToPortrait;
			}
			set
			{
				Screen.autorotateToPortrait = value;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06003B87 RID: 15239 RVA: 0x000B46C3 File Offset: 0x000B28C3
		// (set) Token: 0x06003B88 RID: 15240 RVA: 0x000B46CA File Offset: 0x000B28CA
		public static bool autorotateToPortraitUpsideDown
		{
			get
			{
				return Screen.autorotateToPortraitUpsideDown;
			}
			set
			{
				Screen.autorotateToPortraitUpsideDown = value;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06003B89 RID: 15241 RVA: 0x000B46D3 File Offset: 0x000B28D3
		public static Resolution currentResolution
		{
			get
			{
				return Screen.currentResolution;
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x000B46DA File Offset: 0x000B28DA
		public static Il2CppStructArray<Rect> cutouts
		{
			get
			{
				return Screen.cutouts;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06003B8B RID: 15243 RVA: 0x000B46E1 File Offset: 0x000B28E1
		public static float dpi
		{
			get
			{
				return Screen.dpi;
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x000B46E8 File Offset: 0x000B28E8
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x000B46EF File Offset: 0x000B28EF
		public static bool fullScreen
		{
			get
			{
				return Screen.fullScreen;
			}
			set
			{
				Screen.fullScreen = value;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06003B8E RID: 15246 RVA: 0x000B46F8 File Offset: 0x000B28F8
		// (set) Token: 0x06003B8F RID: 15247 RVA: 0x000B46FF File Offset: 0x000B28FF
		public static FullScreenMode fullScreenMode
		{
			get
			{
				return Screen.fullScreenMode;
			}
			set
			{
				Screen.fullScreenMode = value;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06003B90 RID: 15248 RVA: 0x000B4708 File Offset: 0x000B2908
		public static int height
		{
			get
			{
				return Screen.height;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06003B91 RID: 15249 RVA: 0x000B470F File Offset: 0x000B290F
		public static int width
		{
			get
			{
				return Screen.width;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06003B92 RID: 15250 RVA: 0x000B4716 File Offset: 0x000B2916
		// (set) Token: 0x06003B93 RID: 15251 RVA: 0x000B471D File Offset: 0x000B291D
		public static ScreenOrientation orientation
		{
			get
			{
				return Screen.orientation;
			}
			set
			{
				Screen.orientation = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06003B94 RID: 15252 RVA: 0x000B4726 File Offset: 0x000B2926
		public static Il2CppStructArray<Resolution> resolutions
		{
			get
			{
				return Screen.resolutions;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06003B95 RID: 15253 RVA: 0x000B472D File Offset: 0x000B292D
		public static Rect safeArea
		{
			get
			{
				return Screen.safeArea;
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06003B96 RID: 15254 RVA: 0x000B4734 File Offset: 0x000B2934
		// (set) Token: 0x06003B97 RID: 15255 RVA: 0x000B473B File Offset: 0x000B293B
		public static int sleepTimeout
		{
			get
			{
				return Screen.sleepTimeout;
			}
			set
			{
				Screen.sleepTimeout = value;
			}
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x000B4744 File Offset: 0x000B2944
		public static void SetResolution(int width, int height, FullScreenMode fullscreenMode, int preferredRefreshRate)
		{
			Screen.SetResolution(width, height, fullscreenMode, preferredRefreshRate);
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x000B4751 File Offset: 0x000B2951
		public static void SetResolution(int width, int height, FullScreenMode fullscreenMode)
		{
			Screen.SetResolution(width, height, fullscreenMode, 0);
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x000B475E File Offset: 0x000B295E
		public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate)
		{
			Screen.SetResolution(width, height, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed, preferredRefreshRate);
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x000B4771 File Offset: 0x000B2971
		public static void SetResolution(int width, int height, bool fullscreen)
		{
			Screen.SetResolution(width, height, fullscreen, 0);
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06003B9C RID: 15260 RVA: 0x000B477E File Offset: 0x000B297E
		public static Vector2Int mainWindowPosition
		{
			get
			{
				return Screen.mainWindowPosition;
			}
		}
	}
}
