using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine
{
	// Token: 0x02000480 RID: 1152
	public sealed class Cubemap : Texture
	{
		// Token: 0x06001592 RID: 5522 RVA: 0x0003BC7C File Offset: 0x00039E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 770997, XrefRangeEnd = 770999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_CreateImpl(Cubemap mono, int ext, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureColorSpace colorSpace, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, IntPtr nativeTex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mono);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorSpace;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeTex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_Internal_CreateImpl_Private_Static_Boolean_Cubemap_Int32_Int32_GraphicsFormat_TextureColorSpace_TextureCreationFlags_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0003BD48 File Offset: 0x00039F48
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 771001, RefRangeEnd = 771005, XrefRangeStart = 770999, XrefRangeEnd = 771001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Create(Cubemap mono, int ext, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureColorSpace colorSpace, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, IntPtr nativeTex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mono);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorSpace;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeTex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_Internal_Create_Private_Static_Void_Cubemap_Int32_Int32_GraphicsFormat_TextureColorSpace_TextureCreationFlags_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0003BE04 File Offset: 0x0003A004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771005, XrefRangeEnd = 771007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateMipmaps;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref makeNoLongerReadable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_ApplyImpl_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001595 RID: 5525 RVA: 0x0003BE6C File Offset: 0x0003A06C
		public unsafe override bool isReadable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771007, XrefRangeEnd = 771009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_get_isReadable_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x0003BEBC File Offset: 0x0003A0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771009, XrefRangeEnd = 771011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPixelImpl(int image, int mip, int x, int y, Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mip;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_SetPixelImpl_Private_Void_Int32_Int32_Int32_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x0003BF5C File Offset: 0x0003A15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771011, XrefRangeEnd = 771013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateFormat(TextureFormat format, int width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_TextureFormat_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0003BFD4 File Offset: 0x0003A1D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 771019, RefRangeEnd = 771022, XrefRangeStart = 771013, XrefRangeEnd = 771019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, int width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_GraphicsFormat_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0003C04C File Offset: 0x0003A24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771022, XrefRangeEnd = 771041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cubemap(int width, UnityEngine.Experimental.Rendering.DefaultFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Cubemap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_DefaultFormat_TextureCreationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0003C0D0 File Offset: 0x0003A2D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 771059, RefRangeEnd = 771062, XrefRangeStart = 771041, XrefRangeEnd = 771059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cubemap(int width, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Cubemap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_GraphicsFormat_TextureCreationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x0003C154 File Offset: 0x0003A354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771062, XrefRangeEnd = 771065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cubemap(int width, TextureFormat format, int mipCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Cubemap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_TextureFormat_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0003C1D8 File Offset: 0x0003A3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771065, XrefRangeEnd = 771083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cubemap(int width, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, int mipCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Cubemap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_GraphicsFormat_TextureCreationFlags_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x0003C270 File Offset: 0x0003A470
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 771103, RefRangeEnd = 771106, XrefRangeStart = 771083, XrefRangeEnd = 771103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cubemap(int width, TextureFormat textureFormat, int mipCount, IntPtr nativeTex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Cubemap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureFormat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeTex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr__ctor_Internal_Void_Int32_TextureFormat_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0003C308 File Offset: 0x0003A508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771106, XrefRangeEnd = 771107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cubemap(int width, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Cubemap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureFormat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipChain;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeTex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr__ctor_Internal_Void_Int32_TextureFormat_Boolean_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0003C3A0 File Offset: 0x0003A5A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771107, XrefRangeEnd = 771110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cubemap(int width, TextureFormat textureFormat, bool mipChain)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Cubemap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureFormat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipChain;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_TextureFormat_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x0003C424 File Offset: 0x0003A624
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 771112, RefRangeEnd = 771115, XrefRangeStart = 771110, XrefRangeEnd = 771112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPixel(CubemapFace face, int x, int y, Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref face;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_SetPixel_Public_Void_CubemapFace_Int32_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0003C4B4 File Offset: 0x0003A6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771115, XrefRangeEnd = 771117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPixel(CubemapFace face, int x, int y, Color color, int mip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref face;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_SetPixel_Public_Void_CubemapFace_Int32_Int32_Color_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x0003C554 File Offset: 0x0003A754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771117, XrefRangeEnd = 771122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply(bool updateMipmaps, bool makeNoLongerReadable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateMipmaps;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref makeNoLongerReadable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_Apply_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0003C5BC File Offset: 0x0003A7BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 771127, RefRangeEnd = 771130, XrefRangeStart = 771122, XrefRangeEnd = 771127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_Apply_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x0003C600 File Offset: 0x0003A800
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 771130, RefRangeEnd = 771132, XrefRangeStart = 771130, XrefRangeEnd = 771130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateIsNotCrunched(UnityEngine.Experimental.Rendering.TextureCreationFlags flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_ValidateIsNotCrunched_Private_Static_Void_TextureCreationFlags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x0003C648 File Offset: 0x0003A848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 771132, XrefRangeEnd = 771134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPixelImpl_Injected(int image, int mip, int x, int y, ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mip;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cubemap.NativeMethodInfoPtr_SetPixelImpl_Injected_Private_Void_Int32_Int32_Int32_Int32_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x0003C6EC File Offset: 0x0003A8EC
		// Note: this type is marked as 'beforefieldinit'.
		static Cubemap()
		{
			Il2CppClassPointerStore<Cubemap>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Cubemap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Cubemap>.NativeClassPtr);
			Cubemap.NativeMethodInfoPtr_Internal_CreateImpl_Private_Static_Boolean_Cubemap_Int32_Int32_GraphicsFormat_TextureColorSpace_TextureCreationFlags_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664564);
			Cubemap.NativeMethodInfoPtr_Internal_Create_Private_Static_Void_Cubemap_Int32_Int32_GraphicsFormat_TextureColorSpace_TextureCreationFlags_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664565);
			Cubemap.NativeMethodInfoPtr_ApplyImpl_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664566);
			Cubemap.NativeMethodInfoPtr_get_isReadable_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664567);
			Cubemap.NativeMethodInfoPtr_SetPixelImpl_Private_Void_Int32_Int32_Int32_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664568);
			Cubemap.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_TextureFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664569);
			Cubemap.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_GraphicsFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664570);
			Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_DefaultFormat_TextureCreationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664571);
			Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_GraphicsFormat_TextureCreationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664572);
			Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_TextureFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664573);
			Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_GraphicsFormat_TextureCreationFlags_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664574);
			Cubemap.NativeMethodInfoPtr__ctor_Internal_Void_Int32_TextureFormat_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664575);
			Cubemap.NativeMethodInfoPtr__ctor_Internal_Void_Int32_TextureFormat_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664576);
			Cubemap.NativeMethodInfoPtr__ctor_Public_Void_Int32_TextureFormat_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664577);
			Cubemap.NativeMethodInfoPtr_SetPixel_Public_Void_CubemapFace_Int32_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664578);
			Cubemap.NativeMethodInfoPtr_SetPixel_Public_Void_CubemapFace_Int32_Int32_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664579);
			Cubemap.NativeMethodInfoPtr_Apply_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664580);
			Cubemap.NativeMethodInfoPtr_Apply_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664581);
			Cubemap.NativeMethodInfoPtr_ValidateIsNotCrunched_Private_Static_Void_TextureCreationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664582);
			Cubemap.NativeMethodInfoPtr_SetPixelImpl_Injected_Private_Void_Int32_Int32_Int32_Int32_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cubemap>.NativeClassPtr, 100664583);
			Cubemap.get_formatDelegateField = IL2CPP.ResolveICall<Cubemap.get_formatDelegate>("UnityEngine.Cubemap::get_format");
			Cubemap.UpdateExternalTextureDelegateField = IL2CPP.ResolveICall<Cubemap.UpdateExternalTextureDelegate>("UnityEngine.Cubemap::UpdateExternalTexture");
			Cubemap.SmoothEdgesDelegateField = IL2CPP.ResolveICall<Cubemap.SmoothEdgesDelegate>("UnityEngine.Cubemap::SmoothEdges");
			Cubemap.GetPixelsDelegateField = IL2CPP.ResolveICall<Cubemap.GetPixelsDelegate>("UnityEngine.Cubemap::GetPixels");
			Cubemap.SetPixelsDelegateField = IL2CPP.ResolveICall<Cubemap.SetPixelsDelegate>("UnityEngine.Cubemap::SetPixels");
			Cubemap.SetPixelDataImplArrayDelegateField = IL2CPP.ResolveICall<Cubemap.SetPixelDataImplArrayDelegate>("UnityEngine.Cubemap::SetPixelDataImplArray");
			Cubemap.SetPixelDataImplDelegateField = IL2CPP.ResolveICall<Cubemap.SetPixelDataImplDelegate>("UnityEngine.Cubemap::SetPixelDataImpl");
			Cubemap.GetWritableImageDataDelegateField = IL2CPP.ResolveICall<Cubemap.GetWritableImageDataDelegate>("UnityEngine.Cubemap::GetWritableImageData");
			Cubemap.get_isPreProcessedDelegateField = IL2CPP.ResolveICall<Cubemap.get_isPreProcessedDelegate>("UnityEngine.Cubemap::get_isPreProcessed");
			Cubemap.get_streamingMipmapsDelegateField = IL2CPP.ResolveICall<Cubemap.get_streamingMipmapsDelegate>("UnityEngine.Cubemap::get_streamingMipmaps");
			Cubemap.get_streamingMipmapsPriorityDelegateField = IL2CPP.ResolveICall<Cubemap.get_streamingMipmapsPriorityDelegate>("UnityEngine.Cubemap::get_streamingMipmapsPriority");
			Cubemap.get_requestedMipmapLevelDelegateField = IL2CPP.ResolveICall<Cubemap.get_requestedMipmapLevelDelegate>("UnityEngine.Cubemap::get_requestedMipmapLevel");
			Cubemap.set_requestedMipmapLevelDelegateField = IL2CPP.ResolveICall<Cubemap.set_requestedMipmapLevelDelegate>("UnityEngine.Cubemap::set_requestedMipmapLevel");
			Cubemap.get_loadAllMipsDelegateField = IL2CPP.ResolveICall<Cubemap.get_loadAllMipsDelegate>("UnityEngine.Cubemap::get_loadAllMips");
			Cubemap.set_loadAllMipsDelegateField = IL2CPP.ResolveICall<Cubemap.set_loadAllMipsDelegate>("UnityEngine.Cubemap::set_loadAllMips");
			Cubemap.get_desiredMipmapLevelDelegateField = IL2CPP.ResolveICall<Cubemap.get_desiredMipmapLevelDelegate>("UnityEngine.Cubemap::get_desiredMipmapLevel");
			Cubemap.get_loadingMipmapLevelDelegateField = IL2CPP.ResolveICall<Cubemap.get_loadingMipmapLevelDelegate>("UnityEngine.Cubemap::get_loadingMipmapLevel");
			Cubemap.get_loadedMipmapLevelDelegateField = IL2CPP.ResolveICall<Cubemap.get_loadedMipmapLevelDelegate>("UnityEngine.Cubemap::get_loadedMipmapLevel");
			Cubemap.ClearRequestedMipmapLevelDelegateField = IL2CPP.ResolveICall<Cubemap.ClearRequestedMipmapLevelDelegate>("UnityEngine.Cubemap::ClearRequestedMipmapLevel");
			Cubemap.IsRequestedMipmapLevelLoadedDelegateField = IL2CPP.ResolveICall<Cubemap.IsRequestedMipmapLevelLoadedDelegate>("UnityEngine.Cubemap::IsRequestedMipmapLevelLoaded");
			Cubemap.GetPixelImpl_InjectedDelegateField = IL2CPP.ResolveICall<Cubemap.GetPixelImpl_InjectedDelegate>("UnityEngine.Cubemap::GetPixelImpl_Injected");
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x0003B70F File Offset: 0x0003990F
		public Cubemap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x0003C9E7 File Offset: 0x0003ABE7
		public TextureFormat format
		{
			get
			{
				return Cubemap.get_formatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x0003C9F9 File Offset: 0x0003ABF9
		public void UpdateExternalTexture(IntPtr nativeTexture)
		{
			Cubemap.UpdateExternalTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nativeTexture);
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x0003CA10 File Offset: 0x0003AC10
		public Color GetPixelImpl(int image, int mip, int x, int y)
		{
			Color color;
			this.GetPixelImpl_Injected(image, mip, x, y, out color);
			return color;
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x0003CA2B File Offset: 0x0003AC2B
		public void SmoothEdges(int smoothRegionWidthInPixels)
		{
			Cubemap.SmoothEdgesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), smoothRegionWidthInPixels);
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0003CA41 File Offset: 0x0003AC41
		public void SmoothEdges()
		{
			this.SmoothEdges(1);
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0003CA4C File Offset: 0x0003AC4C
		public Il2CppStructArray<Color> GetPixels(CubemapFace face, int miplevel)
		{
			IntPtr intPtr = Cubemap.GetPixelsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), face, miplevel);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0003CA8C File Offset: 0x0003AC8C
		public Il2CppStructArray<Color> GetPixels(CubemapFace face)
		{
			return this.GetPixels(face, 0);
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0003CAA6 File Offset: 0x0003ACA6
		public void SetPixels(Il2CppStructArray<Color> colors, CubemapFace face, int miplevel)
		{
			Cubemap.SetPixelsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(colors), face, miplevel);
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x0003CAC9 File Offset: 0x0003ACC9
		public bool SetPixelDataImplArray(Array data, int mipLevel, int face, int elementSize, int dataArraySize, [Optional] int sourceDataStartIndex)
		{
			return Cubemap.SetPixelDataImplArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(data), mipLevel, face, elementSize, dataArraySize, sourceDataStartIndex);
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x0003CAF8 File Offset: 0x0003ACF8
		public bool SetPixelDataImpl(IntPtr data, int mipLevel, int face, int elementSize, int dataArraySize, [Optional] int sourceDataStartIndex)
		{
			return Cubemap.SetPixelDataImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), data, mipLevel, face, elementSize, dataArraySize, sourceDataStartIndex);
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x0003CB22 File Offset: 0x0003AD22
		public void SetPixels(Il2CppStructArray<Color> colors, CubemapFace face)
		{
			this.SetPixels(colors, face, 0);
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x0003CB2F File Offset: 0x0003AD2F
		public IntPtr GetWritableImageData(int frame)
		{
			return Cubemap.GetWritableImageDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), frame);
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x0003CB45 File Offset: 0x0003AD45
		public bool isPreProcessed
		{
			get
			{
				return Cubemap.get_isPreProcessedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x0003CB57 File Offset: 0x0003AD57
		public bool streamingMipmaps
		{
			get
			{
				return Cubemap.get_streamingMipmapsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x0003CB69 File Offset: 0x0003AD69
		public int streamingMipmapsPriority
		{
			get
			{
				return Cubemap.get_streamingMipmapsPriorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0003CB7B File Offset: 0x0003AD7B
		// (set) Token: 0x060015B8 RID: 5560 RVA: 0x0003CB8D File Offset: 0x0003AD8D
		public int requestedMipmapLevel
		{
			get
			{
				return Cubemap.get_requestedMipmapLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cubemap.set_requestedMipmapLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x0003CBA3 File Offset: 0x0003ADA3
		// (set) Token: 0x060015BA RID: 5562 RVA: 0x0003CBB5 File Offset: 0x0003ADB5
		public bool loadAllMips
		{
			get
			{
				return Cubemap.get_loadAllMipsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cubemap.set_loadAllMipsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x0003CBCB File Offset: 0x0003ADCB
		public int desiredMipmapLevel
		{
			get
			{
				return Cubemap.get_desiredMipmapLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x0003CBDD File Offset: 0x0003ADDD
		public int loadingMipmapLevel
		{
			get
			{
				return Cubemap.get_loadingMipmapLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x0003CBEF File Offset: 0x0003ADEF
		public int loadedMipmapLevel
		{
			get
			{
				return Cubemap.get_loadedMipmapLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x0003CC01 File Offset: 0x0003AE01
		public void ClearRequestedMipmapLevel()
		{
			Cubemap.ClearRequestedMipmapLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x0003CC13 File Offset: 0x0003AE13
		public bool IsRequestedMipmapLevelLoaded()
		{
			return Cubemap.IsRequestedMipmapLevelLoadedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x0003CC28 File Offset: 0x0003AE28
		public static Cubemap CreateExternalTexture(int width, TextureFormat format, bool mipmap, IntPtr nativeTex)
		{
			bool flag = nativeTex == IntPtr.Zero;
			if (flag)
			{
				throw new ArgumentException("nativeTex can not be null");
			}
			return new Cubemap(width, format, mipmap, nativeTex);
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x0003CC60 File Offset: 0x0003AE60
		public Color GetPixel(CubemapFace face, int x, int y)
		{
			return this.GetPixel(face, x, y, 0);
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x0003CC7C File Offset: 0x0003AE7C
		public Color GetPixel(CubemapFace face, int x, int y, int mip)
		{
			bool flag = !this.isReadable;
			if (flag)
			{
				throw base.CreateNonReadableException(this);
			}
			return this.GetPixelImpl((int)face, mip, x, y);
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x0003CCAE File Offset: 0x0003AEAE
		public void Apply(bool updateMipmaps)
		{
			this.Apply(updateMipmaps, false);
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x0003CCBA File Offset: 0x0003AEBA
		public void GetPixelImpl_Injected(int image, int mip, int x, int y, out Color ret)
		{
			Cubemap.GetPixelImpl_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), image, mip, x, y, out ret);
		}

		// Token: 0x04000BFD RID: 3069
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CreateImpl_Private_Static_Boolean_Cubemap_Int32_Int32_GraphicsFormat_TextureColorSpace_TextureCreationFlags_IntPtr_0;

		// Token: 0x04000BFE RID: 3070
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Create_Private_Static_Void_Cubemap_Int32_Int32_GraphicsFormat_TextureColorSpace_TextureCreationFlags_IntPtr_0;

		// Token: 0x04000BFF RID: 3071
		private static readonly IntPtr NativeMethodInfoPtr_ApplyImpl_Private_Void_Boolean_Boolean_0;

		// Token: 0x04000C00 RID: 3072
		private static readonly IntPtr NativeMethodInfoPtr_get_isReadable_Public_Virtual_get_Boolean_0;

		// Token: 0x04000C01 RID: 3073
		private static readonly IntPtr NativeMethodInfoPtr_SetPixelImpl_Private_Void_Int32_Int32_Int32_Int32_Color_0;

		// Token: 0x04000C02 RID: 3074
		private static readonly IntPtr NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_TextureFormat_Int32_0;

		// Token: 0x04000C03 RID: 3075
		private static readonly IntPtr NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_GraphicsFormat_Int32_0;

		// Token: 0x04000C04 RID: 3076
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_DefaultFormat_TextureCreationFlags_0;

		// Token: 0x04000C05 RID: 3077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_GraphicsFormat_TextureCreationFlags_0;

		// Token: 0x04000C06 RID: 3078
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_TextureFormat_Int32_0;

		// Token: 0x04000C07 RID: 3079
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_GraphicsFormat_TextureCreationFlags_Int32_0;

		// Token: 0x04000C08 RID: 3080
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_TextureFormat_Int32_IntPtr_0;

		// Token: 0x04000C09 RID: 3081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_TextureFormat_Boolean_IntPtr_0;

		// Token: 0x04000C0A RID: 3082
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_TextureFormat_Boolean_0;

		// Token: 0x04000C0B RID: 3083
		private static readonly IntPtr NativeMethodInfoPtr_SetPixel_Public_Void_CubemapFace_Int32_Int32_Color_0;

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeMethodInfoPtr_SetPixel_Public_Void_CubemapFace_Int32_Int32_Color_Int32_0;

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Void_Boolean_Boolean_0;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Void_0;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeMethodInfoPtr_ValidateIsNotCrunched_Private_Static_Void_TextureCreationFlags_0;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeMethodInfoPtr_SetPixelImpl_Injected_Private_Void_Int32_Int32_Int32_Int32_byref_Color_0;

		// Token: 0x04000C11 RID: 3089
		private static readonly Cubemap.get_formatDelegate get_formatDelegateField;

		// Token: 0x04000C12 RID: 3090
		private static readonly Cubemap.UpdateExternalTextureDelegate UpdateExternalTextureDelegateField;

		// Token: 0x04000C13 RID: 3091
		private static readonly Cubemap.SmoothEdgesDelegate SmoothEdgesDelegateField;

		// Token: 0x04000C14 RID: 3092
		private static readonly Cubemap.GetPixelsDelegate GetPixelsDelegateField;

		// Token: 0x04000C15 RID: 3093
		private static readonly Cubemap.SetPixelsDelegate SetPixelsDelegateField;

		// Token: 0x04000C16 RID: 3094
		private static readonly Cubemap.SetPixelDataImplArrayDelegate SetPixelDataImplArrayDelegateField;

		// Token: 0x04000C17 RID: 3095
		private static readonly Cubemap.SetPixelDataImplDelegate SetPixelDataImplDelegateField;

		// Token: 0x04000C18 RID: 3096
		private static readonly Cubemap.GetWritableImageDataDelegate GetWritableImageDataDelegateField;

		// Token: 0x04000C19 RID: 3097
		private static readonly Cubemap.get_isPreProcessedDelegate get_isPreProcessedDelegateField;

		// Token: 0x04000C1A RID: 3098
		private static readonly Cubemap.get_streamingMipmapsDelegate get_streamingMipmapsDelegateField;

		// Token: 0x04000C1B RID: 3099
		private static readonly Cubemap.get_streamingMipmapsPriorityDelegate get_streamingMipmapsPriorityDelegateField;

		// Token: 0x04000C1C RID: 3100
		private static readonly Cubemap.get_requestedMipmapLevelDelegate get_requestedMipmapLevelDelegateField;

		// Token: 0x04000C1D RID: 3101
		private static readonly Cubemap.set_requestedMipmapLevelDelegate set_requestedMipmapLevelDelegateField;

		// Token: 0x04000C1E RID: 3102
		private static readonly Cubemap.get_loadAllMipsDelegate get_loadAllMipsDelegateField;

		// Token: 0x04000C1F RID: 3103
		private static readonly Cubemap.set_loadAllMipsDelegate set_loadAllMipsDelegateField;

		// Token: 0x04000C20 RID: 3104
		private static readonly Cubemap.get_desiredMipmapLevelDelegate get_desiredMipmapLevelDelegateField;

		// Token: 0x04000C21 RID: 3105
		private static readonly Cubemap.get_loadingMipmapLevelDelegate get_loadingMipmapLevelDelegateField;

		// Token: 0x04000C22 RID: 3106
		private static readonly Cubemap.get_loadedMipmapLevelDelegate get_loadedMipmapLevelDelegateField;

		// Token: 0x04000C23 RID: 3107
		private static readonly Cubemap.ClearRequestedMipmapLevelDelegate ClearRequestedMipmapLevelDelegateField;

		// Token: 0x04000C24 RID: 3108
		private static readonly Cubemap.IsRequestedMipmapLevelLoadedDelegate IsRequestedMipmapLevelLoadedDelegateField;

		// Token: 0x04000C25 RID: 3109
		private static readonly Cubemap.GetPixelImpl_InjectedDelegate GetPixelImpl_InjectedDelegateField;

		// Token: 0x02000481 RID: 1153
		// (Invoke) Token: 0x060015C6 RID: 5574
		private delegate TextureFormat get_formatDelegate(IntPtr @this);

		// Token: 0x02000482 RID: 1154
		// (Invoke) Token: 0x060015C8 RID: 5576
		private delegate void UpdateExternalTextureDelegate(IntPtr @this, IntPtr nativeTexture);

		// Token: 0x02000483 RID: 1155
		// (Invoke) Token: 0x060015CA RID: 5578
		private delegate void SmoothEdgesDelegate(IntPtr @this, int smoothRegionWidthInPixels);

		// Token: 0x02000484 RID: 1156
		// (Invoke) Token: 0x060015CC RID: 5580
		private delegate IntPtr GetPixelsDelegate(IntPtr @this, CubemapFace face, int miplevel);

		// Token: 0x02000485 RID: 1157
		// (Invoke) Token: 0x060015CE RID: 5582
		private delegate void SetPixelsDelegate(IntPtr @this, IntPtr colors, CubemapFace face, int miplevel);

		// Token: 0x02000486 RID: 1158
		// (Invoke) Token: 0x060015D0 RID: 5584
		private delegate bool SetPixelDataImplArrayDelegate(IntPtr @this, IntPtr data, int mipLevel, int face, int elementSize, int dataArraySize, int sourceDataStartIndex);

		// Token: 0x02000487 RID: 1159
		// (Invoke) Token: 0x060015D2 RID: 5586
		private delegate bool SetPixelDataImplDelegate(IntPtr @this, IntPtr data, int mipLevel, int face, int elementSize, int dataArraySize, int sourceDataStartIndex);

		// Token: 0x02000488 RID: 1160
		// (Invoke) Token: 0x060015D4 RID: 5588
		private delegate IntPtr GetWritableImageDataDelegate(IntPtr @this, int frame);

		// Token: 0x02000489 RID: 1161
		// (Invoke) Token: 0x060015D6 RID: 5590
		private delegate bool get_isPreProcessedDelegate(IntPtr @this);

		// Token: 0x0200048A RID: 1162
		// (Invoke) Token: 0x060015D8 RID: 5592
		private delegate bool get_streamingMipmapsDelegate(IntPtr @this);

		// Token: 0x0200048B RID: 1163
		// (Invoke) Token: 0x060015DA RID: 5594
		private delegate int get_streamingMipmapsPriorityDelegate(IntPtr @this);

		// Token: 0x0200048C RID: 1164
		// (Invoke) Token: 0x060015DC RID: 5596
		private delegate int get_requestedMipmapLevelDelegate(IntPtr @this);

		// Token: 0x0200048D RID: 1165
		// (Invoke) Token: 0x060015DE RID: 5598
		private delegate void set_requestedMipmapLevelDelegate(IntPtr @this, int value);

		// Token: 0x0200048E RID: 1166
		// (Invoke) Token: 0x060015E0 RID: 5600
		private delegate bool get_loadAllMipsDelegate(IntPtr @this);

		// Token: 0x0200048F RID: 1167
		// (Invoke) Token: 0x060015E2 RID: 5602
		private delegate void set_loadAllMipsDelegate(IntPtr @this, bool value);

		// Token: 0x02000490 RID: 1168
		// (Invoke) Token: 0x060015E4 RID: 5604
		private delegate int get_desiredMipmapLevelDelegate(IntPtr @this);

		// Token: 0x02000491 RID: 1169
		// (Invoke) Token: 0x060015E6 RID: 5606
		private delegate int get_loadingMipmapLevelDelegate(IntPtr @this);

		// Token: 0x02000492 RID: 1170
		// (Invoke) Token: 0x060015E8 RID: 5608
		private delegate int get_loadedMipmapLevelDelegate(IntPtr @this);

		// Token: 0x02000493 RID: 1171
		// (Invoke) Token: 0x060015EA RID: 5610
		private delegate void ClearRequestedMipmapLevelDelegate(IntPtr @this);

		// Token: 0x02000494 RID: 1172
		// (Invoke) Token: 0x060015EC RID: 5612
		private delegate bool IsRequestedMipmapLevelLoadedDelegate(IntPtr @this);

		// Token: 0x02000495 RID: 1173
		// (Invoke) Token: 0x060015EE RID: 5614
		private delegate void GetPixelImpl_InjectedDelegate(IntPtr @this, int image, int mip, int x, int y, [Out] IntPtr ret);
	}
}
