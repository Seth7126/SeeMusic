using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	[StructLayout(2)]
	public struct VideoResolveOptions
	{
		// Token: 0x06000603 RID: 1539 RVA: 0x0001FB08 File Offset: 0x0001DD08
		[CallerCount(0)]
		public unsafe bool IsColourAdjust()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoResolveOptions.NativeMethodInfoPtr_IsColourAdjust_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001FB4C File Offset: 0x0001DD4C
		[CallerCount(0)]
		public unsafe void ResetColourAdjust()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoResolveOptions.NativeMethodInfoPtr_ResetColourAdjust_Internal_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001FB80 File Offset: 0x0001DD80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058760, RefRangeEnd = 1058761, XrefRangeStart = 1058760, XrefRangeEnd = 1058760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoResolveOptions Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoResolveOptions.NativeMethodInfoPtr_Create_Public_Static_VideoResolveOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001FBC4 File Offset: 0x0001DDC4
		// Note: this type is marked as 'beforefieldinit'.
		static VideoResolveOptions()
		{
			Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "VideoResolveOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr);
			VideoResolveOptions.NativeFieldInfoPtr_applyHSBC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "applyHSBC");
			VideoResolveOptions.NativeFieldInfoPtr_hue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "hue");
			VideoResolveOptions.NativeFieldInfoPtr_saturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "saturation");
			VideoResolveOptions.NativeFieldInfoPtr_brightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "brightness");
			VideoResolveOptions.NativeFieldInfoPtr_contrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "contrast");
			VideoResolveOptions.NativeFieldInfoPtr_gamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "gamma");
			VideoResolveOptions.NativeFieldInfoPtr_tint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "tint");
			VideoResolveOptions.NativeFieldInfoPtr_generateMipmaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "generateMipmaps");
			VideoResolveOptions.NativeFieldInfoPtr_aspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, "aspectRatio");
			VideoResolveOptions.NativeMethodInfoPtr_IsColourAdjust_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, 100664076);
			VideoResolveOptions.NativeMethodInfoPtr_ResetColourAdjust_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, 100664077);
			VideoResolveOptions.NativeMethodInfoPtr_Create_Public_Static_VideoResolveOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, 100664078);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001FCE4 File Offset: 0x0001DEE4
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VideoResolveOptions>.NativeClassPtr, ref this));
		}

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeFieldInfoPtr_applyHSBC;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeFieldInfoPtr_hue;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeFieldInfoPtr_saturation;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeFieldInfoPtr_brightness;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeFieldInfoPtr_contrast;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeFieldInfoPtr_gamma;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeFieldInfoPtr_tint;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeFieldInfoPtr_generateMipmaps;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeFieldInfoPtr_aspectRatio;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_IsColourAdjust_Public_Boolean_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_ResetColourAdjust_Internal_Void_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_VideoResolveOptions_0;

		// Token: 0x04000526 RID: 1318
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool applyHSBC;

		// Token: 0x04000527 RID: 1319
		[FieldOffset(4)]
		public float hue;

		// Token: 0x04000528 RID: 1320
		[FieldOffset(8)]
		public float saturation;

		// Token: 0x04000529 RID: 1321
		[FieldOffset(12)]
		public float brightness;

		// Token: 0x0400052A RID: 1322
		[FieldOffset(16)]
		public float contrast;

		// Token: 0x0400052B RID: 1323
		[FieldOffset(20)]
		public float gamma;

		// Token: 0x0400052C RID: 1324
		[FieldOffset(24)]
		public Color tint;

		// Token: 0x0400052D RID: 1325
		[FieldOffset(40)]
		[MarshalAs(4)]
		public bool generateMipmaps;

		// Token: 0x0400052E RID: 1326
		[FieldOffset(44)]
		public VideoResolveOptions.AspectRatio aspectRatio;

		// Token: 0x02000047 RID: 71
		public enum AspectRatio
		{
			// Token: 0x04000530 RID: 1328
			NoScaling,
			// Token: 0x04000531 RID: 1329
			FitVertically,
			// Token: 0x04000532 RID: 1330
			FitHorizontally,
			// Token: 0x04000533 RID: 1331
			FitInside,
			// Token: 0x04000534 RID: 1332
			FitOutside,
			// Token: 0x04000535 RID: 1333
			Stretch
		}
	}
}
