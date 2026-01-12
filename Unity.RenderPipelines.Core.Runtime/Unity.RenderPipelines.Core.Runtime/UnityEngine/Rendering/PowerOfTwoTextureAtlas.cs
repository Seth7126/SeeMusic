using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	// Token: 0x02000120 RID: 288
	public class PowerOfTwoTextureAtlas : Texture2DAtlas
	{
		// Token: 0x06000D50 RID: 3408 RVA: 0x0003EBBC File Offset: 0x0003CDBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 932386, RefRangeEnd = 932387, XrefRangeStart = 932375, XrefRangeEnd = 932386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PowerOfTwoTextureAtlas(int size, int mipPadding, GraphicsFormat format, FilterMode filterMode = FilterMode.Point, string name = "", bool useMipMap = true)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipPadding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filterMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useMipMap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_GraphicsFormat_FilterMode_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0003EC80 File Offset: 0x0003CE80
		public unsafe int mipPadding
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_get_mipPadding_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0003ECD0 File Offset: 0x0003CED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932387, XrefRangeEnd = 932388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTexturePadding()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetTexturePadding_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x0003ED20 File Offset: 0x0003CF20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932388, XrefRangeEnd = 932393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector4 GetPayloadScaleOffset(Texture texture, [In] ref Vector4 scaleOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetPayloadScaleOffset_Public_Vector4_Texture_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0003ED9C File Offset: 0x0003CF9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 932393, RefRangeEnd = 932394, XrefRangeStart = 932393, XrefRangeEnd = 932393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetPayloadScaleOffset([In] ref Vector2 textureSize, [In] ref Vector2 paddingSize, [In] ref Vector4 scaleOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &textureSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &paddingSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetPayloadScaleOffset_Public_Static_Vector4_byref_Vector2_byref_Vector2_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0003EE18 File Offset: 0x0003D018
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 932422, RefRangeEnd = 932426, XrefRangeStart = 932394, XrefRangeEnd = 932422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, PowerOfTwoTextureAtlas.BlitType blitType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceScaleOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_Blit2DTexture_Private_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_BlitType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0003EED8 File Offset: 0x0003D0D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932426, XrefRangeEnd = 932432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceScaleOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideInstanceID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitTexture_Public_Virtual_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0003EFA0 File Offset: 0x0003D1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932432, XrefRangeEnd = 932438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceScaleOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideInstanceID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitTextureMultiply_Public_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0003F060 File Offset: 0x0003D260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932438, XrefRangeEnd = 932444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceScaleOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideInstanceID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitOctahedralTexture_Public_Virtual_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0003F128 File Offset: 0x0003D328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932444, XrefRangeEnd = 932450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceScaleOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideInstanceID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitOctahedralTextureMultiply_Public_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0003F1E8 File Offset: 0x0003D3E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932450, XrefRangeEnd = 932452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TextureSizeToPowerOfTwo(Texture texture, ref int width, ref int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_TextureSizeToPowerOfTwo_Private_Void_Texture_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0003F26C File Offset: 0x0003D46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932452, XrefRangeEnd = 932454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetPowerOfTwoTextureSize(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetPowerOfTwoTextureSize_Private_Vector2_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0003F2D4 File Offset: 0x0003D4D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932454, XrefRangeEnd = 932462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideInstanceID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PowerOfTwoTextureAtlas.NativeMethodInfoPtr_AllocateTexture_Public_Virtual_Boolean_CommandBuffer_byref_Vector4_Texture_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0003F3AC File Offset: 0x0003D5AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932462, XrefRangeEnd = 932466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetRequestedTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ResetRequestedTexture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0003F3F0 File Offset: 0x0003D5F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932466, XrefRangeEnd = 932468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReserveSpace(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0003F458 File Offset: 0x0003D658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932468, XrefRangeEnd = 932471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReserveSpace(Texture texture, int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0003F4E8 File Offset: 0x0003D6E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932471, XrefRangeEnd = 932475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReserveSpace(Texture textureA, Texture textureB, int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textureA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureB);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_Texture_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0003F590 File Offset: 0x0003D790
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 932486, RefRangeEnd = 932489, XrefRangeStart = 932475, XrefRangeEnd = 932486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReserveSpace(int id, int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Private_Boolean_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0003F618 File Offset: 0x0003D818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932489, XrefRangeEnd = 932552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RelayoutEntries()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_RelayoutEntries_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0003F668 File Offset: 0x0003D868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932552, XrefRangeEnd = 932557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetApproxCacheSizeInByte(int nbElement, int resolution, bool hasMipmap, GraphicsFormat format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nbElement;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolution;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasMipmap;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetApproxCacheSizeInByte_Public_Static_Int64_Int32_Int32_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0003F6F4 File Offset: 0x0003D8F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932557, XrefRangeEnd = 932568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMaxCacheSizeForWeightInByte(int weight, bool hasMipmap, GraphicsFormat format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref weight;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasMipmap;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetMaxCacheSizeForWeightInByte_Public_Static_Int32_Int32_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0003F770 File Offset: 0x0003D970
		// Note: this type is marked as 'beforefieldinit'.
		static PowerOfTwoTextureAtlas()
		{
			Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "PowerOfTwoTextureAtlas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr);
			PowerOfTwoTextureAtlas.NativeFieldInfoPtr_m_MipPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, "m_MipPadding");
			PowerOfTwoTextureAtlas.NativeFieldInfoPtr_k_MipmapFactorApprox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, "k_MipmapFactorApprox");
			PowerOfTwoTextureAtlas.NativeFieldInfoPtr_m_RequestedTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, "m_RequestedTextures");
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_GraphicsFormat_FilterMode_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664620);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_get_mipPadding_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664621);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetTexturePadding_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664622);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetPayloadScaleOffset_Public_Vector4_Texture_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664623);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetPayloadScaleOffset_Public_Static_Vector4_byref_Vector2_byref_Vector2_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664624);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_Blit2DTexture_Private_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_BlitType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664625);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitTexture_Public_Virtual_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664626);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitTextureMultiply_Public_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664627);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitOctahedralTexture_Public_Virtual_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664628);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_BlitOctahedralTextureMultiply_Public_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664629);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_TextureSizeToPowerOfTwo_Private_Void_Texture_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664630);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetPowerOfTwoTextureSize_Private_Vector2_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664631);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_AllocateTexture_Public_Virtual_Boolean_CommandBuffer_byref_Vector4_Texture_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664632);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ResetRequestedTexture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664633);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664634);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664635);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_Texture_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664636);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_ReserveSpace_Private_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664637);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_RelayoutEntries_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664638);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetApproxCacheSizeInByte_Public_Static_Int64_Int32_Int32_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664639);
			PowerOfTwoTextureAtlas.NativeMethodInfoPtr_GetMaxCacheSizeForWeightInByte_Public_Static_Int32_Int32_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, 100664640);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0003F980 File Offset: 0x0003DB80
		public PowerOfTwoTextureAtlas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x0003F98C File Offset: 0x0003DB8C
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x0003F9B4 File Offset: 0x0003DBB4
		public unsafe int m_MipPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PowerOfTwoTextureAtlas.NativeFieldInfoPtr_m_MipPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PowerOfTwoTextureAtlas.NativeFieldInfoPtr_m_MipPadding)) = value;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0003F9D8 File Offset: 0x0003DBD8
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x0003F9F6 File Offset: 0x0003DBF6
		public unsafe static float k_MipmapFactorApprox
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(PowerOfTwoTextureAtlas.NativeFieldInfoPtr_k_MipmapFactorApprox, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PowerOfTwoTextureAtlas.NativeFieldInfoPtr_k_MipmapFactorApprox, (void*)(&value));
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0003FA08 File Offset: 0x0003DC08
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x0003FA3C File Offset: 0x0003DC3C
		public unsafe Dictionary<int, Vector2Int> m_RequestedTextures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PowerOfTwoTextureAtlas.NativeFieldInfoPtr_m_RequestedTextures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Vector2Int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PowerOfTwoTextureAtlas.NativeFieldInfoPtr_m_RequestedTextures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeFieldInfoPtr_m_MipPadding;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeFieldInfoPtr_k_MipmapFactorApprox;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeFieldInfoPtr_m_RequestedTextures;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_GraphicsFormat_FilterMode_String_Boolean_0;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeMethodInfoPtr_get_mipPadding_Public_get_Int32_0;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeMethodInfoPtr_GetTexturePadding_Private_Int32_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeMethodInfoPtr_GetPayloadScaleOffset_Public_Vector4_Texture_byref_Vector4_0;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeMethodInfoPtr_GetPayloadScaleOffset_Public_Static_Vector4_byref_Vector2_byref_Vector2_byref_Vector4_0;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeMethodInfoPtr_Blit2DTexture_Private_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_BlitType_0;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeMethodInfoPtr_BlitTexture_Public_Virtual_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeMethodInfoPtr_BlitTextureMultiply_Public_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeMethodInfoPtr_BlitOctahedralTexture_Public_Virtual_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0;

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeMethodInfoPtr_BlitOctahedralTextureMultiply_Public_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeMethodInfoPtr_TextureSizeToPowerOfTwo_Private_Void_Texture_byref_Int32_byref_Int32_0;

		// Token: 0x040009BB RID: 2491
		private static readonly IntPtr NativeMethodInfoPtr_GetPowerOfTwoTextureSize_Private_Vector2_Texture_0;

		// Token: 0x040009BC RID: 2492
		private static readonly IntPtr NativeMethodInfoPtr_AllocateTexture_Public_Virtual_Boolean_CommandBuffer_byref_Vector4_Texture_Int32_Int32_Int32_0;

		// Token: 0x040009BD RID: 2493
		private static readonly IntPtr NativeMethodInfoPtr_ResetRequestedTexture_Public_Void_0;

		// Token: 0x040009BE RID: 2494
		private static readonly IntPtr NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_0;

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_Int32_Int32_0;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeMethodInfoPtr_ReserveSpace_Public_Boolean_Texture_Texture_Int32_Int32_0;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeMethodInfoPtr_ReserveSpace_Private_Boolean_Int32_Int32_Int32_0;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeMethodInfoPtr_RelayoutEntries_Public_Boolean_0;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeMethodInfoPtr_GetApproxCacheSizeInByte_Public_Static_Int64_Int32_Int32_Boolean_GraphicsFormat_0;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxCacheSizeForWeightInByte_Public_Static_Int32_Int32_Boolean_GraphicsFormat_0;

		// Token: 0x02000121 RID: 289
		public new enum BlitType
		{
			// Token: 0x040009C6 RID: 2502
			Padding,
			// Token: 0x040009C7 RID: 2503
			PaddingMultiply,
			// Token: 0x040009C8 RID: 2504
			OctahedralPadding,
			// Token: 0x040009C9 RID: 2505
			OctahedralPaddingMultiply
		}

		// Token: 0x02000122 RID: 290
		[ObfuscatedName("UnityEngine.Rendering.PowerOfTwoTextureAtlas/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique : Object
		{
			// Token: 0x06000D6D RID: 3437 RVA: 0x0003FA64 File Offset: 0x0003DC64
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D6E RID: 3438 RVA: 0x0003FAB0 File Offset: 0x0003DCB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932370, XrefRangeEnd = 932375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _RelayoutEntries_b__23_0(ValueTuple<int, Vector2Int> c1, ValueTuple<int, Vector2Int> c2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeMethodInfoPtr__RelayoutEntries_b__23_0_Internal_Int32_ValueTuple_2_Int32_Vector2Int_ValueTuple_2_Int32_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D6F RID: 3439 RVA: 0x0003FB30 File Offset: 0x0003DD30
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique()
			{
				Il2CppClassPointerStore<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PowerOfTwoTextureAtlas>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>.NativeClassPtr);
				PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>.NativeClassPtr, "<>9");
				PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeFieldInfoPtr___9__23_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>.NativeClassPtr, "<>9__23_0");
				PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>.NativeClassPtr, 100664642);
				PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeMethodInfoPtr__RelayoutEntries_b__23_0_Internal_Int32_ValueTuple_2_Int32_Vector2Int_ValueTuple_2_Int32_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>.NativeClassPtr, 100664643);
			}

			// Token: 0x06000D70 RID: 3440 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003D9 RID: 985
			// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0003FBAC File Offset: 0x0003DDAC
			// (set) Token: 0x06000D72 RID: 3442 RVA: 0x0003FBD7 File Offset: 0x0003DDD7
			public unsafe static PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003DA RID: 986
			// (get) Token: 0x06000D73 RID: 3443 RVA: 0x0003FBEC File Offset: 0x0003DDEC
			// (set) Token: 0x06000D74 RID: 3444 RVA: 0x0003FC17 File Offset: 0x0003DE17
			public unsafe static Comparison<ValueTuple<int, Vector2Int>> __9__23_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeFieldInfoPtr___9__23_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<ValueTuple<int, Vector2Int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PowerOfTwoTextureAtlas.ObjectCompilerGeneratedNPrivateSealedObCo1Va2InVeUnique.NativeFieldInfoPtr___9__23_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040009CA RID: 2506
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040009CB RID: 2507
			private static readonly IntPtr NativeFieldInfoPtr___9__23_0;

			// Token: 0x040009CC RID: 2508
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040009CD RID: 2509
			private static readonly IntPtr NativeMethodInfoPtr__RelayoutEntries_b__23_0_Internal_Int32_ValueTuple_2_Int32_Vector2Int_ValueTuple_2_Int32_Vector2Int_0;
		}
	}
}
