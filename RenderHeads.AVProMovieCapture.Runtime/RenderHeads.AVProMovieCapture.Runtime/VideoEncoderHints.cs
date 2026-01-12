using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class VideoEncoderHints : Object
	{
		// Token: 0x060003BF RID: 959 RVA: 0x000132E0 File Offset: 0x000114E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052117, XrefRangeEnd = 1052118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoEncoderHints()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoEncoderHints.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001332C File Offset: 0x0001152C
		[CallerCount(0)]
		public unsafe void SetDefaults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoEncoderHints.NativeMethodInfoPtr_SetDefaults_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00013370 File Offset: 0x00011570
		[CallerCount(0)]
		public unsafe void Validate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoEncoderHints.NativeMethodInfoPtr_Validate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000133B4 File Offset: 0x000115B4
		// Note: this type is marked as 'beforefieldinit'.
		static VideoEncoderHints()
		{
			Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "VideoEncoderHints");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr);
			VideoEncoderHints.NativeFieldInfoPtr_averageBitrate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "averageBitrate");
			VideoEncoderHints.NativeFieldInfoPtr_maximumBitrate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "maximumBitrate");
			VideoEncoderHints.NativeFieldInfoPtr_quality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "quality");
			VideoEncoderHints.NativeFieldInfoPtr_keyframeInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "keyframeInterval");
			VideoEncoderHints.NativeFieldInfoPtr_allowFastStartStreamingPostProcess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "allowFastStartStreamingPostProcess");
			VideoEncoderHints.NativeFieldInfoPtr_supportTransparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "supportTransparency");
			VideoEncoderHints.NativeFieldInfoPtr_useHardwareEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "useHardwareEncoding");
			VideoEncoderHints.NativeFieldInfoPtr_injectStereoPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "injectStereoPacking");
			VideoEncoderHints.NativeFieldInfoPtr_stereoPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "stereoPacking");
			VideoEncoderHints.NativeFieldInfoPtr_injectSphericalVideoLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "injectSphericalVideoLayout");
			VideoEncoderHints.NativeFieldInfoPtr_sphericalVideoLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "sphericalVideoLayout");
			VideoEncoderHints.NativeFieldInfoPtr_enableFragmentedWriting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "enableFragmentedWriting");
			VideoEncoderHints.NativeFieldInfoPtr_movieFragmentInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "movieFragmentInterval");
			VideoEncoderHints.NativeFieldInfoPtr_colourSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "colourSpace");
			VideoEncoderHints.NativeFieldInfoPtr_sourceWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "sourceWidth");
			VideoEncoderHints.NativeFieldInfoPtr_sourceHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "sourceHeight");
			VideoEncoderHints.NativeFieldInfoPtr_androidNoCaptureRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "androidNoCaptureRotation");
			VideoEncoderHints.NativeFieldInfoPtr_transparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "transparency");
			VideoEncoderHints.NativeFieldInfoPtr_androidVulkanPreTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "androidVulkanPreTransform");
			VideoEncoderHints.NativeFieldInfoPtr_colourRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "colourRange");
			VideoEncoderHints.NativeFieldInfoPtr_realtimeFramePresentationTimestampOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "realtimeFramePresentationTimestampOptions");
			VideoEncoderHints.NativeFieldInfoPtr_orientationMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, "orientationMetadata");
			VideoEncoderHints.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, 100663735);
			VideoEncoderHints.NativeMethodInfoPtr_SetDefaults_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, 100663736);
			VideoEncoderHints.NativeMethodInfoPtr_Validate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoEncoderHints>.NativeClassPtr, 100663737);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000714F File Offset: 0x0000534F
		public VideoEncoderHints(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x000135D8 File Offset: 0x000117D8
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00013600 File Offset: 0x00011800
		public unsafe uint averageBitrate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_averageBitrate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_averageBitrate)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00013624 File Offset: 0x00011824
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0001364C File Offset: 0x0001184C
		public unsafe uint maximumBitrate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_maximumBitrate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_maximumBitrate)) = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00013670 File Offset: 0x00011870
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00013698 File Offset: 0x00011898
		public unsafe float quality
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_quality);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_quality)) = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003CA RID: 970 RVA: 0x000136BC File Offset: 0x000118BC
		// (set) Token: 0x060003CB RID: 971 RVA: 0x000136E4 File Offset: 0x000118E4
		public unsafe uint keyframeInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_keyframeInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_keyframeInterval)) = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00013708 File Offset: 0x00011908
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00013730 File Offset: 0x00011930
		public unsafe bool allowFastStartStreamingPostProcess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_allowFastStartStreamingPostProcess);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_allowFastStartStreamingPostProcess)) = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00013754 File Offset: 0x00011954
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0001377C File Offset: 0x0001197C
		public unsafe bool supportTransparency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_supportTransparency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_supportTransparency)) = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x000137A0 File Offset: 0x000119A0
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x000137C8 File Offset: 0x000119C8
		public unsafe bool useHardwareEncoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_useHardwareEncoding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_useHardwareEncoding)) = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x000137EC File Offset: 0x000119EC
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00013814 File Offset: 0x00011A14
		public unsafe NoneAutoCustom injectStereoPacking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_injectStereoPacking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_injectStereoPacking)) = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00013838 File Offset: 0x00011A38
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00013860 File Offset: 0x00011A60
		public unsafe StereoPacking stereoPacking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_stereoPacking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_stereoPacking)) = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00013884 File Offset: 0x00011A84
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x000138AC File Offset: 0x00011AAC
		public unsafe NoneAutoCustom injectSphericalVideoLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_injectSphericalVideoLayout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_injectSphericalVideoLayout)) = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000138D0 File Offset: 0x00011AD0
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x000138F8 File Offset: 0x00011AF8
		public unsafe SphericalVideoLayout sphericalVideoLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_sphericalVideoLayout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_sphericalVideoLayout)) = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0001391C File Offset: 0x00011B1C
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00013944 File Offset: 0x00011B44
		public unsafe bool enableFragmentedWriting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_enableFragmentedWriting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_enableFragmentedWriting)) = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00013968 File Offset: 0x00011B68
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00013990 File Offset: 0x00011B90
		public unsafe double movieFragmentInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_movieFragmentInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_movieFragmentInterval)) = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003DE RID: 990 RVA: 0x000139B4 File Offset: 0x00011BB4
		// (set) Token: 0x060003DF RID: 991 RVA: 0x000139DC File Offset: 0x00011BDC
		public unsafe VideoEncoderHints.ColourSpace colourSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_colourSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_colourSpace)) = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00013A00 File Offset: 0x00011C00
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00013A28 File Offset: 0x00011C28
		public unsafe int sourceWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_sourceWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_sourceWidth)) = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00013A4C File Offset: 0x00011C4C
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00013A74 File Offset: 0x00011C74
		public unsafe int sourceHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_sourceHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_sourceHeight)) = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00013A98 File Offset: 0x00011C98
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x00013AC0 File Offset: 0x00011CC0
		public unsafe bool androidNoCaptureRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_androidNoCaptureRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_androidNoCaptureRotation)) = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00013AE4 File Offset: 0x00011CE4
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00013B0C File Offset: 0x00011D0C
		public unsafe Transparency transparency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_transparency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_transparency)) = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00013B30 File Offset: 0x00011D30
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00013B58 File Offset: 0x00011D58
		public unsafe AndroidVulkanPreTransform androidVulkanPreTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_androidVulkanPreTransform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_androidVulkanPreTransform)) = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00013B7C File Offset: 0x00011D7C
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00013BA4 File Offset: 0x00011DA4
		public unsafe ColourRange colourRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_colourRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_colourRange)) = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00013BC8 File Offset: 0x00011DC8
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00013BF0 File Offset: 0x00011DF0
		public unsafe RealtimeFramePresentationTimestampOptions realtimeFramePresentationTimestampOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_realtimeFramePresentationTimestampOptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_realtimeFramePresentationTimestampOptions)) = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00013C14 File Offset: 0x00011E14
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00013C3C File Offset: 0x00011E3C
		public unsafe OrientationMetadata orientationMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_orientationMetadata);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoEncoderHints.NativeFieldInfoPtr_orientationMetadata)) = value;
			}
		}

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeFieldInfoPtr_averageBitrate;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeFieldInfoPtr_maximumBitrate;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeFieldInfoPtr_quality;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeFieldInfoPtr_keyframeInterval;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeFieldInfoPtr_allowFastStartStreamingPostProcess;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr_supportTransparency;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr_useHardwareEncoding;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeFieldInfoPtr_injectStereoPacking;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr_stereoPacking;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeFieldInfoPtr_injectSphericalVideoLayout;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeFieldInfoPtr_sphericalVideoLayout;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeFieldInfoPtr_enableFragmentedWriting;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr_movieFragmentInterval;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr_colourSpace;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr_sourceWidth;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr_sourceHeight;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeFieldInfoPtr_androidNoCaptureRotation;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr_transparency;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeFieldInfoPtr_androidVulkanPreTransform;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeFieldInfoPtr_colourRange;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeFieldInfoPtr_realtimeFramePresentationTimestampOptions;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeFieldInfoPtr_orientationMetadata;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaults_Public_Void_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Internal_Void_0;

		// Token: 0x02000034 RID: 52
		public enum ColourSpace
		{
			// Token: 0x040002F3 RID: 755
			Unknown = -1,
			// Token: 0x040002F4 RID: 756
			Gamma,
			// Token: 0x040002F5 RID: 757
			Linear
		}
	}
}
