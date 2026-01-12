using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public class EncoderHints : Object
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x00014040 File Offset: 0x00012240
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1052131, RefRangeEnd = 1052135, XrefRangeStart = 1052119, XrefRangeEnd = 1052131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncoderHints()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncoderHints>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderHints.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001408C File Offset: 0x0001228C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052135, XrefRangeEnd = 1052146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDefaults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderHints.NativeMethodInfoPtr_SetDefaults_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000140D0 File Offset: 0x000122D0
		// Note: this type is marked as 'beforefieldinit'.
		static EncoderHints()
		{
			Il2CppClassPointerStore<EncoderHints>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "EncoderHints");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncoderHints>.NativeClassPtr);
			EncoderHints.NativeFieldInfoPtr_videoHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderHints>.NativeClassPtr, "videoHints");
			EncoderHints.NativeFieldInfoPtr_imageHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderHints>.NativeClassPtr, "imageHints");
			EncoderHints.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderHints>.NativeClassPtr, 100663741);
			EncoderHints.NativeMethodInfoPtr_SetDefaults_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderHints>.NativeClassPtr, 100663742);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000714F File Offset: 0x0000534F
		public EncoderHints(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00014150 File Offset: 0x00012350
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00014184 File Offset: 0x00012384
		public unsafe VideoEncoderHints videoHints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderHints.NativeFieldInfoPtr_videoHints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoEncoderHints>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderHints.NativeFieldInfoPtr_videoHints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x000141AC File Offset: 0x000123AC
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x000141E0 File Offset: 0x000123E0
		public unsafe ImageEncoderHints imageHints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderHints.NativeFieldInfoPtr_imageHints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ImageEncoderHints>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderHints.NativeFieldInfoPtr_imageHints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeFieldInfoPtr_videoHints;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeFieldInfoPtr_imageHints;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaults_Public_Void_0;
	}
}
