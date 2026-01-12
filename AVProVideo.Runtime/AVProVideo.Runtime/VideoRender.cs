using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200008C RID: 140
	public class VideoRender : global::Il2CppSystem.Object
	{
		// Token: 0x06000980 RID: 2432 RVA: 0x00031B9C File Offset: 0x0002FD9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1061156, RefRangeEnd = 1061158, XrefRangeStart = 1061147, XrefRangeEnd = 1061156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material CreateResolveMaterial(bool usingAndroidOES)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref usingAndroidOES;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_CreateResolveMaterial_Public_Static_Material_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00031BF8 File Offset: 0x0002FDF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061158, XrefRangeEnd = 1061165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material CreateIMGUIMaterial()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_CreateIMGUIMaterial_Public_Static_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00031C40 File Offset: 0x0002FE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061165, XrefRangeEnd = 1061176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupLayoutMaterial(Material material, VideoMapping mapping)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mapping;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupLayoutMaterial_Public_Static_Void_Material_VideoMapping_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00031CA0 File Offset: 0x0002FEA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061176, XrefRangeEnd = 1061185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupStereoEyeModeMaterial(Material material, StereoEye mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupStereoEyeModeMaterial_Public_Static_Void_Material_StereoEye_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00031D00 File Offset: 0x0002FF00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061200, RefRangeEnd = 1061201, XrefRangeStart = 1061185, XrefRangeEnd = 1061200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupStereoMaterial(Material material, StereoPacking packing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupStereoMaterial_Public_Static_Void_Material_StereoPacking_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00031D60 File Offset: 0x0002FF60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061201, XrefRangeEnd = 1061205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupGlobalDebugStereoTinting(bool enabled)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupGlobalDebugStereoTinting_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00031DA8 File Offset: 0x0002FFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061205, XrefRangeEnd = 1061214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupAlphaPackedMaterial(Material material, AlphaPacking packing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupAlphaPackedMaterial_Public_Static_Void_Material_AlphaPacking_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00031E08 File Offset: 0x00030008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061214, XrefRangeEnd = 1061221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupGammaMaterial(Material material, bool playerSupportsLinear)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerSupportsLinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupGammaMaterial_Public_Static_Void_Material_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00031E68 File Offset: 0x00030068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061221, XrefRangeEnd = 1061232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupTextureMatrix(Material material, Il2CppStructArray<float> transform)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupTextureMatrix_Public_Static_Void_Material_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00031ECC File Offset: 0x000300CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061232, XrefRangeEnd = 1061239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupTextureMatrix(Material material, Matrix4x4 transform)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupTextureMatrix_Public_Static_Void_Material_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00031F2C File Offset: 0x0003012C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061239, XrefRangeEnd = 1061332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupVerticalFlipMaterial(Material material, bool flip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupVerticalFlipMaterial_Public_Static_Void_Material_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00031F8C File Offset: 0x0003018C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061337, RefRangeEnd = 1061338, XrefRangeStart = 1061332, XrefRangeEnd = 1061337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture GetTexture(MediaPlayer mediaPlayer, int textureIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaPlayer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_GetTexture_Public_Static_Texture_MediaPlayer_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00032000 File Offset: 0x00030200
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1061353, RefRangeEnd = 1061357, XrefRangeStart = 1061338, XrefRangeEnd = 1061353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupMaterialForMedia(Material material, MediaPlayer mediaPlayer, int texturePropId = -1, Texture fallbackTexture = null, bool forceFallbackTexture = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mediaPlayer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texturePropId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallbackTexture);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceFallbackTexture;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupMaterialForMedia_Public_Static_Void_Material_MediaPlayer_Int32_Texture_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000320A0 File Offset: 0x000302A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061441, RefRangeEnd = 1061442, XrefRangeStart = 1061357, XrefRangeEnd = 1061441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupMaterial(Material material, bool flipVertically, bool playerSupportsLinear, Matrix4x4 ycbcrTransform, Texture ycbcrTexture, Matrix4x4 textureTransform, VideoMapping mapping = VideoMapping.Normal, StereoPacking stereoPacking = StereoPacking.None, AlphaPacking alphaPacking = AlphaPacking.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flipVertically;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerSupportsLinear;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ycbcrTransform;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ycbcrTexture);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureTransform;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mapping;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoPacking;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alphaPacking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupMaterial_Internal_Static_Void_Material_Boolean_Boolean_Matrix4x4_Texture_Matrix4x4_VideoMapping_StereoPacking_AlphaPacking_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00032188 File Offset: 0x00030388
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061468, RefRangeEnd = 1061469, XrefRangeStart = 1061442, XrefRangeEnd = 1061468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupResolveMaterial(Material material, VideoResolveOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_SetupResolveMaterial_Public_Static_Void_Material_VideoResolveOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x000321E8 File Offset: 0x000303E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061526, RefRangeEnd = 1061527, XrefRangeStart = 1061469, XrefRangeEnd = 1061526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderTexture ResolveVideoToRenderTexture(Material resolveMaterial, RenderTexture targetTexture, ITextureProducer texture, VideoRender.ResolveFlags flags, ScaleMode scaleMode = ScaleMode.StretchToFill)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(resolveMaterial);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetTexture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_ResolveVideoToRenderTexture_Public_Static_RenderTexture_Material_RenderTexture_ITextureProducer_ResolveFlags_ScaleMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0003229C File Offset: 0x0003049C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061533, RefRangeEnd = 1061534, XrefRangeStart = 1061527, XrefRangeEnd = 1061533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetResolveTextureSize(AlphaPacking alphaPacking, StereoPacking stereoPacking, StereoEye eyeMode, float pixelAspectRatio, Matrix4x4 textureXfrm, ref int width, ref int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alphaPacking;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoPacking;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eyeMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelAspectRatio;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureXfrm;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_GetResolveTextureSize_Public_Static_Void_AlphaPacking_StereoPacking_StereoEye_Single_Matrix4x4_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00032358 File Offset: 0x00030558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061534, XrefRangeEnd = 1061543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RequiresResolve(ITextureProducer texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_RequiresResolve_Public_Static_Boolean_ITextureProducer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000323B0 File Offset: 0x000305B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061596, RefRangeEnd = 1061597, XrefRangeStart = 1061543, XrefRangeEnd = 1061596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect destRect, Texture texture, ScaleMode scaleMode, AlphaPacking alphaPacking, float pixelAspectRatio, Material material)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref destRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alphaPacking;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelAspectRatio;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_ScaleMode_AlphaPacking_Single_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00032460 File Offset: 0x00030660
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoRender()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRender>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRender.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000324AC File Offset: 0x000306AC
		// Note: this type is marked as 'beforefieldinit'.
		static VideoRender()
		{
			Il2CppClassPointerStore<VideoRender>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "VideoRender");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRender>.NativeClassPtr);
			VideoRender.NativeFieldInfoPtr_Shader_IMGUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Shader_IMGUI");
			VideoRender.NativeFieldInfoPtr_Shader_Resolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Shader_Resolve");
			VideoRender.NativeFieldInfoPtr_Shader_ResolveOES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Shader_ResolveOES");
			VideoRender.NativeFieldInfoPtr_Shader_Preview = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Shader_Preview");
			VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackTopBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_AlphaPackTopBottom");
			VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackLeftRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_AlphaPackLeftRight");
			VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_AlphaPackNone");
			VideoRender.NativeFieldInfoPtr_Keyword_StereoTopBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_StereoTopBottom");
			VideoRender.NativeFieldInfoPtr_Keyword_StereoLeftRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_StereoLeftRight");
			VideoRender.NativeFieldInfoPtr_Keyword_StereoCustomUV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_StereoCustomUV");
			VideoRender.NativeFieldInfoPtr_Keyword_StereoTwoTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_StereoTwoTextures");
			VideoRender.NativeFieldInfoPtr_Keyword_StereoNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_StereoNone");
			VideoRender.NativeFieldInfoPtr_Keyword_StereoDebug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_StereoDebug");
			VideoRender.NativeFieldInfoPtr_Keyword_LayoutEquirect180 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_LayoutEquirect180");
			VideoRender.NativeFieldInfoPtr_Keyword_LayoutNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_LayoutNone");
			VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_ForceEyeNone");
			VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_ForceEyeLeft");
			VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_ForceEyeRight");
			VideoRender.NativeFieldInfoPtr_Keyword_ApplyGamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_ApplyGamma");
			VideoRender.NativeFieldInfoPtr_PropChromaTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropChromaTex");
			VideoRender.NativeFieldInfoPtr_PropVertScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropVertScale");
			VideoRender.NativeFieldInfoPtr_PropApplyGamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropApplyGamma");
			VideoRender.NativeFieldInfoPtr_PropStereo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropStereo");
			VideoRender.NativeFieldInfoPtr_PropAlphaPack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropAlphaPack");
			VideoRender.NativeFieldInfoPtr_PropLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropLayout");
			VideoRender.NativeFieldInfoPtr_PropViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropViewMatrix");
			VideoRender.NativeFieldInfoPtr_PropTextureMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropTextureMatrix");
			VideoRender.NativeFieldInfoPtr_Keyword_UseHSBC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "Keyword_UseHSBC");
			VideoRender.NativeFieldInfoPtr_PropHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropHue");
			VideoRender.NativeFieldInfoPtr_PropSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropSaturation");
			VideoRender.NativeFieldInfoPtr_PropContrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropContrast");
			VideoRender.NativeFieldInfoPtr_PropBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropBrightness");
			VideoRender.NativeFieldInfoPtr_PropInvGamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, "PropInvGamma");
			VideoRender.NativeMethodInfoPtr_CreateResolveMaterial_Public_Static_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664576);
			VideoRender.NativeMethodInfoPtr_CreateIMGUIMaterial_Public_Static_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664577);
			VideoRender.NativeMethodInfoPtr_SetupLayoutMaterial_Public_Static_Void_Material_VideoMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664578);
			VideoRender.NativeMethodInfoPtr_SetupStereoEyeModeMaterial_Public_Static_Void_Material_StereoEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664579);
			VideoRender.NativeMethodInfoPtr_SetupStereoMaterial_Public_Static_Void_Material_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664580);
			VideoRender.NativeMethodInfoPtr_SetupGlobalDebugStereoTinting_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664581);
			VideoRender.NativeMethodInfoPtr_SetupAlphaPackedMaterial_Public_Static_Void_Material_AlphaPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664582);
			VideoRender.NativeMethodInfoPtr_SetupGammaMaterial_Public_Static_Void_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664583);
			VideoRender.NativeMethodInfoPtr_SetupTextureMatrix_Public_Static_Void_Material_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664584);
			VideoRender.NativeMethodInfoPtr_SetupTextureMatrix_Public_Static_Void_Material_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664585);
			VideoRender.NativeMethodInfoPtr_SetupVerticalFlipMaterial_Public_Static_Void_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664586);
			VideoRender.NativeMethodInfoPtr_GetTexture_Public_Static_Texture_MediaPlayer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664587);
			VideoRender.NativeMethodInfoPtr_SetupMaterialForMedia_Public_Static_Void_Material_MediaPlayer_Int32_Texture_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664588);
			VideoRender.NativeMethodInfoPtr_SetupMaterial_Internal_Static_Void_Material_Boolean_Boolean_Matrix4x4_Texture_Matrix4x4_VideoMapping_StereoPacking_AlphaPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664589);
			VideoRender.NativeMethodInfoPtr_SetupResolveMaterial_Public_Static_Void_Material_VideoResolveOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664590);
			VideoRender.NativeMethodInfoPtr_ResolveVideoToRenderTexture_Public_Static_RenderTexture_Material_RenderTexture_ITextureProducer_ResolveFlags_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664591);
			VideoRender.NativeMethodInfoPtr_GetResolveTextureSize_Public_Static_Void_AlphaPacking_StereoPacking_StereoEye_Single_Matrix4x4_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664592);
			VideoRender.NativeMethodInfoPtr_RequiresResolve_Public_Static_Boolean_ITextureProducer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664593);
			VideoRender.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_ScaleMode_AlphaPacking_Single_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664594);
			VideoRender.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRender>.NativeClassPtr, 100664595);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public VideoRender(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x00032900 File Offset: 0x00030B00
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x00032920 File Offset: 0x00030B20
		public unsafe static string Shader_IMGUI
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Shader_IMGUI, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Shader_IMGUI, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x00032938 File Offset: 0x00030B38
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x00032958 File Offset: 0x00030B58
		public unsafe static string Shader_Resolve
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Shader_Resolve, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Shader_Resolve, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x00032970 File Offset: 0x00030B70
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x00032990 File Offset: 0x00030B90
		public unsafe static string Shader_ResolveOES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Shader_ResolveOES, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Shader_ResolveOES, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x000329A8 File Offset: 0x00030BA8
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x000329C8 File Offset: 0x00030BC8
		public unsafe static string Shader_Preview
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Shader_Preview, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Shader_Preview, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x000329E0 File Offset: 0x00030BE0
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x00032A00 File Offset: 0x00030C00
		public unsafe static string Keyword_AlphaPackTopBottom
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackTopBottom, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackTopBottom, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00032A18 File Offset: 0x00030C18
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x00032A38 File Offset: 0x00030C38
		public unsafe static string Keyword_AlphaPackLeftRight
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackLeftRight, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackLeftRight, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00032A50 File Offset: 0x00030C50
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00032A70 File Offset: 0x00030C70
		public unsafe static string Keyword_AlphaPackNone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackNone, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_AlphaPackNone, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00032A88 File Offset: 0x00030C88
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00032AA8 File Offset: 0x00030CA8
		public unsafe static string Keyword_StereoTopBottom
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoTopBottom, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoTopBottom, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00032AC0 File Offset: 0x00030CC0
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x00032AE0 File Offset: 0x00030CE0
		public unsafe static string Keyword_StereoLeftRight
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoLeftRight, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoLeftRight, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00032AF8 File Offset: 0x00030CF8
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x00032B18 File Offset: 0x00030D18
		public unsafe static string Keyword_StereoCustomUV
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoCustomUV, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoCustomUV, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00032B30 File Offset: 0x00030D30
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x00032B50 File Offset: 0x00030D50
		public unsafe static string Keyword_StereoTwoTextures
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoTwoTextures, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoTwoTextures, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00032B68 File Offset: 0x00030D68
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x00032B88 File Offset: 0x00030D88
		public unsafe static string Keyword_StereoNone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoNone, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoNone, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00032BA0 File Offset: 0x00030DA0
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x00032BC0 File Offset: 0x00030DC0
		public unsafe static string Keyword_StereoDebug
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoDebug, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_StereoDebug, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00032BD8 File Offset: 0x00030DD8
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x00032BF8 File Offset: 0x00030DF8
		public unsafe static string Keyword_LayoutEquirect180
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_LayoutEquirect180, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_LayoutEquirect180, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00032C10 File Offset: 0x00030E10
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x00032C30 File Offset: 0x00030E30
		public unsafe static string Keyword_LayoutNone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_LayoutNone, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_LayoutNone, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00032C48 File Offset: 0x00030E48
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x00032C68 File Offset: 0x00030E68
		public unsafe static string Keyword_ForceEyeNone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeNone, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeNone, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x00032C80 File Offset: 0x00030E80
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x00032CA0 File Offset: 0x00030EA0
		public unsafe static string Keyword_ForceEyeLeft
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeLeft, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeLeft, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00032CB8 File Offset: 0x00030EB8
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x00032CD8 File Offset: 0x00030ED8
		public unsafe static string Keyword_ForceEyeRight
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeRight, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_ForceEyeRight, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x00032CF0 File Offset: 0x00030EF0
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x00032D10 File Offset: 0x00030F10
		public unsafe static string Keyword_ApplyGamma
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_ApplyGamma, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_ApplyGamma, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x00032D28 File Offset: 0x00030F28
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00032D6B File Offset: 0x00030F6B
		public unsafe static LazyShaderProperty PropChromaTex
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropChromaTex, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropChromaTex, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00032D88 File Offset: 0x00030F88
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x00032DCB File Offset: 0x00030FCB
		public unsafe static LazyShaderProperty PropVertScale
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropVertScale, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropVertScale, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00032DE8 File Offset: 0x00030FE8
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x00032E2B File Offset: 0x0003102B
		public unsafe static LazyShaderProperty PropApplyGamma
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropApplyGamma, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropApplyGamma, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00032E48 File Offset: 0x00031048
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00032E8B File Offset: 0x0003108B
		public unsafe static LazyShaderProperty PropStereo
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropStereo, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropStereo, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00032EA8 File Offset: 0x000310A8
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00032EEB File Offset: 0x000310EB
		public unsafe static LazyShaderProperty PropAlphaPack
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropAlphaPack, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropAlphaPack, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00032F08 File Offset: 0x00031108
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00032F4B File Offset: 0x0003114B
		public unsafe static LazyShaderProperty PropLayout
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropLayout, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropLayout, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00032F68 File Offset: 0x00031168
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00032FAB File Offset: 0x000311AB
		public unsafe static LazyShaderProperty PropViewMatrix
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropViewMatrix, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropViewMatrix, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00032FC8 File Offset: 0x000311C8
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x0003300B File Offset: 0x0003120B
		public unsafe static LazyShaderProperty PropTextureMatrix
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropTextureMatrix, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropTextureMatrix, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00033028 File Offset: 0x00031228
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x00033048 File Offset: 0x00031248
		public unsafe static string Keyword_UseHSBC
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_Keyword_UseHSBC, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_Keyword_UseHSBC, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00033060 File Offset: 0x00031260
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x000330A3 File Offset: 0x000312A3
		public unsafe static LazyShaderProperty PropHue
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropHue, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropHue, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x000330C0 File Offset: 0x000312C0
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00033103 File Offset: 0x00031303
		public unsafe static LazyShaderProperty PropSaturation
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropSaturation, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropSaturation, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00033120 File Offset: 0x00031320
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x00033163 File Offset: 0x00031363
		public unsafe static LazyShaderProperty PropContrast
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropContrast, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropContrast, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00033180 File Offset: 0x00031380
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x000331C3 File Offset: 0x000313C3
		public unsafe static LazyShaderProperty PropBrightness
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropBrightness, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropBrightness, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x000331E0 File Offset: 0x000313E0
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00033223 File Offset: 0x00031423
		public unsafe static LazyShaderProperty PropInvGamma
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(VideoRender.NativeFieldInfoPtr_PropInvGamma, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoRender.NativeFieldInfoPtr_PropInvGamma, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeFieldInfoPtr_Shader_IMGUI;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeFieldInfoPtr_Shader_Resolve;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr_Shader_ResolveOES;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeFieldInfoPtr_Shader_Preview;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_AlphaPackTopBottom;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_AlphaPackLeftRight;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_AlphaPackNone;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_StereoTopBottom;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_StereoLeftRight;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_StereoCustomUV;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_StereoTwoTextures;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_StereoNone;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_StereoDebug;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_LayoutEquirect180;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_LayoutNone;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_ForceEyeNone;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_ForceEyeLeft;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_ForceEyeRight;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_ApplyGamma;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeFieldInfoPtr_PropChromaTex;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeFieldInfoPtr_PropVertScale;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeFieldInfoPtr_PropApplyGamma;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeFieldInfoPtr_PropStereo;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeFieldInfoPtr_PropAlphaPack;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeFieldInfoPtr_PropLayout;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeFieldInfoPtr_PropViewMatrix;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeFieldInfoPtr_PropTextureMatrix;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_UseHSBC;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeFieldInfoPtr_PropHue;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeFieldInfoPtr_PropSaturation;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeFieldInfoPtr_PropContrast;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeFieldInfoPtr_PropBrightness;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeFieldInfoPtr_PropInvGamma;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr_CreateResolveMaterial_Public_Static_Material_Boolean_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_CreateIMGUIMaterial_Public_Static_Material_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_SetupLayoutMaterial_Public_Static_Void_Material_VideoMapping_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_SetupStereoEyeModeMaterial_Public_Static_Void_Material_StereoEye_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_SetupStereoMaterial_Public_Static_Void_Material_StereoPacking_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_SetupGlobalDebugStereoTinting_Public_Static_Void_Boolean_0;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr_SetupAlphaPackedMaterial_Public_Static_Void_Material_AlphaPacking_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeMethodInfoPtr_SetupGammaMaterial_Public_Static_Void_Material_Boolean_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeMethodInfoPtr_SetupTextureMatrix_Public_Static_Void_Material_Il2CppStructArray_1_Single_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeMethodInfoPtr_SetupTextureMatrix_Public_Static_Void_Material_Matrix4x4_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeMethodInfoPtr_SetupVerticalFlipMaterial_Public_Static_Void_Material_Boolean_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Static_Texture_MediaPlayer_Int32_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr_SetupMaterialForMedia_Public_Static_Void_Material_MediaPlayer_Int32_Texture_Boolean_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_SetupMaterial_Internal_Static_Void_Material_Boolean_Boolean_Matrix4x4_Texture_Matrix4x4_VideoMapping_StereoPacking_AlphaPacking_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_SetupResolveMaterial_Public_Static_Void_Material_VideoResolveOptions_0;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr_ResolveVideoToRenderTexture_Public_Static_RenderTexture_Material_RenderTexture_ITextureProducer_ResolveFlags_ScaleMode_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_GetResolveTextureSize_Public_Static_Void_AlphaPacking_StereoPacking_StereoEye_Single_Matrix4x4_byref_Int32_byref_Int32_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_RequiresResolve_Public_Static_Boolean_ITextureProducer_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_ScaleMode_AlphaPacking_Single_Material_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200008D RID: 141
		[Flags]
		public enum ResolveFlags
		{
			// Token: 0x040008C2 RID: 2242
			Mipmaps = 1,
			// Token: 0x040008C3 RID: 2243
			PackedAlpha = 2,
			// Token: 0x040008C4 RID: 2244
			StereoLeft = 4,
			// Token: 0x040008C5 RID: 2245
			StereoRight = 8,
			// Token: 0x040008C6 RID: 2246
			ColorspaceSRGB = 16
		}
	}
}
