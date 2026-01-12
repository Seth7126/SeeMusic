using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.U2D
{
	// Token: 0x02000681 RID: 1665
	public static class PixelPerfectRendering : Object
	{
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060022BC RID: 8892 RVA: 0x0006FE8F File Offset: 0x0006E08F
		// (set) Token: 0x060022B9 RID: 8889 RVA: 0x0006FDF4 File Offset: 0x0006DFF4
		public unsafe static float pixelSnapSpacing
		{
			get
			{
				return PixelPerfectRendering.get_pixelSnapSpacingDelegateField();
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 836491, RefRangeEnd = 836493, XrefRangeStart = 836489, XrefRangeEnd = 836491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectRendering.NativeMethodInfoPtr_set_pixelSnapSpacing_Public_Static_set_Void_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x0006FE3C File Offset: 0x0006E03C
		// Note: this type is marked as 'beforefieldinit'.
		static PixelPerfectRendering()
		{
			Il2CppClassPointerStore<PixelPerfectRendering>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.U2D", "PixelPerfectRendering");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelPerfectRendering>.NativeClassPtr);
			PixelPerfectRendering.NativeMethodInfoPtr_set_pixelSnapSpacing_Public_Static_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectRendering>.NativeClassPtr, 100665933);
			PixelPerfectRendering.get_pixelSnapSpacingDelegateField = IL2CPP.ResolveICall<PixelPerfectRendering.get_pixelSnapSpacingDelegate>("UnityEngine.U2D.PixelPerfectRendering::get_pixelSnapSpacing");
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PixelPerfectRendering(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001596 RID: 5526
		private static readonly IntPtr NativeMethodInfoPtr_set_pixelSnapSpacing_Public_Static_set_Void_Single_0;

		// Token: 0x04001597 RID: 5527
		private static readonly PixelPerfectRendering.get_pixelSnapSpacingDelegate get_pixelSnapSpacingDelegateField;

		// Token: 0x02000682 RID: 1666
		// (Invoke) Token: 0x060022BE RID: 8894
		private delegate float get_pixelSnapSpacingDelegate();
	}
}
