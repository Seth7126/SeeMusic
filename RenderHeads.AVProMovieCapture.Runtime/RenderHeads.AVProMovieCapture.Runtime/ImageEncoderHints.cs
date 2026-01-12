using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000035 RID: 53
	[Serializable]
	public class ImageEncoderHints : Object
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x00013C60 File Offset: 0x00011E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052118, XrefRangeEnd = 1052119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ImageEncoderHints()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageEncoderHints.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00013CAC File Offset: 0x00011EAC
		[CallerCount(0)]
		public unsafe void SetDefaults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageEncoderHints.NativeMethodInfoPtr_SetDefaults_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00013CF0 File Offset: 0x00011EF0
		[CallerCount(0)]
		public unsafe void Validate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageEncoderHints.NativeMethodInfoPtr_Validate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00013D34 File Offset: 0x00011F34
		// Note: this type is marked as 'beforefieldinit'.
		static ImageEncoderHints()
		{
			Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "ImageEncoderHints");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr);
			ImageEncoderHints.NativeFieldInfoPtr_quality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, "quality");
			ImageEncoderHints.NativeFieldInfoPtr_supportTransparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, "supportTransparency");
			ImageEncoderHints.NativeFieldInfoPtr_colourSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, "colourSpace");
			ImageEncoderHints.NativeFieldInfoPtr_sourceWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, "sourceWidth");
			ImageEncoderHints.NativeFieldInfoPtr_sourceHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, "sourceHeight");
			ImageEncoderHints.NativeFieldInfoPtr_transparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, "transparency");
			ImageEncoderHints.NativeFieldInfoPtr_androidVulkanPreTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, "androidVulkanPreTransform");
			ImageEncoderHints.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, 100663738);
			ImageEncoderHints.NativeMethodInfoPtr_SetDefaults_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, 100663739);
			ImageEncoderHints.NativeMethodInfoPtr_Validate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageEncoderHints>.NativeClassPtr, 100663740);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000714F File Offset: 0x0000534F
		public ImageEncoderHints(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00013E2C File Offset: 0x0001202C
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00013E54 File Offset: 0x00012054
		public unsafe float quality
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_quality);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_quality)) = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00013E78 File Offset: 0x00012078
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00013EA0 File Offset: 0x000120A0
		public unsafe bool supportTransparency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_supportTransparency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_supportTransparency)) = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00013EC4 File Offset: 0x000120C4
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00013EEC File Offset: 0x000120EC
		public unsafe ImageEncoderHints.ColourSpace colourSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_colourSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_colourSpace)) = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00013F10 File Offset: 0x00012110
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00013F38 File Offset: 0x00012138
		public unsafe int sourceWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_sourceWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_sourceWidth)) = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00013F5C File Offset: 0x0001215C
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x00013F84 File Offset: 0x00012184
		public unsafe int sourceHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_sourceHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_sourceHeight)) = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00013FA8 File Offset: 0x000121A8
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00013FD0 File Offset: 0x000121D0
		public unsafe Transparency transparency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_transparency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_transparency)) = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00013FF4 File Offset: 0x000121F4
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x0001401C File Offset: 0x0001221C
		public unsafe AndroidVulkanPreTransform androidVulkanPreTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_androidVulkanPreTransform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageEncoderHints.NativeFieldInfoPtr_androidVulkanPreTransform)) = value;
			}
		}

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeFieldInfoPtr_quality;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_supportTransparency;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeFieldInfoPtr_colourSpace;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeFieldInfoPtr_sourceWidth;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_sourceHeight;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_transparency;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_androidVulkanPreTransform;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaults_Public_Void_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Internal_Void_0;

		// Token: 0x02000036 RID: 54
		public enum ColourSpace
		{
			// Token: 0x04000301 RID: 769
			Unknown = -1,
			// Token: 0x04000302 RID: 770
			Gamma,
			// Token: 0x04000303 RID: 771
			Linear
		}
	}
}
