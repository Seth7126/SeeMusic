using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace UnityEngine.Apple
{
	// Token: 0x02000CCA RID: 3274
	public class FrameCapture
	{
		// Token: 0x06003D9F RID: 15775 RVA: 0x000B62F7 File Offset: 0x000B44F7
		public static bool IsDestinationSupportedImpl(FrameCaptureDestination dest)
		{
			return FrameCapture.IsDestinationSupportedImplDelegateField(dest);
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x000B6345 File Offset: 0x000B4545
		public static void BeginCaptureImpl(FrameCaptureDestination dest, string path)
		{
			FrameCapture.BeginCaptureImplDelegateField(dest, IL2CPP.ManagedStringToIl2Cpp(path));
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x000B635E File Offset: 0x000B455E
		public static void EndCaptureImpl()
		{
			FrameCapture.EndCaptureImplDelegateField();
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x000B636A File Offset: 0x000B456A
		public static void CaptureNextFrameImpl(FrameCaptureDestination dest, string path)
		{
			FrameCapture.CaptureNextFrameImplDelegateField(dest, IL2CPP.ManagedStringToIl2Cpp(path));
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x000B6384 File Offset: 0x000B4584
		public static bool IsDestinationSupported(FrameCaptureDestination dest)
		{
			bool flag = dest != FrameCaptureDestination.DevTools && dest != FrameCaptureDestination.GPUTraceDocument;
			if (flag)
			{
				throw new ArgumentException("dest", "Argument dest has bad value (not one of FrameCaptureDestination enum values)");
			}
			return FrameCapture.IsDestinationSupportedImpl(dest);
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x000B63C0 File Offset: 0x000B45C0
		public static void BeginCaptureToXcode()
		{
			bool flag = !FrameCapture.IsDestinationSupported(FrameCaptureDestination.DevTools);
			if (flag)
			{
				throw new InvalidOperationException("Frame Capture with DevTools is not supported.");
			}
			FrameCapture.BeginCaptureImpl(FrameCaptureDestination.DevTools, null);
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x000B63F0 File Offset: 0x000B45F0
		public static void BeginCaptureToFile(string path)
		{
			bool flag = !FrameCapture.IsDestinationSupported(FrameCaptureDestination.GPUTraceDocument);
			if (flag)
			{
				throw new InvalidOperationException("Frame Capture to file is not supported.");
			}
			bool flag2 = string.IsNullOrEmpty(path);
			if (flag2)
			{
				throw new ArgumentException("path", "Path must be supplied when capture destination is GPUTraceDocument.");
			}
			bool flag3 = Path.GetExtension(path) != ".gputrace";
			if (flag3)
			{
				throw new ArgumentException("path", "Destination file should have .gputrace extension.");
			}
			FrameCapture.BeginCaptureImpl(FrameCaptureDestination.GPUTraceDocument, new Uri(path).AbsoluteUri);
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x000B6466 File Offset: 0x000B4666
		public static void EndCapture()
		{
			FrameCapture.EndCaptureImpl();
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x000B6470 File Offset: 0x000B4670
		public static void CaptureNextFrameToXcode()
		{
			bool flag = !FrameCapture.IsDestinationSupported(FrameCaptureDestination.DevTools);
			if (flag)
			{
				throw new InvalidOperationException("Frame Capture with DevTools is not supported.");
			}
			FrameCapture.CaptureNextFrameImpl(FrameCaptureDestination.DevTools, null);
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x000B64A0 File Offset: 0x000B46A0
		public static void CaptureNextFrameToFile(string path)
		{
			bool flag = !FrameCapture.IsDestinationSupported(FrameCaptureDestination.GPUTraceDocument);
			if (flag)
			{
				throw new InvalidOperationException("Frame Capture to file is not supported.");
			}
			bool flag2 = string.IsNullOrEmpty(path);
			if (flag2)
			{
				throw new ArgumentException("path", "Path must be supplied when capture destination is GPUTraceDocument.");
			}
			bool flag3 = Path.GetExtension(path) != ".gputrace";
			if (flag3)
			{
				throw new ArgumentException("path", "Destination file should have .gputrace extension.");
			}
			FrameCapture.CaptureNextFrameImpl(FrameCaptureDestination.GPUTraceDocument, new Uri(path).AbsoluteUri);
		}

		// Token: 0x040027D1 RID: 10193
		private static readonly FrameCapture.IsDestinationSupportedImplDelegate IsDestinationSupportedImplDelegateField = IL2CPP.ResolveICall<FrameCapture.IsDestinationSupportedImplDelegate>("UnityEngine.Apple.FrameCapture::IsDestinationSupportedImpl");

		// Token: 0x040027D2 RID: 10194
		private static readonly FrameCapture.BeginCaptureImplDelegate BeginCaptureImplDelegateField = IL2CPP.ResolveICall<FrameCapture.BeginCaptureImplDelegate>("UnityEngine.Apple.FrameCapture::BeginCaptureImpl");

		// Token: 0x040027D3 RID: 10195
		private static readonly FrameCapture.EndCaptureImplDelegate EndCaptureImplDelegateField = IL2CPP.ResolveICall<FrameCapture.EndCaptureImplDelegate>("UnityEngine.Apple.FrameCapture::EndCaptureImpl");

		// Token: 0x040027D4 RID: 10196
		private static readonly FrameCapture.CaptureNextFrameImplDelegate CaptureNextFrameImplDelegateField = IL2CPP.ResolveICall<FrameCapture.CaptureNextFrameImplDelegate>("UnityEngine.Apple.FrameCapture::CaptureNextFrameImpl");

		// Token: 0x02000CCB RID: 3275
		// (Invoke) Token: 0x06003DAB RID: 15787
		private delegate bool IsDestinationSupportedImplDelegate(FrameCaptureDestination dest);

		// Token: 0x02000CCC RID: 3276
		// (Invoke) Token: 0x06003DAD RID: 15789
		private delegate void BeginCaptureImplDelegate(FrameCaptureDestination dest, IntPtr path);

		// Token: 0x02000CCD RID: 3277
		// (Invoke) Token: 0x06003DAF RID: 15791
		private delegate void EndCaptureImplDelegate();

		// Token: 0x02000CCE RID: 3278
		// (Invoke) Token: 0x06003DB1 RID: 15793
		private delegate void CaptureNextFrameImplDelegate(FrameCaptureDestination dest, IntPtr path);
	}
}
