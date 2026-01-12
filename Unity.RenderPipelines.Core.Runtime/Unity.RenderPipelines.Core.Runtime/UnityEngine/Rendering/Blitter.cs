using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200013F RID: 319
	public static class Blitter : Object
	{
		// Token: 0x06000F79 RID: 3961 RVA: 0x0004B6A4 File Offset: 0x000498A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935297, RefRangeEnd = 935298, XrefRangeStart = 935185, XrefRangeEnd = 935297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(Shader blitPS, Shader blitColorAndDepthPS)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(blitPS);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blitColorAndDepthPS);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_Initialize_Public_Static_Void_Shader_Shader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x0004B708 File Offset: 0x00049908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935334, RefRangeEnd = 935335, XrefRangeStart = 935298, XrefRangeEnd = 935334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Cleanup()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_Cleanup_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x0004B73C File Offset: 0x0004993C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935335, XrefRangeEnd = 935339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetBlitMaterial(TextureDimension dimension, bool singleSlice = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dimension;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref singleSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_GetBlitMaterial_Public_Static_Material_TextureDimension_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x0004B7A8 File Offset: 0x000499A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 935347, RefRangeEnd = 935349, XrefRangeStart = 935339, XrefRangeEnd = 935347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTriangle(CommandBuffer cmd, Material material, int shaderPass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_DrawTriangle_Private_Static_Void_CommandBuffer_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x0004B820 File Offset: 0x00049A20
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 935357, RefRangeEnd = 935370, XrefRangeStart = 935349, XrefRangeEnd = 935357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawQuad(CommandBuffer cmd, Material material, int shaderPass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_DrawQuad_Internal_Static_Void_CommandBuffer_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0004B898 File Offset: 0x00049A98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 935396, RefRangeEnd = 935399, XrefRangeStart = 935370, XrefRangeEnd = 935396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBias;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitTexture_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x0004B934 File Offset: 0x00049B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935399, XrefRangeEnd = 935414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitTexture2D(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBias;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitTexture2D_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0004B9D0 File Offset: 0x00049BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935414, XrefRangeEnd = 935442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitColorAndDepth(CommandBuffer cmd, Texture sourceColor, RenderTexture sourceDepth, Vector4 scaleBias, float mipLevel, bool blitDepth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceColor);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceDepth);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBias;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitColorAndDepth_Public_Static_Void_CommandBuffer_Texture_RenderTexture_Vector4_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x0004BA84 File Offset: 0x00049C84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 935457, RefRangeEnd = 935461, XrefRangeStart = 935442, XrefRangeEnd = 935457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBias;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitTexture_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0004BB24 File Offset: 0x00049D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935461, XrefRangeEnd = 935471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0f, bool bilinear = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x0004BBC4 File Offset: 0x00049DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935471, XrefRangeEnd = 935495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitCameraTexture2D(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0f, bool bilinear = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitCameraTexture2D_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x0004BC64 File Offset: 0x00049E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935495, XrefRangeEnd = 935505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x0004BD0C File Offset: 0x00049F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935505, XrefRangeEnd = 935513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Vector4 scaleBias, float mipLevel = 0f, bool bilinear = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBias;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Vector4_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x0004BDC0 File Offset: 0x00049FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935513, XrefRangeEnd = 935524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Rect destViewport, float mipLevel = 0f, bool bilinear = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destViewport;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Rect_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x0004BE74 File Offset: 0x0004A074
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 935552, RefRangeEnd = 935554, XrefRangeStart = 935524, XrefRangeEnd = 935552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitQuad(CommandBuffer cmd, Texture source, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasTex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitQuad_Public_Static_Void_CommandBuffer_Texture_Vector4_Vector4_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x0004BF24 File Offset: 0x0004A124
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935604, RefRangeEnd = 935605, XrefRangeStart = 935554, XrefRangeEnd = 935604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitQuadWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasTex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingInPixels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitQuadWithPadding_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0004BFF8 File Offset: 0x0004A1F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935655, RefRangeEnd = 935656, XrefRangeStart = 935605, XrefRangeEnd = 935655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitQuadWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasTex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingInPixels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitQuadWithPaddingMultiply_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0004C0CC File Offset: 0x0004A2CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935689, RefRangeEnd = 935690, XrefRangeStart = 935656, XrefRangeEnd = 935689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitOctahedralWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasTex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingInPixels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitOctahedralWithPadding_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0004C1A0 File Offset: 0x0004A3A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935723, RefRangeEnd = 935724, XrefRangeStart = 935690, XrefRangeEnd = 935723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitOctahedralWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasTex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bilinear;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingInPixels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitOctahedralWithPaddingMultiply_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0004C274 File Offset: 0x0004A474
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935751, RefRangeEnd = 935752, XrefRangeStart = 935724, XrefRangeEnd = 935751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitCubeToOctahedral2DQuad(CommandBuffer cmd, Texture source, Vector4 scaleBiasRT, int mipLevelTex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitCubeToOctahedral2DQuad_Public_Static_Void_CommandBuffer_Texture_Vector4_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0004C2FC File Offset: 0x0004A4FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935789, RefRangeEnd = 935790, XrefRangeStart = 935752, XrefRangeEnd = 935789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitCubeToOctahedral2DQuadSingleChannel(CommandBuffer cmd, Texture source, Vector4 scaleBiasRT, int mipLevelTex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitCubeToOctahedral2DQuadSingleChannel_Public_Static_Void_CommandBuffer_Texture_Vector4_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0004C384 File Offset: 0x0004A584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935827, RefRangeEnd = 935828, XrefRangeStart = 935790, XrefRangeEnd = 935827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlitQuadSingleChannel(CommandBuffer cmd, Texture source, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasTex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleBiasRT;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevelTex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr_BlitQuadSingleChannel_Public_Static_Void_CommandBuffer_Texture_Vector4_Vector4_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0004C420 File Offset: 0x0004A620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935828, XrefRangeEnd = 935831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<Vector3> _Initialize_g__GetFullScreenTriangleVertexPosition_8_0(float z)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref z;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr__Initialize_g__GetFullScreenTriangleVertexPosition_8_0_Internal_Static_Il2CppStructArray_1_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
			}
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0004C47C File Offset: 0x0004A67C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935831, XrefRangeEnd = 935836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<Vector2> _Initialize_g__GetFullScreenTriangleTexCoord_8_1()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr__Initialize_g__GetFullScreenTriangleTexCoord_8_1_Internal_Static_Il2CppStructArray_1_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr3) : null;
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0004C4C4 File Offset: 0x0004A6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935836, XrefRangeEnd = 935839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<Vector3> _Initialize_g__GetQuadVertexPosition_8_2(float z)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref z;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr__Initialize_g__GetQuadVertexPosition_8_2_Internal_Static_Il2CppStructArray_1_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0004C520 File Offset: 0x0004A720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935839, XrefRangeEnd = 935843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<Vector2> _Initialize_g__GetQuadTexCoord_8_3()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Blitter.NativeMethodInfoPtr__Initialize_g__GetQuadTexCoord_8_3_Internal_Static_Il2CppStructArray_1_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr3) : null;
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0004C568 File Offset: 0x0004A768
		// Note: this type is marked as 'beforefieldinit'.
		static Blitter()
		{
			Il2CppClassPointerStore<Blitter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "Blitter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Blitter>.NativeClassPtr);
			Blitter.NativeFieldInfoPtr_s_Blit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "s_Blit");
			Blitter.NativeFieldInfoPtr_s_BlitTexArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "s_BlitTexArray");
			Blitter.NativeFieldInfoPtr_s_BlitTexArraySingleSlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "s_BlitTexArraySingleSlice");
			Blitter.NativeFieldInfoPtr_s_BlitColorAndDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "s_BlitColorAndDepth");
			Blitter.NativeFieldInfoPtr_s_PropertyBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "s_PropertyBlock");
			Blitter.NativeFieldInfoPtr_s_TriangleMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "s_TriangleMesh");
			Blitter.NativeFieldInfoPtr_s_QuadMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "s_QuadMesh");
			Blitter.NativeMethodInfoPtr_Initialize_Public_Static_Void_Shader_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664943);
			Blitter.NativeMethodInfoPtr_Cleanup_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664944);
			Blitter.NativeMethodInfoPtr_GetBlitMaterial_Public_Static_Material_TextureDimension_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664945);
			Blitter.NativeMethodInfoPtr_DrawTriangle_Private_Static_Void_CommandBuffer_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664946);
			Blitter.NativeMethodInfoPtr_DrawQuad_Internal_Static_Void_CommandBuffer_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664947);
			Blitter.NativeMethodInfoPtr_BlitTexture_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664948);
			Blitter.NativeMethodInfoPtr_BlitTexture2D_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664949);
			Blitter.NativeMethodInfoPtr_BlitColorAndDepth_Public_Static_Void_CommandBuffer_Texture_RenderTexture_Vector4_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664950);
			Blitter.NativeMethodInfoPtr_BlitTexture_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664951);
			Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664952);
			Blitter.NativeMethodInfoPtr_BlitCameraTexture2D_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664953);
			Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664954);
			Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Vector4_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664955);
			Blitter.NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Rect_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664956);
			Blitter.NativeMethodInfoPtr_BlitQuad_Public_Static_Void_CommandBuffer_Texture_Vector4_Vector4_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664957);
			Blitter.NativeMethodInfoPtr_BlitQuadWithPadding_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664958);
			Blitter.NativeMethodInfoPtr_BlitQuadWithPaddingMultiply_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664959);
			Blitter.NativeMethodInfoPtr_BlitOctahedralWithPadding_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664960);
			Blitter.NativeMethodInfoPtr_BlitOctahedralWithPaddingMultiply_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664961);
			Blitter.NativeMethodInfoPtr_BlitCubeToOctahedral2DQuad_Public_Static_Void_CommandBuffer_Texture_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664962);
			Blitter.NativeMethodInfoPtr_BlitCubeToOctahedral2DQuadSingleChannel_Public_Static_Void_CommandBuffer_Texture_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664963);
			Blitter.NativeMethodInfoPtr_BlitQuadSingleChannel_Public_Static_Void_CommandBuffer_Texture_Vector4_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664964);
			Blitter.NativeMethodInfoPtr__Initialize_g__GetFullScreenTriangleVertexPosition_8_0_Internal_Static_Il2CppStructArray_1_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664966);
			Blitter.NativeMethodInfoPtr__Initialize_g__GetFullScreenTriangleTexCoord_8_1_Internal_Static_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664967);
			Blitter.NativeMethodInfoPtr__Initialize_g__GetQuadVertexPosition_8_2_Internal_Static_Il2CppStructArray_1_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664968);
			Blitter.NativeMethodInfoPtr__Initialize_g__GetQuadTexCoord_8_3_Internal_Static_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Blitter>.NativeClassPtr, 100664969);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public Blitter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x0004C82C File Offset: 0x0004AA2C
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x0004C857 File Offset: 0x0004AA57
		public unsafe static Material s_Blit
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Blitter.NativeFieldInfoPtr_s_Blit, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Blitter.NativeFieldInfoPtr_s_Blit, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x0004C86C File Offset: 0x0004AA6C
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x0004C897 File Offset: 0x0004AA97
		public unsafe static Material s_BlitTexArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Blitter.NativeFieldInfoPtr_s_BlitTexArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Blitter.NativeFieldInfoPtr_s_BlitTexArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x0004C8AC File Offset: 0x0004AAAC
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x0004C8D7 File Offset: 0x0004AAD7
		public unsafe static Material s_BlitTexArraySingleSlice
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Blitter.NativeFieldInfoPtr_s_BlitTexArraySingleSlice, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Blitter.NativeFieldInfoPtr_s_BlitTexArraySingleSlice, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0004C8EC File Offset: 0x0004AAEC
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0004C917 File Offset: 0x0004AB17
		public unsafe static Material s_BlitColorAndDepth
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Blitter.NativeFieldInfoPtr_s_BlitColorAndDepth, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Blitter.NativeFieldInfoPtr_s_BlitColorAndDepth, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0004C92C File Offset: 0x0004AB2C
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x0004C957 File Offset: 0x0004AB57
		public unsafe static MaterialPropertyBlock s_PropertyBlock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Blitter.NativeFieldInfoPtr_s_PropertyBlock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Blitter.NativeFieldInfoPtr_s_PropertyBlock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0004C96C File Offset: 0x0004AB6C
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x0004C997 File Offset: 0x0004AB97
		public unsafe static Mesh s_TriangleMesh
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Blitter.NativeFieldInfoPtr_s_TriangleMesh, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Blitter.NativeFieldInfoPtr_s_TriangleMesh, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x0004C9AC File Offset: 0x0004ABAC
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x0004C9D7 File Offset: 0x0004ABD7
		public unsafe static Mesh s_QuadMesh
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Blitter.NativeFieldInfoPtr_s_QuadMesh, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Blitter.NativeFieldInfoPtr_s_QuadMesh, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B82 RID: 2946
		private static readonly IntPtr NativeFieldInfoPtr_s_Blit;

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeFieldInfoPtr_s_BlitTexArray;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeFieldInfoPtr_s_BlitTexArraySingleSlice;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeFieldInfoPtr_s_BlitColorAndDepth;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeFieldInfoPtr_s_PropertyBlock;

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeFieldInfoPtr_s_TriangleMesh;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeFieldInfoPtr_s_QuadMesh;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_Shader_Shader_0;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Static_Void_0;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_GetBlitMaterial_Public_Static_Material_TextureDimension_Boolean_0;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeMethodInfoPtr_DrawTriangle_Private_Static_Void_CommandBuffer_Material_Int32_0;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeMethodInfoPtr_DrawQuad_Internal_Static_Void_CommandBuffer_Material_Int32_0;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_BlitTexture_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Single_Boolean_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_BlitTexture2D_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Single_Boolean_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr_BlitColorAndDepth_Public_Static_Void_CommandBuffer_Texture_RenderTexture_Vector4_Single_Boolean_0;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeMethodInfoPtr_BlitTexture_Public_Static_Void_CommandBuffer_RTHandle_Vector4_Material_Int32_0;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Single_Boolean_0;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeMethodInfoPtr_BlitCameraTexture2D_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Single_Boolean_0;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Material_Int32_0;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Vector4_Single_Boolean_0;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeMethodInfoPtr_BlitCameraTexture_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Rect_Single_Boolean_0;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeMethodInfoPtr_BlitQuad_Public_Static_Void_CommandBuffer_Texture_Vector4_Vector4_Int32_Boolean_0;

		// Token: 0x04000B98 RID: 2968
		private static readonly IntPtr NativeMethodInfoPtr_BlitQuadWithPadding_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0;

		// Token: 0x04000B99 RID: 2969
		private static readonly IntPtr NativeMethodInfoPtr_BlitQuadWithPaddingMultiply_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0;

		// Token: 0x04000B9A RID: 2970
		private static readonly IntPtr NativeMethodInfoPtr_BlitOctahedralWithPadding_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0;

		// Token: 0x04000B9B RID: 2971
		private static readonly IntPtr NativeMethodInfoPtr_BlitOctahedralWithPaddingMultiply_Public_Static_Void_CommandBuffer_Texture_Vector2_Vector4_Vector4_Int32_Boolean_Int32_0;

		// Token: 0x04000B9C RID: 2972
		private static readonly IntPtr NativeMethodInfoPtr_BlitCubeToOctahedral2DQuad_Public_Static_Void_CommandBuffer_Texture_Vector4_Int32_0;

		// Token: 0x04000B9D RID: 2973
		private static readonly IntPtr NativeMethodInfoPtr_BlitCubeToOctahedral2DQuadSingleChannel_Public_Static_Void_CommandBuffer_Texture_Vector4_Int32_0;

		// Token: 0x04000B9E RID: 2974
		private static readonly IntPtr NativeMethodInfoPtr_BlitQuadSingleChannel_Public_Static_Void_CommandBuffer_Texture_Vector4_Vector4_Int32_0;

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeMethodInfoPtr__Initialize_g__GetFullScreenTriangleVertexPosition_8_0_Internal_Static_Il2CppStructArray_1_Vector3_Single_0;

		// Token: 0x04000BA0 RID: 2976
		private static readonly IntPtr NativeMethodInfoPtr__Initialize_g__GetFullScreenTriangleTexCoord_8_1_Internal_Static_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeMethodInfoPtr__Initialize_g__GetQuadVertexPosition_8_2_Internal_Static_Il2CppStructArray_1_Vector3_Single_0;

		// Token: 0x04000BA2 RID: 2978
		private static readonly IntPtr NativeMethodInfoPtr__Initialize_g__GetQuadTexCoord_8_3_Internal_Static_Il2CppStructArray_1_Vector2_0;

		// Token: 0x02000140 RID: 320
		public static class BlitShaderIDs : Object
		{
			// Token: 0x06000FA3 RID: 4003 RVA: 0x0004C9EC File Offset: 0x0004ABEC
			// Note: this type is marked as 'beforefieldinit'.
			static BlitShaderIDs()
			{
				Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Blitter>.NativeClassPtr, "BlitShaderIDs");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr);
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_BlitTexture");
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitCubeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_BlitCubeTexture");
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitScaleBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_BlitScaleBias");
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitScaleBiasRt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_BlitScaleBiasRt");
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitMipLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_BlitMipLevel");
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitTextureSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_BlitTextureSize");
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitPaddingSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_BlitPaddingSize");
				Blitter.BlitShaderIDs.NativeFieldInfoPtr__InputDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Blitter.BlitShaderIDs>.NativeClassPtr, "_InputDepth");
			}

			// Token: 0x06000FA4 RID: 4004 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public BlitShaderIDs(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700046E RID: 1134
			// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0004CAB8 File Offset: 0x0004ACB8
			// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x0004CAD6 File Offset: 0x0004ACD6
			public unsafe static int _BlitTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitTexture, (void*)(&value));
				}
			}

			// Token: 0x1700046F RID: 1135
			// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x0004CAE8 File Offset: 0x0004ACE8
			// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x0004CB06 File Offset: 0x0004AD06
			public unsafe static int _BlitCubeTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitCubeTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitCubeTexture, (void*)(&value));
				}
			}

			// Token: 0x17000470 RID: 1136
			// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x0004CB18 File Offset: 0x0004AD18
			// (set) Token: 0x06000FAA RID: 4010 RVA: 0x0004CB36 File Offset: 0x0004AD36
			public unsafe static int _BlitScaleBias
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitScaleBias, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitScaleBias, (void*)(&value));
				}
			}

			// Token: 0x17000471 RID: 1137
			// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0004CB48 File Offset: 0x0004AD48
			// (set) Token: 0x06000FAC RID: 4012 RVA: 0x0004CB66 File Offset: 0x0004AD66
			public unsafe static int _BlitScaleBiasRt
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitScaleBiasRt, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitScaleBiasRt, (void*)(&value));
				}
			}

			// Token: 0x17000472 RID: 1138
			// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0004CB78 File Offset: 0x0004AD78
			// (set) Token: 0x06000FAE RID: 4014 RVA: 0x0004CB96 File Offset: 0x0004AD96
			public unsafe static int _BlitMipLevel
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitMipLevel, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitMipLevel, (void*)(&value));
				}
			}

			// Token: 0x17000473 RID: 1139
			// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0004CBA8 File Offset: 0x0004ADA8
			// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x0004CBC6 File Offset: 0x0004ADC6
			public unsafe static int _BlitTextureSize
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitTextureSize, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitTextureSize, (void*)(&value));
				}
			}

			// Token: 0x17000474 RID: 1140
			// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x0004CBD8 File Offset: 0x0004ADD8
			// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x0004CBF6 File Offset: 0x0004ADF6
			public unsafe static int _BlitPaddingSize
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitPaddingSize, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__BlitPaddingSize, (void*)(&value));
				}
			}

			// Token: 0x17000475 RID: 1141
			// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0004CC08 File Offset: 0x0004AE08
			// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x0004CC26 File Offset: 0x0004AE26
			public unsafe static int _InputDepth
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__InputDepth, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Blitter.BlitShaderIDs.NativeFieldInfoPtr__InputDepth, (void*)(&value));
				}
			}

			// Token: 0x04000BA3 RID: 2979
			private static readonly IntPtr NativeFieldInfoPtr__BlitTexture;

			// Token: 0x04000BA4 RID: 2980
			private static readonly IntPtr NativeFieldInfoPtr__BlitCubeTexture;

			// Token: 0x04000BA5 RID: 2981
			private static readonly IntPtr NativeFieldInfoPtr__BlitScaleBias;

			// Token: 0x04000BA6 RID: 2982
			private static readonly IntPtr NativeFieldInfoPtr__BlitScaleBiasRt;

			// Token: 0x04000BA7 RID: 2983
			private static readonly IntPtr NativeFieldInfoPtr__BlitMipLevel;

			// Token: 0x04000BA8 RID: 2984
			private static readonly IntPtr NativeFieldInfoPtr__BlitTextureSize;

			// Token: 0x04000BA9 RID: 2985
			private static readonly IntPtr NativeFieldInfoPtr__BlitPaddingSize;

			// Token: 0x04000BAA RID: 2986
			private static readonly IntPtr NativeFieldInfoPtr__InputDepth;
		}
	}
}
