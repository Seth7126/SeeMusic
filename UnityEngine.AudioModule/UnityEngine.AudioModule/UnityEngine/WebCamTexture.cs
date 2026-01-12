using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000071 RID: 113
	public sealed class WebCamTexture : Texture
	{
		// Token: 0x060001DC RID: 476 RVA: 0x00006BA4 File Offset: 0x00004DA4
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1172015, RefRangeEnd = 1172030, XrefRangeStart = 1172008, XrefRangeEnd = 1172015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCamTexture.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00006BE8 File Offset: 0x00004DE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172032, RefRangeEnd = 1172033, XrefRangeStart = 1172030, XrefRangeEnd = 1172032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<Color32> GetPixels32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCamTexture.NativeMethodInfoPtr_GetPixels32_Public_Il2CppStructArray_1_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr3) : null;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00006C40 File Offset: 0x00004E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172033, XrefRangeEnd = 1172035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<Color32> GetPixels32(Il2CppStructArray<Color32> colors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colors);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCamTexture.NativeMethodInfoPtr_GetPixels32_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr3) : null;
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00006CB0 File Offset: 0x00004EB0
		// Note: this type is marked as 'beforefieldinit'.
		static WebCamTexture()
		{
			Il2CppClassPointerStore<WebCamTexture>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "WebCamTexture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebCamTexture>.NativeClassPtr);
			WebCamTexture.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCamTexture>.NativeClassPtr, 100663420);
			WebCamTexture.NativeMethodInfoPtr_GetPixels32_Public_Il2CppStructArray_1_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCamTexture>.NativeClassPtr, 100663421);
			WebCamTexture.NativeMethodInfoPtr_GetPixels32_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCamTexture>.NativeClassPtr, 100663422);
			WebCamTexture.PlayDelegateField = IL2CPP.ResolveICall<WebCamTexture.PlayDelegate>("UnityEngine.WebCamTexture::Play");
			WebCamTexture.PauseDelegateField = IL2CPP.ResolveICall<WebCamTexture.PauseDelegate>("UnityEngine.WebCamTexture::Pause");
			WebCamTexture.get_isPlayingDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_isPlayingDelegate>("UnityEngine.WebCamTexture::get_isPlaying");
			WebCamTexture.get_deviceNameDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_deviceNameDelegate>("UnityEngine.WebCamTexture::get_deviceName");
			WebCamTexture.set_deviceNameDelegateField = IL2CPP.ResolveICall<WebCamTexture.set_deviceNameDelegate>("UnityEngine.WebCamTexture::set_deviceName");
			WebCamTexture.get_requestedFPSDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_requestedFPSDelegate>("UnityEngine.WebCamTexture::get_requestedFPS");
			WebCamTexture.set_requestedFPSDelegateField = IL2CPP.ResolveICall<WebCamTexture.set_requestedFPSDelegate>("UnityEngine.WebCamTexture::set_requestedFPS");
			WebCamTexture.get_requestedWidthDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_requestedWidthDelegate>("UnityEngine.WebCamTexture::get_requestedWidth");
			WebCamTexture.set_requestedWidthDelegateField = IL2CPP.ResolveICall<WebCamTexture.set_requestedWidthDelegate>("UnityEngine.WebCamTexture::set_requestedWidth");
			WebCamTexture.get_requestedHeightDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_requestedHeightDelegate>("UnityEngine.WebCamTexture::get_requestedHeight");
			WebCamTexture.set_requestedHeightDelegateField = IL2CPP.ResolveICall<WebCamTexture.set_requestedHeightDelegate>("UnityEngine.WebCamTexture::set_requestedHeight");
			WebCamTexture.get_videoRotationAngleDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_videoRotationAngleDelegate>("UnityEngine.WebCamTexture::get_videoRotationAngle");
			WebCamTexture.get_videoVerticallyMirroredDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_videoVerticallyMirroredDelegate>("UnityEngine.WebCamTexture::get_videoVerticallyMirrored");
			WebCamTexture.get_didUpdateThisFrameDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_didUpdateThisFrameDelegate>("UnityEngine.WebCamTexture::get_didUpdateThisFrame");
			WebCamTexture.GetPixelsDelegateField = IL2CPP.ResolveICall<WebCamTexture.GetPixelsDelegate>("UnityEngine.WebCamTexture::GetPixels");
			WebCamTexture.get_isDepthDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_isDepthDelegate>("UnityEngine.WebCamTexture::get_isDepth");
			WebCamTexture.Internal_CreateWebCamTextureDelegateField = IL2CPP.ResolveICall<WebCamTexture.Internal_CreateWebCamTextureDelegate>("UnityEngine.WebCamTexture::Internal_CreateWebCamTexture");
			WebCamTexture.GetPixel_InjectedDelegateField = IL2CPP.ResolveICall<WebCamTexture.GetPixel_InjectedDelegate>("UnityEngine.WebCamTexture::GetPixel_Injected");
			WebCamTexture.get_internalAutoFocusPoint_InjectedDelegateField = IL2CPP.ResolveICall<WebCamTexture.get_internalAutoFocusPoint_InjectedDelegate>("UnityEngine.WebCamTexture::get_internalAutoFocusPoint_Injected");
			WebCamTexture.set_internalAutoFocusPoint_InjectedDelegateField = IL2CPP.ResolveICall<WebCamTexture.set_internalAutoFocusPoint_InjectedDelegate>("UnityEngine.WebCamTexture::set_internalAutoFocusPoint_Injected");
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00006E48 File Offset: 0x00005048
		public WebCamTexture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00006E51 File Offset: 0x00005051
		public void Play()
		{
			WebCamTexture.PlayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00006E63 File Offset: 0x00005063
		public void Pause()
		{
			WebCamTexture.PauseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00006E75 File Offset: 0x00005075
		public bool isPlaying
		{
			get
			{
				return WebCamTexture.get_isPlayingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00006E88 File Offset: 0x00005088
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x00006EB2 File Offset: 0x000050B2
		public string deviceName
		{
			get
			{
				IntPtr intPtr = WebCamTexture.get_deviceNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				WebCamTexture.set_deviceNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00006ECD File Offset: 0x000050CD
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00006EDF File Offset: 0x000050DF
		public float requestedFPS
		{
			get
			{
				return WebCamTexture.get_requestedFPSDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WebCamTexture.set_requestedFPSDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00006EF5 File Offset: 0x000050F5
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00006F07 File Offset: 0x00005107
		public int requestedWidth
		{
			get
			{
				return WebCamTexture.get_requestedWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WebCamTexture.set_requestedWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00006F1D File Offset: 0x0000511D
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00006F2F File Offset: 0x0000512F
		public int requestedHeight
		{
			get
			{
				return WebCamTexture.get_requestedHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WebCamTexture.set_requestedHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00006F45 File Offset: 0x00005145
		public int videoRotationAngle
		{
			get
			{
				return WebCamTexture.get_videoRotationAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00006F57 File Offset: 0x00005157
		public bool videoVerticallyMirrored
		{
			get
			{
				return WebCamTexture.get_videoVerticallyMirroredDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00006F69 File Offset: 0x00005169
		public bool didUpdateThisFrame
		{
			get
			{
				return WebCamTexture.get_didUpdateThisFrameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00006F7C File Offset: 0x0000517C
		public Color GetPixel(int x, int y)
		{
			Color color;
			this.GetPixel_Injected(x, y, out color);
			return color;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00006F94 File Offset: 0x00005194
		public Il2CppStructArray<Color> GetPixels()
		{
			return this.GetPixels(0, 0, this.width, this.height);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00006FBC File Offset: 0x000051BC
		public Il2CppStructArray<Color> GetPixels(int x, int y, int blockWidth, int blockHeight)
		{
			IntPtr intPtr = WebCamTexture.GetPixelsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y, blockWidth, blockHeight);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00006B6F File Offset: 0x00004D6F
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00006B6F File Offset: 0x00004D6F
		public Vector2? autoFocusPoint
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00007004 File Offset: 0x00005204
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000701A File Offset: 0x0000521A
		public Vector2 internalAutoFocusPoint
		{
			get
			{
				Vector2 vector;
				this.get_internalAutoFocusPoint_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_internalAutoFocusPoint_Injected(ref value);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00007024 File Offset: 0x00005224
		public bool isDepth
		{
			get
			{
				return WebCamTexture.get_isDepthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00007036 File Offset: 0x00005236
		public static void Internal_CreateWebCamTexture(WebCamTexture self, string scriptingDevice, int requestedWidth, int requestedHeight, int maxFramerate)
		{
			WebCamTexture.Internal_CreateWebCamTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.ManagedStringToIl2Cpp(scriptingDevice), requestedWidth, requestedHeight, maxFramerate);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00007060 File Offset: 0x00005260
		public void GetPixel_Injected(int x, int y, out Color ret)
		{
			WebCamTexture.GetPixel_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y, out ret);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000707E File Offset: 0x0000527E
		public void get_internalAutoFocusPoint_Injected(out Vector2 ret)
		{
			WebCamTexture.get_internalAutoFocusPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00007094 File Offset: 0x00005294
		public void set_internalAutoFocusPoint_Injected(ref Vector2 value)
		{
			WebCamTexture.set_internalAutoFocusPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_GetPixels32_Public_Il2CppStructArray_1_Color32_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_GetPixels32_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_0;

		// Token: 0x0400011F RID: 287
		private static readonly WebCamTexture.PlayDelegate PlayDelegateField;

		// Token: 0x04000120 RID: 288
		private static readonly WebCamTexture.PauseDelegate PauseDelegateField;

		// Token: 0x04000121 RID: 289
		private static readonly WebCamTexture.get_isPlayingDelegate get_isPlayingDelegateField;

		// Token: 0x04000122 RID: 290
		private static readonly WebCamTexture.get_deviceNameDelegate get_deviceNameDelegateField;

		// Token: 0x04000123 RID: 291
		private static readonly WebCamTexture.set_deviceNameDelegate set_deviceNameDelegateField;

		// Token: 0x04000124 RID: 292
		private static readonly WebCamTexture.get_requestedFPSDelegate get_requestedFPSDelegateField;

		// Token: 0x04000125 RID: 293
		private static readonly WebCamTexture.set_requestedFPSDelegate set_requestedFPSDelegateField;

		// Token: 0x04000126 RID: 294
		private static readonly WebCamTexture.get_requestedWidthDelegate get_requestedWidthDelegateField;

		// Token: 0x04000127 RID: 295
		private static readonly WebCamTexture.set_requestedWidthDelegate set_requestedWidthDelegateField;

		// Token: 0x04000128 RID: 296
		private static readonly WebCamTexture.get_requestedHeightDelegate get_requestedHeightDelegateField;

		// Token: 0x04000129 RID: 297
		private static readonly WebCamTexture.set_requestedHeightDelegate set_requestedHeightDelegateField;

		// Token: 0x0400012A RID: 298
		private static readonly WebCamTexture.get_videoRotationAngleDelegate get_videoRotationAngleDelegateField;

		// Token: 0x0400012B RID: 299
		private static readonly WebCamTexture.get_videoVerticallyMirroredDelegate get_videoVerticallyMirroredDelegateField;

		// Token: 0x0400012C RID: 300
		private static readonly WebCamTexture.get_didUpdateThisFrameDelegate get_didUpdateThisFrameDelegateField;

		// Token: 0x0400012D RID: 301
		private static readonly WebCamTexture.GetPixelsDelegate GetPixelsDelegateField;

		// Token: 0x0400012E RID: 302
		private static readonly WebCamTexture.get_isDepthDelegate get_isDepthDelegateField;

		// Token: 0x0400012F RID: 303
		private static readonly WebCamTexture.Internal_CreateWebCamTextureDelegate Internal_CreateWebCamTextureDelegateField;

		// Token: 0x04000130 RID: 304
		private static readonly WebCamTexture.GetPixel_InjectedDelegate GetPixel_InjectedDelegateField;

		// Token: 0x04000131 RID: 305
		private static readonly WebCamTexture.get_internalAutoFocusPoint_InjectedDelegate get_internalAutoFocusPoint_InjectedDelegateField;

		// Token: 0x04000132 RID: 306
		private static readonly WebCamTexture.set_internalAutoFocusPoint_InjectedDelegate set_internalAutoFocusPoint_InjectedDelegateField;

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x060001FC RID: 508
		private delegate void PlayDelegate(IntPtr @this);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x060001FE RID: 510
		private delegate void PauseDelegate(IntPtr @this);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x06000200 RID: 512
		private delegate bool get_isPlayingDelegate(IntPtr @this);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x06000202 RID: 514
		private delegate IntPtr get_deviceNameDelegate(IntPtr @this);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x06000204 RID: 516
		private delegate void set_deviceNameDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x06000206 RID: 518
		private delegate float get_requestedFPSDelegate(IntPtr @this);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x06000208 RID: 520
		private delegate void set_requestedFPSDelegate(IntPtr @this, float value);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x0600020A RID: 522
		private delegate int get_requestedWidthDelegate(IntPtr @this);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x0600020C RID: 524
		private delegate void set_requestedWidthDelegate(IntPtr @this, int value);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x0600020E RID: 526
		private delegate int get_requestedHeightDelegate(IntPtr @this);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x06000210 RID: 528
		private delegate void set_requestedHeightDelegate(IntPtr @this, int value);

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x06000212 RID: 530
		private delegate int get_videoRotationAngleDelegate(IntPtr @this);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x06000214 RID: 532
		private delegate bool get_videoVerticallyMirroredDelegate(IntPtr @this);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x06000216 RID: 534
		private delegate bool get_didUpdateThisFrameDelegate(IntPtr @this);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x06000218 RID: 536
		private delegate IntPtr GetPixelsDelegate(IntPtr @this, int x, int y, int blockWidth, int blockHeight);

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x0600021A RID: 538
		private delegate bool get_isDepthDelegate(IntPtr @this);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x0600021C RID: 540
		private delegate void Internal_CreateWebCamTextureDelegate(IntPtr self, IntPtr scriptingDevice, int requestedWidth, int requestedHeight, int maxFramerate);

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x0600021E RID: 542
		private delegate void GetPixel_InjectedDelegate(IntPtr @this, int x, int y, [Out] IntPtr ret);

		// Token: 0x02000084 RID: 132
		// (Invoke) Token: 0x06000220 RID: 544
		private delegate void get_internalAutoFocusPoint_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x06000222 RID: 546
		private delegate void set_internalAutoFocusPoint_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
