using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000019 RID: 25
	public class CaptureFromWebCamTexture : CaptureFromTexture
	{
		// Token: 0x06000221 RID: 545 RVA: 0x0000BA88 File Offset: 0x00009C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049815, XrefRangeEnd = 1049822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromWebCamTexture.NativeMethodInfoPtr_Start_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000BAD8 File Offset: 0x00009CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureFromWebCamTexture()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromWebCamTexture>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromWebCamTexture.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000BB24 File Offset: 0x00009D24
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureFromWebCamTexture()
		{
			Il2CppClassPointerStore<CaptureFromWebCamTexture>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureFromWebCamTexture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromWebCamTexture>.NativeClassPtr);
			CaptureFromWebCamTexture.NativeMethodInfoPtr_Start_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromWebCamTexture>.NativeClassPtr, 100663531);
			CaptureFromWebCamTexture.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromWebCamTexture>.NativeClassPtr, 100663532);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000BB7C File Offset: 0x00009D7C
		public CaptureFromWebCamTexture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Void_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
