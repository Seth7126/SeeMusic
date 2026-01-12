using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020001CE RID: 462
	public sealed class Screen : Object
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0001D70C File Offset: 0x0001B90C
		public unsafe static int width
		{
			[CallerCount(273)]
			[CachedScanResults(RefRangeStart = 761468, RefRangeEnd = 761741, XrefRangeStart = 761466, XrefRangeEnd = 761468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_get_width_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001D750 File Offset: 0x0001B950
		public unsafe static int height
		{
			[CallerCount(359)]
			[CachedScanResults(RefRangeStart = 761743, RefRangeEnd = 762102, XrefRangeStart = 761741, XrefRangeEnd = 761743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_get_height_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0001D794 File Offset: 0x0001B994
		public unsafe static float dpi
		{
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 762104, RefRangeEnd = 762133, XrefRangeStart = 762102, XrefRangeEnd = 762104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_get_dpi_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0001D7D8 File Offset: 0x0001B9D8
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 762135, RefRangeEnd = 762160, XrefRangeStart = 762133, XrefRangeEnd = 762135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScreenOrientation GetScreenOrientation()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_GetScreenOrientation_Private_Static_ScreenOrientation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001D81C File Offset: 0x0001BA1C
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x0001DD78 File Offset: 0x0001BF78
		public unsafe static ScreenOrientation orientation
		{
			[CallerCount(25)]
			[CachedScanResults(RefRangeStart = 762135, RefRangeEnd = 762160, XrefRangeStart = 762135, XrefRangeEnd = 762160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_get_orientation_Public_Static_get_ScreenOrientation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = value == ScreenOrientation.Unknown;
				if (flag)
				{
					Debug.Log("ScreenOrientation.Unknown is deprecated. Please use ScreenOrientation.AutoRotation");
					value = ScreenOrientation.AutoRotation;
				}
				Screen.RequestOrientation(value);
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0001DDA5 File Offset: 0x0001BFA5
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0001D860 File Offset: 0x0001BA60
		public unsafe static int sleepTimeout
		{
			get
			{
				return Screen.get_sleepTimeoutDelegateField();
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 762162, RefRangeEnd = 762163, XrefRangeStart = 762160, XrefRangeEnd = 762162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_set_sleepTimeout_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0001D8A8 File Offset: 0x0001BAA8
		public unsafe static Resolution currentResolution
		{
			[CallerCount(53)]
			[CachedScanResults(RefRangeStart = 762165, RefRangeEnd = 762218, XrefRangeStart = 762163, XrefRangeEnd = 762165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_get_currentResolution_Public_Static_get_Resolution_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0001D8EC File Offset: 0x0001BAEC
		// (set) Token: 0x0600092F RID: 2351 RVA: 0x0001D930 File Offset: 0x0001BB30
		public unsafe static bool fullScreen
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 762220, RefRangeEnd = 762236, XrefRangeStart = 762218, XrefRangeEnd = 762220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_get_fullScreen_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 762238, RefRangeEnd = 762240, XrefRangeStart = 762236, XrefRangeEnd = 762238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_set_fullScreen_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0001D978 File Offset: 0x0001BB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762240, XrefRangeEnd = 762242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetResolution(int width, int height, FullScreenMode fullscreenMode, int preferredRefreshRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullscreenMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preferredRefreshRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_FullScreenMode_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0001D9F8 File Offset: 0x0001BBF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762244, RefRangeEnd = 762245, XrefRangeStart = 762242, XrefRangeEnd = 762244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullscreen;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preferredRefreshRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0001DA78 File Offset: 0x0001BC78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762245, XrefRangeEnd = 762247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetResolution(int width, int height, bool fullscreen)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullscreen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762247, XrefRangeEnd = 762249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_currentResolution_Injected(out Resolution ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Screen.NativeMethodInfoPtr_get_currentResolution_Injected_Private_Static_Void_byref_Resolution_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0001DB2C File Offset: 0x0001BD2C
		// Note: this type is marked as 'beforefieldinit'.
		static Screen()
		{
			Il2CppClassPointerStore<Screen>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Screen");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Screen>.NativeClassPtr);
			Screen.NativeMethodInfoPtr_get_width_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663952);
			Screen.NativeMethodInfoPtr_get_height_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663953);
			Screen.NativeMethodInfoPtr_get_dpi_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663954);
			Screen.NativeMethodInfoPtr_GetScreenOrientation_Private_Static_ScreenOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663955);
			Screen.NativeMethodInfoPtr_get_orientation_Public_Static_get_ScreenOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663956);
			Screen.NativeMethodInfoPtr_set_sleepTimeout_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663957);
			Screen.NativeMethodInfoPtr_get_currentResolution_Public_Static_get_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663958);
			Screen.NativeMethodInfoPtr_get_fullScreen_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663959);
			Screen.NativeMethodInfoPtr_set_fullScreen_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663960);
			Screen.NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_FullScreenMode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663961);
			Screen.NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663962);
			Screen.NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663963);
			Screen.NativeMethodInfoPtr_get_currentResolution_Injected_Private_Static_Void_byref_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Screen>.NativeClassPtr, 100663964);
			Screen.RequestOrientationDelegateField = IL2CPP.ResolveICall<Screen.RequestOrientationDelegate>("UnityEngine.Screen::RequestOrientation");
			Screen.get_sleepTimeoutDelegateField = IL2CPP.ResolveICall<Screen.get_sleepTimeoutDelegate>("UnityEngine.Screen::get_sleepTimeout");
			Screen.IsOrientationEnabledDelegateField = IL2CPP.ResolveICall<Screen.IsOrientationEnabledDelegate>("UnityEngine.Screen::IsOrientationEnabled");
			Screen.SetOrientationEnabledDelegateField = IL2CPP.ResolveICall<Screen.SetOrientationEnabledDelegate>("UnityEngine.Screen::SetOrientationEnabled");
			Screen.get_fullScreenModeDelegateField = IL2CPP.ResolveICall<Screen.get_fullScreenModeDelegate>("UnityEngine.Screen::get_fullScreenMode");
			Screen.set_fullScreenModeDelegateField = IL2CPP.ResolveICall<Screen.set_fullScreenModeDelegate>("UnityEngine.Screen::set_fullScreenMode");
			Screen.get_cutoutsDelegateField = IL2CPP.ResolveICall<Screen.get_cutoutsDelegate>("UnityEngine.Screen::get_cutouts");
			Screen.get_resolutionsDelegateField = IL2CPP.ResolveICall<Screen.get_resolutionsDelegate>("UnityEngine.Screen::get_resolutions");
			Screen.get_brightnessDelegateField = IL2CPP.ResolveICall<Screen.get_brightnessDelegate>("UnityEngine.Screen::get_brightness");
			Screen.set_brightnessDelegateField = IL2CPP.ResolveICall<Screen.set_brightnessDelegate>("UnityEngine.Screen::set_brightness");
			Screen.get_safeArea_InjectedDelegateField = IL2CPP.ResolveICall<Screen.get_safeArea_InjectedDelegate>("UnityEngine.Screen::get_safeArea_Injected");
			Screen.GetMainWindowPosition_InjectedDelegateField = IL2CPP.ResolveICall<Screen.GetMainWindowPosition_InjectedDelegate>("UnityEngine.Screen::GetMainWindowPosition_Injected");
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Screen(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0001DD14 File Offset: 0x0001BF14
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x0001DD30 File Offset: 0x0001BF30
		public static bool lockCursor
		{
			get
			{
				return CursorLockMode.Locked == Cursor.lockState;
			}
			set
			{
				if (value)
				{
					Cursor.visible = false;
					Cursor.lockState = CursorLockMode.Locked;
				}
				else
				{
					Cursor.lockState = CursorLockMode.None;
					Cursor.visible = true;
				}
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0001DD65 File Offset: 0x0001BF65
		public static void RequestOrientation(ScreenOrientation orient)
		{
			Screen.RequestOrientationDelegateField(orient);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0001DDB1 File Offset: 0x0001BFB1
		public static bool IsOrientationEnabled(EnabledOrientation orient)
		{
			return Screen.IsOrientationEnabledDelegateField(orient);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0001DDC1 File Offset: 0x0001BFC1
		public static void SetOrientationEnabled(EnabledOrientation orient, bool enabled)
		{
			Screen.SetOrientationEnabledDelegateField(orient, enabled);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0001DDD8 File Offset: 0x0001BFD8
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x0001DDF0 File Offset: 0x0001BFF0
		public static bool autorotateToPortrait
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToPortrait);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToPortrait, value);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0001DDFC File Offset: 0x0001BFFC
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0001DE14 File Offset: 0x0001C014
		public static bool autorotateToPortraitUpsideDown
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToPortraitUpsideDown);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToPortraitUpsideDown, value);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x0001DE20 File Offset: 0x0001C020
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x0001DE38 File Offset: 0x0001C038
		public static bool autorotateToLandscapeLeft
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeLeft);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeLeft, value);
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x0001DE44 File Offset: 0x0001C044
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x0001DE5C File Offset: 0x0001C05C
		public static bool autorotateToLandscapeRight
		{
			get
			{
				return Screen.IsOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeRight);
			}
			set
			{
				Screen.SetOrientationEnabled(EnabledOrientation.kAutorotateToLandscapeRight, value);
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0001DE67 File Offset: 0x0001C067
		// (set) Token: 0x06000946 RID: 2374 RVA: 0x0001DE73 File Offset: 0x0001C073
		public static FullScreenMode fullScreenMode
		{
			get
			{
				return Screen.get_fullScreenModeDelegateField();
			}
			set
			{
				Screen.set_fullScreenModeDelegateField(value);
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x0001DE84 File Offset: 0x0001C084
		public static Rect safeArea
		{
			get
			{
				Rect rect;
				Screen.get_safeArea_Injected(out rect);
				return rect;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0001DE9C File Offset: 0x0001C09C
		public static Il2CppStructArray<Rect> cutouts
		{
			get
			{
				IntPtr intPtr = Screen.get_cutoutsDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Rect>>(intPtr2) : null;
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0001DECB File Offset: 0x0001C0CB
		public static void SetResolution(int width, int height, FullScreenMode fullscreenMode)
		{
			Screen.SetResolution(width, height, fullscreenMode, 0);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0001DED8 File Offset: 0x0001C0D8
		public static Vector2Int mainWindowPosition
		{
			get
			{
				return Screen.GetMainWindowPosition();
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0001DEF0 File Offset: 0x0001C0F0
		public static Vector2Int GetMainWindowPosition()
		{
			Vector2Int vector2Int;
			Screen.GetMainWindowPosition_Injected(out vector2Int);
			return vector2Int;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x0001DF08 File Offset: 0x0001C108
		public static Il2CppStructArray<Resolution> resolutions
		{
			get
			{
				IntPtr intPtr = Screen.get_resolutionsDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Resolution>>(intPtr2) : null;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0001DF37 File Offset: 0x0001C137
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x0001DF43 File Offset: 0x0001C143
		public static float brightness
		{
			get
			{
				return Screen.get_brightnessDelegateField();
			}
			set
			{
				Screen.set_brightnessDelegateField(value);
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0001DF53 File Offset: 0x0001C153
		public static void get_safeArea_Injected(out Rect ret)
		{
			Screen.get_safeArea_InjectedDelegateField(out ret);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0001DF63 File Offset: 0x0001C163
		public static void GetMainWindowPosition_Injected(out Vector2Int ret)
		{
			Screen.GetMainWindowPosition_InjectedDelegateField(out ret);
		}

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_Static_get_Int32_0;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_Static_get_Int32_0;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeMethodInfoPtr_get_dpi_Public_Static_get_Single_0;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeMethodInfoPtr_GetScreenOrientation_Private_Static_ScreenOrientation_0;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeMethodInfoPtr_get_orientation_Public_Static_get_ScreenOrientation_0;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeMethodInfoPtr_set_sleepTimeout_Public_Static_set_Void_Int32_0;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeMethodInfoPtr_get_currentResolution_Public_Static_get_Resolution_0;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeMethodInfoPtr_get_fullScreen_Public_Static_get_Boolean_0;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeMethodInfoPtr_set_fullScreen_Public_Static_set_Void_Boolean_0;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_FullScreenMode_Int32_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_Boolean_Int32_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr_SetResolution_Public_Static_Void_Int32_Int32_Boolean_0;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeMethodInfoPtr_get_currentResolution_Injected_Private_Static_Void_byref_Resolution_0;

		// Token: 0x040005CF RID: 1487
		private static readonly Screen.RequestOrientationDelegate RequestOrientationDelegateField;

		// Token: 0x040005D0 RID: 1488
		private static readonly Screen.get_sleepTimeoutDelegate get_sleepTimeoutDelegateField;

		// Token: 0x040005D1 RID: 1489
		private static readonly Screen.IsOrientationEnabledDelegate IsOrientationEnabledDelegateField;

		// Token: 0x040005D2 RID: 1490
		private static readonly Screen.SetOrientationEnabledDelegate SetOrientationEnabledDelegateField;

		// Token: 0x040005D3 RID: 1491
		private static readonly Screen.get_fullScreenModeDelegate get_fullScreenModeDelegateField;

		// Token: 0x040005D4 RID: 1492
		private static readonly Screen.set_fullScreenModeDelegate set_fullScreenModeDelegateField;

		// Token: 0x040005D5 RID: 1493
		private static readonly Screen.get_cutoutsDelegate get_cutoutsDelegateField;

		// Token: 0x040005D6 RID: 1494
		private static readonly Screen.get_resolutionsDelegate get_resolutionsDelegateField;

		// Token: 0x040005D7 RID: 1495
		private static readonly Screen.get_brightnessDelegate get_brightnessDelegateField;

		// Token: 0x040005D8 RID: 1496
		private static readonly Screen.set_brightnessDelegate set_brightnessDelegateField;

		// Token: 0x040005D9 RID: 1497
		private static readonly Screen.get_safeArea_InjectedDelegate get_safeArea_InjectedDelegateField;

		// Token: 0x040005DA RID: 1498
		private static readonly Screen.GetMainWindowPosition_InjectedDelegate GetMainWindowPosition_InjectedDelegateField;

		// Token: 0x020001CF RID: 463
		// (Invoke) Token: 0x06000952 RID: 2386
		private delegate void RequestOrientationDelegate(ScreenOrientation orient);

		// Token: 0x020001D0 RID: 464
		// (Invoke) Token: 0x06000954 RID: 2388
		private delegate int get_sleepTimeoutDelegate();

		// Token: 0x020001D1 RID: 465
		// (Invoke) Token: 0x06000956 RID: 2390
		private delegate bool IsOrientationEnabledDelegate(EnabledOrientation orient);

		// Token: 0x020001D2 RID: 466
		// (Invoke) Token: 0x06000958 RID: 2392
		private delegate void SetOrientationEnabledDelegate(EnabledOrientation orient, bool enabled);

		// Token: 0x020001D3 RID: 467
		// (Invoke) Token: 0x0600095A RID: 2394
		private delegate FullScreenMode get_fullScreenModeDelegate();

		// Token: 0x020001D4 RID: 468
		// (Invoke) Token: 0x0600095C RID: 2396
		private delegate void set_fullScreenModeDelegate(FullScreenMode value);

		// Token: 0x020001D5 RID: 469
		// (Invoke) Token: 0x0600095E RID: 2398
		private delegate IntPtr get_cutoutsDelegate();

		// Token: 0x020001D6 RID: 470
		// (Invoke) Token: 0x06000960 RID: 2400
		private delegate IntPtr get_resolutionsDelegate();

		// Token: 0x020001D7 RID: 471
		// (Invoke) Token: 0x06000962 RID: 2402
		private delegate float get_brightnessDelegate();

		// Token: 0x020001D8 RID: 472
		// (Invoke) Token: 0x06000964 RID: 2404
		private delegate void set_brightnessDelegate(float value);

		// Token: 0x020001D9 RID: 473
		// (Invoke) Token: 0x06000966 RID: 2406
		private delegate void get_safeArea_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x020001DA RID: 474
		// (Invoke) Token: 0x06000968 RID: 2408
		private delegate void GetMainWindowPosition_InjectedDelegate([Out] IntPtr ret);
	}
}
