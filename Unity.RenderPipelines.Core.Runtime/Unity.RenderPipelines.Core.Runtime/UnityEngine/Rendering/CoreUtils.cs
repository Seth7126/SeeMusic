using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Rendering
{
	// Token: 0x02000144 RID: 324
	public static class CoreUtils : Object
	{
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0004DA60 File Offset: 0x0004BC60
		public unsafe static Cubemap blackCubeTexture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935994, XrefRangeEnd = 936022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_get_blackCubeTexture_Public_Static_get_Cubemap_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr3) : null;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0004DAA8 File Offset: 0x0004BCA8
		public unsafe static Cubemap magentaCubeTexture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936022, XrefRangeEnd = 936050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_get_magentaCubeTexture_Public_Static_get_Cubemap_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr3) : null;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0004DAF0 File Offset: 0x0004BCF0
		public unsafe static CubemapArray magentaCubeTextureArray
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936050, XrefRangeEnd = 936081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_get_magentaCubeTextureArray_Public_Static_get_CubemapArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CubemapArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0004DB38 File Offset: 0x0004BD38
		public unsafe static Cubemap whiteCubeTexture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936081, XrefRangeEnd = 936109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_get_whiteCubeTexture_Public_Static_get_Cubemap_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr3) : null;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0004DB80 File Offset: 0x0004BD80
		public unsafe static RenderTexture emptyUAV
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936109, XrefRangeEnd = 936133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_get_emptyUAV_Public_Static_get_RenderTexture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0004DBC8 File Offset: 0x0004BDC8
		public unsafe static Texture3D blackVolumeTexture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936133, XrefRangeEnd = 936160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_get_blackVolumeTexture_Public_Static_get_Texture3D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr3) : null;
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0004DC10 File Offset: 0x0004BE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936160, XrefRangeEnd = 936161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearRenderTarget(CommandBuffer cmd, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_ClearRenderTarget_Public_Static_Void_CommandBuffer_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0004DC80 File Offset: 0x0004BE80
		[CallerCount(0)]
		public unsafe static int FixupDepthSlice(int depthSlice, RTHandle buffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depthSlice;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_FixupDepthSlice_Private_Static_Int32_Int32_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0004DCEC File Offset: 0x0004BEEC
		[CallerCount(0)]
		public unsafe static int FixupDepthSlice(int depthSlice, CubemapFace cubemapFace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depthSlice;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_FixupDepthSlice_Private_Static_Int32_Int32_CubemapFace_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0004DD54 File Offset: 0x0004BF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936161, XrefRangeEnd = 936166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_ClearFlag_Color_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0004DE10 File Offset: 0x0004C010
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936174, RefRangeEnd = 936175, XrefRangeStart = 936166, XrefRangeEnd = 936174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag = ClearFlag.None, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_ClearFlag_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0004DEBC File Offset: 0x0004C0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936175, XrefRangeEnd = 936182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0004DF68 File Offset: 0x0004C168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936182, XrefRangeEnd = 936190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0004E024 File Offset: 0x0004C224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936190, XrefRangeEnd = 936195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0004E0F4 File Offset: 0x0004C2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936195, XrefRangeEnd = 936202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, RenderTargetIdentifier depthBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0004E16C File Offset: 0x0004C36C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936202, XrefRangeEnd = 936210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag = ClearFlag.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0004E1F4 File Offset: 0x0004C3F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936215, RefRangeEnd = 936216, XrefRangeStart = 936210, XrefRangeEnd = 936215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0004E290 File Offset: 0x0004C490
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 936221, RefRangeEnd = 936225, XrefRangeStart = 936216, XrefRangeEnd = 936221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0004E33C File Offset: 0x0004C53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936225, XrefRangeEnd = 936233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0004E3D4 File Offset: 0x0004C5D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936238, RefRangeEnd = 936239, XrefRangeStart = 936233, XrefRangeEnd = 936238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0004E4B8 File Offset: 0x0004C6B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936244, RefRangeEnd = 936245, XrefRangeStart = 936239, XrefRangeEnd = 936244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0004E588 File Offset: 0x0004C788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936245, XrefRangeEnd = 936253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0004E658 File Offset: 0x0004C858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936253, XrefRangeEnd = 936261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetViewportAndClear(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetViewportAndClear_Private_Static_Void_CommandBuffer_RTHandle_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0004E6E0 File Offset: 0x0004C8E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 936274, RefRangeEnd = 936277, XrefRangeStart = 936261, XrefRangeEnd = 936274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_ClearFlag_Color_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0004E7A4 File Offset: 0x0004C9A4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 936281, RefRangeEnd = 936288, XrefRangeStart = 936277, XrefRangeEnd = 936281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag = ClearFlag.None, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_ClearFlag_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0004E854 File Offset: 0x0004CA54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936288, XrefRangeEnd = 936292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(depthBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0004E908 File Offset: 0x0004CB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936292, XrefRangeEnd = 936296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(depthBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_ClearFlag_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0004E9D0 File Offset: 0x0004CBD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 936316, RefRangeEnd = 936318, XrefRangeStart = 936296, XrefRangeEnd = 936316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(depthBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miplevel;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_ClearFlag_Color_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0004EAAC File Offset: 0x0004CCAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936318, XrefRangeEnd = 936330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, RTHandle depthBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(depthBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0004EB28 File Offset: 0x0004CD28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936330, XrefRangeEnd = 936349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag = ClearFlag.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(depthBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_ClearFlag_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0004EBB8 File Offset: 0x0004CDB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936349, XrefRangeEnd = 936362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(depthBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0004EC58 File Offset: 0x0004CE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936362, XrefRangeEnd = 936366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetViewport(CommandBuffer cmd, RTHandle target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetViewport_Public_Static_Void_CommandBuffer_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0004ECBC File Offset: 0x0004CEBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936373, RefRangeEnd = 936374, XrefRangeStart = 936366, XrefRangeEnd = 936373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetRenderTargetAutoName(int width, int height, int depth, RenderTextureFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mips;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableMSAA;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref msaaSamples;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_RenderTextureFormat_String_Boolean_Boolean_MSAASamples_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0004ED94 File Offset: 0x0004CF94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936374, XrefRangeEnd = 936381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mips;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableMSAA;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref msaaSamples;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_GraphicsFormat_String_Boolean_Boolean_MSAASamples_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0004EE6C File Offset: 0x0004D06C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 936388, RefRangeEnd = 936392, XrefRangeStart = 936381, XrefRangeEnd = 936388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, TextureDimension dim, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None, bool dynamicRes = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mips;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableMSAA;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref msaaSamples;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dynamicRes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_GraphicsFormat_TextureDimension_String_Boolean_Boolean_MSAASamples_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0004EF6C File Offset: 0x0004D16C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 936426, RefRangeEnd = 936429, XrefRangeStart = 936392, XrefRangeEnd = 936426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetRenderTargetAutoName(int width, int height, int depth, string format, TextureDimension dim, string name, bool mips, bool enableMSAA, MSAASamples msaaSamples, bool dynamicRes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mips;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableMSAA;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref msaaSamples;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dynamicRes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Private_Static_String_Int32_Int32_Int32_String_TextureDimension_String_Boolean_Boolean_MSAASamples_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0004F074 File Offset: 0x0004D274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936429, XrefRangeEnd = 936436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTextureAutoName(int width, int height, TextureFormat format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mips;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetTextureAutoName_Public_Static_String_Int32_Int32_TextureFormat_TextureDimension_String_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0004F13C File Offset: 0x0004D33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936436, XrefRangeEnd = 936443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTextureAutoName(int width, int height, GraphicsFormat format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mips;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetTextureAutoName_Public_Static_String_Int32_Int32_GraphicsFormat_TextureDimension_String_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0004F204 File Offset: 0x0004D404
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 936499, RefRangeEnd = 936501, XrefRangeStart = 936443, XrefRangeEnd = 936499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTextureAutoName(int width, int height, string format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mips;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetTextureAutoName_Private_Static_String_Int32_Int32_String_TextureDimension_String_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0004F2D0 File Offset: 0x0004D4D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936501, XrefRangeEnd = 936515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearCubemap(CommandBuffer cmd, RenderTexture renderTexture, Color clearColor, bool clearMips = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderTexture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearMips;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_ClearCubemap_Public_Static_Void_CommandBuffer_RenderTexture_Color_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0004F358 File Offset: 0x0004D558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936515, XrefRangeEnd = 936518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawFullScreen(CommandBuffer commandBuffer, Material material, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPassId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_MaterialPropertyBlock_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0004F3E8 File Offset: 0x0004D5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936518, XrefRangeEnd = 936522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPassId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0004F488 File Offset: 0x0004D688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936522, XrefRangeEnd = 936526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStencilBuffer;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPassId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_RenderTargetIdentifier_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0004F53C File Offset: 0x0004D73C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936526, XrefRangeEnd = 936530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawFullScreen(CommandBuffer commandBuffer, Material material, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStencilBuffer;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPassId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0004F5F4 File Offset: 0x0004D7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936530, XrefRangeEnd = 936537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawFullScreen(CommandBuffer commandBuffer, Material material, Il2CppStructArray<RenderTargetIdentifier> colorBuffers, MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPassId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_Il2CppStructArray_1_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0004F69C File Offset: 0x0004D89C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 936541, RefRangeEnd = 936548, XrefRangeStart = 936537, XrefRangeEnd = 936541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color ConvertSRGBToActiveColorSpace(Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_ConvertSRGBToActiveColorSpace_Public_Static_Color_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0004F6F0 File Offset: 0x0004D8F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936549, RefRangeEnd = 936550, XrefRangeStart = 936548, XrefRangeEnd = 936549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color ConvertLinearToActiveColorSpace(Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_ConvertLinearToActiveColorSpace_Public_Static_Color_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0004F744 File Offset: 0x0004D944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936550, XrefRangeEnd = 936563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material CreateEngineMaterial(string shaderPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(shaderPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_CreateEngineMaterial_Public_Static_Material_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x0004F7A4 File Offset: 0x0004D9A4
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 936574, RefRangeEnd = 936598, XrefRangeStart = 936563, XrefRangeEnd = 936574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material CreateEngineMaterial(Shader shader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_CreateEngineMaterial_Public_Static_Material_Shader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x0004F804 File Offset: 0x0004DA04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936598, XrefRangeEnd = 936603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasFlag<T>(T mask, T flag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = mask;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref mask;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = flag;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref flag;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CoreUtils.MethodInfoStoreGeneric_HasFlag_Public_Static_Boolean_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0004F8F0 File Offset: 0x0004DAF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Swap<T>(ref T a, ref T b)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(b);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CoreUtils.MethodInfoStoreGeneric_Swap_Public_Static_Void_byref_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			a = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			b = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x0004F998 File Offset: 0x0004DB98
		[CallerCount(74)]
		[CachedScanResults(RefRangeStart = 936606, RefRangeEnd = 936680, XrefRangeStart = 936603, XrefRangeEnd = 936606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetKeyword(CommandBuffer cmd, string keyword, bool state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyword);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetKeyword_Public_Static_Void_CommandBuffer_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0004FA10 File Offset: 0x0004DC10
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 936683, RefRangeEnd = 936697, XrefRangeStart = 936680, XrefRangeEnd = 936683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetKeyword(Material material, string keyword, bool state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyword);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetKeyword_Public_Static_Void_Material_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x0004FA88 File Offset: 0x0004DC88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936697, XrefRangeEnd = 936700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetKeyword(ComputeShader cs, string keyword, bool state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyword);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SetKeyword_Public_Static_Void_ComputeShader_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0004FB00 File Offset: 0x0004DD00
		[CallerCount(66)]
		[CachedScanResults(RefRangeStart = 936707, RefRangeEnd = 936773, XrefRangeStart = 936700, XrefRangeEnd = 936707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Destroy(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0004FB4C File Offset: 0x0004DD4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936805, RefRangeEnd = 936806, XrefRangeStart = 936773, XrefRangeEnd = 936805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Type> GetAllAssemblyTypes()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetAllAssemblyTypes_Public_Static_IEnumerable_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0004FB94 File Offset: 0x0004DD94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936827, RefRangeEnd = 936828, XrefRangeStart = 936806, XrefRangeEnd = 936827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Type> GetAllTypesDerivedFrom<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.MethodInfoStoreGeneric_GetAllTypesDerivedFrom_Public_Static_IEnumerable_1_Type_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0004FBDC File Offset: 0x0004DDDC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 936829, RefRangeEnd = 936835, XrefRangeStart = 936828, XrefRangeEnd = 936829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SafeRelease(ComputeBuffer buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_SafeRelease_Public_Static_Void_ComputeBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0004FC28 File Offset: 0x0004DE28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936847, RefRangeEnd = 936848, XrefRangeStart = 936835, XrefRangeEnd = 936847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Mesh CreateCubeMesh(Vector3 min, Vector3 max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_CreateCubeMesh_Public_Static_Mesh_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0004FC94 File Offset: 0x0004DE94
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ArePostProcessesEnabled(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_ArePostProcessesEnabled_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0004FCEC File Offset: 0x0004DEEC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreAnimatedMaterialsEnabled(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_AreAnimatedMaterialsEnabled_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0004FD44 File Offset: 0x0004DF44
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSceneLightingDisabled(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_IsSceneLightingDisabled_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0004FD9C File Offset: 0x0004DF9C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLightOverlapDebugEnabled(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_IsLightOverlapDebugEnabled_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0004FDF4 File Offset: 0x0004DFF4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSceneViewFogEnabled(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_IsSceneViewFogEnabled_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0004FE4C File Offset: 0x0004E04C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSceneFilteringEnabled()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_IsSceneFilteringEnabled_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0004FE90 File Offset: 0x0004E090
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSceneViewPrefabStageContextHidden()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_IsSceneViewPrefabStageContextHidden_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0004FED4 File Offset: 0x0004E0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936848, XrefRangeEnd = 936863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawRendererList(ScriptableRenderContext renderContext, CommandBuffer cmd, UnityEngine.Experimental.Rendering.RendererList rendererList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderContext;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rendererList));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_DrawRendererList_Public_Static_Void_ScriptableRenderContext_CommandBuffer_RendererList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x0004FF50 File Offset: 0x0004E150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936863, XrefRangeEnd = 936868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawRendererList(ScriptableRenderContext renderContext, CommandBuffer cmd, UnityEngine.Rendering.RendererUtils.RendererList rendererList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderContext;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rendererList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_DrawRendererList_Public_Static_Void_ScriptableRenderContext_CommandBuffer_RendererList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0004FFC0 File Offset: 0x0004E1C0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 936883, RefRangeEnd = 936899, XrefRangeStart = 936868, XrefRangeEnd = 936883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetTextureHash(Texture texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetTextureHash_Public_Static_Int32_Texture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x00050018 File Offset: 0x0004E218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 936899, RefRangeEnd = 936900, XrefRangeStart = 936899, XrefRangeEnd = 936899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PreviousPowerOfTwo(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_PreviousPowerOfTwo_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0005006C File Offset: 0x0004E26C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 936910, RefRangeEnd = 936912, XrefRangeStart = 936900, XrefRangeEnd = 936910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetLastEnumValue<T>() where T : Enum
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.MethodInfoStoreGeneric_GetLastEnumValue_Public_Static_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x000500AC File Offset: 0x0004E2AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936912, XrefRangeEnd = 936914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCorePath()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.NativeMethodInfoPtr_GetCorePath_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x000500E8 File Offset: 0x0004E2E8
		// Note: this type is marked as 'beforefieldinit'.
		static CoreUtils()
		{
			Il2CppClassPointerStore<CoreUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "CoreUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr);
			CoreUtils.NativeFieldInfoPtr_lookAtList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "lookAtList");
			CoreUtils.NativeFieldInfoPtr_upVectorList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "upVectorList");
			CoreUtils.NativeFieldInfoPtr_obsoletePriorityMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "obsoletePriorityMessage");
			CoreUtils.NativeFieldInfoPtr_editMenuPriority1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "editMenuPriority1");
			CoreUtils.NativeFieldInfoPtr_editMenuPriority2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "editMenuPriority2");
			CoreUtils.NativeFieldInfoPtr_editMenuPriority3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "editMenuPriority3");
			CoreUtils.NativeFieldInfoPtr_editMenuPriority4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "editMenuPriority4");
			CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "assetCreateMenuPriority1");
			CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "assetCreateMenuPriority2");
			CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "assetCreateMenuPriority3");
			CoreUtils.NativeFieldInfoPtr_gameObjectMenuPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "gameObjectMenuPriority");
			CoreUtils.NativeFieldInfoPtr_m_BlackCubeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "m_BlackCubeTexture");
			CoreUtils.NativeFieldInfoPtr_m_MagentaCubeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "m_MagentaCubeTexture");
			CoreUtils.NativeFieldInfoPtr_m_MagentaCubeTextureArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "m_MagentaCubeTextureArray");
			CoreUtils.NativeFieldInfoPtr_m_WhiteCubeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "m_WhiteCubeTexture");
			CoreUtils.NativeFieldInfoPtr_m_EmptyUAV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "m_EmptyUAV");
			CoreUtils.NativeFieldInfoPtr_m_BlackVolumeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "m_BlackVolumeTexture");
			CoreUtils.NativeFieldInfoPtr_m_AssemblyTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "m_AssemblyTypes");
			CoreUtils.NativeMethodInfoPtr_get_blackCubeTexture_Public_Static_get_Cubemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665000);
			CoreUtils.NativeMethodInfoPtr_get_magentaCubeTexture_Public_Static_get_Cubemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665001);
			CoreUtils.NativeMethodInfoPtr_get_magentaCubeTextureArray_Public_Static_get_CubemapArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665002);
			CoreUtils.NativeMethodInfoPtr_get_whiteCubeTexture_Public_Static_get_Cubemap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665003);
			CoreUtils.NativeMethodInfoPtr_get_emptyUAV_Public_Static_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665004);
			CoreUtils.NativeMethodInfoPtr_get_blackVolumeTexture_Public_Static_get_Texture3D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665005);
			CoreUtils.NativeMethodInfoPtr_ClearRenderTarget_Public_Static_Void_CommandBuffer_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665006);
			CoreUtils.NativeMethodInfoPtr_FixupDepthSlice_Private_Static_Int32_Int32_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665007);
			CoreUtils.NativeMethodInfoPtr_FixupDepthSlice_Private_Static_Int32_Int32_CubemapFace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665008);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_ClearFlag_Color_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665009);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_ClearFlag_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665010);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665011);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665012);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665013);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665014);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665015);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665016);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665017);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665018);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665019);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665020);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665021);
			CoreUtils.NativeMethodInfoPtr_SetViewportAndClear_Private_Static_Void_CommandBuffer_RTHandle_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665022);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_ClearFlag_Color_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665023);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_ClearFlag_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665024);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665025);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_ClearFlag_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665026);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_ClearFlag_Color_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665027);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665028);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_ClearFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665029);
			CoreUtils.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665030);
			CoreUtils.NativeMethodInfoPtr_SetViewport_Public_Static_Void_CommandBuffer_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665031);
			CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_RenderTextureFormat_String_Boolean_Boolean_MSAASamples_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665032);
			CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_GraphicsFormat_String_Boolean_Boolean_MSAASamples_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665033);
			CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_GraphicsFormat_TextureDimension_String_Boolean_Boolean_MSAASamples_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665034);
			CoreUtils.NativeMethodInfoPtr_GetRenderTargetAutoName_Private_Static_String_Int32_Int32_Int32_String_TextureDimension_String_Boolean_Boolean_MSAASamples_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665035);
			CoreUtils.NativeMethodInfoPtr_GetTextureAutoName_Public_Static_String_Int32_Int32_TextureFormat_TextureDimension_String_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665036);
			CoreUtils.NativeMethodInfoPtr_GetTextureAutoName_Public_Static_String_Int32_Int32_GraphicsFormat_TextureDimension_String_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665037);
			CoreUtils.NativeMethodInfoPtr_GetTextureAutoName_Private_Static_String_Int32_Int32_String_TextureDimension_String_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665038);
			CoreUtils.NativeMethodInfoPtr_ClearCubemap_Public_Static_Void_CommandBuffer_RenderTexture_Color_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665039);
			CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_MaterialPropertyBlock_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665040);
			CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665041);
			CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_RenderTargetIdentifier_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665042);
			CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665043);
			CoreUtils.NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_Il2CppStructArray_1_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665044);
			CoreUtils.NativeMethodInfoPtr_ConvertSRGBToActiveColorSpace_Public_Static_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665045);
			CoreUtils.NativeMethodInfoPtr_ConvertLinearToActiveColorSpace_Public_Static_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665046);
			CoreUtils.NativeMethodInfoPtr_CreateEngineMaterial_Public_Static_Material_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665047);
			CoreUtils.NativeMethodInfoPtr_CreateEngineMaterial_Public_Static_Material_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665048);
			CoreUtils.NativeMethodInfoPtr_HasFlag_Public_Static_Boolean_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665049);
			CoreUtils.NativeMethodInfoPtr_Swap_Public_Static_Void_byref_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665050);
			CoreUtils.NativeMethodInfoPtr_SetKeyword_Public_Static_Void_CommandBuffer_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665051);
			CoreUtils.NativeMethodInfoPtr_SetKeyword_Public_Static_Void_Material_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665052);
			CoreUtils.NativeMethodInfoPtr_SetKeyword_Public_Static_Void_ComputeShader_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665053);
			CoreUtils.NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665054);
			CoreUtils.NativeMethodInfoPtr_GetAllAssemblyTypes_Public_Static_IEnumerable_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665055);
			CoreUtils.NativeMethodInfoPtr_GetAllTypesDerivedFrom_Public_Static_IEnumerable_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665056);
			CoreUtils.NativeMethodInfoPtr_SafeRelease_Public_Static_Void_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665057);
			CoreUtils.NativeMethodInfoPtr_CreateCubeMesh_Public_Static_Mesh_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665058);
			CoreUtils.NativeMethodInfoPtr_ArePostProcessesEnabled_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665059);
			CoreUtils.NativeMethodInfoPtr_AreAnimatedMaterialsEnabled_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665060);
			CoreUtils.NativeMethodInfoPtr_IsSceneLightingDisabled_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665061);
			CoreUtils.NativeMethodInfoPtr_IsLightOverlapDebugEnabled_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665062);
			CoreUtils.NativeMethodInfoPtr_IsSceneViewFogEnabled_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665063);
			CoreUtils.NativeMethodInfoPtr_IsSceneFilteringEnabled_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665064);
			CoreUtils.NativeMethodInfoPtr_IsSceneViewPrefabStageContextHidden_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665065);
			CoreUtils.NativeMethodInfoPtr_DrawRendererList_Public_Static_Void_ScriptableRenderContext_CommandBuffer_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665066);
			CoreUtils.NativeMethodInfoPtr_DrawRendererList_Public_Static_Void_ScriptableRenderContext_CommandBuffer_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665067);
			CoreUtils.NativeMethodInfoPtr_GetTextureHash_Public_Static_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665068);
			CoreUtils.NativeMethodInfoPtr_PreviousPowerOfTwo_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665069);
			CoreUtils.NativeMethodInfoPtr_GetLastEnumValue_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665070);
			CoreUtils.NativeMethodInfoPtr_GetCorePath_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, 100665071);
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public CoreUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x00050820 File Offset: 0x0004EA20
		// (set) Token: 0x06001029 RID: 4137 RVA: 0x0005084B File Offset: 0x0004EA4B
		public unsafe static Il2CppStructArray<Vector3> lookAtList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_lookAtList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_lookAtList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x00050860 File Offset: 0x0004EA60
		// (set) Token: 0x0600102B RID: 4139 RVA: 0x0005088B File Offset: 0x0004EA8B
		public unsafe static Il2CppStructArray<Vector3> upVectorList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_upVectorList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_upVectorList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x000508A0 File Offset: 0x0004EAA0
		// (set) Token: 0x0600102D RID: 4141 RVA: 0x000508C0 File Offset: 0x0004EAC0
		public unsafe static string obsoletePriorityMessage
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_obsoletePriorityMessage, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_obsoletePriorityMessage, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x000508D8 File Offset: 0x0004EAD8
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x000508F6 File Offset: 0x0004EAF6
		public unsafe static int editMenuPriority1
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority1, (void*)(&value));
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x00050908 File Offset: 0x0004EB08
		// (set) Token: 0x06001031 RID: 4145 RVA: 0x00050926 File Offset: 0x0004EB26
		public unsafe static int editMenuPriority2
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority2, (void*)(&value));
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x00050938 File Offset: 0x0004EB38
		// (set) Token: 0x06001033 RID: 4147 RVA: 0x00050956 File Offset: 0x0004EB56
		public unsafe static int editMenuPriority3
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority3, (void*)(&value));
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x00050968 File Offset: 0x0004EB68
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x00050986 File Offset: 0x0004EB86
		public unsafe static int editMenuPriority4
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority4, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_editMenuPriority4, (void*)(&value));
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x00050998 File Offset: 0x0004EB98
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x000509B6 File Offset: 0x0004EBB6
		public unsafe static int assetCreateMenuPriority1
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority1, (void*)(&value));
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x000509C8 File Offset: 0x0004EBC8
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x000509E6 File Offset: 0x0004EBE6
		public unsafe static int assetCreateMenuPriority2
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority2, (void*)(&value));
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x000509F8 File Offset: 0x0004EBF8
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x00050A16 File Offset: 0x0004EC16
		public unsafe static int assetCreateMenuPriority3
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_assetCreateMenuPriority3, (void*)(&value));
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00050A28 File Offset: 0x0004EC28
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x00050A46 File Offset: 0x0004EC46
		public unsafe static int gameObjectMenuPriority
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_gameObjectMenuPriority, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_gameObjectMenuPriority, (void*)(&value));
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x00050A58 File Offset: 0x0004EC58
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x00050A83 File Offset: 0x0004EC83
		public unsafe static Cubemap m_BlackCubeTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_m_BlackCubeTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_m_BlackCubeTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00050A98 File Offset: 0x0004EC98
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x00050AC3 File Offset: 0x0004ECC3
		public unsafe static Cubemap m_MagentaCubeTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_m_MagentaCubeTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_m_MagentaCubeTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x00050AD8 File Offset: 0x0004ECD8
		// (set) Token: 0x06001043 RID: 4163 RVA: 0x00050B03 File Offset: 0x0004ED03
		public unsafe static CubemapArray m_MagentaCubeTextureArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_m_MagentaCubeTextureArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CubemapArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_m_MagentaCubeTextureArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x00050B18 File Offset: 0x0004ED18
		// (set) Token: 0x06001045 RID: 4165 RVA: 0x00050B43 File Offset: 0x0004ED43
		public unsafe static Cubemap m_WhiteCubeTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_m_WhiteCubeTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_m_WhiteCubeTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x00050B58 File Offset: 0x0004ED58
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x00050B83 File Offset: 0x0004ED83
		public unsafe static RenderTexture m_EmptyUAV
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_m_EmptyUAV, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_m_EmptyUAV, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x00050B98 File Offset: 0x0004ED98
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x00050BC3 File Offset: 0x0004EDC3
		public unsafe static Texture3D m_BlackVolumeTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_m_BlackVolumeTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_m_BlackVolumeTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x00050BD8 File Offset: 0x0004EDD8
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x00050C03 File Offset: 0x0004EE03
		public unsafe static IEnumerable<Type> m_AssemblyTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreUtils.NativeFieldInfoPtr_m_AssemblyTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreUtils.NativeFieldInfoPtr_m_AssemblyTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BCA RID: 3018
		private static readonly IntPtr NativeFieldInfoPtr_lookAtList;

		// Token: 0x04000BCB RID: 3019
		private static readonly IntPtr NativeFieldInfoPtr_upVectorList;

		// Token: 0x04000BCC RID: 3020
		private static readonly IntPtr NativeFieldInfoPtr_obsoletePriorityMessage;

		// Token: 0x04000BCD RID: 3021
		private static readonly IntPtr NativeFieldInfoPtr_editMenuPriority1;

		// Token: 0x04000BCE RID: 3022
		private static readonly IntPtr NativeFieldInfoPtr_editMenuPriority2;

		// Token: 0x04000BCF RID: 3023
		private static readonly IntPtr NativeFieldInfoPtr_editMenuPriority3;

		// Token: 0x04000BD0 RID: 3024
		private static readonly IntPtr NativeFieldInfoPtr_editMenuPriority4;

		// Token: 0x04000BD1 RID: 3025
		private static readonly IntPtr NativeFieldInfoPtr_assetCreateMenuPriority1;

		// Token: 0x04000BD2 RID: 3026
		private static readonly IntPtr NativeFieldInfoPtr_assetCreateMenuPriority2;

		// Token: 0x04000BD3 RID: 3027
		private static readonly IntPtr NativeFieldInfoPtr_assetCreateMenuPriority3;

		// Token: 0x04000BD4 RID: 3028
		private static readonly IntPtr NativeFieldInfoPtr_gameObjectMenuPriority;

		// Token: 0x04000BD5 RID: 3029
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackCubeTexture;

		// Token: 0x04000BD6 RID: 3030
		private static readonly IntPtr NativeFieldInfoPtr_m_MagentaCubeTexture;

		// Token: 0x04000BD7 RID: 3031
		private static readonly IntPtr NativeFieldInfoPtr_m_MagentaCubeTextureArray;

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeFieldInfoPtr_m_WhiteCubeTexture;

		// Token: 0x04000BD9 RID: 3033
		private static readonly IntPtr NativeFieldInfoPtr_m_EmptyUAV;

		// Token: 0x04000BDA RID: 3034
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackVolumeTexture;

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeFieldInfoPtr_m_AssemblyTypes;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeMethodInfoPtr_get_blackCubeTexture_Public_Static_get_Cubemap_0;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeMethodInfoPtr_get_magentaCubeTexture_Public_Static_get_Cubemap_0;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeMethodInfoPtr_get_magentaCubeTextureArray_Public_Static_get_CubemapArray_0;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeMethodInfoPtr_get_whiteCubeTexture_Public_Static_get_Cubemap_0;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeMethodInfoPtr_get_emptyUAV_Public_Static_get_RenderTexture_0;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeMethodInfoPtr_get_blackVolumeTexture_Public_Static_get_Texture3D_0;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderTarget_Public_Static_Void_CommandBuffer_ClearFlag_Color_0;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeMethodInfoPtr_FixupDepthSlice_Private_Static_Int32_Int32_RTHandle_0;

		// Token: 0x04000BE4 RID: 3044
		private static readonly IntPtr NativeMethodInfoPtr_FixupDepthSlice_Private_Static_Int32_Int32_CubemapFace_0;

		// Token: 0x04000BE5 RID: 3045
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_ClearFlag_Color_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BE6 RID: 3046
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_ClearFlag_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BEA RID: 3050
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04000BEB RID: 3051
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_0;

		// Token: 0x04000BEC RID: 3052
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0;

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_0;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0;

		// Token: 0x04000BF1 RID: 3057
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_0;

		// Token: 0x04000BF2 RID: 3058
		private static readonly IntPtr NativeMethodInfoPtr_SetViewportAndClear_Private_Static_Void_CommandBuffer_RTHandle_ClearFlag_Color_0;

		// Token: 0x04000BF3 RID: 3059
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_ClearFlag_Color_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BF4 RID: 3060
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_ClearFlag_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BF5 RID: 3061
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BF6 RID: 3062
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_ClearFlag_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BF7 RID: 3063
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_RTHandle_RTHandle_ClearFlag_Color_Int32_CubemapFace_Int32_0;

		// Token: 0x04000BF8 RID: 3064
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_0;

		// Token: 0x04000BF9 RID: 3065
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_ClearFlag_0;

		// Token: 0x04000BFA RID: 3066
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RTHandle_ClearFlag_Color_0;

		// Token: 0x04000BFB RID: 3067
		private static readonly IntPtr NativeMethodInfoPtr_SetViewport_Public_Static_Void_CommandBuffer_RTHandle_0;

		// Token: 0x04000BFC RID: 3068
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_RenderTextureFormat_String_Boolean_Boolean_MSAASamples_0;

		// Token: 0x04000BFD RID: 3069
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_GraphicsFormat_String_Boolean_Boolean_MSAASamples_0;

		// Token: 0x04000BFE RID: 3070
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTargetAutoName_Public_Static_String_Int32_Int32_Int32_GraphicsFormat_TextureDimension_String_Boolean_Boolean_MSAASamples_Boolean_0;

		// Token: 0x04000BFF RID: 3071
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTargetAutoName_Private_Static_String_Int32_Int32_Int32_String_TextureDimension_String_Boolean_Boolean_MSAASamples_Boolean_0;

		// Token: 0x04000C00 RID: 3072
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureAutoName_Public_Static_String_Int32_Int32_TextureFormat_TextureDimension_String_Boolean_Int32_0;

		// Token: 0x04000C01 RID: 3073
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureAutoName_Public_Static_String_Int32_Int32_GraphicsFormat_TextureDimension_String_Boolean_Int32_0;

		// Token: 0x04000C02 RID: 3074
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureAutoName_Private_Static_String_Int32_Int32_String_TextureDimension_String_Boolean_Int32_0;

		// Token: 0x04000C03 RID: 3075
		private static readonly IntPtr NativeMethodInfoPtr_ClearCubemap_Public_Static_Void_CommandBuffer_RenderTexture_Color_Boolean_0;

		// Token: 0x04000C04 RID: 3076
		private static readonly IntPtr NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_MaterialPropertyBlock_Int32_0;

		// Token: 0x04000C05 RID: 3077
		private static readonly IntPtr NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0;

		// Token: 0x04000C06 RID: 3078
		private static readonly IntPtr NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_RenderTargetIdentifier_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0;

		// Token: 0x04000C07 RID: 3079
		private static readonly IntPtr NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0;

		// Token: 0x04000C08 RID: 3080
		private static readonly IntPtr NativeMethodInfoPtr_DrawFullScreen_Public_Static_Void_CommandBuffer_Material_Il2CppStructArray_1_RenderTargetIdentifier_MaterialPropertyBlock_Int32_0;

		// Token: 0x04000C09 RID: 3081
		private static readonly IntPtr NativeMethodInfoPtr_ConvertSRGBToActiveColorSpace_Public_Static_Color_Color_0;

		// Token: 0x04000C0A RID: 3082
		private static readonly IntPtr NativeMethodInfoPtr_ConvertLinearToActiveColorSpace_Public_Static_Color_Color_0;

		// Token: 0x04000C0B RID: 3083
		private static readonly IntPtr NativeMethodInfoPtr_CreateEngineMaterial_Public_Static_Material_String_0;

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeMethodInfoPtr_CreateEngineMaterial_Public_Static_Material_Shader_0;

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeMethodInfoPtr_HasFlag_Public_Static_Boolean_T_T_0;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeMethodInfoPtr_Swap_Public_Static_Void_byref_T_byref_T_0;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyword_Public_Static_Void_CommandBuffer_String_Boolean_0;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyword_Public_Static_Void_Material_String_Boolean_0;

		// Token: 0x04000C11 RID: 3089
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyword_Public_Static_Void_ComputeShader_String_Boolean_0;

		// Token: 0x04000C12 RID: 3090
		private static readonly IntPtr NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0;

		// Token: 0x04000C13 RID: 3091
		private static readonly IntPtr NativeMethodInfoPtr_GetAllAssemblyTypes_Public_Static_IEnumerable_1_Type_0;

		// Token: 0x04000C14 RID: 3092
		private static readonly IntPtr NativeMethodInfoPtr_GetAllTypesDerivedFrom_Public_Static_IEnumerable_1_Type_0;

		// Token: 0x04000C15 RID: 3093
		private static readonly IntPtr NativeMethodInfoPtr_SafeRelease_Public_Static_Void_ComputeBuffer_0;

		// Token: 0x04000C16 RID: 3094
		private static readonly IntPtr NativeMethodInfoPtr_CreateCubeMesh_Public_Static_Mesh_Vector3_Vector3_0;

		// Token: 0x04000C17 RID: 3095
		private static readonly IntPtr NativeMethodInfoPtr_ArePostProcessesEnabled_Public_Static_Boolean_Camera_0;

		// Token: 0x04000C18 RID: 3096
		private static readonly IntPtr NativeMethodInfoPtr_AreAnimatedMaterialsEnabled_Public_Static_Boolean_Camera_0;

		// Token: 0x04000C19 RID: 3097
		private static readonly IntPtr NativeMethodInfoPtr_IsSceneLightingDisabled_Public_Static_Boolean_Camera_0;

		// Token: 0x04000C1A RID: 3098
		private static readonly IntPtr NativeMethodInfoPtr_IsLightOverlapDebugEnabled_Public_Static_Boolean_Camera_0;

		// Token: 0x04000C1B RID: 3099
		private static readonly IntPtr NativeMethodInfoPtr_IsSceneViewFogEnabled_Public_Static_Boolean_Camera_0;

		// Token: 0x04000C1C RID: 3100
		private static readonly IntPtr NativeMethodInfoPtr_IsSceneFilteringEnabled_Public_Static_Boolean_0;

		// Token: 0x04000C1D RID: 3101
		private static readonly IntPtr NativeMethodInfoPtr_IsSceneViewPrefabStageContextHidden_Public_Static_Boolean_0;

		// Token: 0x04000C1E RID: 3102
		private static readonly IntPtr NativeMethodInfoPtr_DrawRendererList_Public_Static_Void_ScriptableRenderContext_CommandBuffer_RendererList_0;

		// Token: 0x04000C1F RID: 3103
		private static readonly IntPtr NativeMethodInfoPtr_DrawRendererList_Public_Static_Void_ScriptableRenderContext_CommandBuffer_RendererList_0;

		// Token: 0x04000C20 RID: 3104
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureHash_Public_Static_Int32_Texture_0;

		// Token: 0x04000C21 RID: 3105
		private static readonly IntPtr NativeMethodInfoPtr_PreviousPowerOfTwo_Public_Static_Int32_Int32_0;

		// Token: 0x04000C22 RID: 3106
		private static readonly IntPtr NativeMethodInfoPtr_GetLastEnumValue_Public_Static_T_0;

		// Token: 0x04000C23 RID: 3107
		private static readonly IntPtr NativeMethodInfoPtr_GetCorePath_Internal_Static_String_0;

		// Token: 0x02000145 RID: 325
		public static class Sections : Object
		{
			// Token: 0x0600104C RID: 4172 RVA: 0x00050C18 File Offset: 0x0004EE18
			// Note: this type is marked as 'beforefieldinit'.
			static Sections()
			{
				Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "Sections");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr);
				CoreUtils.Sections.NativeFieldInfoPtr_section1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section1");
				CoreUtils.Sections.NativeFieldInfoPtr_section2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section2");
				CoreUtils.Sections.NativeFieldInfoPtr_section3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section3");
				CoreUtils.Sections.NativeFieldInfoPtr_section4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section4");
				CoreUtils.Sections.NativeFieldInfoPtr_section5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section5");
				CoreUtils.Sections.NativeFieldInfoPtr_section6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section6");
				CoreUtils.Sections.NativeFieldInfoPtr_section7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section7");
				CoreUtils.Sections.NativeFieldInfoPtr_section8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Sections>.NativeClassPtr, "section8");
			}

			// Token: 0x0600104D RID: 4173 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Sections(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000494 RID: 1172
			// (get) Token: 0x0600104E RID: 4174 RVA: 0x00050CE4 File Offset: 0x0004EEE4
			// (set) Token: 0x0600104F RID: 4175 RVA: 0x00050D02 File Offset: 0x0004EF02
			public unsafe static int section1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section1, (void*)(&value));
				}
			}

			// Token: 0x17000495 RID: 1173
			// (get) Token: 0x06001050 RID: 4176 RVA: 0x00050D14 File Offset: 0x0004EF14
			// (set) Token: 0x06001051 RID: 4177 RVA: 0x00050D32 File Offset: 0x0004EF32
			public unsafe static int section2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section2, (void*)(&value));
				}
			}

			// Token: 0x17000496 RID: 1174
			// (get) Token: 0x06001052 RID: 4178 RVA: 0x00050D44 File Offset: 0x0004EF44
			// (set) Token: 0x06001053 RID: 4179 RVA: 0x00050D62 File Offset: 0x0004EF62
			public unsafe static int section3
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section3, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section3, (void*)(&value));
				}
			}

			// Token: 0x17000497 RID: 1175
			// (get) Token: 0x06001054 RID: 4180 RVA: 0x00050D74 File Offset: 0x0004EF74
			// (set) Token: 0x06001055 RID: 4181 RVA: 0x00050D92 File Offset: 0x0004EF92
			public unsafe static int section4
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section4, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section4, (void*)(&value));
				}
			}

			// Token: 0x17000498 RID: 1176
			// (get) Token: 0x06001056 RID: 4182 RVA: 0x00050DA4 File Offset: 0x0004EFA4
			// (set) Token: 0x06001057 RID: 4183 RVA: 0x00050DC2 File Offset: 0x0004EFC2
			public unsafe static int section5
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section5, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section5, (void*)(&value));
				}
			}

			// Token: 0x17000499 RID: 1177
			// (get) Token: 0x06001058 RID: 4184 RVA: 0x00050DD4 File Offset: 0x0004EFD4
			// (set) Token: 0x06001059 RID: 4185 RVA: 0x00050DF2 File Offset: 0x0004EFF2
			public unsafe static int section6
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section6, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section6, (void*)(&value));
				}
			}

			// Token: 0x1700049A RID: 1178
			// (get) Token: 0x0600105A RID: 4186 RVA: 0x00050E04 File Offset: 0x0004F004
			// (set) Token: 0x0600105B RID: 4187 RVA: 0x00050E22 File Offset: 0x0004F022
			public unsafe static int section7
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section7, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section7, (void*)(&value));
				}
			}

			// Token: 0x1700049B RID: 1179
			// (get) Token: 0x0600105C RID: 4188 RVA: 0x00050E34 File Offset: 0x0004F034
			// (set) Token: 0x0600105D RID: 4189 RVA: 0x00050E52 File Offset: 0x0004F052
			public unsafe static int section8
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Sections.NativeFieldInfoPtr_section8, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Sections.NativeFieldInfoPtr_section8, (void*)(&value));
				}
			}

			// Token: 0x04000C24 RID: 3108
			private static readonly IntPtr NativeFieldInfoPtr_section1;

			// Token: 0x04000C25 RID: 3109
			private static readonly IntPtr NativeFieldInfoPtr_section2;

			// Token: 0x04000C26 RID: 3110
			private static readonly IntPtr NativeFieldInfoPtr_section3;

			// Token: 0x04000C27 RID: 3111
			private static readonly IntPtr NativeFieldInfoPtr_section4;

			// Token: 0x04000C28 RID: 3112
			private static readonly IntPtr NativeFieldInfoPtr_section5;

			// Token: 0x04000C29 RID: 3113
			private static readonly IntPtr NativeFieldInfoPtr_section6;

			// Token: 0x04000C2A RID: 3114
			private static readonly IntPtr NativeFieldInfoPtr_section7;

			// Token: 0x04000C2B RID: 3115
			private static readonly IntPtr NativeFieldInfoPtr_section8;
		}

		// Token: 0x02000146 RID: 326
		public static class Priorities : Object
		{
			// Token: 0x0600105E RID: 4190 RVA: 0x00050E64 File Offset: 0x0004F064
			// Note: this type is marked as 'beforefieldinit'.
			static Priorities()
			{
				Il2CppClassPointerStore<CoreUtils.Priorities>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "Priorities");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUtils.Priorities>.NativeClassPtr);
				CoreUtils.Priorities.NativeFieldInfoPtr_assetsCreateShaderMenuPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Priorities>.NativeClassPtr, "assetsCreateShaderMenuPriority");
				CoreUtils.Priorities.NativeFieldInfoPtr_assetsCreateRenderingMenuPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Priorities>.NativeClassPtr, "assetsCreateRenderingMenuPriority");
				CoreUtils.Priorities.NativeFieldInfoPtr_editMenuPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Priorities>.NativeClassPtr, "editMenuPriority");
				CoreUtils.Priorities.NativeFieldInfoPtr_gameObjectMenuPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Priorities>.NativeClassPtr, "gameObjectMenuPriority");
				CoreUtils.Priorities.NativeFieldInfoPtr_srpLensFlareMenuPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.Priorities>.NativeClassPtr, "srpLensFlareMenuPriority");
			}

			// Token: 0x0600105F RID: 4191 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Priorities(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700049C RID: 1180
			// (get) Token: 0x06001060 RID: 4192 RVA: 0x00050EF4 File Offset: 0x0004F0F4
			// (set) Token: 0x06001061 RID: 4193 RVA: 0x00050F12 File Offset: 0x0004F112
			public unsafe static int assetsCreateShaderMenuPriority
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Priorities.NativeFieldInfoPtr_assetsCreateShaderMenuPriority, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Priorities.NativeFieldInfoPtr_assetsCreateShaderMenuPriority, (void*)(&value));
				}
			}

			// Token: 0x1700049D RID: 1181
			// (get) Token: 0x06001062 RID: 4194 RVA: 0x00050F24 File Offset: 0x0004F124
			// (set) Token: 0x06001063 RID: 4195 RVA: 0x00050F42 File Offset: 0x0004F142
			public unsafe static int assetsCreateRenderingMenuPriority
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Priorities.NativeFieldInfoPtr_assetsCreateRenderingMenuPriority, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Priorities.NativeFieldInfoPtr_assetsCreateRenderingMenuPriority, (void*)(&value));
				}
			}

			// Token: 0x1700049E RID: 1182
			// (get) Token: 0x06001064 RID: 4196 RVA: 0x00050F54 File Offset: 0x0004F154
			// (set) Token: 0x06001065 RID: 4197 RVA: 0x00050F72 File Offset: 0x0004F172
			public unsafe static int editMenuPriority
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Priorities.NativeFieldInfoPtr_editMenuPriority, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Priorities.NativeFieldInfoPtr_editMenuPriority, (void*)(&value));
				}
			}

			// Token: 0x1700049F RID: 1183
			// (get) Token: 0x06001066 RID: 4198 RVA: 0x00050F84 File Offset: 0x0004F184
			// (set) Token: 0x06001067 RID: 4199 RVA: 0x00050FA2 File Offset: 0x0004F1A2
			public unsafe static int gameObjectMenuPriority
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Priorities.NativeFieldInfoPtr_gameObjectMenuPriority, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Priorities.NativeFieldInfoPtr_gameObjectMenuPriority, (void*)(&value));
				}
			}

			// Token: 0x170004A0 RID: 1184
			// (get) Token: 0x06001068 RID: 4200 RVA: 0x00050FB4 File Offset: 0x0004F1B4
			// (set) Token: 0x06001069 RID: 4201 RVA: 0x00050FD2 File Offset: 0x0004F1D2
			public unsafe static int srpLensFlareMenuPriority
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.Priorities.NativeFieldInfoPtr_srpLensFlareMenuPriority, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.Priorities.NativeFieldInfoPtr_srpLensFlareMenuPriority, (void*)(&value));
				}
			}

			// Token: 0x04000C2C RID: 3116
			private static readonly IntPtr NativeFieldInfoPtr_assetsCreateShaderMenuPriority;

			// Token: 0x04000C2D RID: 3117
			private static readonly IntPtr NativeFieldInfoPtr_assetsCreateRenderingMenuPriority;

			// Token: 0x04000C2E RID: 3118
			private static readonly IntPtr NativeFieldInfoPtr_editMenuPriority;

			// Token: 0x04000C2F RID: 3119
			private static readonly IntPtr NativeFieldInfoPtr_gameObjectMenuPriority;

			// Token: 0x04000C30 RID: 3120
			private static readonly IntPtr NativeFieldInfoPtr_srpLensFlareMenuPriority;
		}

		// Token: 0x02000147 RID: 327
		[ObfuscatedName("UnityEngine.Rendering.CoreUtils/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique : Object
		{
			// Token: 0x0600106A RID: 4202 RVA: 0x00050FE4 File Offset: 0x0004F1E4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600106B RID: 4203 RVA: 0x00051030 File Offset: 0x0004F230
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935985, XrefRangeEnd = 935989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<Type> _GetAllAssemblyTypes_b__81_0(Assembly t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__GetAllAssemblyTypes_b__81_0_Internal_IEnumerable_1_Type_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
				}
			}

			// Token: 0x0600106C RID: 4204 RVA: 0x000510A0 File Offset: 0x0004F2A0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique()
			{
				Il2CppClassPointerStore<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr);
				CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, "<>9");
				CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9__81_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, "<>9__81_0");
				CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, 100665074);
				CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__GetAllAssemblyTypes_b__81_0_Internal_IEnumerable_1_Type_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, 100665075);
			}

			// Token: 0x0600106D RID: 4205 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004A1 RID: 1185
			// (get) Token: 0x0600106E RID: 4206 RVA: 0x0005111C File Offset: 0x0004F31C
			// (set) Token: 0x0600106F RID: 4207 RVA: 0x00051147 File Offset: 0x0004F347
			public unsafe static CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A2 RID: 1186
			// (get) Token: 0x06001070 RID: 4208 RVA: 0x0005115C File Offset: 0x0004F35C
			// (set) Token: 0x06001071 RID: 4209 RVA: 0x00051187 File Offset: 0x0004F387
			public unsafe static Func<Assembly, IEnumerable<Type>> __9__81_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9__81_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Assembly, IEnumerable<Type>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9__81_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C31 RID: 3121
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000C32 RID: 3122
			private static readonly IntPtr NativeFieldInfoPtr___9__81_0;

			// Token: 0x04000C33 RID: 3123
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000C34 RID: 3124
			private static readonly IntPtr NativeMethodInfoPtr__GetAllAssemblyTypes_b__81_0_Internal_IEnumerable_1_Type_Assembly_0;
		}

		// Token: 0x02000148 RID: 328
		[ObfuscatedName("UnityEngine.Rendering.CoreUtils/<>c__82`1")]
		[Serializable]
		public sealed class __c__82<T> : Object
		{
			// Token: 0x06001072 RID: 4210 RVA: 0x0005119C File Offset: 0x0004F39C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__82()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreUtils.__c__82<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.__c__82<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001073 RID: 4211 RVA: 0x000511E8 File Offset: 0x0004F3E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935989, XrefRangeEnd = 935994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetAllTypesDerivedFrom_b__82_0(Type t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUtils.__c__82<T>.NativeMethodInfoPtr__GetAllTypesDerivedFrom_b__82_0_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001074 RID: 4212 RVA: 0x00051250 File Offset: 0x0004F450
			// Note: this type is marked as 'beforefieldinit'.
			static __c__82()
			{
				Il2CppClassPointerStore<CoreUtils.__c__82<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUtils>.NativeClassPtr, "<>c__82`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUtils.__c__82<T>>.NativeClassPtr);
				CoreUtils.__c__82<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.__c__82<T>>.NativeClassPtr, "<>9");
				CoreUtils.__c__82<T>.NativeFieldInfoPtr___9__82_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUtils.__c__82<T>>.NativeClassPtr, "<>9__82_0");
				CoreUtils.__c__82<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils.__c__82<T>>.NativeClassPtr, 100665077);
				CoreUtils.__c__82<T>.NativeMethodInfoPtr__GetAllTypesDerivedFrom_b__82_0_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUtils.__c__82<T>>.NativeClassPtr, 100665078);
			}

			// Token: 0x06001075 RID: 4213 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public __c__82(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004A3 RID: 1187
			// (get) Token: 0x06001076 RID: 4214 RVA: 0x00051308 File Offset: 0x0004F508
			// (set) Token: 0x06001077 RID: 4215 RVA: 0x00051333 File Offset: 0x0004F533
			public unsafe static CoreUtils.__c__82<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.__c__82<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreUtils.__c__82<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.__c__82<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A4 RID: 1188
			// (get) Token: 0x06001078 RID: 4216 RVA: 0x00051348 File Offset: 0x0004F548
			// (set) Token: 0x06001079 RID: 4217 RVA: 0x00051373 File Offset: 0x0004F573
			public unsafe static Func<Type, bool> __9__82_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CoreUtils.__c__82<T>.NativeFieldInfoPtr___9__82_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CoreUtils.__c__82<T>.NativeFieldInfoPtr___9__82_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C35 RID: 3125
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000C36 RID: 3126
			private static readonly IntPtr NativeFieldInfoPtr___9__82_0;

			// Token: 0x04000C37 RID: 3127
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000C38 RID: 3128
			private static readonly IntPtr NativeMethodInfoPtr__GetAllTypesDerivedFrom_b__82_0_Internal_Boolean_Type_0;
		}

		// Token: 0x02000149 RID: 329
		private sealed class MethodInfoStoreGeneric_HasFlag_Public_Static_Boolean_T_T_0<T>
		{
			// Token: 0x04000C39 RID: 3129
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUtils.NativeMethodInfoPtr_HasFlag_Public_Static_Boolean_T_T_0, Il2CppClassPointerStore<CoreUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014A RID: 330
		private sealed class MethodInfoStoreGeneric_Swap_Public_Static_Void_byref_T_byref_T_0<T>
		{
			// Token: 0x04000C3A RID: 3130
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUtils.NativeMethodInfoPtr_Swap_Public_Static_Void_byref_T_byref_T_0, Il2CppClassPointerStore<CoreUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014B RID: 331
		private sealed class MethodInfoStoreGeneric_GetAllTypesDerivedFrom_Public_Static_IEnumerable_1_Type_0<T>
		{
			// Token: 0x04000C3B RID: 3131
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUtils.NativeMethodInfoPtr_GetAllTypesDerivedFrom_Public_Static_IEnumerable_1_Type_0, Il2CppClassPointerStore<CoreUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014C RID: 332
		private sealed class MethodInfoStoreGeneric_GetLastEnumValue_Public_Static_T_0<T>
		{
			// Token: 0x04000C3C RID: 3132
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUtils.NativeMethodInfoPtr_GetLastEnumValue_Public_Static_T_0, Il2CppClassPointerStore<CoreUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
