using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	// Token: 0x0200012C RID: 300
	public class Texture2DAtlas : Object
	{
		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x00043E90 File Offset: 0x00042090
		public unsafe static int maxMipLevelPadding
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933324, XrefRangeEnd = 933328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_get_maxMipLevelPadding_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x00043ED4 File Offset: 0x000420D4
		public unsafe RTHandle AtlasTexture
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_get_AtlasTexture_Public_get_RTHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00043F2C File Offset: 0x0004212C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 933366, RefRangeEnd = 933368, XrefRangeStart = 933328, XrefRangeEnd = 933366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture2DAtlas(int width, int height, GraphicsFormat format, FilterMode filterMode = FilterMode.Point, bool powerOfTwoPadding = false, string name = "", bool useMipMap = true)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filterMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref powerOfTwoPadding;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useMipMap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_GraphicsFormat_FilterMode_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00044000 File Offset: 0x00042200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933373, RefRangeEnd = 933374, XrefRangeStart = 933368, XrefRangeEnd = 933373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00044044 File Offset: 0x00042244
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 933382, RefRangeEnd = 933386, XrefRangeStart = 933374, XrefRangeEnd = 933382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetAllocator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_ResetAllocator_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x00044088 File Offset: 0x00042288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933386, XrefRangeEnd = 933403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearTarget(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_ClearTarget_Public_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000440E4 File Offset: 0x000422E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 933411, RefRangeEnd = 933415, XrefRangeStart = 933403, XrefRangeEnd = 933411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTextureMipmapCount(int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_GetTextureMipmapCount_FamAndAssem_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0004415C File Offset: 0x0004235C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 933419, RefRangeEnd = 933425, XrefRangeStart = 933415, XrefRangeEnd = 933419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Is2D(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_Is2D_FamAndAssem_Boolean_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x000441C4 File Offset: 0x000423C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 933440, RefRangeEnd = 933442, XrefRangeStart = 933425, XrefRangeEnd = 933440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSingleChannelBlit(Texture source, Texture destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_IsSingleChannelBlit_FamAndAssem_Boolean_Texture_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x00044244 File Offset: 0x00042444
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 933462, RefRangeEnd = 933464, XrefRangeStart = 933442, XrefRangeEnd = 933462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, Texture2DAtlas.BlitType blitType)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_Blit2DTexture_Private_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_BlitType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x00044304 File Offset: 0x00042504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933464, XrefRangeEnd = 933468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkGPUTextureValid(int instanceId, bool mipAreValid = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipAreValid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_MarkGPUTextureValid_FamAndAssem_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0004436C File Offset: 0x0004256C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933468, XrefRangeEnd = 933472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkGPUTextureInvalid(int instanceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_MarkGPUTextureInvalid_FamAndAssem_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x000443C0 File Offset: 0x000425C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933472, XrefRangeEnd = 933486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_BlitTexture_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00044488 File Offset: 0x00042688
		[CallerCount(0)]
		public unsafe virtual void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_BlitOctahedralTexture_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x00044550 File Offset: 0x00042750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933486, XrefRangeEnd = 933499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void BlitCubeTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, bool blitMips = true, int overrideInstanceID = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideInstanceID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_BlitCubeTexture2D_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00044608 File Offset: 0x00042808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933516, RefRangeEnd = 933517, XrefRangeStart = 933499, XrefRangeEnd = 933516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID = -1)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_AllocateTexture_Public_Virtual_New_Boolean_CommandBuffer_byref_Vector4_Texture_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000446E0 File Offset: 0x000428E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933517, XrefRangeEnd = 933519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AllocateTextureWithoutBlit(Texture texture, int width, int height, ref Vector4 scaleOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_AllocateTextureWithoutBlit_Public_Boolean_Texture_Int32_Int32_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00044784 File Offset: 0x00042984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933519, XrefRangeEnd = 933535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool AllocateTextureWithoutBlit(int instanceId, int width, int height, ref Vector4 scaleOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_AllocateTextureWithoutBlit_Public_Virtual_New_Boolean_Int32_Int32_Int32_byref_Vector4_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0004482C File Offset: 0x00042A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933535, XrefRangeEnd = 933540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTextureHash(Texture textureA, Texture textureB)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textureA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_GetTextureHash_FamAndAssem_Int32_Texture_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000448AC File Offset: 0x00042AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933540, XrefRangeEnd = 933542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTextureID(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_GetTextureID_Public_Int32_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00044914 File Offset: 0x00042B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933542, XrefRangeEnd = 933544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTextureID(Texture textureA, Texture textureB)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textureA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_GetTextureID_Public_Int32_Texture_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00044994 File Offset: 0x00042B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933544, XrefRangeEnd = 933548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCached(out Vector4 scaleOffset, Texture textureA, Texture textureB)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &scaleOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureA);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Texture_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x00044A28 File Offset: 0x00042C28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 933551, RefRangeEnd = 933553, XrefRangeStart = 933548, XrefRangeEnd = 933551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCached(out Vector4 scaleOffset, Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &scaleOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00044AA4 File Offset: 0x00042CA4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 933556, RefRangeEnd = 933560, XrefRangeStart = 933553, XrefRangeEnd = 933556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCached(out Vector4 scaleOffset, int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &scaleOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x00044B1C File Offset: 0x00042D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933560, XrefRangeEnd = 933563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int GetCachedTextureSize(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_GetCachedTextureSize_Internal_Vector2Int_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00044B80 File Offset: 0x00042D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933563, XrefRangeEnd = 933581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool NeedsUpdate(Texture texture, bool needMips = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needMips;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_NeedsUpdate_Public_Virtual_New_Boolean_Texture_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x00044C08 File Offset: 0x00042E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933581, XrefRangeEnd = 933608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool NeedsUpdate(Texture textureA, Texture textureB, bool needMips = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textureA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureB);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needMips;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_NeedsUpdate_Public_Virtual_New_Boolean_Texture_Texture_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x00044CA8 File Offset: 0x00042EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933608, XrefRangeEnd = 933610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool AddTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_AddTexture_Public_Virtual_New_Boolean_CommandBuffer_byref_Vector4_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00044D48 File Offset: 0x00042F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933610, XrefRangeEnd = 933612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UpdateTexture(CommandBuffer cmd, Texture oldTexture, Texture newTexture, ref Vector4 scaleOffset, Vector4 sourceScaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldTexture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newTexture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceScaleOffset;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateIfNeeded;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_UpdateTexture_Public_Virtual_New_Boolean_CommandBuffer_Texture_Texture_byref_Vector4_Vector4_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00044E38 File Offset: 0x00043038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933612, XrefRangeEnd = 933616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UpdateTexture(CommandBuffer cmd, Texture texture, ref Vector4 scaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateIfNeeded;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitMips;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture2DAtlas.NativeMethodInfoPtr_UpdateTexture_Public_Virtual_New_Boolean_CommandBuffer_Texture_byref_Vector4_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x00044EFC File Offset: 0x000430FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933616, XrefRangeEnd = 933626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EnsureTextureSlot(out bool isUploadNeeded, ref Vector4 scaleBias, int key, int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &isUploadNeeded;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleBias;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlas.NativeMethodInfoPtr_EnsureTextureSlot_Internal_Boolean_byref_Boolean_byref_Vector4_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00044FAC File Offset: 0x000431AC
		// Note: this type is marked as 'beforefieldinit'.
		static Texture2DAtlas()
		{
			Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "Texture2DAtlas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr);
			Texture2DAtlas.NativeFieldInfoPtr_kGPUTexInvalid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "kGPUTexInvalid");
			Texture2DAtlas.NativeFieldInfoPtr_kGPUTexValidMip0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "kGPUTexValidMip0");
			Texture2DAtlas.NativeFieldInfoPtr_kGPUTexValidMipAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "kGPUTexValidMipAll");
			Texture2DAtlas.NativeFieldInfoPtr_m_AtlasTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_AtlasTexture");
			Texture2DAtlas.NativeFieldInfoPtr_m_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_Width");
			Texture2DAtlas.NativeFieldInfoPtr_m_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_Height");
			Texture2DAtlas.NativeFieldInfoPtr_m_Format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_Format");
			Texture2DAtlas.NativeFieldInfoPtr_m_UseMipMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_UseMipMaps");
			Texture2DAtlas.NativeFieldInfoPtr_m_IsAtlasTextureOwner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_IsAtlasTextureOwner");
			Texture2DAtlas.NativeFieldInfoPtr_m_AtlasAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_AtlasAllocator");
			Texture2DAtlas.NativeFieldInfoPtr_m_AllocationCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_AllocationCache");
			Texture2DAtlas.NativeFieldInfoPtr_m_IsGPUTextureUpToDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_IsGPUTextureUpToDate");
			Texture2DAtlas.NativeFieldInfoPtr_m_TextureHashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "m_TextureHashes");
			Texture2DAtlas.NativeFieldInfoPtr_fullScaleOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "fullScaleOffset");
			Texture2DAtlas.NativeFieldInfoPtr_s_MaxMipLevelPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, "s_MaxMipLevelPadding");
			Texture2DAtlas.NativeMethodInfoPtr_get_maxMipLevelPadding_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664732);
			Texture2DAtlas.NativeMethodInfoPtr_get_AtlasTexture_Public_get_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664733);
			Texture2DAtlas.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_GraphicsFormat_FilterMode_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664734);
			Texture2DAtlas.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664735);
			Texture2DAtlas.NativeMethodInfoPtr_ResetAllocator_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664736);
			Texture2DAtlas.NativeMethodInfoPtr_ClearTarget_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664737);
			Texture2DAtlas.NativeMethodInfoPtr_GetTextureMipmapCount_FamAndAssem_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664738);
			Texture2DAtlas.NativeMethodInfoPtr_Is2D_FamAndAssem_Boolean_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664739);
			Texture2DAtlas.NativeMethodInfoPtr_IsSingleChannelBlit_FamAndAssem_Boolean_Texture_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664740);
			Texture2DAtlas.NativeMethodInfoPtr_Blit2DTexture_Private_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_BlitType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664741);
			Texture2DAtlas.NativeMethodInfoPtr_MarkGPUTextureValid_FamAndAssem_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664742);
			Texture2DAtlas.NativeMethodInfoPtr_MarkGPUTextureInvalid_FamAndAssem_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664743);
			Texture2DAtlas.NativeMethodInfoPtr_BlitTexture_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664744);
			Texture2DAtlas.NativeMethodInfoPtr_BlitOctahedralTexture_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664745);
			Texture2DAtlas.NativeMethodInfoPtr_BlitCubeTexture2D_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664746);
			Texture2DAtlas.NativeMethodInfoPtr_AllocateTexture_Public_Virtual_New_Boolean_CommandBuffer_byref_Vector4_Texture_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664747);
			Texture2DAtlas.NativeMethodInfoPtr_AllocateTextureWithoutBlit_Public_Boolean_Texture_Int32_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664748);
			Texture2DAtlas.NativeMethodInfoPtr_AllocateTextureWithoutBlit_Public_Virtual_New_Boolean_Int32_Int32_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664749);
			Texture2DAtlas.NativeMethodInfoPtr_GetTextureHash_FamAndAssem_Int32_Texture_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664750);
			Texture2DAtlas.NativeMethodInfoPtr_GetTextureID_Public_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664751);
			Texture2DAtlas.NativeMethodInfoPtr_GetTextureID_Public_Int32_Texture_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664752);
			Texture2DAtlas.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Texture_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664753);
			Texture2DAtlas.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664754);
			Texture2DAtlas.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664755);
			Texture2DAtlas.NativeMethodInfoPtr_GetCachedTextureSize_Internal_Vector2Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664756);
			Texture2DAtlas.NativeMethodInfoPtr_NeedsUpdate_Public_Virtual_New_Boolean_Texture_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664757);
			Texture2DAtlas.NativeMethodInfoPtr_NeedsUpdate_Public_Virtual_New_Boolean_Texture_Texture_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664758);
			Texture2DAtlas.NativeMethodInfoPtr_AddTexture_Public_Virtual_New_Boolean_CommandBuffer_byref_Vector4_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664759);
			Texture2DAtlas.NativeMethodInfoPtr_UpdateTexture_Public_Virtual_New_Boolean_CommandBuffer_Texture_Texture_byref_Vector4_Vector4_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664760);
			Texture2DAtlas.NativeMethodInfoPtr_UpdateTexture_Public_Virtual_New_Boolean_CommandBuffer_Texture_byref_Vector4_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664761);
			Texture2DAtlas.NativeMethodInfoPtr_EnsureTextureSlot_Internal_Boolean_byref_Boolean_byref_Vector4_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlas>.NativeClassPtr, 100664762);
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public Texture2DAtlas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00045374 File Offset: 0x00043574
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x00045392 File Offset: 0x00043592
		public unsafe static int kGPUTexInvalid
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Texture2DAtlas.NativeFieldInfoPtr_kGPUTexInvalid, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Texture2DAtlas.NativeFieldInfoPtr_kGPUTexInvalid, (void*)(&value));
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000453A4 File Offset: 0x000435A4
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x000453C2 File Offset: 0x000435C2
		public unsafe static int kGPUTexValidMip0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Texture2DAtlas.NativeFieldInfoPtr_kGPUTexValidMip0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Texture2DAtlas.NativeFieldInfoPtr_kGPUTexValidMip0, (void*)(&value));
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x000453D4 File Offset: 0x000435D4
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x000453F2 File Offset: 0x000435F2
		public unsafe static int kGPUTexValidMipAll
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Texture2DAtlas.NativeFieldInfoPtr_kGPUTexValidMipAll, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Texture2DAtlas.NativeFieldInfoPtr_kGPUTexValidMipAll, (void*)(&value));
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00045404 File Offset: 0x00043604
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x00045438 File Offset: 0x00043638
		public unsafe RTHandle m_AtlasTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_AtlasTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_AtlasTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00045460 File Offset: 0x00043660
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00045488 File Offset: 0x00043688
		public unsafe int m_Width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_Width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_Width)) = value;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x000454AC File Offset: 0x000436AC
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x000454D4 File Offset: 0x000436D4
		public unsafe int m_Height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_Height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_Height)) = value;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x000454F8 File Offset: 0x000436F8
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00045520 File Offset: 0x00043720
		public unsafe GraphicsFormat m_Format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_Format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_Format)) = value;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00045544 File Offset: 0x00043744
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x0004556C File Offset: 0x0004376C
		public unsafe bool m_UseMipMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_UseMipMaps);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_UseMipMaps)) = value;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00045590 File Offset: 0x00043790
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x000455B8 File Offset: 0x000437B8
		public unsafe bool m_IsAtlasTextureOwner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_IsAtlasTextureOwner);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_IsAtlasTextureOwner)) = value;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x000455DC File Offset: 0x000437DC
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x00045610 File Offset: 0x00043810
		public unsafe AtlasAllocator m_AtlasAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_AtlasAllocator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasAllocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_AtlasAllocator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00045638 File Offset: 0x00043838
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x0004566C File Offset: 0x0004386C
		public unsafe Dictionary<int, ValueTuple<Vector4, Vector2Int>> m_AllocationCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_AllocationCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ValueTuple<Vector4, Vector2Int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_AllocationCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x00045694 File Offset: 0x00043894
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x000456C8 File Offset: 0x000438C8
		public unsafe Dictionary<int, int> m_IsGPUTextureUpToDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_IsGPUTextureUpToDate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_IsGPUTextureUpToDate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x000456F0 File Offset: 0x000438F0
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x00045724 File Offset: 0x00043924
		public unsafe Dictionary<int, int> m_TextureHashes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_TextureHashes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlas.NativeFieldInfoPtr_m_TextureHashes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0004574C File Offset: 0x0004394C
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x0004576A File Offset: 0x0004396A
		public unsafe static Vector4 fullScaleOffset
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(Texture2DAtlas.NativeFieldInfoPtr_fullScaleOffset, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Texture2DAtlas.NativeFieldInfoPtr_fullScaleOffset, (void*)(&value));
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0004577C File Offset: 0x0004397C
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x0004579A File Offset: 0x0004399A
		public unsafe static int s_MaxMipLevelPadding
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Texture2DAtlas.NativeFieldInfoPtr_s_MaxMipLevelPadding, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Texture2DAtlas.NativeFieldInfoPtr_s_MaxMipLevelPadding, (void*)(&value));
			}
		}

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeFieldInfoPtr_kGPUTexInvalid;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeFieldInfoPtr_kGPUTexValidMip0;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeFieldInfoPtr_kGPUTexValidMipAll;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeFieldInfoPtr_m_AtlasTexture;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeFieldInfoPtr_m_Width;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeFieldInfoPtr_m_Height;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeFieldInfoPtr_m_Format;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeFieldInfoPtr_m_UseMipMaps;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeFieldInfoPtr_m_IsAtlasTextureOwner;

		// Token: 0x04000A5B RID: 2651
		private static readonly IntPtr NativeFieldInfoPtr_m_AtlasAllocator;

		// Token: 0x04000A5C RID: 2652
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocationCache;

		// Token: 0x04000A5D RID: 2653
		private static readonly IntPtr NativeFieldInfoPtr_m_IsGPUTextureUpToDate;

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeFieldInfoPtr_m_TextureHashes;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeFieldInfoPtr_fullScaleOffset;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeFieldInfoPtr_s_MaxMipLevelPadding;

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeMethodInfoPtr_get_maxMipLevelPadding_Public_Static_get_Int32_0;

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeMethodInfoPtr_get_AtlasTexture_Public_get_RTHandle_0;

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_GraphicsFormat_FilterMode_Boolean_String_Boolean_0;

		// Token: 0x04000A64 RID: 2660
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04000A65 RID: 2661
		private static readonly IntPtr NativeMethodInfoPtr_ResetAllocator_Public_Void_0;

		// Token: 0x04000A66 RID: 2662
		private static readonly IntPtr NativeMethodInfoPtr_ClearTarget_Public_Void_CommandBuffer_0;

		// Token: 0x04000A67 RID: 2663
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureMipmapCount_FamAndAssem_Int32_Int32_Int32_0;

		// Token: 0x04000A68 RID: 2664
		private static readonly IntPtr NativeMethodInfoPtr_Is2D_FamAndAssem_Boolean_Texture_0;

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeMethodInfoPtr_IsSingleChannelBlit_FamAndAssem_Boolean_Texture_Texture_0;

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeMethodInfoPtr_Blit2DTexture_Private_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_BlitType_0;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeMethodInfoPtr_MarkGPUTextureValid_FamAndAssem_Void_Int32_Boolean_0;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeMethodInfoPtr_MarkGPUTextureInvalid_FamAndAssem_Void_Int32_0;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeMethodInfoPtr_BlitTexture_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeMethodInfoPtr_BlitOctahedralTexture_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Vector4_Boolean_Int32_0;

		// Token: 0x04000A6F RID: 2671
		private static readonly IntPtr NativeMethodInfoPtr_BlitCubeTexture2D_Public_Virtual_New_Void_CommandBuffer_Vector4_Texture_Boolean_Int32_0;

		// Token: 0x04000A70 RID: 2672
		private static readonly IntPtr NativeMethodInfoPtr_AllocateTexture_Public_Virtual_New_Boolean_CommandBuffer_byref_Vector4_Texture_Int32_Int32_Int32_0;

		// Token: 0x04000A71 RID: 2673
		private static readonly IntPtr NativeMethodInfoPtr_AllocateTextureWithoutBlit_Public_Boolean_Texture_Int32_Int32_byref_Vector4_0;

		// Token: 0x04000A72 RID: 2674
		private static readonly IntPtr NativeMethodInfoPtr_AllocateTextureWithoutBlit_Public_Virtual_New_Boolean_Int32_Int32_Int32_byref_Vector4_0;

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureHash_FamAndAssem_Int32_Texture_Texture_0;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureID_Public_Int32_Texture_0;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureID_Public_Int32_Texture_Texture_0;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Texture_Texture_0;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Texture_0;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Int32_0;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedTextureSize_Internal_Vector2Int_Int32_0;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeMethodInfoPtr_NeedsUpdate_Public_Virtual_New_Boolean_Texture_Boolean_0;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeMethodInfoPtr_NeedsUpdate_Public_Virtual_New_Boolean_Texture_Texture_Boolean_0;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeMethodInfoPtr_AddTexture_Public_Virtual_New_Boolean_CommandBuffer_byref_Vector4_Texture_0;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Public_Virtual_New_Boolean_CommandBuffer_Texture_Texture_byref_Vector4_Vector4_Boolean_Boolean_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Public_Virtual_New_Boolean_CommandBuffer_Texture_byref_Vector4_Boolean_Boolean_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr_EnsureTextureSlot_Internal_Boolean_byref_Boolean_byref_Vector4_Int32_Int32_Int32_0;

		// Token: 0x0200012D RID: 301
		public enum BlitType
		{
			// Token: 0x04000A81 RID: 2689
			Default,
			// Token: 0x04000A82 RID: 2690
			CubeTo2DOctahedral,
			// Token: 0x04000A83 RID: 2691
			SingleChannel,
			// Token: 0x04000A84 RID: 2692
			CubeTo2DOctahedralSingleChannel
		}
	}
}
